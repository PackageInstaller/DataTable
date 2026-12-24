namespace VGame.YIUI.MatchCommissionSettlement
{
	[PanelEvent]
	public sealed class MatchCommissionSettlementPanel : MatchCommissionSettlementPanelBase, IYIUIOpen<CommissionSettlementPreviewReward>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchCommissionSettlementPanel <>4__this;

			public CommissionSettlementPreviewReward reward;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchCommissionSettlementPanel matchCommissionSettlementPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<Dictionary<int, Item_AssistCardData>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<Dictionary<int, Item_AssistCardData>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						default:
							matchCommissionSettlementPanel.commissionReward = reward;
							eTTask = ((ETTask<Dictionary<int, Item_AssistCardData>>)(((MatchCommissionSettlementPanel)(matchCommissionSettlementPanel)).QueryOwnedAssistCards())).GetAwaiter();
							if (!((ETTask<Dictionary<int, Item_AssistCardData>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00bb;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								Dictionary<int, Item_AssistCardData> dictionary = ((ETTask<Dictionary<int, Item_AssistCardData>>)(eTTask)).GetResult();
								((MatchCommissionSettlementPanelBase)(matchCommissionSettlementPanel)).ApplyStateViewChange((MatchCommissionSettlementPanelBase.EViewChange)(1));
								((MatchCommissionSettlementPanel)(matchCommissionSettlementPanel)).RefreshAssistCards((Dictionary<int, Item_AssistCardData>)(dictionary));
								((MatchCommissionSettlementPanel)(matchCommissionSettlementPanel)).RefreshMatchRecordItems();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00bb:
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
		private struct <OpenRecordInherit>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchCommissionSettlementPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchCommissionSettlementPanel matchCommissionSettlementPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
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
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00be;
						default:
						{
							CultivationInheritSourceData cultivationInheritSourceData = ((MatchCommissionSettlementPanel)(matchCommissionSettlementPanel)).BuildCommissionInheritSource();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<ReflectionCardInheritPanel, CultivationInheritSourceData>((CultivationInheritSourceData)(cultivationInheritSourceData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00be;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00be:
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
		private struct <QueryOwnedAssistCards>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Dictionary<int, Item_AssistCardData>> <>t__builder;

			private Dictionary<int, Item_AssistCardData> <owned>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Dictionary<int, Item_AssistCardData> dictionary;
				try
				{
					int num2 = ((num != 0) ? 12 : 2);
					NetworkResult<ZoneAssistCardInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneAssistCardInfoResp>> eTTask = default;
					int num3 = default;
					ZoneAssistCardCardInfo zoneAssistCardCardInfo = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 0;
								continue;
							}
							goto IL_01ce;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Dictionary<int, Item_AssistCardData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							if (((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info)).CardList != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_01ce;
						case 10:
							num2 = ((num3 >= ((RepeatedField<ZoneAssistCardCardInfo>)(((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info)).CardList)).Count) ? 5 : 14);
							continue;
						case 11:
							Log.LogError((string)("[赛事委托结算]拉取协议卡背包失败，协议卡不显示"));
							dictionary = <owned>5__2;
							break;
						case 1:
							<owned>5__2[((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).Id] = ServerDataConverter.GetAssistCardData((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo));
							goto IL_0173;
						case 13:
							num3 = ExprUtility.Add((num3), (1));
							goto IL_0316;
						case 7:
							num3 = 0;
							goto IL_0316;
						case 0:
							if (((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_01ce;
						default:
						{
							<owned>5__2 = new Dictionary<int, Item_AssistCardData>();
							ZoneAssistCardInfoReq zoneAssistCardInfoReq = new ZoneAssistCardInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardInfoResp>(((uint)(51429377)), (IMsg)(zoneAssistCardInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0116;
						}
						case 3:
							if (((ZoneAssistCardCardInfo)(zoneAssistCardCardInfo)).Id > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0173;
						case 6:
							if (((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_01ce;
						case 14:
							zoneAssistCardCardInfo = ((RepeatedField<ZoneAssistCardCardInfo>)(((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info)).CardList))[(num3)];
							if (zoneAssistCardCardInfo != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0173;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 5:
							{
								dictionary = <owned>5__2;
								break;
							}
							IL_0116:
							num2 = 8;
							continue;
							IL_01ce:
							num2 = 11;
							continue;
							IL_0316:
							num2 = 10;
							continue;
							IL_0173:
							num2 = 13;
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
					<owned>5__2 = null;
					((ETAsyncTaskMethodBuilder<Dictionary<int, Item_AssistCardData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<owned>5__2 = null;
				((ETAsyncTaskMethodBuilder<Dictionary<int, Item_AssistCardData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Dictionary<int, Item_AssistCardData>)(dictionary));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Dictionary<int, Item_AssistCardData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private CommissionSettlementPreviewReward commissionReward;

		private readonly List<Item_Reward_Item> matchRecordItems = new List<Item_Reward_Item>();

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_Reward_AssistCard.prefab");
			lstRes.Add("VGameUI/MatchCommissionSettlement/Prefabs/DependentRes/Item_Reward_Item.prefab");
		}

		protected override void Initialize()
		{
			((Btn_Common_Big)(((MatchCommissionSettlementPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("前往记录心得"));
			((Btn_Common_Big)(((MatchCommissionSettlementPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickGoRecord)));
			((Btn_Common_Big)(((MatchCommissionSettlementPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((30008));
		}

		protected override void OnDestroy()
		{
			((Btn_Common_Big)(((MatchCommissionSettlementPanelBase)(this)).u_UIBtn_Common_Big)).RemoveBtnAction((UnityAction)(new UnityAction(OnClickGoRecord)));
			commissionReward = null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		public unsafe ETTask<bool> OnOpen(CommissionSettlementPreviewReward reward)
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.reward = reward;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickGoRecord()
		{
			((ETTask)(((MatchCommissionSettlementPanel)(this)).OpenRecordInherit())).Coroutine();
		}

		private void RefreshAssistCards(Dictionary<int, Item_AssistCardData> ownedCards)
		{
			int num = 4;
			int num3 = default;
			List<int> list = default;
			Item_AssistCardData value = default;
			Item_Reward_AssistCard item_Reward_AssistCard = default;
			int num4 = default;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num5;
				switch (num)
				{
				case 11:
					num = ((num3 >= ((MatchCommissionSettlementPanelBase)(this)).Item_Reward_AssistCardList.Count) ? 5 : 8);
					break;
				case 6:
					ownedCards.TryGetValue(list[num3], out value);
					goto IL_017a;
				case 10:
					((GameObject)(item_Reward_AssistCard.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Item_Reward_AssistCard)(item_Reward_AssistCard)).UpdateData((Item_AssistCardData)(value), (Item_AssistCardData)(MatchCommissionSettlementPanel.BuildUpgradedAssistCard((Item_AssistCardData)(value), (num4))), (((byte)(0))) != 0);
					goto IL_021d;
				case 12:
					((GameObject)(item_Reward_AssistCard.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_021d;
				case 9:
					gameObject2 = gameObject3;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0269;
				case 1:
					value = null;
					if (list != null)
					{
						num = 2;
						break;
					}
					goto IL_017a;
				case 8:
					item_Reward_AssistCard = ((MatchCommissionSettlementPanelBase)(this)).Item_Reward_AssistCardList[num3];
					if (item_Reward_AssistCard != null)
					{
						num = 1;
						break;
					}
					goto IL_021d;
				case 7:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0229;
				case 5:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(((MatchCommissionSettlementPanelBase)(this)).u_ComImg_LineRectTransform)).gameObject;
					if (list != null)
					{
						gameObject3 = gameObject4;
						num = 3;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 9;
					}
					break;
				}
				default:
					list = ((MatchCommissionSettlementPanel)(this)).GetAssistCardIds();
					num4 = ((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).ApplyProtocolCardExpGainBoost((((CommissionSettlementPreviewReward)(commissionReward)).AssistExp));
					num3 = 0;
					goto IL_0229;
				case 3:
					gameObject2 = gameObject3;
					num5 = ((list.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0269;
				case 2:
					if (num3 < list.Count && ownedCards != null)
					{
						num = 6;
						break;
					}
					goto IL_017a;
				case 0:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_021d:
					num = 7;
					break;
					IL_0229:
					num = 11;
					break;
					IL_017a:
					num = ((value != null) ? 10 : 12);
					break;
					IL_0269:
					num2 = num5;
					gameObject = gameObject2;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<QueryOwnedAssistCards>d__8))]
		private unsafe ETTask<Dictionary<int, Item_AssistCardData>> QueryOwnedAssistCards()
		{
			<QueryOwnedAssistCards>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Dictionary<int, Item_AssistCardData>>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Dictionary<int, Item_AssistCardData>>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<Dictionary<int, Item_AssistCardData>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static Item_AssistCardData BuildUpgradedAssistCard(Item_AssistCardData origin, int addExp)
		{
			int num = 6;
			CAssistUpgrad cAssistUpgrad = default;
			int num6 = default;
			CAssistConf cAssistConf = default;
			Item_AssistCardData item_AssistCardData2 = default;
			int num7 = default;
			Item_AssistCardData item_AssistCardData4 = default;
			int num3 = default;
			int num4 = default;
			Item_AssistCardData item_AssistCardData = default;
			int exp = default;
			while (true)
			{
				int num5;
				Item_AssistCardData item_AssistCardData3;
				int num2;
				switch (num)
				{
				case 8:
					cAssistUpgrad = AssistCardCfgHelper.GetAssistUpgradeConf((origin.id), (num6 + (1)));
					if (cAssistUpgrad != null)
					{
						num = 10;
						break;
					}
					goto IL_00e5;
				case 1:
					num5 = ((CAssistConf)(cAssistConf)).MaxLevel;
					goto IL_01d7;
				case 2:
				{
					item_AssistCardData2.level = num6;
					Item_AssistCardData item_AssistCardData5 = item_AssistCardData2;
					if (num6 < num7)
					{
						item_AssistCardData4 = item_AssistCardData5;
						num = 12;
					}
					else
					{
						item_AssistCardData4 = item_AssistCardData5;
						num = 5;
					}
					break;
				}
				case 14:
					num6 = origin.level;
					num3 = origin.exp + addExp;
					goto IL_0161;
				case 7:
					if (addExp > 0)
					{
						num = 3;
						break;
					}
					goto IL_019e;
				case 9:
					if (num6 >= num7)
					{
						goto IL_00e5;
					}
					num = 8;
					break;
				case 0:
					num5 = origin.level;
					goto IL_01d7;
				case 13:
					num7 = num4;
					if (origin.level < num7)
					{
						num = 14;
						break;
					}
					return item_AssistCardData2;
				case 11:
					num3 -= ((CAssistUpgrad)(cAssistUpgrad)).Exp;
					num6 += 1;
					goto IL_0161;
				case 10:
					if (num3 >= ((CAssistUpgrad)(cAssistUpgrad)).Exp)
					{
						num = 11;
						break;
					}
					goto IL_00e5;
				case 5:
					item_AssistCardData3 = item_AssistCardData4;
					num2 = 0;
					goto IL_0201;
				default:
					item_AssistCardData2 = MatchCommissionSettlementPanel.CopyAssistCard((Item_AssistCardData)(origin));
					if (origin != null)
					{
						num = 7;
						break;
					}
					goto IL_019e;
				case 3:
					cAssistConf = AssistCardCfgHelper.GetAssistConf((origin.id));
					num = ((cAssistConf == null) ? 0 : 1);
					break;
				case 12:
					item_AssistCardData3 = item_AssistCardData4;
					num2 = num3;
					goto IL_0201;
				case 4:
					{
						item_AssistCardData.exp = exp;
						return item_AssistCardData2;
					}
					IL_01d7:
					num4 = num5;
					num = 13;
					break;
					IL_0161:
					num = 9;
					break;
					IL_0201:
					exp = num2;
					item_AssistCardData = item_AssistCardData3;
					num = 4;
					break;
					IL_00e5:
					num = 2;
					break;
					IL_019e:
					return item_AssistCardData2;
				}
			}
		}

		private static Item_AssistCardData CopyAssistCard(Item_AssistCardData source)
		{
			if (source == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => new Item_AssistCardData
				{
					id = source.id,
					level = source.level,
					exp = source.exp,
					star = source.star,
					rarity = source.rarity,
					isHave = source.isHave,
					EquipCostEnergy = source.EquipCostEnergy
				}, 
			};
		}

		private void RefreshMatchRecordItems()
		{
			int num = 1;
			int num3 = default;
			Item_Reward_Item item_Reward_Item = default;
			int num2 = default;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((GameObject)(matchRecordItems[num3].OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num3 += 1;
					goto IL_00a6;
				case 4:
					item_Reward_Item = matchRecordItems[num2];
					goto IL_00e6;
				case 8:
					num2 += 1;
					goto IL_007e;
				case 7:
					num = ((num3 >= matchRecordItems.Count) ? 9 : 5);
					break;
				case 6:
					num = ((num2 < list.Count) ? 10 : 2);
					break;
				case 3:
					((GameObject)(item_Reward_Item.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Item_Reward_Item)(item_Reward_Item)).SetMatchRecordData((1002000003), (list[num2]));
					goto IL_01ad;
				default:
					list = ((MatchCommissionSettlementPanel)(this)).GetMatchRecordCounts();
					num2 = 0;
					goto IL_007e;
				case 0:
					item_Reward_Item = YIUIFactory.Instantiate<Item_Reward_Item>((RectTransform)(((MatchCommissionSettlementPanelBase)(this)).u_ComContentRectTransform));
					matchRecordItems.Add(item_Reward_Item);
					goto IL_00e6;
				case 2:
					num3 = list.Count;
					goto IL_00a6;
				case 10:
					num = ((num2 >= matchRecordItems.Count) ? 0 : 4);
					break;
				case 9:
					{
						((MatchCommissionSettlementPanel)(this)).ApplyItemListLayout((list.Count));
						return;
					}
					IL_007e:
					num = 6;
					break;
					IL_00e6:
					if (item_Reward_Item != null)
					{
						num = 3;
						break;
					}
					goto IL_01ad;
					IL_00a6:
					num = 7;
					break;
					IL_01ad:
					num = 8;
					break;
				}
			}
		}

		private void ApplyItemListLayout(int itemCount)
		{
			int num = 2;
			float num2 = default;
			float y = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((itemCount <= (1)) ? 3 : 0);
					break;
				case 3:
					num2 = -2096020682;
					y = -2096020682;
					goto IL_0098;
				case 0:
					num = ((itemCount != 2) ? 4 : 5);
					break;
				case 5:
					num2 = -749748931;
					y = -2096020682;
					goto IL_0098;
				case 4:
					num2 = -749748931;
					y = 137002197;
					goto IL_0098;
				case 1:
					{
						((LayoutElement)(((MatchCommissionSettlementPanelBase)(this)).u_ComItemListLayoutElement)).minWidth = (num2);
						Vector2 vector = ((RectTransform)(((MatchCommissionSettlementPanelBase)(this)).u_ComItemListRectTransform)).sizeDelta;
						vector.y = y;
						((RectTransform)(((MatchCommissionSettlementPanelBase)(this)).u_ComItemListRectTransform)).sizeDelta = (vector);
						return;
					}
					IL_0098:
					num = 1;
					break;
				}
			}
		}

		private List<int> GetMatchRecordCounts()
		{
			List<int> list = default;
			cfg.Cultivation.CCultivationCommissionOutput cCultivationCommissionOutput = default;
						goto __obf_state_545_default;
			__obf_state_545_default:
				list = new List<int>();
				cCultivationCommissionOutput = ((cfg.Cultivation.TbCultivationCommissionOutput)(((Tables)(CfgManager.tables)).TbCultivationCommissionOutput)).Get((((CommissionSettlementPreviewReward)(commissionReward)).ScriptId), (((CommissionSettlementPreviewReward)(commissionReward)).Difficulty));
				if (cCultivationCommissionOutput != null)
				{
					goto __obf_state_545_0;
				}
				goto IL_0022;
			__obf_state_545_0:
				if (((cfg.Cultivation.CCultivationCommissionOutput)(cCultivationCommissionOutput)).DurabilityGet > 0)
				{
					goto __obf_state_545_2;
				}
				goto IL_0022;
			__obf_state_545_2:
				{
					list.Add(((cfg.Cultivation.CCultivationCommissionOutput)(cCultivationCommissionOutput)).DurabilityGet);
					return list;
				}
			IL_0022:
				return list;


		}

		private List<int> GetAssistCardIds()
		{
			ScenarioComponent scenarioComponent = default;
			CommissionCacheData value = default;
						goto __obf_state_546_default;
			__obf_state_546_default:
				scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				if (scenarioComponent != null)
				{
					goto __obf_state_546_4;
				}
				goto IL_010e;
			__obf_state_546_0:
				if (((CommissionOccupiedData)(((CommissionCacheData)(value)).Occupied)).OccupiedAssistCardIds.Count != 0)
				{
					goto __obf_state_546_3;
				}
				goto IL_0057;
			__obf_state_546_2:
				if (((ScenarioCommissionData)(scenarioComponent.CommissionData)).CacheData == null)
				{
					goto IL_010e;
				}
				goto __obf_state_546_6;
			__obf_state_546_1:
				if (((CommissionCacheData)(value)).Occupied != null)
				{
					goto __obf_state_546_0;
				}
				goto IL_0057;
			__obf_state_546_4:
				if (scenarioComponent.CommissionData != null)
				{
					goto __obf_state_546_2;
				}
				goto IL_010e;
			__obf_state_546_6:
				if (((ScenarioCommissionData)(scenarioComponent.CommissionData)).CacheData.TryGetValue(((CommissionSettlementPreviewReward)(commissionReward)).ScriptId, out value))
				{
					if (value != null)
					{
						goto __obf_state_546_1;
					}
					goto IL_0057;
				}
				return null;
			__obf_state_546_3:
				{
					return ((CommissionOccupiedData)(((CommissionCacheData)(value)).Occupied)).OccupiedAssistCardIds;
				}
			IL_0057:
				return null;
			IL_010e:
				return null;


		}

		[AsyncStateMachine(typeof(<OpenRecordInherit>d__15))]
		private unsafe ETTask OpenRecordInherit()
		{
			<OpenRecordInherit>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private CultivationInheritSourceData BuildCommissionInheritSource()
		{
			int num = 3;
			CultivationInheritSourceData cultivationInheritSourceData = default;
			int num2 = default;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					cultivationInheritSourceData = new CultivationInheritSourceData();
					int commissionScriptID = ((CommissionSettlementPreviewReward)(commissionReward)).ScriptId;
					cultivationInheritSourceData.CommissionScriptID = commissionScriptID;
					cultivationInheritSourceData.ChessList = new List<CultivationInheritChessData>();
					num2 = 0;
					goto IL_0115;
				}
				case 4:
				{
					int num3 = ((CommissionSettlementPreviewReward)(commissionReward)).RewardGrade;
					int score = ((CommissionSettlementPreviewReward)(commissionReward)).RewardPoint;
					cultivationInheritSourceData.Rating = new CultivationRatingData();
					cultivationInheritSourceData.Rating.Level = num3;
					cultivationInheritSourceData.Rating.Score = score;
					cultivationInheritSourceData.MaxChessNum = ((CommissionSettlementPreviewReward)(commissionReward)).MaxChessNum;
					cfg.Cultivation.EMemoryCardGradeType eMemoryCardGradeType = (cfg.Cultivation.EMemoryCardGradeType)num3;
					cCultivationRatingStyle = ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)((int)eMemoryCardGradeType));
					if (cCultivationRatingStyle != null)
					{
						num = 1;
						continue;
					}
					break;
				}
				case 1:
					cultivationInheritSourceData.Rating.NameTextID = ((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).GradeName;
					break;
				case 2:
					cultivationInheritSourceData.ChessList.Add(((CommissionSettlementPreviewReward)(commissionReward)).ChessAwards[num2]);
					num2 += 1;
					goto IL_0115;
				case 0:
					{
						num = ((num2 >= ((CommissionSettlementPreviewReward)(commissionReward)).ChessAwards.Count) ? 4 : 2);
						continue;
					}
					IL_0115:
					num = 0;
					continue;
				}
				break;
			}
			return cultivationInheritSourceData;
		}
	}
}
