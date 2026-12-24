namespace cfg.Profile
{
	[Serializable]
	[Name("", 0)]
	public sealed class SpecialDevices : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("device_type")]
		[LubanName("device_type")]
		private EDeviceType __device_type;

		[fsSerializeAs("match_type")]
		[LubanName("match_type")]
		private EDeviceMatchType __match_type;

		[fsSerializeAs("match_value")]
		[LubanName("match_value")]
		private string __match_value;

		[fsSerializeAs("grade")]
		[LubanName("grade")]
		private int __grade;

		public const int __ID__ = -143666935;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public EDeviceType DeviceType
		{
			get
			{
				return __device_type;
			}
			set
			{
				__device_type = value;
			}
		}

		public EDeviceMatchType MatchType
		{
			get
			{
				return __match_type;
			}
			set
			{
				__match_type = value;
			}
		}

		public string MatchValue
		{
			get
			{
				return __match_value;
			}
			set
			{
				__match_value = value;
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

		public SpecialDevices(ByteBuf _buf)
		{
			((SpecialDevices)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((SpecialDevices)(this)).DeviceType = (EDeviceType)(((ByteBuf)(_buf)).ReadInt());
			((SpecialDevices)(this)).MatchType = (EDeviceMatchType)(((ByteBuf)(_buf)).ReadInt());
			((SpecialDevices)(this)).MatchValue = (string)(((ByteBuf)(_buf)).ReadString());
			((SpecialDevices)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((SpecialDevices)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((SpecialDevices)(this)).DeviceType = (EDeviceType)(((ByteBuf)(_buf)).ReadInt());
			((SpecialDevices)(this)).MatchType = (EDeviceMatchType)(((ByteBuf)(_buf)).ReadInt());
			((SpecialDevices)(this)).MatchValue = (string)(((ByteBuf)(_buf)).ReadString());
			((SpecialDevices)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
		}

		public static SpecialDevices DeserializeSpecialDevices(ByteBuf _buf)
		{
			return new SpecialDevices(_buf);
		}

		public override int GetTypeId()
		{
			return -143666935;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((SpecialDevices)(this)).Id.ToString();
			array[2] = ",DeviceType:";
			array[3] = ((SpecialDevices)(this)).DeviceType.ToString();
			array[4] = ",MatchType:";
			array[5] = ((SpecialDevices)(this)).MatchType.ToString();
			array[6] = ",MatchValue:";
			array[7] = ((SpecialDevices)(this)).MatchValue;
			array[8] = ",Grade:";
			array[9] = ((SpecialDevices)(this)).Grade.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
