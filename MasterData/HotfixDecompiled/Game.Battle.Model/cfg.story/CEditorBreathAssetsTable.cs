namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorBreathAssetsTable : BeanBase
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

		[fsSerializeAs("IsLoop")]
		[LubanName("IsLoop")]
		private bool __IsLoop;

		public const int __ID__ = 1253614260;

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

		public CEditorBreathAssetsTable(ByteBuf _buf)
		{
			((CEditorBreathAssetsTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBreathAssetsTable)(this)).Header = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathAssetsTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathAssetsTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathAssetsTable)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBreathAssetsTable)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorBreathAssetsTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBreathAssetsTable)(this)).Header = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathAssetsTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathAssetsTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBreathAssetsTable)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBreathAssetsTable)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CEditorBreathAssetsTable DeserializeCEditorBreathAssetsTable(ByteBuf _buf)
		{
			return new CEditorBreathAssetsTable(_buf);
		}

		public override int GetTypeId()
		{
			return 1253614260;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorBreathAssetsTable)(this)).ID.ToString();
			array[2] = ",Header:";
			array[3] = ((CEditorBreathAssetsTable)(this)).Header;
			array[4] = ",FileName:";
			array[5] = ((CEditorBreathAssetsTable)(this)).FileName;
			array[6] = ",Detail:";
			array[7] = ((CEditorBreathAssetsTable)(this)).Detail;
			array[8] = ",IsReady:";
			array[9] = ((CEditorBreathAssetsTable)(this)).IsReady.ToString();
			array[10] = ",IsLoop:";
			array[11] = ((CEditorBreathAssetsTable)(this)).IsLoop.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorBreathAssetsTable)(this)).FileName.ToString();
		}
	}
}
