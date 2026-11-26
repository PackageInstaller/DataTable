using Azur.Gameplay.UI;
using Cysharp.Text;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellTaskTargetInfo : UIModule
{
	private const string TXT_INFO = "txt_info";

	private const string TOGGLE_IS_DONE = "toggle_isDone";

	private const string COLOR_BG = "color_bg";

	private const string COLOR_ICON_DONE = "color_iconDone";

	private const string COLOR_ICON_UNDONE = "color_iconUndone";

	private LTextMeshProUGUIBinderWrap<string> m_txtInfo;

	private LToggleBinderWrapBool m_toggleIsDone;

	private LImageBinderWrapColor m_colorBg;

	private LImageBinderWrapColor m_colorIconDone;

	private LImageBinderWrapColor m_colorIconUndone;

	private CellTaskTargetInfoData m_data;

	public CellTaskTargetInfoData data => m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtInfo = new LTextMeshProUGUIBinderWrap<string>("txt_info", bind);
		m_toggleIsDone = new LToggleBinderWrapBool("toggle_isDone", bind);
		m_colorBg = new LImageBinderWrapColor("color_bg", bind);
		m_colorIconDone = new LImageBinderWrapColor("color_iconDone", bind);
		m_colorIconUndone = new LImageBinderWrapColor("color_iconUndone", bind);
	}

	public void Clear()
	{
		m_data = default;
		m_txtInfo.Value = "";
		m_toggleIsDone.Value = false;
	}

	public override void Created()
	{
	}

	public void SetDataContent(CellTaskTargetInfoData data, int index)
	{
		m_data = data;
		m_txtInfo.Value = data.txt_info;
		m_toggleIsDone.Value = data.toggle_isDone;
		string text = (data.isSecondary ? "#8fb9b9" : "#ffa200");
		if (data.toggle_isDone)
		{
			string text2 = (data.isSecondary ? "#8fb9b9" : "#ffa200");
			ColorUtility.TryParseHtmlString(text2 + "1a", out var color);
			ColorUtility.TryParseHtmlString(text2, out var color2);
			m_colorBg.Value = color;
			m_colorIconDone.Value = color2;
			m_txtInfo.Value = string.Format("<color={1}><s>{0}</s></color>", data.txt_info, text);
		}
		else
		{
			string text3 = (data.isSecondary ? "#bad2d1" : "#fdd275");
			ColorUtility.TryParseHtmlString(text3 + "1a", out var color3);
			ColorUtility.TryParseHtmlString(text3, out var color4);
			m_colorBg.Value = color3;
			m_colorIconUndone.Value = color4;
			m_txtInfo.Value = ZString.Format("<color={1}>{0}</color>", data.txt_info, text);
		}
	}
}
