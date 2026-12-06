using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using LogEngine;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

public static class GIPCGJCGBHM
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct IHLIODPLKLO : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Animator animator;

		public string animName;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					animator.SetTrigger(animName);
					awaiter = UniTask.Delay((int)(animator.JKJOPJLNFIP(animName) * 1000.0), DelayType.DeltaTime, PlayerLoopTiming.Update, token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ADDCGMFOMHF : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Animator animator;

		public string animName;

		public int value;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					animator.SetInteger(animName, value);
					awaiter = UniTask.Delay((int)(animator.JKJOPJLNFIP(animName) * 1000.0), DelayType.DeltaTime, PlayerLoopTiming.Update, token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PHKKPCDFPFP : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Animator animator;

		public string triggerName;

		public int triggerParam;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					animator.SetInteger(triggerName, triggerParam);
					awaiter = UniTask.Delay((int)(animator.GetCurrentAnimatorStateInfo(0).length * 1000f)).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct JKCOBPCPOOH : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Animator animator;

		public string animName;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = UniTask.Delay((int)(animator.JKJOPJLNFIP(animName) * 1000.0)).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class LHDGEGNPCIL
	{
		public NJAHFIIIBEB.CEEEABDKJKP lambdaTaskAsync;

		public CancellationToken token;

		public TaskCompletionSource<bool> taskCompletionSource;

		internal void DFMMBEECEMJ(JMONJFCHFJH task, object userData)
		{
			if (token.IsCancellationRequested)
			{
				task.OFCHJEBIIKP();
				token.ThrowIfCancellationRequested();
			}
			else
			{
				taskCompletionSource.TrySetResult(result: true);
			}
		}

		internal void OMLNCDHEHCM()
		{
			lambdaTaskAsync.OFCHJEBIIKP();
		}

		public LHDGEGNPCIL()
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

		internal void FHMAMBBDFJF(JMONJFCHFJH task, object userData)
		{
			if (token.IsCancellationRequested)
			{
				task.OFCHJEBIIKP();
				token.ThrowIfCancellationRequested();
			}
		}

		internal void KHMPCCNIELK(JMONJFCHFJH task, object userData)
		{
			if (!token.IsCancellationRequested)
			{
				taskCompletionSource.TrySetCanceled();
			}
		}
	}

	private static readonly JsonSerializer EJJLJHAOGAA = JsonSerializer.CreateDefault();

	private static readonly StringWriter CBFELBFHMGN = new StringWriter();

	[AsyncStateMachine(typeof(IHLIODPLKLO))]
	public static UniTask JMOKFINGEAO(this Animator JODIKCJCEIP, string EFGBOBEHCGC, CancellationToken FLJLLILPOHI = default(CancellationToken))
	{
		IHLIODPLKLO stateMachine = default;
		stateMachine.animator = JODIKCJCEIP;
		stateMachine.animName = EFGBOBEHCGC;
		stateMachine.token = FLJLLILPOHI;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static bool GJKJMMODDDK(this FAKAOGGEFPN OOOGHJHIOOK)
	{
		if (OOOGHJHIOOK == null)
		{
			throw new Exception("user is null!");
		}
		return Singleton<PDAFHONNGIH>.Instance.GJKJMMODDDK(OOOGHJHIOOK.EEKPIJAHOFK);
	}

	public static void HDHBFBKEMND<T>(this List<T> OFJKJKKKONM) where T : OHHIHILEOGG
	{
		if (OFJKJKKKONM == null)
		{
			return;
		}
		foreach (T item in OFJKJKKKONM)
		{
			item.OOBMAFNFHCM();
		}
	}

	public static void IOBENOIMPFL<TKey, TValue>(this IDictionary<TKey, TValue> ELPCHDDGFPI, TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		if (ELPCHDDGFPI != null)
		{
			if (ELPCHDDGFPI.ContainsKey(JJHIEGJDPCP))
			{
				ELPCHDDGFPI.set_Item(JJHIEGJDPCP, IMBDBDFDNLH);
			}
			else
			{
				ELPCHDDGFPI.Add(JJHIEGJDPCP, IMBDBDFDNLH);
			}
		}
	}

	public static bool PDGJBGCPCDD(this int CLPIBAHMDDP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	public static Vector3Int HHLGOOLOMOG(this string EFBNCCHMFCE)
	{
		string[] array = EFBNCCHMFCE.Trim('(', ')').Split(',');
		Vector3Int zero = Vector3Int.zero;
		if (array.Length != 0)
		{
			zero.x = int.Parse(array[0]);
		}
		if (array.Length > 1)
		{
			zero.y = int.Parse(array[1]);
		}
		if (array.Length > 2)
		{
			zero.z = int.Parse(array[2]);
		}
		return zero;
	}

	public static void AFNPHLIEGKK(this RectTransform IMJEPJKHLDA, AACPACOELMO FJDLAKJKJLE, int AIJEGINEDJP = 0, int FFEENLBCEIF = 0)
	{
		IMJEPJKHLDA.anchoredPosition = new Vector3(AIJEGINEDJP, FFEENLBCEIF, 0f);
		switch (FJDLAKJKJLE)
		{
		case AACPACOELMO.TopLeft:
			IMJEPJKHLDA.anchorMin = new Vector2(0f, 1f);
			IMJEPJKHLDA.anchorMax = new Vector2(0f, 1f);
			break;
		case AACPACOELMO.TopCenter:
			IMJEPJKHLDA.anchorMin = new Vector2(0.5f, 1f);
			IMJEPJKHLDA.anchorMax = new Vector2(0.5f, 1f);
			break;
		case AACPACOELMO.TopRight:
			IMJEPJKHLDA.anchorMin = new Vector2(1f, 1f);
			IMJEPJKHLDA.anchorMax = new Vector2(1f, 1f);
			break;
		case AACPACOELMO.MiddleLeft:
			IMJEPJKHLDA.anchorMin = new Vector2(0f, 0.5f);
			IMJEPJKHLDA.anchorMax = new Vector2(0f, 0.5f);
			break;
		case AACPACOELMO.MiddleCenter:
			IMJEPJKHLDA.anchorMin = new Vector2(0.5f, 0.5f);
			IMJEPJKHLDA.anchorMax = new Vector2(0.5f, 0.5f);
			break;
		case AACPACOELMO.MiddleRight:
			IMJEPJKHLDA.anchorMin = new Vector2(1f, 0.5f);
			IMJEPJKHLDA.anchorMax = new Vector2(1f, 0.5f);
			break;
		case AACPACOELMO.BottomLeft:
			IMJEPJKHLDA.anchorMin = new Vector2(0f, 0f);
			IMJEPJKHLDA.anchorMax = new Vector2(0f, 0f);
			break;
		case AACPACOELMO.BottonCenter:
			IMJEPJKHLDA.anchorMin = new Vector2(0.5f, 0f);
			IMJEPJKHLDA.anchorMax = new Vector2(0.5f, 0f);
			break;
		case AACPACOELMO.BottomRight:
			IMJEPJKHLDA.anchorMin = new Vector2(1f, 0f);
			IMJEPJKHLDA.anchorMax = new Vector2(1f, 0f);
			break;
		case AACPACOELMO.HorStretchTop:
			IMJEPJKHLDA.anchorMin = new Vector2(0f, 1f);
			IMJEPJKHLDA.anchorMax = new Vector2(1f, 1f);
			break;
		case AACPACOELMO.HorStretchMiddle:
			IMJEPJKHLDA.anchorMin = new Vector2(0f, 0.5f);
			IMJEPJKHLDA.anchorMax = new Vector2(1f, 0.5f);
			break;
		case AACPACOELMO.HorStretchBottom:
			IMJEPJKHLDA.anchorMin = new Vector2(0f, 0f);
			IMJEPJKHLDA.anchorMax = new Vector2(1f, 0f);
			break;
		case AACPACOELMO.VertStretchLeft:
			IMJEPJKHLDA.anchorMin = new Vector2(0f, 0f);
			IMJEPJKHLDA.anchorMax = new Vector2(0f, 1f);
			break;
		case AACPACOELMO.VertStretchCenter:
			IMJEPJKHLDA.anchorMin = new Vector2(0.5f, 0f);
			IMJEPJKHLDA.anchorMax = new Vector2(0.5f, 1f);
			break;
		case AACPACOELMO.VertStretchRight:
			IMJEPJKHLDA.anchorMin = new Vector2(1f, 0f);
			IMJEPJKHLDA.anchorMax = new Vector2(1f, 1f);
			break;
		case AACPACOELMO.StretchAll:
			IMJEPJKHLDA.anchorMin = new Vector2(0f, 0f);
			IMJEPJKHLDA.anchorMax = new Vector2(1f, 1f);
			break;
		case AACPACOELMO.BottomStretch:
			break;
		}
	}

	public static bool GMDCNGCFFBD(this FAKAOGGEFPN OOOGHJHIOOK)
	{
		if (OOOGHJHIOOK == null)
		{
			throw new Exception("user is null!");
		}
		if (Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO == null)
		{
			return false;
		}
		return OOOGHJHIOOK.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FMMHLGLPKKM;
	}

	public static bool PDGJBGCPCDD(this OOBABDMOAKP CLPIBAHMDDP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	public static string NGIDNAJGJGE<T>(this T BPNAMLNEDMJ) where T : IMessage
	{
		return JsonFormatter.ToDiagnosticString(BPNAMLNEDMJ);
	}

	public static void DKKIBEHEEDL(this RectTransform APGDOBGPBLP, float CFNDFBIBMJE)
	{
		APGDOBGPBLP.offsetMax = new Vector2(APGDOBGPBLP.offsetMax.x, 0f - CFNDFBIBMJE);
	}

	public static string HKMKDOGKGEL(this TimeSpan MDKFJOCPIPP)
	{
		string text = "";
		if (MDKFJOCPIPP.Days != 0)
		{
			text = text + Mathf.Abs(MDKFJOCPIPP.Days) + HOMJKCMHFCE.OEFJKLGKDEC(53);
		}
		if (MDKFJOCPIPP.Hours != 0)
		{
			text = text + Mathf.Abs(MDKFJOCPIPP.Hours) + HOMJKCMHFCE.OEFJKLGKDEC(52);
		}
		if (MDKFJOCPIPP.Minutes != 0)
		{
			text = text + Mathf.Abs(MDKFJOCPIPP.Minutes) + HOMJKCMHFCE.OEFJKLGKDEC(51);
		}
		return text;
	}

	public static List<IList<KeyValuePair<T1, T2>>> ANEDDKNNLBC<T1, T2>(this string EFBNCCHMFCE, char BDOLBJKGIPL, char ICFGAFNFBKB, char BMEBIIPEPCC) where T1 : IConvertible
	{
		List<IList<KeyValuePair<T1, T2>>> list = new List<IList<KeyValuePair<T1, T2>>>();
		string[] array = EFBNCCHMFCE.Split(BDOLBJKGIPL);
		foreach (string obj in array)
		{
			if (string.IsNullOrWhiteSpace(obj))
			{
				throw new Exception("ToKeyValuePairsList失败，multiElementsStrArr存在NullOrWhiteSpace的Element！");
			}
			string[] array2 = obj.Split(ICFGAFNFBKB);
			List<KeyValuePair<T1, T2>> list2 = new List<KeyValuePair<T1, T2>>();
			string[] array3 = array2;
			foreach (string obj2 in array3)
			{
				if (string.IsNullOrWhiteSpace(obj2))
				{
					throw new Exception("ToKeyValuePairsList失败，kvPairElementStrArr存在NullOrWhiteSpace的Element！");
				}
				string[] array4 = obj2.Split(BMEBIIPEPCC);
				if (array4.Length != 2)
				{
					throw new Exception("ToKeyValuePairsList失败，kvPairStr.Length != 2！");
				}
				T1 key = (T1)Convert.ChangeType(array4[0], typeof(T1));
				T2 value = (T2)Convert.ChangeType(array4[1], typeof(T2));
				list2.Add(new KeyValuePair<T1, T2>(key, value));
			}
			list.Add(list2);
		}
		return list;
	}

	public static void LGCJMEHGKBH<TKey, TValue>(this IDictionary<TKey, List<TValue>> ELPCHDDGFPI, TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		if (ELPCHDDGFPI != null)
		{
			if (!ELPCHDDGFPI.TryGetValue(JJHIEGJDPCP, out var value))
			{
				List<TValue> list;
				ELPCHDDGFPI.set_Item(JJHIEGJDPCP, list = new List<TValue>());
				value = list;
			}
			value.Add(IMBDBDFDNLH);
		}
	}

	[AsyncStateMachine(typeof(PHKKPCDFPFP))]
	public static UniTask DLHJPDJKNNG(this Animator JODIKCJCEIP, string ADFAFGDMBLM, int MOBGPOBABKP)
	{
		PHKKPCDFPFP stateMachine = default;
		stateMachine.animator = JODIKCJCEIP;
		stateMachine.triggerName = ADFAFGDMBLM;
		stateMachine.triggerParam = MOBGPOBABKP;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static string NGIDNAJGJGE(this object BPNAMLNEDMJ)
	{
		try
		{
			CBFELBFHMGN.GetStringBuilder().Clear();
			EJJLJHAOGAA.Serialize(CBFELBFHMGN, BPNAMLNEDMJ);
			return CBFELBFHMGN.ToString();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"{arg}");
			return string.Empty;
		}
	}

	[AsyncStateMachine(typeof(JKCOBPCPOOH))]
	public static UniTask FGGPLENKIDM(this Animator JODIKCJCEIP, string EFGBOBEHCGC)
	{
		JKCOBPCPOOH stateMachine = default;
		stateMachine.animator = JODIKCJCEIP;
		stateMachine.animName = EFGBOBEHCGC;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void DGGHCHADFCB(this RectTransform APGDOBGPBLP, float KOKKONFAHHP)
	{
		APGDOBGPBLP.offsetMax = new Vector2(0f - KOKKONFAHHP, APGDOBGPBLP.offsetMax.y);
	}

	public static async Task LFCIBIJEMJO(this JMONJFCHFJH PHBHLACHJCM, CancellationToken FLJLLILPOHI)
	{
		LHDGEGNPCIL CS_0024_003C_003E8__locals17 = new LHDGEGNPCIL();
		CS_0024_003C_003E8__locals17.token = FLJLLILPOHI;
		if (PHBHLACHJCM == null)
		{
			throw new ArgumentNullException("gfTask is null! AsTask失败!");
		}
		if ((CS_0024_003C_003E8__locals17.lambdaTaskAsync = PHBHLACHJCM as NJAHFIIIBEB.CEEEABDKJKP) == null)
		{
			throw new ArgumentException("GF.AsyncTask.ITask并不是LambdaTaskAsync, 无法AsTask!");
		}
		if (!PHBHLACHJCM.AFFJPPPMDLD() || CS_0024_003C_003E8__locals17.token.IsCancellationRequested)
		{
			return;
		}
		CS_0024_003C_003E8__locals17.token.Register(() =>
		{
			CS_0024_003C_003E8__locals17.lambdaTaskAsync.OFCHJEBIIKP();
		});
		CS_0024_003C_003E8__locals17.taskCompletionSource = new TaskCompletionSource<bool>();
		CS_0024_003C_003E8__locals17.lambdaTaskAsync.NGGHIBNGJOP((JMONJFCHFJH task, object userData) =>
		{
			if (CS_0024_003C_003E8__locals17.token.IsCancellationRequested)
			{
				task.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals17.token.ThrowIfCancellationRequested();
			}
		});
		CS_0024_003C_003E8__locals17.lambdaTaskAsync.OPBAHKDGJKJ((JMONJFCHFJH task, object userData) =>
		{
			if (!CS_0024_003C_003E8__locals17.token.IsCancellationRequested)
			{
				CS_0024_003C_003E8__locals17.taskCompletionSource.TrySetCanceled();
			}
		});
		CS_0024_003C_003E8__locals17.lambdaTaskAsync.LANABCFKEAD((JMONJFCHFJH task, object userData) =>
		{
			if (CS_0024_003C_003E8__locals17.token.IsCancellationRequested)
			{
				task.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals17.token.ThrowIfCancellationRequested();
			}
			else
			{
				CS_0024_003C_003E8__locals17.taskCompletionSource.TrySetResult(result: true);
			}
		});
		await CS_0024_003C_003E8__locals17.taskCompletionSource.Task;
	}

	public static void OEFGNEODIHL(this Text EFAOABPGIJN)
	{
		EFAOABPGIJN.color = BJELBPNBMGF.PBDNFGKKNGN();
	}

	public static void LLMGIEBKEDP(this RectTransform IMJEPJKHLDA, KFKBJFIBKKB AIHIBIFENJL)
	{
		switch (AIHIBIFENJL)
		{
		case KFKBJFIBKKB.TopLeft:
			IMJEPJKHLDA.pivot = new Vector2(0f, 1f);
			break;
		case KFKBJFIBKKB.TopCenter:
			IMJEPJKHLDA.pivot = new Vector2(0.5f, 1f);
			break;
		case KFKBJFIBKKB.TopRight:
			IMJEPJKHLDA.pivot = new Vector2(1f, 1f);
			break;
		case KFKBJFIBKKB.MiddleLeft:
			IMJEPJKHLDA.pivot = new Vector2(0f, 0.5f);
			break;
		case KFKBJFIBKKB.MiddleCenter:
			IMJEPJKHLDA.pivot = new Vector2(0.5f, 0.5f);
			break;
		case KFKBJFIBKKB.MiddleRight:
			IMJEPJKHLDA.pivot = new Vector2(1f, 0.5f);
			break;
		case KFKBJFIBKKB.BottomLeft:
			IMJEPJKHLDA.pivot = new Vector2(0f, 0f);
			break;
		case KFKBJFIBKKB.BottomCenter:
			IMJEPJKHLDA.pivot = new Vector2(0.5f, 0f);
			break;
		case KFKBJFIBKKB.BottomRight:
			IMJEPJKHLDA.pivot = new Vector2(1f, 0f);
			break;
		}
	}

	[AsyncStateMachine(typeof(ADDCGMFOMHF))]
	public static UniTask KFKKICJDHBL(this Animator JODIKCJCEIP, string EFGBOBEHCGC, int IMBDBDFDNLH, CancellationToken FLJLLILPOHI = default(CancellationToken))
	{
		ADDCGMFOMHF stateMachine = default;
		stateMachine.animator = JODIKCJCEIP;
		stateMachine.animName = EFGBOBEHCGC;
		stateMachine.value = IMBDBDFDNLH;
		stateMachine.token = FLJLLILPOHI;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void HIBOLFFMMNI<T>(this List<T> OFJKJKKKONM) where T : OHHIHILEOGG
	{
		if (OFJKJKKKONM == null)
		{
			return;
		}
		foreach (T item in OFJKJKKKONM)
		{
			item.GCOIBHGFMOC();
		}
		OFJKJKKKONM.Clear();
	}

	public static void FAHKBGEIHCB(this RectTransform APGDOBGPBLP, float MDANKFBCFDK)
	{
		APGDOBGPBLP.offsetMin = new Vector2(MDANKFBCFDK, APGDOBGPBLP.offsetMin.y);
	}

	public static double JKJOPJLNFIP(this Animator JODIKCJCEIP, string EFGBOBEHCGC)
	{
		return HNPDKPBBNJF.JKJOPJLNFIP(JODIKCJCEIP, EFGBOBEHCGC);
	}

	public static Color AHNBGHIEPGF(this string BAALFJFKOCA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (short)/*Error near IL_0005: Stack underflow*/;
			/*Error near IL_0005: ldloc 1 (out-of-bounds)*/;
		}
		if (6L < (long)checked((ulong)/*Error near IL_0007: ldarg 1 (out-of-bounds)*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static void OCCHNGCMPBF(this RectTransform APGDOBGPBLP, float KJAICMGBEOB)
	{
		APGDOBGPBLP.offsetMin = new Vector2(APGDOBGPBLP.offsetMin.x, KJAICMGBEOB);
	}

	public static void BOCNBCKMHOI(this GameObject PJIBLJBPEAO, bool ECACABAAFDJ)
	{
		if (PJIBLJBPEAO.activeSelf != ECACABAAFDJ)
		{
			PJIBLJBPEAO.SetActive(ECACABAAFDJ);
		}
	}

	public static void CANAJMOAMLK<T>(this List<T> OCFPBMHKNFO, List<T> IMJEPJKHLDA, uint INLLLLLKLDA = 0u, uint CCFNJIAIHMB = 0u)
	{
		if (IMJEPJKHLDA == null)
		{
			return;
		}
		if (OCFPBMHKNFO == null)
		{
			LoggerHelper.Error("复制失败，数组未初始化");
			return;
		}
		if (INLLLLLKLDA >= IMJEPJKHLDA.Count)
		{
			LoggerHelper.Error($"复制失败，起始位置{INLLLLLKLDA}超出源数组大小{IMJEPJKHLDA.Count}");
			return;
		}
		if (CCFNJIAIHMB == 0)
		{
			CCFNJIAIHMB = (uint)IMJEPJKHLDA.Count - INLLLLLKLDA;
		}
		else if (CCFNJIAIHMB + INLLLLLKLDA > IMJEPJKHLDA.Count)
		{
			LoggerHelper.Error($"复制失败，从{INLLLLLKLDA}开始复制{CCFNJIAIHMB}个数据，超出源数组大小{IMJEPJKHLDA.Count}");
			return;
		}
		OCFPBMHKNFO.Clear();
		for (int i = (int)INLLLLLKLDA; i < INLLLLLKLDA + CCFNJIAIHMB; i++)
		{
			OCFPBMHKNFO.Add(IMJEPJKHLDA.get_Item(i));
		}
	}
}
