namespace VGame.Model
{
	public class CultivationCharacterStatusData : IEquatable<CultivationCharacterStatusData>
	{
		public int ID;

		public int StartScheduleID;

		public int StartScheduleStage;

		public long StartTimestamp;

		public int RemainingDays;

		public bool IsStatusVisible;

		public bool IsDurationVisible;

		public cfg.Cultivation.EStatusBuffType StatusBuffType;

		public List<CultivationEffectData> EffectList;

		public bool Equals(CultivationCharacterStatusData other)
		{
			int num = ((other == null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					if (StartTimestamp == other.StartTimestamp)
					{
						num = 0;
						break;
					}
					goto IL_005f;
				case 5:
					return ((IEnumerable<CultivationEffectData>)(EffectList)).SequenceEqual((IEnumerable<CultivationEffectData>)(other.EffectList));
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					if (ID == other.ID)
					{
						num = 3;
						break;
					}
					goto IL_005f;
				case 1:
					num = ((this == other) ? 2 : 7);
					break;
				case 0:
					if (RemainingDays == other.RemainingDays)
					{
						num = 5;
						break;
					}
					goto IL_005f;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_005f:
					num = 4;
					break;
				}
			}
		}
	}
}
