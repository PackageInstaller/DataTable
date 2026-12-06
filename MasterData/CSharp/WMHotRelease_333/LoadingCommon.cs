using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LoadingCommon : WMBaseScene
{
	public RawImage bgTex;

	public RawImage line;

	public RawImage logo;

	public Text textName;

	public CanvasGroup BG;

	public Text BattleTitle;

	public CanvasGroup LoadingCanvasGroup;

	private bool _canFinish;

	private bool _voiceFinish;

	private bool _intervalFinish;

	private CallBackVoid _onFinish;

	private List<string> battleTips = new List<string>();

	private float _progress;

	private float _curBaseProgress;

	private float _nextBaseProgress;

	public bool IsFadeFinish { get; private set; }

	public static LoadingCommon Show(MapData mapData, int teamId)
	{
		Transform transform = Common.AddChild(UIRootCtrl.inst.defaultPanel.transform, "UIPrefabsScenes/Common/LoadingCommon");
		Common.InitFullRect(transform);
		LoadingCommon hotComponent = transform.gameObject.GetHotComponent<LoadingCommon>();
		hotComponent.Init(mapData, teamId);
		return hotComponent;
	}

	public void Init(MapData mapData, int teamId)
	{
		int[] array = new int[5] { 1, 2, 3, 8, 9 };
		Texture texture = Resources.Load<Texture>("StartupTextures/ui-dl-tp-" + array[Random.Range(0, 5)]);
		bgTex.texture = texture;
		bgTex.gameObject.SetActive(value: true);
		SetProgress(0f);
		Sequence sequence = DOTween.Sequence();
		sequence.Append(BG.DOFade(1f, 1f).OnComplete(() =>
		{
			IsFadeFinish = true;
		}));
		sequence.AppendInterval(2f);
		sequence.OnComplete(IntervalFinish);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicBattleTipsConfig = LogicCache.DicBattleTipsConfig;
		if (mapData != null)
		{
			textName.text = mapData.mapName;
			foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicBattleTipsConfig)
			{
				string text = item.Value.get_Item("tips");
				if (!string.IsNullOrEmpty(text))
				{
					battleTips.Add(text);
				}
			}
			if (mapData.beforeTips == string.Empty)
			{
				BattleTitle.text = battleTips.get_Item(Random.Range(0, battleTips.Count));
			}
			else
			{
				string[] array2 = mapData.beforeTips.Split(';');
				int num = Random.Range(0, array2.Length);
				BattleTitle.text = dicBattleTipsConfig.get_Item(int.Parse(array2[num])).get_Item("tips");
			}
			if (WMUtilPlatform.IsEditor && LogicCache.GetMapsDicByKey(mapData.id).get_Item("developing") == "1")
			{
				GameObject gameObject = Object.Instantiate(textName.gameObject);
				Text component = gameObject.GetComponent<Text>();
				component.transform.parent = textName.transform;
				component.color = Color.white;
				component.fontSize = 30;
				component.rectTransform.anchoredPosition = new Vector2(0f, -100f);
				component.text = "(开发中,仅Unity可见)";
			}
		}
		if (!bool.Parse(Cookie.GetPublic("VoiceSet", "true")))
		{
			VoiceFinish();
			return;
		}
		if (mapData != null && mapData.isLockUnits)
		{
			VoiceFinish();
			return;
		}
		if (CardGroupManager.Inst.DicNormalGroups == null || !CardGroupManager.Inst.DicNormalGroups.ContainsKey(teamId))
		{
			VoiceFinish();
			return;
		}
		List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(teamId).CardList;
		if (cardList.Count > 0)
		{
			int index = Random.Range(0, cardList.Count - 1);
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardList.get_Item(index));
			GameAudioManger.Inst.PlayVoice(cardList.get_Item(index), "22", () =>
			{
				VoiceFinish();
			}, cardByCardId.SkinId);
		}
		else
		{
			VoiceFinish();
		}
	}

	public void Destroy()
	{
		HotQualitySetting.InitQualityLevelSetting();
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		Object.Destroy(gameObject);
	}

	public void InitNextBaseProgress(float nextBaseProgress)
	{
		if (_nextBaseProgress != nextBaseProgress)
		{
			_curBaseProgress = _nextBaseProgress;
			_nextBaseProgress = nextBaseProgress;
		}
	}

	public void SetProgress(float progress, string logText = null, string debugLog = null)
	{
	}

	public void LoadFinish(CallBackVoid onFinish)
	{
		_onFinish = onFinish;
		_canFinish = true;
		CheckFinish();
	}

	private void IntervalFinish()
	{
		_intervalFinish = true;
		CheckFinish();
	}

	private void VoiceFinish()
	{
		_voiceFinish = true;
		CheckFinish();
	}

	private void CheckFinish()
	{
		if (_canFinish && _intervalFinish && _voiceFinish)
		{
			if (_onFinish != null)
			{
				_onFinish();
			}
			LoadingCanvasGroup.DOFade(0f, 1f).OnComplete(Destroy);
		}
	}

	private void OnDestroy()
	{
		bgTex.texture = null;
	}
}
