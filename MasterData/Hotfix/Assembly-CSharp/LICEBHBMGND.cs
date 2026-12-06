using System;
using System.Collections.Generic;
using LogEngine;

public class LICEBHBMGND
{
	private abstract class IDOOPMEOOMO
	{
		protected IDOOPMEOOMO()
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

	private sealed class IGJJGHPMMAG<T> : IDOOPMEOOMO
	{
		public T DNKINNAGKKE;
	}

	private readonly Dictionary<int, IDOOPMEOOMO> DMLAAAJAFLL = new Dictionary<int, IDOOPMEOOMO>();

	private readonly Dictionary<int, Action> FLABJNEOHJC = new Dictionary<int, Action>();

	public void DEHLEELAIHP(int JJHIEGJDPCP)
	{
		FLABJNEOHJC.Remove(JJHIEGJDPCP);
	}

	public void NIJCKENBIHJ()
	{
		foreach (KeyValuePair<int, Action> item in FLABJNEOHJC)
		{
			try
			{
				item.Value?.Invoke();
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[LobbyTutorial][BlackBoard] 清理操作异常 key={item.Key}\n{arg}");
			}
		}
		FLABJNEOHJC.Clear();
		DMLAAAJAFLL.Clear();
	}

	public bool BPHECINOEEH(int JJHIEGJDPCP)
	{
		return DMLAAAJAFLL.Remove(JJHIEGJDPCP);
	}

	public void FEFCMDCNIAL<T>(int JJHIEGJDPCP, T IMBDBDFDNLH)
	{
		DMLAAAJAFLL.set_Item(JJHIEGJDPCP, (IDOOPMEOOMO)new IGJJGHPMMAG<T>
		{
			DNKINNAGKKE = IMBDBDFDNLH
		});
	}

	public T GMBACJEEACH<T>(int JJHIEGJDPCP)
	{
		if (DMLAAAJAFLL.TryGetValue(JJHIEGJDPCP, out var value) && value is IGJJGHPMMAG<T> iGJJGHPMMAG)
		{
			return iGJJGHPMMAG.DNKINNAGKKE;
		}
		return default;
	}

	public void AHGCMILAJGO(int JJHIEGJDPCP, Action CKBPFCDKLKI)
	{
		FLABJNEOHJC.set_Item(JJHIEGJDPCP, CKBPFCDKLKI);
	}

	public bool EJFKOLNJNDA<T>(int JJHIEGJDPCP, out T IMBDBDFDNLH)
	{
		if (DMLAAAJAFLL.TryGetValue(JJHIEGJDPCP, out var value) && value is IGJJGHPMMAG<T> iGJJGHPMMAG)
		{
			IMBDBDFDNLH = iGJJGHPMMAG.DNKINNAGKKE;
			return true;
		}
		IMBDBDFDNLH = default;
		return false;
	}
}
