namespace cfg.Profile
{
	[Serializable]
	[Name("", 0)]
	public sealed class PCCpuGenerationRules : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("brand")]
		[LubanName("brand")]
		private string __brand;

		[fsSerializeAs("tier")]
		[LubanName("tier")]
		private string __tier;

		[fsSerializeAs("generation")]
		[LubanName("generation")]
		private int __generation;

		[fsSerializeAs("grade")]
		[LubanName("grade")]
		private int __grade;

		public const int __ID__ = 806558351;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Brand
		{
			get
			{
				return __brand;
			}
			set
			{
				__brand = value;
			}
		}

		public string Tier
		{
			get
			{
				return __tier;
			}
			set
			{
				__tier = value;
			}
		}

		public int Generation
		{
			get
			{
				return __generation;
			}
			set
			{
				__generation = value;
			}
		}

		public int Grade
		{
			get
			{
				return __grade;
			}
			set
			{
				__grade = value;
			}
		}

		public PCCpuGenerationRules(ByteBuf _buf)
		{
			((PCCpuGenerationRules)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuGenerationRules)(this)).Brand = (string)(((ByteBuf)(_buf)).ReadString());
			((PCCpuGenerationRules)(this)).Tier = (string)(((ByteBuf)(_buf)).ReadString());
			((PCCpuGenerationRules)(this)).Generation = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuGenerationRules)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((PCCpuGenerationRules)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuGenerationRules)(this)).Brand = (string)(((ByteBuf)(_buf)).ReadString());
			((PCCpuGenerationRules)(this)).Tier = (string)(((ByteBuf)(_buf)).ReadString());
			((PCCpuGenerationRules)(this)).Generation = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuGenerationRules)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PCCpuGenerationRules DeserializePCCpuGenerationRules(ByteBuf _buf)
		{
			return new PCCpuGenerationRules(_buf);
		}

		public override int GetTypeId()
		{
			return 806558351;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ Id:";
			array[1] = ((PCCpuGenerationRules)(this)).Id.ToString();
			array[2] = ",Brand:";
			array[3] = ((PCCpuGenerationRules)(this)).Brand;
			array[4] = ",Tier:";
			array[5] = ((PCCpuGenerationRules)(this)).Tier;
			array[6] = ",Generation:";
			array[7] = ((PCCpuGenerationRules)(this)).Generation.ToString();
			array[8] = ",Grade:";
			array[9] = ((PCCpuGenerationRules)(this)).Grade.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
