namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.MatchSettlement)]
	public class CultivationMatchSettlementStage : CultivationCommonMatchSettlementStage
	{
		protected override void OnPrepare(BattleSettleData settleData)
		{
			ViewData = BattleSettleUtils.GetCultivationSettleData((BattleSettleData)(settleData), (EDungeonType)(1));
			((CultivationMatchSettlementStage)(this)).RecordCultivationBattleHistory((BattleSettleData)(settleData));
		}

		private void RecordCultivationBattleHistory(BattleSettleData data)
		{
			switch (0)
			{
			default:
			{
				List<ZoneCultivateCharacterMatchHistoryInfo> list = new List<ZoneCultivateCharacterMatchHistoryInfo>();
				List<CharacterSettleData>.Enumerator enumerator = data.Characters.GetEnumerator();
				int num;
				try
				{
					ZoneCultivateCharacterMatchHistoryInfo zoneCultivateCharacterMatchHistoryInfo2 = default;
					ZoneCultivateCharacterMatchHistoryInfo zoneCultivateCharacterMatchHistoryInfo3 = default;
					List<ZoneCultivateCharacterMatchHistoryInfo> list2 = default;
					int num3 = default;
					ZoneCultivateCharacterMatchHistoryInfo zoneCultivateCharacterMatchHistoryInfo6 = default;
					ZoneCultivateCharacterMatchHistoryInfo zoneCultivateCharacterMatchHistoryInfo7 = default;
					List<ZoneCultivateCharacterMatchHistoryInfo> list4 = default;
					while (true)
					{
						IL_0058:
						num = 4;
						while (true)
						{
							List<ZoneCultivateCharacterMatchHistoryInfo> list3;
							ZoneCultivateCharacterMatchHistoryInfo zoneCultivateCharacterMatchHistoryInfo4;
							ZoneCultivateCharacterMatchHistoryInfo zoneCultivateCharacterMatchHistoryInfo5;
							int num2;
							switch (num)
							{
							default:
							{
								CharacterSettleData current = enumerator.Current;
								ZoneCultivateCharacterMatchHistoryInfo zoneCultivateCharacterMatchHistoryInfo = new ZoneCultivateCharacterMatchHistoryInfo();
								((ZoneCultivateCharacterMatchHistoryInfo)(zoneCultivateCharacterMatchHistoryInfo)).IpId = ((int)current.ipID);
								((ZoneCultivateCharacterMatchHistoryInfo)(zoneCultivateCharacterMatchHistoryInfo)).BattleVtypeId = (current.vTypeID);
								((ZoneCultivateCharacterMatchHistoryInfo)(zoneCultivateCharacterMatchHistoryInfo)).BattleStyleId = (current.styleID);
								((ZoneCultivateCharacterMatchHistoryInfo)(zoneCultivateCharacterMatchHistoryInfo)).TeamPosition = (current.teamIndex);
								((ZoneCultivateCharacterMatchHistoryInfo)(zoneCultivateCharacterMatchHistoryInfo)).OnStage = (current.isOnStage);
								((ZoneCultivateCharacterMatchHistoryInfo)(zoneCultivateCharacterMatchHistoryInfo)).Score = ((int)current.score);
								if (!current.isMvp)
								{
									zoneCultivateCharacterMatchHistoryInfo2 = zoneCultivateCharacterMatchHistoryInfo;
									zoneCultivateCharacterMatchHistoryInfo3 = zoneCultivateCharacterMatchHistoryInfo;
									list2 = list;
									num = 1;
								}
								else
								{
									zoneCultivateCharacterMatchHistoryInfo2 = zoneCultivateCharacterMatchHistoryInfo;
									zoneCultivateCharacterMatchHistoryInfo3 = zoneCultivateCharacterMatchHistoryInfo;
									list2 = list;
									num = 3;
								}
								continue;
							}
							case 3:
								list3 = list2;
								zoneCultivateCharacterMatchHistoryInfo4 = zoneCultivateCharacterMatchHistoryInfo3;
								zoneCultivateCharacterMatchHistoryInfo5 = zoneCultivateCharacterMatchHistoryInfo2;
								num2 = 1;
								break;
							case 1:
								list3 = list2;
								zoneCultivateCharacterMatchHistoryInfo4 = zoneCultivateCharacterMatchHistoryInfo3;
								zoneCultivateCharacterMatchHistoryInfo5 = zoneCultivateCharacterMatchHistoryInfo2;
								num2 = 0;
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_003b;
							case 2:
								goto IL_011e;
							}
							num3 = num2;
							zoneCultivateCharacterMatchHistoryInfo6 = zoneCultivateCharacterMatchHistoryInfo5;
							zoneCultivateCharacterMatchHistoryInfo7 = zoneCultivateCharacterMatchHistoryInfo4;
							list4 = list3;
							num = 2;
							continue;
							IL_011e:
							List<ZoneCultivateCharacterMatchHistoryInfo> list5 = list4;
							ZoneCultivateCharacterMatchHistoryInfo item = zoneCultivateCharacterMatchHistoryInfo7;
							((ZoneCultivateCharacterMatchHistoryInfo)(zoneCultivateCharacterMatchHistoryInfo6)).IsMvp = (num3);
							list5.Add(item);
							goto IL_0058;
							continue;
							end_IL_003b:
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
				num = 0;
				CultivationArchiveComponent cultivationArchiveComponent = default;
				EnumFightResult matchResult = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 1:
						((CultivationArchiveComponent)(cultivationArchiveComponent)).RecordCharacterMatchHistory((data.DungeonID), (EnumFightResult)((int)matchResult), (IReadOnlyList<ZoneCultivateCharacterMatchHistoryInfo>)(list), (data.ScoreDelta));
						return;
					}
					matchResult = (EnumFightResult)data.MatchResult;
					CultivationArchiveComponent cultivationArchiveComponent2 = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).ArchiveComp();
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
			}
		}
	}
}
