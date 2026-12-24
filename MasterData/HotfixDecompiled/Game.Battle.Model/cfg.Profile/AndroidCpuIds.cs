namespace cfg.Profile
{
	[Serializable]
	[Name("", 0)]
	public sealed class AndroidCpuIds : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("ChipName")]
		[LubanName("ChipName")]
		private string __ChipName;

		[fsSerializeAs("MaxCpuFreq")]
		[LubanName("MaxCpuFreq")]
		private float __MaxCpuFreq;

		[fsSerializeAs("CPUName")]
		[LubanName("CPUName")]
		private string __CPUName;

		public const int __ID__ = -1261480070;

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

		public string ChipName
		{
			get
			{
				return __ChipName;
			}
			set
			{
				__ChipName = value;
			}
		}

		public float MaxCpuFreq
		{
			get
			{
				return __MaxCpuFreq;
			}
			set
			{
				__MaxCpuFreq = value;
			}
		}

		public string CPUName
		{
			get
			{
				return __CPUName;
			}
			set
			{
				__CPUName = value;
			}
		}

		public AndroidCpuIds(ByteBuf _buf)
		{
			((AndroidCpuIds)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((AndroidCpuIds)(this)).ChipName = (string)(((ByteBuf)(_buf)).ReadString());
			((AndroidCpuIds)(this)).MaxCpuFreq = (((ByteBuf)(_buf)).ReadFloat());
			((AndroidCpuIds)(this)).CPUName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((AndroidCpuIds)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((AndroidCpuIds)(this)).ChipName = (string)(((ByteBuf)(_buf)).ReadString());
			((AndroidCpuIds)(this)).MaxCpuFreq = (((ByteBuf)(_buf)).ReadFloat());
			((AndroidCpuIds)(this)).CPUName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static AndroidCpuIds DeserializeAndroidCpuIds(ByteBuf _buf)
		{
			return new AndroidCpuIds(_buf);
		}

		public override int GetTypeId()
		{
			return -1261480070;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((AndroidCpuIds)(this)).Id.ToString();
			array[2] = ",ChipName:";
			array[3] = ((AndroidCpuIds)(this)).ChipName;
			array[4] = ",MaxCpuFreq:";
			array[5] = ((AndroidCpuIds)(this)).MaxCpuFreq.ToString();
			array[6] = ",CPUName:";
			array[7] = ((AndroidCpuIds)(this)).CPUName;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((AndroidCpuIds)(this)).ChipName.ToString();
		}
	}
}
