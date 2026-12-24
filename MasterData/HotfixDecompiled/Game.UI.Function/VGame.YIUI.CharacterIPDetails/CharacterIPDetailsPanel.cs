namespace VGame.YIUI.CharacterIPDetails
{
	[PanelEvent]
	public sealed class CharacterIPDetailsPanel : CharacterIPDetailsPanelBase, IYIUIOpen<cfg.ip_character.IPCharacterEnum>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterIPDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterIPDetailsPanel characterIPDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((Animator)(((CharacterIPDetailsPanelBase)(characterIPDetailsPanel)).u_ComPop_CharacterDetailsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CharacterIPDetailsPanel <>4__this;

			public cfg.ip_character.IPCharacterEnum ip;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterIPDetailsPanel characterIPDetailsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d3;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d3;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((CharacterIPDetailsPanel)(characterIPDetailsPanel)).SetInfo((cfg.ip_character.IPCharacterEnum)((int)ip));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00d3:
							num2 = 0;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterIPDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterIPDetailsPanel characterIPDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c5;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((CharacterIPDetailsPanelBase)(characterIPDetailsPanel)).u_ComPop_CharacterDetailsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c5;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((Animator)(((CharacterIPDetailsPanelBase)(characterIPDetailsPanel)).u_ComPop_CharacterDetailsAnimator)).Play((UIAnimNameDefine.LoopHash));
								break;
							}
							IL_00c5:
							num2 = 3;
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

		private List<ItemTap> _tapComponents = new List<ItemTap>();

		private const int Play_ui_system_char_pop_expansion = 30172;

		private const int Play_ui_system_char_pop_fade = 30173;

		public override bool PlaySoundOnOpenTween => (byte)(0) != 0;

		public override bool PlaySoundOnCloseTween => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override void Initialize()
		{
			((CharacterIPDetailsPanel)(this)).InitComponents();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		public unsafe ETTask<bool> OnOpen(cfg.ip_character.IPCharacterEnum ip)
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((577002239), (576991011))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((-919848569), (-2086330757))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__11))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__12))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private void InitComponents()
		{
			_tapComponents = new List<ItemTap>
			{
				((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_0,
				((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_1,
				((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_2
			};
			((CharacterIPDetailsPanel)(this)).SetAvatarComponentActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void SetAvatarComponentActive(bool active)
		{
			int num2 = default;
						goto __obf_state_849_default;
			__obf_state_849_1:
				((UIBase)(_tapComponents[num2])).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				num2 += 1;
				goto IL_0057;
			__obf_state_849_default:
				num2 = 0;
				goto IL_0057;
			__obf_state_849_2:
				{
					if (num2 < _tapComponents.Count)
					{
						goto __obf_state_849_1;
					}
					return;
				}
			IL_0057:
				goto __obf_state_849_2;


		}

		private void SetInfo(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 3;
			cfg.ip_character.CCharacterDetail cCharacterDetail = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).TagDesc3 != null)
					{
						num = 4;
						continue;
					}
					return;
				default:
					cCharacterDetail = ((cfg.ip_character.TbCharacterDetail)(((Tables)(CfgManager.tables)).TbCharacterDetail)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (cIPCharacter == null || cCharacterDetail == null)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((GameObject)(OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((CharacterIPDetailsPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					((TMP_Text)(((CharacterIPDetailsPanelBase)(this)).u_ComTxt_simpleTextMeshProUGUI)).text = (string)(((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).ShortDesc);
					((TMP_Text)(((CharacterIPDetailsPanelBase)(this)).u_ComTxt_detailTextMeshProUGUI)).text = (string)(((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).LongDesc);
					((RawImage)(((CharacterIPDetailsPanelBase)(this)).u_ComRawImageImage)).SetCharacterIllustrationByIP((cfg.ip_character.IPCharacterEnum)((int)ip), (((byte)(0))) != 0, (System.Action)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).TagDesc1 != null)
					{
						num = 2;
						continue;
					}
					goto IL_003f;
				case 4:
					((ItemTap)(((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_2)).SetInfo((string)(((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).TagDesc3));
					return;
				case 1:
					((ItemTap)(((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_1)).SetInfo((string)(((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).TagDesc2));
					break;
				case 6:
					if (((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).TagDesc2 != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						((ItemTap)(((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_0)).SetInfo((string)(((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).TagDesc1));
						goto IL_003f;
					}
					IL_003f:
					num = 6;
					continue;
				}
				num = 5;
			}
		}
	}
}
