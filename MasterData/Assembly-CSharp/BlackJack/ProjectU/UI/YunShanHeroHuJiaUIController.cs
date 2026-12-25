using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanHeroHuJiaUIController : UIControllerBase
{
	private int m_entryId;

	private IStaticActor m_sActor;

	private ushort m_selectHuJiaSlot;

	private int m_selectHuJiaInstanceId;

	public YunShanHeroInfoHuJiaSlotUIController[] m_slotCtrls = new YunShanHeroInfoHuJiaSlotUIController[2];

	public YunShanHeroInfoHuJiaItemUIController m_bottomHuJiaCtrl;

	private YunShanHeroInfoUIController.HuJiaUIData[] m_slotDatas = new YunShanHeroInfoUIController.HuJiaUIData[2];

	private List<YunShanHeroInfoUIController.HuJiaUIData> m_haveHuJiaDatas;

	private List<YunShanHeroInfoUIController.HuJiaUIData> m_showHuJiaDatas = new List<YunShanHeroInfoUIController.HuJiaUIData>();

	[AutoBind("./EquippedGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipedGroup;

	[AutoBind("./EquippedGroup/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipSlot1;

	[AutoBind("./EquippedGroup/ItemGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipSlot2;

	[AutoBind("./AlreadyHaveGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_haveScrollRect;

	[AutoBind("./AlreadyHaveGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objPool;

	[AutoBind("./AlreadyHaveGroup/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_huJiaPrefab;

	[AutoBind("./AlreadyHaveGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyObj;

	[AutoBind("./BottomPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomRootStateCtrl;

	[AutoBind("./BottomPanel/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomHuJia;

	[AutoBind("./BottomPanel/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bottomHuJiaNameTxt;

	[AutoBind("./BottomPanel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bottomHuJiaDescScrollRect;

	[AutoBind("./BottomPanel/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bottomHuJiaDescTxt;

	[AutoBind("./BottomPanel/ReplaceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bottomReplaceBtn;

	public int charId
	{
		get
		{
			if (m_sActor == null)
			{
				return 0;
			}
			return m_sActor._0024IJC();
		}
	}

	public event Action<int, ushort, int> EventOnEquipHuJia;

	public event Action<int, ushort> EventOnUnequipHuJia;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_bottomReplaceBtn", OnReplaceBtnClick);
		m_bottomHuJiaCtrl = GameObjectUtility.AddControllerToGameObject<YunShanHeroInfoHuJiaItemUIController>(m_bottomHuJia);
		m_slotCtrls[0] = InitSlotCtrl(0, m_equipSlot1);
		m_slotCtrls[1] = InitSlotCtrl(1, m_equipSlot2);
		m_objPool.EventOnPoolObjectCreated += OnHuJiaItemCreate;
		m_objPool.CreatePools();
		m_huJiaPrefab.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		Dispose();
		EventOnEquipHuJia = null;
		EventOnUnequipHuJia = null;
		for (int i = 0; i < m_slotCtrls.Length; i++)
		{
			if (m_slotCtrls[i] != null)
			{
				m_slotCtrls[i].Clear();
			}
		}
	}

	public void Dispose()
	{
		m_sActor = null;
		m_haveHuJiaDatas = null;
		m_selectHuJiaSlot = 0;
		m_selectHuJiaInstanceId = 0;
		if (m_showHuJiaDatas != null)
		{
			m_showHuJiaDatas.Clear();
		}
	}

	public void RefreshView(int p1, IStaticActor p2, List<YunShanHeroInfoUIController.HuJiaUIData> p3, bool p4)
	{
		m_entryId = p1;
		m_sActor = p2;
		m_haveHuJiaDatas = p3;
		UpdateDatas();
		if (p4)
		{
			m_selectHuJiaInstanceId = 0;
			if (m_slotDatas[0] == null)
			{
				m_selectHuJiaSlot = 0;
			}
			else if (m_slotDatas[1] == null)
			{
				m_selectHuJiaSlot = 1;
			}
			else
			{
				m_selectHuJiaSlot = 0;
			}
		}
		RefreshEquiped();
		RefreshListView(p4);
		RefreshReplace();
	}

	private YunShanHeroInfoHuJiaSlotUIController InitSlotCtrl(ushort p1, GameObject p2)
	{
		YunShanHeroInfoHuJiaSlotUIController yunShanHeroInfoHuJiaSlotUIController = GameObjectUtility.AddControllerToGameObject<YunShanHeroInfoHuJiaSlotUIController>(p2);
		yunShanHeroInfoHuJiaSlotUIController.itemIndex = p1;
		yunShanHeroInfoHuJiaSlotUIController.EventOnItemClick += OnTopSlotClick;
		yunShanHeroInfoHuJiaSlotUIController.EventOnUnequipBtnClick += OnTopSlotUnequip;
		return yunShanHeroInfoHuJiaSlotUIController;
	}

	private void RefreshEquiped()
	{
		for (ushort num = 0; num < m_slotCtrls.Length; num++)
		{
			m_slotCtrls[num].RefreshView(num, m_entryId, m_slotDatas[num]);
			m_slotCtrls[num].SetSelect(num == m_selectHuJiaSlot);
		}
	}

	private void RefreshListView(bool p1 = true)
	{
		m_haveScrollRect.totalCount = m_showHuJiaDatas.Count;
		m_haveScrollRect.RefillCells((!p1) ? m_haveScrollRect.StartItemIndex : 0, p1);
		m_emptyObj.SetActiveSafely(m_showHuJiaDatas.Count < 1);
	}

	private void RefreshReplace()
	{
		YunShanHeroInfoUIController.HuJiaUIData huJiaUIData = null;
		if (m_selectHuJiaInstanceId > 0)
		{
			huJiaUIData = m_showHuJiaDatas.Find((YunShanHeroInfoUIController.HuJiaUIData p1) => p1.instanceId == m_selectHuJiaInstanceId);
		}
		if (huJiaUIData != null && huJiaUIData.guardInfo != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(huJiaUIData.huJiaId);
			ConfigDataYunShanGuardInfo configDataYunShanGuardInfo = ConfigDataLoader.Instance.GetConfigDataYunShanGuardInfo(huJiaUIData.huJiaId);
			m_bottomRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_bottomHuJiaNameTxt.text = ((configDataItemInfo != null) ? configDataItemInfo.ItemName : "");
			m_bottomHuJiaDescTxt.text = ((configDataYunShanGuardInfo != null) ? configDataYunShanGuardInfo.BuffDesc : "");
			m_bottomHuJiaDescScrollRect.verticalNormalizedPosition = 1f;
			m_bottomHuJiaCtrl.RefreshView(huJiaUIData.huJiaId, huJiaUIData.guardInfo.CharId, huJiaUIData.guardInfo.InstanceId);
		}
		else
		{
			m_bottomRootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
		}
	}

	private void OnTopSlotClick(YunShanHeroInfoHuJiaSlotUIController p1)
	{
		if (!(p1 == null))
		{
			m_selectHuJiaSlot = p1.itemIndex;
			RefreshEquiped();
		}
	}

	private void OnTopSlotUnequip(YunShanHeroInfoHuJiaSlotUIController p1)
	{
		if (!(p1 == null) && EventOnUnequipHuJia != null)
		{
			EventOnUnequipHuJia(p1.Data.charId, p1.itemIndex);
		}
	}

	private void OnHuJiaItemCreate(string p1, GameObject p2)
	{
		YunShanHeroInfoHuJiaItemUIController yunShanHeroInfoHuJiaItemUIController = GameObjectUtility.AddControllerToGameObject<YunShanHeroInfoHuJiaItemUIController>(p2);
		yunShanHeroInfoHuJiaItemUIController.EventOnItemUpdate += OnHuJiaItemUpdate;
		yunShanHeroInfoHuJiaItemUIController.EventOnItemClick += OnHuJiaItemClick;
	}

	private void OnHuJiaItemUpdate(YunShanHeroInfoHuJiaItemUIController p1)
	{
		if ((bool)p1)
		{
			YunShanHeroInfoUIController.HuJiaUIData valueSafely = m_showHuJiaDatas.GetValueSafely(p1.ItemIndex);
			p1.RefreshView(valueSafely.huJiaId, valueSafely.charId, valueSafely.instanceId);
			p1.SetSelect(valueSafely.instanceId == m_selectHuJiaInstanceId);
		}
	}

	private void OnHuJiaItemClick(YunShanHeroInfoHuJiaItemUIController p1)
	{
		if (!(p1 == null))
		{
			m_selectHuJiaInstanceId = p1.InstanceId;
			RefreshListView(p1: false);
			RefreshReplace();
		}
	}

	private void OnReplaceBtnClick(UIControllerBase p1)
	{
		if (EventOnEquipHuJia != null)
		{
			YunShanHeroInfoUIController.HuJiaUIData huJiaUIData = m_showHuJiaDatas.Find((YunShanHeroInfoUIController.HuJiaUIData huJiaUIData2) => huJiaUIData2.instanceId == m_selectHuJiaInstanceId);
			if (huJiaUIData != null && huJiaUIData.guardInfo != null)
			{
				EventOnEquipHuJia(charId, m_selectHuJiaSlot, huJiaUIData.guardInfo.InstanceId);
			}
		}
	}

	private void UpdateDatas()
	{
		for (int i = 0; i < m_slotDatas.Length; i++)
		{
			m_slotDatas[i] = null;
		}
		int num = charId;
		YunShanUIUtility.GetGuardInfo(m_entryId, num, out var p, out var p2);
		m_showHuJiaDatas.Clear();
		if (m_haveHuJiaDatas != null)
		{
			for (int j = 0; j < m_haveHuJiaDatas.Count; j++)
			{
				YunShanHeroInfoUIController.HuJiaUIData huJiaUIData = m_haveHuJiaDatas.get_Item(j);
				if (huJiaUIData == null || huJiaUIData.guardInfo == null)
				{
					continue;
				}
				if (num == huJiaUIData.guardInfo.CharId)
				{
					if (p != null && huJiaUIData.instanceId == p.InstanceId)
					{
						m_slotDatas[0] = huJiaUIData;
					}
					else if (p2 != null && huJiaUIData.instanceId == p2.InstanceId)
					{
						m_slotDatas[1] = huJiaUIData;
					}
				}
				else
				{
					m_showHuJiaDatas.Add(huJiaUIData);
				}
			}
		}
		m_showHuJiaDatas.Sort(HuJiaDataSorter);
	}

	private int HuJiaDataSorter(YunShanHeroInfoUIController.HuJiaUIData p1, YunShanHeroInfoUIController.HuJiaUIData p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		if (p1.sort != p2.sort)
		{
			return p2.sort - p1.sort;
		}
		return p1.huJiaId - p2.huJiaId;
	}
}
