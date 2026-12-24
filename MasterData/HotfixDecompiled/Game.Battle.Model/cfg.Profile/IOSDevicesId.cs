namespace cfg.Profile
{
	[Serializable]
	[Name("", 0)]
	public sealed class IOSDevicesId : BeanBase
	{
		[fsSerializeAs("cpuId")]
		[LubanName("cpuId")]
		private string __cpuId;

		[fsSerializeAs("DeviceIds")]
		[LubanName("DeviceIds")]
		private string[] __DeviceIds;

		public const int __ID__ = -1915706960;

		public string CpuId
		{
			get
			{
				return __cpuId;
			}
			set
			{
				__cpuId = value;
			}
		}

		public string[] DeviceIds
		{
			get
			{
				return __DeviceIds;
			}
			set
			{
				__DeviceIds = value;
			}
		}

		public IOSDevicesId(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((IOSDevicesId)(this)).CpuId = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((IOSDevicesId)(this)).DeviceIds = (new string[num3]);
					num2 = 0;
					break;
				case 1:
				{
					string text = ((ByteBuf)(_buf)).ReadString();
					((IOSDevicesId)(this)).DeviceIds[num2] = text;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				}
				num = 0;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1563_default;
			__obf_state_1563_default:
				((IOSDevicesId)(this)).CpuId = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((IOSDevicesId)(this)).DeviceIds = (new string[num3]);
				num2 = 0;
				goto IL_009d;
			__obf_state_1563_2:
				{
					string text = ((ByteBuf)(_buf)).ReadString();
					((IOSDevicesId)(this)).DeviceIds[num2] = text;
					num2 += 1;
					goto IL_009d;
				}
			__obf_state_1563_1:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1563_2;
				}
			IL_009d:
				goto __obf_state_1563_1;


		}

		public static IOSDevicesId DeserializeIOSDevicesId(ByteBuf _buf)
		{
			return new IOSDevicesId(_buf);
		}

		public override int GetTypeId()
		{
			return -1915706960;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CpuId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((IOSDevicesId)(this)).CpuId;
			array[2] = ",DeviceIds:";
			array[3] = StringUtil.CollectionToString((IEnumerable<string>)(((IOSDevicesId)(this)).DeviceIds));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
