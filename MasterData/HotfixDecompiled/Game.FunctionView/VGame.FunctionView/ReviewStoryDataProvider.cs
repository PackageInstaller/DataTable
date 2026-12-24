namespace VGame.FunctionView
{
	public class ReviewStoryDataProvider : IStoryDataProvider
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateStoryAchievementComplete>d__52 : IAsyncStateMachine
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
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b4;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(0) != 0;
								break;
							}
							IL_00b4:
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

		private readonly int _storyId;

		private readonly CBasic _basic;

		private readonly List<IPCharacterEnum> _ipList;

		private readonly List<cfg.Cultivation.EFormInTeam> _teamStates;

		public ReviewStoryDataProvider(int storyId)
		{
			int num = 9;
			ReviewStoryDataProvider reviewStoryDataProvider3 = default;
			List<cfg.Cultivation.EFormInTeam> list = default;
			int num3 = default;
			CBasic cBasic2 = default;
			ReviewStoryDataProvider reviewStoryDataProvider = default;
			object basic = default;
			CBasic cBasic = default;
			int num2 = default;
			object obj4 = default;
			TBBasic tBBasic = default;
			object obj = default;
			while (true)
			{
				ReviewStoryDataProvider reviewStoryDataProvider2;
				object obj2;
				object obj5;
				object obj3;
				switch (num)
				{
				case 3:
					reviewStoryDataProvider2 = reviewStoryDataProvider3;
					obj2 = null;
					goto IL_02b3;
				case 18:
					_teamStates.Add(list[num3]);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00c1;
				case 2:
				{
					_teamStates = new List<cfg.Cultivation.EFormInTeam>();
					CBasic basic3 = _basic;
					if (basic3 == null)
					{
						cBasic2 = basic3;
						num = 10;
					}
					else
					{
						cBasic2 = basic3;
						num = 8;
					}
					continue;
				}
				case 6:
				{
					reviewStoryDataProvider._basic = (CBasic)basic;
					_ipList = new List<IPCharacterEnum>();
					CBasic basic2 = _basic;
					if (basic2 == null)
					{
						cBasic = basic2;
						num = 14;
					}
					else
					{
						cBasic = basic2;
						num = 13;
					}
					continue;
				}
				case 0:
					if (num3 < list.Count)
					{
						num = 18;
						continue;
					}
					goto IL_005d;
				case 1:
					Log.Warning((string)(ZString.Format((string)("[StoryReview] TBBasic.IpInTeamStates 数量({0})与 IpIds 数量({1})不一致 storyId:{2}"), (_teamStates.Count), (_ipList.Count), (storyId))));
					return;
				case 10:
					obj5 = null;
					goto IL_0303;
				case 12:
					if (num2 < ((CBasic)(_basic)).IpIds.Count)
					{
						num = 4;
						continue;
					}
					goto IL_01bf;
				case 15:
					num3 = 0;
					goto IL_00c1;
				case 16:
					if (obj4 != null)
					{
						num = 17;
						continue;
					}
					goto IL_01bf;
				case 11:
					if (_teamStates.Count != _ipList.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 8:
					obj5 = ((CBasic)(cBasic2)).IpInTeamStates;
					goto IL_0303;
				case 14:
					obj3 = null;
					goto IL_02dc;
				case 13:
					obj3 = ((CBasic)(cBasic)).IpIds;
					goto IL_02dc;
				case 7:
					reviewStoryDataProvider2 = reviewStoryDataProvider3;
					obj2 = ((TBBasic)(tBBasic)).GetOrDefault((storyId));
					goto IL_02b3;
				case 17:
					num2 = 0;
					goto IL_023d;
				case 5:
					list = (List<cfg.Cultivation.EFormInTeam>)obj;
					if (list != null)
					{
						num = 15;
						continue;
					}
					goto IL_005d;
				case 4:
					{
						_ipList.Add(((CBasic)(_basic)).IpIds[num2]);
						num2 += 1;
						goto IL_023d;
					}
					IL_02b3:
					basic = obj2;
					reviewStoryDataProvider = reviewStoryDataProvider2;
					num = 6;
					continue;
					IL_023d:
					num = 12;
					continue;
					IL_02dc:
					obj4 = obj3;
					num = 16;
					continue;
					IL_00c1:
					num = 0;
					continue;
					IL_01bf:
					num = 2;
					continue;
					IL_0303:
					obj = obj5;
					num = 5;
					continue;
					IL_005d:
					num = 11;
					continue;
				}
				base..ctor();
				_storyId = storyId;
				TBBasic tBBasic2 = ((Tables)(CfgManager.tables)).TBBasic;
				if (tBBasic2 == null)
				{
					tBBasic = tBBasic2;
					reviewStoryDataProvider3 = this;
					num = 3;
				}
				else
				{
					tBBasic = tBBasic2;
					reviewStoryDataProvider3 = this;
					num = 7;
				}
			}
		}

		public int GetCharacterPositionByStoryID(int storyCharacterID)
		{
			return -1;
		}

		public int GetCharacterPressureByStoryID(int storyCharacterID)
		{
			return 0;
		}

		public IPCharacterEnum GetCharacterIpIdByStoryID(int storyCharacterID)
		{
			return (IPCharacterEnum)(0);
		}

		public cfg.Cultivation.EFormInTeam GetCharacterTeamStateByStoryID(int storyCharacterID)
		{
			return (cfg.Cultivation.EFormInTeam)(0);
		}

		public string GetCharacterNameByIP(IPCharacterEnum characterIP)
		{
			int num = 3;
			CIPCharacter cIPCharacter = default;
			object obj2 = default;
			object result = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 0:
					obj3 = null;
					goto IL_0085;
				default:
				{
					CIPCharacter cIPCharacter2 = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((IPCharacterEnum)((int)characterIP));
					if (cIPCharacter2 == null)
					{
						cIPCharacter = cIPCharacter2;
						num = 0;
					}
					else
					{
						cIPCharacter = cIPCharacter2;
						num = 1;
					}
					break;
				}
				case 1:
					obj3 = ((CIPCharacter)(cIPCharacter)).Name;
					goto IL_0085;
				case 4:
					obj = obj2;
					if (obj == null)
					{
						result = obj;
						num = 5;
						break;
					}
					goto IL_009d;
				case 5:
					obj = string.Empty;
					goto IL_009d;
				case 2:
					{
						return (string)result;
					}
					IL_0085:
					obj2 = obj3;
					num = 4;
					break;
					IL_009d:
					result = obj;
					num = 2;
					break;
				}
			}
		}

		public List<int> GetCharacterStatusByIP(IPCharacterEnum characterIP)
		{
			return new List<int>();
		}

		public bool GetCharacterInTeamById(IPCharacterEnum characterIP)
		{
			return _ipList.Contains(characterIP);
		}

		public int GetCharacterPositionByIP(IPCharacterEnum characterIP)
		{
			switch (0)
			{
			default:
			{
				int num = _ipList.IndexOf(characterIP);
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
			int num = _ipList.IndexOf(characterIP);
			return ((ReviewStoryDataProvider)(this)).GetTeamStateAt((num));
		}

		public int GetCharacterPressureByIP(IPCharacterEnum characterIP)
		{
			return 0;
		}

		public int GetStoryCharacterIdByIP(IPCharacterEnum characterIP)
		{
			return ExprUtility.Multiply((-1691519837), (0));
		}

		public bool GetCharacterIsLeaderByIP(IPCharacterEnum characterIP)
		{
			return (byte)(0) != 0;
		}

		public int GetStoryCharacterIdByPosition(int characterPosition)
		{
			return 0;
		}

		public bool GetCharacterInteractableByPosition(int characterPosition)
		{
			return (byte)(1) != 0;
		}

		public bool GetCharacterVisibleByPosition(int characterPosition)
		{
			return (byte)(1) != 0;
		}

		public cfg.Cultivation.EFormInTeam GetCharacterTeamStateByPosition(int characterPosition)
		{
			return ((ReviewStoryDataProvider)(this)).GetTeamStateAt((characterPosition));
		}

		public IPCharacterEnum GetCharacterIpIdByPosition(int characterPosition)
		{
			int num2 = default;
						goto __obf_state_331_default;
			__obf_state_331_0:
				if (num2 < _ipList.Count)
				{
					goto __obf_state_331_1;
				}
				goto IL_005d;
			__obf_state_331_default:
				num2 = characterPosition;
				if (num2 >= 0)
				{
					goto __obf_state_331_0;
				}
				goto IL_005d;
			__obf_state_331_1:
				return _ipList[num2];
			__obf_state_331_3:
				{
					return (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
				}
			IL_005d:
				goto __obf_state_331_3;


		}

		public IPCharacterEnum GetDateCharacterIp()
		{
			return (IPCharacterEnum)(0);
		}

		public bool IsAnyCharacterRelationBetween(IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation)
		{
			return (byte)(0) != 0;
		}

		public bool IsAllCharacterRelationBetween(IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public bool IsTargetCharacterRelationBetween(IPCharacterEnum srcCharacterIP, IPCharacterEnum dstCharacterIP, int minRelation, int maxRelation)
		{
			return (byte)(0) != 0;
		}

		public int GetRelationToPlayer(IPCharacterEnum characterIP)
		{
			return ExprUtility.Multiply((-1691519837), (0));
		}

		public int GetRelationToCharacter(IPCharacterEnum srcCharacterIP, IPCharacterEnum dstCharacterIP)
		{
			return 0;
		}

		public int GetCharacterCount(Func<CultivationCharacterData, bool> predicate = null)
		{
			return _ipList.Count;
		}

		public int GetEditingCharacterPosition()
		{
			return -1;
		}

		public List<IPCharacterEnum> GetCharacters()
		{
			return new List<IPCharacterEnum>(_ipList);
		}

		public bool GetCharacterLocalEventCompleted(IPCharacterEnum characterIP)
		{
			return (byte)(1) != 0;
		}

		private cfg.Cultivation.EFormInTeam GetTeamStateAt(int index)
		{
						goto __obf_state_332_default;
			__obf_state_332_default:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_332_2;
				}
				goto IL_003f;
			__obf_state_332_3:
				return (cfg.Cultivation.EFormInTeam)(0);
			__obf_state_332_2:
				if (index >= _teamStates.Count)
				{
					goto IL_003f;
				}
				goto __obf_state_332_1;
			__obf_state_332_1:
				{
					return _teamStates[index];
				}
			IL_003f:
				goto __obf_state_332_3;


		}

		public EnumFightResult GetMatchResultInScheduleHistoryRange(int dungeonID, int startScheduleID = -1, int endScheduleID = -1)
		{
			return (EnumFightResult)ExprUtility.Multiply((-1691519837), (0));
		}

		public EnumFightResult GetLastMatchResult()
		{
			return (EnumFightResult)(0);
		}

		public bool GetMatchScheduleHasCharacterByDungeonID(int dungeonID, IPCharacterEnum characterIP)
		{
			return (byte)(0) != 0;
		}

		public bool IsCharacterScheduleAndWatchedInHistory(int scheduleID, List<IPCharacterEnum> characters, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public bool IsScheduleInHistoryRange(int scheduleID, int startScheduleID = -1, int endScheduleID = -1)
		{
			return (byte)(0) != 0;
		}

		public int GetCharacterScheduleCountInHistoryRange(IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType = -1, int startScheduleID = -1, int endScheduleID = -1)
		{
			return ExprUtility.Multiply((-1691519837), (0));
		}

		public bool IsCharacterHealedInHistoryRange(IPCharacterEnum characterIP, int startScheduleID = -1, int endScheduleID = -1)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public bool IsCharacterLastMatchMVP(int battleCharacterID)
		{
			return (byte)(0) != 0;
		}

		public int GetScheduleID()
		{
			int num = 2;
			CBasic cBasic = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 0:
					return ((CBasic)(cBasic)).ScheduleID;
				}
				CBasic basic = _basic;
				if (basic == null)
				{
					cBasic = basic;
					num = 1;
				}
				else
				{
					cBasic = basic;
					num = 0;
				}
			}
		}

		public cfg.Cultivation.EScheduleStageType GetScheduleStage()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_basic == null)
					{
						return (cfg.Cultivation.EScheduleStageType)-1;
					}
					break;
				case 1:
					return ((CBasic)(_basic)).ScheduleType;
				}
				num = 1;
			}
		}

		public int GetWeatherID()
		{
			int num = 1;
			CBasic cBasic = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((CBasic)(cBasic)).WeatherID;
				}
				CBasic basic = _basic;
				if (basic == null)
				{
					cBasic = basic;
					num = 0;
				}
				else
				{
					cBasic = basic;
					num = 2;
				}
			}
		}

		public int GetCurrentRegionID()
		{
			int num = 0;
			CBasic cBasic = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 2:
					return ((CBasic)(cBasic)).RegionID;
				}
				CBasic basic = _basic;
				if (basic == null)
				{
					cBasic = basic;
					num = 1;
				}
				else
				{
					cBasic = basic;
					num = 2;
				}
			}
		}

		public bool IsFirstCalendarDate()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
			return (byte)(1) != 0;
		}

		public IPCharacterEnum GetNightHealingCharacterIp()
		{
			return (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
		}

		public int GetCultivateStartTimes()
		{
			return 0;
		}

		public bool GetStageStoryFirstCharacterIsCurIp(int logicID, IPCharacterEnum characterIP)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return _ipList[0] == characterIP;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((_ipList.Count > 0) ? 2 : 0);
			}
		}

		[AsyncStateMachine(typeof(<RequestCultivateStoryAchievementComplete>d__52))]
		public unsafe ETTask<bool> RequestCultivateStoryAchievementComplete(int instanceID, int logicId, int storyId, int nodeId)
		{
			<RequestCultivateStoryAchievementComplete>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ReviewStoryDataProvider.<RequestCultivateStoryAchievementComplete>d__52*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public bool HasAssistCardEffect(Func<CultivationEffectData, bool> effectFilter)
		{
			return (byte)(0) != 0;
		}
	}
}
