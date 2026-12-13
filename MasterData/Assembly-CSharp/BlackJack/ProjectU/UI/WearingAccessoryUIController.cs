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

	public void UpdateWearingAccessory(int _1, InstanceBagItem _1)
	{
		m_equipType = (CharacterEquipType)_1;
		if (_1 == null)
		{
			m_equipCtrl.ShowAccessoryInfo(0L);
		}
		else
		{
			m_equipCtrl.ShowAccessoryInfo(_1.InstanceId);
		}
	}

	public void SelectStateSet(bool _1)
	{
		m_equipCtrl.ShowFrame(_1);
	}

	private void OnSlotClick()
	{
		if (EventOnAccessorySlotClick != null)
		{
			EventOnAccessorySlotClick(m_equipType);
		}
	}
}
