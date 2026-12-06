using System;
using LogEngine;

public abstract class PCEPNDJDGOD
{
	private bool OOBNABKLKCH;

	public abstract uint ODFNNDKHJOC { get; }

	private event Action<uint> KIBJCHNPOFB;

	public void EFPJKJCANDF()
	{
		if (OOBNABKLKCH)
		{
			OOBNABKLKCH = false;
			LoggerHelper.Info($"[LobbyTutorial][Monitor] 停止监听 condition={ODFNNDKHJOC}, trigger={GetType().Name}");
			CFHGLIJENFG();
		}
	}

	public abstract bool NDPNBENBNIG();

	protected abstract void BJFOOFKNDEM();

	protected abstract void CFHGLIJENFG();

	public void IKPFCPJJHAA(Action<uint> OOEGKENPNCE)
	{
		KIBJCHNPOFB += OOEGKENPNCE;
	}

	protected abstract void MHEEICBDOEE();

	public void DAOGJCLONCI(Action<uint> OOEGKENPNCE)
	{
		KIBJCHNPOFB -= OOEGKENPNCE;
	}

	public void GGOEFEDMPDH()
	{
		if (!OOBNABKLKCH)
		{
			OOBNABKLKCH = true;
			LoggerHelper.Info($"[LobbyTutorial][Monitor] 开始监听 condition={ODFNNDKHJOC}, trigger={GetType().Name}");
			BJFOOFKNDEM();
		}
	}

	public void GCOIBHGFMOC()
	{
		EFPJKJCANDF();
		KIBJCHNPOFB = null;
		MHEEICBDOEE();
	}

	protected void BHJJHABHLIL()
	{
		LoggerHelper.Info($"[LobbyTutorial][Trigger] 命中 condition={ODFNNDKHJOC}, trigger={GetType().Name}");
		KIBJCHNPOFB?.Invoke(ODFNNDKHJOC);
	}

	protected PCEPNDJDGOD()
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
}
