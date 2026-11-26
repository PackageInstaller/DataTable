using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellCatalogSpecial : UIModule
{
	private const string ACTIVE_SELECT = "active_select";

	private const string ACTIVE_LOCK = "active_lock";

	private const string ACTIVE_LINE = "active_line";

	private const string ACTIVE_INDEX = "active_index";

	private const string TXT_INDEX = "txt_index";

	private const string COLOR_INDEX = "color_index";

	private const string ON_CLICK = "onClick";

	private GameObjectBinderWrapBool m_activeSelect;

	private GameObjectBinderWrapBool m_activeLock;

	private GameObjectBinderWrapBool m_activeLine;

	private GameObjectBinderWrapBool m_activeIndex;

	private LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	private LTextMeshProUGUIBinderWrapColor m_colorIndex;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private const string ANI = "ani";

	private Animation m_ani;

	private static readonly Color ColorNormal = new Color(0.2f, 0.2156863f, 45f / 255f, 0.6980392f);

	private static readonly Color ColorSelected = new Color(0.227451f, 141f / 255f, 183f / 255f, 1f);

	private int m_id;

	private Action<int> m_clickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ani = bind.GetComponent<Animation>("ani");
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_activeIndex = new GameObjectBinderWrapBool("active_index", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_colorIndex = new LTextMeshProUGUIBinderWrapColor("color_index", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClickCell;
		m_activeSelect.Value = false;
		m_colorIndex.Value = ColorNormal;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_clickCallback = null;
	}

	public void RefreshByData(CellCatalogSpecialOptions data)
	{
		if (data != null)
		{
			m_id = data.id;
			m_clickCallback = data.clickCallback;
			m_activeLock.Value = data.activeLock;
			m_activeLine.Value = data.activeLine;
			m_activeIndex.Value = data.activeIndex;
			m_txtIndex.Value = data.indexText ?? string.Empty;
		}
	}

	public void RefreshSelect(int selectId)
	{
		bool flag = selectId == m_id;
		m_activeSelect.Value = flag;
		m_colorIndex.Value = (flag ? ColorSelected : ColorNormal);
	}

	public void PlayInAni()
	{
		if (!(m_ani == null))
		{
			m_ani.Rewind();
			m_ani.Play("anim_petcatalogdeta_cellCatalogSpecial");
		}
	}

	private void OnClickCell()
	{
		m_clickCallback?.Invoke(m_id);
	}

	private void OnClickLock()
	{
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_kibo_iconography_specpet_lock"));
	}
}
