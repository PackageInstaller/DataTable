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

	public void Refresh(MoziRoadStoryLevelItemData _1, int _1)
	{
		m_data = _1;
		m_rootStateCtrl.SetToUIStateExtra(GetRootStateName(_1));
		m_bigSmallStateCtrl.SetToUIStateExtra(GetBigSmallStateName(_1));
		m_nameText.text = ConfigDataUtils._0024kGb(_1.levelConfig.NameStrKey);
		if (MoziRoadUtils.IsTimeReach(_1.unlockTime))
		{
			m_unlockTimeObj.SetActiveSafely(_1: false);
			return;
		}
		m_unlockTimeObj.SetActiveSafely(_1: true);
		m_unlockTimeText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MoziUnlockTimeInfo4), _1.unlockTime.Month, _1.unlockTime.Day);
	}

	public override void SetSelectState(bool _1)
	{
		if (m_isCenter != _1)
		{
			m_isCenter = _1;
			if (_1 && ItemSelectCallback != null)
			{
				ItemSelectCallback(this);
			}
		}
	}

	private string GetRootStateName(MoziRoadStoryLevelItemData _1)
	{
		if (_1 == null)
		{
			return "Lock";
		}
		if (!_1.isUnlock)
		{
			return "Lock";
		}
		if (_1.isCompleted)
		{
			return "Clear";
		}
		return "Normal";
	}

	private string GetBigSmallStateName(MoziRoadStoryLevelItemData _1)
	{
		if (_1 == null || _1.levelConfig == null)
		{
			return "SmallGrey";
		}
		for (int i = 0; i < _1.levelConfig.UnlockUnits.Count; i++)
		{
			if (_1.levelConfig.UnlockUnits.get_Item(i).UnitType == MoziBossUnitType.MoziBossUnitType_Core)
			{
				if (!_1.isUnlock)
				{
					return "BigGrey";
				}
				return "Big";
			}
		}
		if (!_1.isUnlock)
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
