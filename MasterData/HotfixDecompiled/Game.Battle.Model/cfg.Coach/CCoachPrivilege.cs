namespace cfg.Coach
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCoachPrivilege : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("NameTextID")]
		[LubanName("NameTextID")]
		private int __NameTextID;

		[fsSerializeAs("DescriptionTextID")]
		[LubanName("DescriptionTextID")]
		private int __DescriptionTextID;

		[fsSerializeAs("UnlockCoachLevel")]
		[LubanName("UnlockCoachLevel")]
		private int __UnlockCoachLevel;

		[fsSerializeAs("PrivilegeCountCost")]
		[LubanName("PrivilegeCountCost")]
		private int __PrivilegeCountCost;

		[fsSerializeAs("PrivilegePointCost")]
		[LubanName("PrivilegePointCost")]
		private int __PrivilegePointCost;

		[fsSerializeAs("PrivilegeEffect")]
		[LubanName("PrivilegeEffect")]
		private CoachEvaluationPrivilegeBase __PrivilegeEffect;

		public const int __ID__ = -592316186;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int NameTextID
		{
			get
			{
				return __NameTextID;
			}
			set
			{
				__NameTextID = value;
			}
		}

		public int DescriptionTextID
		{
			get
			{
				return __DescriptionTextID;
			}
			set
			{
				__DescriptionTextID = value;
			}
		}

		public int UnlockCoachLevel
		{
			get
			{
				return __UnlockCoachLevel;
			}
			set
			{
				__UnlockCoachLevel = value;
			}
		}

		public int PrivilegeCountCost
		{
			get
			{
				return __PrivilegeCountCost;
			}
			set
			{
				__PrivilegeCountCost = value;
			}
		}

		public int PrivilegePointCost
		{
			get
			{
				return __PrivilegePointCost;
			}
			set
			{
				__PrivilegePointCost = value;
			}
		}

		public CoachEvaluationPrivilegeBase PrivilegeEffect
		{
			get
			{
				return __PrivilegeEffect;
			}
			set
			{
				__PrivilegeEffect = value;
			}
		}

		public CCoachPrivilege(ByteBuf _buf)
		{
			((cfg.Coach.CCoachPrivilege)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect = (cfg.Coach.CoachEvaluationPrivilegeBase)(cfg.Coach.CoachEvaluationPrivilegeBase.DeserializeCoachEvaluationPrivilegeBase((ByteBuf)(_buf)));
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.CCoachPrivilege)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect = (cfg.Coach.CoachEvaluationPrivilegeBase)(cfg.Coach.CoachEvaluationPrivilegeBase.DeserializeCoachEvaluationPrivilegeBase((ByteBuf)(_buf)));
		}

		public static CCoachPrivilege DeserializeCCoachPrivilege(ByteBuf _buf)
		{
			return new CCoachPrivilege(_buf);
		}

		public override int GetTypeId()
		{
			return -592316186;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 0;
			CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((cfg.Coach.CoachEvaluationPrivilegeBase)(coachEvaluationPrivilegeBase)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2 = ((cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect;
				if (coachEvaluationPrivilegeBase2 == null)
				{
					coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
					num = 1;
				}
				else
				{
					coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
					num = 2;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 0;
			CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((cfg.Coach.CoachEvaluationPrivilegeBase)(coachEvaluationPrivilegeBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2 = ((cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect;
				if (coachEvaluationPrivilegeBase2 == null)
				{
					coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
					num = 1;
				}
				else
				{
					coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
					num = 2;
				}
			}
		}

		public override string ToString()
		{
			int num = 1;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_01ba;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = coachEvaluationPrivilegeBase.ToString();
					goto IL_01ba;
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[14] = ",}";
						return string.Concat(array);
					}
					IL_01ba:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				string[] array8 = new string[0x7FE0CA88 ^ 2145438343];
				array8[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
				array8[1] = ((cfg.Coach.CCoachPrivilege)(this)).ID.ToString();
				array8[2] = ",NameTextID:";
				array8[3] = ((cfg.Coach.CCoachPrivilege)(this)).NameTextID.ToString();
				array8[ExprUtility.Add((2018297415), (-2018297411))] = ",DescriptionTextID:";
				array8[5] = ((cfg.Coach.CCoachPrivilege)(this)).DescriptionTextID.ToString();
				array8[6] = ",UnlockCoachLevel:";
				array8[7] = ((cfg.Coach.CCoachPrivilege)(this)).UnlockCoachLevel.ToString();
				array8[8] = ",PrivilegeCountCost:";
				array8[9] = ((cfg.Coach.CCoachPrivilege)(this)).PrivilegeCountCost.ToString();
				array8[ExprUtility.Add((-201418147), (201418157))] = ",PrivilegePointCost:";
				array8[11] = ((cfg.Coach.CCoachPrivilege)(this)).PrivilegePointCost.ToString();
				array8[12] = ",PrivilegeEffect:";
				int num5 = 13;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2 = ((cfg.Coach.CCoachPrivilege)(this)).PrivilegeEffect;
				if (coachEvaluationPrivilegeBase2 == null)
				{
					coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
				else
				{
					coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public string DisplayName()
		{
			return ((cfg.Coach.CCoachPrivilege)(this)).NameTextID.ToString();
		}
	}
}
