namespace Lens.Framework.Managers;

public sealed class MouseControlToken
{
	internal readonly MouseControlController m_controller;

	internal readonly MouseControlSource m_source;

	internal readonly object m_oOwner;

	internal bool m_bShowMouse;

	public bool IsActive => m_controller.IsActive(this);

	internal MouseControlToken(MouseControlController oController, MouseControlSource eSource, object oOwner, bool bShowMouse)
	{
		m_controller = oController;
		m_source = eSource;
		m_oOwner = oOwner;
		m_bShowMouse = bShowMouse;
	}
}
