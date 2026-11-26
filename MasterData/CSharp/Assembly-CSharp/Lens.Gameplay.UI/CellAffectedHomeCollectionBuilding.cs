using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class CellAffectedHomeCollectionBuilding : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_COUNT = "txt_count";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCount;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtCount = new LTextMeshProUGUIBinderWrap<string>("txt_count", bind);
	}

	public override void Created()
	{
	}

	public void SetData(int index, AffectedHomeBuildingData data, bool isLast = false)
	{
		TDHomeBuildingHomecollection data2 = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(data.homeCollectionId);
		string value = ((data2.miniIcon != null && data2.miniIcon.Length != 0) ? data2.miniIcon[0] : string.Empty);
		string value2 = data2.name.value ?? string.Empty;
		m_imgIcon.Value = value;
		m_txtName.Value = value2;
		string colorKey = "#ef903d";
		string arg = GameUtil.FillColor($"{data.count}", colorKey);
		m_txtCount.Value = TDWordsTable.Get("ui_home_collection_4", arg);
	}
}
