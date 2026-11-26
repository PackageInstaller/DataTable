using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Setting;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellKeyboardOptionSwitch : UIModule
{
	private const string TXT_NAME = "txt_name";

	private const string CELL_KEY_OLD = "cellKeyOld";

	private const string CELLKEY_NEW = "cellkeyNew";

	private const string ACTIVE_SELECT = "active_select";

	private const string ACTIVE_UNSELECT = "active_unselect";

	private const string COLOR_TEXT = "colorText";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private UIBindingBinderWrap<CellKeyboardKey> m_cellKeyOld;

	private UIBindingBinderWrap<CellKeyboardKey> m_cellkeyNew;

	private GameObjectBinderWrapBool m_activeSelect;

	private GameObjectBinderWrapBool m_activeUnselect;

	private LTextMeshProUGUIBinderWrapColor m_colorText;

	private Color selectedColor = Color.white;

	private Color unselectedColor = new Color(0.309f, 0.321f, 0.364f, 1f);

	public SettingType settingType;

	public string oldKey;

	public string newKey;

	public bool isForward;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_cellKeyOld = new UIBindingBinderWrap<CellKeyboardKey>("cellKeyOld", bind, this);
		m_cellkeyNew = new UIBindingBinderWrap<CellKeyboardKey>("cellkeyNew", bind, this);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_activeUnselect = new GameObjectBinderWrapBool("active_unselect", bind);
		m_colorText = new LTextMeshProUGUIBinderWrapColor("colorText", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellKeyOld.Dispose();
		m_cellkeyNew.Dispose();
	}

	public override void Created()
	{
	}

	public void SetData((SettingType, string, string, bool) data)
	{
		settingType = data.Item1;
		oldKey = data.Item2;
		newKey = data.Item3;
		isForward = data.Item4;
		TDOptionData data2 = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)settingType);
		m_activeSelect.Value = isForward;
		m_activeUnselect.Value = !isForward;
		m_colorText.Value = (isForward ? selectedColor : unselectedColor);
		m_cellKeyOld.Value.SetData(oldKey, data2.longpress == 1);
		m_cellkeyNew.Value.SetData(newKey, data2.longpress == 1);
		m_txtName.Value = data2.optionName.value;
	}
}
