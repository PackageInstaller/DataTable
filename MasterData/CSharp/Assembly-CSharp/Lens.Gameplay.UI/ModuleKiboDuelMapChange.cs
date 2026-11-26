using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleKiboDuelMapChange : UIModule
{
	protected const string ACTIVE_ROOT = "active_root";

	protected const string TXT_MAP = "txt_map";

	protected const string ON_CLICK_BTN_CHANGE_MAP = "onClick_btnChangeMap";

	protected GameObjectBinderWrapBool m_activeRoot;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMap;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnChangeMap;

	private Action m_callback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
		m_txtMap = new LTextMeshProUGUIBinderWrap<string>("txt_map", bind);
		m_onClickBtnChangeMap = new LButtonBinderWrap<UnityAction>("onClick_btnChangeMap", bind);
	}

	public override void Created()
	{
		m_activeRoot.Value = false;
		m_onClickBtnChangeMap.Add = OnClickBtnChangeMap;
	}

	public void InitModule(int mapId, Action callback)
	{
		m_txtMap.Value = GetMapName(mapId);
		m_callback = callback;
	}

	public void SetActive(bool active)
	{
		m_activeRoot.Value = active;
	}

	public void RefreshView(int mapId)
	{
		m_txtMap.Value = GetMapName(mapId);
	}

	private void OnClickBtnChangeMap()
	{
		m_callback?.Invoke();
	}

	private static string GetMapName(int mapId)
	{
		if (mapId == 0)
		{
			return TDWordsTable.GetValue("ui_kiboDuel_60");
		}
		TDKiboDuelMap data = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(mapId);
		if (!(data != null))
		{
			return string.Empty;
		}
		return data.name.value;
	}
}
