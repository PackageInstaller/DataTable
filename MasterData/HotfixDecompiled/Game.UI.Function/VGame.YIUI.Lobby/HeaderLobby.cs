namespace VGame.YIUI.Lobby
{
	public sealed class HeaderLobby : HeaderLobbyBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseAnim>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public HeaderLobby <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				HeaderLobby headerLobby = <>4__this;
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
							goto IL_00d1;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((HeaderLobbyBase)(headerLobby)).u_ComHeaderLobbyViewAnimator)).PlayAndWaitAnimation((HideAnimHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00d1;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d1:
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
		private struct <OnEventMailClickAction>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public HeaderLobby <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				HeaderLobby headerLobby = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 7 : 1);
							Scene clientScene = default;
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((HeaderLobby)(headerLobby)).RefreshMailEntry();
									break;
								case 4:
								{
									Scene scene = clientScene;
									int num5 = 13;
									TraceRt.ViewEnter((529647050));
									ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(scene), (ESystemDomainType)(num5), (string)(""), (default));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask2)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_0200;
								}
								case 5:
								{
									Log.Error((string)("客户端场景为null"));
									int num3 = 0;
									int num4 = 0;
									TraceRt.ViewEnter((0x271DD3B0 ^ 1000015975));
									UIHelper.ShowTips((string)("邮件系统暂未就绪"), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									break;
								}
								case 2:
									clientScene = YIUIComponent.ClientScene;
									num2 = ((clientScene != null) ? 4 : 5);
									continue;
								default:
									Log.Info((string)("点击邮件按钮"));
									num2 = (HeaderLobby.IsMailUnlocked() ? 2 : 0);
									continue;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0200;
								case 6:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0200:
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
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("打开邮件面板异常: {0}"), (Exception)(ex2))));
								int num6 = ExprUtility.Multiply((-1691519837), (0));
								int num7 = 0;
								TraceRt.ViewEnter((141427777));
								UIHelper.ShowTips((string)("邮件打开失败"), (TipsMode)(num6), (num7));
								TraceRt.ViewExit();
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <OnOpenAnim>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public HeaderLobby <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				HeaderLobby headerLobby = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((HeaderLobbyBase)(headerLobby)).u_ComHeaderLobbyViewAnimator)).PlayAndWaitAnimation((ShowAnimHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_013d;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013d;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_013d:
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

		private static readonly int ShowAnimHash = Animator.StringToHash((string)("HeaderLobbyView"));

		private static readonly int HideAnimHash = Animator.StringToHash((string)("HeaderLobbyView_Hide"));

		private static string ItemResourcePath = "VGameUI/Common/Prefabs/Item/Item_Resource.prefab";

		private List<int> _itemIdList;

		protected override void Initialize()
		{
			_itemIdList = new List<int>();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MyIdolWearMedal>)(new Action<Evt_MyIdolWearMedal>(RefreshWearMedal)), (((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<OnOpenAnim>d__5))]
		public unsafe ETTask OnOpenAnim()
		{
			<OnOpenAnim>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseAnim>d__6))]
		public unsafe ETTask OnCloseAnim()
		{
			<OnCloseAnim>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MyIdolWearMedal>)(new Action<Evt_MyIdolWearMedal>(RefreshWearMedal)));
		}

		public void OnUpdateLobbyView(HeaderLobbyViewData p1)
		{
			((HeaderLobby)(this)).Update((HeaderLobbyViewData)(p1));
		}

		[AsyncStateMachine(typeof(<OnEventMailClickAction>d__9))]
		protected unsafe override ETTask OnEventMailClickAction()
		{
			<OnEventMailClickAction>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventSettingClickAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<SettingsPanel, ESettingsPanelViewEnum>((ESettingsPanelViewEnum)(ExprUtility.Xor((-2097817526), (-2097817525))), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventMoreClickAction()
		{
			int num = 0;
			int num2 = 0;
			TraceRt.ViewEnter((314501538));
			UIHelper.ShowTips((string)("更多"), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		protected override void OnEventAnnounceClickAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("AnnouncementMainPanel"), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventU_FriendClickAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("SocialContactPanel"), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventFansMedalClickAction()
		{
						goto __obf_state_822_default;
			__obf_state_822_2:
				if (!HeaderLobby.IsMyidolUnlocked())
				{
					return;
				}
				goto __obf_state_822_0;
			__obf_state_822_default:
				if (!((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).PlayerComp())).IsStreamerAccount())
				{
					goto __obf_state_822_2;
				}
				return;
			__obf_state_822_0:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MyIdolMedalPanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				return;


		}

		private void Update(HeaderLobbyViewData data)
		{
			((HeaderLobby)(this)).RefreshFun();
			((HeaderLobby)(this)).PlayerInfo((data.MyId), (string)(data.Name), (data.Level));
			((HeaderLobby)(this)).CurrencyInfo((List<ResourceData>)(data.ResourceDataList));
			((HeaderLobby)(this)).RefreshMailEntry();
		}

		private void RefreshFun()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((HeaderLobbyBase)(this)).u_ComImg_NoneFunRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((HeaderLobbyBase)(this)).u_ComImg_NoneFunRectTransform)).gameObject)).SetActive(((HeaderLobby.IsMyidolUnlocked() ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private static bool IsMyidolUnlocked()
		{
			int num = 2;
			Scene scene = default;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_008d;
				case 0:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(25));
				case 4:
					obj2 = null;
					goto IL_008d;
				case 3:
					functionUnlockComponent = (FunctionUnlockComponent)obj;
					num = ((functionUnlockComponent == null) ? 5 : 0);
					continue;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_008d:
					obj = obj2;
					num = 3;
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
					num = 1;
				}
			}
		}

		public void RefreshMailEntry()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((HeaderLobbyBase)(this)).u_ComW_ContactBtnRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((HeaderLobbyBase)(this)).u_ComW_ContactBtnRectTransform)).gameObject)).SetActive(((HeaderLobby.IsMailUnlocked() ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private static bool IsMailUnlocked()
		{
			int num = 0;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					num = ((functionUnlockComponent != null) ? 5 : 2);
					continue;
				case 4:
					obj = null;
					goto IL_0099;
				case 5:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(ExprUtility.Add((-201418147), (201418157))));
				case 3:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0099;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0099:
					obj2 = obj;
					num = 1;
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
					num = 3;
				}
			}
		}

		private void PlayerInfo(long myId, string name, int level)
		{
			int num = 10;
			HeaderLobby headerLobby3 = default;
			List<FollowIdolData> list = default;
			int num2 = default;
			FollowIdolData followIdolData = default;
			HeaderLobby headerLobby = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				HeaderLobby headerLobby2;
				int num4;
				switch (num)
				{
				case 0:
					headerLobby2 = headerLobby3;
					num4 = 0;
					goto IL_032d;
				case 6:
					headerLobby2 = headerLobby3;
					num4 = 1;
					goto IL_032d;
				case 8:
					num = ((!list[num2].IsWearingMedal) ? 2 : 1);
					continue;
				case 1:
					followIdolData = list[num2];
					goto IL_0070;
				case 7:
					((GameObject)(((UnityEngine.Component)(((HeaderLobbyBase)(this)).u_ComImg_NoneFunRectTransform)).gameObject)).SetActive((((followIdolData == null) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((HeaderLobbyBase)(this)).u_ComImg_FunRectTransform)).gameObject)).SetActive((((followIdolData != null) ? ((byte)1) : ((byte)0))) != 0);
					if (followIdolData != null)
					{
						num = 4;
						continue;
					}
					return;
				case 9:
					((HeaderLobbyBase)(headerLobby)).ApplyStateState((HeaderLobbyBase.EState)(num3));
					num = (flag ? 3 : 11);
					continue;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0043;
				case 4:
				{
					CStreamerInfo cStreamerInfo2 = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)followIdolData.CharacterIP));
					((ETTask)(((Image)(((HeaderLobbyBase)(this)).u_ComImg_FunImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo2)).MedalIconSmall), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				case 5:
					if (num2 >= list.Count)
					{
						goto IL_0070;
					}
					num = 8;
					continue;
				case 3:
				{
					cfg.ip_character.IPCharacterEnum accountOwner = ((Entity)(YIUIComponent.ClientScene)).PlayerComp().AccountOwner;
					CStreamerInfo cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)accountOwner));
					((ETTask)(((Image)(((HeaderLobbyBase)(this)).u_ComImg_CharacterImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).StreamerIcon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
				case 11:
					{
						list = ((MyIdolComponent)(((Entity)(YIUIComponent.ClientScene)).MyIdolComp())).GetFollowIdols();
						followIdolData = null;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0043;
					}
					IL_0070:
					num = 7;
					continue;
					IL_0043:
					num = 5;
					continue;
					IL_032d:
					num3 = num4;
					headerLobby = headerLobby2;
					num = 9;
					continue;
				}
				((TMP_Text)(((HeaderLobbyBase)(this)).u_ComW_PlayerNameTextMeshProUGUI)).text = (string)(name);
				((TMP_Text)(((HeaderLobbyBase)(this)).u_ComW_LevelTextMeshProUGUI)).text = (string)(level.ToString());
				((TMP_Text)(((HeaderLobbyBase)(this)).u_ComW_PlayerIDTextMeshProUGUI)).text = (string)(ZString.Concat((string)("ID:"), (myId)));
				flag = ((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).PlayerComp())).IsStreamerAccount();
				if (!flag)
				{
					headerLobby3 = this;
					num = 0;
				}
				else
				{
					headerLobby3 = this;
					num = 6;
				}
			}
		}

		private void CurrencyInfo(List<ResourceData> resourceDataList)
		{
		}

		private T CreateItem<T>(Transform parent, string assPath) where T : UIBase, IUIBasePoolable
		{
			T val = UIBasePoolManager<T>.GetUIBasePool(assPath, parent, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 1, 100).Get();
			((Transform)(val.OwnerRectTransform)).SetParent((Transform)(parent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			return val;
		}

		private void RefreshWearMedal(Evt_MyIdolWearMedal evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CStreamerInfo cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)evt.CharacterIP));
					((ETTask)(((Image)(((HeaderLobbyBase)(this)).u_ComImg_FunImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).MedalIconSmall), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				}
				((GameObject)(((UnityEngine.Component)(((HeaderLobbyBase)(this)).u_ComImg_NoneFunRectTransform)).gameObject)).SetActive(((((evt.WearMedal ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((HeaderLobbyBase)(this)).u_ComImg_FunRectTransform)).gameObject)).SetActive(((evt.WearMedal ? ((byte)1) : ((byte)0))) != 0);
				if (evt.WearMedal)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
