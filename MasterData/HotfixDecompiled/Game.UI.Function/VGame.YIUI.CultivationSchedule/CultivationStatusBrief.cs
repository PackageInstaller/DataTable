namespace VGame.YIUI.CultivationSchedule
{
	public sealed class CultivationStatusBrief : CultivationStatusBriefBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventShowDetailAction>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CultivationStatusBrief <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStatusBrief cultivationStatusBrief = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 12 : 7);
					ETTask awaiter = default;
					Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief> action = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							num2 = 1;
							break;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 14:
							((CultivationStatusBrief)(cultivationStatusBrief)).<>n__0();
							if (cultivationStatusBrief._cultivationStatusCfg != null)
							{
								num2 = 5;
								break;
							}
							goto case 11;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 6:
							awaiter = ((ETTask)(cultivationStatusBrief._onMemoryCardStatusClick(cultivationStatusBrief._memoryCardStatusData, cultivationStatusBrief))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_025f;
						case 5:
						{
							Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief> onCultivationStatusClick = cultivationStatusBrief._onCultivationStatusClick;
							if (onCultivationStatusClick == null)
							{
								action = onCultivationStatusClick;
								num2 = 11;
							}
							else
							{
								action = onCultivationStatusClick;
								num2 = 15;
							}
							break;
						}
						case 4:
							if (cultivationStatusBrief._memoryCardStatusData != null)
							{
								num2 = 10;
								break;
							}
							goto end_IL_0037;
						case 10:
							if (cultivationStatusBrief._onMemoryCardStatusClick != null)
							{
								num2 = 6;
								break;
							}
							goto end_IL_0037;
						case 15:
							action(cultivationStatusBrief._cultivationStatusCfg, cultivationStatusBrief);
							goto case 11;
						case 9:
							((ETTask)(awaiter)).GetResult();
							goto end_IL_0037;
						case 2:
							awaiter = ((ETTask)(cultivationStatusBrief._onCharacterStatusClick(cultivationStatusBrief._characterStatusData, cultivationStatusBrief))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_01fe;
						case 12:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fe;
						default:
							num2 = ((num != (1)) ? 14 : 0);
							break;
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025f;
						case 13:
							if (cultivationStatusBrief._onCharacterStatusClick != null)
							{
								num2 = 2;
								break;
							}
							goto IL_0238;
						case 16:
							((ETTask)(awaiter)).GetResult();
							goto IL_0238;
						case 1:
							{
								if (cultivationStatusBrief._characterStatusData != null)
								{
									num2 = 13;
									break;
								}
								goto IL_0238;
							}
							IL_0238:
							num2 = 4;
							break;
							IL_01fe:
							num2 = 16;
							break;
							IL_025f:
							num2 = 9;
							break;
						}
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStatusBrief <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStatusBrief cultivationStatusBrief = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							CanvasGroup canvasGroup = ((CultivationStatusBrief)(cultivationStatusBrief)).GetOrAddCanvasGroup();
							((CanvasGroup)(canvasGroup)).alpha = (1908845755);
							((CanvasGroup)(canvasGroup)).DOFade((1913848805), (-300083321));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((200), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0128;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0128;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0128:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimation>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStatusBrief <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStatusBrief cultivationStatusBrief = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							CanvasGroup canvasGroup = ((CultivationStatusBrief)(cultivationStatusBrief)).GetOrAddCanvasGroup();
							((CanvasGroup)(canvasGroup)).alpha = (1913848805);
							((CanvasGroup)(canvasGroup)).DOFade((1908845755), (-300083321));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((-1222258517), (-646131112))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
							num2 = 2;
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

		private CultivationCharacterStatusData _characterStatusData;

		private MemoryCardStatusData _memoryCardStatusData;

		private cfg.Cultivation.CCultivationStatus _cultivationStatusCfg;

		private Func<CultivationCharacterStatusData, CultivationStatusBrief, ETTask> _onCharacterStatusClick;

		private Func<MemoryCardStatusData, CultivationStatusBrief, ETTask> _onMemoryCardStatusClick;

		private Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief> _onCultivationStatusClick;

		public void UpdateCharacterStatus(CultivationCharacterStatusData statusData)
		{
			int num = 2;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					((CultivationStatusBrief)(this)).ClearData();
					if (statusData == null)
					{
						obj = null;
						goto IL_00cc;
					}
					num = 3;
					break;
				case 3:
					obj = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((statusData.ID));
					goto IL_00cc;
				case 1:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					cCultivationStatus = (cfg.Cultivation.CCultivationStatus)obj2;
					num = ((cCultivationStatus == null) ? 1 : 5);
					break;
				case 5:
					if (((CultivationStatusBrief)(this)).TrySetIcon((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon)))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					{
						_characterStatusData = statusData;
						((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((CultivationStatusBrief)(this)).SetDuration(((statusData.IsDurationVisible ? ((byte)1) : ((byte)0))) != 0, (statusData.RemainingDays));
						((CultivationStatusBrief)(this)).ShowBuffFlag((cfg.Cultivation.EStatusBuffType)((int)statusData.StatusBuffType));
						return;
					}
					IL_00cc:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		public void UpdateMemoryCardStatus(MemoryCardStatusData statusData)
		{
			int num = 0;
			cfg.MemoryCard.CMemoryCardEffect cMemoryCardEffect = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = ((cfg.MemoryCard.TbMemoryCardEffect)(((Tables)(CfgManager.tables)).TbMemoryCardEffect)).GetOrDefault((((MemoryCardStatusData)(statusData)).ID));
					goto IL_00d4;
				default:
					((CultivationStatusBrief)(this)).ClearData();
					if (statusData == null)
					{
						obj2 = null;
						goto IL_00d4;
					}
					num = 2;
					break;
				case 1:
					if (!((CultivationStatusBrief)(this)).TrySetIcon((string)(((cfg.MemoryCard.CMemoryCardEffect)(cMemoryCardEffect)).Icon)))
					{
						return;
					}
					num = 4;
					break;
				case 3:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 5:
					cMemoryCardEffect = (cfg.MemoryCard.CMemoryCardEffect)obj;
					num = ((cMemoryCardEffect != null) ? 1 : 3);
					break;
				case 4:
					{
						_memoryCardStatusData = statusData;
						((UIBase)(this)).SetActive((((byte)(1))) != 0);
						((CultivationStatusBrief)(this)).SetDuration((((byte)(0))) != 0, (0));
						((CultivationStatusBrief)(this)).ShowBuffFlag((cfg.MemoryCard.CMemoryCardEffect)(cMemoryCardEffect));
						return;
					}
					IL_00d4:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		public void UpdateCultivationStatus(cfg.Cultivation.CCultivationStatus statusCfg)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((CultivationStatusBrief)(this)).TrySetIcon((string)(((cfg.Cultivation.CCultivationStatus)(statusCfg)).Icon)))
					{
						return;
					}
					num = 3;
					break;
				default:
					((CultivationStatusBrief)(this)).ClearData();
					num = ((statusCfg == null) ? 1 : 2);
					break;
				case 1:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					_cultivationStatusCfg = statusCfg;
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CultivationStatusBrief)(this)).SetDuration((((byte)(0))) != 0, (0));
					((CultivationStatusBrief)(this)).TrySetLevel((cfg.Cultivation.CCultivationStatus)(statusCfg));
					((CultivationStatusBrief)(this)).ShowConfigBuffFlag((cfg.Cultivation.EStatusBuffType)((int)((cfg.Cultivation.CCultivationStatus)(statusCfg)).BuffType));
					return;
				}
			}
		}

		public void SetCharacterStatusClick(Func<CultivationCharacterStatusData, CultivationStatusBrief, ETTask> callback)
		{
			_onCharacterStatusClick = callback;
		}

		public void SetMemoryCardStatusClick(Func<MemoryCardStatusData, CultivationStatusBrief, ETTask> callback)
		{
			_onMemoryCardStatusClick = callback;
		}

		public void SetCultivationStatusClick(Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief> callback)
		{
			_onCultivationStatusClick = callback;
		}

		public void RemoveAllClick()
		{
			_onCharacterStatusClick = null;
			_onMemoryCardStatusClick = null;
			_onCultivationStatusClick = null;
		}

		[AsyncStateMachine(typeof(<OnEventShowDetailAction>d__13))]
		protected override void OnEventShowDetailAction()
		{
			<OnEventShowDetailAction>d__13 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void ClearData()
		{
			_characterStatusData = null;
			_memoryCardStatusData = null;
			_cultivationStatusCfg = null;
		}

		private bool TrySetIcon(string iconName)
		{
			int num = 1;
			Icon icon = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return (byte)(0) != 0;
				default:
					icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(iconName));
					num = ((icon == null) ? 2 : 0);
					break;
				case 0:
					((ETTask)(((Image)(((CultivationStatusBriefBase)(this)).u_ComImg_IconImage)).SetImageSprite((string)(((Icon)(icon)).Path), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private void TrySetLevel(cfg.Cultivation.CCultivationStatus statusCfg)
		{
			int num = ((statusCfg == null) ? 2 : 3);
			cfg.Cultivation.CultivateStatusTypeLeader cultivateStatusTypeLeader = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((CultivationStatusBriefBase)(this)).u_ComTxt_LvTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((CultivationStatusBriefBase)(this)).u_ComTxt_LvTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((CultivationStatusBriefBase)(this)).u_ComTxt_LvTextMeshProUGUI)).text = (string)(ZString.Format((string)("Lv.{0}"), (string)(((cfg.Cultivation.CultivateStatusTypeLeader)(cultivateStatusTypeLeader)).Level.ToString())));
					return;
				case 3:
					cultivateStatusTypeLeader = ((cfg.Cultivation.CCultivationStatus)(statusCfg)).StatusType as cfg.Cultivation.CultivateStatusTypeLeader;
					num = ((cultivateStatusTypeLeader != null) ? 0 : 1);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationStatusBriefBase)(this)).u_ComTxt_LvTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
			}
		}

		private void SetDuration(bool visible, int remainingDays = 0)
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_0070;
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = remainingDays.ToString();
					goto IL_0070;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0070:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					continue;
				}
				((Behaviour)(((CultivationStatusBriefBase)(this)).u_ComText_DurationTextMeshProUGUI)).enabled = ((visible ? ((byte)1) : ((byte)0))) != 0;
				TextMeshProUGUI textMeshProUGUI4 = ((CultivationStatusBriefBase)(this)).u_ComText_DurationTextMeshProUGUI;
				if (!visible)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
				}
			}
		}

		private void ShowConfigBuffFlag(cfg.Cultivation.EStatusBuffType buffType)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CultivationStatusBrief)(this)).SetBuffFlag((((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				case 1:
					((CultivationStatusBrief)(this)).SetBuffFlag((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 4:
					((CultivationStatusBrief)(this)).SetBuffFlag((((byte)(1))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 0:
					((CultivationStatusBrief)(this)).SetBuffFlag((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					return;
				}
				num = (buffType - ExprUtility.Xor((-2097817526), (-2097817525))) switch
				{
					cfg.Cultivation.EStatusBuffType.None => 4, 
					cfg.Cultivation.EStatusBuffType.DeBuff => 2, 
					cfg.Cultivation.EStatusBuffType.Buff => 1, 
					_ => 0, 
				};
			}
		}

		private void ShowBuffFlag(cfg.Cultivation.EStatusBuffType buffType)
		{
			switch (buffType switch
			{
				cfg.Cultivation.EStatusBuffType.All => 2, 
				cfg.Cultivation.EStatusBuffType.DeBuff => 1, 
				_ => 0, 
			})
			{
			case 2:
				((CultivationStatusBrief)(this)).SetBuffFlag((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
				break;
			default:
				((CultivationStatusBrief)(this)).SetBuffFlag((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
				break;
			case 0:
				((CultivationStatusBrief)(this)).SetBuffFlag((((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
				break;
			}
		}

		private void ShowBuffFlag(cfg.MemoryCard.CMemoryCardEffect effect)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CultivationStatusBrief)(this)).SetBuffFlag((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					((CultivationStatusBrief)(this)).SetBuffFlag((((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 0:
					((CultivationStatusBrief)(this)).SetBuffFlag((((byte)(1))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 2:
					((CultivationStatusBrief)(this)).SetBuffFlag((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				bool flag = (uint)((cfg.MemoryCard.CMemoryCardEffect)(effect)).IncreaseState > (uint)(0);
				bool flag2 = (uint)((cfg.MemoryCard.CMemoryCardEffect)(effect)).DecreaseState > (uint)(0);
				if (ExprUtility.And((flag ? 1 : 0), (flag2 ? 1 : 0)) != 0)
				{
					num = 1;
				}
				else if (flag)
				{
					num = 0;
				}
				else
				{
					num = ((!flag2) ? 2 : 4);
				}
			}
		}

		private void SetBuffFlag(bool up, bool down, bool balance)
		{
			((GameObject)(((UnityEngine.Component)(((CultivationStatusBriefBase)(this)).u_ComImg_UpRectTransform)).gameObject)).SetActive(((up ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationStatusBriefBase)(this)).u_ComImg_DownRectTransform)).gameObject)).SetActive(((down ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationStatusBriefBase)(this)).u_ComImg_BalanceRectTransform)).gameObject)).SetActive(((balance ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__22))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__23))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private CanvasGroup GetOrAddCanvasGroup()
		{
			int num = 0;
			CanvasGroup canvasGroup;
			while (true)
			{
				switch (num)
				{
				default:
					canvasGroup = ((UnityEngine.Component)(OwnerRectTransform)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(canvasGroup) == (UnityEngine.Object)(null))
					{
						goto IL_0016;
					}
					break;
				case 1:
					canvasGroup = ((GameObject)(((UnityEngine.Component)(OwnerRectTransform)).gameObject)).AddComponent<CanvasGroup>();
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return canvasGroup;
		}
	}
}
