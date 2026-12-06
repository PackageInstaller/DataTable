using System;
using UnityEngine;

namespace Utage;

public abstract class UguiLocalizeBase : MonoBehaviour
{
	[NonSerialized]
	protected string currentLanguage;

	[NonSerialized]
	protected bool isInit;

	public virtual void OnLocalize()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	protected virtual void OnEnable()
	{
		if (!isInit)
		{
			isInit = true;
			InitDefault();
		}
		ForceRefresh();
	}

	protected virtual void OnValidate()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	protected virtual void ForceRefresh()
	{
		currentLanguage = "";
		Refresh();
	}

	protected virtual bool IsEnable()
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		if (!gameObject.activeInHierarchy)
		{
			return false;
		}
		return true;
	}

	protected virtual void Refresh()
	{
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		if (!(instance == null) && !(currentLanguage == instance.CurrentLanguage) && IsEnable())
		{
			currentLanguage = instance.CurrentLanguage;
			RefreshSub();
		}
	}

	protected abstract void RefreshSub();

	public virtual void EditorRefresh()
	{
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		if (!(instance == null))
		{
			currentLanguage = instance.CurrentLanguage;
			InitDefault();
			RefreshSub();
		}
	}

	protected abstract void InitDefault();

	public abstract void ResetDefault();

	protected UguiLocalizeBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
