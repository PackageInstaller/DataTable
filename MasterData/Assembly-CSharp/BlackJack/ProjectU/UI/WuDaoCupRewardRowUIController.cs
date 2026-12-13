using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupRewardRowUIController : UIControllerBase
{
	private readonly List<WuDaoCupRewardSlotUIController> m_slotCtrlList = new List<WuDaoCupRewardSlotUIController>();

	[AutoBind("./TitleLevel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	[AutoBind("./RewardGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1Root;

	[AutoBind("./RewardGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item2Root;

	[AutoBind("./RewardGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item3Root;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AddSlotController(m_item1Root);
		AddSlotController(m_item2Root);
		AddSlotController(m_item3Root);
	}

	public void UpdateRow(WuDaoCupRewardRowData _1)
	{
		if (_1 == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		SetProsperityState(_1.ProsperityConfig);
		for (int i = 0; i < m_slotCtrlList.Count; i++)
		{
			bool flag = i < _1.RewardSlots.Count;
			m_slotCtrlList.get_Item(i).SetActiveSafely(flag);
			if (flag)
			{
				m_slotCtrlList.get_Item(i).UpdateSlot(_1.RewardSlots.get_Item(i));
			}
		}
	}

	private void AddSlotController(GameObject _1)
	{
		if (!(_1 == null))
		{
			WuDaoCupRewardSlotUIController item = GameObjectUtility.AddControllerToGameObject<WuDaoCupRewardSlotUIController>(_1);
			m_slotCtrlList.Add(item);
		}
	}

	private void SetProsperityState(ConfigDataWuDaoCupProsperityInfo _1)
	{
		if (!(m_titleStateCtrl == null) && _1 != null)
		{
			int num = _1.Level;
			if (num <= 0)
			{
				num = 1;
			}
			if (num > 6)
			{
				num = 6;
			}
			m_titleStateCtrl.SetToUIStateExtra($"Title_{num:00}", true);
		}
	}
}
