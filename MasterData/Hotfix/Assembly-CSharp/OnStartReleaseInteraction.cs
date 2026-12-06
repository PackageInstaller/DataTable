using System;

[Serializable]
public class OnStartReleaseInteraction : NPEMBIDAKGH
{
	public Action onRelease;

	public Action onStart;

	private bool clickPerform;

	public void GGMBBFPLMHH()
	{
		clickPerform = false;
	}

	public void DJDHCBOKDCK(HIDInputActionBinding NFOHEPHCHGM, EACNPMBLDPG FEEDJFNIOJM)
	{
		if (FEEDJFNIOJM == EACNPMBLDPG.Started)
		{
			clickPerform = false;
			onStart?.Invoke();
		}
		else if (!clickPerform && FEEDJFNIOJM == EACNPMBLDPG.Performed)
		{
			clickPerform = true;
		}
		if (FEEDJFNIOJM == EACNPMBLDPG.Canceled)
		{
			onRelease?.Invoke();
		}
	}

	public OnStartReleaseInteraction()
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
