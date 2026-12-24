namespace VGame.YIUI.ChapterUnlock
{
	[PanelEvent]
	public sealed class ChapterUnlockPanel : ChapterUnlockPanelBase, IYIUIOpen<int, int, System.Action>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChapterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChapterUnlockPanel chapterUnlockPanel = <>4__this;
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
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_system_common_get_pop_fade"), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							eTTask = ((ETTask)(((ChapterUnlockPanel)(chapterUnlockPanel)).<>n__1())).GetAwaiter();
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
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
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
							goto IL_0088;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0088;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0088:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ChapterUnlockPanel <>4__this;

			public System.Action completeCallback;

			public int jumpId;

			public int scriptId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChapterUnlockPanel chapterUnlockPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 13);
					Btn_Common_Mid btn_Common_Mid3 = default;
					ETTask eTTask = default;
					System.Action action4 = default;
					cfg.Cultivation.CCultivationScript cCultivationScript = default;
					Btn_Common_Mid btn_Common_Mid = default;
					int num3 = default;
					Transform transform = default;
					System.Action action2 = default;
					while (true)
					{
						Btn_Common_Mid btn_Common_Mid2;
						int num4;
						switch (num2)
						{
						case 11:
							btn_Common_Mid2 = btn_Common_Mid3;
							num4 = 0;
							goto IL_05bd;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 19:
							((TMP_Text)(((ChapterUnlockPanelBase)(chapterUnlockPanel)).u_ComTxt_TipsTextMeshProUGUI)).SetText((string)(Lang.GetText((300713), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
							goto IL_04d0;
						case 7:
							flag = (byte)(1) != 0;
							break;
						case 12:
							action4();
							goto case 16;
						case 9:
							btn_Common_Mid2 = btn_Common_Mid3;
							num4 = 1;
							goto IL_05bd;
						case 20:
							((TMP_Text)(((ChapterUnlockPanelBase)(chapterUnlockPanel)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(Lang.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Name), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
							((TMP_Text)(((ChapterUnlockPanelBase)(chapterUnlockPanel)).u_ComTxt_ContentTextMeshProUGUI)).SetText((string)(Lang.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Desc), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
							((Image)(((ChapterUnlockPanelBase)(chapterUnlockPanel)).u_ComImg_PictureImage)).sprite = (Sprite)(chapterUnlockPanel._defaultPictureSprite);
							((ChapterUnlockPanel)(chapterUnlockPanel)).SetCardPicture((scriptId), (string)(((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptCardPic));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0170;
						case 6:
						{
							((GameObject)(((ChapterUnlockPanelBase)(chapterUnlockPanel)).u_UIBtn_Confirm.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							Btn_Common_Mid btn_Common_Mid4 = ((ChapterUnlockPanelBase)(chapterUnlockPanel)).u_UIBtn_Confirm;
							if (jumpId <= ExprUtility.Multiply((-1691519837), (0)))
							{
								btn_Common_Mid3 = btn_Common_Mid4;
								num2 = 11;
							}
							else
							{
								btn_Common_Mid3 = btn_Common_Mid4;
								num2 = 9;
							}
							continue;
						}
						case 0:
							((Btn_Common_Mid)(btn_Common_Mid)).SetBtnState((Btn_Common_MidBase.Etype)(num3));
							transform = ((Transform)(((GameObject)(((ChapterUnlockPanelBase)(chapterUnlockPanel)).u_UIBtn_Common_Mid.OwnerGameObject)).transform)).parent;
							num2 = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 15 : 14);
							continue;
						default:
							chapterUnlockPanel._completeCallback = completeCallback;
							chapterUnlockPanel._jumpId = jumpId;
							cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptId));
							num2 = ((cCultivationScript == null) ? 3 : 6);
							continue;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0170;
						case 16:
							num2 = 17;
							continue;
						case 17:
							flag = (byte)(1) != 0;
							break;
						case 18:
							((TMP_Text)(((ChapterUnlockPanelBase)(chapterUnlockPanel)).u_ComTxt_TipsTextMeshProUGUI)).SetText((string)(Lang.GetText((ExprUtility.Xor((-1634186876), (-1633886417))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
							goto IL_04d0;
						case 14:
						{
							Log.Error((string)("ChapterUnlockPanel: 跳转按钮缺少外层容器 Pnl_Btn_Common_Mid，无法控制显隐"));
							chapterUnlockPanel._completeCallback = null;
							System.Action action3 = completeCallback;
							if (action3 == null)
							{
								action4 = action3;
								num2 = 16;
							}
							else
							{
								action4 = action3;
								num2 = 12;
							}
							continue;
						}
						case 2:
							num2 = 7;
							continue;
						case 4:
							((TMP_Text)(((ChapterUnlockPanelBase)(chapterUnlockPanel)).u_ComTxt_TipsTextMeshProUGUI)).SetText((string)(Lang.GetText((300714), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_04d0;
						case 5:
							action2();
							goto case 2;
						case 15:
							((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((jumpId > 0) ? ((byte)1) : ((byte)0))) != 0);
							switch (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type)
							{
							case cfg.Cultivation.EScriptType.Cultivation:
								num2 = 19;
								continue;
							case cfg.Cultivation.EScriptType.Story:
								num2 = 4;
								continue;
							case cfg.Cultivation.EScriptType.GrandSlam:
								num2 = 18;
								continue;
							}
							goto IL_04d0;
						case 3:
						{
							Log.Error((string)(ZString.Format((string)("找不到剧本配置: {0}"), (scriptId))));
							chapterUnlockPanel._completeCallback = null;
							System.Action action = completeCallback;
							if (action == null)
							{
								action2 = action;
								num2 = 2;
							}
							else
							{
								action2 = action;
								num2 = 5;
							}
							continue;
						}
						case 10:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_05bd:
							num3 = num4;
							btn_Common_Mid = btn_Common_Mid2;
							num2 = 0;
							continue;
							IL_0170:
							num2 = 10;
							continue;
							IL_04d0:
							num2 = 20;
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

			public ChapterUnlockPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChapterUnlockPanel chapterUnlockPanel = <>4__this;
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
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_common_chapter_unlock"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							eTTask = ((ETTask)(((ChapterUnlockPanel)(chapterUnlockPanel)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c5;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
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

		private System.Action _completeCallback;

		private int _jumpId;

		private Sprite _defaultPictureSprite;

		private const string ShowSound = "Play_ui_system_common_chapter_unlock";

		private const string HideSound = "Play_ui_system_common_get_pop_fade";

		private const string SmallToken = "small";

		private const string UnlockToken = "unlock";

		protected override void Initialize()
		{
			_defaultPictureSprite = ((Image)(((ChapterUnlockPanelBase)(this)).u_ComImg_PictureImage)).sprite;
			((Btn_Common_Mid)(((ChapterUnlockPanelBase)(this)).u_UIBtn_Common_Mid)).SetBtnAction((UnityAction)(new UnityAction(ClickJump)));
			((Btn_Common_Mid)(((ChapterUnlockPanelBase)(this)).u_UIBtn_Confirm)).SetBtnAction((UnityAction)(new UnityAction(ClickConfirm)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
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

		private void ClickConfirm()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action();
					return;
				}
				System.Action completeCallback = _completeCallback;
				_completeCallback = null;
				((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
				if (completeCallback == null)
				{
					action = completeCallback;
					num = 2;
				}
				else
				{
					action = completeCallback;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(int scriptId, int jumpId, System.Action completeCallback)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.scriptId = scriptId;
			obj.jumpId = jumpId;
			obj.completeCallback = completeCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void SetCardPicture(int scriptId, string cardPicName)
		{
			int num = 7;
			cfg.common.Texture texture = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					texture = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(cardPicName));
					if (texture != null)
					{
						num = 3;
						break;
					}
					goto IL_0032;
				case 2:
					num = ((!ChapterUnlockPanel.TryGetUnlockCardPath((string)(((cfg.common.Texture)(texture)).Path), out text)) ? 6 : 1);
					break;
				case 5:
					if (!VGame.YIUI.TextureLoader.SetTextureSync((Image)(((ChapterUnlockPanelBase)(this)).u_ComImg_PictureImage), (string)(((cfg.common.Texture)(texture)).Path), (string)("ChapterUnlockPanel"), (((byte)(0))) != 0))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					if (VGame.YIUI.TextureLoader.SetTextureSync((Image)(((ChapterUnlockPanelBase)(this)).u_ComImg_PictureImage), (string)(text), (string)("ChapterUnlockPanel"), (((byte)(0))) != 0))
					{
						return;
					}
					num = 8;
					break;
				case 6:
					Log.Warning((string)(ZString.Format((string)("ChapterUnlockPanel: 剧本卡面文件名不含 {0}，无对应解锁大图，降级用配置原图 ScriptId:{1} Path:{2}"), (string)("small"), (scriptId), (string)(((cfg.common.Texture)(texture)).Path))));
					goto IL_003a;
				case 4:
					Log.Error((string)(ZString.Format((string)("ChapterUnlockPanel: 大图表 TbTexture 中找不到剧本卡面，使用界面默认图 ScriptId:{0} ScriptCardPic:{1}"), (scriptId), (string)(cardPicName))));
					return;
				case 8:
					Log.Error((string)(ZString.Format((string)("ChapterUnlockPanel: 剧本解锁大图加载失败，降级用配置原图（资源是否已提交/导入？） ScriptId:{0} Path:{1}"), (scriptId), (string)(text))));
					goto IL_003a;
				case 3:
					if (!string.IsNullOrWhiteSpace(((cfg.common.Texture)(texture)).Path))
					{
						num = 2;
						break;
					}
					goto IL_0032;
				case 0:
					{
						Log.Error((string)(ZString.Format((string)("ChapterUnlockPanel: 剧本配置原图也加载失败，使用界面默认图 ScriptId:{0} Path:{1}"), (scriptId), (string)(((cfg.common.Texture)(texture)).Path))));
						return;
					}
					IL_003a:
					num = 5;
					break;
					IL_0032:
					num = 4;
					break;
				}
			}
		}

		private static bool TryGetUnlockCardPath(string smallPath, out string unlockPath)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					unlockPath = ZString.Concat((string)(smallPath.Substring(0, num2)), (string)("unlock"), (string)(smallPath.Substring(num2 + "small".Length)));
					return (byte)(1) != 0;
				}
				unlockPath = null;
				int startIndex = smallPath.LastIndexOf((char)47) + ExprUtility.Xor((-2097817526), (-2097817525));
				num2 = smallPath.IndexOf("small", startIndex, (StringComparison)(4));
				num = ((num2 < 0) ? 2 : 0);
			}
		}

		private void ClickJump()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					action();
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 1:
					PanelOpenHelper.OpenPanel((_jumpId));
					return;
				}
				System.Action completeCallback = _completeCallback;
				_completeCallback = null;
				((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
				if (completeCallback == null)
				{
					action = completeCallback;
					num = 3;
				}
				else
				{
					action = completeCallback;
					num = 0;
				}
			}
		}
	}
}
