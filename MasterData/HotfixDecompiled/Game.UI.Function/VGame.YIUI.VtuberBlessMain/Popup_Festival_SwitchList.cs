namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class Popup_Festival_SwitchList : Popup_Festival_SwitchListBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideThenCloseAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Popup_Festival_SwitchList <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_Festival_SwitchList popup_Festival_SwitchList = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					System.Action action = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008e;
						case 5:
							action();
							break;
						default:
							eTTask = ((ETTask)(((UIBase)(popup_Festival_SwitchList)).PlayAnimation((string)("UI_Popup_Festival_SwitchList_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008e;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								System.Action closeSwitchPopup = popup_Festival_SwitchList.closeSwitchPopup;
								if (closeSwitchPopup == null)
								{
									action = closeSwitchPopup;
									num2 = 1;
								}
								else
								{
									action = closeSwitchPopup;
									num2 = 5;
								}
								continue;
							}
							IL_008e:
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

		private YIUILoopScroll<int, Item_Festival_RoleList_Cell> roleScroll;

		private readonly List<int> roleIpList = new List<int>();

		private System.Action closeSwitchPopup;

		private Item_Festival_RoleList_Cell selectedRoleCell;

		private int confirmedRoleIndex = -1;

		protected override void Initialize()
		{
			roleScroll = new YIUILoopScroll<int, Item_Festival_RoleList_Cell>(((Popup_Festival_SwitchListBase)(this)).u_ComScroll_RoleListLoopVerticalScrollRect, RenderRoleItem);
			((TMP_Text)(((Popup_Festival_SwitchListBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((1500047), (((byte)(0))) != 0));
			((Btn_Common_Small)(((Popup_Festival_SwitchListBase)(this)).u_UIBtn_Confirm)).SetBtnAction((UnityAction)(new UnityAction(OnClickConfirm)));
			((Btn_Common_Small)(((Popup_Festival_SwitchListBase)(this)).u_UIBtn_Cancel)).SetBtnAction((UnityAction)(new UnityAction(OnClickCancel)));
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessSelectRole>)(new Action<Evt_UI_VtuberBlessSelectRole>(OnSelectRole)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Popup_Festival_SwitchList)(this)).RefreshRoleList();
			((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_Popup_Festival_SwitchList_Show"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (0), (1913848805)))).Coroutine();
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessSelectRole>)(new Action<Evt_UI_VtuberBlessSelectRole>(OnSelectRole)));
			selectedRoleCell = null;
		}

		private void OnSelectRole(Evt_UI_VtuberBlessSelectRole evt)
		{
			selectedRoleCell = evt.RoleCell;
		}

		public void SetCloseSwitchPopup(System.Action action)
		{
			closeSwitchPopup = action;
		}

		private void OnClickConfirm()
		{
						goto __obf_state_162_default;
			__obf_state_162_default:
				if (selectedRoleCell != null)
				{
					goto __obf_state_162_1;
				}
				goto IL_0030;
			__obf_state_162_1:
				if (confirmedRoleIndex != ((Item_Festival_RoleList_Cell)(selectedRoleCell)).DataIndex)
				{
					goto __obf_state_162_3;
				}
				goto IL_0030;
			__obf_state_162_3:
				confirmedRoleIndex = ((Item_Festival_RoleList_Cell)(selectedRoleCell)).DataIndex;
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_UI_VtuberBlessConfirmSwitchRole
				{
					CharacterIp = ((Item_Festival_RoleList_Cell)(selectedRoleCell)).CharacterIp
				}));
				goto IL_0030;
			__obf_state_162_0:
				{
					((ETTask)(((Popup_Festival_SwitchList)(this)).PlayHideThenCloseAsync())).Coroutine();
					return;
				}
			IL_0030:
				goto __obf_state_162_0;


		}

		private void OnClickCancel()
		{
			((ETTask)(((Popup_Festival_SwitchList)(this)).PlayHideThenCloseAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayHideThenCloseAsync>d__12))]
		private unsafe ETTask PlayHideThenCloseAsync()
		{
			<PlayHideThenCloseAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshRoleList()
		{
			int num = 10;
			int num4 = default;
			ZoneActVtuberBlessCenter zoneActVtuberBlessCenter = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num4 = ((RepeatedField<int>)(((ZoneActVtuberBlessCenter)(zoneActVtuberBlessCenter)).IpIdList))[(num3)];
					if (num4 > 0)
					{
						num = 0;
						break;
					}
					goto IL_00cc;
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c0;
				case 6:
					if (num3 >= ((RepeatedField<int>)(((ZoneActVtuberBlessCenter)(zoneActVtuberBlessCenter)).IpIdList)).Count)
					{
						goto IL_00a8;
					}
					num = 8;
					break;
				case 7:
					num3 += 1;
					goto IL_00c0;
				case 2:
					if (((ZoneActVtuberBlessCenter)(zoneActVtuberBlessCenter)).IpIdList != null)
					{
						num = 4;
						break;
					}
					goto IL_00a8;
				default:
				{
					roleIpList.Clear();
					ActivityCenterComponent activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					zoneActVtuberBlessCenter = ((Popup_Festival_SwitchList)(this)).GetBlessCenter((ActivityCenterComponent)(activityCenterComponent));
					if (zoneActVtuberBlessCenter != null)
					{
						num = 2;
						break;
					}
					goto IL_00a8;
				}
				case 0:
					roleIpList.Add(num4);
					goto IL_00cc;
				case 5:
					((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(roleScroll)).SetDataRefresh((IList<int>)(roleIpList), (num2));
					goto IL_00b4;
				case 1:
					Log.LogInfo((string)("[VtuberBless] SwitchList role count={0}"), (roleIpList.Count));
					((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(roleScroll)).ClearSelect((((byte)(1))) != 0);
					num2 = ((Popup_Festival_SwitchList)(this)).GetConfirmedRoleIndex();
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 3 : 5);
					break;
				case 3:
					((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(roleScroll)).SetDataRefresh((IList<int>)(roleIpList));
					goto IL_00b4;
				case 9:
					{
						((ETTask)(((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(roleScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
						return;
					}
					IL_00cc:
					num = 7;
					break;
					IL_00b4:
					num = 9;
					break;
					IL_00c0:
					num = 6;
					break;
					IL_00a8:
					num = 1;
					break;
				}
			}
		}

		private int GetConfirmedRoleIndex()
		{
						goto __obf_state_163_default;
			__obf_state_163_default:
				if (confirmedRoleIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_163_0;
				}
				goto IL_0048;
			__obf_state_163_0:
				if (confirmedRoleIndex < roleIpList.Count)
				{
					goto __obf_state_163_1;
				}
				goto IL_0048;
			__obf_state_163_1:
				{
					return confirmedRoleIndex;
				}
			IL_0048:
				return -1;


		}

		private ZoneActVtuberBlessCenter GetBlessCenter(ActivityCenterComponent center)
		{
			int num = ((center == null) ? 2 : 7);
			ActivityData activityData = default;
						goto __obf_state_164_default;
			__obf_state_164_5:
				if (activityData.Type == (EActShowType)3)
				{
					goto IL_0088;
				}
				goto IL_00f0;
			__obf_state_164_4:
				Log.LogInfo((string)("[VtuberBless] SwitchList bless detail missing"));
				return null;
			__obf_state_164_default:
				Log.LogInfo((string)("[VtuberBless] SwitchList ActivityCenterComponent=null"));
				return null;
			__obf_state_164_0:
				if (activityData.Detail != null)
				{
					goto __obf_state_164_1;
				}
				goto IL_00e5;
			__obf_state_164_1:
				if (((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail != null)
				{
					goto __obf_state_164_6;
				}
				goto IL_00e5;
			__obf_state_164_7:
				activityData = ((ActivityCenterComponent)(center)).GetActivity((center.SelectedActId));
				if (activityData != null)
				{
					goto __obf_state_164_5;
				}
				goto IL_00f0;
			__obf_state_164_3:
				activityData = ((Popup_Festival_SwitchList)(this)).FindBlessActivity((ActivityCenterComponent)(center));
				goto IL_0088;
			__obf_state_164_6:
				{
					return ((ZoneAct3Detail)(((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail)).BlessCenter;
				}
			IL_00f0:
				goto __obf_state_164_3;
			IL_0088:
				if (activityData != null)
				{
					goto __obf_state_164_0;
				}
				goto IL_00e5;
			IL_00e5:
				goto __obf_state_164_4;


		}

		private ActivityData FindBlessActivity(ActivityCenterComponent center)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, ActivityData>.Enumerator enumerator = center.ActivityMap.GetEnumerator();
				try
				{
					ActivityData value = default;
					while (true)
					{
						IL_0099:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								return value;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0032;
							default:
								value = enumerator.Current.Value;
								if (value != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (value.Type == (EActShowType)3)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_0099;
							continue;
							end_IL_0032:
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
				return null;
			}
			}
		}

		private void RenderRoleItem(int index, int ipId, Item_Festival_RoleList_Cell item, bool select)
		{
			((Item_Festival_RoleList_Cell)(item)).SetData((cfg.ip_character.IPCharacterEnum)(ipId), ((((Popup_Festival_SwitchList)(this)).IsRoleUnlocked((ipId)) ? ((byte)1) : ((byte)0))) != 0, (index), ((select ? ((byte)1) : ((byte)0))) != 0);
		}

		private bool IsRoleUnlocked(int ipId)
		{
			return FestivalBlessContentHelper.IsBlessRoleUnlocked((ipId));
		}
	}
}
