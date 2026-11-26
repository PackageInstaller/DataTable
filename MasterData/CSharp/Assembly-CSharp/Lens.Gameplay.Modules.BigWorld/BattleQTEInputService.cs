using System;
using Lens.Framework.Managers;
using Lens.Gameplay.QTE;

namespace Lens.Gameplay.Modules.BigWorld;

internal sealed class BattleQTEInputService : IQTEInputService
{
	private readonly BattleQTEInputType m_InputType;

	private Action m_OnPressed;

	private EInputKeyType m_KeyType;

	private bool m_Started;

	public BattleQTEInputService(BattleQTEInputType inputType)
	{
		m_InputType = inputType;
		m_KeyType = ToInputKeyType(inputType);
	}

	public string GetDisplayName()
	{
		return QTEKeyDisplayHelper.GetKeyDisplayString(ToInputKeyType(m_InputType));
	}

	public void Start(Action onPressed)
	{
		if (!m_Started && m_KeyType != EInputKeyType.None)
		{
			m_OnPressed = onPressed;
			InputManager.AddKeyListener(m_KeyType, OnKeyPressed);
			m_Started = true;
		}
	}

	public void Stop()
	{
		if (m_Started)
		{
			InputManager.RemoveKeyListener(m_KeyType, OnKeyPressed);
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

	private static EInputKeyType ToInputKeyType(BattleQTEInputType inputType)
	{
		return inputType switch
		{
			BattleQTEInputType.Countermeasures => EInputKeyType.EMainCountermeasures, 
			BattleQTEInputType.Skill => EInputKeyType.EMainSkill, 
			_ => EInputKeyType.EMainEvade, 
		};
	}
}
