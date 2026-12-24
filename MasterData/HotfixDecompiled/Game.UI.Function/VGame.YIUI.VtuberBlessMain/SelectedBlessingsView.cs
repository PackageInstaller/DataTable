namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class SelectedBlessingsView : SelectedBlessingsViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestSelectedBlessListAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SelectedBlessingsView <>4__this;

			public cfg.ip_character.IPCharacterEnum characterIp;

			private cfg.ip_character.IPCharacterEnum <requestCharacterIp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectedBlessingsView selectedBlessingsView = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_008b;
					}
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						default:
							selectedBlessingsView.latestCharacterIp = characterIp;
							if (!selectedBlessingsView.requestingBlessList)
							{
								goto IL_0069;
							}
							goto end_IL_0034;
						case 0:
							selectedBlessingsView.requestingBlessList = (byte)(1) != 0;
							break;
						}
						goto IL_008b;
						IL_0069:
						num2 = 0;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_008b:
					try
					{
						if (num == 0)
						{
							num2 = 16;
							goto IL_0097;
						}
						goto IL_02f0;
						IL_0097:
						ZoneActRunCmdResp zoneActRunCmdResp = default;
						ActivityCenterComponent activityCenterComponent = default;
						int num3 = default;
						ETTask<ZoneActRunCmdResp> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								if (((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act3Output != null)
								{
									num2 = 11;
									continue;
								}
								goto IL_031b;
							case 0:
								if (((ZoneActVtuberBlessIpID)(((ZoneAct3Output)(((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act3Output)).BlessCenterInfo)).BlessList != null)
								{
									num2 = 15;
									continue;
								}
								goto IL_031b;
							case 9:
								activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
								num3 = FestivalBlessContentHelper.GetBlessActId();
								if (activityCenterComponent != null)
								{
									num2 = 10;
									continue;
								}
								goto IL_02e4;
							default:
								<requestCharacterIp>5__2 = selectedBlessingsView.latestCharacterIp;
								zoneActRunCmdResp = null;
								if (<requestCharacterIp>5__2 != cfg.ip_character.IPCharacterEnum.None)
								{
									num2 = 9;
									continue;
								}
								goto IL_02e4;
							case 16:
								eTTask = (ETTask<ZoneActRunCmdResp>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03e2;
							case 4:
								((SelectedBlessingsView)(selectedBlessingsView)).RefreshData();
								goto end_IL_0097;
							case 10:
								if (num3 > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 8;
									continue;
								}
								goto IL_02e4;
							case 11:
								if (((ZoneAct3Output)(((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act3Output)).BlessCenterInfo != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_031b;
							case 7:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								if (<requestCharacterIp>5__2 == selectedBlessingsView.latestCharacterIp)
								{
									num2 = 5;
									continue;
								}
								break;
							case 14:
								if (((GameObject)(selectedBlessingsView.OwnerGameObject)).activeInHierarchy)
								{
									num2 = 6;
									continue;
								}
								goto end_IL_0097;
							case 5:
								selectedBlessingsView.blessList.Clear();
								if (zoneActRunCmdResp != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_031b;
							case 2:
								if (((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_031b;
							case 8:
								eTTask = ((ETTask<ZoneActRunCmdResp>)(((ActivityCenterComponent)(activityCenterComponent)).RequestBlessCenter((num3), ((int)<requestCharacterIp>5__2)))).GetAwaiter();
								if (!((ETTask<ZoneActRunCmdResp>)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_03e2;
							case 12:
								zoneActRunCmdResp = ((ETTask<ZoneActRunCmdResp>)(eTTask)).GetResult();
								goto IL_02e4;
							case 13:
								if (!((GameObject)(selectedBlessingsView.OwnerGameObject)).activeInHierarchy)
								{
									goto end_IL_0097;
								}
								num2 = 1;
								continue;
							case 15:
								{
									selectedBlessingsView.blessList.AddRange(((ZoneActVtuberBlessIpID)(((ZoneAct3Output)(((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act3Output)).BlessCenterInfo)).BlessList);
									goto IL_031b;
								}
								IL_03e2:
								num2 = 12;
								continue;
								IL_031b:
								num2 = 4;
								continue;
								IL_02e4:
								num2 = 13;
								continue;
							}
							goto IL_02f0;
							continue;
							end_IL_0097:
							break;
						}
						goto end_IL_008b;
						IL_02f0:
						num2 = 14;
						goto IL_0097;
						end_IL_008b:;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_0408;
								}
								break;
							case 1:
								selectedBlessingsView.requestingBlessList = (byte)(0) != 0;
								break;
							}
							break;
							IL_0408:
							num2 = 1;
						}
					}
					end_IL_002b:;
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

		private YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_SelectedBlessing> blessScroll;

		private readonly List<ZoneActVtuberBlessItem> blessList = new List<ZoneActVtuberBlessItem>();

		private bool requestingBlessList;

		private cfg.ip_character.IPCharacterEnum latestCharacterIp;

		protected override void Initialize()
		{
			blessScroll = new YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_SelectedBlessing>(((SelectedBlessingsViewBase)(this)).u_ComScroll_TopRankLoopVerticalScrollRect, RenderBlessItem);
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessRefreshSelectedData>)(new Action<Evt_UI_VtuberBlessRefreshSelectedData>(OnRefreshRole)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessRefreshSelectedData>)(new Action<Evt_UI_VtuberBlessRefreshSelectedData>(OnRefreshRole)));
			FestivalBlessContentHelper.ClearExpanded();
			FestivalBlessContentHelper.HideListContentRoot((YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_SelectedBlessing>)(blessScroll));
		}

		private void OnRefreshRole(Evt_UI_VtuberBlessRefreshSelectedData evt)
		{
			((ETTask)(((SelectedBlessingsView)(this)).RequestSelectedBlessListAsync((cfg.ip_character.IPCharacterEnum)((int)evt.CharacterIp)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RequestSelectedBlessListAsync>d__8))]
		private unsafe ETTask RequestSelectedBlessListAsync(cfg.ip_character.IPCharacterEnum characterIp)
		{
			<RequestSelectedBlessListAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.characterIp = characterIp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshData()
		{
			FestivalBlessContentHelper.ClearExpanded();
			FestivalBlessContentHelper.ShowListContentRoot((YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_SelectedBlessing>)(blessScroll));
			((YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_SelectedBlessing>)(blessScroll)).SetDataRefresh((IList<ZoneActVtuberBlessItem>)(blessList));
			((ETTask)(((YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_SelectedBlessing>)(blessScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
		}

		private void RenderBlessItem(int index, ZoneActVtuberBlessItem data, Item_Festival_SelectedBlessing item, bool select)
		{
			((Item_Festival_SelectedBlessing)(item)).SetData((ZoneActVtuberBlessItem)(data), (index), (VerticalLayoutGroup)(((SelectedBlessingsViewBase)(this)).u_ComContentVerticalLayoutGroup));
		}
	}
}
