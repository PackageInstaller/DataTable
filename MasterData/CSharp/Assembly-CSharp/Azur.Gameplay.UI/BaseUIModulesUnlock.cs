using System;

namespace Azur.Gameplay.UI;

public class BaseUIModulesUnlock
{
	protected bool m_isCheckOnce;

	protected string m_moduleName;

	protected UIModuleOptions m_dynamicOptions;

	private bool m_isUnlocked;

	private Action<string> m_setDirty;

	public bool isUnlocked
	{
		get
		{
			return m_isUnlocked;
		}
		set
		{
			if (value != m_isUnlocked)
			{
				if (m_setDirty != null)
				{
					m_setDirty(m_moduleName);
				}
				if (value && m_isCheckOnce)
				{
					Register(isRegist: false);
				}
			}
			m_isUnlocked = value;
		}
	}

	public UIModuleOptions dynamicOptions => m_dynamicOptions;

	public BaseUIModulesUnlock()
	{
		Initialize();
	}

	public void Initialize()
	{
		m_isUnlocked = IsUnlock();
		if (!m_isUnlocked || !m_isCheckOnce)
		{
			Register(isRegist: true);
		}
	}

	public bool TryFillModuleName(string moduleName)
	{
		if (m_moduleName == null)
		{
			m_moduleName = moduleName;
		}
		return m_moduleName == moduleName;
	}

	public void Destroy()
	{
		Register(isRegist: false);
		if (m_dynamicOptions != null)
		{
			m_dynamicOptions.OnReset();
		}
	}

	public virtual bool IsUnlock()
	{
		return true;
	}

	public virtual void Register(bool isRegist)
	{
	}

	public void InjectDependencies(Action<string> setDirty)
	{
		m_setDirty = setDirty;
	}
}
