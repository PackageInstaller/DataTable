using LogEngine;

public abstract class OKPLAMBKLCN<T> : DGAKFHDMKBN where T : class, DGAKFHDMKBN
{
	private static T MJOMJIHFBFF;

	public static T IMEHFOJFKKB
	{
		get
		{
			if (MJOMJIHFBFF == null)
			{
				LoggerHelper.Error("System is not initialized:" + typeof(T));
				return null;
			}
			return MJOMJIHFBFF;
		}
	}

	protected OKPLAMBKLCN()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected abstract void MHEEICBDOEE();

	public void LPGHBBNLIFA()
	{
		if (MJOMJIHFBFF != null)
		{
			LoggerHelper.Error("重复注册System：" + GetType());
		}
		MJOMJIHFBFF = this as T;
		FAGHHFMMNLH();
	}

	protected abstract void FAGHHFMMNLH();

	public void Update()
	{
		LKOLLIOIEBI();
	}

	protected virtual void LKOLLIOIEBI()
	{
	}

	public void GCOIBHGFMOC()
	{
		MHEEICBDOEE();
		MJOMJIHFBFF = null;
	}
}
