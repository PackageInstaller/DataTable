using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GachaSceneCtrl : HotBehaviour
{
	private const int CENTER_INDEX = 4;

	public float potInterval = 0.2f;

	public float delayShowEff = 0.5f;

	public PlayableDirector playableDirector;

	public PlayableDirector playableSecond;

	public Transform[] potAnchors;

	public GameObject SSR;

	public GameObject SR;

	public GameObject skipBtn;

	public CanvasScaler Scalar;

	public CanvasGroup blackMask;

	private List<GameObject> _pots = new List<GameObject>();

	private CallBackBool _hideCallback;

	private List<int> _cards = new List<int>();

	private int _count;

	private bool _has5StarCard;

	private List<int> _5StarCardIndex;

	private bool _has4StarCard;

	private bool _canClick;

	private bool _hasCreatePots;

	private WMTimer _playerSecondeTimer;

	private string[] _potEffectPath = new string[5] { "Scenes/Gacha/Prefabs/pot_eff_1.prefab", "Scenes/Gacha/Prefabs/pot_eff_2.prefab", "Scenes/Gacha/Prefabs/pot_eff_3.prefab", "Scenes/Gacha/Prefabs/pot_eff_4.prefab", "Scenes/Gacha/Prefabs/pot_eff_5.prefab" };

	private string[] _potMatPathCache = new string[5] { "Scenes/Gacha/Materials/pot_1.mat", "Scenes/Gacha/Materials/pot_2.mat", "Scenes/Gacha/Materials/pot_3.mat", "Scenes/Gacha/Materials/pot_4.mat", "Scenes/Gacha/Materials/pot_5.mat" };

	private bool _clickSkip;

	private void Awake()
	{
		Canvas defaultCanvas = UIRootCtrl.inst.defaultCanvas;
		CanvasScaler component = defaultCanvas.GetComponent<CanvasScaler>();
		Scalar.uiScaleMode = component.uiScaleMode;
		Scalar.referenceResolution = component.referenceResolution;
		Scalar.screenMatchMode = component.screenMatchMode;
		Scalar.matchWidthOrHeight = component.matchWidthOrHeight;
		Scalar.dynamicPixelsPerUnit = component.dynamicPixelsPerUnit;
	}

	public void Init(CallBackBool hideCallback, ResFinalData resFinalData, bool isSkip)
	{
		_hideCallback = hideCallback;
		InitCards(resFinalData.CardIdList);
		if (isSkip)
		{
			OnClickSkip();
			return;
		}
		playableDirector.stopped += TimelineStop;
		playableSecond.stopped += SeconedTimelineStop;
		_canClick = false;
		GameAudioManger.Inst.PlayAudioByName("g_gacha_p2_Play");
		UIRootCtrl.inst.HideUIPanel();
		if (_has5StarCard)
		{
			SSR.SetActive(value: true);
			if (_5StarCardIndex == null)
			{
				return;
			}
			if (resFinalData.CardIdList.Count == 1)
			{
				Create5StarPipelineEff(potAnchors[4]);
				return;
			}
			for (int i = 0; i < _5StarCardIndex.Count; i++)
			{
				Create5StarPipelineEff(potAnchors[_5StarCardIndex.get_Item(i)]);
			}
		}
		else if (_has4StarCard)
		{
			SR.SetActive(value: true);
		}
	}

	private void InitCards(List<int> cardIds)
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardConfig = LogicCache.DicCardConfig;
		_count = cardIds.Count;
		for (int i = 0; i < _count; i++)
		{
			int num = int.Parse(dicCardConfig.get_Item(cardIds.get_Item(i)).get_Item("stars"));
			_cards.Add(num);
			switch (num)
			{
			case 5:
				_has5StarCard = true;
				if (_5StarCardIndex == null)
				{
					_5StarCardIndex = new List<int>();
				}
				_5StarCardIndex.Add(i);
				break;
			case 4:
				_has4StarCard = true;
				break;
			}
		}
	}

	private void TimelineStop(PlayableDirector pd)
	{
		WMTimer.Delay(4f, () =>
		{
			_canClick = true;
		}, useRealTime: true);
		CreatePOTs();
	}

	private void SeconedTimelineStop(PlayableDirector pd)
	{
		_canClick = true;
	}

	private void CreatePOTs()
	{
		HideSkipBtn();
		if (_hasCreatePots)
		{
			return;
		}
		_hasCreatePots = true;
		if (_count == 1)
		{
			CreatePOT(4);
		}
		else
		{
			for (int i = 0; i < _count; i++)
			{
				int index = i;
				WMTimer.Delay((float)index * potInterval, () =>
				{
					CreatePOT(index);
				});
			}
		}
		_playerSecondeTimer = WMTimer.Delay((float)_count * potInterval + delayShowEff, () =>
		{
			WMTimer.Delay(1f, () =>
			{
				_canClick = true;
			});
			PlaySecondTimeline();
			for (int num = 0; num < _count; num++)
			{
				PlayEffect(num);
				PlayOpenAnim(num);
			}
		});
	}

	private void CreatePOT(int index, bool mute = false)
	{
		Transform transform = Common.AddChild(potAnchors[index], "Scenes/Gacha/Prefabs/POT.prefab");
		_pots.Add(transform.gameObject);
		Transform parent = transform.Find("pot");
		if (IsFiveStarCard(index))
		{
			Common.AddChild(parent, "Scenes/Gacha/Prefabs/gacha_jiangpin_02.prefab");
		}
		else
		{
			Common.AddChild(parent, "Scenes/Gacha/Prefabs/gacha_jiangpin_03.prefab");
		}
		if (mute)
		{
			EffectAudioHot[] hotComponentsInChildren = transform.gameObject.GetHotComponentsInChildren<EffectAudioHot>();
			for (int i = 0; i < hotComponentsInChildren.Length; i++)
			{
				hotComponentsInChildren[i].Mute();
			}
		}
	}

	private bool IsFiveStarCard(int index)
	{
		if (_count == 1)
		{
			return _has5StarCard;
		}
		return _has5StarCard && _5StarCardIndex.Contains(index);
	}

	private void Create5StarPipelineEff(Transform anchor)
	{
		Common.AddChild(anchor, "Scenes/Gacha/Prefabs/pot_effect_ssr.prefab");
	}

	public void OnClickScene()
	{
		if (_canClick)
		{
			Hide();
		}
	}

	private void PlayOpenAnim(int index)
	{
		bool flag = IsFiveStarCard(index);
		Transform transform = _pots.get_Item(index).transform.Find((!flag) ? "pot/gacha_jiangpin_03(Clone)" : "pot/gacha_jiangpin_02(Clone)");
		transform.GetComponent<Animator>().Play((!flag) ? "gacha_jiangpin_03_open" : "gacha_jiangpin_02_open");
	}

	private void PlayEffect(int i)
	{
		int num = _cards.get_Item(i);
		PlayEffectByStar(num, _pots.get_Item(i));
		if (num == 5)
		{
			GameAudioManger.Inst.PlayAudioByName("g_gacha_jiangpin_open_5star_Play");
			Renderer component = _pots.get_Item(i).transform.Find("pot/gacha_jiangpin_02(Clone)/gacha_jiangpin_03_2").GetComponent<Renderer>();
			component.material = GetMatByStar(num);
		}
		else
		{
			GameAudioManger.Inst.PlayAudioByName("g_gacha_jiangpin_open_normal_Play");
			Renderer component2 = _pots.get_Item(i).transform.Find("pot/gacha_jiangpin_03(Clone)/gacha_jiangpin_03_2").GetComponent<Renderer>();
			component2.material = GetMatByStar(num);
		}
	}

	private void PlaySecondTimeline()
	{
		playableSecond.Play();
	}

	private void PlayEffectByStar(int star, GameObject POT)
	{
		Common.AddChild(POT.transform.Find("pot"), _potEffectPath[star - 1]);
	}

	private Material GetMatByStar(int star)
	{
		return WMResources.Load(_potMatPathCache[star - 1]) as Material;
	}

	private void Hide()
	{
		StartCoroutine(YieldHide());
		GameAudioManger.Inst.PlayAudioByName("g_gacha_jiangpin_open_5star_Stop");
	}

	private IEnumerator YieldHide()
	{
		blackMask.alpha = 0f;
		blackMask.gameObject.SetActive(value: true);
		blackMask.DOFade(1f, 0.3f);
		yield return new WaitForSeconds(0.3f);
		if (_hideCallback != null)
		{
			_hideCallback(_clickSkip);
		}
		AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName("gacha"));
		while (!asyncUnload.isDone)
		{
			yield return 0;
		}
	}

	public void OnClickSkip()
	{
		_clickSkip = true;
		if (!_hasCreatePots)
		{
			WMTimer.Cancel(_playerSecondeTimer);
			playableDirector.stopped -= TimelineStop;
			playableSecond.stopped -= SeconedTimelineStop;
			playableDirector.time = playableDirector.duration;
			playableSecond.Play();
			playableSecond.time = playableSecond.duration;
			CreatePOTsForSkip();
			HideSkipBtn();
		}
	}

	private void CreatePOTsForSkip()
	{
		if (_hasCreatePots)
		{
			return;
		}
		_hasCreatePots = true;
		if (_count == 1)
		{
			CreatePOT(4);
		}
		else
		{
			for (int i = 0; i < _count; i++)
			{
				CreatePOT(i, i > 0);
			}
		}
		_playerSecondeTimer = WMTimer.Delay(delayShowEff, () =>
		{
			for (int j = 0; j < _count; j++)
			{
				PlayEffect(j);
				PlayOpenAnim(j);
			}
			WMTimer.Delay(2f, () =>
			{
				_canClick = true;
			});
		});
	}

	private void HideSkipBtn()
	{
		skipBtn.SetActive(value: false);
	}

	private void OnDestroy()
	{
		WMResources.ClearCache(unloadUnusedAssets: true);
		UIRootCtrl.inst.ShowUIPanel();
	}
}
