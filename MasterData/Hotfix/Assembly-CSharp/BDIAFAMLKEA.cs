using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

public class BDIAFAMLKEA : INotifyCompletion
{
	[CompilerGenerated]
	private sealed class JHCMMMBBGKK
	{
		public Action continuation;

		public JHCMMMBBGKK()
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

		internal void DCLFBDGELBJ(object _)
		{
			continuation();
		}
	}

	[CompilerGenerated]
	private sealed class JKLFJFELNKM
	{
		public Action action;

		public TaskCompletionSource<bool> tcs;

		internal void OHEBHBNAMJM(object _)
		{
			try
			{
				action();
				tcs.SetResult(result: true);
			}
			catch (Exception exception)
			{
				tcs.SetException(exception);
			}
		}

		public JKLFJFELNKM()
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

	[CompilerGenerated]
	private sealed class GANEKMBEPKA<T>
	{
		public Func<T> func;

		public TaskCompletionSource<T> tcs;

		public GANEKMBEPKA()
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

		internal void OHEBHBNAMJM(object _)
		{
			try
			{
				T result = func();
				tcs.SetResult(result);
			}
			catch (Exception exception)
			{
				tcs.SetException(exception);
			}
		}
	}

	private static readonly SynchronizationContext NBJJKGHAOJB = SynchronizationContext.Current;

	private static readonly SynchronizationContext BLBBGLJAHEG = SynchronizationContext.Current;

	public bool ANCLLGMIGPE => NBJJKGHAOJB == SynchronizationContext.Current;

	public static BDIAFAMLKEA IMEHFOJFKKB => new BDIAFAMLKEA();

	public static Task IOOKOJONOME(Action EKKHGACDHMG)
	{
		JKLFJFELNKM CS_0024_003C_003E8__locals6 = new JKLFJFELNKM();
		CS_0024_003C_003E8__locals6.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals6.tcs = new TaskCompletionSource<bool>();
		BLBBGLJAHEG.Post((object _) =>
		{
			try
			{
				CS_0024_003C_003E8__locals6.action();
				CS_0024_003C_003E8__locals6.tcs.SetResult(result: true);
			}
			catch (Exception exception)
			{
				CS_0024_003C_003E8__locals6.tcs.SetException(exception);
			}
		}, null);
		return CS_0024_003C_003E8__locals6.tcs.Task;
	}

	public TaskAwaiter AIIPNOGLCLN()
	{
		return Task.Run(() =>
		{
		}).GetAwaiter();
	}

	public static async Task<T> IOOKOJONOME<T>(Func<T> GLOMABFJPLO)
	{
		GANEKMBEPKA<T> CS_0024_003C_003E8__locals6 = new GANEKMBEPKA<T>();
		CS_0024_003C_003E8__locals6.func = GLOMABFJPLO;
		CS_0024_003C_003E8__locals6.tcs = new TaskCompletionSource<T>();
		BLBBGLJAHEG.Post((object _) =>
		{
			try
			{
				T result = CS_0024_003C_003E8__locals6.func();
				CS_0024_003C_003E8__locals6.tcs.SetResult(result);
			}
			catch (Exception exception)
			{
				CS_0024_003C_003E8__locals6.tcs.SetException(exception);
			}
		}, null);
		return await CS_0024_003C_003E8__locals6.tcs.Task;
	}

	public void OnCompleted(Action IPLKBDGMLIJ)
	{
		JHCMMMBBGKK CS_0024_003C_003E8__locals2 = new JHCMMMBBGKK();
		CS_0024_003C_003E8__locals2.continuation = IPLKBDGMLIJ;
		NBJJKGHAOJB.Post((object _) =>
		{
			CS_0024_003C_003E8__locals2.continuation();
		}, null);
	}

	public void KOBMOFCIPGB()
	{
	}

	public BDIAFAMLKEA()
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
