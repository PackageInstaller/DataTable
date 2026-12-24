namespace cfg.Profile
{
	[Serializable]
	[Name("", 0)]
	public sealed class PCGpuDevices : BeanBase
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

		[fsSerializeAs("vram_mb")]
		[LubanName("vram_mb")]
		private int __vram_mb;

		public const int __ID__ = -191185623;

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

		public int VramMb
		{
			get
			{
				return __vram_mb;
			}
			set
			{
				__vram_mb = value;
			}
		}

		public PCGpuDevices(ByteBuf _buf)
		{
			((PCGpuDevices)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PCGpuDevices)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
			((PCGpuDevices)(this)).MatchName = (string)(((ByteBuf)(_buf)).ReadString());
			((PCGpuDevices)(this)).VramMb = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((PCGpuDevices)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PCGpuDevices)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
			((PCGpuDevices)(this)).MatchName = (string)(((ByteBuf)(_buf)).ReadString());
			((PCGpuDevices)(this)).VramMb = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PCGpuDevices DeserializePCGpuDevices(ByteBuf _buf)
		{
			return new PCGpuDevices(_buf);
		}

		public override int GetTypeId()
		{
			return -191185623;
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
			array[1] = ((PCGpuDevices)(this)).Id.ToString();
			array[2] = ",Grade:";
			array[3] = ((PCGpuDevices)(this)).Grade.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",MatchName:";
			array[5] = ((PCGpuDevices)(this)).MatchName;
			array[6] = ",VramMb:";
			array[7] = ((PCGpuDevices)(this)).VramMb.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((PCGpuDevices)(this)).MatchName.ToString();
		}
	}
}
