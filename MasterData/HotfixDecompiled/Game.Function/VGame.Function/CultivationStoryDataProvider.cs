namespace VGame.Function
{
	public class CultivationStoryDataProvider : IStoryDataProvider
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_0
		{
			public cfg.ip_character.IPCharacterEnum characterIP;

			internal bool <GetCharacterLocalEventCompleted>b__0(IPCharacterData x)
			{
				return x.IP == characterIP;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass46_0
		{
			public int logicID;

			internal bool <GetStageStoryFirstCharacterIsCurIp>b__0(CultivationStageLogicStoryData x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((CultivationStageLogicStoryData)(x)).LogicID == logicID;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((!((CultivationStageLogicStoryData)(x)).Completed) ? 2 : 1);
				}
			}
		}

		private readonly CultivationComponent _owner;

		public CultivationStoryDataProvider(CultivationComponent owner)
		{
			_owner = owner;
		}

		public int GetCharacterPositionByStoryID(int storyCharacterID)
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return -1;
				case 1:
					return cultivationCharacterData.Position;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByStoryID((storyCharacterID));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
			}
		}

		public int GetCharacterPressureByStoryID(int storyCharacterID)
		{
			int num = 1;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 0:
					return cultivationCharacterData.Pressure;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByStoryID((storyCharacterID));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
			}
		}

		public cfg.ip_character.IPCharacterEnum GetCharacterIpIdByStoryID(int storyCharacterID)
		{
			int num = 1;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (cfg.ip_character.IPCharacterEnum)(0);
				case 2:
					return cultivationCharacterData.IP;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByStoryID((storyCharacterID));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
				}
			}
		}

		public cfg.Cultivation.EFormInTeam GetCharacterTeamStateByStoryID(int storyCharacterID)
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (cfg.Cultivation.EFormInTeam)ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return cultivationCharacterData.FormInTeam;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByStoryID((storyCharacterID));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
			}
		}

		public string GetCharacterNameByIP(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData2 = default;
			object obj3 = default;
			object result = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 1:
					obj = cultivationCharacterData2.Name;
					goto IL_006d;
				default:
				{
					CultivationCharacterData cultivationCharacterData = ((CultivationStoryDataProvider)(this)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
					if (cultivationCharacterData == null)
					{
						cultivationCharacterData2 = cultivationCharacterData;
						num = 5;
					}
					else
					{
						cultivationCharacterData2 = cultivationCharacterData;
						num = 1;
					}
					break;
				}
				case 4:
					obj2 = obj3;
					if (obj2 == null)
					{
						result = obj2;
						num = 3;
						break;
					}
					goto IL_007f;
				case 3:
					obj2 = string.Empty;
					goto IL_007f;
				case 5:
					obj = null;
					goto IL_006d;
				case 2:
					{
						return (string)result;
					}
					IL_006d:
					obj3 = obj;
					num = 4;
					break;
					IL_007f:
					result = obj2;
					num = 2;
					break;
				}
			}
		}

		public List<int> GetCharacterStatusByIP(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationCharacterData = ((CultivationStoryDataProvider)(this)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
					if (cultivationCharacterData == null)
					{
						return new List<int>();
					}
					break;
				case 1:
				{
					List<int> list = new List<int>();
					using IEnumerator<CultivationCharacterStatusData> enumerator = ((CultivationCharacterData)(cultivationCharacterData)).GetStatusList((Func<CultivationCharacterStatusData, bool>)(null)).GetEnumerator();
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return list;
							}
							break;
						}
						CultivationCharacterStatusData current = enumerator.Current;
						list.Add(current.ID);
					}
				}
				}
				num = 1;
			}
		}

		public bool GetCharacterInTeamById(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			IEnumerable<CultivationCharacterData> enumerable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					enumerable = ((CultivationStoryDataProvider)(this)).GetCharactersByCondition((Func<CultivationCharacterData, bool>)(null));
					num = ((enumerable != null) ? 0 : 1);
					break;
				case 0:
				{
					using (IEnumerator<CultivationCharacterData> enumerator = enumerable.GetEnumerator())
					{
						while (true)
						{
							IL_0095:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_005f;
								case 2:
									return (byte)(1) != 0;
								}
								if (enumerator.Current.IP == characterIP)
								{
									num = 2;
									continue;
								}
								goto IL_0095;
								continue;
								end_IL_005f:
								break;
							}
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		public int GetCharacterPositionByIP(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return -1;
				case 2:
					return cultivationCharacterData.Position;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
				}
			}
		}

		public cfg.Cultivation.EFormInTeam GetCharacterTeamStateByIP(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (cfg.Cultivation.EFormInTeam)(0);
				case 1:
					return cultivationCharacterData.FormInTeam;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
			}
		}

		public int GetCharacterPressureByIP(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return cultivationCharacterData.Pressure;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
			}
		}

		public int GetStoryCharacterIdByIP(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 1;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 0:
					return cultivationCharacterData.StoryCharacterID;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
			}
		}

		public bool GetCharacterIsLeaderByIP(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return cultivationCharacterData.IsLeader;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
			}
		}

		public int GetStoryCharacterIdByPosition(int characterPosition)
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return cultivationCharacterData.StoryCharacterID;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByPosition((characterPosition));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
			}
		}

		public bool GetCharacterInteractableByPosition(int characterPosition)
		{
			int num = 1;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((CultivationCharacterData)(cultivationCharacterData)).IsInteractable();
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByPosition((characterPosition));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
				}
			}
		}

		public bool GetCharacterVisibleByPosition(int characterPosition)
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return ((CultivationCharacterData)(cultivationCharacterData)).IsVisible();
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByPosition((characterPosition));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
			}
		}

		public cfg.Cultivation.EFormInTeam GetCharacterTeamStateByPosition(int characterPosition)
		{
			int num = 1;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (cfg.Cultivation.EFormInTeam)(0);
				case 2:
					return cultivationCharacterData.FormInTeam;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByPosition((characterPosition));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
				}
			}
		}

		public cfg.ip_character.IPCharacterEnum GetCharacterIpIdByPosition(int characterPosition)
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (cfg.ip_character.IPCharacterEnum)(0);
				case 2:
					return cultivationCharacterData.IP;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByPosition((characterPosition));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
				}
			}
		}

		public cfg.ip_character.IPCharacterEnum GetDateCharacterIp()
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent2 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 4:
					obj3 = null;
					goto IL_007f;
				case 5:
					obj3 = ((CultivationScriptComponent)(cultivationScriptComponent2)).GetDateCharacter();
					goto IL_007f;
				case 2:
				{
					object obj4 = obj2;
					if (obj4 == null)
					{
						obj = obj4;
						num = 0;
					}
					else
					{
						obj = obj4;
						num = 3;
					}
					break;
				}
				default:
				{
					CultivationScriptComponent cultivationScriptComponent = ((CultivationStoryDataProvider)(this)).GetScriptComp();
					if (cultivationScriptComponent == null)
					{
						cultivationScriptComponent2 = cultivationScriptComponent;
						num = 4;
					}
					else
					{
						cultivationScriptComponent2 = cultivationScriptComponent;
						num = 5;
					}
					break;
				}
				case 0:
					return (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
				case 3:
					{
						return ((CultivationCharacterData)obj).IP;
					}
					IL_007f:
					obj2 = obj3;
					num = 2;
					break;
				}
			}
		}

		public bool IsAnyCharacterRelationBetween(cfg.ip_character.IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation)
		{
			int num = 0;
			CultivationScriptComponent cultivationScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((CultivationScriptComponent)(cultivationScriptComponent)).IsAnyCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)srcCharacterIP), (minRelation), (maxRelation));
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationStoryDataProvider)(this)).GetScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 1;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 2;
				}
			}
		}

		public bool IsAllCharacterRelationBetween(cfg.ip_character.IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation)
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((CultivationScriptComponent)(cultivationScriptComponent)).IsAllCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)srcCharacterIP), (minRelation), (maxRelation));
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationStoryDataProvider)(this)).GetScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 2;
				}
			}
		}

		public bool IsTargetCharacterRelationBetween(cfg.ip_character.IPCharacterEnum srcCharacterIP, cfg.ip_character.IPCharacterEnum dstCharacterIP, int minRelation, int maxRelation)
		{
			int num = 2;
			CultivationScriptComponent cultivationScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return ((CultivationScriptComponent)(cultivationScriptComponent)).IsTargetCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)srcCharacterIP), (cfg.ip_character.IPCharacterEnum)((int)dstCharacterIP), (minRelation), (maxRelation));
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationStoryDataProvider)(this)).GetScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 1;
				}
			}
		}

		public int GetRelationToPlayer(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 2:
					return cultivationCharacterData.RelationToPlayer;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationStoryDataProvider)(this)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
				}
			}
		}

		public int GetRelationToCharacter(cfg.ip_character.IPCharacterEnum srcCharacterIP, cfg.ip_character.IPCharacterEnum dstCharacterIP)
		{
			int num = 4;
			CultivationCharacterData cultivationCharacterData2 = default;
			CultivationCharacterRelationData cultivationCharacterRelationData = default;
			int? num3 = default;
			while (true)
			{
				int? num4;
				switch (num)
				{
				case 0:
					num4 = null;
					goto IL_00a4;
				case 2:
					num4 = null;
					goto IL_00a4;
				case 5:
				{
					CultivationCharacterRelationData cultivationCharacterRelationData2 = ((CultivationCharacterData)(cultivationCharacterData2)).GetRelationToCharacter((cfg.ip_character.IPCharacterEnum)((int)dstCharacterIP));
					if (cultivationCharacterRelationData2 == null)
					{
						cultivationCharacterRelationData = cultivationCharacterRelationData2;
						num = 2;
					}
					else
					{
						cultivationCharacterRelationData = cultivationCharacterRelationData2;
						num = 3;
					}
					break;
				}
				case 3:
					num4 = cultivationCharacterRelationData.RelationValue;
					goto IL_00a4;
				default:
				{
					CultivationCharacterData cultivationCharacterData = ((CultivationStoryDataProvider)(this)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)srcCharacterIP));
					if (cultivationCharacterData == null)
					{
						cultivationCharacterData2 = cultivationCharacterData;
						num = 0;
					}
					else
					{
						cultivationCharacterData2 = cultivationCharacterData;
						num = 5;
					}
					break;
				}
				case 1:
					{
						int? num2 = num3;
						return num2.GetValueOrDefault();
					}
					IL_00a4:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}

		public int GetCharacterCount(Func<CultivationCharacterData, bool> predicate = null)
		{
			int num = 0;
			IEnumerable<CultivationCharacterData> enumerable = default;
			while (true)
			{
				switch (num)
				{
				default:
					enumerable = ((CultivationStoryDataProvider)(this)).GetCharactersByCondition((Func<CultivationCharacterData, bool>)(predicate));
					num = ((enumerable != null) ? 1 : 2);
					break;
				case 2:
					return 0;
				case 1:
				{
					int num2 = 0;
					using IEnumerator<CultivationCharacterData> enumerator = enumerable.GetEnumerator();
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return num2;
							}
							break;
						}
						_ = enumerator.Current;
						num2 = ExprUtility.Add((num2), (1));
					}
				}
				}
			}
		}

		public int GetEditingCharacterPosition()
		{
			int num = 1;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return -1;
				case 0:
					return ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetEditingCharacterPosition();
				}
				CultivationScheduleComponent cultivationScheduleComponent2 = ((CultivationStoryDataProvider)(this)).GetScheduleComp();
				if (cultivationScheduleComponent2 == null)
				{
					cultivationScheduleComponent = cultivationScheduleComponent2;
					num = 2;
				}
				else
				{
					cultivationScheduleComponent = cultivationScheduleComponent2;
					num = 0;
				}
			}
		}

		public List<cfg.ip_character.IPCharacterEnum> GetCharacters()
		{
			int num = 0;
			IEnumerable<CultivationCharacterData> enumerable = default;
			while (true)
			{
				switch (num)
				{
				default:
					enumerable = ((CultivationStoryDataProvider)(this)).GetCharactersByCondition((Func<CultivationCharacterData, bool>)(null));
					if (enumerable == null)
					{
						return new List<cfg.ip_character.IPCharacterEnum>();
					}
					break;
				case 1:
				{
					List<cfg.ip_character.IPCharacterEnum> list = new List<cfg.ip_character.IPCharacterEnum>();
					using IEnumerator<CultivationCharacterData> enumerator = enumerable.GetEnumerator();
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return list;
							}
							break;
						}
						CultivationCharacterData current = enumerator.Current;
						list.Add(current.IP);
					}
				}
				}
				num = 1;
			}
		}

		public bool GetCharacterLocalEventCompleted(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			IPCharacterData iPCharacterData2 = default;
			CharacterComponent characterComponent = default;
			<>c__DisplayClass28_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return iPCharacterData2.RPUnlocked;
				case 3:
				{
					IPCharacterData iPCharacterData = ((CharacterComponent)(characterComponent)).GetIPCharacter((Func<IPCharacterData, bool>)(new Func<IPCharacterData, bool>(obj.<GetCharacterLocalEventCompleted>b__0)));
					if (iPCharacterData == null)
					{
						iPCharacterData2 = iPCharacterData;
						num = 0;
					}
					else
					{
						iPCharacterData2 = iPCharacterData;
						num = 1;
					}
					break;
				}
				default:
					obj = new <>c__DisplayClass28_0();
					obj.characterIP = characterIP;
					characterComponent = ((Entity)(((Entity)(_owner)).ClientScene())).CharacterComp();
					num = ((characterComponent == null) ? 4 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				}
			}
		}

		public EnumFightResult GetMatchResultInScheduleHistoryRange(int dungeonID, int startScheduleID = -1, int endScheduleID = -1)
		{
			int num = 0;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (EnumFightResult)(0);
				case 1:
					return ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetMatchResultInScheduleHistoryRange((dungeonID), (startScheduleID), (endScheduleID));
				}
				CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
				if (cultivationArchiveComponent2 == null)
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
				}
				else
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 1;
				}
			}
		}

		public EnumFightResult GetLastMatchResult()
		{
			int num = 1;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 4:
					obj4 = null;
					goto IL_0076;
				case 3:
					obj4 = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetLatestMatchScheduleHistory();
					goto IL_0076;
				default:
				{
					CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
					if (cultivationArchiveComponent2 == null)
					{
						cultivationArchiveComponent = cultivationArchiveComponent2;
						num = 4;
					}
					else
					{
						cultivationArchiveComponent = cultivationArchiveComponent2;
						num = 3;
					}
					break;
				}
				case 0:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj = obj2;
						num = 5;
					}
					else
					{
						obj = obj2;
						num = 2;
					}
					break;
				}
				case 5:
					return (EnumFightResult)(0);
				case 2:
					{
						return ((CultivationScheduleHistoryData)obj).MatchResult;
					}
					IL_0076:
					obj3 = obj4;
					num = 0;
					break;
				}
			}
		}

		public bool GetMatchScheduleHasCharacterByDungeonID(int dungeonID, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 4:
					obj4 = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetMatchScheduleHistoryByDungeonID((dungeonID));
					goto IL_0077;
				default:
				{
					CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
					if (cultivationArchiveComponent2 == null)
					{
						cultivationArchiveComponent = cultivationArchiveComponent2;
						num = 2;
					}
					else
					{
						cultivationArchiveComponent = cultivationArchiveComponent2;
						num = 4;
					}
					break;
				}
				case 2:
					obj4 = null;
					goto IL_0077;
				case 1:
					return (byte)(0) != 0;
				case 3:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj = obj2;
						num = 1;
					}
					else
					{
						obj = obj2;
						num = 5;
					}
					break;
				}
				case 5:
					{
						return ((CultivationScheduleHistoryData)(obj)).IsCharacterOnStage((cfg.ip_character.IPCharacterEnum)((int)characterIP));
					}
					IL_0077:
					obj3 = obj4;
					num = 3;
					break;
				}
			}
		}

		public bool IsCharacterScheduleAndWatchedInHistory(int scheduleID, List<cfg.ip_character.IPCharacterEnum> characters, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType)
		{
			int num = 1;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return ((CultivationArchiveComponent)(cultivationArchiveComponent)).IsCharacterScheduleAndWatchedInHistory((scheduleID), (List<cfg.ip_character.IPCharacterEnum>)(characters), (cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (scheduleSubType));
				}
				CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
				if (cultivationArchiveComponent2 == null)
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
				}
				else
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 0;
				}
			}
		}

		public bool IsScheduleInHistoryRange(int scheduleID, int startScheduleID = -1, int endScheduleID = -1)
		{
			int num = 1;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((CultivationArchiveComponent)(cultivationArchiveComponent)).IsScheduleInHistoryRange((scheduleID), (startScheduleID), (endScheduleID));
				}
				CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
				if (cultivationArchiveComponent2 == null)
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 0;
				}
				else
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
				}
			}
		}

		public int GetCharacterScheduleCountInHistoryRange(cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType = -1, int startScheduleID = -1, int endScheduleID = -1)
		{
			int num = 0;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetCharacterScheduleCountInHistoryRange((cfg.ip_character.IPCharacterEnum)((int)characterIP), (cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (scheduleSubType), (startScheduleID), (endScheduleID));
				}
				CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
				if (cultivationArchiveComponent2 == null)
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
				}
				else
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 1;
				}
			}
		}

		public bool IsCharacterHealedInHistoryRange(cfg.ip_character.IPCharacterEnum characterIP, int startScheduleID = -1, int endScheduleID = -1)
		{
			int num = 1;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return ((CultivationArchiveComponent)(cultivationArchiveComponent)).IsCharacterHealedInHistoryRange((cfg.ip_character.IPCharacterEnum)((int)characterIP), (startScheduleID), (endScheduleID));
				}
				CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
				if (cultivationArchiveComponent2 == null)
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
				}
				else
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 0;
				}
			}
		}

		public bool IsCharacterLastMatchMVP(int battleCharacterID)
		{
			int num = 8;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			object obj2 = default;
			EnumFightResult matchResult = default;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = null;
					goto IL_00f8;
				case 5:
					cultivationScheduleHistoryData = (CultivationScheduleHistoryData)obj2;
					num = ((cultivationScheduleHistoryData != null) ? 7 : 0);
					continue;
				case 6:
					if (matchResult != (EnumFightResult)3)
					{
						num = 4;
						continue;
					}
					goto IL_0067;
				case 7:
					matchResult = cultivationScheduleHistoryData.MatchResult;
					if (matchResult != (EnumFightResult)(1))
					{
						num = 6;
						continue;
					}
					goto IL_0067;
				case 2:
					obj = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetLatestMatchScheduleHistory();
					goto IL_00f8;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					{
						return ((CultivationScheduleHistoryData)(cultivationScheduleHistoryData)).GetMVPBattleCharacter() == battleCharacterID;
					}
					IL_0067:
					num = 3;
					continue;
					IL_00f8:
					obj2 = obj;
					num = 5;
					continue;
				}
				CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
				if (cultivationArchiveComponent2 == null)
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 1;
				}
				else
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
				}
			}
		}

		public int GetScheduleID()
		{
			return ((CultivationComponent)(_owner)).GetScheduleID();
		}

		public cfg.Cultivation.EScheduleStageType GetScheduleStage()
		{
			return ((CultivationComponent)(_owner)).GetScheduleStage();
		}

		public int GetWeatherID()
		{
			int num = 5;
			CultivationCalendarDateData cultivationCalendarDateData2 = default;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			int? num3 = default;
			while (true)
			{
				int? num4;
				switch (num)
				{
				case 4:
					num4 = cultivationCalendarDateData2.WeatherID;
					goto IL_00b8;
				case 0:
					num4 = null;
					goto IL_00b8;
				default:
				{
					CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
					if (cultivationArchiveComponent2 == null)
					{
						cultivationArchiveComponent = cultivationArchiveComponent2;
						num = 0;
					}
					else
					{
						cultivationArchiveComponent = cultivationArchiveComponent2;
						num = 3;
					}
					break;
				}
				case 1:
					num4 = null;
					goto IL_00b8;
				case 3:
				{
					CultivationCalendarDateData cultivationCalendarDateData = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetCalendarDate((((CultivationComponent)(_owner)).GetScheduleID()));
					if (cultivationCalendarDateData == null)
					{
						cultivationCalendarDateData2 = cultivationCalendarDateData;
						num = 1;
					}
					else
					{
						cultivationCalendarDateData2 = cultivationCalendarDateData;
						num = 4;
					}
					break;
				}
				case 2:
					{
						int? num2 = num3;
						return num2.GetValueOrDefault();
					}
					IL_00b8:
					num3 = num4;
					num = 2;
					break;
				}
			}
		}

		public int GetCultivateStartTimes()
		{
			return ((CultivationComponent)(_owner)).GetCurrentScriptStartCount();
		}

		public bool IsFirstCalendarDate()
		{
			int num = 1;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return ((CultivationArchiveComponent)(cultivationArchiveComponent)).IsFirstCalendarDate();
				}
				CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
				if (cultivationArchiveComponent2 == null)
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
				}
				else
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 0;
				}
			}
		}

		public void SetNightHealingCharacterIP(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((CultivationScheduleComponent)(cultivationScheduleComponent)).SetNightHealingCharacterIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
					return;
				}
				CultivationScheduleComponent cultivationScheduleComponent2 = ((CultivationStoryDataProvider)(this)).GetScheduleComp();
				if (cultivationScheduleComponent2 == null)
				{
					cultivationScheduleComponent = cultivationScheduleComponent2;
					num = 1;
				}
				else
				{
					cultivationScheduleComponent = cultivationScheduleComponent2;
					num = 2;
				}
			}
		}

		public bool IsAllMatchConditionArchived()
		{
			int num = 0;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return ((CultivationArchiveComponent)(cultivationArchiveComponent)).IsAllMatchConditionAchieved();
				}
				CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
				if (cultivationArchiveComponent2 == null)
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
				}
				else
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 1;
				}
			}
		}

		public bool IsAnyMatchConditionArchived()
		{
			int num = 1;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((CultivationArchiveComponent)(cultivationArchiveComponent)).IsAnyMatchConditionAchieved();
				}
				CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationStoryDataProvider)(this)).GetArchiveComp();
				if (cultivationArchiveComponent2 == null)
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 0;
				}
				else
				{
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
				}
			}
		}

		public cfg.ip_character.IPCharacterEnum GetNightHealingCharacterIp()
		{
			int num = 0;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (cfg.ip_character.IPCharacterEnum)(0);
				case 2:
					return ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetNightHealingCharacterIP();
				}
				CultivationScheduleComponent cultivationScheduleComponent2 = ((CultivationStoryDataProvider)(this)).GetScheduleComp();
				if (cultivationScheduleComponent2 == null)
				{
					cultivationScheduleComponent = cultivationScheduleComponent2;
					num = 1;
				}
				else
				{
					cultivationScheduleComponent = cultivationScheduleComponent2;
					num = 2;
				}
			}
		}

		public bool GetStageStoryFirstCharacterIsCurIp(int logicID, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 4;
			object obj2 = default;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			object obj3 = default;
			CultivationStoryComponent cultivationStoryComponent = default;
			<>c__DisplayClass46_0 obj7 = default;
			object obj5 = default;
			while (true)
			{
				object obj6;
				object obj;
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 7:
					obj6 = null;
					goto IL_00ee;
				case 5:
					obj = ((CultivationStageLogicStoryData)(obj2)).Characters;
					goto IL_0115;
				case 3:
					list = (List<cfg.ip_character.IPCharacterEnum>)obj3;
					if (list != null)
					{
						num = 1;
						continue;
					}
					goto IL_00be;
				case 8:
					obj6 = ((CultivationStoryComponent)(cultivationStoryComponent)).GetLogicStageStory((Func<CultivationStageLogicStoryData, bool>)(new Func<CultivationStageLogicStoryData, bool>(obj7.<GetStageStoryFirstCharacterIsCurIp>b__0)));
					goto IL_00ee;
				case 6:
					obj = null;
					goto IL_0115;
				case 2:
				{
					object obj4 = obj5;
					if (obj4 == null)
					{
						obj2 = obj4;
						num = 6;
					}
					else
					{
						obj2 = obj4;
						num = 5;
					}
					continue;
				}
				case 1:
					if (list.Count != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00be;
				case 9:
					{
						return list[0] == characterIP;
					}
					IL_00be:
					num = 0;
					continue;
					IL_0115:
					obj3 = obj;
					num = 3;
					continue;
					IL_00ee:
					obj5 = obj6;
					num = 2;
					continue;
				}
				obj7 = new <>c__DisplayClass46_0();
				obj7.logicID = logicID;
				CultivationStoryComponent cultivationStoryComponent2 = ((CultivationStoryDataProvider)(this)).GetStoryComp();
				if (cultivationStoryComponent2 == null)
				{
					cultivationStoryComponent = cultivationStoryComponent2;
					num = 7;
				}
				else
				{
					cultivationStoryComponent = cultivationStoryComponent2;
					num = 8;
				}
			}
		}

		public ETTask<bool> RequestCultivateStoryAchievementComplete(int instanceID, int logicId, int storyId, int nodeId)
		{
			return ((CultivationNetworkComponent)(((CultivationComponent)(_owner)).NetworkComp())).RequestCultivateStoryAchievementComplete((instanceID), (logicId), (storyId), (nodeId));
		}

		public bool HasAssistCardEffect(Func<CultivationEffectData, bool> effectFilter)
		{
			int num = 3;
			CultivationScriptComponent cultivationScriptComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetActiveAssistCardEffect((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (Func<CultivationEffectData, bool>)(effectFilter), (Func<Item_AssistCardData, bool>)(null));
					goto IL_0070;
				case 2:
					obj2 = null;
					goto IL_0070;
				case 0:
					{
						return obj != null;
					}
					IL_0070:
					obj = obj2;
					num = 0;
					continue;
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationStoryDataProvider)(this)).GetScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 2;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 1;
				}
			}
		}

		private CultivationScriptComponent GetScriptComp()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(_owner)).ScriptComp();
					if (cultivationScriptComponent == null)
					{
						break;
					}
					return cultivationScriptComponent;
				}
				case 0:
					Log.LogError((string)("[Cultivation][Story] 养成剧本组件为空，禁止在养成作用域外访问养成子组件数据"));
					return null;
				}
				num = 0;
			}
		}

		private CultivationScheduleComponent GetScheduleComp()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(_owner)).ScheduleComp();
					if (cultivationScheduleComponent == null)
					{
						break;
					}
					return cultivationScheduleComponent;
				}
				case 0:
					Log.LogError((string)("[Cultivation][Story] 养成安排组件为空，禁止在养成作用域外访问养成子组件数据"));
					return null;
				}
				num = 0;
			}
		}

		private CultivationStoryComponent GetStoryComp()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(_owner)).StoryComp();
					if (cultivationStoryComponent == null)
					{
						break;
					}
					return cultivationStoryComponent;
				}
				case 0:
					Log.LogError((string)("[Cultivation][Story] 养成剧情组件为空，禁止在养成作用域外访问养成子组件数据"));
					return null;
				}
				num = 0;
			}
		}

		private CultivationArchiveComponent GetArchiveComp()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)("[Cultivation][Story] 养成归档组件为空，禁止在养成作用域外访问养成子组件数据"));
					return null;
				}
				CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(_owner)).ArchiveComp();
				if (cultivationArchiveComponent == null)
				{
					num = 0;
					continue;
				}
				return cultivationArchiveComponent;
			}
		}

		private IEnumerable<CultivationCharacterData> GetCharactersByCondition(Func<CultivationCharacterData, bool> predicate = null)
		{
			int num = 2;
			CultivationScriptComponent cultivationScriptComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(predicate));
					goto IL_0064;
				case 3:
				{
					IEnumerable<CultivationCharacterData> enumerable = (IEnumerable<CultivationCharacterData>)obj2;
					if (enumerable == null)
					{
						return null;
					}
					return enumerable;
				}
				case 1:
					{
						obj = null;
						goto IL_0064;
					}
					IL_0064:
					obj2 = obj;
					num = 3;
					continue;
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationStoryDataProvider)(this)).GetScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 1;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
				}
			}
		}

		private CultivationCharacterData GetCharacterByStoryID(int storyCharacterID)
		{
			int num = 2;
			CultivationScriptComponent cultivationScriptComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByStoryID((storyCharacterID));
					goto IL_0064;
				case 3:
					obj2 = null;
					goto IL_0064;
				case 1:
					{
						CultivationCharacterData cultivationCharacterData = (CultivationCharacterData)obj;
						if (cultivationCharacterData == null)
						{
							return null;
						}
						return cultivationCharacterData;
					}
					IL_0064:
					obj = obj2;
					num = 1;
					continue;
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationStoryDataProvider)(this)).GetScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 3;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
				}
			}
		}

		private CultivationCharacterData GetCharacterByIP(cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			CultivationScriptComponent cultivationScriptComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
					goto IL_0064;
				case 0:
					obj2 = null;
					goto IL_0064;
				case 1:
					{
						CultivationCharacterData cultivationCharacterData = (CultivationCharacterData)obj;
						if (cultivationCharacterData == null)
						{
							return null;
						}
						return cultivationCharacterData;
					}
					IL_0064:
					obj = obj2;
					num = 1;
					continue;
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationStoryDataProvider)(this)).GetScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 3;
				}
			}
		}

		private CultivationCharacterData GetCharacterByPosition(int characterPosition)
		{
			int num = 1;
			object obj2 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_0064;
				case 2:
				{
					CultivationCharacterData cultivationCharacterData = (CultivationCharacterData)obj2;
					if (cultivationCharacterData == null)
					{
						return null;
					}
					return cultivationCharacterData;
				}
				case 3:
					{
						obj = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByPosition((characterPosition));
						goto IL_0064;
					}
					IL_0064:
					obj2 = obj;
					num = 2;
					continue;
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationStoryDataProvider)(this)).GetScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 3;
				}
			}
		}

		public int GetCurrentRegionID()
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((CultivationScriptComponent)(cultivationScriptComponent)).GetScheduleRegionID();
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationStoryDataProvider)(this)).GetScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 2;
				}
			}
		}
	}
}
