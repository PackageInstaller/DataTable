using System;
using System.Collections.Generic;

namespace Lens.Framework.Managers;

public sealed class MouseControlController
{
	private readonly Dictionary<(MouseControlSource, object), MouseControlToken> m_dicRequests = new Dictionary<(MouseControlSource, object), MouseControlToken>();

	public bool bShowMouse
	{
		get
		{
			int num = -1;
			bool flag = false;
			foreach (MouseControlToken value in m_dicRequests.Values)
			{
				int source = (int)value.m_source;
				if (source > num)
				{
					num = source;
					flag = value.m_bShowMouse;
				}
				else if (source == num)
				{
					flag |= value.m_bShowMouse;
				}
			}
			return flag;
		}
	}

	public MouseControlToken Acquire(MouseControlSource eSource, object oOwner, bool bShowMouse)
	{
		if (oOwner == null)
		{
			throw new ArgumentNullException("oOwner");
		}
		(MouseControlSource, object) key = (eSource, oOwner);
		if (!m_dicRequests.TryGetValue(key, out var value))
		{
			value = new MouseControlToken(this, eSource, oOwner, bShowMouse);
			m_dicRequests.Add(key, value);
		}
		else
		{
			value.m_bShowMouse = bShowMouse;
		}
		return value;
	}

	internal bool IsActive(MouseControlToken oRequest)
	{
		if (oRequest != null && oRequest.m_controller == this && m_dicRequests.TryGetValue((oRequest.m_source, oRequest.m_oOwner), out var value))
		{
			return oRequest == value;
		}
		return false;
	}

	public bool Release(MouseControlSource eSource, object oOwner)
	{
		if (oOwner != null)
		{
			return m_dicRequests.Remove((eSource, oOwner));
		}
		return false;
	}

	public bool Release(MouseControlToken oRequest)
	{
		if (IsActive(oRequest))
		{
			return m_dicRequests.Remove((oRequest.m_source, oRequest.m_oOwner));
		}
		return false;
	}
}
