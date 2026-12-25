using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WearingAccessoryUIController : UIControllerBase
{
	private CharacterEquipType m_equipType;

	private CharacterEquipmentItemUIController m_equipCtrl;

	[AutoBind("./EquipItemDummy/EquipItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_equipRoot;

	public event Action<CharacterEquipType> EventOnAccessorySlotClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_equipCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentItemUIController>(m_equipRoot);
		m_equipCtrl.BindFields();
		m_equipCtrl.m_stateBtn.onClick.AddListener(OnSlotClick);
	}

	public void UpdateWearingAccessory(int p1, InstanceBagItem p2)
	{
		m_equipType = (CharacterEquipType)p1;
		if (p2 == null)
		{
			m_equipCtrl.ShowAccessoryInfo(0L);
		}
		else
		{
			m_equipCtrl.ShowAccessoryInfo(p2.InstanceId);
		}
	}

	public void SelectStateSet(bool p1)
	{
		m_equipCtrl.ShowFrame(p1);
	}

	private void OnSlotClick()
	{
		if (EventOnAccessorySlotClick != null)
		{
			EventOnAccessorySlotClick(m_equipType);
		}
	}
}
