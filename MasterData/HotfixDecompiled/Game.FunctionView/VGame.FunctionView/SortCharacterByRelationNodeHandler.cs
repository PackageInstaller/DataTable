namespace VGame.FunctionView
{
	public class SortCharacterByRelationNodeHandler : AExecTriggerNodeHandler<SortCharacterByRelationNode>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CultivationCharacterData> <>9__2_0;

			internal int <InitCharacterLs>b__2_0(CultivationCharacterData a, CultivationCharacterData b)
			{
				return b.RelationToPlayer.CompareTo(a.RelationToPlayer);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SortCharacterByRelationNodeHandler <>4__this;

			public SortCharacterByRelationNode flowNode;
		}

		protected override void RegisterCustomPorts(SortCharacterByRelationNode flowNode)
		{
			int num = 2;
			<>c__DisplayClass0_0 obj2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					<>c__DisplayClass0_0 obj = obj2;
					int index = num2;
					List<ValueOutput<int>> slotOutputLs = obj.flowNode.SlotOutputLs;
					SortCharacterByRelationNode sortCharacterByRelationNode = obj.flowNode;
					string text = ZString.Format((string)("好感度第{0}"), (ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					ValueHandler<int> valueHandler = () => ((SortCharacterByRelationNodeHandler)(obj.<>4__this)).GetCharacter((SortCharacterByRelationNode)(obj.flowNode), (index));
					string text2 = num2.ToString();
					TraceRt.ViewEnter((346828332));
					ValueOutput<int> item = ((FlowNode)(sortCharacterByRelationNode)).AddValueOutput((string)(text), (ValueHandler<int>)(valueHandler), (string)(text2));
					TraceRt.ViewExit();
					slotOutputLs.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				default:
					obj2 = new <>c__DisplayClass0_0();
					obj2.<>4__this = this;
					obj2.flowNode = flowNode;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
					if (num2 < 4)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		private int GetCharacter(SortCharacterByRelationNode flowNode, int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return flowNode.CharacterLs[index].StoryCharacterID;
				case 1:
					if (index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					goto IL_00ad;
				case 5:
					Log.LogError((string)("CharacterLs is null"));
					return 0;
				default:
					((SortCharacterByRelationNodeHandler)(this)).InitCharacterLs((SortCharacterByRelationNode)(flowNode));
					num = ((flowNode.CharacterLs != null) ? 1 : 5);
					break;
				case 3:
					if (index < flowNode.CharacterLs.Count)
					{
						num = 2;
						break;
					}
					goto IL_00ad;
				case 4:
					{
						return 0;
					}
					IL_00ad:
					num = 4;
					break;
				}
			}
		}

		private void InitCharacterLs(SortCharacterByRelationNode flowNode)
		{
			int num = 2;
			SortCharacterByRelationNode.ETeamType teamType = default;
			List<CultivationCharacterData> list = default;
			Comparison<CultivationCharacterData> comparison = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				List<CultivationCharacterData> list2;
				Comparison<CultivationCharacterData> comparison2;
				switch (num)
				{
				case 6:
					if (teamType != (SortCharacterByRelationNode.ETeamType)(1))
					{
						goto IL_0046;
					}
					num = 0;
					break;
				case 3:
					list2 = list;
					comparison2 = (<>c.<>9__2_0 = (CultivationCharacterData a, CultivationCharacterData b) => b.RelationToPlayer.CompareTo(a.RelationToPlayer));
					goto IL_010d;
				default:
					if (flowNode.CharacterLs != null)
					{
						return;
					}
					num = 1;
					break;
				case 4:
					list2 = flowNode.CharacterLs;
					comparison2 = <>c.<>9__2_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 3;
						break;
					}
					goto IL_010d;
				case 7:
					((SortCharacterByRelationNodeHandler)(this)).InitCultivationCharacters((SortCharacterByRelationNode)(flowNode), (IStoryDataProvider)(storyDataProvider));
					goto IL_0046;
				case 0:
					((SortCharacterByRelationNodeHandler)(this)).InitBattleCharacters((SortCharacterByRelationNode)(flowNode), (IStoryDataProvider)(storyDataProvider));
					goto IL_0046;
				case 1:
					flowNode.CharacterLs = new List<CultivationCharacterData>();
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					teamType = flowNode.TeamType;
					num = ((teamType != SortCharacterByRelationNode.ETeamType.Cultivation) ? 6 : 7);
					break;
				case 5:
					{
						list.Sort(comparison);
						return;
					}
					IL_010d:
					comparison = comparison2;
					list = list2;
					num = 5;
					break;
					IL_0046:
					num = 4;
					break;
				}
			}
		}

		private void InitCultivationCharacters(SortCharacterByRelationNode flowNode, IStoryDataProvider dataProvider)
		{
			if (dataProvider == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<IPCharacterEnum>.Enumerator enumerator = ((IStoryDataProvider)(dataProvider)).GetCharacters().GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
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
								return;
							}
							break;
						}
						IPCharacterEnum current = enumerator.Current;
						SortCharacterByRelationNodeHandler.TryAddCharacterFromProvider((IStoryDataProvider)(dataProvider), (IPCharacterEnum)((int)current), (List<CultivationCharacterData>)(flowNode.CharacterLs));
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
			}
			}
		}

		private unsafe void InitBattleCharacters(SortCharacterByRelationNode flowNode, IStoryDataProvider dataProvider)
		{
			int num = 5;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Scene scene = default;
			object obj3 = default;
			ref BattleWorldTeam reference = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					Log.LogError((string)("battle snapshot is null"));
					return;
				case 1:
					num3 = 0;
					goto IL_01f3;
				case 12:
					Log.LogError((string)("TeamList is empty"));
					return;
				case 9:
					num = ((((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount != 0) ? 6 : 12);
					continue;
				case 13:
					obj = ((Scene)(scene)).CurrentScene();
					break;
				case 11:
					obj = null;
					break;
				case 10:
					num3 += 1;
					goto IL_01f3;
				case 2:
				{
					object obj2 = obj3;
					TraceRt.ViewEnter((215698223));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(obj2));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot == null) ? 3 : 9);
					continue;
				}
				case 8:
				{
					int num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num3));
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((num4));
					if (num2 >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_0085;
				}
				default:
				{
					Scene scene2 = ((Node)(flowNode)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 11;
					}
					else
					{
						scene = scene2;
						num = 13;
					}
					continue;
				}
				case 4:
					if (num3 < reference.MemberCount)
					{
						num = 8;
						continue;
					}
					return;
				case 6:
					reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((0));
					if (reference.MemberCount == 0)
					{
						num = 7;
						continue;
					}
					if (dataProvider == null)
					{
						return;
					}
					num = 1;
					continue;
				case 7:
					Log.LogError((string)("members is empty"));
					return;
				case 0:
					{
						IPCharacterEnum iPCharacterEnum = SortCharacterByRelationNodeHandler.GetCharacterCharId((result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)).ConfigId));
						SortCharacterByRelationNodeHandler.TryAddCharacterFromProvider((IStoryDataProvider)(dataProvider), (IPCharacterEnum)((int)iPCharacterEnum), (List<CultivationCharacterData>)(flowNode.CharacterLs));
						goto IL_0085;
					}
					IL_01f3:
					num = 4;
					continue;
					IL_0085:
					num = 10;
					continue;
				}
				obj3 = obj;
				num = 2;
			}
		}

		private static void TryAddCharacterFromProvider(IStoryDataProvider dataProvider, IPCharacterEnum ip, List<CultivationCharacterData> list)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((IStoryDataProvider)(dataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)ip)))
					{
						return;
					}
					break;
				case 0:
					list.Add(new CultivationCharacterData
					{
						IP = ip,
						StoryCharacterID = ((IStoryDataProvider)(dataProvider)).GetStoryCharacterIdByIP((IPCharacterEnum)((int)ip)),
						RelationToPlayer = ((IStoryDataProvider)(dataProvider)).GetRelationToPlayer((IPCharacterEnum)((int)ip))
					});
					return;
				}
				num = 0;
			}
		}

		private static IPCharacterEnum GetCharacterCharId(int pBattleId)
		{
			int num = 2;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (IPCharacterEnum)(0);
				case 1:
					return ((CCharacter)(cCharacter)).IpId;
				}
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((pBattleId));
				num = ((cCharacter == null) ? 0 : 1);
			}
		}

		protected override void Exec(Flow flow, SortCharacterByRelationNode flowNode)
		{
			Log.LogInfo((string)("SwitchCharacterSlotWithPortNode executed"));
			FlowOutput output = flowNode.output;
			TraceRt.ViewEnter((361459162));
			((FlowOutput)(output)).Call((flow));
			TraceRt.ViewExit();
		}
	}
}
