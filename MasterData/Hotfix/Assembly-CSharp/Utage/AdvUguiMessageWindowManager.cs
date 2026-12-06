using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvUguiMessageWindowManager")]
public class AdvUguiMessageWindowManager : MonoBehaviour, IAdvMessageWindowManager
{
	[SerializeField]
	protected List<GameObject> messageWindowList;

	protected Dictionary<string, IAdvMessageWindow> allWindows;

	public virtual Dictionary<string, IAdvMessageWindow> AllWindows
	{
		get
		{
			if (allWindows == null)
			{
				InitWindows();
			}
			return allWindows;
		}
	}

	protected virtual void InitWindows()
	{
		allWindows = new Dictionary<string, IAdvMessageWindow>();
		foreach (GameObject messageWindow2 in messageWindowList)
		{
			IAdvMessageWindow component = messageWindow2.GetComponent<IAdvMessageWindow>();
			if (component == null)
			{
				Debug.LogErrorFormat("{0} is not MessageWindow");
			}
			else
			{
				AddWindow(component);
			}
		}
		IAdvMessageWindow[] componentsInChildren = GetComponentsInChildren<IAdvMessageWindow>(includeInactive: true);
		foreach (IAdvMessageWindow messageWindow in componentsInChildren)
		{
			AddWindow(messageWindow);
		}
	}

	protected virtual void AddWindow(IAdvMessageWindow messageWindow)
	{
		string key = messageWindow.gameObject.name;
		if (allWindows.ContainsKey(key))
		{
			if (!allWindows.ContainsValue(messageWindow))
			{
				Debug.LogErrorFormat("{0} is already exists in windows");
			}
		}
		else
		{
			allWindows.Add(key, messageWindow);
		}
	}

	internal unsafe virtual void Close()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	internal virtual void Pause()
	{
		foreach (KeyValuePair<string, IAdvMessageWindow> allWindow in allWindows)
		{
			allWindow.Value.Pause();
		}
	}

	internal virtual void Open()
	{
		gameObject.SetActive(value: true);
		foreach (KeyValuePair<string, IAdvMessageWindow> allWindow in allWindows)
		{
			allWindow.Value.Resume();
		}
	}

	public AdvUguiMessageWindowManager()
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

	[SpecialName]
	GameObject IAdvMessageWindowManager.get_gameObject()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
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
