namespace cfg.character
{
	[Serializable]
	[Name("傀儡跟随信息", 0)]
	public sealed class CPuppetFollowInfo : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("character_id")]
		[LubanName("character_id")]
		private int __character_id;

		[fsSerializeAs("offset_x")]
		[LubanName("offset_x")]
		private FP __offset_x;

		[fsSerializeAs("offset_y")]
		[LubanName("offset_y")]
		private FP __offset_y;

		[fsSerializeAs("offset_z")]
		[LubanName("offset_z")]
		private FP __offset_z;

		[fsSerializeAs("area_x")]
		[LubanName("area_x")]
		private FP __area_x;

		[fsSerializeAs("area_y")]
		[LubanName("area_y")]
		private FP __area_y;

		[fsSerializeAs("area_z")]
		[LubanName("area_z")]
		private FP __area_z;

		public const int __ID__ = -1329446863;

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

		public int CharacterId
		{
			get
			{
				return __character_id;
			}
			set
			{
				__character_id = value;
			}
		}

		public FP OffsetX
		{
			get
			{
				return __offset_x;
			}
			set
			{
				__offset_x = value;
			}
		}

		public FP OffsetY
		{
			get
			{
				return __offset_y;
			}
			set
			{
				__offset_y = value;
			}
		}

		public FP OffsetZ
		{
			get
			{
				return __offset_z;
			}
			set
			{
				__offset_z = value;
			}
		}

		public FP AreaX
		{
			get
			{
				return __area_x;
			}
			set
			{
				__area_x = value;
			}
		}

		public FP AreaY
		{
			get
			{
				return __area_y;
			}
			set
			{
				__area_y = value;
			}
		}

		public FP AreaZ
		{
			get
			{
				return __area_z;
			}
			set
			{
				__area_z = value;
			}
		}

		public CPuppetFollowInfo(ByteBuf _buf)
		{
			((CPuppetFollowInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CPuppetFollowInfo)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
			((CPuppetFollowInfo)(this)).OffsetX = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).OffsetY = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).OffsetZ = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).AreaX = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).AreaY = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).AreaZ = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CPuppetFollowInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CPuppetFollowInfo)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
			((CPuppetFollowInfo)(this)).OffsetX = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).OffsetY = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).OffsetZ = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).AreaX = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).AreaY = (((ByteBuf)(_buf)).ReadFP64());
			((CPuppetFollowInfo)(this)).AreaZ = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static CPuppetFollowInfo DeserializeCPuppetFollowInfo(ByteBuf _buf)
		{
			return new CPuppetFollowInfo(_buf);
		}

		public override int GetTypeId()
		{
			return -1329446863;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[17];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CPuppetFollowInfo)(this)).Id.ToString();
			array[2] = ",CharacterId:";
			array[3] = ((CPuppetFollowInfo)(this)).CharacterId.ToString();
			array[4] = ",OffsetX:";
			array[5] = ((CPuppetFollowInfo)(this)).OffsetX.ToString();
			array[6] = ",OffsetY:";
			array[7] = ((CPuppetFollowInfo)(this)).OffsetY.ToString();
			array[8] = ",OffsetZ:";
			array[9] = ((CPuppetFollowInfo)(this)).OffsetZ.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",AreaX:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CPuppetFollowInfo)(this)).AreaX.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",AreaY:";
			array[13] = ((CPuppetFollowInfo)(this)).AreaY.ToString();
			array[14] = ",AreaZ:";
			array[0x7FE0CA88 ^ 2145438343] = ((CPuppetFollowInfo)(this)).AreaZ.ToString();
			array[16] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
