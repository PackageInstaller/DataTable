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

	public void Init(bool _1)
	{
		m_scrollItemCtrl.Init(this, _1);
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

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public void RegisterItemGetRewardEvent(Action<int> _1)
	{
		EventOnGetMissionReward = _1;
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateItem(ILBGamePlayerProcessingMissionBase _1)
	{
		m_mission = _1;
		m_missionConfigId = m_mission._0024GBe();
		m_missionInfo = m_mission._0024FBe();
		UpdateInfo();
	}

	public void UpdateItem(ConfigDataMissionInfo _1)
	{
		m_missionInfo = _1;
		m_mission = null;
		m_missionConfigId = m_missionInfo.ID;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		m_titleText.text = ConfigDataUtils._0024kGb(m_missionInfo.TitleStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(m_missionInfo.DescStrKey);
		FillDropItemInfo(GameStaticVar.gamePlayer._0024bSD(m_missionConfigId));
		float num = (float)m_missionInfo._0024Pjb(0) * 1f;
		float num2 = ((m_mission != null) ? ((float)m_mission._0024HBe() * 1f) : num);
		bool flag = m_mission != null && m_mission._0024hBe();
		FillProgressInfo(num2, num, flag, m_mission == null);
	}

	private bool IsEveryDayMissionType()
	{
		if (m_missionInfo.MissionType == MissionType.MissionType_FishDaily)
		{
			return true;
		}
		return false;
	}

	protected virtual void FillDropItemInfo(int _1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1);
		foreach (CommonItemIconUIController rewardItem in m_rewardItemList)
		{
			rewardItem.SetActiveSafely(_1: false);
		}
		if (configDataDropGroupInfo == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
		for (int i = 0; i < _2.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = ((i < m_rewardItemList.Count) ? m_rewardItemList.get_Item(i) : CreateRewardItem(m_rewardItem, i));
			if (commonItemIconUIController != null)
			{
				commonItemIconUIController.SetActiveSafely(_1: true);
				commonItemIconUIController.SetItemInfo(_2.get_Item(i));
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	private CommonItemIconUIController CreateRewardItem(GameObject _1, int _1)
	{
		if (_1 > m_itemDummyList.Count)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(_1);
		gameObject.transform.SetParent(m_itemDummyList.get_Item(_1).transform, worldPositionStays: false);
		CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		if (commonItemIconUIController != null)
		{
			m_rewardItemList.Add(commonItemIconUIController);
			return commonItemIconUIController;
		}
		return null;
	}

	protected virtual void FillProgressInfo(float _1, float _1, bool _1, bool _1)
	{
		m_progessBar.fillAmount = _1 * 1f / _1;
		m_valueText.text = $"<size=40><color=#F19149FF>{_1}</color></size>/{_1}";
		m_valueText.verticalOverflow = VerticalWrapMode.Overflow;
		if (!_1)
		{
			m_getRewardButtonUIState.SetToUIStateExtra(_1 ? "Normal" : "Grey");
			m_getRewardButton.interactable = _1;
		}
		else
		{
			m_getRewardButtonUIState.SetToUIStateExtra("Reached");
			m_getRewardButton.interactable = false;
		}
	}

	private void OnGetRewardItemButtonClick(UIControllerBase _1)
	{
		if (EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(m_missionConfigId);
		}
	}
}
