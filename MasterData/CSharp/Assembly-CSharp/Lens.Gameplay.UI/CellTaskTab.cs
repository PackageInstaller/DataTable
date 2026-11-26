using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellTaskTab : UIModule
{
	private const string TXT_NAME_ON = "txtNameOn";

	private const string TXT_NAME_OFF = "txtNameOff";

	private const string TXT_NAME_SUB_ON = "txtNameSubOn";

	private const string TXT_NAME_SUB_OFF = "txtNameSubOff";

	private const string TXT_ICON_ON = "txtIconOn";

	private const string TXT_ICON_OFF = "txtIconOff";

	private const string TAB_ID = "tabId";

	private const string ACTIVE_LINE = "activeLine";

	private const string ACTIVE_RED = "activeRed";

	private const string ACTIVE_TRACE_ON = "activeTraceOn";

	private const string ACTIVE_TRACE_OFF = "activeTraceOff";

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameSubOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameSubOff;

	private LImageBinderWrap<string> m_txtIconOn;

	private LImageBinderWrap<string> m_txtIconOff;

	private LTabItemBinderWrapInt m_tabId;

	private GameObjectBinderWrapBool m_activeLine;

	private GameObjectBinderWrapBool m_activeRed;

	private GameObjectBinderWrapBool m_activeTraceOn;

	private GameObjectBinderWrapBool m_activeTraceOff;

	public int tabId
	{
		get
		{
			return m_tabId.Value;
		}
		set
		{
			m_tabId.Value = value;
		}
	}

	public bool activeTraceOn
	{
		get
		{
			return m_activeTraceOn.Value;
		}
		set
		{
			m_activeTraceOn.Value = value;
		}
	}

	public bool activeTraceOff
	{
		get
		{
			return m_activeTraceOff.Value;
		}
		set
		{
			m_activeTraceOff.Value = value;
		}
	}

	public bool activeRed
	{
		get
		{
			return m_activeRed.Value;
		}
		set
		{
			m_activeRed.Value = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txtNameOn", bind);
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txtNameOff", bind);
		m_txtNameSubOn = new LTextMeshProUGUIBinderWrap<string>("txtNameSubOn", bind);
		m_txtNameSubOff = new LTextMeshProUGUIBinderWrap<string>("txtNameSubOff", bind);
		m_txtIconOn = new LImageBinderWrap<string>("txtIconOn", bind);
		m_txtIconOff = new LImageBinderWrap<string>("txtIconOff", bind);
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_activeLine = new GameObjectBinderWrapBool("activeLine", bind);
		m_activeRed = new GameObjectBinderWrapBool("activeRed", bind);
		m_activeTraceOn = new GameObjectBinderWrapBool("activeTraceOn", bind);
		m_activeTraceOff = new GameObjectBinderWrapBool("activeTraceOff", bind);
	}

	public override void Created()
	{
	}

	public void InitData(CellTaskTabData cellTaskTabData)
	{
		m_txtNameOn.Value = cellTaskTabData.txtNameOn;
		m_txtNameOff.Value = cellTaskTabData.txtNameOff;
		m_txtNameSubOn.Value = cellTaskTabData.txtNameSubOn;
		m_txtNameSubOff.Value = cellTaskTabData.txtNameSubOff;
		m_txtIconOn.Value = cellTaskTabData.txtIconOn;
		m_txtIconOff.Value = cellTaskTabData.txtIconOff;
		m_tabId.Value = cellTaskTabData.tabId;
		m_activeLine.Value = cellTaskTabData.activeLine;
		m_activeTraceOn.Value = cellTaskTabData.activeTraceOn;
		m_activeTraceOff.Value = cellTaskTabData.activeTraceOff;
	}
}
