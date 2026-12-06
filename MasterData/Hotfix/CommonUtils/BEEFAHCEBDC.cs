using System;
using System.Runtime.CompilerServices;

public class BEEFAHCEBDC<T> : IDisposable where T : class, new()
{
	[CompilerGenerated]
	private T NEEBBMGPBFL__BackingField;

	public T DNKINNAGKKE
	{
		[CompilerGenerated]
		get
		{
			return NEEBBMGPBFL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEEBBMGPBFL__BackingField = value;
		}
	}

	public BEEFAHCEBDC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public void HEFNMPNECFI(T IMBDBDFDNLH)
	{
		DNKINNAGKKE = IMBDBDFDNLH;
	}

	public void Dispose()
	{
		global::CBJBMMNFNCJ<T>.ReleaseGlobal(DNKINNAGKKE);
		global::CBJBMMNFNCJ<global::BEEFAHCEBDC<T>>.ReleaseGlobal(this);
		DNKINNAGKKE = null;
	}
}
