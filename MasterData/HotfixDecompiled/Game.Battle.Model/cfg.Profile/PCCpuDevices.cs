namespace cfg.Profile
{
	[Serializable]
	[Name("", 0)]
	public sealed class PCCpuDevices : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("grade")]
		[LubanName("grade")]
		private int __grade;

		[fsSerializeAs("match_name")]
		[LubanName("match_name")]
		private string __match_name;

		[fsSerializeAs("base_freq")]
		[LubanName("base_freq")]
		private float __base_freq;

		public const int __ID__ = 594868397;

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

		public string MatchName
		{
			get
			{
				return __match_name;
			}
			set
			{
				__match_name = value;
			}
		}

		public float BaseFreq
		{
			get
			{
				return __base_freq;
			}
			set
			{
				__base_freq = value;
			}
		}

		public PCCpuDevices(ByteBuf _buf)
		{
			((PCCpuDevices)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuDevices)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuDevices)(this)).MatchName = (string)(((ByteBuf)(_buf)).ReadString());
			((PCCpuDevices)(this)).BaseFreq = (((ByteBuf)(_buf)).ReadFloat());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((PCCpuDevices)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuDevices)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuDevices)(this)).MatchName = (string)(((ByteBuf)(_buf)).ReadString());
			((PCCpuDevices)(this)).BaseFreq = (((ByteBuf)(_buf)).ReadFloat());
		}

		public static PCCpuDevices DeserializePCCpuDevices(ByteBuf _buf)
		{
			return new PCCpuDevices(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1975722742), (1454889563));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Id:";
			array[1] = ((PCCpuDevices)(this)).Id.ToString();
			array[2] = ",Grade:";
			array[3] = ((PCCpuDevices)(this)).Grade.ToString();
			array[4] = ",MatchName:";
			array[5] = ((PCCpuDevices)(this)).MatchName;
			array[6] = ",BaseFreq:";
			array[7] = ((PCCpuDevices)(this)).BaseFreq.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((PCCpuDevices)(this)).MatchName.ToString();
		}
	}
}
