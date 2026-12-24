namespace VGame.Battle.Model
{
	public class DungeonTeamData
	{
		public int TeamID;

		public TeamSaveData SaveData;

		public TeamExtraBuildData ExtraBuildData;

		public string CustomTeamName;

		public string CustomTeamIcon;

		public GloryMemoryDungeonData GloryData;

		public void SetDisplayRating(cfg.Cultivation.CCultivationRatingStyle style, string overrideName = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00f6;
			IL_00f6:
			num = 7;
			goto IL_000b;
			IL_000b:
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle2 = default;
			GloryMemoryDungeonData gloryMemoryDungeonData4 = default;
			GloryMemoryDungeonData gloryMemoryDungeonData2 = default;
			DungeonTeamData dungeonTeamData = default;
			object obj = default;
			GloryMemoryDungeonData gloryMemoryDungeonData = default;
			while (true)
			{
				GloryMemoryDungeonData gloryMemoryDungeonData3;
				cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle;
				DungeonTeamData dungeonTeamData2;
				GloryMemoryDungeonData gloryMemoryDungeonData6;
				GloryMemoryDungeonData gloryMemoryDungeonData5;
				object obj2;
				switch (num)
				{
				case 9:
					gloryMemoryDungeonData3 = GloryData;
					cCultivationRatingStyle = style;
					if (TraceRt.On)
					{
						cCultivationRatingStyle2 = cCultivationRatingStyle;
						gloryMemoryDungeonData4 = gloryMemoryDungeonData3;
						num = 2;
						continue;
					}
					goto IL_015a;
				case 8:
					dungeonTeamData2 = this;
					gloryMemoryDungeonData6 = new GloryMemoryDungeonData();
					if (TraceRt.On)
					{
						gloryMemoryDungeonData2 = gloryMemoryDungeonData6;
						dungeonTeamData = dungeonTeamData2;
						num = 6;
						continue;
					}
					goto IL_013f;
				case 3:
					gloryMemoryDungeonData4.RatingStyle = cCultivationRatingStyle2;
					gloryMemoryDungeonData5 = GloryData;
					obj2 = overrideName;
					if (TraceRt.On)
					{
						obj = obj2;
						gloryMemoryDungeonData = gloryMemoryDungeonData5;
						num = 1;
						continue;
					}
					goto IL_0177;
				case 6:
					dungeonTeamData2 = dungeonTeamData;
					gloryMemoryDungeonData6 = gloryMemoryDungeonData2;
					TraceRt.WO((gloryMemoryDungeonData6), (202596837));
					goto IL_013f;
				case 7:
					if (GloryData == null)
					{
						num = 8;
						continue;
					}
					goto IL_00d0;
				case 1:
					gloryMemoryDungeonData5 = gloryMemoryDungeonData;
					obj2 = obj;
					TraceRt.WO((obj2), (428622481));
					goto IL_0177;
				case 2:
					gloryMemoryDungeonData3 = gloryMemoryDungeonData4;
					cCultivationRatingStyle = cCultivationRatingStyle2;
					TraceRt.WO((cCultivationRatingStyle), (472589164));
					goto IL_015a;
				case 5:
					dungeonTeamData.GloryData = gloryMemoryDungeonData2;
					goto IL_00d0;
				case 4:
					{
						gloryMemoryDungeonData.RatingNameOverride = (string)obj;
						return;
					}
					IL_013f:
					gloryMemoryDungeonData2 = gloryMemoryDungeonData6;
					dungeonTeamData = dungeonTeamData2;
					num = 5;
					continue;
					IL_00d0:
					num = 9;
					continue;
					IL_0177:
					obj = obj2;
					gloryMemoryDungeonData = gloryMemoryDungeonData5;
					num = 4;
					continue;
					IL_015a:
					cCultivationRatingStyle2 = cCultivationRatingStyle;
					gloryMemoryDungeonData4 = gloryMemoryDungeonData3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((445771331));
			goto IL_00f6;
		}
	}
}
