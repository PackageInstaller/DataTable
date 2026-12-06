using UnityEngine;

namespace Utage;

public class CustomProjectSetting : ScriptableObject
{
	private static CustomProjectSetting instance;

	[SerializeField]
	private LanguageManager language;

	public static CustomProjectSetting Instance
	{
		get
		{
			if (instance == null)
			{
				BootCustomProjectSetting bootCustomProjectSetting = Object.FindObjectOfType<BootCustomProjectSetting>();
				if (bootCustomProjectSetting != null)
				{
					instance = bootCustomProjectSetting.ECBCJOOIBNO;
					if (instance == null)
					{
						Debug.LogError("CustomProjectSetting is NONE", bootCustomProjectSetting);
					}
				}
			}
			return instance;
		}
	}

	public LanguageManager Language
	{
		get
		{
			return language;
		}
		set
		{
			language = value;
		}
	}

	public CustomProjectSetting()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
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
