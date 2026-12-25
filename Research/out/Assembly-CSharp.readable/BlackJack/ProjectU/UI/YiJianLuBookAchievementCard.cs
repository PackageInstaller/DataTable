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

	public void Inflate(ILBGamePlayerProcessingMissionBase p1)
	{
		MissionBO = p1;
		MissionConfig = p1._0024Gje();
		MissionConfigId = p1._0024Gje().ID;
		InflateCommon();
	}

	public void Inflate(ConfigDataMissionInfo p1)
	{
		MissionBO = null;
		MissionConfig = p1;
		MissionConfigId = p1.ID;
		InflateCommon();
	}

	private void InflateCommon()
	{
		SetTitle(ConfigDataUtils._0024Shb(MissionConfig.TitleStrKey));
		SetDescription(ConfigDataUtils._0024Shb(MissionConfig.DescStrKey));
		int num = MissionConfig._0024zJb(0);
		int num2 = ((MissionBO != null) ? MissionBO._0024Ije() : num);
		SetProgressBar(1f * (float)num2 / (float)num);
		SetNumber(num2, num);
		GetRewardState getRewardButtonState = GetRewardState.AlreadyGot;
		if (MissionBO != null)
		{
			getRewardButtonState = (MissionBO._0024ije() ? GetRewardState.EnableGet : GetRewardState.DisableGet);
		}
		SetGetRewardButtonState(getRewardButtonState);
		FillRewardItems(GameStaticVar.gamePlayer._0024UYD(MissionConfigId));
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		if (!p1)
		{
			MissionBO = null;
			MissionConfig = null;
			MissionConfigId = -1;
			SetGetRewardButtonClickListener(null);
		}
	}

	public void SetTitle(string p1)
	{
		m_txtTitle.SetTextSafely(p1);
	}

	public void SetDescription(string p1)
	{
		m_txtDesc.SetTextSafely(p1);
	}

	public void SetProgressBar(float p1)
	{
		m_imgProcessBar.SetFillAmountSafely(Mathf.Clamp01(p1));
	}

	public void SetNumber(int p1, int p2)
	{
		m_txtProgressNumber.supportRichText = true;
		m_txtProgressNumber.SetTextSafely($"<size=40><color=#F19149FF>{p1}</color></size>/{p2}");
	}

	public void SetGetRewardButtonClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnGetReward", p1);
	}

	public void SetGetRewardButtonState(GetRewardState p1)
	{
		switch (p1)
		{
		case GetRewardState.DisableGet:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Grey");
			m_btnGetRewardStateCtrl.SetActiveSafely(p2: true);
			m_alreadyGotReward.SetActiveSafely(p2: false);
			break;
		case GetRewardState.EnableGet:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Normal");
			m_btnGetRewardStateCtrl.SetActiveSafely(p2: true);
			m_alreadyGotReward.SetActiveSafely(p2: false);
			break;
		case GetRewardState.AlreadyGot:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Grey");
			m_btnGetRewardStateCtrl.SetActiveSafely(p2: false);
			m_alreadyGotReward.SetActiveSafely(p2: true);
			break;
		}
	}

	public void FillRewardItems(int p1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
		int num = p2?.Count ?? 0;
		for (int i = 0; i < num && i < m_rewardItemDummyPoints.Count; i++)
		{
			BagItem bagItem = p2.get_Item(i);
			bool flag = !m_rewardItems.IsIndexValid(i);
			RectTransform rectTransform = m_rewardItemDummyPoints.get_Item(i);
			CommonItemIconUIController commonItemIconUIController;
			if (flag)
			{
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(rectTransform, bagItem, p3: true, p4: true);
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
