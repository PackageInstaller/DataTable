namespace VGame.YIUI.StoreUpgrade
{
	[PanelEvent]
	public sealed class StoreUpgradePanel : StoreUpgradePanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoreUpgradePanel <>4__this;

			private ReflectionCardShopComponent <shop>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoreUpgradePanel storeUpgradePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							DungeonComponent dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>();
							storeUpgradePanel._saveData = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
							<shop>5__2 = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
							eTTask = ((ETTask<bool>)(((ReflectionCardShopComponent)(<shop>5__2)).RequestReflectionCardShopInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						}
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								((StoreUpgradePanel)(storeUpgradePanel)).RefreshUpgradeTimes();
								((StoreUpgradePanelBase)(storeUpgradePanel)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(ExprUtility.Multiply((-1691519837), (0))));
								((StoreUpgradePanel)(storeUpgradePanel)).RefreshInsufficientLevel((((byte)(0))) != 0);
								((StoreUpgradePanel)(storeUpgradePanel)).RefreshUpgradeButton();
								((StoreUpgradePanel)(storeUpgradePanel)).RefreshTopText((<shop>5__2.Level));
								storeUpgradePanel._tabIndex = ExprUtility.Xor((-2097817526), (-2097817525));
								storeUpgradePanel._hasSelected = (byte)(0) != 0;
								storeUpgradePanel._cardSwitching = (byte)(0) != 0;
								storeUpgradePanel._switchingTab = (byte)(0) != 0;
								storeUpgradePanel._upgradedAny = (byte)(0) != 0;
								((YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>)(storeUpgradePanel._bagLoop)).ClearSelect((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((Tog_BattleTab)(((StoreUpgradePanelBase)(storeUpgradePanel)).u_UITog_BattleTab)).Init((1), (Action<int>)(new Action<int>(storeUpgradePanel.RefreshCardList)));
								flag = (byte)(1) != 0;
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
					<shop>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<shop>5__2 = null;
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
		private struct <PlayBlockedAsync>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoreUpgradePanel <>4__this;

			public List<ETTask> anims;

			private int <blockCode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoreUpgradePanel storeUpgradePanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						storeUpgradePanel._animLock += ExprUtility.Xor((-2097817526), (-2097817525));
						<blockCode>5__2 = ((PanelMgr)(storeUpgradePanel.m_PanelMgr)).BanLayerOptionForever();
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(anims)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_00c0;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00c0;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00c0:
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
									goto IL_0196;
								}
								break;
							case 0:
								((PanelMgr)(storeUpgradePanel.m_PanelMgr)).RecoverLayerOptionForever((<blockCode>5__2));
								storeUpgradePanel._animLock -= 1;
								break;
							}
							break;
							IL_0196:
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
		private struct <PlayConfirmAnimAsync>d__95 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoreUpgradePanel <>4__this;

			public bool reachMax;

			private int <blockCode>5__2;

			private int <leftFrame>5__3;

			private int <middleFrame>5__4;

			private int <rightFrame>5__5;

			private ETTask <panelTask>5__6;

			private ETTask <tipsTask>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoreUpgradePanel storeUpgradePanel = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)3)
							{
								goto IL_0056;
							}
							break;
						case 1:
							storeUpgradePanel._animLock += ExprUtility.Xor((-2097817526), (-2097817525));
							<blockCode>5__2 = ((PanelMgr)(storeUpgradePanel.m_PanelMgr)).BanLayerOptionForever();
							break;
						}
						break;
						IL_0056:
						num2 = 1;
					}
					try
					{
						num2 = num switch
						{
							1 => 32, 
							0 => 19, 
							3 => 26, 
							2 => 7, 
							_ => 9, 
						};
						ETTask eTTask = default;
						ref <PlayConfirmAnimAsync>d__95 reference5 = default;
						Tips_BattleFeature tips_BattleFeature5 = default;
						object obj3 = default;
						int num4 = default;
						ref <PlayConfirmAnimAsync>d__95 reference2 = default;
						Tips_BattleFeature tips_BattleFeature2 = default;
						ref <PlayConfirmAnimAsync>d__95 reference11 = default;
						int num7 = default;
						ref <PlayConfirmAnimAsync>d__95 reference13 = default;
						ref <PlayConfirmAnimAsync>d__95 reference9 = default;
						ref <PlayConfirmAnimAsync>d__95 reference7 = default;
						StoreUpgradePanel storeUpgradePanel3 = default;
						ref <PlayConfirmAnimAsync>d__95 reference15 = default;
						Tips_BattleFeature tips_BattleFeature7 = default;
						object obj5 = default;
						int num9 = default;
						int num10 = default;
						ref <PlayConfirmAnimAsync>d__95 reference12 = default;
						StoreUpgradePanel storeUpgradePanel4 = default;
						object obj4 = default;
						ref <PlayConfirmAnimAsync>d__95 reference10 = default;
						int num6 = default;
						ref <PlayConfirmAnimAsync>d__95 reference4 = default;
						Tips_BattleFeature tips_BattleFeature4 = default;
						object obj2 = default;
						while (true)
						{
							ref <PlayConfirmAnimAsync>d__95 reference16;
							Tips_BattleFeature tips_BattleFeature8;
							object obj6;
							int num11;
							int num12;
							ref <PlayConfirmAnimAsync>d__95 reference;
							Tips_BattleFeature tips_BattleFeature;
							string text;
							ref <PlayConfirmAnimAsync>d__95 reference8;
							int num5;
							ref <PlayConfirmAnimAsync>d__95 reference14;
							int num8;
							ref <PlayConfirmAnimAsync>d__95 reference6;
							StoreUpgradePanel storeUpgradePanel2;
							string text2;
							switch (num2)
							{
							case 16:
								((ETTask)(eTTask)).GetResult();
								if (storeUpgradePanel._hasSelected)
								{
									num2 = 8;
									continue;
								}
								goto IL_03b5;
							case 33:
								reference16 = ref reference5;
								tips_BattleFeature8 = tips_BattleFeature5;
								obj6 = obj3;
								num11 = num4;
								num12 = 14;
								goto IL_07a2;
							case 4:
								reference = ref reference2;
								tips_BattleFeature = tips_BattleFeature2;
								text = "UI_Tips_BattleFeature_UpgradeEffect_Upgrade_Confirm_MaxLevel";
								goto IL_0768;
							case 12:
								reference11.<middleFrame>5__4 = num7;
								if (!reachMax)
								{
									reference13 = ref this;
									num2 = 17;
								}
								else
								{
									reference13 = ref this;
									num2 = 27;
								}
								continue;
							case 29:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0407;
							case 24:
								reference8 = ref reference9;
								num5 = 20;
								goto IL_06da;
							case 14:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 19:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0413;
							case 15:
								((ETTask)(eTTask)).GetResult();
								if (storeUpgradePanel._hasSelected)
								{
									num2 = 25;
									continue;
								}
								goto IL_017a;
							case 17:
								reference14 = ref reference13;
								num8 = 26;
								goto IL_0706;
							case 13:
								((ETTask)(eTTask)).GetResult();
								if (storeUpgradePanel._hasSelected)
								{
									num2 = 1;
									continue;
								}
								goto IL_0698;
							case 6:
								eTTask = ((ETTask)(StoreUpgradePanel.WaitAnimFrames((<rightFrame>5__5 - <middleFrame>5__4)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 14;
									continue;
								}
								goto IL_0407;
							case 32:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03a9;
							case 5:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 26:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0363;
							case 0:
								reference16 = ref reference5;
								tips_BattleFeature8 = tips_BattleFeature5;
								obj6 = obj3;
								num11 = num4;
								num12 = 0x23965891 ^ 597055631;
								goto IL_07a2;
							case 2:
								reference6 = ref reference7;
								storeUpgradePanel2 = storeUpgradePanel3;
								text2 = "Confirm";
								goto IL_0736;
							case 30:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								((StoreUpgradePanel)(storeUpgradePanel)).ApplyMiddleFlashLevel();
								goto IL_0698;
							case 25:
								((StoreUpgradePanel)(storeUpgradePanel)).ApplyRightFlashLevel();
								goto IL_017a;
							case 31:
								reference15.<tipsTask>5__7 = ((UIBase)(tips_BattleFeature7)).PlayAnimation((string)(obj5), (((byte)num9)) != 0, (num10), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (1913848805));
								eTTask = ((ETTask)(StoreUpgradePanel.WaitAnimFrames((<leftFrame>5__3)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0413;
							case 11:
								reference8 = ref reference9;
								num5 = 0x7FE0CA88 ^ 2145438343;
								goto IL_06da;
							case 27:
								reference14 = ref reference13;
								num8 = 17;
								goto IL_0706;
							case 20:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(new List<ETTask> { <panelTask>5__6, <tipsTask>5__7 })))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 30;
									continue;
								}
								goto IL_0363;
							case 10:
							{
								reference12.<panelTask>5__6 = ((UIBase)(storeUpgradePanel4)).PlayByCustomAnimEvent((string)(obj4));
								Tips_BattleFeature tips_BattleFeature6 = ((StoreUpgradePanelBase)(storeUpgradePanel)).u_UITips_BattleFeature_2;
								if (!reachMax)
								{
									tips_BattleFeature2 = tips_BattleFeature6;
									reference2 = ref this;
									num2 = 21;
								}
								else
								{
									tips_BattleFeature2 = tips_BattleFeature6;
									reference2 = ref this;
									num2 = 4;
								}
								continue;
							}
							default:
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30140), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
								<leftFrame>5__3 = 0x7FE0CA88 ^ 2145438343;
								if (!reachMax)
								{
									reference9 = ref this;
									num2 = 24;
								}
								else
								{
									reference9 = ref this;
									num2 = 11;
								}
								continue;
							case 28:
								reference10.<rightFrame>5__5 = num6;
								if (!reachMax)
								{
									storeUpgradePanel3 = storeUpgradePanel;
									reference7 = ref this;
									num2 = 2;
								}
								else
								{
									storeUpgradePanel3 = storeUpgradePanel;
									reference7 = ref this;
									num2 = 23;
								}
								continue;
							case 8:
								((StoreUpgradePanel)(storeUpgradePanel)).ApplyLeftFlashLevel();
								goto IL_03b5;
							case 18:
								eTTask = ((ETTask)(StoreUpgradePanel.WaitAnimFrames((<middleFrame>5__4 - <leftFrame>5__3)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 29;
									continue;
								}
								goto IL_03a9;
							case 23:
								reference6 = ref reference7;
								storeUpgradePanel2 = storeUpgradePanel3;
								text2 = "ConfirmMaxLevel";
								goto IL_0736;
							case 3:
							{
								ref <PlayConfirmAnimAsync>d__95 reference3 = ref reference4;
								Tips_BattleFeature tips_BattleFeature3 = tips_BattleFeature4;
								object obj = obj2;
								int num3 = 0;
								if (!reachMax)
								{
									num4 = num3;
									obj3 = obj;
									tips_BattleFeature5 = tips_BattleFeature3;
									reference5 = ref reference3;
									num2 = 0;
								}
								else
								{
									num4 = num3;
									obj3 = obj;
									tips_BattleFeature5 = tips_BattleFeature3;
									reference5 = ref reference3;
									num2 = 33;
								}
								continue;
							}
							case 21:
								reference = ref reference2;
								tips_BattleFeature = tips_BattleFeature2;
								text = "UI_Tips_BattleFeature_UpgradeEffect_Upgrade_Confirm";
								goto IL_0768;
							case 22:
								{
									((ETTask)(eTTask)).GetResult();
									<panelTask>5__6 = null;
									<tipsTask>5__7 = null;
									break;
								}
								IL_0413:
								num2 = 16;
								continue;
								IL_06da:
								num7 = num5;
								reference11 = ref reference8;
								num2 = 12;
								continue;
								IL_0407:
								num2 = 15;
								continue;
								IL_03b5:
								num2 = 18;
								continue;
								IL_0736:
								obj4 = text2;
								storeUpgradePanel4 = storeUpgradePanel2;
								reference12 = ref reference6;
								num2 = 10;
								continue;
								IL_0363:
								num2 = 22;
								continue;
								IL_03a9:
								num2 = 13;
								continue;
								IL_0768:
								obj2 = text;
								tips_BattleFeature4 = tips_BattleFeature;
								reference4 = ref reference;
								num2 = 3;
								continue;
								IL_0698:
								num2 = 6;
								continue;
								IL_0706:
								num6 = num8;
								reference10 = ref reference14;
								num2 = 28;
								continue;
								IL_07a2:
								num10 = num12;
								num9 = num11;
								obj5 = obj6;
								tips_BattleFeature7 = tips_BattleFeature8;
								reference15 = ref reference16;
								num2 = 31;
								continue;
								IL_017a:
								num2 = 20;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_082b;
								}
								break;
							case 1:
								((PanelMgr)(storeUpgradePanel.m_PanelMgr)).RecoverLayerOptionForever((<blockCode>5__2));
								storeUpgradePanel._animLock -= 1;
								break;
							}
							break;
							IL_082b:
							num2 = 1;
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
		private struct <PlayEmptyShowIfStillClearAsync>d__73 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoreUpgradePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoreUpgradePanel storeUpgradePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (((StoreUpgradePanel)(storeUpgradePanel)).IsInputLocked)
							{
								break;
							}
							num2 = 3;
							continue;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							storeUpgradePanel._cardSwitching = (byte)(0) != 0;
							eTTask = ((ETTask)(((StoreUpgradePanel)(storeUpgradePanel)).PlayEmptyShowAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0097;
						case 3:
							if (storeUpgradePanel._switchingTab)
							{
								break;
							}
							num2 = 1;
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0097;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a6;
						case 6:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01a6;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (storeUpgradePanel._hasSelected)
							{
								break;
							}
							num2 = 5;
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 8 : 6);
							continue;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0097:
							num2 = 9;
							continue;
							IL_01a6:
							num2 = 7;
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
		private struct <PlayRightTipsWithCardAsync>d__94 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoreUpgradePanel <>4__this;

			private Tips_BattleFeature <tips>5__2;

			private CanvasGroup <group>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoreUpgradePanel storeUpgradePanel = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 5;
						ref <PlayRightTipsWithCardAsync>d__94 reference2 = default;
						object obj2 = default;
						ref <PlayRightTipsWithCardAsync>d__94 reference3 = default;
						while (true)
						{
							ref <PlayRightTipsWithCardAsync>d__94 reference;
							object obj;
							switch (num2)
							{
							case 1:
								break;
							case 3:
								goto IL_0079;
							case 0:
								reference = ref reference2;
								obj = null;
								goto IL_0138;
							default:
								goto IL_00b0;
							case 4:
								goto IL_00e0;
							case 2:
								{
									reference = ref reference2;
									obj = ((GameObject)(<tips>5__2.OwnerGameObject)).GetComponent<CanvasGroup>();
									goto IL_0138;
								}
								IL_0138:
								obj2 = obj;
								reference3 = ref reference;
								num2 = 1;
								continue;
							}
							reference3.<group>5__3 = (CanvasGroup)obj2;
							if (!(UnityEngine.Object)(<group>5__3) != (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 4;
							continue;
							IL_00e0:
							((CanvasGroup)(<group>5__3)).alpha = (1913848805);
							break;
							IL_00b0:
							if (num != (1))
							{
								num2 = 3;
								continue;
							}
							goto IL_02ca;
							IL_0079:
							<tips>5__2 = ((StoreUpgradePanelBase)(storeUpgradePanel)).u_UITips_BattleFeature_2;
							if (!(UnityEngine.Object)(<tips>5__2.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								reference2 = ref this;
								num2 = 0;
							}
							else
							{
								reference2 = ref this;
								num2 = 2;
							}
						}
					}
					ETTask eTTask = default;
					try
					{
						num2 = ((num != 0) ? 3 : 2);
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0190;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(StoreUpgradePanel.WaitAnimFrames((28)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0190;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0190:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								((CanvasGroup)(<group>5__3)).alpha = (1908845755);
								break;
							case 0:
								if ((UnityEngine.Object)(<group>5__3) != (UnityEngine.Object)(null))
								{
									num2 = 2;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					num2 = 0;
					goto IL_02b1;
					IL_02b1:
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03ba;
						default:
							eTTask = ((ETTask)(((UIBase)(<tips>5__2)).PlayAnimation((string)("UI_Tips_BattleFeature_UpgradeEffect_Show"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_03ba;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03ba:
							num2 = 3;
							continue;
						}
						break;
					}
					goto end_IL_002b;
					IL_02ca:
					num2 = 2;
					goto IL_02b1;
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<tips>5__2 = null;
					<group>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<tips>5__2 = null;
				<group>5__3 = null;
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
		private struct <RequestUpgradeAsync>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoreUpgradePanel <>4__this;

			private int <instanceId>5__2;

			private int <chessId>5__3;

			private int <oldLevel>5__4;

			private int <blockCode>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoreUpgradePanel storeUpgradePanel = <>4__this;
				try
				{
					int num2 = 13;
					cfg.Board.CChess cChess = default;
					ReflectionShopCardData reflectionShopCardData = default;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							if (((cfg.Board.CChess)(cChess)).LevelList != null)
							{
								num2 = 8;
								continue;
							}
							goto end_IL_0032;
						case 1:
							reflectionShopCardData = StoreUpgradePanel.FindShopCard((storeUpgradePanel._selectedChess));
							num2 = ((reflectionShopCardData == null) ? 7 : 0);
							continue;
						case 7:
						{
							int num5 = 0;
							int num6 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((5137445));
							UIHelper.ShowTips((string)("请先选择一张心得卡"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							goto end_IL_0032;
						}
						case 6:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((286392946));
							UIHelper.ShowTips((string)("心得卡已满级"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0032;
						}
						case 12:
						{
							int num9 = ExprUtility.Multiply((-1691519837), (0));
							int num10 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((243379021));
							UIHelper.ShowTips((string)("升级次数已用完"), (TipsMode)(num9), (num10));
							TraceRt.ViewExit();
							goto end_IL_0032;
						}
						case 11:
						{
							ReflectionCardShopComponent reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
							num2 = ((((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetUpgradedCount() >= ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetMaxUpgradeCount()) ? 12 : 1);
							continue;
						}
						case 10:
							num2 = ((!((StoreUpgradePanel)(storeUpgradePanel)).IsSelectedMaxLevel()) ? 5 : 6);
							continue;
						case 5:
							num2 = (((StoreUpgradePanel)(storeUpgradePanel)).IsOverCardMaxLevel() ? 3 : 11);
							continue;
						case 3:
						{
							int num7 = 0;
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((ExprUtility.Add((-1756450078), (1808175351))));
							UIHelper.ShowTips((string)("心得卡等级超过商店上限"), (TipsMode)(num7), (num8));
							TraceRt.ViewExit();
							goto end_IL_0032;
						}
						case 2:
							cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((storeUpgradePanel._selectedChess.id));
							if (cChess != null)
							{
								num2 = 9;
								continue;
							}
							goto end_IL_0032;
						case 0:
							<instanceId>5__2 = reflectionShopCardData.InstanceID;
							<chessId>5__3 = storeUpgradePanel._selectedChess.id;
							<oldLevel>5__4 = reflectionShopCardData.Level;
							storeUpgradePanel._requesting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							<blockCode>5__5 = ((PanelMgr)(storeUpgradePanel.m_PanelMgr)).BanLayerOptionForever();
							break;
						case 14:
							if (storeUpgradePanel._hasSelected)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0032;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
							if (!storeUpgradePanel._requesting)
							{
								num2 = 14;
								continue;
							}
							goto end_IL_0032;
						case 8:
							if (((cfg.Board.CChess)(cChess)).LevelList.Count != 0)
							{
								num2 = 10;
								continue;
							}
							goto end_IL_0032;
						}
						try
						{
							num2 = ((num == 0) ? 3 : 1);
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num != (1)) ? 8 : 2);
									continue;
								case 4:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 7:
									if (!((ETTask<bool>)(eTTask2)).GetResult())
									{
										break;
									}
									num2 = 5;
									continue;
								case 8:
								{
									ReflectionShopCardData reflectionShopCardData2 = new ReflectionShopCardData
									{
										InstanceID = <instanceId>5__2,
										ChessID = <chessId>5__3,
										Level = <oldLevel>5__4
									};
									eTTask2 = ((ETTask<bool>)(((ReflectionCardShopComponent)(((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp())).RequestReflectionCardUpgrade((ReflectionShopCardData)(reflectionShopCardData2)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_04f7;
								}
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0655;
								case 5:
								{
									storeUpgradePanel._upgradedAny = (byte)(1) != 0;
									((StoreUpgradePanel)(storeUpgradePanel)).ApplyLocalUpgrade((<instanceId>5__2), (<chessId>5__3), (<oldLevel>5__4));
									storeUpgradePanel._selectedChess.instanceID = <instanceId>5__2;
									storeUpgradePanel._selectedChess.level = <oldLevel>5__4 + (1);
									((StoreUpgradePanel)(storeUpgradePanel)).RefreshUpgradeTimes();
									bool flag = ((StoreUpgradePanel)(storeUpgradePanel)).IsSelectedMaxLevel();
									eTTask = ((ETTask)(((StoreUpgradePanel)(storeUpgradePanel)).PlayConfirmAnimAsync(((flag ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0655;
								}
								case 3:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_04f7;
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 6:
									{
										((ETTask)(eTTask)).GetResult();
										((StoreUpgradePanel)(storeUpgradePanel)).RefreshAfterUpgrade((<instanceId>5__2));
										break;
									}
									IL_0655:
									num2 = 6;
									continue;
									IL_04f7:
									num2 = 7;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_0698;
									}
									break;
								case 1:
									((PanelMgr)(storeUpgradePanel.m_PanelMgr)).RecoverLayerOptionForever((<blockCode>5__5));
									storeUpgradePanel._requesting = (byte)(0) != 0;
									break;
								}
								break;
								IL_0698:
								num2 = 1;
							}
						}
						break;
						continue;
						end_IL_0032:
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
		private struct <WaitAnimFrames>d__101 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int frameCount;

			private float <target>5__2;

			private float <elapsed>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (frameCount <= 0)
							{
								goto end_IL_002c;
							}
							num2 = 5;
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f3;
						case 1:
							if (!(<elapsed>5__3 < <target>5__2))
							{
								goto end_IL_002c;
							}
							num2 = 0;
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							<elapsed>5__3 = ExprUtility.Add((<elapsed>5__3), (Mathf.Min((Time.deltaTime), (-311718313))));
							break;
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f3;
						case 5:
							{
								<target>5__2 = (float)frameCount / 479382049;
								<elapsed>5__3 = 1913848805;
								break;
							}
							IL_00f3:
							num2 = 4;
							continue;
						}
						num2 = 1;
						continue;
						end_IL_002c:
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

		private const int TabIndexCoreBox = 0;

		private const int TabIndexList = 1;

		private const string UpgradeBtnText = "升级1次";

		private const string TipsNoCard = "请先选择一张心得卡";

		private const string TipsNoTimes = "升级次数已用完";

		private const string TipsMaxLevel = "心得卡已满级";

		private const string TipsOverCardMaxLevel = "心得卡等级超过商店上限";

		private const string TextNoTimes = "当前无可升级次数";

		private const string TextShowTimes = "已升级次数 {0}/{1}";

		private const int TextTips = 300728;

		private const int TextTipsTitle = 300729;

		private const int PvePtNotEnoughTextId = 302004;

		private const string AnimUpgradeShow = "UpgradeShow";

		private const string AnimMaxLevelShow = "MaxLevelShow";

		private const string AnimConfirm = "Confirm";

		private const string AnimConfirmMaxLevel = "ConfirmMaxLevel";

		private const string AnimClickSwitch = "ClickSwitch";

		private const string EmptyShow = "EmptyShow";

		private const int SoundEnter = 30141;

		private const int SoundClickCard = 30142;

		private const int SoundClickUpgrade = 30063;

		private const int SoundUpgradeDone = 30140;

		private const string TipsOriginalShow = "UI_Tips_BattleFeature_OriginalEffect_Show";

		private const string TipsUpgradeShow = "UI_Tips_BattleFeature_UpgradeEffect_Show";

		private const string TipsUpgradeConfirm = "UI_Tips_BattleFeature_UpgradeEffect_Upgrade_Confirm";

		private const string TipsUpgradeConfirmMax = "UI_Tips_BattleFeature_UpgradeEffect_Upgrade_Confirm_MaxLevel";

		private const int TipsOriginalShowDelay = 26;

		private const int TipsUpgradeShowDelay = 28;

		private const int TipsMaxLevelShowDelay = 20;

		private const int TipsSwitchDelay = 0;

		private const int TipsConfirmDelay = 30;

		private const int TipsConfirmMaxDelay = 14;

		private const int ConfirmLeftFlashFrame = 15;

		private const int ConfirmMiddleFlashFrame = 20;

		private const int ConfirmRightFlashFrame = 26;

		private const int ConfirmMaxMiddleFlashFrame = 15;

		private const int ConfirmMaxRightFlashFrame = 17;

		private YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard> _bagLoop;

		private readonly List<ChessSaveInfo> _bagList = new List<ChessSaveInfo>();

		private readonly BattleBuildConf _battleConf = new BattleBuildConf();

		private TeamSaveData _saveData;

		private ChessSaveInfo _selectedChess;

		private bool _hasSelected;

		private bool _upgradedAny;

		private bool _cardSwitching;

		private bool _requesting;

		private int _animLock;

		private bool _showPlaying;

		private bool _revertingTab;

		private int _tabIndex = 1;

		private bool _switchingTab;

		private bool _boardInited;

		private int _cardMaxLevel;

		private bool IsInputLocked
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _animLock > 0;
					case 2:
						return (byte)(1) != 0;
					}
					num = (_requesting ? 2 : 0);
				}
			}
		}

		protected override void Initialize()
		{
			_bagLoop = new YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>(((StoreUpgradePanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, OnBagItemRenderer);
			((YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>)(_bagLoop)).SetOnClickInfo((string)("u_EventClick"), (YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>.OnClickItemEvent)(new YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>.OnClickItemEvent(OnBagItemClick)));
			((YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>)(_bagLoop)).ChangeRepetitionCancel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Btn_Battle_CommonBig)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig)).InitState((0));
			((Btn_Battle_CommonBig)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig)).SetOnClick((System.Action)(new System.Action(OnClickUpgrade)));
			((Btn_Battle_CommonBigBase)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig)).u_ComClickUIButton.btnAudioId = 30063;
		}

		protected override void Start()
		{
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			_showPlaying = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30141), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnOpenTweenEnd()
		{
			((BasePanel)(this)).OnOpenTweenEnd();
			_showPlaying = (byte)(0) != 0;
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
						goto __obf_state_204_default;
			__obf_state_204_default:
				if (_boardInited)
				{
					goto __obf_state_204_2;
				}
				return;
			__obf_state_204_2:
				if (((StoreUpgradePanelBase)(this)).u_UIBoardViewItem != null)
				{
					goto __obf_state_204_0;
				}
				return;
			__obf_state_204_0:
				((UnityEvent<ChessPiece>)(((SkillBoard)(((BoardViewItemBase)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).OnSelectChessChange)).RemoveListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(OnBoardSelectChess)));
				return;


		}

		[AsyncStateMachine(typeof(<OnOpen>d__62))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_AfterCloseStoreUpgrade
			{
				UpgradedAny = _upgradedAny
			}));
			_upgradedAny = (byte)(0) != 0;
		}

		protected override void OnEventTipsAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsParagraphData>((Panel_SmallTipsParagraphData)(new Panel_SmallTipsParagraphData
			{
				target = (((UnityEngine.Component)(((StoreUpgradePanelBase)(this)).u_ComBtn_DetailUIButton)).transform as RectTransform),
				textId = 300728,
				title = Lang.GetText((0x5B8778C2 ^ 1535372923), (((byte)(0))) != 0),
				corner = (TipsAlignCorner)ExprUtility.Xor((-2097817526), (-2097817525)),
				dir = (TipsAlignDir)8
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void RefreshCardList(int index)
		{
			int num = 2;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					flag = ((index == _tabIndex) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					_tabIndex = index;
					_switchingTab = flag;
					num = ((index != 0) ? 0 : 7);
					break;
				case 4:
					((ETTask)(((StoreUpgradePanel)(this)).PlayEmptyShowAsync())).Coroutine();
					return;
				case 8:
					_switchingTab = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (flag)
					{
						num = 4;
						break;
					}
					return;
				case 9:
					if (!_revertingTab)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					_revertingTab = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((Tog_BattleTab)(((StoreUpgradePanelBase)(this)).u_UITog_BattleTab)).SetSelectedIndex((_tabIndex));
					_revertingTab = (byte)(0) != 0;
					return;
				case 3:
					((StoreUpgradePanel)(this)).RefreshBag();
					goto IL_0093;
				default:
					num = (((StoreUpgradePanel)(this)).IsInputLocked ? 9 : 1);
					break;
				case 5:
					if (index != _tabIndex)
					{
						num = 6;
						break;
					}
					return;
				case 7:
					((StoreUpgradePanel)(this)).RefreshCoreBox();
					goto IL_0093;
				case 0:
					{
						if (index != (1))
						{
							goto IL_0093;
						}
						num = 3;
						break;
					}
					IL_0093:
					num = 8;
					break;
				}
			}
		}

		private void OnBagItemClick(int index, ChessSaveInfo data, Item_ShopCoreCard item, bool select)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_selectedChess.instanceID == data.instanceID)
					{
						return;
					}
					goto IL_0055;
				case 5:
					if (_selectedChess.id == data.id)
					{
						num = 6;
						break;
					}
					goto IL_0055;
				case 7:
					if (_hasSelected)
					{
						num = 3;
						break;
					}
					goto IL_0075;
				case 4:
					((StoreUpgradePanel)(this)).ClearChessPreview();
					((ETTask)(((StoreUpgradePanel)(this)).PlayEmptyShowIfStillClearAsync())).Coroutine();
					return;
				default:
					if (((StoreUpgradePanel)(this)).IsInputLocked)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					((Item_ShopCoreCard)(item)).SetSelected(((select ? ((byte)1) : ((byte)0))) != 0);
					num = (select ? 8 : 7);
					break;
				case 3:
					_cardSwitching = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0075;
				case 8:
					if (_hasSelected)
					{
						num = 5;
						break;
					}
					goto IL_0055;
				case 0:
					{
						((StoreUpgradePanel)(this)).SelectChess((data));
						return;
					}
					IL_0075:
					num = 4;
					break;
					IL_0055:
					num = 0;
					break;
				}
			}
		}

		private void OnBoardSelectChess(ChessPiece chess)
		{
			int num = 5;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((UnityEngine.Object)(chess) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				default:
					if (((StoreUpgradePanel)(this)).IsInputLocked)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					((StoreUpgradePanel)(this)).ClearChessSelection();
					return;
				case 0:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(chess)).confID));
					if (cChess == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == cfg.Board.ECellType.Feature)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					((StoreUpgradePanel)(this)).SelectChess((((ChessPiece)(chess)).confInfo));
					return;
				}
			}
		}

		private void OnClickUpgrade()
		{
			int num = 7;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (((StoreUpgradePanel)(this)).IsSelectedMaxLevel() ? 10 : 9);
					break;
				case 3:
					num = ((!_hasSelected) ? 8 : 6);
					break;
				case 2:
				{
					string text = Lang.GetText((302004), (((byte)(0))) != 0);
					int num8 = ExprUtility.Multiply((-1691519837), (0));
					int num9 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((-1123477807), (1626187149))));
					UIHelper.ShowTips((string)(text), (TipsMode)(num8), (num9));
					TraceRt.ViewExit();
					return;
				}
				case 1:
				{
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					int num7 = 0;
					TraceRt.ViewEnter((280009161));
					UIHelper.ShowTips((string)("升级次数已用完"), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 10:
				{
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((33153168));
					UIHelper.ShowTips((string)("心得卡已满级"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 8:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((1870146270), (-1687269513))));
					UIHelper.ShowTips((string)("请先选择一张心得卡"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 9:
					num = (((StoreUpgradePanel)(this)).IsOverCardMaxLevel() ? 5 : 0);
					break;
				case 5:
				{
					int num10 = ExprUtility.Multiply((-1691519837), (0));
					int num11 = 0;
					TraceRt.ViewEnter((478020783));
					UIHelper.ShowTips((string)("心得卡等级超过商店上限"), (TipsMode)(num10), (num11));
					TraceRt.ViewExit();
					return;
				}
				case 11:
					reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
					num = ((((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetUpgradedCount() >= ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetMaxUpgradeCount()) ? 1 : 3);
					break;
				case 6:
					num = ((reflectionCardShopComponent.Points < ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetNextUpgradeCost()) ? 2 : 4);
					break;
				default:
					if (((StoreUpgradePanel)(this)).IsInputLocked)
					{
						return;
					}
					num = 11;
					break;
				case 0:
					((ETTask)(((StoreUpgradePanel)(this)).RequestUpgradeAsync())).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestUpgradeAsync>d__69))]
		private unsafe ETTask RequestUpgradeAsync()
		{
			<RequestUpgradeAsync>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshTopText(int shopLevel)
		{
			int num = 2;
			List<CShopLevel> list = default;
			object obj2 = default;
			int num2 = default;
			CCultivationShopRule cCultivationShopRule = default;
			CShopLevel cShopLevel = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					list = (List<CShopLevel>)obj2;
					if (list != null)
					{
						num = 0;
						continue;
					}
					goto IL_0153;
				case 9:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0053;
				case 5:
					obj = ((CCultivationShopRule)(cCultivationShopRule)).ShopLevelList;
					goto IL_019a;
				case 4:
					if (((CShopLevel)(cShopLevel)).ShopLevel == shopLevel)
					{
						num = 6;
						continue;
					}
					goto IL_003c;
				case 10:
					cShopLevel = list[num2];
					if (cShopLevel != null)
					{
						num = 4;
						continue;
					}
					goto IL_003c;
				case 3:
					if (num2 < list.Count)
					{
						num = 10;
						continue;
					}
					goto IL_0153;
				case 7:
					obj = null;
					goto IL_019a;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0053;
				case 6:
					_cardMaxLevel = ((CShopLevel)(cShopLevel)).CardLevelMax;
					goto IL_0153;
				case 8:
					{
						((UIDataValueBase<int>)(((StoreUpgradePanelBase)(this)).u_DataShopLevel)).SetValue((shopLevel), (((byte)(0))) != 0, (((byte)(1))) != 0);
						((UIDataValueBase<int>)(((StoreUpgradePanelBase)(this)).u_DataCardMaxLevel)).SetValue((_cardMaxLevel), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_0153:
					num = 8;
					continue;
					IL_0053:
					num = 3;
					continue;
					IL_003c:
					num = 9;
					continue;
					IL_019a:
					obj2 = obj;
					num = 1;
					continue;
				}
				int num3 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptID((((byte)(1))) != 0);
				CCultivationShopRule cCultivationShopRule2 = ((TbCultivationShopRule)(((Tables)(CfgManager.tables)).TbCultivationShopRule)).GetOrDefault((num3));
				if (cCultivationShopRule2 == null)
				{
					cCultivationShopRule = cCultivationShopRule2;
					num = 7;
				}
				else
				{
					cCultivationShopRule = cCultivationShopRule2;
					num = 5;
				}
			}
		}

		private void ClearChessSelection()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((StoreUpgradePanel)(this)).ClearChessPreview();
					if (_switchingTab)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((StoreUpgradePanel)(this)).PlayEmptyShowAsync())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void ClearChessPreview()
		{
			((StoreUpgradePanel)(this)).SetPreviewScrollLinked((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			_hasSelected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((StoreUpgradePanelBase)(this)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(0));
			((StoreUpgradePanel)(this)).RefreshInsufficientLevel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((StoreUpgradePanel)(this)).RefreshUpgradeButton();
		}

		[AsyncStateMachine(typeof(<PlayEmptyShowIfStillClearAsync>d__73))]
		private unsafe ETTask PlayEmptyShowIfStillClearAsync()
		{
			<PlayEmptyShowIfStillClearAsync>d__73 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshUpgradeTimes()
		{
			ReflectionCardShopComponent reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
			int num = ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetUpgradedCount();
			int num2 = ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetMaxUpgradeCount();
			((TMP_Text)(((StoreUpgradePanelBase)(this)).u_ComTxt_UpgradeTextMeshProUGUI)).SetText((string)(ZString.Format((string)("已升级次数 {0}/{1}"), (num), (num2))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((StoreUpgradePanel)(this)).RefreshUpgradeButton();
		}

		private void RefreshUpgradeButton()
		{
			int num = 0;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
					num2 = ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetNextUpgradeCost();
					text2 = ((((((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetUpgradedCount() < ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetMaxUpgradeCount()) ? 1 : 0) == 0) ? "当前无可升级次数" : "升级1次");
					break;
				case 1:
				{
					string text = (string)obj;
					((Btn_Battle_CommonBig)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig)).SetText((string)(text));
					((Btn_Battle_CommonBig)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig)).SetShowPT((((byte)(1))) != 0);
					((Btn_Battle_CommonBig)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig)).SetPT((ExprUtility.Negate((num2))), (reflectionCardShopComponent.Points));
					((Btn_Battle_CommonBig)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig)).SetGray(((((((StoreUpgradePanel)(this)).CanUpgrade((ReflectionCardShopComponent)(reflectionCardShopComponent)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
					return;
				}
				}
				obj = text2;
				num = 1;
			}
		}

		private bool CanUpgrade(ReflectionCardShopComponent shop)
		{
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((shop.Points < ((ReflectionCardShopComponent)(shop)).GetNextUpgradeCost()) ? 6 : 9);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 8:
					num = (_hasSelected ? 3 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = (((StoreUpgradePanel)(this)).IsOverCardMaxLevel() ? 5 : 2);
					break;
				default:
					num = ((((ReflectionCardShopComponent)(shop)).GetUpgradedCount() >= ((ReflectionCardShopComponent)(shop)).GetMaxUpgradeCount()) ? 0 : 8);
					break;
				case 9:
					num = (((StoreUpgradePanel)(this)).IsSelectedMaxLevel() ? 7 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				}
			}
		}

		private bool IsOverCardMaxLevel()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Add((_selectedChess.level), (1)) > _cardMaxLevel;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((!_hasSelected) ? 1 : 2);
			}
		}

		private void RefreshInsufficientLevel(bool showNext)
		{
			int num = ((!showNext) ? 1 : 0);
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
				{
					bool flag = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(((StoreUpgradePanelBase)(this)).u_ComInsufficientLevelRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (!flag)
					{
						return;
					}
					num = 3;
					break;
				}
				case 1:
					num2 = 0;
					goto IL_0080;
				default:
					num2 = (((StoreUpgradePanel)(this)).IsOverCardMaxLevel() ? 1 : 0);
					goto IL_0080;
				case 3:
					{
						int level = _selectedChess.level;
						((TMP_Text)(((StoreUpgradePanelBase)(this)).u_ComTxt_Num_1TextMeshProUGUI_1)).SetText((string)(level.ToString()), (((byte)(1))) != 0);
						((TMP_Text)(((StoreUpgradePanelBase)(this)).u_ComTxt_Num_2TextMeshProUGUI_1)).SetText((string)(ExprUtility.Add((level), (ExprUtility.Xor((-2097817526), (-2097817525)))).ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_0080:
					num3 = num2;
					num = 2;
					break;
				}
			}
		}

		private bool IsSelectedMaxLevel()
		{
			int num = 3;
			cfg.Board.CChess cChess2 = default;
			ReflectionShopCardData reflectionShopCardData = default;
			int level = default;
			List<cfg.Board.CChessLevel> list = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					num = (_hasSelected ? 9 : 0);
					break;
				case 1:
					obj2 = ((cfg.Board.CChess)(cChess2)).LevelList;
					goto IL_018b;
				case 9:
					reflectionShopCardData = StoreUpgradePanel.FindShopCard((_selectedChess));
					num = ((reflectionShopCardData != null) ? 10 : 11);
					break;
				case 6:
					if (level >= 0)
					{
						num = 8;
						break;
					}
					goto IL_00a0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					obj2 = null;
					goto IL_018b;
				case 8:
					if (level < list.Count)
					{
						num = 4;
						break;
					}
					goto IL_00a0;
				case 5:
					list = (List<cfg.Board.CChessLevel>)obj;
					level = _selectedChess.level;
					if (list != null)
					{
						num = 6;
						break;
					}
					goto IL_00a0;
				case 4:
					return list[level] == null;
				case 10:
					return (((ReflectionShopCardData)(reflectionShopCardData)).CanUpgrade() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 11:
				{
					cfg.Board.CChess cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((_selectedChess.id));
					if (cChess == null)
					{
						cChess2 = cChess;
						num = 7;
					}
					else
					{
						cChess2 = cChess;
						num = 1;
					}
					break;
				}
				case 2:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00a0:
					num = 2;
					break;
					IL_018b:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		private static ReflectionShopCardData FindShopCard(ChessSaveInfo chessInfo)
		{
			int num3 = default;
			ReflectionShopCardData reflectionShopCardData2 = default;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			List<ReflectionShopCardData> list = default;
			ReflectionShopCardData reflectionShopCardData = default;
			int num2 = default;
						goto __obf_state_205_default;
			__obf_state_205_5:
				num3 = reflectionShopCardData2.ChessID;
				goto IL_0041;
			__obf_state_205_1:
				if (num3 == chessInfo.id)
				{
					goto __obf_state_205_6;
				}
				goto IL_0174;
			__obf_state_205_default:
				{
					reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
					ReflectionShopCardData reflectionShopCardData3 = ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetBackpackCardByInstanceID((chessInfo.instanceID));
					if (reflectionShopCardData3 == null)
					{
						goto __obf_state_205_2;
					}
					return reflectionShopCardData3;
				}
			__obf_state_205_2:
				list = ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetBackpackCards();
				if (list == null)
				{
					return null;
				}
				goto __obf_state_205_0;
			__obf_state_205_6:
				if (reflectionShopCardData2.Level != chessInfo.level)
				{
					if (reflectionShopCardData == null)
					{
						reflectionShopCardData = reflectionShopCardData2;
					}
					goto IL_0174;
				}
				return reflectionShopCardData2;
			__obf_state_205_8:
				reflectionShopCardData2 = list[num2];
				if (reflectionShopCardData2 != null)
				{
					goto __obf_state_205_7;
				}
				goto IL_0174;
			__obf_state_205_7:
				num3 = ItemHelper.GetChessIDByItemID((reflectionShopCardData2.ChessID));
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_205_5;
				}
				goto IL_0041;
			__obf_state_205_9:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00d1;
			__obf_state_205_0:
				reflectionShopCardData = null;
				num2 = 0;
				goto IL_00d1;
			__obf_state_205_3:
				{
					if (num2 < list.Count)
					{
						goto __obf_state_205_8;
					}
					return reflectionShopCardData;
				}
			IL_00d1:
				goto __obf_state_205_3;
			IL_0041:
				goto __obf_state_205_1;
			IL_0174:
				goto __obf_state_205_9;


		}

		private static ChessSaveInfo AlignChessWithShop(ChessSaveInfo chessInfo)
		{
			int num = 1;
			int num2 = default;
			ReflectionShopCardData reflectionShopCardData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 > 0)
					{
						num = 3;
						continue;
					}
					break;
				default:
					reflectionShopCardData = StoreUpgradePanel.FindShopCard((chessInfo));
					if (reflectionShopCardData != null)
					{
						num = 4;
						continue;
					}
					return chessInfo;
				case 4:
					chessInfo.instanceID = reflectionShopCardData.InstanceID;
					chessInfo.level = reflectionShopCardData.Level;
					num2 = ItemHelper.GetChessIDByItemID((reflectionShopCardData.ChessID));
					if (num2 <= 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a2;
				case 0:
					num2 = reflectionShopCardData.ChessID;
					goto IL_00a2;
				case 3:
					{
						chessInfo.id = num2;
						break;
					}
					IL_00a2:
					num = 2;
					continue;
				}
				break;
			}
			return chessInfo;
		}

		private void RefreshBag()
		{
			((StoreUpgradePanelBase)(this)).ApplyStateTabState((StoreUpgradePanelBase.ETabState)(ExprUtility.Xor((-2097817526), (-2097817525))));
			((StoreUpgradePanel)(this)).FillFeatureBagList();
			bool flag = _bagList.Count > 0;
			((GameObject)(((UnityEngine.Component)(((StoreUpgradePanelBase)(this)).u_ComEmpty_BuyRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((StoreUpgradePanelBase)(this)).u_ComBgRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
			((YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>)(_bagLoop)).ClearSelect((((byte)(1))) != 0);
			((YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>)(_bagLoop)).SetDataRefresh((IList<ChessSaveInfo>)(_bagList));
			_hasSelected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((StoreUpgradePanelBase)(this)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(ExprUtility.Multiply((-1691519837), (0))));
			((StoreUpgradePanel)(this)).RefreshInsufficientLevel((((byte)(0))) != 0);
			((StoreUpgradePanel)(this)).RefreshUpgradeButton();
		}

		private void FillFeatureBagList()
		{
			int num = 8;
			ChessSaveInfo item = default;
			ReflectionShopCardData reflectionShopCardData = default;
			int num2 = default;
			ChessSaveInfo item2 = default;
			int num3 = default;
			cfg.Board.CChess cChess = default;
			cfg.Board.CChess cChess2 = default;
			List<ReflectionShopCardData> list = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					item.id = reflectionShopCardData.ChessID;
					goto IL_022a;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0160;
				case 2:
					_bagList.Sort(CompareBagCard);
					return;
				case 14:
					item2 = _saveData.allChess[num3];
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((item2.id));
					if (cChess != null)
					{
						num = 12;
						break;
					}
					goto IL_0351;
				case 9:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess2)).Type)) == cfg.Board.ECellType.Feature)
					{
						num = 7;
						break;
					}
					goto IL_0319;
				case 12:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == cfg.Board.ECellType.Feature)
					{
						num = 16;
						break;
					}
					goto IL_0351;
				case 17:
					num = ((num2 >= list.Count) ? 2 : 1);
					break;
				case 4:
					if (list.Count > 0)
					{
						num = 15;
						break;
					}
					goto IL_01d2;
				case 16:
					_bagList.Add(item2);
					goto IL_0351;
				case 15:
					num2 = 0;
					goto IL_0160;
				default:
					_bagList.Clear();
					list = ((ReflectionCardShopComponent)(((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp())).GetBackpackCards();
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_01d2;
				case 7:
					_bagList.Add(item);
					goto IL_0319;
				case 19:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00bb;
				case 0:
					item = ReflectionCardShopComponentSystem.GetChessSaveInfo((ReflectionShopCardData)(reflectionShopCardData));
					if (item.id <= 0)
					{
						num = 13;
						break;
					}
					goto IL_022a;
				case 5:
					num3 = 0;
					goto IL_00bb;
				case 3:
					cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((item.id));
					if (cChess2 != null)
					{
						num = 9;
						break;
					}
					goto IL_0319;
				case 18:
					if (_saveData == null)
					{
						return;
					}
					num = 5;
					break;
				case 11:
					num = ((num3 >= _saveData.allChess.Count) ? 10 : 14);
					break;
				case 1:
					reflectionShopCardData = list[num2];
					if (reflectionShopCardData != null)
					{
						num = 0;
						break;
					}
					goto IL_0319;
				case 10:
					{
						_bagList.Sort(CompareBagCard);
						return;
					}
					IL_0160:
					num = 17;
					break;
					IL_0319:
					num = 6;
					break;
					IL_00bb:
					num = 11;
					break;
					IL_022a:
					num = 3;
					break;
					IL_0351:
					num = 19;
					break;
					IL_01d2:
					num = 18;
					break;
				}
			}
		}

		private void RefreshCoreBox()
		{
			int num = 3;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			BoardData boardData = default;
			while (true)
			{
				switch (num)
				{
				default:
					((StoreUpgradePanelBase)(this)).ApplyStateTabState((StoreUpgradePanelBase.ETabState)(ExprUtility.Multiply((-1691519837), (0))));
					num = ((_saveData != null) ? 1 : 2);
					break;
				case 1:
				{
					teamExtraBuildData = ((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>())).GetTeamExtraBuildData((((byte)(1))) != 0);
					TeamSaveData saveData = _saveData;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = teamExtraBuildData;
					TraceRt.ViewEnter((42376435));
					BoardData boardData2 = ((TeamSaveData)(saveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData2), (BoardData)(null));
					TraceRt.ViewExit();
					boardData = boardData2;
					if (!_boardInited)
					{
						num = 4;
						break;
					}
					goto IL_0022;
				}
				case 2:
					_hasSelected = (byte)(0) != 0;
					((StoreUpgradePanelBase)(this)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(ExprUtility.Multiply((-1691519837), (0))));
					((StoreUpgradePanel)(this)).RefreshInsufficientLevel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((StoreUpgradePanel)(this)).RefreshUpgradeButton();
					return;
				case 4:
					((BoardViewItem)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).Init((ChessBackUp)(null), (FeatureList)(null), (Button)(null), (Image)(null));
					((UnityEvent<ChessPiece>)(((SkillBoard)(((BoardViewItemBase)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).OnSelectChessChange)).AddListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(OnBoardSelectChess)));
					_boardInited = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0022;
				case 0:
					{
						((BoardViewItem)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).SetData((BoardData)(boardData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BattleBuildConf)(_battleConf), (ExprUtility.Multiply((-1691519837), (0))), (EBoardEditeMode)(1));
						((StoreUpgradePanel)(this)).ApplySelectOnlyBoard();
						((BoardViewItem)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).ClearSelected();
						_hasSelected = (byte)(0) != 0;
						((StoreUpgradePanelBase)(this)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(ExprUtility.Multiply((-1691519837), (0))));
						((StoreUpgradePanel)(this)).RefreshInsufficientLevel((((byte)(0))) != 0);
						((StoreUpgradePanel)(this)).RefreshUpgradeButton();
						return;
					}
					IL_0022:
					num = 0;
					break;
				}
			}
		}

		private void ApplySelectOnlyBoard()
		{
			((SkillBoard)(((BoardViewItemBase)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).TriggerCover((((byte)(1))) != 0, (cfg.Board.ECellType)(0), (ChessPiece)(null));
		}

		private void SelectChess(ChessSaveInfo chessInfo)
		{
			int num = 6;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					num = (_cardSwitching ? 7 : 0);
					break;
				case 7:
					num2 = 1;
					goto IL_00d6;
				case 1:
					if (_selectedChess.instanceID == chessInfo.instanceID)
					{
						num = 5;
						break;
					}
					goto IL_00c0;
				case 0:
					num2 = (_hasSelected ? 1 : 0);
					goto IL_00d6;
				case 5:
					flag = (byte)(0) != 0;
					goto IL_00c0;
				case 3:
					flag = (byte)num3 != 0;
					if (flag)
					{
						num = 2;
						break;
					}
					goto IL_00c0;
				case 2:
					if (_selectedChess.id == chessInfo.id)
					{
						num = 1;
						break;
					}
					goto IL_00c0;
				case 4:
					{
						_cardSwitching = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						((StoreUpgradePanel)(this)).ApplyChessPreview((chessInfo), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00d6:
					num3 = num2;
					num = 3;
					break;
					IL_00c0:
					num = 4;
					break;
				}
			}
		}

		private void ApplyChessPreview(ChessSaveInfo chessInfo, bool playEntrance, bool applyLayoutState = true, bool playSwitch = false)
		{
			int num = 2;
			cfg.Board.CChess cChess = default;
			StoreUpgradePanel storeUpgradePanel3 = default;
			int num11 = default;
			int num3 = default;
			int level = default;
			bool flag = default;
			int? num12 = default;
			int? num6 = default;
			FP? fP3 = default;
			int num5 = default;
			FP? fP2 = default;
			StoreUpgradePanel storeUpgradePanel = default;
			int num7 = default;
			while (true)
			{
				StoreUpgradePanel storeUpgradePanel2;
				int num9;
				int num13;
				int? num4;
				int num2;
				FP? fP;
				switch (num)
				{
				case 15:
					if (((cfg.Board.CChess)(cChess)).LevelList != null)
					{
						num = 22;
						break;
					}
					goto IL_0413;
				case 1:
					storeUpgradePanel2 = storeUpgradePanel3;
					num9 = 2;
					goto IL_050f;
				case 14:
					num13 = ((_saveData != null) ? 1 : 0);
					goto IL_051f;
				case 19:
				{
					int num10 = num11;
					if (num10 == 0)
					{
						num3 = num10;
						num = 21;
					}
					else
					{
						num3 = num10;
						num = 18;
					}
					break;
				}
				case 17:
					level = chessInfo.level;
					flag = ((StoreUpgradePanel)(this)).IsSelectedMaxLevel();
					if (applyLayoutState)
					{
						num = 12;
						break;
					}
					goto IL_0345;
				case 8:
					((ETTask)(((StoreUpgradePanel)(this)).PlaySelectPreviewAsync(((flag ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				case 16:
					num4 = _battleConf.TotalStar;
					goto IL_0559;
				case 5:
					((StoreUpgradePanel)(this)).RefreshInsufficientLevel(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((Item_ShopCoreCard)(((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_1)).SetData((chessInfo), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((_tabIndex == 0) ? 14 : 11);
					break;
				case 11:
					num13 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_051f;
				case 10:
					storeUpgradePanel2 = storeUpgradePanel3;
					num9 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_050f;
				case 12:
					if (!flag)
					{
						storeUpgradePanel3 = this;
						num = 10;
					}
					else
					{
						storeUpgradePanel3 = this;
						num = 1;
					}
					break;
				case 4:
					num12 = num6;
					((Tips_BattleFeature)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1)).SetData((chessInfo), (((byte)(0))) != 0, (fP3), (num12));
					((TMP_Text)(((StoreUpgradePanelBase)(this)).u_ComTxt_Num_1TextMeshProUGUI)).SetText((string)(level.ToString()), (((byte)(1))) != 0);
					if (!flag)
					{
						num = 3;
						break;
					}
					goto IL_0339;
				case 3:
				{
					ChessSaveInfo chessSaveInfo = new ChessSaveInfo
					{
						id = chessInfo.id,
						level = level + ExprUtility.Xor((-2097817526), (-2097817525)),
						instanceID = chessInfo.instanceID,
						bCommodity = chessInfo.bCommodity
					};
					((Item_ShopCoreCard)(((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_2)).SetData((chessSaveInfo), (((byte)(0))) != 0, (((byte)(0))) != 0);
					((Tips_BattleFeature)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_2)).SetData((chessSaveInfo), (((byte)(1))) != 0, (chessInfo), (fP3), (num12));
					((TMP_Text)(((StoreUpgradePanelBase)(this)).u_ComTxt_Num_2TextMeshProUGUI)).SetText((string)(chessSaveInfo.level.ToString()), (((byte)(1))) != 0);
					goto IL_0339;
				}
				case 13:
					((StoreUpgradePanel)(this)).SetPreviewScrollLinked(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((StoreUpgradePanel)(this)).RefreshUpgradeButton();
					if (!playEntrance)
					{
						return;
					}
					num = (playSwitch ? 9 : 8);
					break;
				case 0:
				{
					int num8 = num5;
					fP3 = fP2;
					num = ((num8 == 0) ? 20 : 16);
					break;
				}
				case 20:
					num4 = null;
					goto IL_0559;
				case 6:
					((StoreUpgradePanelBase)(storeUpgradePanel)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(num7));
					goto IL_0345;
				case 9:
					((ETTask)(((StoreUpgradePanel)(this)).PlayCardSwitchAsync(((flag ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				case 7:
					((StoreUpgradePanel)(this)).SetPreviewScrollLinked((((byte)(0))) != 0);
					_hasSelected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((StoreUpgradePanelBase)(this)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(0));
					((StoreUpgradePanel)(this)).RefreshInsufficientLevel((((byte)(0))) != 0);
					((StoreUpgradePanel)(this)).RefreshUpgradeButton();
					return;
				case 22:
					if (((cfg.Board.CChess)(cChess)).LevelList.Count == 0)
					{
						goto IL_0413;
					}
					num = 17;
					break;
				case 21:
					num2 = num3;
					fP = null;
					goto IL_0549;
				default:
					chessInfo = StoreUpgradePanel.AlignChessWithShop((chessInfo));
					_selectedChess = chessInfo;
					_hasSelected = (byte)(1) != 0;
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessInfo.id));
					if (cChess != null)
					{
						num = 15;
						break;
					}
					goto IL_0413;
				case 18:
					{
						num2 = num3;
						fP = (FP)(_battleConf.TotalCost);
						goto IL_0549;
					}
					IL_0549:
					fP2 = fP;
					num5 = num2;
					num = 0;
					break;
					IL_0559:
					num6 = num4;
					num = 4;
					break;
					IL_050f:
					num7 = num9;
					storeUpgradePanel = storeUpgradePanel2;
					num = 6;
					break;
					IL_0345:
					num = 5;
					break;
					IL_0339:
					num = 13;
					break;
					IL_0413:
					num = 7;
					break;
					IL_051f:
					num11 = num13;
					num = 19;
					break;
				}
			}
		}

		private void SetPreviewScrollLinked(bool linked)
		{
			int num = 1;
			Tips_BattleFeature tips_BattleFeature5 = default;
			Tips_BattleFeature tips_BattleFeature9 = default;
			Tips_BattleFeature tips_BattleFeature8 = default;
			Tips_BattleFeature tips_BattleFeature4 = default;
			Tips_BattleFeature tips_BattleFeature2 = default;
			object obj2 = default;
			Tips_BattleFeature tips_BattleFeature = default;
			object obj = default;
			while (true)
			{
				Tips_BattleFeature tips_BattleFeature6;
				object obj3;
				Tips_BattleFeature tips_BattleFeature7;
				object obj4;
				switch (num)
				{
				case 5:
					tips_BattleFeature6 = tips_BattleFeature5;
					obj3 = tips_BattleFeature9;
					goto IL_00ba;
				case 4:
					tips_BattleFeature6 = tips_BattleFeature5;
					obj3 = null;
					goto IL_00ba;
				case 2:
					tips_BattleFeature7 = tips_BattleFeature8;
					obj4 = null;
					goto IL_0091;
				case 6:
					tips_BattleFeature7 = tips_BattleFeature8;
					obj4 = tips_BattleFeature4;
					goto IL_0091;
				case 3:
				{
					((Tips_BattleFeature)(tips_BattleFeature2)).SetScrollPartner((Tips_BattleFeature)(obj2));
					Tips_BattleFeature tips_BattleFeature3 = tips_BattleFeature4;
					if (!linked)
					{
						tips_BattleFeature5 = tips_BattleFeature3;
						num = 4;
					}
					else
					{
						tips_BattleFeature5 = tips_BattleFeature3;
						num = 5;
					}
					continue;
				}
				case 0:
					{
						((Tips_BattleFeature)(tips_BattleFeature)).SetScrollPartner((Tips_BattleFeature)(obj));
						return;
					}
					IL_00ba:
					obj = obj3;
					tips_BattleFeature = tips_BattleFeature6;
					num = 0;
					continue;
					IL_0091:
					obj2 = obj4;
					tips_BattleFeature2 = tips_BattleFeature7;
					num = 3;
					continue;
				}
				tips_BattleFeature9 = ((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1;
				tips_BattleFeature4 = ((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_2;
				Tips_BattleFeature tips_BattleFeature10 = tips_BattleFeature9;
				if (!linked)
				{
					tips_BattleFeature8 = tips_BattleFeature10;
					num = 2;
				}
				else
				{
					tips_BattleFeature8 = tips_BattleFeature10;
					num = 6;
				}
			}
		}

		private void SettleOpenShow()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_showPlaying)
					{
						return;
					}
					break;
				case 0:
					_showPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((UIAnimationAdapter)(((StoreUpgradePanelBase)(this)).u_ComUIAnimationAdapter)).StopAll();
					((UIAnimationAdapter)(((StoreUpgradePanelBase)(this)).u_ComUIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (1908845755));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlayBlockedAsync>d__90))]
		private unsafe ETTask PlayBlockedAsync(List<ETTask> anims)
		{
			<PlayBlockedAsync>d__90 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.anims = anims;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private ETTask PlayEmptyShowAsync()
		{
			((StoreUpgradePanel)(this)).SettleOpenShow();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30141), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			return ((StoreUpgradePanel)(this)).PlayBlockedAsync((List<ETTask>)(new List<ETTask> { ((UIBase)(this)).PlayByCustomAnimEvent((string)("EmptyShow")) }));
		}

		private ETTask PlayCardSwitchAsync(bool isMax)
		{
			List<ETTask> list = default;
						goto __obf_state_206_default;
			__obf_state_206_default:
				((StoreUpgradePanel)(this)).SettleOpenShow();
				list = new List<ETTask>
				{
					((UIBase)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1)).PlayAnimation((string)("UI_Tips_BattleFeature_OriginalEffect_Show"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (0), (1913848805)),
					((UIBase)(this)).PlayByCustomAnimEvent((string)("ClickSwitch"))
				};
				if (!isMax)
				{
					goto __obf_state_206_1;
				}
				goto IL_011b;
			__obf_state_206_1:
				list.Add(((UIBase)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_2)).PlayAnimation((string)("UI_Tips_BattleFeature_UpgradeEffect_Show"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (0), (1913848805)));
				goto IL_011b;
			__obf_state_206_0:
				{
					return ((StoreUpgradePanel)(this)).PlayBlockedAsync((List<ETTask>)(list));
				}
			IL_011b:
				goto __obf_state_206_0;


		}

		private ETTask PlaySelectPreviewAsync(bool isMax)
		{
			int num = 8;
			List<ETTask> list4 = default;
			List<ETTask> list3 = default;
			StoreUpgradePanel storeUpgradePanel = default;
			List<ETTask> list = default;
			List<ETTask> list8 = default;
			List<ETTask> list9 = default;
			StoreUpgradePanel storeUpgradePanel3 = default;
			object obj = default;
			int num4 = default;
			while (true)
			{
				List<ETTask> list5;
				List<ETTask> list6;
				StoreUpgradePanel storeUpgradePanel2;
				string text;
				int num2;
				switch (num)
				{
				case 0:
					list5 = list4;
					list6 = list3;
					storeUpgradePanel2 = storeUpgradePanel;
					text = "UpgradeShow";
					goto IL_01a0;
				case 3:
					num2 = 20;
					goto IL_0172;
				case 2:
					list.Add(((StoreUpgradePanel)(this)).PlayRightTipsWithCardAsync());
					goto IL_0075;
				case 1:
				{
					List<ETTask> list7 = list8;
					list9.Add(((UIBase)(storeUpgradePanel3)).PlayByCustomAnimEvent((string)(obj)));
					list = list7;
					if (!isMax)
					{
						num = 2;
						break;
					}
					goto IL_0075;
				}
				default:
					((StoreUpgradePanel)(this)).SettleOpenShow();
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30142), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num = (isMax ? 3 : 6);
					break;
				case 5:
					list5 = list4;
					list6 = list3;
					storeUpgradePanel2 = storeUpgradePanel;
					text = "MaxLevelShow";
					goto IL_01a0;
				case 7:
				{
					int num3 = num4;
					List<ETTask> list2 = new List<ETTask> { ((UIBase)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1)).PlayAnimation((string)("UI_Tips_BattleFeature_OriginalEffect_Show"), (((byte)(0))) != 0, (num3), (((byte)(1))) != 0, (0), (1913848805)) };
					if (!isMax)
					{
						storeUpgradePanel = this;
						list3 = list2;
						list4 = list2;
						num = 0;
					}
					else
					{
						storeUpgradePanel = this;
						list3 = list2;
						list4 = list2;
						num = 5;
					}
					break;
				}
				case 6:
					num2 = ExprUtility.Add((2138361805), (-2138361779));
					goto IL_0172;
				case 4:
					{
						return ((StoreUpgradePanel)(this)).PlayBlockedAsync((List<ETTask>)(list));
					}
					IL_0075:
					num = 4;
					break;
					IL_0172:
					num4 = num2;
					num = 7;
					break;
					IL_01a0:
					obj = text;
					storeUpgradePanel3 = storeUpgradePanel2;
					list9 = list6;
					list8 = list5;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayRightTipsWithCardAsync>d__94))]
		private unsafe ETTask PlayRightTipsWithCardAsync()
		{
			<PlayRightTipsWithCardAsync>d__94 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayConfirmAnimAsync>d__95))]
		private unsafe ETTask PlayConfirmAnimAsync(bool reachMax)
		{
			<PlayConfirmAnimAsync>d__95 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.reachMax = reachMax;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyLeftFlashLevel()
		{
			int num = 0;
			ChessSaveInfo chessSaveInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					chessSaveInfo = (_selectedChess = StoreUpgradePanel.AlignChessWithShop((_selectedChess)));
					_hasSelected = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((Item_ShopCoreCard)(((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_1)).SetData((chessSaveInfo), (((byte)(0))) != 0, (((byte)(0))) != 0);
					if (((StoreUpgradePanel)(this)).IsSelectedMaxLevel())
					{
						break;
					}
					return;
				case 1:
					((StoreUpgradePanel)(this)).ApplyCurrentEffect((chessSaveInfo));
					return;
				}
				num = 1;
			}
		}

		private void ApplyMiddleFlashLevel()
		{
			int level = default;
						goto __obf_state_207_default;
			__obf_state_207_2:
				((TMP_Text)(((StoreUpgradePanelBase)(this)).u_ComTxt_Num_1TextMeshProUGUI_1)).SetText((string)(level.ToString()), (((byte)(1))) != 0);
				((TMP_Text)(((StoreUpgradePanelBase)(this)).u_ComTxt_Num_2TextMeshProUGUI_1)).SetText((string)((level + (1)).ToString()), (((byte)(1))) != 0);
				return;
			__obf_state_207_0:
				((TMP_Text)(((StoreUpgradePanelBase)(this)).u_ComTxt_Num_2TextMeshProUGUI)).SetText((string)((level + ExprUtility.Xor((-2097817526), (-2097817525))).ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_0082;
			__obf_state_207_3:
				if (((GameObject)(((UnityEngine.Component)(((StoreUpgradePanelBase)(this)).u_ComInsufficientLevelRectTransform)).gameObject)).activeSelf)
				{
					goto __obf_state_207_2;
				}
				return;
			__obf_state_207_default:
				{
					level = _selectedChess.level;
					((TMP_Text)(((StoreUpgradePanelBase)(this)).u_ComTxt_Num_1TextMeshProUGUI)).SetText((string)(level.ToString()), (((byte)(1))) != 0);
					if (!((StoreUpgradePanel)(this)).IsSelectedMaxLevel())
					{
						goto __obf_state_207_0;
					}
					goto IL_0082;
				}
			IL_0082:
				goto __obf_state_207_3;


		}

		private unsafe void ApplyRightFlashLevel()
		{
			int num = 1;
			FP? fP = default;
			int? num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((StoreUpgradePanel)(this)).IsSelectedMaxLevel())
					{
						return;
					}
					break;
				case 0:
				{
					ChessSaveInfo selectedChess = _selectedChess;
					ChessSaveInfo chessSaveInfo = new ChessSaveInfo
					{
						id = selectedChess.id,
						level = selectedChess.level + (1),
						instanceID = selectedChess.instanceID,
						bCommodity = selectedChess.bCommodity
					};
					((Item_ShopCoreCard)(((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_2)).SetData((chessSaveInfo), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((StoreUpgradePanel)(this)).ReadPreviewBoard(out fP, out num2);
					((Tips_BattleFeature)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1)).SetData((selectedChess), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (fP), (num2));
					((Tips_BattleFeature)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_2)).SetData((chessSaveInfo), (((byte)(1))) != 0, (selectedChess), (fP), (num2));
					return;
				}
				}
				num = 0;
			}
		}

		private unsafe void ApplyCurrentEffect(ChessSaveInfo chess)
		{
			FP? fP = default;
			int? num = default;
			((StoreUpgradePanel)(this)).ReadPreviewBoard(out fP, out num);
			((Tips_BattleFeature)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1)).SetData((chess), (((byte)(0))) != 0, (fP), (num));
		}

		private void ReadPreviewBoard(out FP? totalLogic, out int? totalStar)
		{
			int num = 5;
			ref int? reference5 = default;
			bool flag = default;
			int num5 = default;
			ref FP? reference3 = default;
			ref FP? reference6 = default;
			FP? fP2 = default;
			ref int? reference = default;
			int? num2 = default;
			while (true)
			{
				ref int? reference4;
				int? num4;
				int num3;
				ref FP? reference2;
				FP? fP;
				switch (num)
				{
				case 1:
					reference4 = ref reference5;
					num4 = null;
					goto IL_013c;
				case 8:
					flag = (byte)num5 != 0;
					if (!flag)
					{
						reference3 = ref totalLogic;
						num = 7;
					}
					else
					{
						reference3 = ref totalLogic;
						num = 9;
					}
					break;
				case 6:
					num3 = ((_saveData != null) ? 1 : 0);
					goto IL_00ec;
				default:
					num = ((_tabIndex != 0) ? 2 : 6);
					break;
				case 7:
					reference2 = ref reference3;
					fP = null;
					goto IL_0113;
				case 3:
					reference6 = fP2;
					if (!flag)
					{
						reference5 = ref totalStar;
						num = 1;
					}
					else
					{
						reference5 = ref totalStar;
						num = 0;
					}
					break;
				case 0:
					reference4 = ref reference5;
					num4 = _battleConf.TotalStar;
					goto IL_013c;
				case 9:
					reference2 = ref reference3;
					fP = (FP)(_battleConf.TotalCost);
					goto IL_0113;
				case 2:
					num3 = 0;
					goto IL_00ec;
				case 4:
					{
						reference = num2;
						return;
					}
					IL_00ec:
					num5 = num3;
					num = 8;
					break;
					IL_0113:
					fP2 = fP;
					reference6 = ref reference2;
					num = 3;
					break;
					IL_013c:
					num2 = num4;
					reference = ref reference4;
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitAnimFrames>d__101))]
		private unsafe static ETTask WaitAnimFrames(int frameCount)
		{
			<WaitAnimFrames>d__101 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.frameCount = frameCount;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int CompareBagCard(ChessSaveInfo chessA, ChessSaveInfo chessB)
		{
			int num = 9;
			int num5 = default;
			int num3 = default;
			cfg.Board.CChess cChess2 = default;
			int num4 = default;
			int num7 = default;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				int num6;
				int num2;
				switch (num)
				{
				case 0:
					return 1;
				case 7:
					num5 = num3;
					num = ((cChess2 != null) ? 2 : 6);
					continue;
				case 3:
					num4 = num7;
					num = ((num5 == num4) ? 5 : 4);
					continue;
				case 2:
					num6 = (int)((cfg.Board.CChess)(cChess2)).Rarity;
					goto IL_0195;
				case 1:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessA.id));
					cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessB.id));
					num = ((cChess != null) ? 8 : 10);
					continue;
				case 6:
					num6 = 0;
					goto IL_0195;
				case 4:
					return ExprUtility.Subtract((num4), (num5));
				case 8:
					num2 = (int)((cfg.Board.CChess)(cChess)).Rarity;
					goto IL_0187;
				case 10:
					num2 = 0;
					goto IL_0187;
				case 5:
					{
						return chessA.id - chessA.id;
					}
					IL_0187:
					num3 = num2;
					num = 7;
					continue;
					IL_0195:
					num7 = num6;
					num = 3;
					continue;
				}
				bool flag = ((StoreUpgradePanel)(this)).IsEquipped((chessA));
				bool flag2 = ((StoreUpgradePanel)(this)).IsEquipped((chessB));
				if (flag == flag2)
				{
					num = 1;
					continue;
				}
				if (!flag2)
				{
					return -1;
				}
				num = 0;
			}
		}

		private bool IsEquipped(ChessSaveInfo chessInfo)
		{
			int num = 12;
			int num3 = default;
			int num2 = default;
			BoardInfo boardInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 14:
					if (num3 >= _saveData.boardList.Count)
					{
						goto IL_0076;
					}
					goto IL_00f0;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0160;
				case 5:
					if (_saveData.boardList != null)
					{
						num = 3;
						break;
					}
					goto IL_0266;
				case 4:
					if (_saveData != null)
					{
						num = 5;
						break;
					}
					goto IL_0266;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f0;
				default:
					num = ((chessInfo.instanceID <= 0) ? 10 : 4);
					break;
				case 3:
					if (_saveData.boardList.Count == 0)
					{
						goto IL_0266;
					}
					num = 1;
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 16:
					boardInfo = _saveData.boardList[num3];
					num = ((boardInfo.ChessData == null) ? 6 : 15);
					break;
				case 1:
					num3 = _saveData.selectBoardIdx;
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						break;
					}
					goto IL_0076;
				case 15:
					num2 = 0;
					goto IL_0160;
				case 9:
					num = ((boardInfo.ChessData[num2].info.instanceID == chessInfo.instanceID) ? 0 : 8);
					break;
				case 7:
					num = ((num2 >= boardInfo.ChessData.Count) ? 13 : 9);
					break;
				case 13:
					{
						return (byte)(0) != 0;
					}
					IL_00f0:
					num = 16;
					break;
					IL_0266:
					num = 2;
					break;
					IL_0160:
					num = 7;
					break;
					IL_0076:
					num = 11;
					break;
				}
			}
		}

		private void OnBagItemRenderer(int index, ChessSaveInfo data, Item_ShopCoreCard item, bool select)
		{
			((Item_ShopCoreCard)(item)).SetData((data), ((select ? ((byte)1) : ((byte)0))) != 0, ((((StoreUpgradePanel)(this)).IsEquipped((data)) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ApplyLocalUpgrade(int instanceId, int chessId, int oldLevel)
		{
			ChessBoardData chessBoardData2 = default;
			int num4 = default;
			ChessBoardData chessBoardData = default;
			bool flag = default;
			BoardInfo boardInfo = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_208_default;
			__obf_state_208_7:
				{
					ChessSaveInfo info = chessBoardData2.info;
					info.level += ExprUtility.Xor((-2097817526), (-2097817525));
					ChessBoardData chessBoardData3 = chessBoardData2;
					ChessSaveInfo info2 = info;
					TraceRt.ViewDirect((1215354603 ^ 0x516F63E3));
					chessBoardData3.info = info2;
					goto IL_01d9;
				}
			__obf_state_208_12:
				num4 = ExprUtility.Add((num4), (1));
				goto IL_01cd;
			__obf_state_208_17:
				{
					ChessSaveInfo info3 = chessBoardData.info;
					info3.level += 1;
					ChessBoardData chessBoardData4 = chessBoardData;
					ChessSaveInfo info4 = info3;
					TraceRt.ViewDirect((ExprUtility.Add((866756661), (-673470995))));
					chessBoardData4.info = info4;
					flag = (byte)(1) != 0;
					goto IL_0152;
				}
			__obf_state_208_16:
				if (num4 >= boardInfo.ChessData.Count)
				{
					if (!flag)
					{
						goto __obf_state_208_13;
					}
					goto IL_01d9;
				}
				goto __obf_state_208_18;
			__obf_state_208_2:
				if (chessBoardData.info.instanceID == instanceId)
				{
					goto __obf_state_208_17;
				}
				goto IL_0152;
			__obf_state_208_default:
				if (_saveData == null)
				{
					return;
				}
				goto __obf_state_208_3;
			__obf_state_208_15:
				num2 += 1;
				goto IL_005f;
			__obf_state_208_1:
				if (chessBoardData2.info.id == chessId)
				{
					goto __obf_state_208_6;
				}
				goto IL_036b;
			__obf_state_208_14:
				if (num2 < _saveData.boardList.Count)
				{
					goto __obf_state_208_11;
				}
				return;
			__obf_state_208_10:
				chessBoardData2 = boardInfo.ChessData[num3];
				if (chessBoardData2 != null)
				{
					goto __obf_state_208_1;
				}
				goto IL_036b;
			__obf_state_208_3:
				StoreUpgradePanel.BumpChessList((List<ChessSaveInfo>)(_saveData.allChess), (instanceId), (chessId), (oldLevel));
				if (_saveData.boardList == null)
				{
					return;
				}
				goto __obf_state_208_8;
			__obf_state_208_6:
				if (chessBoardData2.info.level == oldLevel)
				{
					goto __obf_state_208_7;
				}
				goto IL_036b;
			__obf_state_208_11:
				boardInfo = _saveData.boardList[num2];
				if (boardInfo.ChessData != null)
				{
					goto __obf_state_208_4;
				}
				goto IL_01d9;
			__obf_state_208_4:
				flag = (byte)(0) != 0;
				num4 = 0;
				goto IL_01cd;
			__obf_state_208_18:
				chessBoardData = boardInfo.ChessData[num4];
				if (chessBoardData != null)
				{
					goto __obf_state_208_2;
				}
				goto IL_0152;
			__obf_state_208_13:
				num3 = 0;
				goto IL_0280;
			__obf_state_208_5:
				if (num3 < boardInfo.ChessData.Count)
				{
					goto __obf_state_208_10;
				}
				goto IL_01d9;
			__obf_state_208_0:
				num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0280;
			__obf_state_208_8:
				{
					num2 = 0;
					goto IL_005f;
				}
			IL_0152:
				goto __obf_state_208_12;
			IL_0280:
				goto __obf_state_208_5;
			IL_01cd:
				goto __obf_state_208_16;
			IL_01d9:
				goto __obf_state_208_15;
			IL_036b:
				goto __obf_state_208_0;
			IL_005f:
				goto __obf_state_208_14;


		}

		private static void BumpChessList(List<ChessSaveInfo> list, int instanceId, int chessId, int oldLevel)
		{
			if (list == null)
			{
				return;
			}
			int num3 = default;
			bool flag = default;
			ChessSaveInfo value2 = default;
			int num2 = default;
			ChessSaveInfo value = default;
						goto __obf_state_209_default;
			__obf_state_209_0:
				if (num3 < list.Count)
				{
					goto __obf_state_209_4;
				}
				if (!flag)
				{
					goto __obf_state_209_7;
				}
				return;
			__obf_state_209_1:
				num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_01bb;
			__obf_state_209_4:
				value2 = list[num3];
				if (value2.instanceID == instanceId)
				{
					goto __obf_state_209_9;
				}
				goto IL_017c;
			__obf_state_209_8:
				if (num2 >= list.Count)
				{
					return;
				}
				goto __obf_state_209_2;
			__obf_state_209_9:
				value2.level += ExprUtility.Xor((-2097817526), (-2097817525));
				list[num3] = value2;
				flag = (byte)(1) != 0;
				goto IL_017c;
			__obf_state_209_default:
				flag = (byte)(0) != 0;
				num3 = 0;
				goto IL_01bb;
			__obf_state_209_3:
				value.level += 1;
				list[num2] = value;
				return;
			__obf_state_209_7:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00af;
			__obf_state_209_2:
				value = list[num2];
				if (value.id == chessId)
				{
					goto __obf_state_209_5;
				}
				goto IL_0044;
			__obf_state_209_5:
				if (value.level == oldLevel)
				{
					goto __obf_state_209_3;
				}
				goto IL_0044;
			__obf_state_209_10:
				{
					num2 += 1;
					goto IL_00af;
				}
			IL_017c:
				goto __obf_state_209_1;
			IL_0044:
				goto __obf_state_209_10;
			IL_00af:
				goto __obf_state_209_8;
			IL_01bb:
				goto __obf_state_209_0;


		}

		private void RefreshAfterUpgrade(int instanceId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_tabIndex == 0) ? 1 : 2);
					break;
				case 1:
					((StoreUpgradePanel)(this)).RefreshCoreBoxKeepSelect((instanceId));
					return;
				case 2:
					((StoreUpgradePanel)(this)).RefreshBagKeepSelect((instanceId));
					return;
				}
			}
		}

		private void RefreshBagKeepSelect(int instanceId)
		{
			int num = 5;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((StoreUpgradePanelBase)(this)).ApplyStateTabState((StoreUpgradePanelBase.ETabState)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((StoreUpgradePanel)(this)).FillFeatureBagList();
					num2 = -1;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0163;
				case 2:
					num = ((num2 < 0) ? 7 : 0);
					break;
				case 3:
					num3 += 1;
					goto IL_0163;
				case 7:
					((YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>)(_bagLoop)).ClearSelect((((byte)(1))) != 0);
					((YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>)(_bagLoop)).SetDataRefresh((IList<ChessSaveInfo>)(_bagList));
					_hasSelected = (byte)(0) != 0;
					((StoreUpgradePanelBase)(this)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(0));
					((StoreUpgradePanel)(this)).RefreshInsufficientLevel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((StoreUpgradePanel)(this)).RefreshUpgradeButton();
					return;
				case 6:
					if (num3 < _bagList.Count)
					{
						num = 4;
						break;
					}
					goto IL_00a1;
				case 4:
					num = ((_bagList[num3].instanceID != instanceId) ? 3 : 1);
					break;
				case 1:
					num2 = num3;
					goto IL_00a1;
				case 0:
					{
						((YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>)(_bagLoop)).ClearSelect((((byte)(1))) != 0);
						((YIUILoopScroll<ChessSaveInfo, Item_ShopCoreCard>)(_bagLoop)).SetDataRefresh((IList<ChessSaveInfo>)(_bagList), (num2));
						((StoreUpgradePanel)(this)).ApplyChessPreview((_bagList[num2]), (((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)(0))) != 0);
						return;
					}
					IL_00a1:
					num = 2;
					break;
					IL_0163:
					num = 6;
					break;
				}
			}
		}

		private void RefreshCoreBoxKeepSelect(int instanceId)
		{
			int num = 4;
			ChessPiece chessPiece = default;
			int num2 = default;
			List<ChessPiece> chessList = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			BoardData boardData = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((BoardViewItem)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).Init((ChessBackUp)(null), (FeatureList)(null), (Button)(null), (Image)(null));
					((UnityEvent<ChessPiece>)(((SkillBoard)(((BoardViewItemBase)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).OnSelectChessChange)).AddListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(OnBoardSelectChess)));
					_boardInited = (byte)(1) != 0;
					goto IL_003f;
				case 0:
					((SkillBoard)(((BoardViewItemBase)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).SetSelectedChess((ChessPiece)(chessPiece));
					((StoreUpgradePanel)(this)).ApplyChessPreview((((ChessPiece)(chessPiece)).confInfo), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					return;
				case 3:
					num = ((num2 < chessList.Count) ? 10 : 2);
					break;
				case 5:
					_hasSelected = (byte)(0) != 0;
					((StoreUpgradePanelBase)(this)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(0));
					((StoreUpgradePanel)(this)).RefreshInsufficientLevel((((byte)(0))) != 0);
					((StoreUpgradePanel)(this)).RefreshUpgradeButton();
					return;
				case 9:
					if (((ChessPiece)(chessPiece)).confInfo.instanceID == instanceId)
					{
						num = 0;
						break;
					}
					goto IL_0316;
				case 10:
					chessPiece = chessList[num2];
					if (!(UnityEngine.Object)(chessPiece) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0316;
				case 8:
				{
					teamExtraBuildData = ((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>())).GetTeamExtraBuildData((((byte)(1))) != 0);
					TeamSaveData saveData = _saveData;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = teamExtraBuildData;
					TraceRt.ViewEnter((249590333));
					BoardData boardData2 = ((TeamSaveData)(saveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData2), (BoardData)(null));
					TraceRt.ViewExit();
					boardData = boardData2;
					if (!_boardInited)
					{
						num = 7;
						break;
					}
					goto IL_003f;
				}
				default:
					((StoreUpgradePanelBase)(this)).ApplyStateTabState((StoreUpgradePanelBase.ETabState)(0));
					num = ((_saveData != null) ? 8 : 5);
					break;
				case 1:
					((BoardViewItem)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).SetData((BoardData)(boardData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BattleBuildConf)(_battleConf), (0), (EBoardEditeMode)(1));
					((StoreUpgradePanel)(this)).ApplySelectOnlyBoard();
					chessList = ((BoardViewItemBase)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard.ChessList;
					num2 = 0;
					goto IL_00b2;
				case 6:
					num2 += 1;
					goto IL_00b2;
				case 2:
					{
						((BoardViewItem)(((StoreUpgradePanelBase)(this)).u_UIBoardViewItem)).ClearSelected();
						_hasSelected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						((StoreUpgradePanelBase)(this)).ApplyStateUpgrade((StoreUpgradePanelBase.EUpgrade)(0));
						((StoreUpgradePanel)(this)).RefreshInsufficientLevel((((byte)(0))) != 0);
						((StoreUpgradePanel)(this)).RefreshUpgradeButton();
						return;
					}
					IL_00b2:
					num = 3;
					break;
					IL_003f:
					num = 1;
					break;
					IL_0316:
					num = 6;
					break;
				}
			}
		}
	}
}
