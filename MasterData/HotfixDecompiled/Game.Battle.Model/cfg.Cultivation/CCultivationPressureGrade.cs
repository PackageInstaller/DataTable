namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationPressureGrade : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private EPressureGradeType __ID;

		[fsSerializeAs("Limit")]
		[LubanName("Limit")]
		private int __Limit;

		public const int __ID__ = 1524937863;

		public EPressureGradeType ID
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

		public int Limit
		{
			get
			{
				return __Limit;
			}
			set
			{
				__Limit = value;
			}
		}

		public CCultivationPressureGrade(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationPressureGrade)(this)).ID = (cfg.Cultivation.EPressureGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationPressureGrade)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationPressureGrade)(this)).ID = (cfg.Cultivation.EPressureGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationPressureGrade)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivationPressureGrade DeserializeCCultivationPressureGrade(ByteBuf _buf)
		{
			return new CCultivationPressureGrade(_buf);
		}

		public override int GetTypeId()
		{
			return 1524937863;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ID:";
			array[1] = ((cfg.Cultivation.CCultivationPressureGrade)(this)).ID.ToString();
			array[2] = ",Limit:";
			array[3] = ((cfg.Cultivation.CCultivationPressureGrade)(this)).Limit.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
