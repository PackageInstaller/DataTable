namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class DailyBlessingsView : DailyBlessingsViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestDailyBlessListAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public cfg.ip_character.IPCharacterEnum characterIp;

			public DailyBlessingsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DailyBlessingsView dailyBlessingsView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 9);
					ZoneActRunCmdResp zoneActRunCmdResp = default;
					ETTask<ZoneActRunCmdResp> eTTask = default;
					ActivityCenterComponent activityCenterComponent = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							dailyBlessingsView.blessList.AddRange(((ZoneAct3ChangePageInfo)(((ZoneAct3Output)(((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act3Output)).ChangePageInfo)).BlessList);
							goto IL_02bf;
						case 1:
							zoneActRunCmdResp = ((ETTask<ZoneActRunCmdResp>)(eTTask)).GetResult();
							goto IL_0151;
						case 9:
							eTTask = (ETTask<ZoneActRunCmdResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028f;
						case 4:
							if (((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act3Output != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_02bf;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (((ZoneAct3ChangePageInfo)(((ZoneAct3Output)(((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act3Output)).ChangePageInfo)).BlessList != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_02bf;
						case 14:
							if (dailyBlessingsView.blessList.Count == 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_02a7;
						case 13:
							eTTask = ((ETTask<ZoneActRunCmdResp>)(((ActivityCenterComponent)(activityCenterComponent)).RequestBlessChangePage((num3), ((int)characterIp)))).GetAwaiter();
							if (!((ETTask<ZoneActRunCmdResp>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_028f;
						default:
							zoneActRunCmdResp = null;
							if (characterIp != cfg.ip_character.IPCharacterEnum.None)
							{
								num2 = 0;
								continue;
							}
							goto IL_0151;
						case 12:
							if (num3 > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 13;
								continue;
							}
							goto IL_0151;
						case 0:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							num3 = FestivalBlessContentHelper.GetBlessActId();
							if (activityCenterComponent != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_0151;
						case 11:
							Log.LogError((string)("[VtuberBless] 每日祝福下发个数为0, characterIp={0}"), ((int)characterIp));
							goto IL_02a7;
						case 5:
							if (((ZoneAct3Output)(((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act3Output)).ChangePageInfo != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_02bf;
						case 7:
							if (((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_02bf;
						case 15:
							dailyBlessingsView.blessList.Clear();
							if (zoneActRunCmdResp != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_02bf;
						case 2:
							{
								((DailyBlessingsView)(dailyBlessingsView)).RefreshData();
								break;
							}
							IL_02a7:
							num2 = 2;
							continue;
							IL_028f:
							num2 = 1;
							continue;
							IL_0151:
							num2 = 15;
							continue;
							IL_02bf:
							if (zoneActRunCmdResp != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_02a7;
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

		private YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_DailyBlessing> blessScroll;

		private readonly List<ZoneActVtuberBlessItem> blessList = new List<ZoneActVtuberBlessItem>();

		protected override void Initialize()
		{
			blessScroll = new YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_DailyBlessing>(((DailyBlessingsViewBase)(this)).u_ComScroll_DailyRankLoopVerticalScrollRect, RenderBlessItem);
			((Item_EmptyState)(((DailyBlessingsViewBase)(this)).u_UIItem_EmptyState)).SetEmptyText((string)(Lang.GetText((1500044), (((byte)(0))) != 0)));
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessRefreshDailyData>)(new Action<Evt_UI_VtuberBlessRefreshDailyData>(OnRefreshRole)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessRefreshDailyData>)(new Action<Evt_UI_VtuberBlessRefreshDailyData>(OnRefreshRole)));
			FestivalBlessContentHelper.ClearExpanded();
			FestivalBlessContentHelper.HideListContentRoot((YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_DailyBlessing>)(blessScroll));
		}

		private void OnRefreshRole(Evt_UI_VtuberBlessRefreshDailyData evt)
		{
			((ETTask)(((DailyBlessingsView)(this)).RequestDailyBlessListAsync((cfg.ip_character.IPCharacterEnum)((int)evt.CharacterIp)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RequestDailyBlessListAsync>d__6))]
		private unsafe ETTask RequestDailyBlessListAsync(cfg.ip_character.IPCharacterEnum characterIp)
		{
			<RequestDailyBlessListAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.characterIp = characterIp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ShowExternalTestList(List<ZoneActVtuberBlessItem> items)
		{
						goto __obf_state_146_default;
			__obf_state_146_1:
				blessList.AddRange(items);
				goto IL_001a;
			__obf_state_146_default:
				blessList.Clear();
				if (items != null)
				{
					goto __obf_state_146_1;
				}
				goto IL_001a;
			__obf_state_146_0:
				{
					((DailyBlessingsView)(this)).RefreshData();
					return;
				}
			IL_001a:
				goto __obf_state_146_0;


		}

		private void RefreshData()
		{
			FestivalBlessContentHelper.ClearExpanded();
			FestivalBlessContentHelper.ShowListContentRoot((YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_DailyBlessing>)(blessScroll));
			((YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_DailyBlessing>)(blessScroll)).SetDataRefresh((IList<ZoneActVtuberBlessItem>)(blessList));
			((GameObject)(((UnityEngine.Component)(((DailyBlessingsViewBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive((((((blessList.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((ETTask)(((YIUILoopScroll<ZoneActVtuberBlessItem, Item_Festival_DailyBlessing>)(blessScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
		}

		private void RenderBlessItem(int index, ZoneActVtuberBlessItem data, Item_Festival_DailyBlessing item, bool select)
		{
			((Item_Festival_DailyBlessing)(item)).SetData((ZoneActVtuberBlessItem)(data), (index), (VerticalLayoutGroup)(((DailyBlessingsViewBase)(this)).u_ComContentVerticalLayoutGroup));
		}
	}
}
