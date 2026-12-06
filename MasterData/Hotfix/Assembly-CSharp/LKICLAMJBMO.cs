using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

public static class LKICLAMJBMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FLJNBIAHDNL : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public IList<string> pathInfoList;

		public bool needThrow;

		public KOOODOBOGBA.OFPKOLFGBEM uiGroupType;

		public CancellationToken cts;

		public bool waitForReady;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GameObject result2;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = EACNKANKJHI(pathInfoList, needThrow, uiGroupType, cts, waitForReady).GetAwaiter();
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
				GameObject result = awaiter.GetResult();
				if (result == null)
				{
					result2 = null;
				}
				else
				{
					ClickResponseComponent componentInChildren = result.GetComponentInChildren<ClickResponseComponent>(includeInactive: true);
					if (componentInChildren == null)
					{
						if (needThrow)
						{
							throw new Exception("[Tutorial] [UI美术Bug] click_area_position字段选中的目标下没有cast!   clickResponseComponent is null!    " + ENGMGLPAKGK.LFABLBHJIIM(result));
						}
						result2 = null;
					}
					else
					{
						result2 = componentInChildren.gameObject;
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
	private struct LLCAOACLBPL : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public IList<string> pathInfoArray;

		public bool needThrow;

		public CancellationToken cts;

		public bool waitForReady;

		private IEnumerator<string> _003C_003E7__wrap1;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GameObject result;
			try
			{
				if (num == 0)
				{
					goto IL_003a;
				}
				GameObject gameObject = default;
				if (pathInfoArray != null && pathInfoArray.Count != 0)
				{
					gameObject = null;
					_003C_003E7__wrap1 = pathInfoArray.GetEnumerator();
					goto IL_003a;
				}
				result = null;
				goto end_IL_0007;
				IL_003a:
				try
				{
					if (num != 0)
					{
						goto IL_00dc;
					}
					UniTask<GameObject>.Awaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
					IL_00c7:
					gameObject = awaiter.GetResult();
					if (!(gameObject == null))
					{
						goto IL_00dc;
					}
					result = null;
					goto end_IL_0007;
					IL_00dc:
					while (_003C_003E7__wrap1.MoveNext())
					{
						string current = _003C_003E7__wrap1.Current;
						if (string.IsNullOrEmpty(current))
						{
							continue;
						}
						awaiter = HPAPAOPBBPP(current, gameObject, needThrow, cts, waitForReady).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00c7;
					}
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap1 != null)
					{
						_003C_003E7__wrap1.Dispose();
					}
				}
				_003C_003E7__wrap1 = null;
				result = gameObject;
				end_IL_0007:;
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
	private struct CHDHBAIAOPP : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public NKLPIPAEHCL cmdData;

		public bool needThrow;

		public CancellationToken cts;

		public bool waitForReady;

		public ADMOHHHBPKL tutorialType;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = MKGJHOMCNJL(cmdData.BKANHANNJLH, needThrow, KOOODOBOGBA.OFPKOLFGBEM.Default, cts, waitForReady).GetAwaiter();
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
				result = awaiter.GetResult() ?? MKGJHOMCNJL(cmdData.KNDPEKIAGEO, needThrow, tutorialType);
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
	private struct GJOCKPIMHJJ : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public string pathInfo;

		public bool needThrow;

		public GameObject searchRoot;

		public CancellationToken cts;

		public bool waitForReady;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cc;
				}
				string[] array = pathInfo.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (array.Length != 2)
				{
					if (needThrow)
					{
						throw new Exception("[Tutorial] [策划Bug] click_area_position字段 解析错误");
					}
					result = null;
				}
				else
				{
					string text = array[0];
					string text2 = array[1];
					text = text.Replace("[Platform]", GameRoot.Instance.AdapterPlatform.ToString());
					searchRoot = (searchRoot ? searchRoot : Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.gameObject);
					Transform transform = searchRoot.transform.Find(text);
					if (transform == null)
					{
						if (needThrow)
						{
							throw new Exception("[Tutorial] [策划Bug] 目标UI未找到 请检查路径(" + text + ")是否正确字段");
						}
						result = null;
					}
					else
					{
						int num2 = text2.IndexOf('|');
						if (num2 >= 0)
						{
							if (int.TryParse(text2.Substring(0, num2), out var result2) && int.TryParse(text2.Substring(num2 + 1), out var result3))
							{
								BDKIMGAMFOB bDKIMGAMFOB = null;
								GAJDDNJEECG gAJDDNJEECG = null;
								Transform transform2 = transform;
								while (transform2 != null)
								{
									bDKIMGAMFOB = transform2.GetComponent<BDKIMGAMFOB>();
									gAJDDNJEECG = transform2.GetComponent<GAJDDNJEECG>();
									if (bDKIMGAMFOB != null || gAJDDNJEECG != null)
									{
										break;
									}
									transform2 = transform2.parent;
								}
								awaiter = NMDDCEKDDGF(bDKIMGAMFOB, gAJDDNJEECG, result2, result3, needThrow, cts, waitForReady, "hierarchy虚拟列表段 " + text).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_01cc;
							}
							if (needThrow)
							{
								throw new Exception("[Tutorial] [策划Bug] 虚拟列表后缀格式错误(应为id|type): " + text2);
							}
							result = null;
						}
						else
						{
							int num3 = int.Parse(text2);
							if (num3 == 0)
							{
								result = transform.gameObject;
							}
							else
							{
								int num4 = num3 - 1;
								if (num4 > transform.childCount - 1)
								{
									if (needThrow)
									{
										throw new Exception("[Tutorial] [策划Bug] 子物体查找索引越界 请检查click_area_position字段冒号后面的数字");
									}
									result = null;
								}
								else
								{
									result = transform.GetChild(num4).gameObject;
								}
							}
						}
					}
				}
				goto end_IL_0007;
				IL_01cc:
				result = awaiter.GetResult();
				end_IL_0007:;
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
	private sealed class JPJEMDDEOAM
	{
		public bool scrollDone;

		public JPJEMDDEOAM()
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

		internal void ABOFGGDMLPH()
		{
			scrollDone = true;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HKJADNKDIAK : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public BDKIMGAMFOB scroller;

		public GAJDDNJEECG mapper;

		public bool needThrow;

		public string context;

		public int vlType;

		public int vlId;

		public CancellationToken cts;

		public bool waitForReady;

		private JPJEMDDEOAM _003C_003E8__1;

		private int _003Cindex_003E5__2;

		private uint _003CitemId_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private float _003Ctimer_003E5__4;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GameObject result;
			try
			{
				UniTask.Awaiter awaiter;
				GameObject gameObject;
				switch (num)
				{
				default:
					if (scroller == null && mapper == null)
					{
						if (needThrow)
						{
							throw new Exception("[Tutorial] [策划Bug] " + context + " 未找到列表控制器(IScrollerController/IIdToIndexMapper)");
						}
						result = null;
					}
					else
					{
						_003CitemId_003E5__3 = 0u;
						if (vlType != 1)
						{
							_003Cindex_003E5__2 = vlId;
							goto IL_014a;
						}
						_003CitemId_003E5__3 = (uint)vlId;
						_003Cindex_003E5__2 = mapper?.KJKOMEADLKD(_003CitemId_003E5__3) ?? scroller.FOFDJMEODGG(_003CitemId_003E5__3);
						if (_003Cindex_003E5__2 != -1)
						{
							goto IL_014a;
						}
						if (needThrow)
						{
							throw new Exception($"[Tutorial] [策划Bug] {context} ItemId:{vlId} 未找到");
						}
						result = null;
					}
					goto end_IL_0007;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0143;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0262;
				case 2:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0373;
					}
					IL_0269:
					if (!_003C_003E8__1.scrollDone && _003Ctimer_003E5__4 > 0f)
					{
						_003Ctimer_003E5__4 -= Time.unscaledDeltaTime;
						awaiter = UniTask.Yield(cts).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0262;
					}
					_003C_003E8__1 = null;
					goto IL_028d;
					IL_014a:
					if (waitForReady && scroller != null && !scroller.JMPMDLNJKKJ)
					{
						awaiter = UniTask.Yield(cts).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0143;
					}
					if (scroller != null || mapper != null)
					{
						if (scroller != null)
						{
							_003C_003E8__1 = new JPJEMDDEOAM();
							_003C_003E8__1.scrollDone = false;
							scroller.CHMBEHKCGJE(_003Cindex_003E5__2, IBNEEGGFFAD: false, () =>
							{
								_003C_003E8__1.scrollDone = true;
							});
							_003Ctimer_003E5__4 = 2f;
							goto IL_0269;
						}
						goto IL_028d;
					}
					if (needThrow)
					{
						throw new Exception("[Tutorial] [策划Bug] " + context + " 等待期间列表被销毁");
					}
					result = null;
					goto end_IL_0007;
					IL_0262:
					awaiter.GetResult();
					goto IL_0269;
					IL_028d:
					if (vlType != 1)
					{
						gameObject = ((scroller != null) ? scroller.NBLENEFDOAL(_003Cindex_003E5__2) : null);
					}
					else if (mapper != null)
					{
						gameObject = mapper.PCCLKMAPDHD(_003CitemId_003E5__3);
					}
					else
					{
						gameObject = ((scroller != null) ? scroller.NBLENEFDOAL(_003Cindex_003E5__2) : null);
					}
					if (!(gameObject != null))
					{
						if (!waitForReady || (scroller == null && mapper == null))
						{
							break;
						}
						awaiter = UniTask.Yield(cts).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0373;
					}
					result = gameObject;
					goto end_IL_0007;
					IL_0373:
					awaiter.GetResult();
					goto IL_028d;
					IL_0143:
					awaiter.GetResult();
					goto IL_014a;
				}
				if (needThrow)
				{
					throw new Exception($"[Tutorial] [策划Bug] {context} 定位Item失败(index:{_003Cindex_003E5__2}), Item未就绪或列表已销毁");
				}
				result = null;
				end_IL_0007:;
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

	public static GameObject MKGJHOMCNJL(List<KeyValuePair<string, int>> LOOCCIJLAMI, bool PJPIKNJBDFN, ADMOHHHBPKL INDEKEJGNPI)
	{
		if (LOOCCIJLAMI == null || LOOCCIJLAMI.Count == 0)
		{
			return null;
		}
		Transform transform = null;
		int num = 1;
		foreach (KeyValuePair<string, int> item in LOOCCIJLAMI)
		{
			string text = null;
			if (num != 1)
			{
				if (transform == null || transform.childCount < item.Value)
				{
					if (PJPIKNJBDFN)
					{
						throw new Exception($"[策划Bug] 目标节点未找到! 请检查click_area_position字段! pathMap: {LOOCCIJLAMI}");
					}
					return null;
				}
				transform = transform.GetChild(item.Value - 1);
				int num2 = item.Key.IndexOf('/');
				if (num2 != -1)
				{
					text = item.Key.Substring(num2 + 1, item.Key.Length - num2 - 1);
					text = text.Replace("[Platform]", GameRoot.Instance.AdapterPlatform.ToString());
					transform = transform.Find(text);
				}
			}
			else
			{
				int num3 = item.Key.IndexOf("Canvas/", StringComparison.CurrentCulture);
				text = item.Key.Substring(num3 + 7);
				text = text.Replace("[Platform]", GameRoot.Instance.AdapterPlatform.ToString());
				transform = (transform ? transform : Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.transform);
				transform = transform.Find(text);
				num++;
			}
		}
		if (transform == null || transform == Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.transform)
		{
			if (PJPIKNJBDFN)
			{
				throw new Exception($"[策划Bug] 目标节点未找到! 请检查click_area_position字段! pathMap: {LOOCCIJLAMI}");
			}
			return null;
		}
		_ = transform.GetComponent<RectTransform>().pivot != Vector2.one * 0.5f;
		return transform.gameObject;
	}

	[AsyncStateMachine(typeof(CHDHBAIAOPP))]
	public static UniTask<GameObject> MKGJHOMCNJL(NKLPIPAEHCL AODHMFGGAJN, bool PJPIKNJBDFN, ADMOHHHBPKL INDEKEJGNPI, CancellationToken OILFKMOCMON = default(CancellationToken), bool DDPIONCKECG = true)
	{
		CHDHBAIAOPP stateMachine = default;
		stateMachine.cmdData = AODHMFGGAJN;
		stateMachine.needThrow = PJPIKNJBDFN;
		stateMachine.tutorialType = INDEKEJGNPI;
		stateMachine.cts = OILFKMOCMON;
		stateMachine.waitForReady = DDPIONCKECG;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(LLCAOACLBPL))]
	public static UniTask<GameObject> EACNKANKJHI(IList<string> CDHKHELIMIL, bool PJPIKNJBDFN, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default, CancellationToken OILFKMOCMON = default(CancellationToken), bool DDPIONCKECG = true)
	{
		LLCAOACLBPL stateMachine = default;
		stateMachine.pathInfoArray = CDHKHELIMIL;
		stateMachine.needThrow = PJPIKNJBDFN;
		stateMachine.cts = OILFKMOCMON;
		stateMachine.waitForReady = DDPIONCKECG;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(GJOCKPIMHJJ))]
	private static UniTask<GameObject> HPAPAOPBBPP(string AFMIOEPLBMI, GameObject ILJMKGFLODI, bool PJPIKNJBDFN, CancellationToken OILFKMOCMON, bool DDPIONCKECG)
	{
		GJOCKPIMHJJ stateMachine = default;
		stateMachine.pathInfo = AFMIOEPLBMI;
		stateMachine.searchRoot = ILJMKGFLODI;
		stateMachine.needThrow = PJPIKNJBDFN;
		stateMachine.cts = OILFKMOCMON;
		stateMachine.waitForReady = DDPIONCKECG;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(HKJADNKDIAK))]
	private static UniTask<GameObject> NMDDCEKDDGF(BDKIMGAMFOB GOOGACEHMBD, GAJDDNJEECG NOGBBPAFLBN, int DAPEDDMDECM, int DIFPFIGEMPE, bool PJPIKNJBDFN, CancellationToken OILFKMOCMON, bool DDPIONCKECG, string LBAGFFMFJLC)
	{
		HKJADNKDIAK stateMachine = default;
		stateMachine.scroller = GOOGACEHMBD;
		stateMachine.mapper = NOGBBPAFLBN;
		stateMachine.vlId = DAPEDDMDECM;
		stateMachine.vlType = DIFPFIGEMPE;
		stateMachine.needThrow = PJPIKNJBDFN;
		stateMachine.cts = OILFKMOCMON;
		stateMachine.waitForReady = DDPIONCKECG;
		stateMachine.context = LBAGFFMFJLC;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(FLJNBIAHDNL))]
	public static UniTask<GameObject> MKGJHOMCNJL(IList<string> OPLKNMHGMBF, bool PJPIKNJBDFN = true, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default, CancellationToken OILFKMOCMON = default(CancellationToken), bool DDPIONCKECG = true)
	{
		FLJNBIAHDNL stateMachine = default;
		stateMachine.pathInfoList = OPLKNMHGMBF;
		stateMachine.needThrow = PJPIKNJBDFN;
		stateMachine.uiGroupType = NCIOMIIICEK;
		stateMachine.cts = OILFKMOCMON;
		stateMachine.waitForReady = DDPIONCKECG;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<GameObject> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
