using System;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Story;

internal sealed class QTEHighLevelInputScope : IDisposable
{
	private static readonly string[] s_Actions = new string[3] { "DialogConfirmKeyF", "DialogSelectConfirmSpace", "DailogConfirmMouseLeft" };

	private static int s_RefCount;

	private readonly EInputKeyType m_KeyType;

	private bool m_Disposed;

	private QTEHighLevelInputScope(EInputKeyType keyType)
	{
		m_KeyType = keyType;
	}

	public static QTEHighLevelInputScope TryBegin(EInputKeyType keyType)
	{
		if (!Application.isPlaying)
		{
			return null;
		}
		if (!InputManager.GetForbidInput(InputManager.EForbidInputReason.PlayNoUIStory))
		{
			return null;
		}
		QTEHighLevelInputScope qTEHighLevelInputScope = new QTEHighLevelInputScope(keyType);
		qTEHighLevelInputScope.Begin();
		return qTEHighLevelInputScope;
	}

	private void Begin()
	{
		if (s_RefCount == 0)
		{
			InputManager.EnableHighLevelControl(s_Actions, null);
		}
		s_RefCount++;
	}

	public void Dispose()
	{
		if (!m_Disposed)
		{
			m_Disposed = true;
			if (s_RefCount > 0)
			{
				s_RefCount--;
			}
			if (s_RefCount == 0)
			{
				InputManager.DisableHighLevelControl();
			}
		}
	}
}
