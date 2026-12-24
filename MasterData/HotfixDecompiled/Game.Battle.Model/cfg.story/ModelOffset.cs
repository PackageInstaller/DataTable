namespace cfg.story
{
	[Serializable]
	public sealed class ModelOffset : BeanBase
	{
		[fsSerializeAs("AvatarType")]
		[LubanName("AvatarType")]
		private cfg.dialogue.AvatarType __AvatarType;

		[fsSerializeAs("OffsetX")]
		[LubanName("OffsetX")]
		private int __OffsetX;

		[fsSerializeAs("OffsetY")]
		[LubanName("OffsetY")]
		private int __OffsetY;

		[fsSerializeAs("OffsetZ")]
		[LubanName("OffsetZ")]
		private int __OffsetZ;

		public const int __ID__ = -1810294397;

		public cfg.dialogue.AvatarType AvatarType
		{
			get
			{
				return __AvatarType;
			}
			set
			{
				__AvatarType = value;
			}
		}

		public int OffsetX
		{
			get
			{
				return __OffsetX;
			}
			set
			{
				__OffsetX = value;
			}
		}

		public int OffsetY
		{
			get
			{
				return __OffsetY;
			}
			set
			{
				__OffsetY = value;
			}
		}

		public int OffsetZ
		{
			get
			{
				return __OffsetZ;
			}
			set
			{
				__OffsetZ = value;
			}
		}

		public ModelOffset(ByteBuf _buf)
		{
			((ModelOffset)(this)).AvatarType = (cfg.dialogue.AvatarType)(((ByteBuf)(_buf)).ReadInt());
			((ModelOffset)(this)).OffsetX = (((ByteBuf)(_buf)).ReadInt());
			((ModelOffset)(this)).OffsetY = (((ByteBuf)(_buf)).ReadInt());
			((ModelOffset)(this)).OffsetZ = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((ModelOffset)(this)).AvatarType = (cfg.dialogue.AvatarType)(((ByteBuf)(_buf)).ReadInt());
			((ModelOffset)(this)).OffsetX = (((ByteBuf)(_buf)).ReadInt());
			((ModelOffset)(this)).OffsetY = (((ByteBuf)(_buf)).ReadInt());
			((ModelOffset)(this)).OffsetZ = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ModelOffset DeserializeModelOffset(ByteBuf _buf)
		{
			return new ModelOffset(_buf);
		}

		public override int GetTypeId()
		{
			return -1810294397;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ AvatarType:";
			array[1] = ((ModelOffset)(this)).AvatarType.ToString();
			array[2] = ",OffsetX:";
			array[3] = ((ModelOffset)(this)).OffsetX.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",OffsetY:";
			array[5] = ((ModelOffset)(this)).OffsetY.ToString();
			array[6] = ",OffsetZ:";
			array[7] = ((ModelOffset)(this)).OffsetZ.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
