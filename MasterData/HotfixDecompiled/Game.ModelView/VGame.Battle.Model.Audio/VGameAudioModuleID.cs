namespace VGame.Battle.Model.Audio
{
	public static class VGameAudioModuleID
	{
		public const ulong SegmentSize = 10000uL;

		public const ulong SpecialSegmentStart = 100000uL;

		public const ulong SpecialSegmentEnd = 149999uL;

		public const ulong Music_Manual_Assign_Start = 100000uL;

		public const ulong Music_Auto_Assign_Start = 110000uL;

		public const ulong UI_Start = 120000uL;

		public const ulong Video_Start = 130000uL;

		public const ulong Voice_Start = 140000uL;

		public const ulong UI_Common = 120000uL;

		public const ulong UI_Battle = 120000uL;

		public const ulong UI_System = 120000uL;

		public const ulong Switch_Common = 120000uL;

		public const ulong Video_CriMana = 130000uL;

		public const ulong Video_Cutscene = 130000uL;

		public const ulong Music_Common = 110000uL;

		public const ulong Voice_narrative = 140000uL;

		public const ulong Auto = 0uL;

		public static readonly IReadOnlyList<ulong> AllAutoAssignSegmentStarts = new List<ulong>
		{
			(ulong)(120000),
			(ulong)130000,
			(ulong)(110000),
			(ulong)140000
		};

		public static bool TryGetSegmentStart(ulong instanceId, out ulong segmentStart)
		{
			int num = 5;
			int num2 = default;
			ulong num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_002a;
				case 0:
					segmentStart = num3;
					return (byte)(1) != 0;
				case 4:
					if (instanceId < (ulong)ExprUtility.Add(((long)num3), (10000)))
					{
						num = 0;
						break;
					}
					goto IL_0075;
				case 1:
					num3 = AllAutoAssignSegmentStarts[num2];
					if (instanceId >= num3)
					{
						num = 4;
						break;
					}
					goto IL_0075;
				case 3:
					num = ((num2 >= AllAutoAssignSegmentStarts.Count) ? 2 : 1);
					break;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				case 2:
					{
						segmentStart = (ulong)ExprUtility.Multiply((-1691519837), (0));
						return (byte)(0) != 0;
					}
					IL_0075:
					num = 6;
					break;
					IL_002a:
					num = 3;
					break;
				}
			}
		}

		public static ulong GetSegmentEnd(ulong segmentStart)
		{
			return (ulong)(ExprUtility.Add(((long)segmentStart), (10000)) - (1));
		}

		public unsafe static bool IsInManagedSegment(ulong instanceId)
		{
			ulong num = default;
			return VGameAudioModuleID.TryGetSegmentStart((instanceId), out *(ulong*)((UIntPtr)(&num)));
		}

		public static bool IsSegmentStart(ulong instanceId)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005f;
				case 4:
					num = ((AllAutoAssignSegmentStarts[num2] != instanceId) ? 5 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					num2 = 0;
					goto IL_005f;
				case 3:
					num = ((num2 < AllAutoAssignSegmentStarts.Count) ? 4 : 2);
					break;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_005f:
					num = 3;
					break;
				}
			}
		}
	}
}
