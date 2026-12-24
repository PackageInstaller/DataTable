namespace cfg.Profile
{
	[Serializable]
	[Name("", 0)]
	public sealed class AndroidCpuDevices : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("grade")]
		[LubanName("grade")]
		private int __grade;

		[fsSerializeAs("CPUNameRegax")]
		[LubanName("CPUNameRegax")]
		private string __CPUNameRegax;

		[fsSerializeAs("CPURegaxValue")]
		[LubanName("CPURegaxValue")]
		private int __CPURegaxValue;

		public const int __ID__ = 2140421279;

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

		public string CPUNameRegax
		{
			get
			{
				return __CPUNameRegax;
			}
			set
			{
				__CPUNameRegax = value;
			}
		}

		public int CPURegaxValue
		{
			get
			{
				return __CPURegaxValue;
			}
			set
			{
				__CPURegaxValue = value;
			}
		}

		public AndroidCpuDevices(ByteBuf _buf)
		{
			((AndroidCpuDevices)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((AndroidCpuDevices)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
			((AndroidCpuDevices)(this)).CPUNameRegax = (string)(((ByteBuf)(_buf)).ReadString());
			((AndroidCpuDevices)(this)).CPURegaxValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((AndroidCpuDevices)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((AndroidCpuDevices)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
			((AndroidCpuDevices)(this)).CPUNameRegax = (string)(((ByteBuf)(_buf)).ReadString());
			((AndroidCpuDevices)(this)).CPURegaxValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static AndroidCpuDevices DeserializeAndroidCpuDevices(ByteBuf _buf)
		{
			return new AndroidCpuDevices(_buf);
		}

		public override int GetTypeId()
		{
			return 2140421279;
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
			array[1] = ((AndroidCpuDevices)(this)).Id.ToString();
			array[2] = ",Grade:";
			array[3] = ((AndroidCpuDevices)(this)).Grade.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",CPUNameRegax:";
			array[5] = ((AndroidCpuDevices)(this)).CPUNameRegax;
			array[6] = ",CPURegaxValue:";
			array[7] = ((AndroidCpuDevices)(this)).CPURegaxValue.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((AndroidCpuDevices)(this)).CPUNameRegax.ToString();
		}
	}
}
