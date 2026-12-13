using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MissionItemUIBase : UIControllerBase
{
	protected int m_missionConfigId;

	protected ConfigDataMissionInfo m_missionInfo;

	protected ILBGamePlayerProcessingMissionBase m_mission;

	protected Action<int> OnGetMissionReward;

	protected List<RewardItemWithTagUIController> m_items = new List<RewardItemWithTagUIController>();

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getRewardButton;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getRewardButtonUIState;

	[AutoBind("./GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getImage;

	[AutoBind("./GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_completedUIState;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progessBar;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummyParent1;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_itemDummyParent2;

	[AutoBind("./ItemDummy3", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_itemDummyParent3;

	public ScrollItemBaseUIController ScrollItemCtrl { get; private set; }

	public override void Clear()
	{
		base.Clear();
		foreach (RewardItemWithTagUIController item in m_items)
		{
			item.Clear();
		}
		m_items.Clear();
	}

	public void Init()
	{
		ScrollItemCtrl = base.gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
		if (m_items.Count == 0)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath);
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_itemDummyParent1);
			m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(gameObject));
			if (null != m_itemDummyParent2)
			{
				gameObject = GameObjectInstanteUtil.Instantiate(asset, m_itemDummyParent2);
				m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(gameObject));
			}
			if (null != m_itemDummyParent3)
			{
				gameObject = GameObjectInstanteUtil.Instantiate(asset, m_itemDummyParent3);
				m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(gameObject));
			}
			m_items.ForEach((RewardItemWithTagUIController rewardItemWithTagUIController) =>
			{
				rewardItemWithTagUIController.Init();
				rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
			});
		}
	}

	public void UpdateView(ILBGamePlayerProcessingMissionBase _1)
	{
		m_mission = _1;
		m_missionConfigId = m_mission._0024SHe();
		m_missionInfo = m_mission._0024RHe();
		UpdateInfo();
	}

	public void UpdateView(ConfigDataMissionInfo _1)
	{
		m_missionInfo = _1;
		m_mission = null;
		m_missionConfigId = m_missionInfo.ID;
		UpdateInfo();
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void RegisterItemGetRewardEvent(Action<int> _1)
	{
		OnGetMissionReward = _1;
		m_getRewardButton.onClick.RemoveListener(OnGetRewardsButtonClick);
		m_getRewardButton.onClick.AddListener(OnGetRewardsButtonClick);
	}

	private void UpdateInfo()
	{
		if (null != m_titleText)
		{
			m_titleText.text = ConfigDataUtils._0024MGb(m_missionInfo.TitleStrKey);
		}
		m_descText.text = ConfigDataUtils._0024MGb(m_missionInfo.DescStrKey);
		int num = -1;
		int num2 = -1;
		if (GameStaticVar.gamePlayer != null)
		{
			num = GameStaticVar.gamePlayer._0024SXD(m_missionConfigId);
			if (GameStaticVar.gamePlayer._0024jjD())
			{
				num2 = m_missionInfo.NoviceSpeedReward;
			}
		}
		FillDropItemInfo(num, num2);
		float num3 = (float)m_missionInfo._0024tjb(0) * 1f;
		float num4 = ((m_mission != null) ? ((float)m_mission._0024THe() * 1f) : num3);
		bool flag = m_mission != null && m_mission._0024tHe();
		FillProgressInfo(num4, num3, flag, m_mission == null);
	}

	protected virtual void FillProgressInfo(float _1, float _1, bool _1, bool _1)
	{
		m_progessBar.fillAmount = _1 * 1f / _1;
		m_valueText.text = $"<size=40><color=#F19149FF>{_1}</color></size>/{_1}";
		if (_1)
		{
			m_getRewardButtonUIState.SetActiveSafely(_1: false);
			m_completedUIState.SetActiveSafely(_1: true);
			m_completedUIState.SetToUIStateExtra(UnityEngine.Random.Range(1, 3).ToString());
			m_getRewardButton.interactable = false;
		}
		else
		{
			m_getRewardButtonUIState.SetActiveSafely(_1: true);
			m_getRewardButtonUIState.SetToUIStateExtra(_1 ? "Normal" : "Grey");
			m_completedUIState.SetActiveSafely(_1: false);
			m_getRewardButton.interactable = _1;
		}
	}

	protected virtual void FillDropItemInfo(int _1, int _1 = -1)
	{
		int i = 0;
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
		foreach (BagItem item in _2)
		{
			if (m_items.Count > i)
			{
				m_items.get_Item(i).SetActiveSafely(_1: true);
				m_items.get_Item(i).SetItemInfo(item);
				m_items.get_Item(i).SetRewardState(RewardItemWithTagUIController.ERewardState.None);
				i++;
			}
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out _2);
		foreach (BagItem item2 in _2)
		{
			if (m_items.Count > i)
			{
				m_items.get_Item(i).SetActiveSafely(_1: true);
				m_items.get_Item(i).SetItemInfo(item2);
				m_items.get_Item(i).SetRewardState(RewardItemWithTagUIController.ERewardState.ExtraReward);
				i++;
			}
		}
		for (; i < m_items.Count; i++)
		{
			m_items.get_Item(i).SetActiveSafely(_1: false);
			m_items.get_Item(i).SetRewardState(RewardItemWithTagUIController.ERewardState.None);
		}
	}

	private void OnGetRewardsButtonClick()
	{
		if (m_missionConfigId != 0 && OnGetMissionReward != null)
		{
			OnGetMissionReward(m_missionConfigId);
		}
	}
}
