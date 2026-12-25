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
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
		if (m_items.Count == 0)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath);
			GameObject p = GameObjectInstanteUtil.Instantiate(asset, m_itemDummyParent1);
			m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(p));
			if (null != m_itemDummyParent2)
			{
				p = GameObjectInstanteUtil.Instantiate(asset, m_itemDummyParent2);
				m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(p));
			}
			if (null != m_itemDummyParent3)
			{
				p = GameObjectInstanteUtil.Instantiate(asset, m_itemDummyParent3);
				m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(p));
			}
			m_items.ForEach((RewardItemWithTagUIController rewardItemWithTagUIController) =>
			{
				rewardItemWithTagUIController.Init();
				rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
			});
		}
	}

	public void UpdateView(ILBGamePlayerProcessingMissionBase p1)
	{
		m_mission = p1;
		m_missionConfigId = m_mission._0024Hje();
		m_missionInfo = m_mission._0024Gje();
		UpdateInfo();
	}

	public void UpdateView(ConfigDataMissionInfo p1)
	{
		m_missionInfo = p1;
		m_mission = null;
		m_missionConfigId = m_missionInfo.ID;
		UpdateInfo();
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void RegisterItemGetRewardEvent(Action<int> p1)
	{
		OnGetMissionReward = p1;
		m_getRewardButton.onClick.RemoveListener(OnGetRewardsButtonClick);
		m_getRewardButton.onClick.AddListener(OnGetRewardsButtonClick);
	}

	private void UpdateInfo()
	{
		if (null != m_titleText)
		{
			m_titleText.text = ConfigDataUtils._0024Shb(m_missionInfo.TitleStrKey);
		}
		m_descText.text = ConfigDataUtils._0024Shb(m_missionInfo.DescStrKey);
		int p = -1;
		int p2 = -1;
		if (GameStaticVar.gamePlayer != null)
		{
			p = GameStaticVar.gamePlayer._0024UYD(m_missionConfigId);
			if (GameStaticVar.gamePlayer._0024lkD())
			{
				p2 = m_missionInfo.NoviceSpeedReward;
			}
		}
		FillDropItemInfo(p, p2);
		float num = (float)m_missionInfo._0024zJb(0) * 1f;
		float p3 = ((m_mission != null) ? ((float)m_mission._0024Ije() * 1f) : num);
		bool p4 = m_mission != null && m_mission._0024ije();
		FillProgressInfo(p3, num, p4, m_mission == null);
	}

	protected virtual void FillProgressInfo(float p1, float p2, bool p3, bool p4)
	{
		m_progessBar.fillAmount = p1 * 1f / p2;
		m_valueText.text = $"<size=40><color=#F19149FF>{p1}</color></size>/{p2}";
		if (p4)
		{
			m_getRewardButtonUIState.SetActiveSafely(p2: false);
			m_completedUIState.SetActiveSafely(p2: true);
			m_completedUIState.SetToUIStateExtra(UnityEngine.Random.Range(1, 3).ToString());
			m_getRewardButton.interactable = false;
		}
		else
		{
			m_getRewardButtonUIState.SetActiveSafely(p2: true);
			m_getRewardButtonUIState.SetToUIStateExtra(p3 ? "Normal" : "Grey");
			m_completedUIState.SetActiveSafely(p2: false);
			m_getRewardButton.interactable = p3;
		}
	}

	protected virtual void FillDropItemInfo(int p1, int p2 = -1)
	{
		int i = 0;
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p3);
		foreach (BagItem item in p3)
		{
			if (m_items.Count > i)
			{
				m_items.get_Item(i).SetActiveSafely(p2: true);
				m_items.get_Item(i).SetItemInfo(item);
				m_items.get_Item(i).SetRewardState(RewardItemWithTagUIController.ERewardState.None);
				i++;
			}
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p2, out p3);
		foreach (BagItem item2 in p3)
		{
			if (m_items.Count > i)
			{
				m_items.get_Item(i).SetActiveSafely(p2: true);
				m_items.get_Item(i).SetItemInfo(item2);
				m_items.get_Item(i).SetRewardState(RewardItemWithTagUIController.ERewardState.ExtraReward);
				i++;
			}
		}
		for (; i < m_items.Count; i++)
		{
			m_items.get_Item(i).SetActiveSafely(p2: false);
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
