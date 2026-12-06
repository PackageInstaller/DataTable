using System.Runtime.CompilerServices;
using UnityEngine;

public class SingleTon<T> : MonoBehaviour where T : SingleTon<T>
{
	[CompilerGenerated]
	private static T DHBKPJJECND__BackingField;

	public static T IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	protected void Awake()
	{
		if (IMEHFOJFKKB == null)
		{
			IMEHFOJFKKB = (T)this;
		}
		else
		{
			Object.Destroy(gameObject);
		}
	}

	public SingleTon()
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
