namespace cfg.Profile
{
	[Serializable]
	[Name("", 0)]
	public sealed class DeviceProfile : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("grade")]
		[LubanName("grade")]
		private int __grade;

		[fsSerializeAs("device_type")]
		[LubanName("device_type")]
		private EDeviceType __device_type;

		[fsSerializeAs("CPU")]
		[LubanName("CPU")]
		private string[] __CPU;

		[fsSerializeAs("CPUCoreNums")]
		[LubanName("CPUCoreNums")]
		private int __CPUCoreNums;

		[fsSerializeAs("CPUFrequency")]
		[LubanName("CPUFrequency")]
		private int __CPUFrequency;

		[fsSerializeAs("Mermroy")]
		[LubanName("Mermroy")]
		private int __Mermroy;

		[fsSerializeAs("GPUNameRegax")]
		[LubanName("GPUNameRegax")]
		private string[] __GPUNameRegax;

		[fsSerializeAs("CPUNameRegax")]
		[LubanName("CPUNameRegax")]
		private string[] __CPUNameRegax;

		public const int __ID__ = -1207828818;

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

		public string[] CPU
		{
			get
			{
				return __CPU;
			}
			set
			{
				__CPU = value;
			}
		}

		public int CPUCoreNums
		{
			get
			{
				return __CPUCoreNums;
			}
			set
			{
				__CPUCoreNums = value;
			}
		}

		public int CPUFrequency
		{
			get
			{
				return __CPUFrequency;
			}
			set
			{
				__CPUFrequency = value;
			}
		}

		public int Mermroy
		{
			get
			{
				return __Mermroy;
			}
			set
			{
				__Mermroy = value;
			}
		}

		public string[] GPUNameRegax
		{
			get
			{
				return __GPUNameRegax;
			}
			set
			{
				__GPUNameRegax = value;
			}
		}

		public string[] CPUNameRegax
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

		public DeviceProfile(ByteBuf _buf)
		{
			int num = 6;
			int num7 = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					string text3 = ((ByteBuf)(_buf)).ReadString();
					((DeviceProfile)(this)).GPUNameRegax[num7] = text3;
					num7 = ExprUtility.Add((num7), (1));
					goto IL_029d;
				}
				case 3:
					num = ((num4 < num5) ? 0 : 8);
					break;
				default:
					base..ctor();
					((DeviceProfile)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((DeviceProfile)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
					((DeviceProfile)(this)).DeviceType = (EDeviceType)(((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DeviceProfile)(this)).CPU = (new string[num5]);
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013b;
				case 4:
					num = ((num7 < num6) ? 7 : 2);
					break;
				case 8:
					((DeviceProfile)(this)).CPUCoreNums = (((ByteBuf)(_buf)).ReadInt());
					((DeviceProfile)(this)).CPUFrequency = (((ByteBuf)(_buf)).ReadInt());
					((DeviceProfile)(this)).Mermroy = (((ByteBuf)(_buf)).ReadInt());
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DeviceProfile)(this)).GPUNameRegax = (new string[num6]);
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029d;
				case 0:
				{
					string text2 = ((ByteBuf)(_buf)).ReadString();
					((DeviceProfile)(this)).CPU[num4] = text2;
					num4 = ExprUtility.Add((num4), (1));
					goto IL_013b;
				}
				case 5:
					if (num2 < num3)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DeviceProfile)(this)).CPUNameRegax = (new string[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008d;
				case 1:
					{
						string text = ((ByteBuf)(_buf)).ReadString();
						((DeviceProfile)(this)).CPUNameRegax[num2] = text;
						num2 += 1;
						goto IL_008d;
					}
					IL_008d:
					num = 5;
					break;
					IL_029d:
					num = 4;
					break;
					IL_013b:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 4;
			int num6 = default;
			int num4 = default;
			int num5 = default;
			int num7 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					string text2 = ((ByteBuf)(_buf)).ReadString();
					((DeviceProfile)(this)).GPUNameRegax[num6] = text2;
					num6 += 1;
					goto IL_027f;
				}
				case 2:
					if (num4 >= num5)
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					string text3 = ((ByteBuf)(_buf)).ReadString();
					((DeviceProfile)(this)).CPUNameRegax[num4] = text3;
					num4 += 1;
					goto IL_01ea;
				}
				case 0:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DeviceProfile)(this)).CPUNameRegax = (new string[num5]);
					num4 = 0;
					goto IL_01ea;
				case 5:
					((DeviceProfile)(this)).CPUCoreNums = (((ByteBuf)(_buf)).ReadInt());
					((DeviceProfile)(this)).CPUFrequency = (((ByteBuf)(_buf)).ReadInt());
					((DeviceProfile)(this)).Mermroy = (((ByteBuf)(_buf)).ReadInt());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DeviceProfile)(this)).GPUNameRegax = (new string[num7]);
					num6 = 0;
					goto IL_027f;
				case 6:
					num = ((num6 >= num7) ? 0 : 7);
					break;
				case 3:
					num = ((num3 < num2) ? 8 : 5);
					break;
				case 8:
				{
					string text = ((ByteBuf)(_buf)).ReadString();
					((DeviceProfile)(this)).CPU[num3] = text;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0273;
				}
				default:
					{
						((DeviceProfile)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
						((DeviceProfile)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
						((DeviceProfile)(this)).DeviceType = (EDeviceType)(((ByteBuf)(_buf)).ReadInt());
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((DeviceProfile)(this)).CPU = (new string[num2]);
						num3 = 0;
						goto IL_0273;
					}
					IL_0273:
					num = 3;
					break;
					IL_01ea:
					num = 2;
					break;
					IL_027f:
					num = 6;
					break;
				}
			}
		}

		public static DeviceProfile DeserializeDeviceProfile(ByteBuf _buf)
		{
			return new DeviceProfile(_buf);
		}

		public override int GetTypeId()
		{
			return -1207828818;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((DeviceProfile)(this)).Id.ToString();
			array[2] = ",Grade:";
			array[3] = ((DeviceProfile)(this)).Grade.ToString();
			array[4] = ",DeviceType:";
			array[5] = ((DeviceProfile)(this)).DeviceType.ToString();
			array[6] = ",CPU:";
			array[7] = StringUtil.CollectionToString((IEnumerable<string>)(((DeviceProfile)(this)).CPU));
			array[8] = ",CPUCoreNums:";
			array[9] = ((DeviceProfile)(this)).CPUCoreNums.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",CPUFrequency:";
			array[11] = ((DeviceProfile)(this)).CPUFrequency.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Mermroy:";
			array[13] = ((DeviceProfile)(this)).Mermroy.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",GPUNameRegax:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = StringUtil.CollectionToString((IEnumerable<string>)(((DeviceProfile)(this)).GPUNameRegax));
			array[16] = ",CPUNameRegax:";
			array[17] = StringUtil.CollectionToString((IEnumerable<string>)(((DeviceProfile)(this)).CPUNameRegax));
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return StringUtil.CollectionToString((IEnumerable<string>)(((DeviceProfile)(this)).GPUNameRegax)).ToString();
		}
	}
}
