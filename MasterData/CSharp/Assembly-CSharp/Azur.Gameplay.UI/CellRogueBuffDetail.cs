using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellRogueBuffDetail : UIModule
{
	private const string TXT_DES = "txt_des";

	private const string GO_DRAGONS = "go_dragons";

	private const string LIST_DRAGONS = "list_dragons";

	private LTextMeshProUGUIBinderWrap<string> m_txtDes;

	private GameObjectBinderWrapBool m_goDragons;

	private LListBinderModuleWrap<CellDragonSimple> m_listDragons;

	private ERogueBuffItemType m_type;

	private TDRogueActivity m_cfg;

	private string m_description;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txt_des", bind);
		m_goDragons = new GameObjectBinderWrapBool("go_dragons", bind);
		m_listDragons = new LListBinderModuleWrap<CellDragonSimple>("list_dragons", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listDragons.Dispose();
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
		m_listDragons.SetOnAddAction(OnDragonCellSpawn);
	}

	public override void SetOptions(UIModuleOptions option)
	{
		base.SetOptions(option);
		if (option is CellRogueBuffDetailOptions cellRogueBuffDetailOptions)
		{
			m_type = cellRogueBuffDetailOptions.type;
			m_cfg = cellRogueBuffDetailOptions.cfg;
			m_description = cellRogueBuffDetailOptions.description;
		}
	}

	public void RefreshUI()
	{
		if (m_type == ERogueBuffItemType.Buff)
		{
			m_goDragons.Value = false;
			m_txtDes.Value = m_description;
		}
		else if (m_type == ERogueBuffItemType.Dragon)
		{
			m_goDragons.Value = true;
			m_txtDes.Value = TDWordsTable.GetData("ui_rogue_levelbuff_dec").words.value;
			m_listDragons.Count = m_cfg.initialEffectDetails.Count;
		}
	}

	private void OnDragonCellSpawn(GameObject go, int index, bool isAnim, CellDragonSimple cell)
	{
		int num = m_cfg.initialEffectDetails.get_Item(index);
		if (num > 0)
		{
			CellDragonSimpleOptions cellDragonSimpleOptions = new CellDragonSimpleOptions();
			cellDragonSimpleOptions.dragonId = num;
			cell.SetOptions(cellDragonSimpleOptions);
			cell.RefreshUI();
		}
	}
}
