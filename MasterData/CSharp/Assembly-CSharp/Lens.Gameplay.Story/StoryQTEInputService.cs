using System;
using Lens.Framework.Managers;
using Lens.Gameplay.QTE;
using UnityEngine;

namespace Lens.Gameplay.Story;

internal sealed class StoryQTEInputService : IQTEInputService
{
	private readonly EInputKeyType m_KeyType;

	private QTEHighLevelInputScope m_HighLevelInputScope;

	private Action m_OnPressed;

	private bool m_Started;

	public StoryQTEInputService(EInputKeyType keyType)
	{
		m_KeyType = keyType;
	}

	public string GetDisplayName()
	{
		return QTEKeyDisplayHelper.GetKeyDisplayString(m_KeyType);
	}

	public void Start(Action onPressed)
	{
		if (!m_Started && Application.isPlaying && m_KeyType != EInputKeyType.None)
		{
			m_OnPressed = onPressed;
			m_HighLevelInputScope = QTEHighLevelInputScope.TryBegin(m_KeyType);
			InputManager.AddKeyListener(m_KeyType, OnKeyPressed);
			m_Started = true;
		}
	}

	public void Stop()
	{
		if (m_Started)
		{
			InputManager.RemoveKeyListener(m_KeyType, OnKeyPressed);
			m_HighLevelInputScope?.Dispose();
			m_HighLevelInputScope = null;
			m_OnPressed = null;
			m_Started = false;
		}
	}

	public EInputKeyType GetKeyType()
	{
		return m_KeyType;
	}

	private void OnKeyPressed(bool isPress)
	{
		if (isPress)
		{
			m_OnPressed?.Invoke();
		}
	}
}
