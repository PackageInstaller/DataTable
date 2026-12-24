namespace VGame.YIUI.Lobby
{
	[PanelEvent]
	public sealed class LobbyPanel : LobbyPanelBase, IYIUIPreBack
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyBannerSpriteAsync>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Image image;

			public CBannerConfig cfg;

			private global::cfg.common.Texture <textureCfg>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						1 => 12, 
						0 => 2, 
						2 => 3, 
						_ => 13, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						bool flag;
						switch (num2)
						{
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							eTTask2 = ((ETTask<bool>)(VGame.YIUI.TextureLoader.SetSpriteAsync((Image)(image), (string)(((cfg.common.Texture)(<textureCfg>5__2)).Path), (string)("LobbyBanner")))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_01bb;
						case 7:
							Log.LogWarning((string)("[Banner] 配图加载失败，bannerId:{0} path:{1}"), (((CBannerConfig)(cfg)).Id), (string)(((cfg.common.Texture)(<textureCfg>5__2)).Path));
							goto end_IL_0030;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e4;
						case 15:
							((Image)(image)).sprite = (Sprite)(null);
							goto end_IL_0030;
						case 14:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							goto IL_03e0;
						case 16:
							if (string.IsNullOrEmpty(((cfg.common.Texture)(<textureCfg>5__2)).Path))
							{
								goto IL_03e8;
							}
							num2 = 9;
							break;
						case 5:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							if (!flag)
							{
								num2 = 0;
								break;
							}
							goto IL_03e0;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							((Image)(image)).sprite = (Sprite)(null);
							Log.LogWarning((string)("[Banner] 大图表无此配图，bannerId:{0} imgId:{1}"), (((CBannerConfig)(cfg)).Id), (((CBannerConfig)(cfg)).ImgId));
							goto end_IL_0030;
						case 3:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bb;
						case 4:
							num2 = ((cfg == null) ? 15 : 17);
							break;
						case 9:
							eTTask2 = ((ETTask<bool>)(VGame.YIUI.TextureLoader.SetSpriteAsync((Image)(image), (string)(((cfg.common.Texture)(<textureCfg>5__2)).Path), (string)("LobbyBanner")))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_03d4;
						default:
							if (!(UnityEngine.Object)(image))
							{
								goto end_IL_0030;
							}
							num2 = 4;
							break;
						case 17:
							<textureCfg>5__2 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetById((((CBannerConfig)(cfg)).ImgId));
							if (<textureCfg>5__2 != null)
							{
								num2 = 16;
								break;
							}
							goto IL_03e8;
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03d4;
						case 0:
							{
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((150), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									break;
								}
								goto IL_01e4;
							}
							IL_01bb:
							num2 = 14;
							break;
							IL_01e4:
							num2 = 6;
							break;
							IL_03d4:
							num2 = 5;
							break;
							IL_03e8:
							num2 = 11;
							break;
							IL_03e0:
							if (!flag)
							{
								num2 = 7;
								break;
							}
							goto end_IL_0030;
						}
						continue;
						end_IL_0030:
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
					<textureCfg>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<textureCfg>5__2 = null;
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
		private struct <ApplyBannerViewAsync>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<CBannerConfig> banners;

			public LobbyPanel <>4__this;

			private int <count>5__2;

			private int <i>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 13 : 14);
					int num3 = default;
					ETTask eTTask = default;
					Image image = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 2:
							<count>5__2 = num3;
							goto IL_017e;
						case 9:
						{
							((ETTask)(eTTask)).GetResult();
							int num4 = <i>5__3;
							<i>5__3 = num4 + (1);
							goto IL_0307;
						}
						case 6:
							((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(lobbyPanel)).u_ComGgCanvasGroup)).gameObject)).SetActive((((byte)(0))) != 0);
							break;
						case 4:
							if ((UnityEngine.Object)(((LobbyPanelBase)(lobbyPanel)).u_ComW_CdGroupGenericDotweenCarousel) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 5;
							continue;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f4;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							image = ((LobbyPanel)(lobbyPanel)).GetBannerImage((<i>5__3));
							if (<i>5__3 >= <count>5__2)
							{
								obj2 = null;
								goto IL_038e;
							}
							num2 = 7;
							continue;
						case 11:
							num2 = ((<i>5__3 >= 3) ? 4 : 15);
							continue;
						case 7:
							obj2 = banners[<i>5__3];
							goto IL_038e;
						case 0:
							if (<count>5__2 > 3)
							{
								num2 = 12;
								continue;
							}
							goto IL_0216;
						case 1:
							((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(lobbyPanel)).u_ComGgCanvasGroup)).gameObject)).SetActive((((byte)(1))) != 0);
							Log.LogInfo((string)("[Banner] view total={0} count={1} max={2}"), (banners.Count), (<count>5__2), (num3));
							<i>5__3 = 0;
							goto IL_0307;
						case 12:
							Log.LogWarning((string)("[Banner] 配置条数超过轮播槽位，多余的不展示，count:{0} slot:{1}"), (<count>5__2), (3));
							<count>5__2 = 3;
							goto IL_0216;
						case 3:
						{
							CBannerConfig cBannerConfig = (CBannerConfig)obj;
							eTTask = ((ETTask)(((LobbyPanel)(lobbyPanel)).ApplyBannerSpriteAsync((Image)(image), (CBannerConfig)(cBannerConfig)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_01f4;
						}
						default:
							<count>5__2 = banners.Count;
							num3 = LobbyComponentSystem.GetBannerMaxShowCount();
							if (<count>5__2 > num3)
							{
								num2 = 2;
								continue;
							}
							goto IL_017e;
						case 8:
							num2 = ((<count>5__2 > 0) ? 1 : 6);
							continue;
						case 5:
							{
								((GenericDotweenCarousel)(((LobbyPanelBase)(lobbyPanel)).u_ComW_CdGroupGenericDotweenCarousel)).Rebuild((<count>5__2));
								break;
							}
							IL_01f4:
							num2 = 9;
							continue;
							IL_017e:
							num2 = 0;
							continue;
							IL_0216:
							num2 = 8;
							continue;
							IL_0307:
							num2 = 11;
							continue;
							IL_038e:
							obj = obj2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<_>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((HeaderLobby)(((LobbyPanelBase)(lobbyPanel)).u_UIHeaderLobby)).OnCloseAnim());
								list.Add(((LobbyPanel)(lobbyPanel)).<>n__1());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_014b;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_014b;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_014b:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_01b7;
								}
								break;
							case 0:
								((IDisposable)<_>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01b7:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<_>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_>5__2 = default;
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
		private struct <OnEventClickAssessAction>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							int num5 = ExprUtility.Add((1343776737), (-1343776723));
							TraceRt.ViewEnter((327351132));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num5), (string)(""), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_006d;
						}
						default:
							num2 = ((!((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(ExprUtility.Add((2138361805), (-2138361779))))) ? 2 : 3);
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006d;
						case 2:
						{
							string text = Lang.GetText((((CSystemUnlockConf)(((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)(26)))).LockTextID), (((byte)(0))) != 0);
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((275124254));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								LobbyCoachLv3TipRedDotHelper.Dismiss();
								((LobbyPanel)(lobbyPanel)).CloseAllView();
								break;
							}
							IL_006d:
							num2 = 4;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickCloseAction>d__79 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(lobbyPanel)).u_ComTipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_006b;
						case 8:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_029c;
						default:
							num2 = ((num == (1)) ? 2 : 8);
							continue;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029c;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							((ETTask)(eTTask)).GetResult();
							if (((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(lobbyPanel)).u_ComTipsRectTransform)).gameObject)).activeSelf)
							{
								num2 = 3;
								continue;
							}
							goto IL_006b;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c5;
						case 3:
							eTTask = ((ETTask)(((Animator)(((LobbyPanelBase)(lobbyPanel)).u_ComTipsAnimator)).PlayAndWaitAnimation((HideAnimHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00c5;
						case 6:
							{
								((LobbyPanel)(lobbyPanel)).ForwardToPhysics((Input.mousePosition));
								break;
							}
							IL_00c5:
							num2 = 0;
							continue;
							IL_006b:
							num2 = 6;
							continue;
							IL_029c:
							num2 = 9;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickCollectAction>d__73 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 9, 
						2 => 7, 
						1 => 12, 
						_ => 3, 
					};
					ETTask eTTask2 = default;
					ETTask<bool> eTTask3 = default;
					ETTask<CollectView> eTTask = default;
					BaseView baseView = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask2 = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_00c0;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							((ETTask<bool>)(eTTask3)).GetResult();
							goto end_IL_0037;
						case 2:
						{
							((ETTask)(eTTask2)).GetResult();
							FunctionUnlockComponent functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
							bool flag2 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(8));
							bool flag3 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(ExprUtility.Xor((-2121671537), (-2121671549))));
							num2 = ((ExprUtility.Or((flag2 ? 1 : 0), (flag3 ? 1 : 0)) != 0) ? 6 : 11);
							break;
						}
						case 14:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
						{
							string text = Lang.GetText((((CSystemUnlockConf)(((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)(24)))).LockTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((152430658));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 9:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c0;
						case 8:
							((ETTask<CollectView>)(eTTask)).GetResult();
							goto end_IL_0037;
						case 4:
							if (((GameObject)(baseView.OwnerGameObject)).activeSelf)
							{
								num2 = 13;
								break;
							}
							goto IL_0369;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 6:
						{
							bool flag;
							(flag, baseView) = ((BasePanel)(lobbyPanel)).ExistView<CollectView>();
							if (flag)
							{
								num2 = 4;
								break;
							}
							goto IL_0369;
						}
						case 12:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f6;
						case 7:
							eTTask = (ETTask<CollectView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008e;
						case 13:
							((LobbyPanel)(lobbyPanel)).ResetCollectBtnToNormal();
							eTTask3 = ((ETTask<bool>)(((BasePanel)(lobbyPanel)).CloseViewAsync<CollectView>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_02f6;
						case 0:
							{
								((LobbyPanel)(lobbyPanel)).ResetDormitoryBtnToNormal();
								((UIStateBinder)(((LobbyPanelBase)(lobbyPanel)).u_ComCollect)).ApplyState((1));
								eTTask = ((ETTask<CollectView>)(((BasePanel)(lobbyPanel)).OpenViewAsync<CollectView>())).GetAwaiter();
								if (!((ETTask<CollectView>)(eTTask)).IsCompleted)
								{
									num2 = 14;
									break;
								}
								goto IL_008e;
							}
							IL_00c0:
							num2 = 2;
							break;
							IL_008e:
							num2 = 8;
							break;
							IL_02f6:
							num2 = 1;
							break;
							IL_0369:
							num2 = 0;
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
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnEventClickGrowthAction>d__81 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015a;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<LobbyCultivatePanel>((EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_015a;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01eb;
						default:
							num2 = ((num == (1)) ? 4 : 0);
							continue;
						case 0:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01eb;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((LobbyPanel)(lobbyPanel)).CloseAllView();
								break;
							}
							IL_015a:
							num2 = 3;
							continue;
							IL_01eb:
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
		private struct <OnEventDormitoryClickAction>d__72 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 5, 
						0 => 6, 
						1 => 0, 
						_ => 2, 
					};
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					BaseView baseView = default;
					ETTask<DormitoryView> eTTask3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((LobbyPanel)(lobbyPanel)).ResetDormitoryBtnToNormal();
							eTTask = ((ETTask<bool>)(((BasePanel)(lobbyPanel)).CloseViewAsync<DormitoryView>((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								break;
							}
							goto IL_01ba;
						case 8:
						{
							((ETTask)(eTTask2)).GetResult();
							bool flag;
							(flag, baseView) = ((BasePanel)(lobbyPanel)).ExistView<DormitoryView>();
							if (flag)
							{
								num2 = 11;
								break;
							}
							goto IL_00db;
						}
						case 7:
							((ETTask<bool>)(eTTask)).GetResult();
							goto end_IL_0037;
						default:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
							{
								Key = "ClickLobbyDorm"
							}));
							eTTask2 = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_0217;
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
							((ETTask<DormitoryView>)(eTTask3)).GetResult();
							goto end_IL_0037;
						case 10:
							num = (<>1__state = 2);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 5:
							eTTask3 = (ETTask<DormitoryView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ae;
						case 11:
							if (((GameObject)(baseView.OwnerGameObject)).activeSelf)
							{
								num2 = 4;
								break;
							}
							goto IL_00db;
						case 3:
							((LobbyPanel)(lobbyPanel)).ResetCollectBtnToNormal();
							((UIStateBinder)(((LobbyPanelBase)(lobbyPanel)).u_ComBtn_DormitoryUIStateBinder)).ApplyState((1));
							eTTask3 = ((ETTask<DormitoryView>)(((BasePanel)(lobbyPanel)).OpenViewAsync<DormitoryView>())).GetAwaiter();
							if (!((ETTask<DormitoryView>)(eTTask3)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_01ae;
						case 6:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0217;
						case 0:
							{
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01ba;
							}
							IL_01ba:
							num2 = 7;
							break;
							IL_00db:
							num2 = 3;
							break;
							IL_01ae:
							num2 = 9;
							break;
							IL_0217:
							num2 = 8;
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
		private struct <OnEventMatchClickAction>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							string text = Lang.GetText((((CSystemUnlockConf)(((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)(23)))).LockTextID), (((byte)(0))) != 0);
							int num3 = 0;
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((312324035));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0214;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							FunctionUnlockComponent functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
							bool flag = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(16));
							bool flag2 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(21));
							bool flag3 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(22));
							num2 = ((flag | flag2 | flag3) ? 3 : 4);
							continue;
						}
						case 3:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PVPMainEntrancePanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0214;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0214:
							num2 = 5;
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
		private struct <OnEventMusicClickAction>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004e;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_004e;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								int num3 = ExprUtility.Multiply((-1691519837), (0));
								int num4 = 0;
								TraceRt.ViewEnter((ExprUtility.Multiply((-671629517), (985160275))));
								UIHelper.ShowTips((string)("音乐"), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								break;
							}
							IL_004e:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventPassClickAction>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0065;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0065;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								int num3 = 0;
								int num4 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((346973815));
								UIHelper.ShowTips((string)("通行证"), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								break;
							}
							IL_0065:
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
		private struct <OnEventPushClickAction>d__74 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							string text = Lang.GetText((((CSystemUnlockConf)(((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)(ExprUtility.Xor((1470916642), (1470916667)))))).LockTextID), (((byte)(0))) != 0);
							int num4 = 0;
							int num5 = 0;
							TraceRt.ViewEnter((ExprUtility.Multiply((1741167761), (1848917959))));
							UIHelper.ShowTips((string)(text), (TipsMode)(num4), (num5));
							TraceRt.ViewExit();
							break;
						}
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						default:
							num2 = (LobbyPanel.IsMyidolUnlocked() ? 5 : 1);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							int num3 = 0x7FE0CA88 ^ 2145438343;
							TraceRt.ViewEnter((111975011));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num3), (string)(""), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0054;
						}
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0054:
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
		private struct <OnEventSeasonScriptClickAction>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							ChallengeLevelTipRedDotHelper.Dismiss();
							LobbyCultivateTryHarderTipRedDotHelper.Dismiss();
							eTTask = ((ETTask)(CultivationEntryUtil.TryEnterAsync((ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0044;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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
		private struct <OnEventShopClickAction>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_007e;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MallPanel, int>((1), (EWindowOpenOption)(0)))).Coroutine();
								break;
							}
							IL_007e:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__47 : IAsyncStateMachine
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
							goto IL_0074;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0074;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0074:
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
		private struct <OnOpenTween>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<_>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((HeaderLobby)(((LobbyPanelBase)(lobbyPanel)).u_UIHeaderLobby)).OnOpenAnim());
								list.Add(((LobbyPanel)(lobbyPanel)).<>n__0());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_010e;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_010e;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_010e:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_01b1;
								}
								break;
							case 0:
								((IDisposable)<_>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01b1:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<_>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<_>5__2 = default;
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
		private struct <PlayMatchLockUnlockAsync>d__118 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if ((UnityEngine.Object)(((LobbyPanelBase)(lobbyPanel)).u_ComLockRectTransform) != (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							goto IL_0113;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_00b8;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0157;
						case 3:
							((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(lobbyPanel)).u_ComLockRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							goto IL_0113;
						case 6:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((LobbyPanelBase)(lobbyPanel)).u_ComLockUIAnimationAdapter)).Play((string)("UI_Lock_Unlock"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0157;
						case 1:
							if ((UnityEngine.Object)(((LobbyPanelBase)(lobbyPanel)).u_ComLockUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							goto IL_00b8;
						case 2:
							{
								lobbyPanel._holdMatchLockForUnlock = (byte)(0) != 0;
								((LobbyPanel)(lobbyPanel)).CheckFunIsUnlock();
								break;
							}
							IL_0113:
							num2 = 1;
							continue;
							IL_0157:
							num2 = 4;
							continue;
							IL_00b8:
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
		private struct <RefreshBannersAsync>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private LobbyComponent <lobby>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 8);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0073;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							eTTask2 = ((ETTask<bool>)(((LobbyComponent)(<lobby>5__2)).RequestBanners())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0073;
						case 11:
							((LobbyComponent)(<lobby>5__2)).RefreshVisibleBanners();
							goto IL_00a7;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014b;
						default:
							num2 = ((num != (1)) ? 3 : 5);
							continue;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 0:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 7;
								continue;
							}
							goto IL_00a7;
						case 7:
							((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(lobbyPanel)).u_ComGgCanvasGroup)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							break;
						case 1:
							eTTask = ((ETTask)(((LobbyPanel)(lobbyPanel)).ApplyBannerViewAsync((List<CBannerConfig>)(<lobby>5__2.VisibleBanners)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_014b;
						case 3:
							<lobby>5__2 = ((Entity)(YIUIComponent.ClientScene)).LobbyComp();
							num2 = ((!<lobby>5__2.BannerRequested) ? 10 : 11);
							continue;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a7:
							num2 = 1;
							continue;
							IL_0073:
							num2 = 0;
							continue;
							IL_014b:
							num2 = 6;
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
					<lobby>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<lobby>5__2 = null;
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
		private struct <RefreshLobbyForReturnGift>d__113 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel <>4__this;

			private Scene <scene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyPanel lobbyPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 4);
					SystemDomainComponent systemDomainComponent = default;
					StoryComponent storyComponent = default;
					int num3 = default;
					int num4 = default;
					bool flag2 = default;
					ETTask eTTask = default;
					while (true)
					{
						int num5;
						switch (num2)
						{
						case 0:
							systemDomainComponent = ((Entity)(<scene>5__2)).SystemDomainComp();
							if (systemDomainComponent != null)
							{
								num2 = 16;
								continue;
							}
							break;
						case 18:
							num5 = (((lobbyPanel.activityUnlocked ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_0457;
						case 2:
							num5 = 0;
							goto IL_0457;
						default:
							num2 = ((num == (1)) ? 11 : 1);
							continue;
						case 12:
							if (!((StoryComponent)(storyComponent)).IsRunning((num3)))
							{
								break;
							}
							num2 = 19;
							continue;
						case 8:
						{
							bool flag = (byte)num4 != 0;
							lobbyPanel.activityUnlocked = flag2;
							if (!flag)
							{
								break;
							}
							num2 = 10;
							continue;
						}
						case 16:
							if (((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(1)))
							{
								num2 = 13;
								continue;
							}
							break;
						case 19:
						{
							Log.LogInfo((string)("[ActivityPerform] 活动中心刚解锁，重播大厅剧情以刷出回礼"));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = <scene>5__2;
							Evt_DisposeLogicStory evt_DisposeLogicStory = new Evt_DisposeLogicStory
							{
								LogicID = num3
							};
							TraceRt.ViewEnter((280581492));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_DisposeLogicStory));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_02e7;
						}
						case 1:
							flag2 = LobbyPanel.IsActivityUnlocked();
							num2 = (flag2 ? 18 : 2);
							continue;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (!((Entity)(<scene>5__2)).IsDisposed)
							{
								num2 = 15;
								continue;
							}
							break;
						case 15:
							eTTask = ((ETTask)(SystemStoryUtil.PlayLobbyStory((string)(""), (Func<ETTask>)(null), (LobbyDisplayRequest)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01e1;
						case 9:
							num3 = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID;
							storyComponent = ((Entity)(<scene>5__2)).GetComponent<StoryComponent>();
							if (storyComponent != null)
							{
								num2 = 12;
								continue;
							}
							break;
						case 10:
							<scene>5__2 = YIUIComponent.ClientScene;
							if (<scene>5__2 != null)
							{
								num2 = 14;
								continue;
							}
							break;
						case 14:
							if (!((Entity)(<scene>5__2)).IsDisposed)
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e7;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e1;
						case 17:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							if (!((SystemDomainComponent)(systemDomainComponent)).IsSwitching)
							{
								num2 = 9;
								continue;
							}
							break;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02e7:
							num2 = 5;
							continue;
							IL_01e1:
							num2 = 7;
							continue;
							IL_0457:
							num4 = num5;
							num2 = 8;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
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
		private struct <ToCultivationMain>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							int num3 = 2;
							TraceRt.ViewEnter((9086329));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num3), (string)(""), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e7;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e7;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e7:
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

		private static readonly int ShowAnimHash = Animator.StringToHash((string)("Show"));

		private static readonly int HideAnimHash = Animator.StringToHash((string)("Hide"));

		private const string MatchLockUnlockAnim = "UI_Lock_Unlock";

		private bool _holdMatchLockForUnlock;

		private float _timeSinceLastCheck;

		private float _checkInterval = 1908845755;

		private DateTime _lastCheckTime;

		private YIUI_LobbyComponent _lobbyComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LobbyComponent>();

		private PlayerComponent _playerComp;

		private TimeSpan _dayEndTime;

		private TimeSpan _nightEndTime;

		private int _nextTime;

		private int _cycleSeconds;

		private int _upperLimit;

		private long _energyNum;

		private bool _myidolIsUnlock;

		private bool _pvpIsUnlock;

		private bool _pveIsUnlock;

		private bool activityUnlocked;

		private bool _collectIsUnlock;

		private const int SeasonTextID = 300119;

		private const int ContinueSeasonTextID = 300883;

		private const int MatchTextID = 300120;

		private const int PushTextID = 300121;

		private const int DormTextID = 300123;

		private const int PushTipsTextID = 300124;

		private const int Play_ui_system_common_get_pop_expansion = 30036;

		private const string GetNewAssistSkill = "有新的协议技能";

		private const string AssistSkillUnlock = "协议技能已解锁";

		private int _supplyCountDownGuid;

		private int _checkCountDonwGuid;

		private const int BannerSlotCount = 3;

		private const string BannerLoaderName = "LobbyBanner";

		private int _lastBannerDay = -1;

		private static int MaxUnlockedCountForNewCharacterRedDot
		{
			get
			{
				int num = 5;
				int? num2 = default;
				int? num3 = default;
				Tables tables2 = default;
				TbConstant tbConstant = default;
				while (true)
				{
					int? num4;
					switch (num)
					{
					case 0:
						num4 = null;
						goto IL_00d9;
					case 6:
						num4 = null;
						goto IL_00d9;
					case 1:
						num2 = num3;
						if (!num2.HasValue)
						{
							return 3;
						}
						num = 3;
						break;
					case 4:
					{
						TbConstant tbConstant2 = ((Tables)(tables2)).TbConstant;
						if (tbConstant2 == null)
						{
							tbConstant = tbConstant2;
							num = 0;
						}
						else
						{
							tbConstant = tbConstant2;
							num = 2;
						}
						break;
					}
					case 2:
						num4 = ((TbConstant)(tbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS;
						goto IL_00d9;
					default:
					{
						Tables tables = CfgManager.tables;
						if (tables == null)
						{
							tables2 = tables;
							num = 6;
						}
						else
						{
							tables2 = tables;
							num = 4;
						}
						break;
					}
					case 3:
						{
							return num2.GetValueOrDefault();
						}
						IL_00d9:
						num3 = num4;
						num = 1;
						break;
					}
				}
			}
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((LobbyPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("Character");
		}

		protected override void Initialize()
		{
			((LobbyPanel)(this)).InitTimeSpan();
			((LobbyPanel)(this)).InitText();
			((LobbyPanelBase)(this)).u_ComBtn_timeUIButton.btnAudioId = ExprUtility.Xor((-440005752), (-439997305));
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_UI_UpdateEnergy>((System.Action)(new System.Action(UpdateEnergy)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_UI_GoOn>((System.Action)(new System.Action(CultivationGoOn)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_UI_ForfeitCultivation>((System.Action)(new System.Action(ForfeitCultivation)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BackpackDataUpdated>)(new Action<Evt_BackpackDataUpdated>(OnBackpackDataUpdated)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_CommissionClaimableChanged>((System.Action)(new System.Action(RefreshCommissionEntryRedDot)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_FunctionUnlockChanged>)(new Action<Evt_FunctionUnlockChanged>(OnFunctionUnlockChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnNewbieGuideFlowStart)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(OnNewbieGuideFinished)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<DisplayCameraPlayingChangeEvent>)(new Action<DisplayCameraPlayingChangeEvent>(OnDisplayCameraPlayingChange)), (((byte)(0))) != 0);
			((Item_InteractiveGuidance)(((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Left)).SetTarget((EGuidanceTarget)(1));
			((Item_InteractiveGuidance)(((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Right)).SetTarget((EGuidanceTarget)(2));
			_cycleSeconds = EnergyRecoverTimeUtil.GetRecoverCycleSeconds();
			_playerComp = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
			_energyNum = ((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(_playerComp)).PlayerPhysicalInfo)).Physical;
			RedDotHelper.RefreshAllRedDots();
			((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple)).SetExtra((ERedDot)(47), (string)("有新的协议技能"));
			((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultipleVGameRedDotBindMultiple)).SetExtra((ERedDot)(49), (string)("协议技能已解锁"));
			((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple)).SetExtra((ERedDot)(0x7D30D9B4 ^ 2100353423), (string)(Lang.GetText((300868), (((byte)(0))) != 0)));
			((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple)).SetExtra((ERedDot)(60), (string)(Lang.GetText((300881), (((byte)(0))) != 0)));
			activityUnlocked = LobbyPanel.IsActivityUnlocked();
		}

		public void DoPreBackAdd(PanelInfo info)
		{
			DisplayUtility.EarlyRestartMainInterfaceCutscene();
		}

		protected override void OnEnable()
		{
			((LobbyPanel)(this)).ResetDormitoryBtnToNormal();
			((LobbyPanel)(this)).ResetCollectBtnToNormal();
			DisplayUtility.RegisterMainCutsceneArea();
			((LobbyPanel)(this)).UpdateHeaderView();
			((LobbyPanel)(this)).RefreshUnlockNewCharacterRedDot();
			((LobbyPanel)(this)).UpdateCoachLevel();
			((LobbyPanel)(this)).UpdateEnergy();
			((LobbyPanel)(this)).CheckCultivationScriptRunning();
			((LobbyPanel)(this)).RefreshCommissionEntryRedDot();
			((LobbyPanel)(this)).CheckSupplyStartCountDown();
			((LobbyPanel)(this)).CheckMyidolRedDot();
			((LobbyPanel)(this)).CheckFunIsUnlock();
			RedDotHelper.SyncAchievementRedDotSuppress();
			RedDotHelper.SyncFairPVPRedDotSuppress();
			((LobbyPanel)(this)).RegisterGrowthBubbleListener();
			LobbyCoachLv3TipRedDotHelper.Refresh((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple));
			ChallengeLevelTipRedDotHelper.Refresh((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple));
			((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple)).SetExtra((ERedDot)(64), (string)(Lang.GetText((1440012), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
			((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple)).SetExtra((ERedDot)(66), (string)(Lang.GetText((1440015), (((byte)(0))) != 0)));
			((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple)).SetExtra((ERedDot)(ExprUtility.Add((-253563510), (253563575))), (string)(Lang.GetText((1440013), (((byte)(0))) != 0)));
			((LobbyPanel)(this)).EnsureCultivateScriptDataForLobbyTips();
			LobbyCultivateTryHarderTipRedDotHelper.Refresh();
			LobbyAvatarCameraGuideHold.TryMountHostedPanels();
			((Item_InteractiveGuidance)(((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Right)).Refresh();
			((Item_InteractiveGuidance)(((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Left)).Refresh();
			((ETTask)(((LobbyPanel)(this)).RefreshBannersAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshBannersAsync>d__38))]
		private unsafe ETTask RefreshBannersAsync()
		{
			<RefreshBannersAsync>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ApplyBannerViewAsync>d__39))]
		private unsafe ETTask ApplyBannerViewAsync(List<CBannerConfig> banners)
		{
			<ApplyBannerViewAsync>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.banners = banners;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ApplyBannerSpriteAsync>d__40))]
		private unsafe ETTask ApplyBannerSpriteAsync(Image image, CBannerConfig cfg)
		{
			<ApplyBannerSpriteAsync>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.cfg = cfg;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private Image GetBannerImage(int index)
		{
			int num = ((index != 0) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((LobbyPanelBase)(this)).u_ComCdbg_1Image;
				case 0:
					return ((LobbyPanelBase)(this)).u_ComCdbg_2Image;
				case 3:
					return ((LobbyPanelBase)(this)).u_ComCdbg_3Image;
				}
				num = ((index == (1)) ? 0 : 3);
			}
		}

		private void CheckBannerCrossDay()
		{
			int num = 1;
			int dayOfYear = default;
			while (true)
			{
				switch (num)
				{
				default:
					dayOfYear = DateTime.Now.DayOfYear;
					if (dayOfYear == _lastBannerDay)
					{
						return;
					}
					break;
				case 0:
					_lastBannerDay = dayOfYear;
					((LobbyPanel)(this)).ReapplyVisibleBanners();
					return;
				}
				num = 0;
			}
		}

		private void ReapplyVisibleBanners()
		{
			int num = 1;
			LobbyComponent lobbyComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					lobbyComponent = ((Entity)(YIUIComponent.ClientScene)).LobbyComp();
					if (!lobbyComponent.BannerRequested)
					{
						return;
					}
					break;
				case 0:
					((LobbyComponent)(lobbyComponent)).RefreshVisibleBanners();
					((ETTask)(((LobbyPanel)(this)).ApplyBannerViewAsync((List<CBannerConfig>)(lobbyComponent.VisibleBanners)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void OnEventBannerClick(int index)
		{
			int num = 2;
			CBannerConfig cBannerConfig = default;
			LobbyComponent lobbyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cBannerConfig = lobbyComponent.VisibleBanners[index];
					num = ((((CBannerConfig)(cBannerConfig)).JumpId > 0) ? 0 : 4);
					break;
				default:
					lobbyComponent = ((Entity)(YIUIComponent.ClientScene)).LobbyComp();
					num = ((index < lobbyComponent.VisibleBanners.Count) ? 1 : 3);
					break;
				case 4:
				{
					Log.LogWarning((string)("[Banner] 该条没有跳转目标 bannerId={0}"), (((CBannerConfig)(cBannerConfig)).Id));
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((398311408));
					UIHelper.ShowTips((string)("该活动暂未开放"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					Log.LogWarning((string)("[Banner] 点击下标越界 index:{0} count:{1}"), (index), (lobbyComponent.VisibleBanners.Count));
					return;
				case 0:
					Log.LogInfo((string)("[Banner] 跳转 bannerId={0} jump={1}"), (((CBannerConfig)(cBannerConfig)).Id), (((CBannerConfig)(cBannerConfig)).JumpId));
					PanelOpenHelper.OpenPanel((((CBannerConfig)(cBannerConfig)).JumpId));
					return;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GenericDotweenCarousel)(((LobbyPanelBase)(this)).u_ComW_CdGroupGenericDotweenCarousel)).OnClose();
					return;
				}
				DisplayUtility.UnregisterMainCutsceneArea();
				((LobbyPanel)(this)).UnregisterGrowthBubbleListener();
				((LobbyPanel)(this)).StopSupplyCountDown();
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_checkCountDonwGuid));
				_checkCountDonwGuid = 0;
				if ((UnityEngine.Object)(((LobbyPanelBase)(this)).u_ComW_CdGroupGenericDotweenCarousel) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnDestroy()
		{
			int num = 18;
			EventDispatcherComponent eventDispatcherComponent10 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent16 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent11 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent13 = default;
			EventDispatcherComponent eventDispatcherComponent8 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = 0;
					continue;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent10)).UnRegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnNewbieGuideFlowStart)));
					goto case 4;
				case 4:
					num = 2;
					continue;
				case 5:
					num = 25;
					continue;
				case 17:
					return;
				case 21:
					((EventDispatcherComponent)(eventDispatcherComponent7)).UnRegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(OnNewbieGuideFinished)));
					goto case 7;
				case 10:
					((EventDispatcherComponent)(eventDispatcherComponent16)).UnRegisterEvent<Evt_CommissionClaimableChanged>((System.Action)(new System.Action(RefreshCommissionEntryRedDot)));
					goto case 8;
				case 15:
					((EventDispatcherComponent)(eventDispatcherComponent5)).UnRegisterEvent<Evt_UI_GoOn>((System.Action)(new System.Action(CultivationGoOn)));
					goto case 5;
				case 24:
					((EventDispatcherComponent)(eventDispatcherComponent11)).UnRegisterEvent<Evt_UI_UpdateEnergy>((System.Action)(new System.Action(UpdateEnergy)));
					goto case 14;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent6 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						num = 7;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						num = 21;
					}
					continue;
				}
				case 22:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_BackpackDataUpdated>)(new Action<Evt_BackpackDataUpdated>(OnBackpackDataUpdated)));
					goto case 26;
				case 9:
				{
					EventDispatcherComponent eventDispatcherComponent17 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent17 == null)
					{
						eventDispatcherComponent10 = eventDispatcherComponent17;
						num = 4;
					}
					else
					{
						eventDispatcherComponent10 = eventDispatcherComponent17;
						num = 1;
					}
					continue;
				}
				case 19:
				{
					EventDispatcherComponent eventDispatcherComponent15 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent15 == null)
					{
						eventDispatcherComponent16 = eventDispatcherComponent15;
						num = 8;
					}
					else
					{
						eventDispatcherComponent16 = eventDispatcherComponent15;
						num = 10;
					}
					continue;
				}
				case 26:
					num = 19;
					continue;
				case 13:
					((EventDispatcherComponent)(eventDispatcherComponent13)).UnRegisterEvent<Evt_UI_ForfeitCultivation>((System.Action)(new System.Action(ForfeitCultivation)));
					goto case 11;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent14 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent14 == null)
					{
						eventDispatcherComponent8 = eventDispatcherComponent14;
						num = 16;
					}
					else
					{
						eventDispatcherComponent8 = eventDispatcherComponent14;
						num = 6;
					}
					continue;
				}
				case 7:
					num = 3;
					continue;
				case 14:
					num = 23;
					continue;
				case 11:
					num = 20;
					continue;
				case 25:
				{
					EventDispatcherComponent eventDispatcherComponent12 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent12 == null)
					{
						eventDispatcherComponent13 = eventDispatcherComponent12;
						num = 11;
					}
					else
					{
						eventDispatcherComponent13 = eventDispatcherComponent12;
						num = 13;
					}
					continue;
				}
				case 16:
					num = 9;
					continue;
				case 20:
				{
					EventDispatcherComponent eventDispatcherComponent9 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent9 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent9;
						num = 26;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent9;
						num = 22;
					}
					continue;
				}
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent8)).UnRegisterEvent((Action<Evt_FunctionUnlockChanged>)(new Action<Evt_FunctionUnlockChanged>(OnFunctionUnlockChanged)));
					goto case 16;
				case 23:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent5 = eventDispatcherComponent4;
						num = 5;
					}
					else
					{
						eventDispatcherComponent5 = eventDispatcherComponent4;
						num = 15;
					}
					continue;
				}
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 17;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 12;
					}
					continue;
				}
				case 12:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<DisplayCameraPlayingChangeEvent>)(new Action<DisplayCameraPlayingChangeEvent>(OnDisplayCameraPlayingChange)));
					return;
				}
				YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
				EventDispatcherComponent eventDispatcherComponent18 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent18 == null)
				{
					eventDispatcherComponent11 = eventDispatcherComponent18;
					num = 14;
				}
				else
				{
					eventDispatcherComponent11 = eventDispatcherComponent18;
					num = 24;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__47))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(ExprUtility.Xor((-2097817526), (-2097817525))));
			((LobbyPanel)(this)).InitTimeState();
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__49))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenEnd()
		{
			((LobbyPanel)(this)).TryRegisterAndTriggerCultivationInherit();
			((LobbyPanel)(this)).TryTriggerCoachPrivilegeGuide();
			((ETTask)(((FacePopupComponent)(((Entity)(YIUIComponent.ClientScene)).FacePopupComp())).CheckLobbyTriggers())).Coroutine();
			((BasePanel)(this)).OnOpenTweenEnd();
		}

		protected override void OnCloseTweenStart()
		{
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__52))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_timeSinceLastCheck -= _checkInterval;
					((LobbyPanel)(this)).CheckTimeTransition();
					((LobbyPanel)(this)).UpdateNextPhysicalTime();
					((LobbyPanel)(this)).CheckBannerCrossDay();
					return;
				}
				_timeSinceLastCheck += Time.deltaTime;
				if (_timeSinceLastCheck >= _checkInterval)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnEventMatchClickAction>d__54))]
		protected unsafe override ETTask OnEventMatchClickAction()
		{
			<OnEventMatchClickAction>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CultivationGoOn()
		{
			((ETTask)(((LobbyPanel)(this)).ToCultivationMain())).Coroutine();
		}

		[AsyncStateMachine(typeof(<ToCultivationMain>d__56))]
		private unsafe ETTask ToCultivationMain()
		{
			<ToCultivationMain>d__56 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ForfeitCultivation()
		{
			((LobbyPanel)(this)).CheckCultivationScriptRunning();
		}

		private void CheckCultivationScriptRunning()
		{
			int num = 4;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((LobbyPanel)(this)).SetW_TimeBtnActive((((byte)(1))) != 0);
					((TMP_Text)(((LobbyPanelBase)(this)).u_ComTextScriptsNameTextMeshProUGUI)).SetText((string)(Lang.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Name), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComGroup_particle_TipsRectTransform)).gameObject)).SetActive(((((CultivationComponent)(cultivationComponent)).GetOpenWithNotEnoughEnergy() ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
				{
					cultivationComponent = ((Entity)(YIUIComponent.Instance)).CultivationComp();
					bool flag = CultivationUtil.IsValidScriptState((EnumCultivateScriptState)((int)((CultivationComponent)(cultivationComponent)).GetScriptState()));
					((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple)).SetKeyHidden((ERedDot)(66), ((flag ? ((byte)1) : ((byte)0))) != 0);
					num = ((!flag) ? 2 : 0);
					break;
				}
				case 0:
				{
					int num2 = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((num2));
					if (cCultivationScript != null)
					{
						num = 1;
						break;
					}
					goto IL_0030;
				}
				case 1:
					VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(((LobbyPanelBase)(this)).u_ComIconRawImage), (string)(((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptCardPic), (string)("LobbyPanel"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (System.Action)(null));
					goto IL_0030;
				case 2:
					{
						((LobbyPanel)(this)).SetW_TimeBtnActive((((byte)(0))) != 0);
						return;
					}
					IL_0030:
					num = 3;
					break;
				}
			}
		}

		private void SetW_TimeBtnActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComW_TimeBtnImage)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComW_SeasonScriptBtnUIButton)).gameObject)).SetActive(((((active ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<OnEventSeasonScriptClickAction>d__60))]
		protected unsafe override ETTask OnEventSeasonScriptClickAction()
		{
			<OnEventSeasonScriptClickAction>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnNewbieGuideFinished(Evt_NewbieGuideFinished evt)
		{
						goto __obf_state_826_default;
			__obf_state_826_3:
				ChallengeLevelTipRedDotHelper.Refresh((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple));
				goto IL_0049;
			__obf_state_826_default:
				if (evt.GuideId != 3003301)
				{
					goto __obf_state_826_2;
				}
				goto IL_007d;
			__obf_state_826_1:
				if (evt.GuideId == 3006002)
				{
					CommissionGuideUtil.RefreshCommissionUnlockRedDot();
				}
				return;
			__obf_state_826_2:
				{
					if (evt.GuideId != (3003302))
					{
						goto IL_0049;
					}
					goto IL_007d;
				}
			IL_0049:
				goto __obf_state_826_1;
			IL_007d:
				goto __obf_state_826_3;


		}

		private void RefreshUnlockNewCharacterRedDot()
		{
			int num = 5;
			BackpackComponent backpackComponent = default;
			bool flag = default;
			int num5 = default;
			CharacterComponent characterComponent = default;
			int num9 = default;
			long num7 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				long num11;
				int num4;
				int num6;
				int num10;
				switch (num)
				{
				case 6:
					num11 = ((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((1101000003));
					goto IL_017d;
				case 11:
				{
					int num8 = 0x7D30D9B4 ^ 2100353423;
					if (!flag)
					{
						num5 = num8;
						num = 9;
					}
					else
					{
						num5 = num8;
						num = 1;
					}
					break;
				}
				case 1:
					num4 = num5;
					num6 = 1;
					goto IL_01b1;
				case 4:
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					num = ((characterComponent != null) ? 3 : 0);
					break;
				case 3:
					num10 = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacterCount();
					goto IL_018a;
				case 2:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_017d;
				case 0:
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_018a;
				case 8:
					flag = ((num9 > LobbyPanel.MaxUnlockedCountForNewCharacterRedDot) ? 1 : 0) == 0;
					goto IL_0109;
				case 10:
					if (num7 > 0)
					{
						num = 4;
						break;
					}
					goto IL_0109;
				default:
					flag = (byte)(0) != 0;
					backpackComponent = ((Entity)(YIUIComponent.Instance)).BackpackComp();
					num = ((backpackComponent == null) ? 2 : 6);
					break;
				case 9:
					num4 = num5;
					num6 = 0;
					goto IL_01b1;
				case 7:
					{
						RedDotHelper.SetCount((ERedDot)(num2), (num3));
						return;
					}
					IL_01b1:
					num3 = num6;
					num2 = num4;
					num = 7;
					break;
					IL_0109:
					num = 11;
					break;
					IL_018a:
					num9 = num10;
					num = 8;
					break;
					IL_017d:
					num7 = num11;
					num = 10;
					break;
				}
			}
		}

		private static bool IsGrowOrDormBubbleShowing()
		{
			int num = ((YIUIComponent.ClientScene == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return RedDotHelper.GetCount((60), (((byte)(0))) != 0) > 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((RedDotHelper.GetCount((0x7D30D9B4 ^ 2100353423), (((byte)(0))) != 0) <= 0) ? 3 : 2);
					break;
				case 2:
					return (byte)(1) != 0;
				}
			}
		}

		private static void SyncCoachBubbleSuppress()
		{
			int num = 0;
			UIRedDotComponent uIRedDotComponent = default;
			object obj = default;
			RedDotData redDotData = default;
			Scene scene = default;
			RedDotData redDotData3 = default;
			bool flag = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					uIRedDotComponent = (UIRedDotComponent)obj;
					if (uIRedDotComponent == null)
					{
						return;
					}
					num = 2;
					break;
				case 9:
				{
					RedDotData redDotData4 = ((UIRedDotComponent)(uIRedDotComponent)).GetData((0x23965891 ^ 597055631));
					if (redDotData4 == null)
					{
						redDotData = redDotData4;
						num = 7;
					}
					else
					{
						redDotData = redDotData4;
						num = 8;
					}
					break;
				}
				case 7:
					return;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 5;
					}
					else
					{
						scene = clientScene;
						num = 3;
					}
					break;
				}
				case 3:
					obj2 = ((Entity)(scene)).GetComponent<UIRedDotComponent>();
					goto IL_00f0;
				case 4:
					((RedDotData)(redDotData3)).SetSuppressed(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto case 1;
				case 5:
					obj2 = null;
					goto IL_00f0;
				case 2:
				{
					flag = LobbyPanel.IsGrowOrDormBubbleShowing();
					RedDotData redDotData2 = ((UIRedDotComponent)(uIRedDotComponent)).GetData((29));
					if (redDotData2 == null)
					{
						redDotData3 = redDotData2;
						num = 1;
					}
					else
					{
						redDotData3 = redDotData2;
						num = 4;
					}
					break;
				}
				case 1:
					num = 9;
					break;
				case 8:
					{
						((RedDotData)(redDotData)).SetSuppressed(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00f0:
					obj = obj2;
					num = 6;
					break;
				}
			}
		}

		private static void OnGrowthBubbleRedDotChanged(int key, int count)
		{
			LobbyPanel.SyncCoachBubbleSuppress();
		}

		private void RegisterGrowthBubbleListener()
		{
			int num = 8;
			Func<int, Action<int, int>, bool> func4 = default;
			Func<int, Action<int, int>, bool> func = default;
			Func<int, Action<int, int>, bool> func3 = default;
			Func<int, Action<int, int>, bool> func2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					return;
				case 1:
				{
					Func<int, Action<int, int>, bool> removeChanged = YIUIFramework.Singleton<RedDotMgr>.Inst.RemoveChanged;
					if (removeChanged == null)
					{
						func4 = removeChanged;
						num = 7;
					}
					else
					{
						func4 = removeChanged;
						num = 12;
					}
					break;
				}
				case 4:
				{
					Func<int, Action<int, int>, bool> addChanged2 = YIUIFramework.Singleton<RedDotMgr>.Inst.AddChanged;
					if (addChanged2 == null)
					{
						func = addChanged2;
						num = 10;
					}
					else
					{
						func = addChanged2;
						num = 2;
					}
					break;
				}
				case 11:
					num = 4;
					break;
				case 7:
					num = 6;
					break;
				default:
					if (YIUIFramework.Singleton<RedDotMgr>.Inst != null)
					{
						num = 1;
						break;
					}
					return;
				case 12:
					func4(0x7D30D9B4 ^ 2100353423, OnGrowthBubbleRedDotChanged);
					goto case 7;
				case 9:
				{
					Func<int, Action<int, int>, bool> removeChanged2 = YIUIFramework.Singleton<RedDotMgr>.Inst.RemoveChanged;
					if (removeChanged2 == null)
					{
						func3 = removeChanged2;
						num = 11;
					}
					else
					{
						func3 = removeChanged2;
						num = 5;
					}
					break;
				}
				case 0:
					num = 9;
					break;
				case 6:
				{
					Func<int, Action<int, int>, bool> addChanged = YIUIFramework.Singleton<RedDotMgr>.Inst.AddChanged;
					if (addChanged == null)
					{
						func2 = addChanged;
						num = 0;
					}
					else
					{
						func2 = addChanged;
						num = 3;
					}
					break;
				}
				case 5:
					func3(60, OnGrowthBubbleRedDotChanged);
					goto case 11;
				case 3:
					func2(ExprUtility.Xor((2100353460), (2100353423)), OnGrowthBubbleRedDotChanged);
					goto case 0;
				case 2:
					func(60, OnGrowthBubbleRedDotChanged);
					return;
				}
			}
		}

		private void UnregisterGrowthBubbleListener()
		{
			int num = 3;
			Func<int, Action<int, int>, bool> func = default;
			Func<int, Action<int, int>, bool> func2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				default:
					if (YIUIFramework.Singleton<RedDotMgr>.Inst == null)
					{
						return;
					}
					num = 2;
					break;
				case 5:
				{
					Func<int, Action<int, int>, bool> removeChanged2 = YIUIFramework.Singleton<RedDotMgr>.Inst.RemoveChanged;
					if (removeChanged2 == null)
					{
						func = removeChanged2;
						num = 4;
					}
					else
					{
						func = removeChanged2;
						num = 1;
					}
					break;
				}
				case 6:
					func2(0x7D30D9B4 ^ 2100353423, OnGrowthBubbleRedDotChanged);
					goto case 0;
				case 2:
				{
					Func<int, Action<int, int>, bool> removeChanged = YIUIFramework.Singleton<RedDotMgr>.Inst.RemoveChanged;
					if (removeChanged == null)
					{
						func2 = removeChanged;
						num = 0;
					}
					else
					{
						func2 = removeChanged;
						num = 6;
					}
					break;
				}
				case 0:
					num = 5;
					break;
				case 1:
					func(60, OnGrowthBubbleRedDotChanged);
					return;
				}
			}
		}

		private void RefreshCommissionEntryRedDot()
		{
			int num = 3;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				int num6;
				switch (num)
				{
				case 1:
					num4 = num5;
					num6 = 1;
					goto IL_00b0;
				case 2:
					num4 = num5;
					num6 = 0;
					goto IL_00b0;
				case 0:
					{
						RedDotHelper.SetCount((ERedDot)(num2), (num3));
						return;
					}
					IL_00b0:
					num3 = num6;
					num2 = num4;
					num = 0;
					continue;
				}
				bool item = CultivationEntryUtil.FindFirstClaimableScript().Item1;
				((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComPanel_CommissionTipsRectTransform)).gameObject)).SetActive(((item ? ((byte)1) : ((byte)0))) != 0);
				((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple)).SetDefaultStyleHidden(((item ? ((byte)1) : ((byte)0))) != 0);
				int num7 = 40;
				if (!item)
				{
					num5 = num7;
					num = 2;
				}
				else
				{
					num5 = num7;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventMusicClickAction>d__71))]
		protected unsafe override ETTask OnEventMusicClickAction()
		{
			<OnEventMusicClickAction>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventDormitoryClickAction>d__72))]
		protected unsafe override ETTask OnEventDormitoryClickAction()
		{
			<OnEventDormitoryClickAction>d__72 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventClickCollectAction>d__73))]
		protected unsafe override ETTask OnEventClickCollectAction()
		{
			<OnEventClickCollectAction>d__73 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventPushClickAction>d__74))]
		protected unsafe override ETTask OnEventPushClickAction()
		{
			<OnEventPushClickAction>d__74 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventPassClickAction>d__75))]
		protected unsafe override ETTask OnEventPassClickAction()
		{
			<OnEventPassClickAction>d__75 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventShopClickAction>d__76))]
		protected unsafe override ETTask OnEventShopClickAction()
		{
			<OnEventShopClickAction>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickEnergyAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<EnergyRecoverPanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventClickTimeAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComTipsRectTransform)).gameObject)).activeSelf)
					{
						break;
					}
					return;
				case 0:
				{
					((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComTipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					long num2 = EnergyRecoverTimeUtil.GetDisplayEnergy();
					((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComTimeRectTransform)).gameObject)).SetActive((((num2 < _upperLimit) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComTimeOverRectTransform)).gameObject)).SetActive((((((num2 < _upperLimit) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((ETTask)(((Animator)(((LobbyPanelBase)(this)).u_ComTipsAnimator)).PlayAndWaitAnimation((ShowAnimHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
					return;
				}
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OnEventClickCloseAction>d__79))]
		protected unsafe override ETTask OnEventClickCloseAction()
		{
			<OnEventClickCloseAction>d__79 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void ForwardToPhysics(Vector3 screenPos)
		{
			int num = 0;
			RaycastHit raycastHit = default;
			int num4 = default;
			Camera camera = default;
			PhysicsRaycaster physicsRaycaster = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
				{
					PointerEventData pointerEventData = new PointerEventData(UnityEngine.EventSystems.EventSystem.current);
					((PointerEventData)(pointerEventData)).position = ((Vector2)(screenPos));
					PointerEventData pointerEventData2 = pointerEventData;
					ExecuteEvents.ExecuteHierarchy((GameObject)(((UnityEngine.Component)(((RaycastHit*)((nint)(&raycastHit)))->collider)).gameObject), (BaseEventData)(pointerEventData2), (ExecuteEvents.EventFunction<IPointerClickHandler>)(ExecuteEvents.pointerClickHandler));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
				case 4:
				{
					int num3 = num4;
					if (UnityEngine.Physics.Raycast((((Camera)(camera)).ScreenPointToRay((screenPos))), out raycastHit, (198212703), (num3), (QueryTriggerInteraction)(1)))
					{
						num = 1;
						continue;
					}
					return;
				}
				case 3:
				{
					LayerMask layerMask = ((PhysicsRaycaster)(physicsRaycaster)).eventMask;
					num2 = ((LayerMask*)((nint)(&layerMask)))->value;
					break;
				}
				default:
					camera = Camera.main;
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					num2 = 0xF4B0474 ^ -256574577;
					break;
				case 2:
					physicsRaycaster = ((UnityEngine.Component)(camera)).GetComponent<PhysicsRaycaster>();
					num = ((!(UnityEngine.Object)(physicsRaycaster) != (UnityEngine.Object)(null)) ? 5 : 3);
					continue;
				}
				num4 = num2;
				num = 4;
			}
		}

		[AsyncStateMachine(typeof(<OnEventClickGrowthAction>d__81))]
		protected unsafe override ETTask OnEventClickGrowthAction()
		{
			<OnEventClickGrowthAction>d__81 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventClickAssessAction>d__82))]
		protected unsafe override ETTask OnEventClickAssessAction()
		{
			<OnEventClickAssessAction>d__82 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventActivityAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((LobbyPanel)(this)).RefreshActivityEntry();
					return;
				default:
					num = ((!LobbyPanel.IsActivityUnlocked()) ? 1 : 2);
					break;
				case 2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					int num2 = 17;
					TraceRt.ViewEnter((437076684));
					ETTask eTTask = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num2), (string)(""), (default));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
				}
			}
		}

		protected override void OnEventBanner1Action()
		{
			((LobbyPanel)(this)).OnEventBannerClick((ExprUtility.Multiply((-1691519837), (0))));
		}

		protected override void OnEventBanner2Action()
		{
			((LobbyPanel)(this)).OnEventBannerClick((ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		protected override void OnEventBanner3Action()
		{
			((LobbyPanel)(this)).OnEventBannerClick((2));
		}

		protected override void OnEventBannerHitAction()
		{
			int num = 2;
			GenericDotweenCarousel genericDotweenCarousel = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogWarning((string)("[Banner] 点击热区没有取到轮播组件"));
					return;
				default:
					genericDotweenCarousel = ((LobbyPanelBase)(this)).u_ComW_CdGroupGenericDotweenCarousel;
					num = ((UnityEngine.Object)(genericDotweenCarousel) == (UnityEngine.Object)(null) ? 1 : 0);
					break;
				case 0:
					((LobbyPanel)(this)).OnEventBannerClick((((GenericDotweenCarousel)(genericDotweenCarousel)).CurrentIndex));
					return;
				}
			}
		}

		private void OnBackpackDataUpdated(Evt_BackpackDataUpdated evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (AssistCardRedPointHelper.ContainsStarUpMaterial((HashSet<int>)(evt.UpdatedItemIds)))
					{
						AssistCardRedPointHelper.RefreshRedPoint();
					}
					break;
				case 1:
					RedDotHelper.RefreshBagRecentRedPoint();
					return;
				}
				num = 1;
			}
		}

		private void CloseAllView()
		{
			((LobbyPanel)(this)).ResetCollectBtnToNormal();
			((LobbyPanel)(this)).ResetDormitoryBtnToNormal();
			((BasePanel)(this)).CloseView<DormitoryView>((((byte)(1))) != 0);
			((BasePanel)(this)).CloseView<CollectView>((((byte)(1))) != 0);
		}

		public void ResetDormitoryBtnToNormal()
		{
			((UIStateBinder)(((LobbyPanelBase)(this)).u_ComBtn_DormitoryUIStateBinder)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
		}

		public void ResetCollectBtnToNormal()
		{
			((UIStateBinder)(((LobbyPanelBase)(this)).u_ComCollect)).ApplyState((0));
		}

		private void UpdateHeaderView()
		{
			HeaderLobbyViewData headerLobbyViewData = ((YIUI_LobbyComponent)(_lobbyComponent)).ConstructHeaderLobbyViewData();
			((HeaderLobby)(((LobbyPanelBase)(this)).u_UIHeaderLobby)).OnUpdateLobbyView((HeaderLobbyViewData)(headerLobbyViewData));
		}

		private void TryRegisterAndTriggerCultivationInherit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (CultivationInheritUtil.RaiseInheritNotificationInLobby())
					{
						break;
					}
					return;
				case 0:
					((DelayedNotificationComponent)(((Entity)(YIUIComponent.ClientScene)).DelayedNotificationComp())).EnterOrResumeScope((ENotificationScopeType)(1));
					return;
				}
				num = 0;
			}
		}

		private void TryTriggerCoachPrivilegeGuide()
		{
			if (!Game.Base.Runtime.Config.RuntimeSettings.NewbieGuideEnable)
			{
				return;
			}
			Scene clientScene = default;
						goto __obf_state_827_default;
			__obf_state_827_default:
				clientScene = YIUIComponent.ClientScene;
				if (!((FunctionUnlockComponent)(((Entity)(clientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(ExprUtility.Add((2138361805), (-2138361779)))))
				{
					return;
				}
				goto __obf_state_827_1;
			__obf_state_827_1:
				if (((Entity)(clientScene)).GetComponent<NewbieGuideComponent>() != null)
				{
					goto __obf_state_827_0;
				}
				return;
			__obf_state_827_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = clientScene;
					Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
					{
						Type = (EGuideTriggerType)ExprUtility.Add((2018297415), (-2018297411)),
						Args = GuideTriggerArgs.ForGuideNotify((3001001), (ExprUtility.Multiply((-1691519837), (0))))
					};
					TraceRt.ViewEnter((217922005));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
					TraceRt.ViewExit();
					return;
				}


		}

		private void OnDisplayCameraPlayingChange(DisplayCameraPlayingChangeEvent evt)
		{
			((Item_InteractiveGuidance)(((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Right)).Refresh();
			((Item_InteractiveGuidance)(((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Left)).Refresh();
		}

		private void OnNewbieGuideFlowStart(Evt_NewbieGuideFlowStart evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.GuideId == 2200001)
					{
						break;
					}
					return;
				case 1:
					((ETTask)(GuideOpenInheritPanel((System.Action)(evt.CompleteCallback)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void InitTimeSpan()
		{
			int num = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).DayTimeToNight;
			int hours = num / 10000;
			int minutes = ExprUtility.Divide((num), (100)) % ExprUtility.Add((-2060908889), (2060908989));
			int seconds = num % (100);
			_dayEndTime = new TimeSpan(hours, minutes, seconds);
			int num2 = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).NightTimeToDay;
			int hours2 = num2 / 10000;
			int minutes2 = num2 / ExprUtility.Add((-2060908889), (2060908989)) % ExprUtility.Add((-2060908889), (2060908989));
			int seconds2 = num2 % ExprUtility.Add((-2060908889), (2060908989));
			_nightEndTime = new TimeSpan(hours2, minutes2, seconds2);
		}

		private void InitTimeState()
		{
			TimeSpan timeOfDay = default;
						goto __obf_state_828_default;
			__obf_state_828_0:
				if (!(timeOfDay < _nightEndTime))
				{
					goto __obf_state_828_3;
				}
				goto IL_0064;
			__obf_state_828_default:
				timeOfDay = DateTime.Now.TimeOfDay;
				if (!(timeOfDay > _dayEndTime))
				{
					goto __obf_state_828_0;
				}
				goto IL_0064;
			__obf_state_828_2:
				((YIUI_LobbyComponent)(_lobbyComponent)).OnNightStart();
				return;
			__obf_state_828_3:
				{
					((YIUI_LobbyComponent)(_lobbyComponent)).OnDayStart();
					return;
				}
			IL_0064:
				goto __obf_state_828_2;


		}

		private void CheckTimeTransition()
		{
			DateTime now = default;
						goto __obf_state_829_default;
			__obf_state_829_0:
				((YIUI_LobbyComponent)(_lobbyComponent)).OnNightStart();
				goto IL_002a;
			__obf_state_829_default:
				now = DateTime.Now;
				if (now.Minute == _lastCheckTime.Minute)
				{
					return;
				}
				goto __obf_state_829_1;
			__obf_state_829_2:
				((YIUI_LobbyComponent)(_lobbyComponent)).OnDayStart();
				goto IL_002a;
			__obf_state_829_1:
				{
					TimeSpan timeOfDay = now.TimeOfDay;
					bool flag = ((YIUI_LobbyComponent)(_lobbyComponent)).IsTimeMatch((timeOfDay), (_dayEndTime));
					bool flag2 = ((YIUI_LobbyComponent)(_lobbyComponent)).IsTimeMatch((timeOfDay), (_nightEndTime));
					if (!flag)
					{
						if (flag2)
						{
							goto __obf_state_829_0;
						}
						goto IL_002a;
					}
					goto __obf_state_829_2;
				}
			__obf_state_829_4:
				{
					_lastCheckTime = now;
					return;
				}
			IL_002a:
				goto __obf_state_829_4;


		}

		private unsafe void UpdateCoachLevel()
		{
			int num = 3;
			int coachLevel = default;
			cfg.Coach.CCoachLevel cCoachLevel = default;
			Color color3 = default;
			Color color2 = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				default:
					coachLevel = ((Entity)(YIUIComponent.ClientScene)).CoachComp().CoachLevel;
					cCoachLevel = ((cfg.Coach.TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).GetOrDefault((coachLevel));
					if (cCoachLevel != null)
					{
						num = 5;
						break;
					}
					goto IL_008f;
				case 5:
					switch (((cfg.Coach.CCoachLevel)(cCoachLevel)).Grade)
					{
					case cfg.Coach.ECoachGrade.High:
						num = 0;
						goto end_IL_0009;
					case cfg.Coach.ECoachGrade.Middle:
						num = 2;
						goto end_IL_0009;
					case cfg.Coach.ECoachGrade.Low:
						num = 1;
						goto end_IL_0009;
					}
					goto IL_008f;
				case 1:
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#7EFFE2"), out color3);
					((Graphic)(((LobbyPanelBase)(this)).u_ComTxt_LvNumTextMeshProUGUI)).color = (color3);
					((Graphic)(((LobbyPanelBase)(this)).u_ComTxt_LvTextMeshProUGUI)).color = (color3);
					goto IL_008f;
				case 2:
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#7ECAFF"), out color2);
					((Graphic)(((LobbyPanelBase)(this)).u_ComTxt_LvNumTextMeshProUGUI)).color = (color2);
					((Graphic)(((LobbyPanelBase)(this)).u_ComTxt_LvTextMeshProUGUI)).color = (color2);
					goto IL_008f;
				case 0:
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#FF82E3"), out color);
					((Graphic)(((LobbyPanelBase)(this)).u_ComTxt_LvNumTextMeshProUGUI)).color = (color);
					((Graphic)(((LobbyPanelBase)(this)).u_ComTxt_LvTextMeshProUGUI)).color = (color);
					goto IL_008f;
				case 4:
					{
						int num2 = ExprUtility.Subtract((coachLevel), (ExprUtility.Xor((-2097817526), (-2097817525))));
						((TMP_Text)(((LobbyPanelBase)(this)).u_ComTxt_LvNum_1TextMeshProUGUI)).text = (string)(num2.ToString());
						((TMP_Text)(((LobbyPanelBase)(this)).u_ComTxt_LvNumTextMeshProUGUI)).text = (string)(num2.ToString());
						LobbyPanel.SyncCoachBubbleSuppress();
						((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).IsShowPrivilegeRedDot();
						return;
					}
					IL_008f:
					num = 4;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private void UpdateEnergy()
		{
			_energyNum = EnergyRecoverTimeUtil.GetDisplayEnergy();
			_upperLimit = EnergyRecoverTimeUtil.GetDisplayUpperLimit();
			((LobbyPanel)(this)).CheckEnergyNum((_energyNum));
			CommissionGuideUtil.RefreshCommissionUnlockRedDot();
			LobbyCultivateTryHarderTipRedDotHelper.Refresh();
		}

		private void EnsureCultivateScriptDataForLobbyTips()
		{
			int num = 3;
			Scene scene = default;
			ScenarioComponent scenarioComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					obj2 = ((Entity)(scene)).ScenarioComp();
					goto IL_00a3;
				case 4:
					obj2 = null;
					goto IL_00a3;
				case 0:
					if (scenarioComponent.CycleScripts != null)
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					scenarioComponent = (ScenarioComponent)obj;
					if (scenarioComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (!((Entity)(scenarioComponent)).IsDisposed)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					{
						((ETTask<bool>)(((ScenarioComponent)(scenarioComponent)).EnsureScriptDataAsync((((byte)(0))) != 0))).Coroutine();
						return;
					}
					IL_00a3:
					obj = obj2;
					num = 6;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 4;
				}
				else
				{
					scene = clientScene;
					num = 5;
				}
			}
		}

		private void CheckEnergyNum(long currentEnergy)
		{
			((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComTimeRectTransform)).gameObject)).SetActive((((currentEnergy < _upperLimit) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComTimeOverRectTransform)).gameObject)).SetActive((((((currentEnergy < _upperLimit) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((TMP_Text)(((LobbyPanelBase)(this)).u_ComW_LabelTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (currentEnergy), (_upperLimit)));
		}

		private unsafe void UpdateNextPhysicalTime()
		{
			int num = 0;
			long num2 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					_cycleSeconds = EnergyRecoverTimeUtil.GetRecoverCycleSeconds();
					if (_energyNum >= _upperLimit)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					num = ((_energyNum >= _upperLimit) ? 1 : 2);
					break;
				case 4:
				{
					long num4 = ((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(_playerComp)).PlayerPhysicalInfo)).Physical;
					long num5 = ((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(_playerComp)).PlayerPhysicalInfo)).LastPhysicalTime;
					long num6 = ServerTimeUtil.GetCurrentUnixSeconds();
					long energyNum = _energyNum;
					EnergyRecoverTimeUtil.CalcRecoverRemain((num4), (num5), (num6), (_cycleSeconds), (_upperLimit), out _energyNum, out num2, out num3);
					((LobbyPanel)(this)).CheckEnergyNum((_energyNum));
					if (_energyNum != energyNum)
					{
						CommissionGuideUtil.RefreshCommissionUnlockRedDot();
					}
					num = 3;
					break;
				}
				case 1:
					((TMP_Text)(((LobbyPanelBase)(this)).u_ComNextTimelTextMeshProUGUI)).text = (string)(TimeSpan.FromSeconds(1124146265).ToString());
					((TMP_Text)(((LobbyPanelBase)(this)).u_ComAllTimelTextMeshProUGUI)).text = (string)(TimeSpan.FromSeconds(1124146265).ToString());
					return;
				case 2:
					((TMP_Text)(((LobbyPanelBase)(this)).u_ComNextTimelTextMeshProUGUI)).text = (string)(TimeSpan.FromSeconds(num2).ToString());
					((TMP_Text)(((LobbyPanelBase)(this)).u_ComAllTimelTextMeshProUGUI)).text = (string)(TimeSpan.FromSeconds(num3).ToString());
					return;
				}
			}
		}

		private void InitText()
		{
			((TMP_Text)(((LobbyPanelBase)(this)).u_ComSeasonTextTextMeshProUGUI)).text = (string)(Lang.GetText((300119), (((byte)(0))) != 0));
			((TMP_Text)(((LobbyPanelBase)(this)).u_ComTextTextMeshProUGUI)).text = (string)(Lang.GetText((300883), (((byte)(0))) != 0));
			((TMP_Text)(((LobbyPanelBase)(this)).u_ComMatchTextTextMeshProUGUI)).text = (string)(Lang.GetText((300120), (((byte)(0))) != 0));
			((TMP_Text)(((LobbyPanelBase)(this)).u_ComPushTxt01TextMeshProUGUI)).text = (string)(Lang.GetText((300121), (((byte)(0))) != 0));
			((TMP_Text)(((LobbyPanelBase)(this)).u_ComDormTxt01TextMeshProUGUI)).text = (string)(Lang.GetText((300123), (((byte)(0))) != 0));
			((TMP_Text)(((LobbyPanelBase)(this)).u_ComTimeOverTextMeshProUGUI)).text = (string)(Lang.GetText((300203), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
		}

		private void CheckMyidolRedDot()
		{
			((MyIdolComponent)(((Entity)(YIUIComponent.ClientScene)).MyIdolComp())).SetMyidolTicketRed();
			((MyIdolComponent)(((Entity)(YIUIComponent.ClientScene)).MyIdolComp())).SetWeekClearRed();
		}

		private void CheckFunIsUnlock()
		{
			FunctionUnlockComponent functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
			bool flag = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(26));
			bool flag2 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(8));
			bool flag3 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(12));
			bool flag4 = flag2 | flag3;
			((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComLockRectTransform_2)).gameObject)).SetActive(((((flag4 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComLockRectTransform_3)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((HeaderLobby)(((LobbyPanelBase)(this)).u_UIHeaderLobby)).RefreshMailEntry();
			((LobbyPanel)(this)).RefreshActivityEntry();
			((LobbyPanel)(this)).RefreshMyidolEntry();
			((LobbyPanel)(this)).RefreshPVPEntry();
		}

		private void RefreshPVPEntry()
		{
			int num = 1;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 2:
					gameObject2 = gameObject3;
					num3 = (_holdMatchLockForUnlock ? 1 : 0);
					goto IL_00b1;
				case 0:
					gameObject2 = gameObject3;
					num3 = 1;
					goto IL_00b1;
				case 3:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_00b1:
					num2 = num3;
					gameObject = gameObject2;
					num = 3;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComW_MatchBtnRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				GameObject gameObject4 = ((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComLockRectTransform)).gameObject;
				if (LobbyPanel.IsPVPUnlocked())
				{
					gameObject3 = gameObject4;
					num = 2;
				}
				else
				{
					gameObject3 = gameObject4;
					num = 0;
				}
			}
		}

		private static bool IsPVPUnlocked()
		{
			int num = 2;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					num = ((functionUnlockComponent != null) ? 4 : 3);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 1:
					obj = null;
					goto IL_008e;
				case 5:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_008e;
				case 4:
					{
						bool flag = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(16));
						bool flag2 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(21));
						bool flag3 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(ExprUtility.Multiply((-1705688535), (-2088206810))));
						return flag | flag2 | flag3;
					}
					IL_008e:
					obj2 = obj;
					num = 0;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 1;
				}
				else
				{
					scene = clientScene;
					num = 5;
				}
			}
		}

		private void RefreshMyidolEntry()
		{
			((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComBtn_PushRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComLockRectTransform_1)).gameObject)).SetActive(((((LobbyPanel.IsMyidolUnlocked() ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		private static bool IsMyidolUnlocked()
		{
			int num = 2;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					num = ((functionUnlockComponent != null) ? 5 : 0);
					continue;
				case 5:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(ExprUtility.Xor((1470916642), (1470916667))));
				case 1:
					obj = null;
					goto IL_0099;
				case 3:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0099;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0099:
					obj2 = obj;
					num = 4;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 1;
				}
				else
				{
					scene = clientScene;
					num = 3;
				}
			}
		}

		private void OnFunctionUnlockChanged(Evt_FunctionUnlockChanged evt)
		{
			((HeaderLobby)(((LobbyPanelBase)(this)).u_UIHeaderLobby)).RefreshMailEntry();
			((LobbyPanel)(this)).RefreshActivityEntry();
			((LobbyPanel)(this)).RefreshMyidolEntry();
			((LobbyPanel)(this)).RefreshPVPEntry();
			((LobbyPanel)(this)).ReapplyVisibleBanners();
			RedDotHelper.SyncAchievementRedDotSuppress();
			RedDotHelper.SyncFairPVPRedDotSuppress();
			LobbyCoachLv3TipRedDotHelper.Refresh((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple));
			((ETTask)(((LobbyPanel)(this)).RefreshLobbyForReturnGift())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshLobbyForReturnGift>d__113))]
		private unsafe ETTask RefreshLobbyForReturnGift()
		{
			<RefreshLobbyForReturnGift>d__113 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshActivityEntry()
		{
			((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComBtn_ActivityRectTransform)).gameObject)).SetActive(((LobbyPanel.IsActivityUnlocked() ? ((byte)1) : ((byte)0))) != 0);
		}

		private static bool IsActivityUnlocked()
		{
			int num = 1;
			FunctionUnlockComponent functionUnlockComponent = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(0x7FE0CA88 ^ 2145438343));
				case 0:
					obj2 = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_008d;
				case 2:
					obj2 = null;
					goto IL_008d;
				case 5:
					functionUnlockComponent = (FunctionUnlockComponent)obj;
					num = ((functionUnlockComponent != null) ? 4 : 3);
					continue;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_008d:
					obj = obj2;
					num = 5;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}

		public void SyncMatchLockHold(bool hold)
		{
			int num;
			if (!hold)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0022;
			IL_0022:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				_holdMatchLockForUnlock = hold;
				((LobbyPanel)(this)).CheckFunIsUnlock();
				return;
			}
			if (_holdMatchLockForUnlock)
			{
				return;
			}
			goto IL_0022;
		}

		public void HoldMatchLockForUnlock()
		{
						goto __obf_state_830_default;
			__obf_state_830_default:
				if (_holdMatchLockForUnlock)
				{
					goto __obf_state_830_1;
				}
				goto IL_001e;
			__obf_state_830_0:
				if (((GameObject)(((UnityEngine.Component)(((LobbyPanelBase)(this)).u_ComLockRectTransform)).gameObject)).activeSelf)
				{
					return;
				}
				goto IL_001e;
			__obf_state_830_1:
				if ((UnityEngine.Object)(((LobbyPanelBase)(this)).u_ComLockRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_830_0;
				}
				goto IL_001e;
			__obf_state_830_3:
				{
					((LobbyPanel)(this)).SyncMatchLockHold((((byte)(1))) != 0);
					return;
				}
			IL_001e:
				goto __obf_state_830_3;


		}

		[AsyncStateMachine(typeof(<PlayMatchLockUnlockAsync>d__118))]
		public unsafe ETTask PlayMatchLockUnlockAsync()
		{
			<PlayMatchLockUnlockAsync>d__118 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void CheckSupplyStartCountDown()
		{
			int num = 1;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((CountDownMgr)(countDownMgr)).Add(ref _checkCountDonwGuid, (1124146265), (-690150853), (CountDownMgr.TimerCallback)((CountDownMgr.TimerCallback)((double residueTime, double elapseTime, double totalTime) =>
					{
						((LobbyPanel)(this)).SupplyCountDown();
					})), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr2 == null)
				{
					countDownMgr = countDownMgr2;
					num = 2;
				}
				else
				{
					countDownMgr = countDownMgr2;
					num = 0;
				}
			}
		}

		private unsafe void SupplyCountDown()
		{
			int num = 4;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple)).SetExtra((ERedDot)(29), (string)(Lang.GetText((400479), (((byte)(0))) != 0)));
					goto IL_00ce;
				case 1:
				{
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_checkCountDonwGuid));
					_checkCountDonwGuid = ExprUtility.Multiply((-1691519837), (0));
					((LobbyPanel)(this)).StopSupplyCountDown();
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 0;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 5;
					}
					break;
				}
				case 3:
					num = (((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).SetSupplyRedDot() ? 6 : 7);
					break;
				default:
					LobbyPanel.SyncCoachBubbleSuppress();
					((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).IsShowPrivilegeRedDot();
					if (RedDotHelper.GetCount((29), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_00ce;
				case 6:
					if (RedDotHelper.GetCount((0x23965891 ^ 597055631), (((byte)(0))) != 0) <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					break;
				case 7:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_checkCountDonwGuid));
					_checkCountDonwGuid = 0;
					return;
				case 5:
					{
						((CountDownMgr)(countDownMgr)).Add(ref _supplyCountDownGuid, (1124146265), (-690150853), (CountDownMgr.TimerCallback)((CountDownMgr.TimerCallback)((double residueTime, double elapseTime, double totalTime) =>
						{
							((LobbyPanel)(this)).UpdateSupplyDisplay();
						})), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00ce:
					num = 3;
					break;
				}
			}
		}

		private void StopSupplyCountDown()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_supplyCountDownGuid != 0)
					{
						break;
					}
					return;
				case 0:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_supplyCountDownGuid));
					_supplyCountDownGuid = 0;
					return;
				}
				num = 0;
			}
		}

		private void UpdateSupplyDisplay()
		{
			int num = 4;
			long num3 = default;
			CoachComponent coachComponent = default;
			long num4 = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple)).SetExtra((ERedDot)(0x23965891 ^ 597055631), (string)(ZString.Format((string)("{0}"), (string)("补给派送已送达"))));
					((LobbyPanel)(this)).StopSupplyCountDown();
					return;
				case 3:
					num3 = ((CoachComponent)(coachComponent)).GetLastSupplyTime();
					if (num3 <= 0)
					{
						return;
					}
					num = 8;
					break;
				case 6:
					num4 = (long)((ServerTimeClock)(((ZoneSession)(((Entity)(YIUIComponent.ClientScene)).GetComponent<ZoneSession>())).ServerTimeClock)).GetServerTime();
					num = ((num4 <= ExprUtility.Multiply((-1691519837), (0))) ? 5 : 3);
					break;
				case 2:
				{
					int num5 = (int)(ExprUtility.Rem((num2), (ExprUtility.Multiply((328887379), (87652272)))) / 60);
					int num6 = (int)ExprUtility.Rem((num2), (60));
					((VGameRedDotBindMultiple)(((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple)).SetExtra((ERedDot)(0x23965891 ^ 597055631), (string)(ZString.Format((string)("补给即将抵达{0:D2}:{1:D2}"), (num5), (num6))));
					return;
				}
				default:
					LobbyPanel.SyncCoachBubbleSuppress();
					coachComponent = ((Entity)(YIUIComponent.ClientScene)).CoachComp();
					num = ((coachComponent != null) ? 6 : 7);
					break;
				case 0:
					if (num2 <= 60)
					{
						num = 2;
						break;
					}
					return;
				case 5:
					((LobbyPanel)(this)).StopSupplyCountDown();
					return;
				case 8:
					num2 = ExprUtility.Add((num3), (coachComponent.SupplyDeliverTime)) - num4;
					num = ((num2 > 0) ? 0 : 1);
					break;
				case 7:
					((LobbyPanel)(this)).StopSupplyCountDown();
					return;
				}
			}
		}
	}
}
