using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioRadarAttribute : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_NAME = "txt_name";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private TDGameEventsCulAttr _cfgData;

	private int _index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void Created()
	{
	}

	public void Init(int attrId)
	{
		_index = attrId;
		_cfgData = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(attrId);
		RefreshView();
	}

	private void RefreshView()
	{
		if (_cfgData == null)
		{
			MJLog.LogError("获取配置错误，ID：{0}", _index);
		}
		else
		{
			m_txtName.Value = _cfgData.name.value;
		}
	}
}
