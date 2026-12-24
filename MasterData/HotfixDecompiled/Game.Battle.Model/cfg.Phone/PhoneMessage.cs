namespace cfg.Phone
{
	[Serializable]
	[Name("战斗音效公共参数", 0)]
	public sealed class PhoneMessage : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("condition")]
		[LubanName("condition")]
		private Condition __condition;

		[fsSerializeAs("condition_parameter")]
		[LubanName("condition_parameter")]
		private string __condition_parameter;

		[fsSerializeAs("resource_id")]
		[LubanName("resource_id")]
		private int __resource_id;

		[fsSerializeAs("repeat")]
		[LubanName("repeat")]
		private bool __repeat;

		public const int __ID__ = -1294875783;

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

		public Condition Condition
		{
			get
			{
				return __condition;
			}
			set
			{
				__condition = value;
			}
		}

		public string ConditionParameter
		{
			get
			{
				return __condition_parameter;
			}
			set
			{
				__condition_parameter = value;
			}
		}

		public int ResourceId
		{
			get
			{
				return __resource_id;
			}
			set
			{
				__resource_id = value;
			}
		}

		public bool Repeat
		{
			get
			{
				return __repeat;
			}
			set
			{
				__repeat = value;
			}
		}

		public PhoneMessage(ByteBuf _buf)
		{
			((PhoneMessage)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((PhoneMessage)(this)).Condition = (cfg.Phone.Condition)(((ByteBuf)(_buf)).ReadInt());
			((PhoneMessage)(this)).ConditionParameter = (string)(((ByteBuf)(_buf)).ReadString());
			((PhoneMessage)(this)).ResourceId = (((ByteBuf)(_buf)).ReadInt());
			((PhoneMessage)(this)).Repeat = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((PhoneMessage)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((PhoneMessage)(this)).Condition = (cfg.Phone.Condition)(((ByteBuf)(_buf)).ReadInt());
			((PhoneMessage)(this)).ConditionParameter = (string)(((ByteBuf)(_buf)).ReadString());
			((PhoneMessage)(this)).ResourceId = (((ByteBuf)(_buf)).ReadInt());
			((PhoneMessage)(this)).Repeat = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static PhoneMessage DeserializePhoneMessage(ByteBuf _buf)
		{
			return new PhoneMessage(_buf);
		}

		public override int GetTypeId()
		{
			return -1294875783;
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
			array[0] = "{ ID:";
			array[1] = ((PhoneMessage)(this)).ID.ToString();
			array[2] = ",Condition:";
			array[3] = ((PhoneMessage)(this)).Condition.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",ConditionParameter:";
			array[5] = ((PhoneMessage)(this)).ConditionParameter;
			array[6] = ",ResourceId:";
			array[7] = ((PhoneMessage)(this)).ResourceId.ToString();
			array[8] = ",Repeat:";
			array[9] = ((PhoneMessage)(this)).Repeat.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
