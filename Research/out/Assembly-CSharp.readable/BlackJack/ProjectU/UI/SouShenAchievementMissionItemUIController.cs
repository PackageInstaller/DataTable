using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenAchievementMissionItemUIController : UIControllerBase
{
	protected int m_missionConfigId;

	protected ConfigDataMissionInfo m_missionInfo;

	protected ILBGamePlayerProcessingMissionBase m_mission;

	protected Action<int> EventOnGetMissionReward;

	protected GameObject m_rewardItem;

	protected List<CommonItemIconUIController> m_rewardItemList = new List<CommonItemIconUIController>();

	protected List<GameObject> m_itemDummyList = new List<GameObject>();

	[AutoBind("./PasteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getRewardButton;

	[AutoBind("./PasteButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getRewardButtonUIState;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./TitleGroup/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progessBar;

	[AutoBind("./WinPointGroup/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./IconGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroupRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	public void Init(bool p1)
	{
		m_scrollItemCtrl.Init(this, p1);
		foreach (GameObject child in m_itemGroupRoot.GetChildren())
		{
			m_itemDummyList.Add(child.FindChild("ItemDummy"));
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		CreateRewardItem(asset, 0);
		m_rewardItem = asset;
		m_getRewardButton.OnClick.AddListener(() =>
		{
			OnGetRewardItemButtonClick(this);
		});
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public void RegisterItemGetRewardEvent(Action<int> p1)
	{
		EventOnGetMissionReward = p1;
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateItem(ILBGamePlayerProcessingMissionBase p1)
	{
		m_mission = p1;
		m_missionConfigId = m_mission._0024Hje();
		m_missionInfo = m_mission._0024Gje();
		UpdateInfo();
	}

	public void UpdateItem(ConfigDataMissionInfo p1)
	{
		m_missionInfo = p1;
		m_mission = null;
		m_missionConfigId = m_missionInfo.ID;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		m_titleText.text = ConfigDataUtils._0024Shb(m_missionInfo.TitleStrKey);
		m_descText.text = ConfigDataUtils._0024Shb(m_missionInfo.DescStrKey);
		FillDropItemInfo(GameStaticVar.gamePlayer._0024UYD(m_missionConfigId));
		float num = (float)m_missionInfo._0024zJb(0) * 1f;
		float p = ((m_mission != null) ? ((float)m_mission._0024Ije() * 1f) : num);
		bool p2 = m_mission != null && m_mission._0024ije();
		FillProgressInfo(p, num, p2, m_mission == null);
	}

	private bool IsEveryDayMissionType()
	{
		if (m_missionInfo.MissionType == MissionType.MissionType_FishDaily)
		{
			return true;
		}
		return false;
	}

	protected virtual void FillDropItemInfo(int p1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1);
		foreach (CommonItemIconUIController rewardItem in m_rewardItemList)
		{
			rewardItem.SetActiveSafely(p2: false);
		}
		if (configDataDropGroupInfo == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
		for (int i = 0; i < p2.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = ((i < m_rewardItemList.Count) ? m_rewardItemList.get_Item(i) : CreateRewardItem(m_rewardItem, i));
			if (commonItemIconUIController != null)
			{
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(p2.get_Item(i));
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	private CommonItemIconUIController CreateRewardItem(GameObject p1, int p2)
	{
		if (p2 > m_itemDummyList.Count)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(p1);
		gameObject.transform.SetParent(m_itemDummyList.get_Item(p2).transform, worldPositionStays: false);
		CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		if (commonItemIconUIController != null)
		{
			m_rewardItemList.Add(commonItemIconUIController);
			return commonItemIconUIController;
		}
		return null;
	}

	protected virtual void FillProgressInfo(float p1, float p2, bool p3, bool p4)
	{
		m_progessBar.fillAmount = p1 * 1f / p2;
		m_valueText.text = $"<size=40><color=#F19149FF>{p1}</color></size>/{p2}";
		m_valueText.verticalOverflow = VerticalWrapMode.Overflow;
		if (!p4)
		{
			m_getRewardButtonUIState.SetToUIStateExtra(p3 ? "Normal" : "Grey");
			m_getRewardButton.interactable = p3;
		}
		else
		{
			m_getRewardButtonUIState.SetToUIStateExtra("Reached");
			m_getRewardButton.interactable = false;
		}
	}

	private void OnGetRewardItemButtonClick(UIControllerBase p1)
	{
		if (EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(m_missionConfigId);
		}
	}
}
