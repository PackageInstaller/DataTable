using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using LogEngine;
using UnityEngine;

public class EPGJDHKJILJ
{
	public struct PLKIBKAGMEH
	{
		public BDKIMGAMFOB OJPOIHFEIFG;

		public GAJDDNJEECG IPHBHCAHHIN;

		public int JGHOMMNALCB;

		public uint HFECNFHCGGM;

		public bool HACDKFALHOD
		{
			get
			{
				if (OJPOIHFEIFG == null)
				{
					return IPHBHCAHHIN != null;
				}
				return true;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LACGDILBDKI : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public NKLPIPAEHCL cmdData;

		public EPGJDHKJILJ _003C_003E4__this;

		public CancellationToken cts;

		public bool needThrow;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EPGJDHKJILJ ePGJDHKJILJ = _003C_003E4__this;
			GameObject result2;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fb;
				}
				if (num != 1)
				{
					if (cmdData.DELEFPEPFFN.Count > 0)
					{
						ePGJDHKJILJ.GDMGFGKOGMN = ePGJDHKJILJ.KONNCEKDEFC(cmdData.DELEFPEPFFN);
						if (ePGJDHKJILJ.GDMGFGKOGMN.HACDKFALHOD)
						{
							LoggerHelper.Info($"[Tutorial - {ePGJDHKJILJ.INDEKEJGNPI}] ScrollTo index:{ePGJDHKJILJ.GDMGFGKOGMN.JGHOMMNALCB}   Frame:{Time.frameCount}");
							awaiter = ePGJDHKJILJ.PPILAFNGLCD(cmdData, cts, needThrow).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00fb;
						}
					}
					awaiter = ePGJDHKJILJ.MKCBHPIKCAN(cmdData, needThrow, cts).GetAwaiter();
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
				GameObject result = awaiter.GetResult();
				ePGJDHKJILJ.DEEIBJADCBF = result;
				result2 = ePGJDHKJILJ.DEEIBJADCBF;
				goto end_IL_000e;
				IL_00fb:
				result = awaiter.GetResult();
				ePGJDHKJILJ.DEEIBJADCBF = result;
				result2 = ePGJDHKJILJ.DEEIBJADCBF;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct ANEJDEPCBIP : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public EPGJDHKJILJ _003C_003E4__this;

		public CancellationToken cts;

		public NKLPIPAEHCL cmdData;

		public bool needThrow;

		private float _003Ctimeout_003E5__2;

		private float _003Ctimer_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<GameObject>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EPGJDHKJILJ ePGJDHKJILJ = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask.Awaiter awaiter2;
				UniTask<GameObject>.Awaiter awaiter;
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF2;
				GameObject dCCDFAPMDGF2;
				GameObject gameObject2;
				switch (num)
				{
				default:
				{
					if (ePGJDHKJILJ.GDMGFGKOGMN.OJPOIHFEIFG != null)
					{
						_003Ctimeout_003E5__2 = 10f;
						_003Ctimer_003E5__3 = _003Ctimeout_003E5__2;
						goto IL_017b;
					}
					KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
					if (mCCHHLJGDBF == null || !mCCHHLJGDBF.MLLNNPOCEDM.name.Contains(cmdData.AHIABEJBMFA) || !(mCCHHLJGDBF is EMNLCOAIBBB eMNLCOAIBBB))
					{
						goto IL_03a8;
					}
					eMNLCOAIBBB.CHMBEHKCGJE(ePGJDHKJILJ.GDMGFGKOGMN.JGHOMMNALCB);
					GameObject dCCDFAPMDGF = ePGJDHKJILJ.GDMGFGKOGMN.IPHBHCAHHIN.PCCLKMAPDHD(ePGJDHKJILJ.GDMGFGKOGMN.HFECNFHCGGM);
					GameObject gameObject = ePGJDHKJILJ.OJIFJDDEMIE(dCCDFAPMDGF, cmdData.PGIPFILMOCE, needThrow);
					if (!(gameObject != null))
					{
						goto IL_03a8;
					}
					result = gameObject;
					goto end_IL_000e;
				}
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				case 1:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0174;
				case 2:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0210;
				case 3:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_03a8:
					awaiter = ePGJDHKJILJ.MKCBHPIKCAN(cmdData, needThrow, cts).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					break;
					IL_017b:
					if (ePGJDHKJILJ.GDMGFGKOGMN.OJPOIHFEIFG.JMPMDLNJKKJ)
					{
						ePGJDHKJILJ.GDMGFGKOGMN.OJPOIHFEIFG.CHMBEHKCGJE(ePGJDHKJILJ.GDMGFGKOGMN.JGHOMMNALCB, IBNEEGGFFAD: false);
						awaiter2 = UniTask.DelayFrame(5, PlayerLoopTiming.Update, cts).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0210;
					}
					if (KECMOMBLHJL.DDKKIEHMBEG)
					{
						awaiter2 = UniTask.Yield(cts).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_00b7;
					}
					if (!(_003Ctimer_003E5__3 < 0f))
					{
						_003Ctimer_003E5__3 -= Time.unscaledDeltaTime;
						awaiter2 = UniTask.Yield(cts).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0174;
					}
					Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"[Tutorial - {ePGJDHKJILJ.INDEKEJGNPI}] 等待{_003Ctimeout_003E5__2}s后, scrollerController还是处于未激活状态!");
					result = null;
					goto end_IL_000e;
					IL_02c5:
					if (needThrow)
					{
						throw new Exception($"[Tutorial - {ePGJDHKJILJ.INDEKEJGNPI}] 虚拟列表: 目标item未找到, ScrollIndex:{ePGJDHKJILJ.GDMGFGKOGMN.JGHOMMNALCB}");
					}
					result = null;
					goto end_IL_000e;
					IL_0174:
					awaiter2.GetResult();
					goto IL_017b;
					IL_0210:
					awaiter2.GetResult();
					mCCHHLJGDBF2 = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
					if (mCCHHLJGDBF2 == null || !mCCHHLJGDBF2.MLLNNPOCEDM.name.Contains(cmdData.AHIABEJBMFA))
					{
						goto IL_02c5;
					}
					dCCDFAPMDGF2 = ePGJDHKJILJ.GDMGFGKOGMN.IPHBHCAHHIN?.PCCLKMAPDHD(ePGJDHKJILJ.GDMGFGKOGMN.HFECNFHCGGM) ?? ePGJDHKJILJ.GDMGFGKOGMN.OJPOIHFEIFG.NBLENEFDOAL(ePGJDHKJILJ.GDMGFGKOGMN.JGHOMMNALCB);
					gameObject2 = ePGJDHKJILJ.OJIFJDDEMIE(dCCDFAPMDGF2, cmdData.PGIPFILMOCE, needThrow);
					if (!(gameObject2 != null))
					{
						goto IL_02c5;
					}
					result = gameObject2;
					goto end_IL_000e;
					IL_00b7:
					awaiter2.GetResult();
					goto IL_017b;
				}
				result = awaiter.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private sealed class BINMAPFPACG
	{
		public NKLPIPAEHCL cmdData;

		public bool needThrow;

		public BINMAPFPACG()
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

		internal UniTask<GameObject> BJKKOODOBPL(CancellationToken token)
		{
			return POIKMNKBCAF.BJFDOJOFELG.MKGJHOMCNJL(cmdData, needThrow, token);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OOGFAFDJFKJ : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public NKLPIPAEHCL cmdData;

		public bool needThrow;

		public EPGJDHKJILJ _003C_003E4__this;

		public CancellationToken cts;

		private BINMAPFPACG _003C_003E8__1;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EPGJDHKJILJ ePGJDHKJILJ = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					_003C_003E8__1 = new BINMAPFPACG();
					_003C_003E8__1.cmdData = cmdData;
					_003C_003E8__1.needThrow = needThrow;
					awaiter = ePGJDHKJILJ.HKPPGBHCAHK((CancellationToken token) => POIKMNKBCAF.BJFDOJOFELG.MKGJHOMCNJL(_003C_003E8__1.cmdData, _003C_003E8__1.needThrow, token), cts).GetAwaiter();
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
				result = awaiter.GetResult() ?? ePGJDHKJILJ.NNEGIEHAAFL(_003C_003E8__1.cmdData.JBALMEAODIK, _003C_003E8__1.needThrow);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct FLPJJOBODKN : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public CancellationToken cts;

		public Func<CancellationToken, UniTask<GameObject>> locate;

		public EPGJDHKJILJ _003C_003E4__this;

		private CancellationTokenSource _003ClinkedCts_003E5__2;

		private UniTask<GameObject> _003ClocateTask_003E5__3;

		private float _003Ctimeout_003E5__4;

		private float _003Ctimer_003E5__5;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EPGJDHKJILJ ePGJDHKJILJ = _003C_003E4__this;
			GameObject result;
			try
			{
				if ((uint)num > 1u)
				{
					_003ClinkedCts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(cts);
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						if (num != 1)
						{
							_003ClocateTask_003E5__3 = locate(_003ClinkedCts_003E5__2.Token);
							_003Ctimeout_003E5__4 = 10f;
							_003Ctimer_003E5__5 = _003Ctimeout_003E5__4;
							goto IL_01a6;
						}
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_019f;
					}
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
					IL_01a6:
					if (!_003ClocateTask_003E5__3.Status.IsCompleted())
					{
						if (KECMOMBLHJL.DDKKIEHMBEG)
						{
							awaiter = UniTask.Yield(cts).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00da;
						}
						_003Ctimer_003E5__5 -= Time.unscaledDeltaTime;
						if (!(_003Ctimer_003E5__5 < 0f))
						{
							awaiter = UniTask.Yield(cts).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_019f;
						}
						_003ClinkedCts_003E5__2.Cancel();
						Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"[Tutorial - {ePGJDHKJILJ.INDEKEJGNPI}] 等待{_003Ctimeout_003E5__4}s后, 目标定位仍未完成!");
						result = null;
					}
					else
					{
						result = _003ClocateTask_003E5__3.GetAwaiter().GetResult();
					}
					goto end_IL_0031;
					IL_019f:
					awaiter.GetResult();
					goto IL_01a6;
					IL_00da:
					awaiter.GetResult();
					goto IL_01a6;
					end_IL_0031:;
				}
				finally
				{
					if (num < 0 && _003ClinkedCts_003E5__2 != null)
					{
						((IDisposable)_003ClinkedCts_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private readonly ADMOHHHBPKL INDEKEJGNPI;

	[CompilerGenerated]
	private GameObject HOMIPIDFGDK__BackingField;

	private PLKIBKAGMEH GDMGFGKOGMN;

	public GameObject DEEIBJADCBF
	{
		[CompilerGenerated]
		get
		{
			return HOMIPIDFGDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HOMIPIDFGDK__BackingField = value;
		}
	}

	public PLKIBKAGMEH KBANMGKGBIL => GDMGFGKOGMN;

	public EPGJDHKJILJ(ADMOHHHBPKL INDEKEJGNPI)
	{
		this.INDEKEJGNPI = INDEKEJGNPI;
	}

	public void NNAGOKJGBGC(GameObject PJIBLJBPEAO)
	{
		DEEIBJADCBF = PJIBLJBPEAO;
	}

	[AsyncStateMachine(typeof(OOGFAFDJFKJ))]
	private UniTask<GameObject> MKCBHPIKCAN(NKLPIPAEHCL AODHMFGGAJN, bool PJPIKNJBDFN, CancellationToken OILFKMOCMON)
	{
		OOGFAFDJFKJ stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.cmdData = AODHMFGGAJN;
		stateMachine.needThrow = PJPIKNJBDFN;
		stateMachine.cts = OILFKMOCMON;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(FLPJJOBODKN))]
	private UniTask<GameObject> HKPPGBHCAHK(Func<CancellationToken, UniTask<GameObject>> EBKCGHMFENG, CancellationToken OILFKMOCMON)
	{
		FLPJJOBODKN stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.locate = EBKCGHMFENG;
		stateMachine.cts = OILFKMOCMON;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(LACGDILBDKI))]
	public UniTask<GameObject> AELGLIAFNOM(NKLPIPAEHCL AODHMFGGAJN, CancellationToken OILFKMOCMON, bool PJPIKNJBDFN = true)
	{
		LACGDILBDKI stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.cmdData = AODHMFGGAJN;
		stateMachine.cts = OILFKMOCMON;
		stateMachine.needThrow = PJPIKNJBDFN;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private GameObject OJIFJDDEMIE(GameObject DCCDFAPMDGF, string KGKEKMCDCFA, bool PJPIKNJBDFN)
	{
		if (DCCDFAPMDGF == null)
		{
			return null;
		}
		if (!string.IsNullOrWhiteSpace(KGKEKMCDCFA))
		{
			string[] array = KGKEKMCDCFA.Split(':');
			if (array.Length != 0)
			{
				Transform transform = DCCDFAPMDGF.transform.Find(array[0]);
				if ((bool)transform)
				{
					DCCDFAPMDGF = transform.gameObject;
				}
			}
		}
		ClickResponseComponent componentInChildren = DCCDFAPMDGF.GetComponentInChildren<ClickResponseComponent>(includeInactive: true);
		if (componentInChildren != null)
		{
			return componentInChildren.gameObject;
		}
		if (PJPIKNJBDFN)
		{
			throw new Exception("[Tutorial] 虚拟列表: Item下不存在ClickResponseComponent脚本！！    " + ENGMGLPAKGK.LFABLBHJIIM(DCCDFAPMDGF));
		}
		return null;
	}

	private GameObject NNEGIEHAAFL(uint HNDJFLMBJMI, bool PJPIKNJBDFN = true)
	{
		if (HNDJFLMBJMI == 0)
		{
			return null;
		}
		GlobalTab globalTab = GlobalTab.BNMGLCDJFAD(HNDJFLMBJMI);
		if (globalTab == null)
		{
			if (PJPIKNJBDFN)
			{
				throw new Exception($"GlobalTab Not Found. TabId : {HNDJFLMBJMI}");
			}
			LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] GlobalTab Not Found. TabId : {HNDJFLMBJMI}");
			return null;
		}
		return globalTab.GetComponentInChildren<ClickResponseComponent>().gameObject;
	}

	private PLKIBKAGMEH KONNCEKDEFC(IDictionary<string, string> NJPDMKCIBEE)
	{
		if (NJPDMKCIBEE == null || NJPDMKCIBEE.Count == 0)
		{
			return default;
		}
		Transform transform = null;
		using (IEnumerator<KeyValuePair<string, string>> enumerator = NJPDMKCIBEE.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<string, string> current = enumerator.Current;
				string key = current.Key;
				string[] array = current.Value.Split(FOLNGIKNDAM.BBGAPLBKDPF);
				if (array.Length == 2)
				{
					int num = int.Parse(array[0]);
					uint num2 = uint.Parse(array[1]);
					int num3 = key.IndexOf("Canvas/", StringComparison.CurrentCulture);
					string text = ((num3 != -1) ? key.Substring(num3 + 7) : key);
					text = text.Replace("[Platform]", GameRoot.Instance.AdapterPlatform.ToString());
					transform = (transform ? transform : Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.transform);
					Transform transform2 = transform.Find(text);
					BDKIMGAMFOB bDKIMGAMFOB = null;
					GAJDDNJEECG gAJDDNJEECG = null;
					if (transform2 != null)
					{
						bDKIMGAMFOB = transform2.GetComponent<BDKIMGAMFOB>();
						gAJDDNJEECG = transform2.GetComponent<GAJDDNJEECG>();
					}
					if (bDKIMGAMFOB == null && gAJDDNJEECG == null)
					{
						throw new Exception($"[Tutorial - {INDEKEJGNPI}] 虚拟列表未找到请检查virtual_list_item字段");
					}
					switch (num2)
					{
					case 1u:
					{
						uint num4 = (uint)num;
						int num5 = gAJDDNJEECG?.KJKOMEADLKD(num4) ?? bDKIMGAMFOB.FOFDJMEODGG(num4);
						if (num5 == -1)
						{
							throw new Exception($"[Tutorial - {INDEKEJGNPI}] 虚拟列表ItemId:{num} 未找到!    virtualList: {key}");
						}
						return new PLKIBKAGMEH
						{
							OJPOIHFEIFG = bDKIMGAMFOB,
							IPHBHCAHHIN = gAJDDNJEECG,
							JGHOMMNALCB = num5,
							HFECNFHCGGM = num4
						};
					}
					case 2u:
						return new PLKIBKAGMEH
						{
							OJPOIHFEIFG = bDKIMGAMFOB,
							IPHBHCAHHIN = gAJDDNJEECG,
							JGHOMMNALCB = num,
							HFECNFHCGGM = 0u
						};
					default:
						throw new Exception($"[Tutorial - {INDEKEJGNPI}] VirtualListItem字段有未定义的的类型: {num2}");
					}
				}
				LoggerHelper.Error($"[Tutorial - {INDEKEJGNPI}] virtualList_item字段 解析错误！");
			}
		}
		return default;
	}

	public void GGMBBFPLMHH()
	{
		GDMGFGKOGMN = default;
		DEEIBJADCBF = null;
	}

	[AsyncStateMachine(typeof(ANEJDEPCBIP))]
	private UniTask<GameObject> PPILAFNGLCD(NKLPIPAEHCL AODHMFGGAJN, CancellationToken OILFKMOCMON, bool PJPIKNJBDFN)
	{
		ANEJDEPCBIP stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.cmdData = AODHMFGGAJN;
		stateMachine.cts = OILFKMOCMON;
		stateMachine.needThrow = PJPIKNJBDFN;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
