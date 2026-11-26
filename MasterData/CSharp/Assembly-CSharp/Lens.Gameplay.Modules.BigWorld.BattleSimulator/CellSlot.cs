using System;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellSlot : MonoBehaviour
{
	public enum CellSLotType
	{
		Hero,
		Pet
	}

	public struct CellSlotData
	{
		public int slotIndex;

		public CellSLotType cellSLotType;

		public int id;
	}

	public GameObject goList;

	public LTextMeshProUGUI txtSelect;

	public LImage imgSelect;

	public GameObject goArrowOpen;

	public GameObject goArrowClose;

	public LButton onClick;

	protected Action<int> m_itemCallClickBack;

	protected CellSlotData m_slotData;

	public LList slotSelectList;

	public void SetData(CellSlotData data)
	{
		m_slotData = data;
		OnSetData();
	}

	protected virtual void OnSetData()
	{
	}

	protected virtual void OnEnable()
	{
		goList.SetActive(value: false);
		onClick.onClick.AddListener(OnClickDown);
		m_itemCallClickBack = (Action<int>)Delegate.Combine(m_itemCallClickBack, new Action<int>(OnItemClickCallBack));
		goArrowClose.SetActive(!goList.activeSelf);
		goArrowOpen.SetActive(goList.activeSelf);
	}

	protected virtual void OnItemClickCallBack(int templateId)
	{
		m_slotData.id = templateId;
	}

	protected virtual void OnClickDown()
	{
		goList.SetActive(!goList.activeSelf);
		goArrowClose.SetActive(!goList.activeSelf);
		goArrowOpen.SetActive(goList.activeSelf);
	}

	protected virtual void OnDisable()
	{
		onClick.onClick.RemoveListener(OnClickDown);
		m_itemCallClickBack = (Action<int>)Delegate.Remove(m_itemCallClickBack, new Action<int>(OnItemClickCallBack));
	}
}
