namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.RelationToCharacter)]
	public class CultivationCharacterRelationToCharacterChecker : CultivationCharacterPropertyChecker<CultivationCharacterRelationToCharacterChangeInfo, Evt_CultivationCharacterRelationToCharacterChanged>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ZoneCultivateCharacterLikeInfo, int> <>9__0_0;

			internal int <CheckAndApply>b__0_0(ZoneCultivateCharacterLikeInfo x)
			{
				return ((ZoneCultivateCharacterLikeInfo)(x)).ToIpId;
			}
		}

		public unsafe override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			int num = 3;
			Func<ZoneCultivateCharacterLikeInfo, int> func2 = default;
			Func<ZoneCultivateCharacterLikeInfo, CultivationCharacterRelationData> func = default;
			RepeatedField<ZoneCultivateCharacterLikeInfo> repeatedField = default;
			int num3 = default;
			CultivationCharacterRelationData value = default;
			CultivationCharacterRelationData cultivationCharacterRelationData2 = default;
			while (true)
			{
				RepeatedField<ZoneCultivateCharacterLikeInfo> repeatedField2;
				Func<ZoneCultivateCharacterLikeInfo, CultivationCharacterRelationData> func3;
				Func<ZoneCultivateCharacterLikeInfo, int> func4;
				switch (num)
				{
				case 1:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).LikeToCharacter != null)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasLikeToCharacter)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					repeatedField2 = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).LikeToCharacter;
					func3 = CultivationScriptComponentSystem.GetRelationDataFromServer;
					func4 = <>c.<>9__0_0;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						repeatedField = repeatedField2;
						num = 4;
						break;
					}
					goto IL_00b1;
				case 4:
					repeatedField2 = repeatedField;
					func3 = func;
					func4 = (<>c.<>9__0_0 = (ZoneCultivateCharacterLikeInfo x) => ((ZoneCultivateCharacterLikeInfo)(x)).ToIpId);
					goto IL_00b1;
				case 2:
					{
						Dictionary<int, CultivationCharacterRelationData> dictionary = ServerDataConverter.ToMap((IEnumerable<ZoneCultivateCharacterLikeInfo>)(repeatedField), (Func<ZoneCultivateCharacterLikeInfo, CultivationCharacterRelationData>)(func), (Func<ZoneCultivateCharacterLikeInfo, int>)(func2));
						Dictionary<int, CultivationCharacterRelationData>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01b3:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
									{
										List<CultivationCharacterRelationToCharacterChangeInfo> changeInfos = ChangeInfos;
										CultivationCharacterRelationToCharacterChangeInfo item = default;
										((CultivationCharacterRelationToCharacterChangeInfo*)((nint)(&item)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP);
										((CultivationCharacterRelationToCharacterChangeInfo*)((nint)(&item)))->StoryCharacterID = (prevCharacter.StoryCharacterID);
										((CultivationCharacterRelationToCharacterChangeInfo*)((nint)(&item)))->Position = (prevCharacter.Position);
										item.DstCharacterIP = (cfg.ip_character.IPCharacterEnum)num3;
										item.PrevRelation = value.RelationValue;
										item.NextRelation = cultivationCharacterRelationData2.RelationValue;
										item.PrevGrade = value.RelationGrade;
										item.NextGrade = cultivationCharacterRelationData2.RelationGrade;
										changeInfos.Add(item);
										break;
									}
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00e7;
										}
										num = 3;
										continue;
									case 1:
										if (value.RelationValue != cultivationCharacterRelationData2.RelationValue)
										{
											num = 2;
											continue;
										}
										break;
									default:
										(num3, cultivationCharacterRelationData2) = enumerator.Current;
										if (prevCharacter.RelationToCharacters.TryGetValue(num3, out value))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_01b3;
									continue;
									end_IL_00e7:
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
						switch (0)
						{
						}
						prevCharacter.RelationToCharacters = dictionary;
						((DungeonComponent)(((Entity)(((CultivationCharacterPropertyChecker<CultivationCharacterRelationToCharacterChangeInfo, Evt_CultivationCharacterRelationToCharacterChanged>)(this)).Owner)).DungeonComp())).UpdateCharacterRelations((cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP), (Dictionary<int, cfg.Cultivation.ERelationGradeType>)(CultivationBattleComponentSystem.GetRelationToCharacters((Dictionary<int, CultivationCharacterRelationData>)(dictionary))));
						return;
					}
					IL_00b1:
					func2 = func4;
					func = func3;
					repeatedField = repeatedField2;
					num = 2;
					break;
				}
			}
		}
	}
}
