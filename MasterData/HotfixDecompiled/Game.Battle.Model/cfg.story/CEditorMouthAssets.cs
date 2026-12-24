namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorMouthAssets : BeanBase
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

		public const int __ID__ = 145435411;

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

		public CEditorMouthAssets(ByteBuf _buf)
		{
			((CEditorMouthAssets)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorMouthAssets)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorMouthAssets)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorMouthAssets)(this)).CloseBS = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).MaxCloseWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).A = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).AMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).I = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).IMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).U = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).UMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).E = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).EMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).O = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).OMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorMouthAssets)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorMouthAssets)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorMouthAssets)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorMouthAssets)(this)).CloseBS = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).MaxCloseWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).A = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).AMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).I = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).IMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).U = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).UMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).E = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).EMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
			((CEditorMouthAssets)(this)).O = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorMouthAssets)(this)).OMaxWeight = (((ByteBuf)(_buf)).ReadFloat());
		}

		public static CEditorMouthAssets DeserializeCEditorMouthAssets(ByteBuf _buf)
		{
			return new CEditorMouthAssets(_buf);
		}

		public override int GetTypeId()
		{
			return 145435411;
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
			array[1] = ((CEditorMouthAssets)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorMouthAssets)(this)).FileName;
			array[4] = ",Detail:";
			array[5] = ((CEditorMouthAssets)(this)).Detail;
			array[6] = ",IsReady:";
			array[7] = ((CEditorMouthAssets)(this)).IsReady.ToString();
			array[8] = ",IsLoop:";
			array[9] = ((CEditorMouthAssets)(this)).IsLoop.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",CloseBS:";
			array[11] = ((CEditorMouthAssets)(this)).CloseBS;
			array[12] = ",MaxCloseWeight:";
			array[13] = ((CEditorMouthAssets)(this)).MaxCloseWeight.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",A:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CEditorMouthAssets)(this)).A;
			array[16] = ",AMaxWeight:";
			array[17] = ((CEditorMouthAssets)(this)).AMaxWeight.ToString();
			array[18] = ",I:";
			array[19] = ((CEditorMouthAssets)(this)).I;
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",IMaxWeight:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((CEditorMouthAssets)(this)).IMaxWeight.ToString();
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",U:";
			array[23] = ((CEditorMouthAssets)(this)).U;
			array[24] = ",UMaxWeight:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((CEditorMouthAssets)(this)).UMaxWeight.ToString();
			array[26] = ",E:";
			array[ExprUtility.Xor((1715253908), (1715253903))] = ((CEditorMouthAssets)(this)).E;
			array[28] = ",EMaxWeight:";
			array[ExprUtility.Xor((886044102), (886044123))] = ((CEditorMouthAssets)(this)).EMaxWeight.ToString();
			array[0x23965891 ^ 597055631] = ",O:";
			array[31] = ((CEditorMouthAssets)(this)).O;
			array[32] = ",OMaxWeight:";
			array[33] = ((CEditorMouthAssets)(this)).OMaxWeight.ToString();
			array[34] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorMouthAssets)(this)).FileName.ToString();
		}
	}
}
