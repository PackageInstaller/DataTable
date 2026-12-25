using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadLevelItemController : RollScrollItem
{
	public Action<MoziRoadLevelItemController> ItemClickCallback;

	public Action<MoziRoadLevelItemController> ItemSelectCallback;

	private MoziRoadStoryLevelItemData m_data;

	private bool m_isCenter;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BigOrSmall", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bigSmallStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./UnlockGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockTimeObj;

	[AutoBind("./UnlockGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTimeText;

	public MoziRoadStoryLevelItemData Data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemButton.onClick.AddListener(OnItemClick);
	}

	public void Refresh(MoziRoadStoryLevelItemData p1, int p2)
	{
		m_data = p1;
		m_rootStateCtrl.SetToUIStateExtra(GetRootStateName(p1));
		m_bigSmallStateCtrl.SetToUIStateExtra(GetBigSmallStateName(p1));
		m_nameText.text = ConfigDataUtils._0024Shb(p1.levelConfig.NameStrKey);
		if (MoziRoadUtils.IsTimeReach(p1.unlockTime))
		{
			m_unlockTimeObj.SetActiveSafely(p2: false);
			return;
		}
		m_unlockTimeObj.SetActiveSafely(p2: true);
		m_unlockTimeText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziUnlockTimeInfo4), p1.unlockTime.Month, p1.unlockTime.Day);
	}

	public override void SetSelectState(bool p1)
	{
		if (m_isCenter != p1)
		{
			m_isCenter = p1;
			if (p1 && ItemSelectCallback != null)
			{
				ItemSelectCallback(this);
			}
		}
	}

	private string GetRootStateName(MoziRoadStoryLevelItemData p1)
	{
		if (p1 == null)
		{
			return "Lock";
		}
		if (!p1.isUnlock)
		{
			return "Lock";
		}
		if (p1.isCompleted)
		{
			return "Clear";
		}
		return "Normal";
	}

	private string GetBigSmallStateName(MoziRoadStoryLevelItemData p1)
	{
		if (p1 == null || p1.levelConfig == null)
		{
			return "SmallGrey";
		}
		for (int i = 0; i < p1.levelConfig.UnlockUnits.Count; i++)
		{
			if (p1.levelConfig.UnlockUnits.get_Item(i).UnitType == MoziBossUnitType.MoziBossUnitType_Core)
			{
				if (!p1.isUnlock)
				{
					return "BigGrey";
				}
				return "Big";
			}
		}
		if (!p1.isUnlock)
		{
			return "SmallGrey";
		}
		return "Small";
	}

	private void OnItemClick()
	{
		if (!IsInDrag() && ItemClickCallback != null)
		{
			ItemClickCallback(this);
		}
	}
}
