namespace VGame.ModelView
{
	public class SkipMgr : YIUIFramework.Singleton<SkipMgr>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowSkip>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SkipMgr <>4__this;

			public SkipData skipData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SkipMgr skipMgr = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							skipMgr.CalledSkipDic[skipData.FromTag] = skipData;
							((SkipMgr)(skipMgr)).ReleaseBlockersWaitingFor((string)(skipData.FromTag));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("CommonSkipPanel"), (SkipPanelStyle)((int)skipData.Style), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_010e;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010e;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_010e:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly Dictionary<string, SkipData> CalledSkipDic = new Dictionary<string, SkipData>();

		private readonly Dictionary<string, string> SkipBlockers = new Dictionary<string, string>();

		private readonly HashSet<string> HiddenByBlockers = new HashSet<string>();

		public void AddSkipBlocker(string tag, string releaseOnSourceTag = null)
		{
			SkipBlockers[tag] = releaseOnSourceTag;
		}

		public void RemoveSkipBlocker(string tag)
		{
			KeyValuePair<string, SkipData>? keyValuePair = default;
						goto __obf_state_1060_default;
			__obf_state_1060_0:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("CommonSkipPanel"), (SkipPanelStyle)((int)keyValuePair.Value.Value.Style), (EWindowOpenOption)(0)))).Coroutine();
				return;
			__obf_state_1060_1:
				keyValuePair = ((SkipMgr)(this)).GetTopSkipData();
				if (keyValuePair.HasValue)
				{
					goto __obf_state_1060_0;
				}
				return;
			__obf_state_1060_default:
				SkipBlockers.Remove(tag);
				if (!((HashSet<string>)(HiddenByBlockers)).Remove((string)(tag)))
				{
					return;
				}
				goto __obf_state_1060_1;


		}

		private List<string> ReleaseBlockersWaitingFor(string sourceTag)
		{
			int num = 0;
			List<string> list3 = default;
			KeyValuePair<string, string> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (SkipBlockers.Count == 0)
					{
						return null;
					}
					break;
				case 1:
				{
					List<string> list = null;
					Dictionary<string, string>.Enumerator enumerator = SkipBlockers.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a5:
							num = 3;
							while (true)
							{
								List<string> list2;
								switch (num)
								{
								case 1:
									list3.Add(current.Key);
									break;
								case 0:
									list2 = (list = new List<string>());
									goto IL_00e0;
								case 2:
									list2 = list;
									if (list2 == null)
									{
										list3 = list2;
										num = 0;
										continue;
									}
									goto IL_00e0;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									goto end_IL_0052;
								default:
									{
										current = enumerator.Current;
										if (current.Value == sourceTag)
										{
											num = 2;
											continue;
										}
										break;
									}
									IL_00e0:
									list3 = list2;
									num = 1;
									continue;
								}
								goto IL_00a5;
								continue;
								end_IL_0052:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					if (list == null)
					{
						return null;
					}
					switch (0)
					{
					default:
					{
						List<string>.Enumerator enumerator2 = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										return list;
									}
									break;
								}
								string current2 = enumerator2.Current;
								SkipBlockers.Remove(current2);
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ShowSkip>d__6))]
		public unsafe ETTask ShowSkip(SkipData skipData)
		{
			<ShowSkip>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.skipData = skipData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SkipMgr.<ShowSkip>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void TriggerSkipOperation(SkipOperation op, string fromTag = null)
		{
			int num;
			if (fromTag == null && op == SkipOperation.Skip)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_005f;
			IL_005f:
			if (fromTag == null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00c5;
			IL_00c5:
			if (fromTag != null)
			{
				num = 5;
				goto IL_0008;
			}
			return;
			IL_0008:
			Action<SkipOperation, SkipData> action = default;
			KeyValuePair<string, SkipData>? keyValuePair = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					action(op, CalledSkipDic[fromTag]);
					return;
				case 6:
					return;
				case 2:
					break;
				case 0:
					goto IL_009b;
				case 4:
					goto IL_00b2;
				default:
					goto end_IL_0008;
				case 5:
					if (CalledSkipDic.ContainsKey(fromTag))
					{
						num = 2;
						continue;
					}
					return;
				}
				Action<SkipOperation, SkipData> onSkip = CalledSkipDic[fromTag].OnSkip;
				if (onSkip == null)
				{
					action = onSkip;
					num = 6;
				}
				else
				{
					action = onSkip;
					num = 1;
				}
				continue;
				IL_00b2:
				fromTag = keyValuePair.Value.Key;
				goto IL_00c5;
				IL_009b:
				keyValuePair = ((SkipMgr)(this)).GetTopSkipData();
				if (keyValuePair.HasValue)
				{
					num = 4;
					continue;
				}
				goto IL_00c5;
				continue;
				end_IL_0008:
				break;
			}
			if (SkipBlockers.Count > 0)
			{
				return;
			}
			goto IL_005f;
		}

		private KeyValuePair<string, SkipData>? GetTopSkipData()
		{
			switch (0)
			{
			default:
			{
				KeyValuePair<string, SkipData>? result = null;
				Dictionary<string, SkipData>.Enumerator enumerator = CalledSkipDic.GetEnumerator();
				try
				{
					KeyValuePair<string, SkipData> current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								result = current;
								break;
							default:
								current = enumerator.Current;
								if (result.HasValue)
								{
									num = 3;
									continue;
								}
								goto IL_009e;
							case 3:
								if (current.Value.Priority <= result.Value.Value.Priority)
								{
									break;
								}
								goto IL_009e;
							case 0:
								{
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return result;
								}
								IL_009e:
								num = 1;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public bool TryGetSkipData(string fromTag, out SkipData skipData)
		{
			return CalledSkipDic.TryGetValue(fromTag, out skipData);
		}

		public bool HasSkip(string fromTag)
		{
			return CalledSkipDic.ContainsKey(fromTag);
		}

		public void TryCloseSkip(string fromTag)
		{
			int num = 0;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = ((SkipMgr)(this)).ReleaseBlockersWaitingFor((string)(fromTag));
					if (list != null)
					{
						goto IL_0021;
					}
					num = 1;
					break;
				case 1:
				{
					CalledSkipDic.Remove(fromTag);
					List<string>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0076:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_005c;
								}
								string current = enumerator.Current;
								((HashSet<string>)(HiddenByBlockers)).Add((string)(current));
								goto IL_0076;
								continue;
								end_IL_005c:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 2;
					break;
				}
				}
				break;
				IL_0021:
				num = 1;
			}
			KeyValuePair<string, SkipData>? keyValuePair = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel((string)("CommonSkipPanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				case 3:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("CommonSkipPanel"), (SkipPanelStyle)((int)keyValuePair.Value.Value.Style), (EWindowOpenOption)(0)))).Coroutine();
					return;
				case 0:
					keyValuePair = ((SkipMgr)(this)).GetTopSkipData();
					if (keyValuePair.HasValue)
					{
						num = 3;
						break;
					}
					return;
				case 1:
				{
					bool flag = CalledSkipDic.Remove(fromTag);
					if (CalledSkipDic.Count != 0)
					{
						if (!flag)
						{
							return;
						}
						num = 0;
					}
					else
					{
						num = 4;
					}
					break;
				}
				default:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel((string)("CommonSkipPanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				}
			}
		}

		public void CloseSkip()
		{
			CalledSkipDic.Clear();
			SkipBlockers.Clear();
			((HashSet<string>)(HiddenByBlockers)).Clear();
			((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel((string)("CommonSkipPanel"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}
	}
}
