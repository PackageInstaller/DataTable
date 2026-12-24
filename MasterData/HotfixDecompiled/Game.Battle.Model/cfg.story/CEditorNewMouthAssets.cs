namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorNewMouthAssets : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("FileName")]
		[LubanName("FileName")]
		private string __FileName;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		[fsSerializeAs("IsReady")]
		[LubanName("IsReady")]
		private bool __IsReady;

		[fsSerializeAs("IsLoop")]
		[LubanName("IsLoop")]
		private bool __IsLoop;

		[fsSerializeAs("CloseBS")]
		[LubanName("CloseBS")]
		private string __CloseBS;

		[fsSerializeAs("MaxCloseWeight")]
		[LubanName("MaxCloseWeight")]
		private float __MaxCloseWeight;

		[fsSerializeAs("A")]
		[LubanName("A")]
		private string __A;

		[fsSerializeAs("A_MaxWeight")]
		[LubanName("A_MaxWeight")]
		private float __A_MaxWeight;

		[fsSerializeAs("I")]
		[LubanName("I")]
		private string __I;

		[fsSerializeAs("I_MaxWeight")]
		[LubanName("I_MaxWeight")]
		private float __I_MaxWeight;

		[fsSerializeAs("U")]
		[LubanName("U")]
		private string __U;

		[fsSerializeAs("U_MaxWeight")]
		[LubanName("U_MaxWeight")]
		private float __U_MaxWeight;

		[fsSerializeAs("E")]
		[LubanName("E")]
		private string __E;

		[fsSerializeAs("E_MaxWeight")]
		[LubanName("E_MaxWeight")]
		private float __E_MaxWeight;

		[fsSerializeAs("O")]
		[LubanName("O")]
		private string __O;

		[fsSerializeAs("O_MaxWeight")]
		[LubanName("O_MaxWeight")]
		private float __O_MaxWeight;

		public const int __ID__ = 1757376737;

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

		public string FileName
		{
			get
			{
				return __FileName;
			}
			set
			{
				__FileName = value;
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

		public bool IsReady
		{
			get
			{
				return __IsReady;
			}
			set
			{
				__IsReady = value;
			}
		}

		public bool IsLoop
		{
			get
			{
				return __IsLoop;
			}
			set
			{
				__IsLoop = value;
			}
		}

		public string CloseBS
		{
			get
			{
				return __CloseBS;
			}
			set
			{
				__CloseBS = value;
			}
		}

		public float MaxCloseWeight
		{
			get
			{
				return __MaxCloseWeight;
			}
			set
			{
				__MaxCloseWeight = value;
			}
		}

		public string A
		{
			get
			{
				return __A;
			}
			set
			{
				__A = value;
			}
		}

		public float AMaxWeight
		{
			get
			{
				return __A_MaxWeight;
			}
			set
			{
				__A_MaxWeight = value;
			}
		}

		public string I
		{
			get
			{
				return __I;
			}
			set
			{
				__I = value;
			}
		}

		public float IMaxWeight
		{
			get
			{
				return __I_MaxWeight;
			}
			set
			{
				__I_MaxWeight = value;
			}
		}

		public string U
		{
			get
			{
				return __U;
			}
			set
			{
				__U = value;
			}
		}

		public float UMaxWeight
		{
			get
			{
				return __U_MaxWeight;
			}
			set
			{
				__U_MaxWeight = value;
			}
		}

		public string E
		{
			get
			{
				return __E;
			}
			set
			{
				__E = value;
			}
		}

		public float EMaxWeight
		{
			get
			{
				return __E_MaxWeight;
			}
			set
			{
				__E_MaxWeight = value;
			}
		}

		public string O
		{
			get
			{
				return __O;
			}
			set
			{
				__O = value;
			}
		}

		public float OMaxWeight
		{
			get
			{
				return __O_MaxWeight;
			}
			set
			{
				__O_MaxWeight = value;
			}
		}

		public CEditorNewMouthAssets(ByteBuf _buf)
		{
			((CEditorNewMouthAssets)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorNewMouthAssets)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorNewMouthAssets)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorNewMouthAssets)(this)).CloseBS = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).MaxCloseWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).A = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).AMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).I = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).IMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).U = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).UMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).E = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).EMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).O = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).OMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorNewMouthAssets)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorNewMouthAssets)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorNewMouthAssets)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorNewMouthAssets)(this)).CloseBS = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).MaxCloseWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).A = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).AMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).I = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).IMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).U = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).UMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).E = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).EMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorNewMouthAssets)(this)).O = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewMouthAssets)(this)).OMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
		}

		public static CEditorNewMouthAssets DeserializeCEditorNewMouthAssets(ByteBuf _buf)
		{
			return new CEditorNewMouthAssets(_buf);
		}

		public override int GetTypeId()
		{
			return 1757376737;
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorNewMouthAssets)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorNewMouthAssets)(this)).FileName;
			array[4] = ",Detail:";
			array[5] = ((CEditorNewMouthAssets)(this)).Detail;
			array[6] = ",IsReady:";
			array[7] = ((CEditorNewMouthAssets)(this)).IsReady.ToString();
			array[8] = ",IsLoop:";
			array[9] = ((CEditorNewMouthAssets)(this)).IsLoop.ToString();
			array[10] = ",CloseBS:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CEditorNewMouthAssets)(this)).CloseBS;
			array[12] = ",MaxCloseWeight:";
			array[13] = ((CEditorNewMouthAssets)(this)).MaxCloseWeight.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",A:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CEditorNewMouthAssets)(this)).A;
			array[16] = ",AMaxWeight:";
			array[17] = ((CEditorNewMouthAssets)(this)).AMaxWeight.ToString();
			array[18] = ",I:";
			array[19] = ((CEditorNewMouthAssets)(this)).I;
			array[20] = ",IMaxWeight:";
			array[21] = ((CEditorNewMouthAssets)(this)).IMaxWeight.ToString();
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",U:";
			array[23] = ((CEditorNewMouthAssets)(this)).U;
			array[24] = ",UMaxWeight:";
			array[25] = ((CEditorNewMouthAssets)(this)).UMaxWeight.ToString();
			array[26] = ",E:";
			array[0x663CB294 ^ 1715253903] = ((CEditorNewMouthAssets)(this)).E;
			array[28] = ",EMaxWeight:";
			array[29] = ((CEditorNewMouthAssets)(this)).EMaxWeight.ToString();
			array[0x23965891 ^ 597055631] = ",O:";
			array[31] = ((CEditorNewMouthAssets)(this)).O;
			array[32] = ",OMaxWeight:";
			array[33] = ((CEditorNewMouthAssets)(this)).OMaxWeight.ToString();
			array[34] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorNewMouthAssets)(this)).FileName.ToString();
		}
	}
}
