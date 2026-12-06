using System.Threading.Tasks;
using Google.Protobuf;

public class DNFPBNCFJND : IOPDAMIOGEC
{
	public TaskCompletionSource<BFCJMANMJJF> DCAPJGFNDFA;

	public bool ANCLLGMIGPE
	{
		get
		{
			if (DCAPJGFNDFA != null)
			{
				return DCAPJGFNDFA.Task.IsCompleted;
			}
			return false;
		}
	}

	public DNFPBNCFJND()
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

	public Task<BFCJMANMJJF> NBEIDALGGAH()
	{
		DCAPJGFNDFA = new TaskCompletionSource<BFCJMANMJJF>();
		return DCAPJGFNDFA.Task;
	}

	public virtual void JKBEFNANLKD(IMessage DKMPBDOFJNA, OOBABDMOAKP FKIIPJDABHC)
	{
		DCAPJGFNDFA?.TrySetResult(new BFCJMANMJJF
		{
			FDGEILFLDCM = DKMPBDOFJNA,
			FKIIPJDABHC = FKIIPJDABHC
		});
	}
}
