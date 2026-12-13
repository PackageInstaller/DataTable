using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeStoryExUIController : JianghuPracticeStoryUIController
{
	private class JianghuPracticeStoryExToggleUIController
	{
		private int m_storyId;

		private List<CommonItemIconUIController> m_rewardItemList = new List<CommonItemIconUIController>();

		private Text m_firstWordNameText;

		private Text m_nameText;

		private Text m_grayFirstWordNameText;

		private Text m_grayNameText;

		private CommonUIStateController m_lightLineStateCtrl;

		private CommonUIStateController m_toggleStateCtrl;

		private GameObject m_lightLineObj;

		private GameObject m_toggleObj;

		private Button m_button;

		private GameObject m_rewardRoot;

		private GameObject m_rewardDummy;

		private GameObject m_faBaoEnergyRoot;

		public GameObject m_sMatchGroup;

		public GameObject m_sMatchChallengeGroup;

		public int StroyId => m_storyId;

		public bool IsActive { get; private set; }

		public event Action<int> EventOnStoryToggleClick;

		public void Init(GameObject _1, GameObject _1, GameObject _1, GameObject _1)
		{
			m_lightLineObj = GameObjectInstanteUtil.Instantiate(_1, _1.transform);
			m_toggleObj = GameObjectInstanteUtil.Instantiate(_1, _1.transform);
			m_lightLineObj.SetActiveSafely(_1: true);
			m_toggleObj.SetActiveSafely(_1: true);
			m_lightLineStateCtrl = m_lightLineObj.GetComponent<CommonUIStateController>();
			m_toggleStateCtrl = m_toggleObj.GetComponent<CommonUIStateController>();
			m_firstWordNameText = m_toggleObj.FindChildComponent<Text>("TextLight/TextTian/Text1");
			m_nameText = m_toggleObj.FindChildComponent<Text>("TextLight/TextTian/Text");
			m_grayFirstWordNameText = m_toggleObj.FindChildComponent<Text>("TextGray/TextTian/Text1");
			m_grayNameText = m_toggleObj.FindChildComponent<Text>("TextGray/TextTian/Text");
			m_rewardRoot = m_toggleObj.transform.Find("LayoutGroup").gameObject;
			m_rewardDummy = m_toggleObj.transform.Find("LayoutGroup/Dummy1").gameObject;
			m_rewardDummy.SetActiveSafely(_1: false);
			m_faBaoEnergyRoot = m_toggleObj.transform.Find("FaBaoEnergy").gameObject;
			m_faBaoEnergyRoot.SetActiveSafely(_1: false);
			m_sMatchGroup = m_toggleObj.transform.Find("SMatchGroup").gameObject;
			m_sMatchGroup.SetActiveSafely(_1: false);
			m_sMatchChallengeGroup = m_toggleObj.transform.Find("SMatchChallengeGroup").gameObject;
			m_sMatchChallengeGroup.SetActiveSafely(_1: false);
			m_button = m_toggleObj.GetComponent<Button>();
			if (m_button == null)
			{
				m_toggleObj.AddComponent<EmptyImage>();
				m_button = m_toggleObj.AddComponent<Button>();
			}
			m_button.onClick.AddListener(OnButtonClick);
		}

		public void UpdateItem(int _1)
		{
			m_storyId = _1;
			ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1);
			string text = ConfigDataUtils._0024kGb(configDataCliqueChallengeCliqueInfo.NameStrKey);
			if (m_firstWordNameText != null)
			{
				m_firstWordNameText.text = ((!text.IsNullOrWhitespace()) ? text.get_Chars(0).ToString() : "");
				if (m_nameText != null)
				{
					m_nameText.text = ((!text.IsNullOrWhitespace()) ? text.Substring(1) : "");
				}
			}
			else if (m_nameText != null)
			{
				m_nameText.text = text;
			}
			if (m_grayFirstWordNameText != null)
			{
				m_grayFirstWordNameText.text = ((!text.IsNullOrWhitespace()) ? text.get_Chars(0).ToString() : "");
				if (m_grayNameText != null)
				{
					m_grayNameText.text = ((!text.IsNullOrWhitespace()) ? text.Substring(1) : "");
				}
			}
			else if (m_grayNameText != null)
			{
				m_grayNameText.text = text;
			}
			List<ItemInfo> list = new List<ItemInfo>(configDataCliqueChallengeCliqueInfo.ShowItems);
			if (m_rewardItemList.Count < list.Count)
			{
				int num = list.Count - m_rewardItemList.Count;
				for (int i = 0; i < num; i++)
				{
					CommonItemIconUIController componentInChildren = GameObjectInstanteUtil.Instantiate(m_rewardDummy, m_rewardRoot.transform).GetComponentInChildren<CommonItemIconUIController>();
					componentInChildren.BindFields();
					componentInChildren.RegisterDefaultItemClick();
					m_rewardItemList.Add(componentInChildren);
				}
			}
			for (int j = 0; j < m_rewardItemList.Count; j++)
			{
				if (j < list.Count)
				{
					m_rewardItemList.get_Item(j).SetItemInfo(list.get_Item(j), _1: false);
					m_rewardItemList.get_Item(j).transform.parent.gameObject.SetActiveSafely(_1: true);
				}
				else
				{
					m_rewardItemList.get_Item(j).transform.parent.gameObject.SetActiveSafely(_1: true);
				}
			}
		}

		public void RefreshItem(CliqueChallengeMode _1, int _1)
		{
			bool flag = _1 == m_storyId;
			CommonUIStateController lightLineStateCtrl = m_lightLineStateCtrl;
			string text;
			if (flag)
			{
				text = ((_1 == CliqueChallengeMode.CliqueChallengeMode_Normal) ? "Light" : "Red");
			}
			else
			{
				text = ((_1 == CliqueChallengeMode.CliqueChallengeMode_Normal) ? "LightGray" : "RedGray");
			}
			lightLineStateCtrl.SetToUIStateExtra(text);
			CommonUIStateController toggleStateCtrl = m_toggleStateCtrl;
			string text2;
			if (flag)
			{
				text2 = ((_1 == CliqueChallengeMode.CliqueChallengeMode_Normal) ? "Light" : "Red");
			}
			else
			{
				text2 = "Gray";
			}
			toggleStateCtrl.SetToUIStateExtra(text2);
			m_faBaoEnergyRoot.SetActiveSafely(JianghuPracticeUtil.GetFaBaoEnergyActivityId(CliqueChallengeMode.CliqueChallengeMode_Unknow, m_storyId) != 0);
			m_sMatchGroup.SetActiveSafely(JianghuPracticeUtil.GetSMatchActivityId(m_storyId) != 0);
			m_sMatchChallengeGroup.SetActiveSafely(JianghuPracticeUtil.GetSMatchChallengeActivityId(m_storyId) != 0);
		}

		public void SetActiveSafely(bool _1)
		{
			IsActive = _1;
			m_lightLineObj.SetActiveSafely(_1);
			m_toggleObj.SetActiveSafely(_1);
		}

		private void OnButtonClick()
		{
			if (EventOnStoryToggleClick != null)
			{
				EventOnStoryToggleClick(m_storyId);
			}
		}
	}

	private int m_bgIndex;

	private List<GameObject> m_mapRootList;

	private List<GameObject> m_bgRootList;

	private List<JianghuPracticeStoryExToggleUIController> m_storyToggleList = new List<JianghuPracticeStoryExToggleUIController>();

	[AutoBind("./LeftGroup/Toggle/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lightLineRoot;

	[AutoBind("./LeftGroup/Toggle/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleRoot;

	[AutoBind("./LeftGroup/Toggle/LineGroup/LineItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lightLineObj;

	[AutoBind("./LeftGroup/Toggle/ItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleObj;

	[AutoBind("./LeftGroup/Toggle/ItemGroup/Item/LayoutGroup/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleRewardDummy;

	[AutoBind("./MapGroupDummy/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot1;

	[AutoBind("./MapGroupDummy/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot2;

	[AutoBind("./SpineDummy/SpineBGDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgRoot1;

	[AutoBind("./SpineDummy/SpineBGDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgRoot2;

	[AutoBind("./MapGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mapChangeStateCtrl;

	[AutoBind("./LeftGroup/Toggle/TreeSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_toggleChallengeStateCtrl;

	[AutoBind("./RightBottomButtonGroup/AssembleButton", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_peiZhuangStateCtrl;

	[AutoBind("./LeftBottomButtonGroup/EventDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buEventDetailButton;

	[AutoBind("./LeftBottomButtonGroup/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buRankButton;

	[AutoBind("./LeftBottomButtonGroup/JuLinRankButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buJuLinRankButton;

	protected override GameObject BgSpineRoot => m_bgRootList.get_Item(m_bgIndex % 2);

	protected override GameObject MapRoot => m_mapRootList.get_Item(m_bgIndex % 2);

	public event Action<int> EventOnStoryToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_toggleRewardDummy.transform, worldPositionStays: false);
		m_mapRootList = new List<GameObject> { m_mapRoot1, m_mapRoot2 };
		m_bgRootList = new List<GameObject> { m_bgRoot1, m_bgRoot2 };
		m_rankButton = m_buRankButton;
		m_juHuaRankBtn = m_buJuLinRankButton;
		m_eventDetailButton = m_buEventDetailButton;
	}

	public override void Clear()
	{
		base.Clear();
		ClearAllRes();
	}

	public void ClearAllRes()
	{
		m_mapCtrl = null;
		foreach (GameObject mapRoot in m_mapRootList)
		{
			foreach (GameObject child in mapRoot.GetChildren())
			{
				UnityEngine.Object.Destroy(child);
			}
		}
		foreach (GameObject bgRoot in m_bgRootList)
		{
			foreach (GameObject child2 in bgRoot.GetChildren())
			{
				UnityEngine.Object.Destroy(child2);
			}
		}
	}

	public override void ClearRes()
	{
		m_mapCtrl = null;
		foreach (GameObject child in MapRoot.GetChildren())
		{
			UnityEngine.Object.Destroy(child);
		}
		m_bgSpine = null;
		m_challengeBGSpine = null;
		foreach (GameObject child2 in BgSpineRoot.GetChildren())
		{
			UnityEngine.Object.Destroy(child2);
		}
	}

	public void SetMapChangeState()
	{
		m_mapChangeStateCtrl.SetToUIStateExtra((m_bgIndex % 2 == 0) ? "2To1" : "1To2");
	}

	public void InitStoryList(List<int> _1)
	{
		if (m_storyToggleList.Count < _1.Count)
		{
			int num = _1.Count - m_storyToggleList.Count;
			for (int i = 0; i < num; i++)
			{
				JianghuPracticeStoryExToggleUIController jianghuPracticeStoryExToggleUIController = new JianghuPracticeStoryExToggleUIController();
				m_storyToggleList.Add(jianghuPracticeStoryExToggleUIController);
				jianghuPracticeStoryExToggleUIController.Init(m_lightLineRoot, m_toggleRoot, m_lightLineObj, m_toggleObj);
				jianghuPracticeStoryExToggleUIController.EventOnStoryToggleClick += OnStoryToggleClick;
			}
		}
		for (int j = 0; j < m_storyToggleList.Count; j++)
		{
			if (j < _1.Count)
			{
				m_storyToggleList.get_Item(j).UpdateItem(_1.get_Item(j));
				m_storyToggleList.get_Item(j).SetActiveSafely(_1: true);
			}
			else
			{
				m_storyToggleList.get_Item(j).SetActiveSafely(_1: false);
			}
		}
		m_lightLineObj.SetActiveSafely(_1: false);
		m_toggleObj.SetActiveSafely(_1: false);
	}

	public void UpdateStoryList(CliqueChallengeMode _1, int _1)
	{
		m_toggleChallengeStateCtrl.SetToUIStateExtra((_1 == CliqueChallengeMode.CliqueChallengeMode_Normal) ? "Common" : "Challenge");
		int num = 0;
		foreach (JianghuPracticeStoryExToggleUIController storyToggle in m_storyToggleList)
		{
			if (storyToggle.IsActive)
			{
				storyToggle.RefreshItem(_1, _1);
				if (storyToggle.StroyId == _1 && m_peiZhuangStateCtrl != null)
				{
					m_peiZhuangStateCtrl.SetToUIStateExtra(num.ToString());
				}
				num++;
			}
		}
	}

	public void ChangeStory()
	{
		m_bgIndex++;
		m_bgIndex %= 2;
	}

	public void ResetStoryRes()
	{
		m_bgIndex = 0;
	}

	private void OnStoryToggleClick(int _1)
	{
		if (EventOnStoryToggleClick != null)
		{
			EventOnStoryToggleClick(_1);
		}
	}
}
