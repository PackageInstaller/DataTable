using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBVBeastPlateUIItemInFormation : UIControllerBase
{
	public SBSectHuanShouPrefabInstance m_huanShouPrefabInstance;

	public List<SBBeasPlateSlotUI> m_beasPlateSlotList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootUIState;

	[AutoBind("./Root/CenterSlot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_centerSlot;

	[AutoBind("./Root/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot1;

	[AutoBind("./Root/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot2;

	[AutoBind("./Root/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot3;

	[AutoBind("./Root/Slot4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState.SetToUIStateExtra("Small");
		m_rootUIState.SetToUIStateExtra("Battle");
		m_beasPlateSlotList = new List<SBBeasPlateSlotUI>
		{
			GameObjectUtility.AddControllerToGameObject<SBBeasPlateSlotUI>(m_centerSlot),
			GameObjectUtility.AddControllerToGameObject<SBBeasPlateSlotUI>(m_slot1),
			GameObjectUtility.AddControllerToGameObject<SBBeasPlateSlotUI>(m_slot2),
			GameObjectUtility.AddControllerToGameObject<SBBeasPlateSlotUI>(m_slot3),
			GameObjectUtility.AddControllerToGameObject<SBBeasPlateSlotUI>(m_slot4)
		};
	}

	public void RefreshUI(SBSectHuanShouPrefabInstance _1)
	{
		m_huanShouPrefabInstance = _1;
		List<SBSectHuanShouCrystalInstance> list = m_huanShouPrefabInstance._0024Rme();
		for (int i = 0; i < m_beasPlateSlotList.Count; i++)
		{
			m_beasPlateSlotList.get_Item(i).RefreshUI(list.get_Item(i));
		}
	}
}
