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

public class YiJianLuBookAchievementCard : UIControllerBase
{
	public enum GetRewardState
	{
		DisableGet,
		EnableGet,
		AlreadyGot
	}

	private List<RectTransform> m_rewardItemDummyPoints;

	private List<CommonItemIconUIController> m_rewardItems;

	[AutoBind("./Detail/Title", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./Detail/ItemGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyGroup;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPoint1;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPoint2;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPoint3;

	[AutoBind("./Detail/Info/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc;

	[AutoBind("./Detail/Info/ExpImage/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgProcessBar;

	[AutoBind("./Detail/Info/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProgressNumber;

	[AutoBind("./Detail/Info/GetRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnGetRewardStateCtrl;

	[AutoBind("./Detail/Info/GetRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGetReward;

	[AutoBind("./Detail/Info/AlredayTaken", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_alreadyGotReward;

	public ILBGamePlayerProcessingMissionBase MissionBO { get; private set; }

	public ConfigDataMissionInfo MissionConfig { get; private set; }

	public int MissionConfigId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	private void InitViews()
	{
		m_rewardItemDummyPoints = new List<RectTransform> { m_dummyPoint1, m_dummyPoint2, m_dummyPoint3 };
		m_rewardItems = new List<CommonItemIconUIController>();
		for (int i = 0; i < m_rewardItemDummyPoints.Count; i++)
		{
			RectTransform rectTransform = m_rewardItemDummyPoints.get_Item(i);
			int childCount = rectTransform.childCount;
			for (int j = 0; j < childCount; j++)
			{
				Transform child = rectTransform.GetChild(j);
				CommonItemIconUIController component = child.gameObject.GetComponent<CommonItemIconUIController>();
				if (component != null)
				{
					if (component.m_iconNumText != null)
					{
						component.SetItemCountStr(string.Empty);
					}
					if (j == 0)
					{
						m_rewardItems.Add(component);
					}
				}
				child.gameObject.SetActive(value: false);
			}
		}
	}

	public void Inflate(ILBGamePlayerProcessingMissionBase _1)
	{
		MissionBO = _1;
		MissionConfig = _1._0024FBe();
		MissionConfigId = _1._0024FBe().ID;
		InflateCommon();
	}

	public void Inflate(ConfigDataMissionInfo _1)
	{
		MissionBO = null;
		MissionConfig = _1;
		MissionConfigId = _1.ID;
		InflateCommon();
	}

	private void InflateCommon()
	{
		SetTitle(ConfigDataUtils._0024kGb(MissionConfig.TitleStrKey));
		SetDescription(ConfigDataUtils._0024kGb(MissionConfig.DescStrKey));
		int num = MissionConfig._0024Pjb(0);
		int num2 = ((MissionBO != null) ? MissionBO._0024HBe() : num);
		SetProgressBar(1f * (float)num2 / (float)num);
		SetNumber(num2, num);
		GetRewardState getRewardButtonState = GetRewardState.AlreadyGot;
		if (MissionBO != null)
		{
			getRewardButtonState = (MissionBO._0024hBe() ? GetRewardState.EnableGet : GetRewardState.DisableGet);
		}
		SetGetRewardButtonState(getRewardButtonState);
		FillRewardItems(GameStaticVar.gamePlayer._0024bSD(MissionConfigId));
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (!_1)
		{
			MissionBO = null;
			MissionConfig = null;
			MissionConfigId = -1;
			SetGetRewardButtonClickListener(null);
		}
	}

	public void SetTitle(string _1)
	{
		m_txtTitle.SetTextSafely(_1);
	}

	public void SetDescription(string _1)
	{
		m_txtDesc.SetTextSafely(_1);
	}

	public void SetProgressBar(float _1)
	{
		m_imgProcessBar.SetFillAmountSafely(Mathf.Clamp01(_1));
	}

	public void SetNumber(int _1, int _1)
	{
		m_txtProgressNumber.supportRichText = true;
		m_txtProgressNumber.SetTextSafely($"<size=40><color=#F19149FF>{_1}</color></size>/{_1}");
	}

	public void SetGetRewardButtonClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnGetReward", _1);
	}

	public void SetGetRewardButtonState(GetRewardState _1)
	{
		switch (_1)
		{
		case GetRewardState.DisableGet:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Grey");
			m_btnGetRewardStateCtrl.SetActiveSafely(_1: true);
			m_alreadyGotReward.SetActiveSafely(_1: false);
			break;
		case GetRewardState.EnableGet:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Normal");
			m_btnGetRewardStateCtrl.SetActiveSafely(_1: true);
			m_alreadyGotReward.SetActiveSafely(_1: false);
			break;
		case GetRewardState.AlreadyGot:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Grey");
			m_btnGetRewardStateCtrl.SetActiveSafely(_1: false);
			m_alreadyGotReward.SetActiveSafely(_1: true);
			break;
		}
	}

	public void FillRewardItems(int _1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
		int num = _2?.Count ?? 0;
		for (int i = 0; i < num && i < m_rewardItemDummyPoints.Count; i++)
		{
			BagItem bagItem = _2.get_Item(i);
			bool flag = !m_rewardItems.IsIndexValid(i);
			RectTransform rectTransform = m_rewardItemDummyPoints.get_Item(i);
			CommonItemIconUIController commonItemIconUIController;
			if (flag)
			{
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(rectTransform, bagItem, true, true);
				m_rewardItems.Add(commonItemIconUIController);
			}
			else
			{
				commonItemIconUIController = m_rewardItems.get_Item(i);
			}
			commonItemIconUIController.transform.SetParent(rectTransform, worldPositionStays: false);
			commonItemIconUIController.gameObject.SetActive(value: true);
			commonItemIconUIController.SetItemInfo(bagItem);
			if (!flag)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
		for (int j = num; j < m_rewardItems.Count; j++)
		{
			m_rewardItems.get_Item(j).gameObject.SetActive(value: false);
		}
	}
}
