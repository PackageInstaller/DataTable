using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameResultUIController : UIControllerBase
{
	private int m_levelID;

	private HotSpringGameStatisticInfo m_statisticInfo;

	private List<HotSpringRoleInteractInfo> m_roleInfosList;

	private GameObjectPool<HotSpringGameResulHeroItemUIController> m_heroItemPool = new GameObjectPool<HotSpringGameResulHeroItemUIController>();

	private List<HotSpringGameResulHeroItemUIController> m_heroItemCtrlList = new List<HotSpringGameResulHeroItemUIController>();

	private GameObject m_spineGO;

	private List<GameObject> m_spineList = new List<GameObject>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Root/DeatilGroup/TargetScore", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_targetScoreUIStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeBGButton;

	[AutoBind("./Root/DeatilGroup/TotalScore/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalScoreText;

	[AutoBind("./Root/DeatilGroup/TargetScore/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_targetScoreText;

	[AutoBind("./Root/DeatilGroup/FinishWish/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_wishCompleteTimesText;

	[AutoBind("./Root/DeatilGroup/FinishLimitWish/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitWishCompleteTimesText;

	[AutoBind("./Root/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroRootGO;

	[AutoBind("./Root/ScrollView/Viewport/Content/HeroItem01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemGO;

	[AutoBind("./Root/DialogGroup/BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_wordText;

	[AutoBind("./Root/HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroItemPool.Setup(m_heroItemGO, m_heroRootGO);
		m_heroItemGO.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		foreach (GameObject spine in m_spineList)
		{
			UnityEngine.Object.Destroy(spine);
		}
		m_spineList.Clear();
	}

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1, HotSpringGameStatisticInfo _1)
	{
		if (_1 == null)
		{
			Debug.LogError("HotSpringGameResultUIController.UpdateView HotSpringGameStatisticInfo is null");
			return;
		}
		m_levelID = _1;
		m_statisticInfo = _1;
		m_roleInfosList = _1.RoleInfos;
		UpdatePanel();
		UpdateHeroIcon();
	}

	public void PlayHeroItemFirstShowAnim()
	{
		foreach (HotSpringGameResulHeroItemUIController heroItemCtrl in m_heroItemCtrlList)
		{
			heroItemCtrl.SetActiveSafely(_1: true);
			heroItemCtrl.PlayShowAnim();
		}
	}

	private void UpdatePanel()
	{
		StartCoroutine(IncreaseScoreNumber(m_totalScoreText, 0f, m_statisticInfo.Score));
		int passSocre = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(m_levelID).PassSocre;
		if (passSocre != 0)
		{
			m_targetScoreText.text = passSocre.ToString();
			if (m_statisticInfo.Score >= passSocre)
			{
				m_targetScoreUIStateCtrl.SetToUIStateExtra("Reach");
			}
			else
			{
				m_targetScoreUIStateCtrl.SetToUIStateExtra("Normal");
			}
		}
		else
		{
			m_targetScoreUIStateCtrl.SetToUIStateExtra("None");
		}
		int num = 0;
		int num2 = 0;
		int maxLikability = 0;
		foreach (HotSpringRoleInteractInfo roleInfos in m_roleInfosList)
		{
			num += roleInfos.FinishWishCount;
			num2 += roleInfos.FinishTimeLimitWishCount;
			maxLikability = Math.Max(maxLikability, roleInfos.Feeling);
		}
		m_wishCompleteTimesText.text = num.ToString();
		StartCoroutine(IncreaseScoreNumber(m_wishCompleteTimesText, 0f, num));
		m_limitWishCompleteTimesText.text = num2.ToString();
		StartCoroutine(IncreaseScoreNumber(m_limitWishCompleteTimesText, 0f, num2));
		List<HotSpringRoleInteractInfo> list = m_roleInfosList.FindAll((HotSpringRoleInteractInfo hotSpringRoleInteractInfo2) => hotSpringRoleInteractInfo2.Feeling == maxLikability);
		int index = new System.Random().Next(0, list.Count);
		HotSpringRoleInteractInfo hotSpringRoleInteractInfo = list.get_Item(index);
		ConfigDataHotSpringRoleInfo configDataHotSpringRoleInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringRoleInfo(hotSpringRoleInteractInfo.RoleId);
		UpdateRoleSpine(configDataHotSpringRoleInfo);
	}

	private void UpdateHeroIcon()
	{
		m_heroItemPool.Deactive();
		foreach (HotSpringRoleInteractInfo roleInfos in m_roleInfosList)
		{
			HotSpringGameResulHeroItemUIController hotSpringGameResulHeroItemUIController = m_heroItemPool.Allocate(out var );
			if ()
			{
				m_heroItemCtrlList.Add(hotSpringGameResulHeroItemUIController);
			}
			hotSpringGameResulHeroItemUIController.UpdateView(roleInfos);
		}
		foreach (HotSpringGameResulHeroItemUIController heroItemCtrl in m_heroItemCtrlList)
		{
			heroItemCtrl.SetActiveSafely(_1: false);
		}
	}

	private void UpdateRoleSpine(ConfigDataHotSpringRoleInfo _1)
	{
		string text = ConfigDataUtils._0024kGb(_1.WordStrKey);
		if (!string.IsNullOrEmpty(text))
		{
			m_wordText.SetActiveSafely(_1: true);
			m_wordText.text = text;
		}
		else
		{
			m_wordText.SetActiveSafely(_1: false);
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1.RoleShowInfoID).Spine);
		if (asset != null)
		{
			if ((bool)m_spineGO)
			{
				m_spineGO.SetActiveSafely(_1: false);
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(asset, m_spineRoot.transform);
			gameObject.SetActiveSafely(_1: true);
			FlatActor component = gameObject.GetComponent<FlatActor>();
			Vector3 displayPivot = component.displayPivot;
			gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f - displayPivot.x, 0f - displayPivot.y);
			component.Init();
			m_spineGO = gameObject;
			m_spineList.Add(gameObject);
		}
	}

	private IEnumerator IncreaseScoreNumber(Text _1, float _1, float _1)
	{
		float num = 1.5f;
		float increasePerSecond = (_1 - _1) / num;
		float currentNumber = _1;
		while (currentNumber < _1)
		{
			float num2 = increasePerSecond * Time.deltaTime;
			currentNumber += num2;
			if (currentNumber >= _1)
			{
				currentNumber = _1;
			}
			_1.text = ((int)currentNumber).ToString();
			yield return null;
		}
		_1.text = ((int)_1).ToString();
	}

	public void PlayVoice(string _1)
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		if (!string.IsNullOrEmpty(_1))
		{
			AudioPlayUtility.PlaySpeechSound(_1);
		}
	}

	private void PlayAnimation(FlatActor _1, string _1)
	{
		_1.Play("idle_Smile", 0.2f, false);
	}
}
