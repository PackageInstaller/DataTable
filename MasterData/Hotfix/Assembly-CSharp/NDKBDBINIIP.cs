using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

public class NDKBDBINIIP : BAOOGDJIBNK
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OOBOKNEGCPM : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NDKBDBINIIP _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			NDKBDBINIIP nDKBDBINIIP = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0020;
				}
				if (num == 1)
				{
					goto IL_00de;
				}
				goto IL_014d;
				IL_00b8:
				object obj;
				int num2;
				if (num2 == 1)
				{
					Exception ex = (Exception)obj;
					UnityEngine.Debug.LogWarning("[CombatLogProxy] 发送循环意外中断，将自动重启（此期间日志可能丢失）: " + ex.Message);
					goto IL_00de;
				}
				goto IL_014d;
				IL_014d:
				if (!token.IsCancellationRequested)
				{
					num2 = 0;
					goto IL_0020;
				}
				goto end_IL_000e;
				IL_00de:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 1)
					{
						awaiter = UniTask.DelayFrame(1, PlayerLoopTiming.Update, token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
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
				catch (OperationCanceledException)
				{
					goto end_IL_000e;
				}
				goto IL_014d;
				IL_0020:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = nDKBDBINIIP.GIIPCEIDJPL(token).GetAwaiter();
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
				catch (OperationCanceledException) when (token.IsCancellationRequested)
				{
				}
				catch (Exception ex4)
				{
					obj = ex4;
					num2 = 1;
					goto IL_00b8;
				}
				end_IL_000e:;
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
	private struct GCBILELMBJC : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NDKBDBINIIP _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			NDKBDBINIIP nDKBDBINIIP = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_01bd;
				}
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_01b6;
				IL_01b6:
				awaiter.GetResult();
				goto IL_01bd;
				IL_01bd:
				if (!token.IsCancellationRequested && nDKBDBINIIP.KOKEKJAEJKP)
				{
					nDKBDBINIIP.DPLIEEEDDPB.Clear();
					Queue<string> hDBPHNOMLJN = nDKBDBINIIP.HDBPHNOMLJN;
					bool lockTaken = false;
					try
					{
						Monitor.Enter(hDBPHNOMLJN, ref lockTaken);
						while (nDKBDBINIIP.DPLIEEEDDPB.Count < 50 && nDKBDBINIIP.HDBPHNOMLJN.Count > 0)
						{
							nDKBDBINIIP.DPLIEEEDDPB.Add(nDKBDBINIIP.HDBPHNOMLJN.Dequeue());
						}
					}
					finally
					{
						if (num < 0 && lockTaken)
						{
							Monitor.Exit(hDBPHNOMLJN);
						}
					}
					if (nDKBDBINIIP.DPLIEEEDDPB.Count > 0)
					{
						int num2 = -1;
						for (int i = 0; i < nDKBDBINIIP.DPLIEEEDDPB.Count; i++)
						{
							try
							{
								nDKBDBINIIP.NILCGCNPAKF.LOICCCNFFCA(nDKBDBINIIP.MGJGOCBBEHK.MHNDHHHNDFB("DEBUG", nDKBDBINIIP.DPLIEEEDDPB.get_Item(i)));
							}
							catch (Exception ex)
							{
								UnityEngine.Debug.LogWarning("[CombatLogProxy] Send 失败（重新入队，下帧重试）: " + ex.Message);
								num2 = i;
								break;
							}
						}
						if (num2 >= 0)
						{
							hDBPHNOMLJN = nDKBDBINIIP.HDBPHNOMLJN;
							lockTaken = false;
							try
							{
								Monitor.Enter(hDBPHNOMLJN, ref lockTaken);
								for (int j = num2; j < nDKBDBINIIP.DPLIEEEDDPB.Count; j++)
								{
									nDKBDBINIIP.HDBPHNOMLJN.Enqueue(nDKBDBINIIP.DPLIEEEDDPB.get_Item(j));
								}
							}
							finally
							{
								if (num < 0 && lockTaken)
								{
									Monitor.Exit(hDBPHNOMLJN);
								}
							}
						}
					}
					awaiter = UniTask.DelayFrame(1, PlayerLoopTiming.Update, token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01b6;
				}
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

	private IIDFNNINBOP NILCGCNPAKF;

	private HMMODPJENFL MGJGOCBBEHK;

	private Queue<string> HDBPHNOMLJN = new Queue<string>();

	private volatile bool KOKEKJAEJKP;

	private long COACHGFPJNP;

	private int EFLBGKOLNJC;

	private CancellationTokenSource KHLMMKNMPFP;

	private const int LMIJKCPPKCM = 50;

	private readonly List<string> DPLIEEEDDPB = new List<string>(50);

	private void OLJACLNGNHB()
	{
		EFLBGKOLNJC = Time.frameCount;
	}

	public void CKHGCCLDHFA(object DKMPBDOFJNA)
	{
		//Discarded unreachable code: IL_0009, IL_004c
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004c*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ >= /*Error near IL_000e: Stack underflow*/<< (int)/*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0013: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void OFCHJEBIIKP()
	{
		KOKEKJAEJKP = false;
		KHLMMKNMPFP?.Cancel();
		KHLMMKNMPFP?.Dispose();
		KHLMMKNMPFP = null;
		GOMDBFPOGGC();
		List<string> list = null;
		lock (HDBPHNOMLJN)
		{
			if (HDBPHNOMLJN.Count > 0)
			{
				list = new List<string>(HDBPHNOMLJN);
				HDBPHNOMLJN.Clear();
			}
		}
		if (list != null)
		{
			foreach (string item in list)
			{
				NILCGCNPAKF?.LOICCCNFFCA(MGJGOCBBEHK.MHNDHHHNDFB("DEBUG", item));
			}
		}
		NILCGCNPAKF?.Dispose();
	}

	private void GOMDBFPOGGC()
	{
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		PlayerLoopSystem[] subSystemList = currentPlayerLoop.subSystemList;
		for (int i = 0; i < subSystemList.Length; i++)
		{
			if (subSystemList[i].type == typeof(Update))
			{
				ref PlayerLoopSystem.UpdateFunction updateDelegate = ref subSystemList[i].updateDelegate;
				updateDelegate = (PlayerLoopSystem.UpdateFunction)Delegate.Remove(updateDelegate, new PlayerLoopSystem.UpdateFunction(OLJACLNGNHB));
			}
		}
		PlayerLoop.SetPlayerLoop(currentPlayerLoop);
	}

	public void CKHGCCLDHFA(string DKMPBDOFJNA)
	{
		//Discarded unreachable code: IL_0009, IL_004c
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004c*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ >= /*Error near IL_000e: Stack underflow*/<< (int)/*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0013: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	[AsyncStateMachine(typeof(GCBILELMBJC))]
	private UniTask GIIPCEIDJPL(CancellationToken FLJLLILPOHI)
	{
		GCBILELMBJC stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.token = FLJLLILPOHI;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(OOBOKNEGCPM))]
	private UniTask OAGHIIDDGIK(CancellationToken FLJLLILPOHI)
	{
		OOBOKNEGCPM stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.token = FLJLLILPOHI;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void NPDMGKJOMDO(string HGKJHPPGJMA)
	{
		if (KOKEKJAEJKP || NILCGCNPAKF != null)
		{
			OFCHJEBIIKP();
		}
		JFIOOBCDKCO kJLDMPIDMEC = JFIOOBCDKCO.MCJIKJFDIIN(HGKJHPPGJMA);
		try
		{
			NILCGCNPAKF = new IIDFNNINBOP(kJLDMPIDMEC);
			MGJGOCBBEHK = new HMMODPJENFL(kJLDMPIDMEC);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("[CombatLogProxy] 初始化失败，日志功能不可用: " + ex.Message);
			return;
		}
		KOKEKJAEJKP = true;
		KHLMMKNMPFP = new CancellationTokenSource();
		EGAAFFHKAAL();
		OAGHIIDDGIK(KHLMMKNMPFP.Token).Forget((Exception e) =>
		{
			UnityEngine.Debug.LogError($"[CombatLogProxy] 发送监控层意外退出: {e}");
		});
	}

	private void EGAAFFHKAAL()
	{
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		PlayerLoopSystem[] subSystemList = currentPlayerLoop.subSystemList;
		for (int i = 0; i < subSystemList.Length; i++)
		{
			if (subSystemList[i].type == typeof(Update))
			{
				ref PlayerLoopSystem.UpdateFunction updateDelegate = ref subSystemList[i].updateDelegate;
				updateDelegate = (PlayerLoopSystem.UpdateFunction)Delegate.Combine(updateDelegate, new PlayerLoopSystem.UpdateFunction(OLJACLNGNHB));
			}
		}
		PlayerLoop.SetPlayerLoop(currentPlayerLoop);
	}
}
