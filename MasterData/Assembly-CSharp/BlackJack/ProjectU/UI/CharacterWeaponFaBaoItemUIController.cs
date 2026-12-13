using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterWeaponFaBaoItemUIController : UIControllerBase
{
	public Action<CharacterWeaponFaBaoItemUIController> EventOnItemUpdate;

	public Action EventOnRefreshSelectSlot;

	public Action<FaBaoActor, int> EventOnShowFaBaoTip;

	public Action<int, FaBaoActor, int> EventOnCharUnuseFaBao;

	private int m_itemIndex;

	private StaticActor m_forActor;

	private CharacterWeaponUseFaBaoUIController.FaBaoUIData m_data;

	private List<FaBaoFuMoSlotUIData> m_slotDatas = new List<FaBaoFuMoSlotUIData>(3);

	private CharacterWeaponFaBaoItemSlotUIController[] m_slotCtrls = new CharacterWeaponFaBaoItemSlotUIController[3];

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_faBaoIconBtn;

	[AutoBind("./IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_faBaoIconImg;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotPrefab;

	public int ItemIndex => m_itemIndex;

	public CharacterWeaponUseFaBaoUIController.FaBaoUIData Data => m_data;

	public int FaBaoId
	{
		get
		{
			if (m_data == null)
			{
				return 0;
			}
			return m_data.fabaoId;
		}
	}

	public FaBaoActor fabaoActor
	{
		get
		{
			if (m_data == null)
			{
				return null;
			}
			return m_data.fabaoActor;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_faBaoIconBtn", OnFaBaoIconClick);
		GetComponent<PoolObject>().EventOnScrollCellIndex += ScrollCellIndex;
		CreateSlotCtrls();
	}

	public override void Clear()
	{
		base.Clear();
		EventOnItemUpdate = null;
		EventOnRefreshSelectSlot = null;
		EventOnShowFaBaoTip = null;
		EventOnCharUnuseFaBao = null;
		m_data = null;
		m_forActor = null;
		m_slotDatas.Clear();
		for (int i = 0; i < m_slotCtrls.Length; i++)
		{
			if (m_slotCtrls[i] != null)
			{
				m_slotCtrls[i].Clear();
			}
		}
	}

	public void Refresh(CharacterWeaponUseFaBaoUIController.FaBaoUIData _1, StaticActor _1)
	{
		m_data = _1;
		m_forActor = _1;
		UpdateData();
		RefreshFaBao();
		RefreshSlots();
		RefreshSelectSlot();
	}

	public void RefreshSelectSlot()
	{
		if (m_data == null || m_data.fabaoId == 0 || m_data.fabaoId != CharacterWeaponUseFaBaoUIController.s_selectedFaBaoId)
		{
			for (int i = 0; i < m_slotCtrls.Length; i++)
			{
				m_slotCtrls[i].SetSelect(_1: false);
			}
		}
		else
		{
			for (int j = 0; j < m_slotCtrls.Length; j++)
			{
				m_slotCtrls[j].SetSelect(j == CharacterWeaponUseFaBaoUIController.s_selectedFaBaoSlotIndex);
			}
		}
	}

	private void RefreshFaBao()
	{
		if (m_data != null && m_data.fabaoCfg != null)
		{
			m_faBaoIconImg.sprite = AssetUtility.GetSprite(m_data.fabaoCfg.SmallIcon);
		}
		else
		{
			m_faBaoIconImg.sprite = null;
		}
	}

	private void RefreshSlots()
	{
		bool flag = m_data != null && FaBaoUtility.IsFaBaoFuMoForCareerOk(m_data.fabaoId, m_forActor);
		for (int i = 0; i < m_slotCtrls.Length; i++)
		{
			if (i < m_slotDatas.Count)
			{
				m_slotCtrls[i].Refresh(m_slotDatas.get_Item(i), flag);
			}
			else
			{
				m_slotCtrls[i].Refresh(null, flag);
			}
		}
	}

	private void ScrollCellIndex(int _1)
	{
		m_itemIndex = _1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}

	private void OnFaBaoIconClick(UIControllerBase _1)
	{
		UpdateSelectSlot(FaBaoId, -1);
		ShowFaBaoTip(0);
	}

	private void OnEventSlotClick(CharacterWeaponFaBaoItemSlotUIController _1)
	{
		if (_1.Index >= 0 && _1.Index < m_slotDatas.Count)
		{
			if (m_slotDatas.get_Item(_1.Index).state != FaBaoFuMoSlotState.Locked)
			{
				UpdateSelectSlot(FaBaoId, _1.Index);
				ShowFaBaoTip(GetSlotId(_1.Index));
			}
		}
		else
		{
			UpdateSelectSlot(FaBaoId, _1.Index);
			ShowFaBaoTip(GetSlotId(_1.Index));
		}
	}

	private void OnEventSlotAddClick(CharacterWeaponFaBaoItemSlotUIController _1)
	{
		UpdateSelectSlot(FaBaoId, _1.Index);
		ShowFaBaoTip(GetSlotId(_1.Index));
	}

	private void OnEventSlotClearClick(CharacterWeaponFaBaoItemSlotUIController _1)
	{
		UpdateSelectSlot(FaBaoId, _1.Index);
		if (EventOnCharUnuseFaBao != null)
		{
			int slotId = GetSlotId(_1.Index);
			FaBaoActor faBaoActor = fabaoActor;
			int arg = faBaoActor?.FaBaoEnchantSlotGetEnchantEx(slotId) ?? 0;
			EventOnCharUnuseFaBao(arg, faBaoActor, slotId);
		}
	}

	private void CreateSlotCtrls()
	{
		for (int i = 1; i < 3; i++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_slotPrefab, transform);
			m_slotCtrls[i] = CreateSlotCtrl(gameObject, i);
		}
		m_slotCtrls[0] = CreateSlotCtrl(m_slotPrefab, 0);
	}

	private CharacterWeaponFaBaoItemSlotUIController CreateSlotCtrl(GameObject _1, int _1)
	{
		CharacterWeaponFaBaoItemSlotUIController characterWeaponFaBaoItemSlotUIController = GameObjectUtility.AddControllerToGameObject<CharacterWeaponFaBaoItemSlotUIController>(_1);
		characterWeaponFaBaoItemSlotUIController.Init(_1);
		characterWeaponFaBaoItemSlotUIController.EventOnClick += OnEventSlotClick;
		characterWeaponFaBaoItemSlotUIController.EventOnAddClick += OnEventSlotAddClick;
		characterWeaponFaBaoItemSlotUIController.EventOnClearClick += OnEventSlotClearClick;
		return characterWeaponFaBaoItemSlotUIController;
	}

	private void UpdateData()
	{
		if (m_data == null)
		{
			m_slotDatas.Clear();
		}
		else
		{
			FaBaoUtility.GetFaBaoFuMoSlotDatas(m_data.fabaoId, m_slotDatas);
		}
	}

	private void UpdateSelectSlot(int _1, int _1)
	{
		if (_1 != CharacterWeaponUseFaBaoUIController.s_selectedFaBaoId || _1 != CharacterWeaponUseFaBaoUIController.s_selectedFaBaoSlotIndex)
		{
			CharacterWeaponUseFaBaoUIController.s_selectedFaBaoId = _1;
			CharacterWeaponUseFaBaoUIController.s_selectedFaBaoSlotIndex = _1;
			if (EventOnRefreshSelectSlot != null)
			{
				EventOnRefreshSelectSlot();
			}
		}
	}

	private void ShowFaBaoTip(int _1)
	{
		if (EventOnShowFaBaoTip != null && m_data != null && m_data.fabaoActor != null)
		{
			EventOnShowFaBaoTip(m_data.fabaoActor, _1);
		}
	}

	private int GetSlotId(int _1)
	{
		if (_1 >= 0 && _1 < m_slotDatas.Count)
		{
			return m_slotDatas.get_Item(_1).slotId;
		}
		return 0;
	}
}
