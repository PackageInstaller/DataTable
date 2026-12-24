namespace VGame.FunctionView
{
	public class FakeStoryDataProvider : IStoryDataProvider
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateStoryAchievementComplete>d__57 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b4;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_00b4:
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const int SlotCount = 4;

		private static LocalStorageComponent GetLocalStorage()
		{
			int num = 2;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return ((Entity)(scene)).LocalStorageComp();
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
					num = 0;
				}
			}
		}

		private int GetCharacterIdBySlot(int slotIndex)
		{
			int num = 1;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return -1;
				case 2:
					return ((LocalStorageComponent)(localStorageComponent)).GetIntGlobalPref((string)(ZString.Concat((string)("Dropdown_"), (slotIndex), (string)("_ID"))), (-1));
				}
				LocalStorageComponent localStorageComponent2 = FakeStoryDataProvider.GetLocalStorage();
				if (localStorageComponent2 == null)
				{
					localStorageComponent = localStorageComponent2;
					num = 0;
				}
				else
				{
					localStorageComponent = localStorageComponent2;
					num = 2;
				}
			}
		}

		private cfg.Cultivation.EFormInTeam GetTeamStateBySlot(int slotIndex)
		{
			int num = 1;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (cfg.Cultivation.EFormInTeam)(0);
				case 2:
					return (cfg.Cultivation.EFormInTeam)((LocalStorageComponent)(localStorageComponent)).GetIntGlobalPref((string)(ZString.Concat((string)("Dropdown_"), (slotIndex), (string)("_State"))), (0));
				}
				LocalStorageComponent localStorageComponent2 = FakeStoryDataProvider.GetLocalStorage();
				if (localStorageComponent2 == null)
				{
					localStorageComponent = localStorageComponent2;
					num = 0;
				}
				else
				{
					localStorageComponent = localStorageComponent2;
					num = 2;
				}
			}
		}

		private int GetPressureBySlot(int slotIndex)
		{
			int num = 0;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return ((LocalStorageComponent)(localStorageComponent)).GetIntGlobalPref((string)(ZString.Concat((string)("Slot"), (slotIndex + (1)), (string)("_Pressure"))), (0));
				}
				LocalStorageComponent localStorageComponent2 = FakeStoryDataProvider.GetLocalStorage();
				if (localStorageComponent2 == null)
				{
					localStorageComponent = localStorageComponent2;
					num = 2;
				}
				else
				{
					localStorageComponent = localStorageComponent2;
					num = 1;
				}
			}
		}

		private int FindSlotByCharacterId(int characterId)
		{
			int num2 = default;
						goto __obf_state_321_default;
			__obf_state_321_default:
				num2 = 0;
				goto IL_002e;
			__obf_state_321_3:
				if (num2 < 4)
				{
					goto __obf_state_321_2;
				}
				return -1;
			__obf_state_321_2:
				if (((FakeStoryDataProvider)(this)).GetCharacterIdBySlot((num2)) == characterId)
				{
					return num2;
				}
				goto __obf_state_321_0;
			__obf_state_321_0:
				{
					num2 = ExprUtility.Add((num2), (1));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_321_3;


		}

		private int FindSlotByIP(IPCharacterEnum characterIP)
		{
			int num3 = default;
			CCharacter cCharacter = default;
			int num2 = default;
						goto __obf_state_322_default;
			__obf_state_322_4:
				if (num3 < 4)
				{
					goto __obf_state_322_3;
				}
				return -1;
			__obf_state_322_default:
				num3 = 0;
				goto IL_0026;
			__obf_state_322_5:
				if (((CCharacter)(cCharacter)).IpId == characterIP)
				{
					return num3;
				}
				goto IL_003e;
			__obf_state_322_3:
				num2 = ((FakeStoryDataProvider)(this)).GetCharacterIdBySlot((num3));
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_322_2;
				}
				goto IL_003e;
			__obf_state_322_1:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0026;
			__obf_state_322_2:
				{
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2));
					if (cCharacter != null)
					{
						goto __obf_state_322_5;
					}
					goto IL_003e;
				}
			IL_0026:
				goto __obf_state_322_4;
			IL_003e:
				goto __obf_state_322_1;


		}

		private IPCharacterEnum GetIPBySlot(int slotIndex)
		{
			int num = 2;
			int num2 = default;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (IPCharacterEnum)(0);
				default:
					num2 = ((FakeStoryDataProvider)(this)).GetCharacterIdBySlot((slotIndex));
					num = ((num2 > 0) ? 0 : 3);
					break;
				case 3:
					return (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
				case 0:
				{
					CCharacter cCharacter2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2));
					if (cCharacter2 == null)
					{
						cCharacter = cCharacter2;
						num = 4;
					}
					else
					{
						cCharacter = cCharacter2;
						num = 1;
					}
					break;
				}
				case 1:
					return ((CCharacter)(cCharacter)).IpId;
				}
			}
		}

		private int GetRelation(int srcSlot, int dstSlot)
		{
			int num = 2;
			LocalStorageComponent localStorageComponent = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return ((LocalStorageComponent)(localStorageComponent)).GetIntGlobalPref((string)(text), (ExprUtility.Multiply((-1691519837), (0))));
				}
				text = ((FakeStoryDataProvider)(this)).GetRelationKey((srcSlot), (dstSlot));
				LocalStorageComponent localStorageComponent2 = FakeStoryDataProvider.GetLocalStorage();
				if (localStorageComponent2 == null)
				{
					localStorageComponent = localStorageComponent2;
					num = 0;
				}
				else
				{
					localStorageComponent = localStorageComponent2;
					num = 1;
				}
			}
		}

		private string GetRelationKey(int srcSlot, int dstSlot)
		{
			int num = 0;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = srcSlot + ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((dstSlot != 0) ? 1 : 2);
					break;
				case 2:
					return ZString.Concat((string)("Slot"), (num3), (string)("_RelationTo_Leader"));
				case 1:
				{
					int num2 = ExprUtility.Add((dstSlot), (ExprUtility.Xor((-2097817526), (-2097817525))));
					return ZString.Concat((string)("Slot"), (num3), (string)("_RelationTo_Slot"), (num2));
				}
				}
			}
		}

		public int GetCharacterPositionByStoryID(int storyCharacterID)
		{
			return ((FakeStoryDataProvider)(this)).FindSlotByCharacterId((storyCharacterID));
		}

		public int GetCharacterPressureByStoryID(int storyCharacterID)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((FakeStoryDataProvider)(this)).FindSlotByCharacterId((storyCharacterID));
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return -1;
					}
					break;
				case 0:
					return ((FakeStoryDataProvider)(this)).GetPressureBySlot((num2));
				}
				num = 0;
			}
		}

		public IPCharacterEnum GetCharacterIpIdByStoryID(int storyCharacterID)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (IPCharacterEnum)(0);
				case 2:
					return ((FakeStoryDataProvider)(this)).GetIPBySlot((num2));
				}
				num2 = ((FakeStoryDataProvider)(this)).FindSlotByCharacterId((storyCharacterID));
				num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
			}
		}

		public bool GetCharacterStateByStoryID(int storyCharacterID, int stateID)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return ((FakeStoryDataProvider)(this)).GetTeamStateBySlot((num2)) == (cfg.Cultivation.EFormInTeam)stateID;
				}
				num2 = ((FakeStoryDataProvider)(this)).FindSlotByCharacterId((storyCharacterID));
				num = ((num2 >= 0) ? 1 : 0);
			}
		}

		public cfg.Cultivation.EFormInTeam GetCharacterTeamStateByStoryID(int storyCharacterID)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (cfg.Cultivation.EFormInTeam)(0);
				case 0:
					return ((FakeStoryDataProvider)(this)).GetTeamStateBySlot((num2));
				}
				num2 = ((FakeStoryDataProvider)(this)).FindSlotByCharacterId((storyCharacterID));
				num = ((num2 >= 0) ? 0 : 2);
			}
		}

		public string GetCharacterNameByIP(IPCharacterEnum characterIP)
		{
			int num = 0;
			object obj2 = default;
			object result = default;
			CIPCharacter cIPCharacter = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 5:
					obj3 = obj2;
					if (obj3 == null)
					{
						result = obj3;
						num = 1;
						break;
					}
					goto IL_009d;
				default:
				{
					CIPCharacter cIPCharacter2 = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((IPCharacterEnum)((int)characterIP));
					if (cIPCharacter2 == null)
					{
						cIPCharacter = cIPCharacter2;
						num = 3;
					}
					else
					{
						cIPCharacter = cIPCharacter2;
						num = 4;
					}
					break;
				}
				case 1:
					obj3 = string.Empty;
					goto IL_009d;
				case 4:
					obj = ((CIPCharacter)(cIPCharacter)).Name;
					goto IL_0085;
				case 3:
					obj = null;
					goto IL_0085;
				case 2:
					{
						return (string)result;
					}
					IL_0085:
					obj2 = obj;
					num = 5;
					break;
					IL_009d:
					result = obj3;
					num = 2;
					break;
				}
			}
		}

		public List<int> GetCharacterStatusByIP(IPCharacterEnum characterIP)
		{
			int num = 3;
			LocalStorageComponent localStorageComponent = default;
			string text2 = default;
			List<int> list = default;
			int num3 = default;
			int result = default;
			int num2 = default;
			string[] array = default;
			string text = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 6:
					obj2 = ((LocalStorageComponent)(localStorageComponent)).GetStringGlobalPref((string)(text2), (string)(""));
					goto IL_01db;
				default:
					list = new List<int>();
					num3 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)characterIP));
					if (num3 < 0)
					{
						return list;
					}
					num = 8;
					break;
				case 0:
					list.Add(result);
					goto IL_0088;
				case 2:
					if (num2 < array.Length)
					{
						num = 5;
						break;
					}
					return list;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01b3;
				case 1:
					obj2 = null;
					goto IL_01db;
				case 10:
					obj3 = string.Empty;
					goto IL_01f7;
				case 5:
					if (int.TryParse(array[num2].Trim(), out result))
					{
						num = 0;
						break;
					}
					goto IL_0088;
				case 7:
					array = text.Split((char)(44), (StringSplitOptions)(0));
					num2 = 0;
					goto IL_01b3;
				case 8:
				{
					text2 = ZString.Concat((string)("Slot"), (num3 + ExprUtility.Xor((-2097817526), (-2097817525))), (string)("_State"));
					LocalStorageComponent localStorageComponent2 = FakeStoryDataProvider.GetLocalStorage();
					if (localStorageComponent2 == null)
					{
						localStorageComponent = localStorageComponent2;
						num = 1;
					}
					else
					{
						localStorageComponent = localStorageComponent2;
						num = 6;
					}
					break;
				}
				case 11:
					obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						num = 10;
						break;
					}
					goto IL_01f7;
				case 4:
					{
						text = (string)obj;
						if (!string.IsNullOrEmpty(text))
						{
							num = 7;
							break;
						}
						return list;
					}
					IL_01db:
					obj4 = obj2;
					num = 11;
					break;
					IL_0088:
					num = 9;
					break;
					IL_01f7:
					obj = obj3;
					num = 4;
					break;
					IL_01b3:
					num = 2;
					break;
				}
			}
		}

		public bool GetCharacterInTeamById(IPCharacterEnum characterIP)
		{
			return ((((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)characterIP)) < 0) ? 1 : 0) == 0;
		}

		public int GetCharacterPositionByIP(IPCharacterEnum characterIP)
		{
			switch (0)
			{
			default:
			{
				int num = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)characterIP));
				if (num < 0)
				{
					return -1;
				}
				return num;
			}
			}
		}

		public cfg.Cultivation.EFormInTeam GetCharacterTeamStateByIP(IPCharacterEnum characterIP)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (cfg.Cultivation.EFormInTeam)(0);
				case 1:
					return ((FakeStoryDataProvider)(this)).GetTeamStateBySlot((num2));
				}
				num2 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)characterIP));
				num = ((num2 < 0) ? 2 : 1);
			}
		}

		public int GetCharacterPressureByIP(IPCharacterEnum characterIP)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((FakeStoryDataProvider)(this)).GetPressureBySlot((num2));
				}
				num2 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)characterIP));
				num = ((num2 < 0) ? 0 : 2);
			}
		}

		public int GetStoryCharacterIdByIP(IPCharacterEnum characterIP)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return ((FakeStoryDataProvider)(this)).GetCharacterIdBySlot((num2));
				}
				num2 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)characterIP));
				num = ((num2 < 0) ? 2 : 1);
			}
		}

		public bool GetCharacterIsLeaderByIP(IPCharacterEnum characterIP)
		{
			return ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)characterIP)) == 0;
		}

		public bool GetCharacterLocalEventCompleted(IPCharacterEnum characterIP)
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public int GetStoryCharacterIdByPosition(int characterPosition)
		{
			int num2 = default;
						goto __obf_state_323_default;
			__obf_state_323_2:
				return 0;
			__obf_state_323_default:
				num2 = characterPosition;
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_323_0;
				}
				goto IL_0065;
			__obf_state_323_0:
				if (num2 >= 4)
				{
					goto IL_0065;
				}
				goto __obf_state_323_3;
			__obf_state_323_3:
				{
					return ((FakeStoryDataProvider)(this)).GetCharacterIdBySlot((num2));
				}
			IL_0065:
				goto __obf_state_323_2;


		}

		public bool GetCharacterInteractableByPosition(int characterPosition)
		{
			int num2 = default;
						goto __obf_state_324_default;
			__obf_state_324_1:
				return (byte)(0) != 0;
			__obf_state_324_default:
				num2 = characterPosition;
				if (num2 >= 0)
				{
					goto __obf_state_324_3;
				}
				goto IL_006d;
			__obf_state_324_3:
				if (num2 >= ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto IL_006d;
				}
				goto __obf_state_324_0;
			__obf_state_324_0:
				{
					return ((FakeStoryDataProvider)(this)).GetTeamStateBySlot((num2)) == (cfg.Cultivation.EFormInTeam)ExprUtility.Multiply((-1691519837), (0));
				}
			IL_006d:
				goto __obf_state_324_1;


		}

		public bool GetCharacterVisibleByPosition(int characterPosition)
		{
			int num2 = default;
						goto __obf_state_325_default;
			__obf_state_325_default:
				num2 = characterPosition;
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_325_2;
				}
				goto IL_0041;
			__obf_state_325_0:
				return (byte)(0) != 0;
			__obf_state_325_2:
				if (num2 < 4)
				{
					goto __obf_state_325_3;
				}
				goto IL_0041;
			__obf_state_325_3:
				{
					return ((((FakeStoryDataProvider)(this)).GetTeamStateBySlot((num2)) == (cfg.Cultivation.EFormInTeam)2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
			IL_0041:
				goto __obf_state_325_0;


		}

		public cfg.Cultivation.EFormInTeam GetCharacterTeamStateByPosition(int characterPosition)
		{
			int num2 = default;
						goto __obf_state_326_default;
			__obf_state_326_default:
				num2 = characterPosition;
				if (num2 >= 0)
				{
					goto __obf_state_326_0;
				}
				goto IL_0064;
			__obf_state_326_1:
				return (cfg.Cultivation.EFormInTeam)(0);
			__obf_state_326_0:
				if (num2 < 4)
				{
					goto __obf_state_326_3;
				}
				goto IL_0064;
			__obf_state_326_3:
				{
					return ((FakeStoryDataProvider)(this)).GetTeamStateBySlot((num2));
				}
			IL_0064:
				goto __obf_state_326_1;


		}

		public IPCharacterEnum GetCharacterIpIdByPosition(int characterPosition)
		{
			int num2 = default;
						goto __obf_state_327_default;
			__obf_state_327_default:
				num2 = characterPosition;
				if (num2 >= 0)
				{
					goto __obf_state_327_1;
				}
				goto IL_001e;
			__obf_state_327_3:
				return (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
			__obf_state_327_1:
				if (num2 < 4)
				{
					goto __obf_state_327_2;
				}
				goto IL_001e;
			__obf_state_327_2:
				{
					return ((FakeStoryDataProvider)(this)).GetIPBySlot((num2));
				}
			IL_001e:
				goto __obf_state_327_3;


		}

		public IPCharacterEnum GetDateCharacterIp()
		{
			return (IPCharacterEnum)(0);
		}

		public bool IsAnyCharacterRelationBetween(IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation)
		{
			int num = 8;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 4:
					num3 = ((FakeStoryDataProvider)(this)).GetRelation((num4), (num2));
					if (num3 >= minRelation)
					{
						num = 9;
						break;
					}
					goto IL_00db;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					if (num3 <= maxRelation)
					{
						num = 5;
						break;
					}
					goto IL_00db;
				case 1:
					if (num2 != num4)
					{
						num = 4;
						break;
					}
					goto IL_00db;
				default:
					num4 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)srcCharacterIP));
					num = ((num4 >= 0) ? 7 : 6);
					break;
				case 2:
					num2 += 1;
					goto IL_008e;
				case 7:
					num2 = 0;
					goto IL_008e;
				case 0:
					num = ((num2 >= 4) ? 3 : 1);
					break;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00db:
					num = 2;
					break;
					IL_008e:
					num = 0;
					break;
				}
			}
		}

		public bool IsAllCharacterRelationBetween(IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation)
		{
			int num = 2;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num4 < 4) ? 4 : 0);
					break;
				default:
					num3 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)srcCharacterIP));
					num = ((num3 < 0) ? 9 : 6);
					break;
				case 4:
					if (num4 != num3)
					{
						num = 8;
						break;
					}
					goto IL_010d;
				case 7:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0156;
				case 8:
					if (((FakeStoryDataProvider)(this)).GetCharacterIdBySlot((num4)) > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_010d;
				case 6:
					num4 = 0;
					goto IL_0156;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					if (num2 > maxRelation)
					{
						goto IL_00a4;
					}
					goto IL_010d;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num2 = ((FakeStoryDataProvider)(this)).GetRelation((num3), (num4));
					if (num2 >= minRelation)
					{
						num = 10;
						break;
					}
					goto IL_00a4;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_010d:
					num = 7;
					break;
					IL_00a4:
					num = 5;
					break;
					IL_0156:
					num = 3;
					break;
				}
			}
		}

		public bool IsTargetCharacterRelationBetween(IPCharacterEnum srcCharacterIP, IPCharacterEnum dstCharacterIP, int minRelation, int maxRelation)
		{
			int num = 4;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ((FakeStoryDataProvider)(this)).GetRelation((num4), (num3));
					num = ((num2 >= minRelation) ? 0 : 3);
					break;
				default:
					num4 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)srcCharacterIP));
					num3 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)dstCharacterIP));
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_0026;
				case 1:
					if (num3 < 0)
					{
						goto IL_0026;
					}
					num = 5;
					break;
				case 0:
					return ((num2 > maxRelation) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (byte)(0) != 0;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0026:
					num = 2;
					break;
				}
			}
		}

		public int GetRelationToPlayer(IPCharacterEnum characterIP)
		{
			int num = 1;
			int num2 = default;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)characterIP));
					num = ((num2 < 0) ? 2 : 3);
					break;
				case 2:
					return 0;
				case 3:
				{
					LocalStorageComponent localStorageComponent2 = FakeStoryDataProvider.GetLocalStorage();
					if (localStorageComponent2 == null)
					{
						localStorageComponent = localStorageComponent2;
						num = 4;
					}
					else
					{
						localStorageComponent = localStorageComponent2;
						num = 0;
					}
					break;
				}
				case 4:
					return 0;
				case 0:
					return ((LocalStorageComponent)(localStorageComponent)).GetIntGlobalPref((string)(ZString.Concat((string)("Slot"), (ExprUtility.Add((num2), (1))), (string)("_RelationTo_Leader"))), (0));
				}
			}
		}

		public int GetRelationToCharacter(IPCharacterEnum srcCharacterIP, IPCharacterEnum dstCharacterIP)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_328_default;
			__obf_state_328_2:
				return 0;
			__obf_state_328_default:
				num2 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)srcCharacterIP));
				num3 = ((FakeStoryDataProvider)(this)).FindSlotByIP((IPCharacterEnum)((int)dstCharacterIP));
				if (num2 >= 0)
				{
					goto __obf_state_328_1;
				}
				goto IL_003a;
			__obf_state_328_1:
				if (num3 >= 0)
				{
					goto __obf_state_328_0;
				}
				goto IL_003a;
			__obf_state_328_0:
				{
					return ((FakeStoryDataProvider)(this)).GetRelation((num2), (num3));
				}
			IL_003a:
				goto __obf_state_328_2;


		}

		public int GetCharacterCount(Func<CultivationCharacterData, bool> predicate = null)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_329_default;
			__obf_state_329_default:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				num2 = 0;
				goto IL_00ce;
			__obf_state_329_0:
				if (num2 < ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_329_1;
				}
				return num3;
			__obf_state_329_3:
				num2 += 1;
				goto IL_00ce;
			__obf_state_329_4:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0050;
			__obf_state_329_1:
				{
					if (((FakeStoryDataProvider)(this)).GetCharacterIdBySlot((num2)) > 0)
					{
						goto __obf_state_329_4;
					}
					goto IL_0050;
				}
			IL_00ce:
				goto __obf_state_329_0;
			IL_0050:
				goto __obf_state_329_3;


		}

		public int GetEditingCharacterPosition()
		{
			return -1;
		}

		public List<IPCharacterEnum> GetCharacters()
		{
			IPCharacterEnum iPCharacterEnum = default;
			int num2 = default;
			List<IPCharacterEnum> list = default;
						goto __obf_state_330_default;
			__obf_state_330_2:
				iPCharacterEnum = ((FakeStoryDataProvider)(this)).GetIPBySlot((num2));
				if (iPCharacterEnum != IPCharacterEnum.None)
				{
					goto __obf_state_330_3;
				}
				goto IL_0059;
			__obf_state_330_default:
				list = new List<IPCharacterEnum>();
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0061;
			__obf_state_330_0:
				num2 += 1;
				goto IL_0061;
			__obf_state_330_4:
				if (num2 < ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_330_2;
				}
				return list;
			__obf_state_330_3:
				{
					list.Add(iPCharacterEnum);
					goto IL_0059;
				}
			IL_0059:
				goto __obf_state_330_0;
			IL_0061:
				goto __obf_state_330_4;


		}

		public EnumFightResult GetMatchResultInScheduleHistoryRange(int dungeonID, int startScheduleID = -1, int endScheduleID = -1)
		{
			int num = 6;
			LocalStorageComponent localStorageComponent2 = default;
			string text = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 8:
					obj2 = ((LocalStorageComponent)(localStorageComponent2)).GetStringGlobalPref((string)("IndexDialogue_CompeteResult"), (string)(""));
					goto IL_00dc;
				case 7:
					obj3 = string.Empty;
					goto IL_00f6;
				case 3:
					obj2 = null;
					goto IL_00dc;
				case 5:
					return (EnumFightResult)(0);
				case 1:
					text = (string)obj4;
					num = (string.IsNullOrEmpty(text) ? 5 : 0);
					break;
				case 0:
				{
					if (int.TryParse(text, out var result))
					{
						return (EnumFightResult)result;
					}
					num = 2;
					break;
				}
				case 4:
					obj3 = obj;
					if (obj3 == null)
					{
						obj4 = obj3;
						num = 7;
						break;
					}
					goto IL_00f6;
				default:
				{
					LocalStorageComponent localStorageComponent = FakeStoryDataProvider.GetLocalStorage();
					if (localStorageComponent == null)
					{
						localStorageComponent2 = localStorageComponent;
						num = 3;
					}
					else
					{
						localStorageComponent2 = localStorageComponent;
						num = 8;
					}
					break;
				}
				case 2:
					{
						return (EnumFightResult)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_00dc:
					obj = obj2;
					num = 4;
					break;
					IL_00f6:
					obj4 = obj3;
					num = 1;
					break;
				}
			}
		}

		public EnumFightResult GetLastMatchResult()
		{
			return ((FakeStoryDataProvider)(this)).GetMatchResultInScheduleHistoryRange((0), (-1), (-1));
		}

		public bool GetMatchScheduleHasCharacterByDungeonID(int dungeonID, IPCharacterEnum characterIP)
		{
			int num = 0;
			LocalStorageComponent localStorageComponent2 = default;
			string text = default;
			object obj2 = default;
			object obj4 = default;
			int result = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 1:
					obj3 = null;
					goto IL_00fa;
				case 2:
					obj3 = ((LocalStorageComponent)(localStorageComponent2)).GetStringGlobalPref((string)("IndexDialogue_CompeteChar"), (string)(""));
					goto IL_00fa;
				case 9:
					text = (string)obj2;
					num = ((!string.IsNullOrEmpty(text)) ? 8 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					obj = obj4;
					if (obj == null)
					{
						obj2 = obj;
						num = 5;
						break;
					}
					goto IL_0114;
				default:
				{
					LocalStorageComponent localStorageComponent = FakeStoryDataProvider.GetLocalStorage();
					if (localStorageComponent == null)
					{
						localStorageComponent2 = localStorageComponent;
						num = 1;
					}
					else
					{
						localStorageComponent2 = localStorageComponent;
						num = 2;
					}
					break;
				}
				case 8:
					num = ((!int.TryParse(text, out result)) ? 3 : 7);
					break;
				case 5:
					obj = string.Empty;
					goto IL_0114;
				case 7:
					return result == (int)characterIP;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_00fa:
					obj4 = obj3;
					num = 4;
					break;
					IL_0114:
					obj2 = obj;
					num = 9;
					break;
				}
			}
		}

		public bool IsCharacterScheduleAndWatchedInHistory(int scheduleID, List<IPCharacterEnum> characters, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType)
		{
			return (byte)(0) != 0;
		}

		public bool IsScheduleInHistoryRange(int scheduleID, int startScheduleID = -1, int endScheduleID = -1)
		{
			int num = 3;
			int num8 = default;
			int num9 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num10;
				int num6;
				int num5;
				switch (num)
				{
				case 8:
					num10 = 1;
					goto IL_010a;
				case 7:
				{
					int num7 = num8;
					if (endScheduleID >= 0)
					{
						num9 = num7;
						num = 2;
					}
					else
					{
						num9 = num7;
						num = 1;
					}
					break;
				}
				case 2:
					num6 = num9;
					num5 = ((((scheduleID > endScheduleID) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_012e;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((((FakeStoryDataProvider)(this)).GetScheduleID() > 0) ? 6 : 5);
					break;
				case 4:
					num10 = ((((scheduleID < startScheduleID) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_010a;
				case 1:
					num6 = num9;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012e;
				case 6:
					num = ((startScheduleID >= 0) ? 4 : 8);
					break;
				case 0:
					{
						int num2 = num3;
						bool flag = (byte)num4 != 0;
						return (byte)((uint)num2 & (flag ? 1u : 0u)) != 0;
					}
					IL_012e:
					num4 = num5;
					num3 = num6;
					num = 0;
					break;
					IL_010a:
					num8 = num10;
					num = 7;
					break;
				}
			}
		}

		public int GetCharacterScheduleCountInHistoryRange(IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType = -1, int startScheduleID = -1, int endScheduleID = -1)
		{
			return ExprUtility.Multiply((-1691519837), (0));
		}

		public bool IsCharacterHealedInHistoryRange(IPCharacterEnum characterIP, int startScheduleID = -1, int endScheduleID = -1)
		{
			return (byte)(0) != 0;
		}

		public bool IsCharacterLastMatchMVP(int battleCharacterID)
		{
			return (byte)(0) != 0;
		}

		public int GetScheduleID()
		{
			int num = 4;
			object s = default;
			LocalStorageComponent localStorageComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 1:
				{
					if (!int.TryParse((string)s, out var result))
					{
						num = 5;
						break;
					}
					return result;
				}
				default:
				{
					LocalStorageComponent localStorageComponent2 = FakeStoryDataProvider.GetLocalStorage();
					if (localStorageComponent2 == null)
					{
						localStorageComponent = localStorageComponent2;
						num = 6;
					}
					else
					{
						localStorageComponent = localStorageComponent2;
						num = 3;
					}
					break;
				}
				case 2:
					obj3 = obj2;
					if (obj3 == null)
					{
						s = obj3;
						num = 0;
						break;
					}
					goto IL_00b5;
				case 0:
					obj3 = string.Empty;
					goto IL_00b5;
				case 6:
					obj = null;
					goto IL_009c;
				case 3:
					obj = ((LocalStorageComponent)(localStorageComponent)).GetStringGlobalPref((string)("IndexDialogue_ScheduleID"), (string)(""));
					goto IL_009c;
				case 5:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_009c:
					obj2 = obj;
					num = 2;
					break;
					IL_00b5:
					s = obj3;
					num = 1;
					break;
				}
			}
		}

		public cfg.Cultivation.EScheduleStageType GetScheduleStage()
		{
			int num = 1;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (cfg.Cultivation.EScheduleStageType)-1;
				case 0:
					return (cfg.Cultivation.EScheduleStageType)((LocalStorageComponent)(localStorageComponent)).GetIntGlobalPref((string)("IndexDialogue_ScheduleStage"), (-1));
				}
				LocalStorageComponent localStorageComponent2 = FakeStoryDataProvider.GetLocalStorage();
				if (localStorageComponent2 == null)
				{
					localStorageComponent = localStorageComponent2;
					num = 2;
				}
				else
				{
					localStorageComponent = localStorageComponent2;
					num = 0;
				}
			}
		}

		public int GetWeatherID()
		{
			int num = 2;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 0:
					return ((LocalStorageComponent)(localStorageComponent)).GetIntGlobalPref((string)("IndexDialogue_Weather"), (ExprUtility.Multiply((-1691519837), (0))));
				}
				LocalStorageComponent localStorageComponent2 = FakeStoryDataProvider.GetLocalStorage();
				if (localStorageComponent2 == null)
				{
					localStorageComponent = localStorageComponent2;
					num = 1;
				}
				else
				{
					localStorageComponent = localStorageComponent2;
					num = 0;
				}
			}
		}

		public int GetCultivateStartTimes()
		{
			return 0;
		}

		public int GetCurrentRegionID()
		{
			return 0;
		}

		public bool IsFirstCalendarDate()
		{
			return (byte)(1) != 0;
		}

		public void SetNightHealingCharacterIP(IPCharacterEnum characterIP)
		{
		}

		public bool IsAllMatchConditionArchived()
		{
			return (byte)(1) != 0;
		}

		public bool IsAnyMatchConditionArchived()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public IPCharacterEnum GetNightHealingCharacterIp()
		{
			return (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
		}

		public bool GetStageStoryFirstCharacterIsCurIp(int logicID, IPCharacterEnum characterIP)
		{
			return ((FakeStoryDataProvider)(this)).GetIPBySlot((0)) == characterIP;
		}

		[AsyncStateMachine(typeof(<RequestCultivateStoryAchievementComplete>d__57))]
		public unsafe ETTask<bool> RequestCultivateStoryAchievementComplete(int instanceID, int logicId, int storyId, int nodeId)
		{
			<RequestCultivateStoryAchievementComplete>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(FakeStoryDataProvider.<RequestCultivateStoryAchievementComplete>d__57*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public bool HasAssistCardEffect(Func<CultivationEffectData, bool> effectFilter)
		{
			int num = 5;
			object obj3 = default;
			object obj = default;
			LocalStorageComponent localStorageComponent2 = default;
			string value = default;
			while (true)
			{
				object obj4;
				object obj2;
				switch (num)
				{
				case 2:
					obj4 = null;
					goto IL_00c1;
				case 6:
					obj2 = obj3;
					if (obj2 == null)
					{
						obj = obj2;
						num = 4;
						break;
					}
					goto IL_00da;
				case 1:
					obj4 = ((LocalStorageComponent)(localStorageComponent2)).GetStringGlobalPref((string)("IndexDialogue_AssistCardId"), (string)(""));
					goto IL_00c1;
				default:
				{
					LocalStorageComponent localStorageComponent = FakeStoryDataProvider.GetLocalStorage();
					if (localStorageComponent == null)
					{
						localStorageComponent2 = localStorageComponent;
						num = 2;
					}
					else
					{
						localStorageComponent2 = localStorageComponent;
						num = 1;
					}
					break;
				}
				case 4:
					obj2 = string.Empty;
					goto IL_00da;
				case 0:
					value = (string)obj;
					num = ((!string.IsNullOrEmpty(value)) ? 7 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					{
						return (string.IsNullOrEmpty(value) ? 1 : 0) == 0;
					}
					IL_00c1:
					obj3 = obj4;
					num = 6;
					break;
					IL_00da:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}
	}
}
