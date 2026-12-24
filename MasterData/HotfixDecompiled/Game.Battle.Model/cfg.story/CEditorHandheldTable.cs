namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorHandheldTable : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		[fsSerializeAs("GameObjectName")]
		[LubanName("GameObjectName")]
		private string __GameObjectName;

		[fsSerializeAs("OverwriteAnimName")]
		[LubanName("OverwriteAnimName")]
		private string __OverwriteAnimName;

		[fsSerializeAs("OverwriteRightHand")]
		[LubanName("OverwriteRightHand")]
		private bool __OverwriteRightHand;

		[fsSerializeAs("OverwriteLeftHand")]
		[LubanName("OverwriteLeftHand")]
		private bool __OverwriteLeftHand;

		[fsSerializeAs("GameObjectAnimName")]
		[LubanName("GameObjectAnimName")]
		private string __GameObjectAnimName;

		[fsSerializeAs("HangingBoneName")]
		[LubanName("HangingBoneName")]
		private string __HangingBoneName;

		[fsSerializeAs("PositionOffsetX")]
		[LubanName("PositionOffsetX")]
		private float __PositionOffsetX;

		[fsSerializeAs("PositionOffsetY")]
		[LubanName("PositionOffsetY")]
		private float __PositionOffsetY;

		[fsSerializeAs("PositionOffsetZ")]
		[LubanName("PositionOffsetZ")]
		private float __PositionOffsetZ;

		[fsSerializeAs("RotateOffsetX")]
		[LubanName("RotateOffsetX")]
		private float __RotateOffsetX;

		[fsSerializeAs("RotateOffsetY")]
		[LubanName("RotateOffsetY")]
		private float __RotateOffsetY;

		[fsSerializeAs("RotateOffsetZ")]
		[LubanName("RotateOffsetZ")]
		private float __RotateOffsetZ;

		[fsSerializeAs("ScaleX")]
		[LubanName("ScaleX")]
		private float __ScaleX;

		[fsSerializeAs("ScaleY")]
		[LubanName("ScaleY")]
		private float __ScaleY;

		[fsSerializeAs("ScaleZ")]
		[LubanName("ScaleZ")]
		private float __ScaleZ;

		public const int __ID__ = 775695283;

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

		public string Detail
		{
			get
			{
				return __Detail;
			}
			set
			{
				__Detail = value;
			}
		}

		public string GameObjectName
		{
			get
			{
				return __GameObjectName;
			}
			set
			{
				__GameObjectName = value;
			}
		}

		public string OverwriteAnimName
		{
			get
			{
				return __OverwriteAnimName;
			}
			set
			{
				__OverwriteAnimName = value;
			}
		}

		public bool OverwriteRightHand
		{
			get
			{
				return __OverwriteRightHand;
			}
			set
			{
				__OverwriteRightHand = value;
			}
		}

		public bool OverwriteLeftHand
		{
			get
			{
				return __OverwriteLeftHand;
			}
			set
			{
				__OverwriteLeftHand = value;
			}
		}

		public string GameObjectAnimName
		{
			get
			{
				return __GameObjectAnimName;
			}
			set
			{
				__GameObjectAnimName = value;
			}
		}

		public string HangingBoneName
		{
			get
			{
				return __HangingBoneName;
			}
			set
			{
				__HangingBoneName = value;
			}
		}

		public float PositionOffsetX
		{
			get
			{
				return __PositionOffsetX;
			}
			set
			{
				__PositionOffsetX = value;
			}
		}

		public float PositionOffsetY
		{
			get
			{
				return __PositionOffsetY;
			}
			set
			{
				__PositionOffsetY = value;
			}
		}

		public float PositionOffsetZ
		{
			get
			{
				return __PositionOffsetZ;
			}
			set
			{
				__PositionOffsetZ = value;
			}
		}

		public float RotateOffsetX
		{
			get
			{
				return __RotateOffsetX;
			}
			set
			{
				__RotateOffsetX = value;
			}
		}

		public float RotateOffsetY
		{
			get
			{
				return __RotateOffsetY;
			}
			set
			{
				__RotateOffsetY = value;
			}
		}

		public float RotateOffsetZ
		{
			get
			{
				return __RotateOffsetZ;
			}
			set
			{
				__RotateOffsetZ = value;
			}
		}

		public float ScaleX
		{
			get
			{
				return __ScaleX;
			}
			set
			{
				__ScaleX = value;
			}
		}

		public float ScaleY
		{
			get
			{
				return __ScaleY;
			}
			set
			{
				__ScaleY = value;
			}
		}

		public float ScaleZ
		{
			get
			{
				return __ScaleZ;
			}
			set
			{
				__ScaleZ = value;
			}
		}

		public CEditorHandheldTable(ByteBuf _buf)
		{
			((CEditorHandheldTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorHandheldTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).GameObjectName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).OverwriteAnimName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).OverwriteRightHand = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorHandheldTable)(this)).OverwriteLeftHand = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorHandheldTable)(this)).GameObjectAnimName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).HangingBoneName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).PositionOffsetX = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).PositionOffsetY = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).PositionOffsetZ = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).RotateOffsetX = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).RotateOffsetY = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).RotateOffsetZ = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).ScaleX = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).ScaleY = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).ScaleZ = (((ByteBuf)(_buf)).ReadFloat());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorHandheldTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorHandheldTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).GameObjectName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).OverwriteAnimName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).OverwriteRightHand = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorHandheldTable)(this)).OverwriteLeftHand = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorHandheldTable)(this)).GameObjectAnimName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).HangingBoneName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHandheldTable)(this)).PositionOffsetX = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).PositionOffsetY = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).PositionOffsetZ = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).RotateOffsetX = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).RotateOffsetY = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).RotateOffsetZ = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).ScaleX = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).ScaleY = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorHandheldTable)(this)).ScaleZ = (((ByteBuf)(_buf)).ReadFloat());
		}

		public static CEditorHandheldTable DeserializeCEditorHandheldTable(ByteBuf _buf)
		{
			return new CEditorHandheldTable(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-862450740), (-492560257));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[35];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorHandheldTable)(this)).ID.ToString();
			array[2] = ",Detail:";
			array[3] = ((CEditorHandheldTable)(this)).Detail;
			array[4] = ",GameObjectName:";
			array[5] = ((CEditorHandheldTable)(this)).GameObjectName;
			array[6] = ",OverwriteAnimName:";
			array[7] = ((CEditorHandheldTable)(this)).OverwriteAnimName;
			array[8] = ",OverwriteRightHand:";
			array[9] = ((CEditorHandheldTable)(this)).OverwriteRightHand.ToString();
			array[10] = ",OverwriteLeftHand:";
			array[11] = ((CEditorHandheldTable)(this)).OverwriteLeftHand.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",GameObjectAnimName:";
			array[13] = ((CEditorHandheldTable)(this)).GameObjectAnimName;
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",HangingBoneName:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CEditorHandheldTable)(this)).HangingBoneName;
			array[16] = ",PositionOffsetX:";
			array[17] = ((CEditorHandheldTable)(this)).PositionOffsetX.ToString();
			array[18] = ",PositionOffsetY:";
			array[19] = ((CEditorHandheldTable)(this)).PositionOffsetY.ToString();
			array[20] = ",PositionOffsetZ:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((CEditorHandheldTable)(this)).PositionOffsetZ.ToString();
			array[22] = ",RotateOffsetX:";
			array[23] = ((CEditorHandheldTable)(this)).RotateOffsetX.ToString();
			array[24] = ",RotateOffsetY:";
			array[25] = ((CEditorHandheldTable)(this)).RotateOffsetY.ToString();
			array[26] = ",RotateOffsetZ:";
			array[0x663CB294 ^ 1715253903] = ((CEditorHandheldTable)(this)).RotateOffsetZ.ToString();
			array[28] = ",ScaleX:";
			array[ExprUtility.Xor((886044102), (886044123))] = ((CEditorHandheldTable)(this)).ScaleX.ToString();
			array[0x23965891 ^ 597055631] = ",ScaleY:";
			array[31] = ((CEditorHandheldTable)(this)).ScaleY.ToString();
			array[32] = ",ScaleZ:";
			array[33] = ((CEditorHandheldTable)(this)).ScaleZ.ToString();
			array[34] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorHandheldTable)(this)).GameObjectName.ToString();
		}
	}
}
