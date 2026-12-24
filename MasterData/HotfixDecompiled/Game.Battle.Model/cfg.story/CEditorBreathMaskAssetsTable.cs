namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorBreathMaskAssetsTable : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Header")]
		[LubanName("Header")]
		private string __Header;

		[fsSerializeAs("FileName")]
		[LubanName("FileName")]
		private string __FileName;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		[fsSerializeAs("IsReady")]
		[LubanName("IsReady")]
		private bool __IsReady;

		public const int __ID__ = 1408859048;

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

		public string Header
		{
			get
			{
				return __Header;
			}
			set
			{
				__Header = value;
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

		public CEditorBreathMaskAssetsTable(ByteBuf _buf)
		{
			((CEditorBreathMaskAssetsTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBreathMaskAssetsTable)(this)).Header = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathMaskAssetsTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathMaskAssetsTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathMaskAssetsTable)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorBreathMaskAssetsTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBreathMaskAssetsTable)(this)).Header = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathMaskAssetsTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathMaskAssetsTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathMaskAssetsTable)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CEditorBreathMaskAssetsTable DeserializeCEditorBreathMaskAssetsTable(ByteBuf _buf)
		{
			return new CEditorBreathMaskAssetsTable(_buf);
		}

		public override int GetTypeId()
		{
			return 1408859048;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorBreathMaskAssetsTable)(this)).ID.ToString();
			array[2] = ",Header:";
			array[3] = ((CEditorBreathMaskAssetsTable)(this)).Header;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",FileName:";
			array[5] = ((CEditorBreathMaskAssetsTable)(this)).FileName;
			array[6] = ",Detail:";
			array[7] = ((CEditorBreathMaskAssetsTable)(this)).Detail;
			array[8] = ",IsReady:";
			array[9] = ((CEditorBreathMaskAssetsTable)(this)).IsReady.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorBreathMaskAssetsTable)(this)).FileName.ToString();
		}
	}
}
