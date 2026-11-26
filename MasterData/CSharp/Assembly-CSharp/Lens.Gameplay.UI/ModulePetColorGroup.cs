using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModulePetColorGroup : UIModule
{
	private const string ON_CLICK_BTN = "onClickBtn";

	private const string ACTIVE_LIST = "activeList";

	private const string LIST_COLOR = "listColor";

	private const string COL_COUNT = "colCount";

	private LButtonBinderWrap<UnityAction> m_onClickBtn;

	private GameObjectBinderWrapBool m_activeList;

	private LListBinderModuleWrap<CellPetColorItem> m_listColor;

	private int m_petId;

	private int m_colCount;

	private readonly List<int> m_colorIdList = new List<int>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickBtn = new LButtonBinderWrap<UnityAction>("onClickBtn", bind);
		m_activeList = new GameObjectBinderWrapBool("activeList", bind);
		m_listColor = new LListBinderModuleWrap<CellPetColorItem>("listColor", bind, this);
		m_colCount = bind.GetBindIntValue("colCount");
	}

	public override void Created()
	{
		m_listColor.SetOnAddAction(OnListItemAdd);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		MJLog.LogError("ModulePetColorGroup.OnPreOpen");
		m_onClickBtn.Add = OnClickBtn;
	}

	public override void OnClose()
	{
		m_onClickBtn.Remove = OnClickBtn;
		base.OnClose();
	}

	public override void SetOptions(UIModuleOptions targetOptions)
	{
		base.SetOptions(targetOptions);
		MJLog.LogError("ModulePetColorGroup.SetOptions: {0}", targetOptions);
		if (options is ModulePetColorGroupParam modulePetColorGroupParam)
		{
			m_petId = modulePetColorGroupParam.petId;
		}
	}

	private void OnClickBtn()
	{
		if (!m_activeList.Value)
		{
			if (m_colorIdList.Count > 0)
			{
				m_activeList.Value = true;
			}
			else
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("module_pet_color_no_star_color"));
			}
		}
		else
		{
			m_activeList.Value = false;
		}
	}

	private void OnListItemAdd(GameObject go, int index, bool isNew, CellPetColorItem cell)
	{
		if (cell != null && index >= 0 && index < m_colorIdList.Count)
		{
			cell.SetData(m_colorIdList.get_Item(index), OnCellClick);
		}
	}

	private void OnCellClick(int colorId)
	{
		MJLog.LogError("奇波切换星彩: {0}", colorId);
		m_activeList.Value = false;
	}

	public void SetPetColor(int petId)
	{
		m_colorIdList.Clear();
		m_colorIdList.Add(-1);
		m_colorIdList.Add(1);
		m_colorIdList.Add(2);
		int num = m_colorIdList.Count % m_colCount;
		if (num > 0)
		{
			for (int num2 = m_colCount - num; num2 > 0; num2--)
			{
				m_colorIdList.Add(0);
			}
		}
		m_listColor.Count = m_colorIdList.Count;
	}
}
