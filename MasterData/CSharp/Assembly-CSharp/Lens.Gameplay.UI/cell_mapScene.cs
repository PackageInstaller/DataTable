using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cell_mapScene : UIModule
{
	protected const string M_LINE = "m_line";

	protected const string M_ICON = "m_icon";

	protected const string M_NAMELEVEL = "m_namelevel";

	protected const string M_ON_CLICK = "m_onClick";

	protected GameObjectBinderWrapBool m_mLine;

	protected LImageBinderWrap<string> m_mIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_mNamelevel;

	protected LButtonBinderWrap<UnityAction> m_mOnClick;

	private Action m_onClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mLine = new GameObjectBinderWrapBool("m_line", bind);
		m_mIcon = new LImageBinderWrap<string>("m_icon", bind);
		m_mNamelevel = new LTextMeshProUGUIBinderWrap<string>("m_namelevel", bind);
		m_mOnClick = new LButtonBinderWrap<UnityAction>("m_onClick", bind);
	}

	public override void Created()
	{
		m_mOnClick.Add = () =>
		{
			m_onClick?.Invoke();
		};
	}

	public void SetData(string nameLevel, string level, string icon, bool showLine, Action onClick)
	{
		m_onClick = onClick;
		m_mNamelevel.Value = nameLevel + "  " + level;
		m_mIcon.Value = icon ?? string.Empty;
		m_mLine.Value = showLine;
	}
}
