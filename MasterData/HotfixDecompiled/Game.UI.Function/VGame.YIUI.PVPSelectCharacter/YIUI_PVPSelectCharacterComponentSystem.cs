namespace VGame.YIUI.PVPSelectCharacter
{
	[FriendOf(typeof(YIUI_PVPSelectCharacterComponent))]
	public static class YIUI_PVPSelectCharacterComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConfirmCurrentSelection>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EPVPSelectConfirmResult> <>t__builder;

			public YIUI_PVPSelectCharacterComponent self;

			private PVPCharacterSelectComponent <charSelectComp>5__2;

			private int <slotBefore>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EPVPSelectConfirmResult ePVPSelectConfirmResult;
				try
				{
					int num2 = ((num != 0) ? 9 : 3);
					int num7 = default;
					int num8 = default;
					int num9 = default;
					string text3 = default;
					PVPArenaComponent pVPArenaComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							num2 = ((!((YIUI_PVPSelectCharacterComponent)(self)).TryGetConfirmIds(out num7, out num8, out num9, out text3)) ? 10 : 6);
							continue;
						case 14:
							num2 = ((((PVPCharacterSelectComponent)(<charSelectComp>5__2)).CurrentSlotIndex < ((PVPCharacterSelectComponent)(<charSelectComp>5__2)).TotalSlots) ? 12 : 5);
							continue;
						case 1:
							num2 = ((((PVPCharacterSelectComponent)(<charSelectComp>5__2)).CurrentSlotIndex > <slotBefore>5__3) ? 2 : 8);
							continue;
						case 10:
						{
							string text4 = text3;
							int num10 = 0;
							int num11 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((-395088682), (830470839))));
							UIHelper.ShowTips((string)(text4), (TipsMode)(num10), (num11));
							TraceRt.ViewExit();
							ePVPSelectConfirmResult = (EPVPSelectConfirmResult)(0);
							break;
						}
						case 6:
							num2 = (((PVPCharacterSelectComponent)(<charSelectComp>5__2)).IsWaitingServerResponse ? 0 : 15);
							continue;
						case 15:
							((PVPArenaComponent)(pVPArenaComponent)).SetNeedSelectCard((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							<slotBefore>5__3 = ((PVPCharacterSelectComponent)(<charSelectComp>5__2)).CurrentSlotIndex;
							((PVPCharacterSelectComponent)(<charSelectComp>5__2)).SelectCurrentCharacter((num7), (num8), (num9), (List<int>)(null));
							eTTask = ((ETTask)(((PVPCharacterSelectComponent)(<charSelectComp>5__2)).ConfirmCurrentSelection())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0103;
						case 0:
						{
							string text5 = Lang.GetText((ExprUtility.Xor((645391006), (645103243))), (((byte)(0))) != 0);
							int num12 = ExprUtility.Multiply((-1691519837), (0));
							int num13 = 0;
							TraceRt.ViewEnter((392117583));
							UIHelper.ShowTips((string)(text5), (TipsMode)(num12), (num13));
							TraceRt.ViewExit();
							ePVPSelectConfirmResult = (EPVPSelectConfirmResult)ExprUtility.Multiply((-1691519837), (0));
							break;
						}
						case 4:
							((ETTask)(eTTask)).GetResult();
							num2 = ((((PVPCharacterSelectComponent)(<charSelectComp>5__2)).CurrentSlotIndex >= ((PVPCharacterSelectComponent)(<charSelectComp>5__2)).TotalSlots) ? 7 : 1);
							continue;
						default:
							pVPArenaComponent = ((YIUI_PVPSelectCharacterComponent)(self)).Arena();
							<charSelectComp>5__2 = ((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhaseComponent<PVPCharacterSelectComponent>();
							num2 = ((<charSelectComp>5__2 != null) ? 14 : 11);
							continue;
						case 11:
						{
							string text2 = Lang.GetText((302100), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num5 = ExprUtility.Multiply((-1691519837), (0));
							int num6 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((27671965));
							UIHelper.ShowTips((string)(text2), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							ePVPSelectConfirmResult = (EPVPSelectConfirmResult)(0);
							break;
						}
						case 7:
							ePVPSelectConfirmResult = (EPVPSelectConfirmResult)2;
							break;
						case 2:
							((YIUI_PVPSelectCharacterComponent)(self)).ResetSelectState();
							ePVPSelectConfirmResult = (EPVPSelectConfirmResult)(1);
							break;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<EPVPSelectConfirmResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						case 5:
							ePVPSelectConfirmResult = (EPVPSelectConfirmResult)2;
							break;
						case 8:
							{
								string text = Lang.GetText((ExprUtility.Add((-851556823), (851858925))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								int num3 = 0;
								int num4 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((1837916714 ^ 0x782054CB));
								UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								ePVPSelectConfirmResult = (EPVPSelectConfirmResult)(0);
								break;
							}
							IL_0103:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<charSelectComp>5__2 = null;
					((ETAsyncTaskMethodBuilder<EPVPSelectConfirmResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<charSelectComp>5__2 = null;
				((ETAsyncTaskMethodBuilder<EPVPSelectConfirmResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((EPVPSelectConfirmResult)((int)ePVPSelectConfirmResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<EPVPSelectConfirmResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static void ResetSelectState(this YIUI_PVPSelectCharacterComponent self)
		{
			self.CandidateIPCharacter = null;
			self.CandidateBattleCharacter = null;
			self.PreviewIPCharacter = null;
			self.PreviewBattleCharacter = null;
			self.PreviewSource = (EPVPSelectPreviewSource)(0);
			self.PreviewVtypeId = 0;
		}

		public static PVPArenaComponent Arena(this YIUI_PVPSelectCharacterComponent self)
		{
			return ((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp();
		}

		public static int GetCurrentSlotIndex(this YIUI_PVPSelectCharacterComponent self)
		{
			int num = 4;
			object obj4 = default;
			object obj = default;
			PVPArenaComponent pVPArenaComponent2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					return 0;
				case 0:
					obj2 = null;
					goto IL_0076;
				case 2:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						num = 3;
					}
					else
					{
						obj = obj3;
						num = 1;
					}
					break;
				}
				case 5:
					obj2 = ((PVPArenaComponent)(pVPArenaComponent2)).GetCurrentPhaseComponent<PVPCharacterSelectComponent>();
					goto IL_0076;
				default:
				{
					PVPArenaComponent pVPArenaComponent = ((YIUI_PVPSelectCharacterComponent)(self)).Arena();
					if (pVPArenaComponent == null)
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 0;
					}
					else
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 5;
					}
					break;
				}
				case 1:
					{
						return ((PVPCharacterSelectComponent)(obj)).CurrentSlotIndex;
					}
					IL_0076:
					obj4 = obj2;
					num = 2;
					break;
				}
			}
		}

		public static List<PVPIPCharacterData> GetRandomCharacters(this YIUI_PVPSelectCharacterComponent self)
		{
			return ((PVPArenaComponent)(((YIUI_PVPSelectCharacterComponent)(self)).Arena())).BalanceComp().RandomCharacters;
		}

		public static List<PVPCharacterSelectSlotData> GetSelectedSlots(this YIUI_PVPSelectCharacterComponent self)
		{
			return ((PVPArenaComponent)(((YIUI_PVPSelectCharacterComponent)(self)).Arena())).BalanceComp().SelectedSlots;
		}

		public static int GetTeamSlotVtypeId(this YIUI_PVPSelectCharacterComponent self, int index)
		{
			List<PVPCharacterSelectSlotData> selectedSlots = default;
			List<PVPIPCharacterData> iPCharacters = default;
						goto __obf_state_333_default;
			__obf_state_333_1:
				if (((PVPCharacterSelectSlotData)(selectedSlots[index])).IsFilled)
				{
					goto __obf_state_333_2;
				}
				goto IL_017f;
			__obf_state_333_2:
				return selectedSlots[index].VtypeId;
			__obf_state_333_8:
				if (index < selectedSlots.Count)
				{
					goto __obf_state_333_1;
				}
				goto IL_017f;
			__obf_state_333_4:
				if (index < iPCharacters.Count)
				{
					goto __obf_state_333_5;
				}
				goto IL_011b;
			__obf_state_333_5:
				{
					int num2 = YIUI_PVPSelectCharacterComponentSystem.GetVtypeId((PVPIPCharacterData)(iPCharacters[index]));
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						return num2;
					}
					goto IL_011b;
				}
			__obf_state_333_6:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_333_8;
				}
				goto IL_017f;
			__obf_state_333_3:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_333_4;
				}
				goto IL_011b;
			__obf_state_333_default:
				iPCharacters = ((PVPArenaComponent)(((YIUI_PVPSelectCharacterComponent)(self)).Arena())).BalanceComp().IPCharacters;
				if (iPCharacters != null)
				{
					goto __obf_state_333_3;
				}
				goto IL_011b;
			__obf_state_333_0:
				selectedSlots = ((PVPArenaComponent)(((YIUI_PVPSelectCharacterComponent)(self)).Arena())).BalanceComp().SelectedSlots;
				if (selectedSlots != null)
				{
					goto __obf_state_333_6;
				}
				goto IL_017f;
			__obf_state_333_7:
				{
					return ExprUtility.Multiply((-1691519837), (0));
				}
			IL_011b:
				goto __obf_state_333_0;
			IL_017f:
				goto __obf_state_333_7;


		}

		public static void SelectCandidate(this YIUI_PVPSelectCharacterComponent self, PVPIPCharacterData data)
		{
			self.CandidateIPCharacter = data;
			((YIUI_PVPSelectCharacterComponent)(self)).RefreshCandidateBattleCharacter();
			self.PreviewSource = (EPVPSelectPreviewSource)(1);
			self.PreviewVtypeId = 0;
			self.PreviewIPCharacter = self.CandidateIPCharacter;
			self.PreviewBattleCharacter = self.CandidateBattleCharacter;
		}

		public static void SelectTeamSlot(this YIUI_PVPSelectCharacterComponent self, int vtypeId)
		{
			PVPIPCharacterData pVPIPCharacterData = default;
						goto __obf_state_334_default;
			__obf_state_334_default:
				if (vtypeId > 0)
				{
					goto __obf_state_334_0;
				}
				return;
			__obf_state_334_0:
				pVPIPCharacterData = ((YIUI_PVPSelectCharacterComponent)(self)).FindIPCharacterByVtypeId((vtypeId));
				if (pVPIPCharacterData == null)
				{
					goto __obf_state_334_1;
				}
				goto IL_002f;
			__obf_state_334_1:
				pVPIPCharacterData = YIUI_PVPSelectCharacterComponentSystem.CreateIPCharacterFromConfirmedSlot((YIUI_PVPSelectCharacterComponent)(self), (vtypeId));
				goto IL_002f;
			__obf_state_334_3:
				{
					((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacterID = (vtypeId);
					self.PreviewSource = (EPVPSelectPreviewSource)2;
					self.PreviewVtypeId = vtypeId;
					self.PreviewIPCharacter = pVPIPCharacterData;
					self.PreviewBattleCharacter = YIUI_PVPSelectCharacterComponentSystem.GetBattleCharacter((PVPIPCharacterData)(pVPIPCharacterData));
					return;
				}
			IL_002f:
				if (pVPIPCharacterData == null)
				{
					return;
				}
				goto __obf_state_334_3;


		}

		private static int GetVtypeId(PVPIPCharacterData data)
		{
			int num = ((data == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					return ((PVPBattleCharacterData)(((PVPIPCharacterData)(data)).BattleCharacters[0])).CharacterID;
				case 1:
					if (((PVPIPCharacterData)(data)).BattleCharacters.Count > 0)
					{
						num = 5;
						break;
					}
					goto IL_00eb;
				case 0:
					if (((PVPIPCharacterData)(data)).BattleCharacters != null)
					{
						num = 1;
						break;
					}
					goto IL_00eb;
				case 3:
					num = ((((PVPIPCharacterData)(data)).BattleCharacterID > ExprUtility.Multiply((-1691519837), (0))) ? 6 : 0);
					break;
				case 6:
					return ((PVPIPCharacterData)(data)).BattleCharacterID;
				default:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					{
						return 0;
					}
					IL_00eb:
					num = 4;
					break;
				}
			}
		}

		private static PVPIPCharacterData CreateIPCharacterFromConfirmedSlot(this YIUI_PVPSelectCharacterComponent self, int vtypeId)
		{
			List<PVPCharacterSelectSlotData> selectedSlots = default;
			int num2 = default;
			PVPCharacterSelectSlotData pVPCharacterSelectSlotData = default;
						goto __obf_state_335_default;
			__obf_state_335_0:
				if (selectedSlots[num2].VtypeId == vtypeId)
				{
					goto __obf_state_335_1;
				}
				goto IL_0069;
			__obf_state_335_default:
				selectedSlots = ((PVPArenaComponent)(((YIUI_PVPSelectCharacterComponent)(self)).Arena())).BalanceComp().SelectedSlots;
				if (selectedSlots == null)
				{
					return null;
				}
				goto __obf_state_335_6;
			__obf_state_335_2:
				if (num2 >= selectedSlots.Count)
				{
					goto IL_00a9;
				}
				goto __obf_state_335_5;
			__obf_state_335_3:
				if (((PVPCharacterSelectSlotData)(pVPCharacterSelectSlotData)).IsFilled)
				{
					goto __obf_state_335_8;
				}
				goto IL_00b9;
			__obf_state_335_5:
				if (selectedSlots[num2] != null)
				{
					goto __obf_state_335_0;
				}
				goto IL_0069;
			__obf_state_335_1:
				pVPCharacterSelectSlotData = selectedSlots[num2];
				goto IL_00a9;
			__obf_state_335_7:
				num2 += 1;
				goto IL_0074;
			__obf_state_335_6:
				pVPCharacterSelectSlotData = null;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0074;
			__obf_state_335_8:
				{
					PVPBattleCharacterData pVPBattleCharacterData = new PVPBattleCharacterData();
					((PVPBattleCharacterData)(pVPBattleCharacterData)).CharacterID = (pVPCharacterSelectSlotData.VtypeId);
					((PVPBattleCharacterData)(pVPBattleCharacterData)).StyleID = (pVPCharacterSelectSlotData.StyleId);
					PVPBattleCharacterData item = pVPBattleCharacterData;
					PVPIPCharacterData pVPIPCharacterData = new PVPIPCharacterData();
					((PVPIPCharacterData)(pVPIPCharacterData)).IP = (cfg.ip_character.IPCharacterEnum)(pVPCharacterSelectSlotData.IpId);
					((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacterID = (pVPCharacterSelectSlotData.VtypeId);
					((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacters = (List<PVPBattleCharacterData>)(new List<PVPBattleCharacterData> { item });
					return pVPIPCharacterData;
				}
			IL_0074:
				goto __obf_state_335_2;
			IL_00a9:
				if (pVPCharacterSelectSlotData != null)
				{
					goto __obf_state_335_3;
				}
				goto IL_00b9;
			IL_0069:
				goto __obf_state_335_7;
			IL_00b9:
				return null;


		}

		public static void RefreshCandidateBattleCharacter(this YIUI_PVPSelectCharacterComponent self)
		{
			self.CandidateBattleCharacter = YIUI_PVPSelectCharacterComponentSystem.GetBattleCharacter((PVPIPCharacterData)(self.CandidateIPCharacter));
		}

		public static void RefreshPreviewBattleCharacter(this YIUI_PVPSelectCharacterComponent self)
		{
			self.PreviewBattleCharacter = YIUI_PVPSelectCharacterComponentSystem.GetBattleCharacter((PVPIPCharacterData)(self.PreviewIPCharacter));
		}

		private static PVPBattleCharacterData GetBattleCharacter(PVPIPCharacterData ipData)
		{
			if (ipData != null)
			{
								goto __obf_state_336_default;
				__obf_state_336_1:
					if (((PVPIPCharacterData)(ipData)).BattleCharacters.Count > 0)
					{
						goto __obf_state_336_4;
					}
					goto IL_0027;
				__obf_state_336_4:
					((PVPIPCharacterData)(ipData)).BattleCharacterID = (((PVPBattleCharacterData)(((PVPIPCharacterData)(ipData)).BattleCharacters[0])).CharacterID);
					goto IL_0027;
				__obf_state_336_default:
					if (((PVPIPCharacterData)(ipData)).BattleCharacterID == 0)
					{
						goto __obf_state_336_0;
					}
					goto IL_0027;
				__obf_state_336_0:
					if (((PVPIPCharacterData)(ipData)).BattleCharacters != null)
					{
						goto __obf_state_336_1;
					}
					goto IL_0027;
				__obf_state_336_3:
					{
						return ((PVPIPCharacterData)(ipData)).GetCurrentBattleCharacter();
					}
				IL_0027:
					goto __obf_state_336_3;


			}
			return null;
		}

		public static bool TryGetConfirmIds(this YIUI_PVPSelectCharacterComponent self, out int ip, out int characterId, out int styleId, out string error)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 3:
					error = Lang.GetText((302099), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 4:
					error = Lang.GetText((ExprUtility.Xor((1746728069), (1746430103))), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 6:
					ip = (int)((PVPIPCharacterData)(self.CandidateIPCharacter)).IP;
					characterId = ((PVPIPCharacterData)(self.CandidateIPCharacter)).BattleCharacterID;
					styleId = ((PVPBattleCharacterData)(self.CandidateBattleCharacter)).StyleID;
					num = ((ip == 0) ? 8 : 1);
					break;
				case 1:
					num = ((characterId != 0) ? 10 : 0);
					break;
				case 10:
					num = ((styleId == 0) ? 3 : 2);
					break;
				default:
					ip = 0;
					characterId = 0;
					styleId = 0;
					error = null;
					num = ((self.CandidateIPCharacter != null) ? 5 : 9);
					break;
				case 8:
					error = Lang.GetText((302097), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 0:
					error = Lang.GetText((ExprUtility.Xor((1746728069), (1746430103))), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 9:
					error = Lang.GetText((ExprUtility.Add((1096028666), (-1095726569))), (((byte)(0))) != 0);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((self.CandidateBattleCharacter == null) ? 4 : 6);
					break;
				case 2:
					return (byte)(1) != 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<ConfirmCurrentSelection>d__14))]
		public unsafe static ETTask<EPVPSelectConfirmResult> ConfirmCurrentSelection(this YIUI_PVPSelectCharacterComponent self)
		{
			<ConfirmCurrentSelection>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<EPVPSelectConfirmResult>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<EPVPSelectConfirmResult>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<EPVPSelectConfirmResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe static PVPIPCharacterData FindIPCharacterByVtypeId(this YIUI_PVPSelectCharacterComponent self, int vtypeId)
		{
			int num = 0;
			PVPArenaComponent pVPArenaComponent = default;
			PVPIPCharacterData result = default;
			while (true)
			{
				switch (num)
				{
				default:
					pVPArenaComponent = ((YIUI_PVPSelectCharacterComponent)(self)).Arena();
					if (YIUI_PVPSelectCharacterComponentSystem.TryFindIPCharacter((List<PVPIPCharacterData>)(((PVPArenaComponent)(pVPArenaComponent)).BalanceComp().IPCharacters), (vtypeId), out result))
					{
						return result;
					}
					break;
				case 1:
					if (YIUI_PVPSelectCharacterComponentSystem.TryFindIPCharacter((List<PVPIPCharacterData>)(((PVPArenaComponent)(pVPArenaComponent)).BalanceComp().RandomCharacters), (vtypeId), out result))
					{
						return result;
					}
					return null;
				}
				num = 1;
			}
		}

		public static bool IsSameVtype(PVPIPCharacterData data, int vtypeId)
		{
			int num;
			if (data != null)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_006b;
			IL_006b:
			num = 11;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0063;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((((PVPIPCharacterData)(data)).BattleCharacters != null) ? 3 : 4);
					continue;
				case 2:
					num = ((num2 < ((PVPIPCharacterData)(data)).BattleCharacters.Count) ? 5 : 9);
					continue;
				case 10:
					return (byte)(1) != 0;
				case 0:
					num = ((((PVPIPCharacterData)(data)).BattleCharacterID != vtypeId) ? 1 : 6);
					continue;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0063;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((((PVPBattleCharacterData)(((PVPIPCharacterData)(data)).BattleCharacters[num2])).CharacterID == vtypeId) ? 10 : 8);
					continue;
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_0063:
					num = 2;
					continue;
				}
				if (vtypeId <= 0)
				{
					break;
				}
				num = 0;
			}
			goto IL_006b;
		}

		private static bool TryFindIPCharacter(List<PVPIPCharacterData> list, int vtypeId, out PVPIPCharacterData result)
		{
			int num = 11;
			PVPIPCharacterData pVPIPCharacterData = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					result = pVPIPCharacterData;
					return (byte)(1) != 0;
				default:
					result = null;
					num = ((list != null) ? 1 : 2);
					break;
				case 8:
					pVPIPCharacterData = list[num2];
					num = ((((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacterID != vtypeId) ? 5 : 12);
					break;
				case 9:
					if (num3 >= ((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacters.Count)
					{
						goto IL_014a;
					}
					num = 13;
					break;
				case 13:
					num = ((((PVPBattleCharacterData)(((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacters[num3])).CharacterID == vtypeId) ? 7 : 3);
					break;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00eb;
				case 2:
					return (byte)(0) != 0;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_013f;
				case 3:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00eb;
				case 10:
					num = ((num2 >= list.Count) ? 4 : 8);
					break;
				case 5:
					if (((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacters != null)
					{
						num = 0;
						break;
					}
					goto IL_014a;
				case 7:
					((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacterID = (vtypeId);
					result = pVPIPCharacterData;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013f;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_014a:
					num = 6;
					break;
					IL_013f:
					num = 10;
					break;
					IL_00eb:
					num = 9;
					break;
				}
			}
		}
	}
}
