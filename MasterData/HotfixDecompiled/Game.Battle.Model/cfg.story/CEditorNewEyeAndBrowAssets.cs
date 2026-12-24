namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorNewEyeAndBrowAssets : BeanBase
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

		public const int __ID__ = 993461002;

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

		public CEditorNewEyeAndBrowAssets(ByteBuf _buf)
		{
			((CEditorNewEyeAndBrowAssets)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorNewEyeAndBrowAssets)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewEyeAndBrowAssets)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewEyeAndBrowAssets)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorNewEyeAndBrowAssets)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorNewEyeAndBrowAssets)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorNewEyeAndBrowAssets)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewEyeAndBrowAssets)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorNewEyeAndBrowAssets)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorNewEyeAndBrowAssets)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CEditorNewEyeAndBrowAssets DeserializeCEditorNewEyeAndBrowAssets(ByteBuf _buf)
		{
			return new CEditorNewEyeAndBrowAssets(_buf);
		}

		public override int GetTypeId()
		{
			return 0x6F959F5D ^ 1419942999;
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
			array[1] = ((CEditorNewEyeAndBrowAssets)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorNewEyeAndBrowAssets)(this)).FileName;
			array[4] = ",Detail:";
			array[5] = ((CEditorNewEyeAndBrowAssets)(this)).Detail;
			array[6] = ",IsReady:";
			array[7] = ((CEditorNewEyeAndBrowAssets)(this)).IsReady.ToString();
			array[8] = ",IsLoop:";
			array[9] = ((CEditorNewEyeAndBrowAssets)(this)).IsLoop.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorNewEyeAndBrowAssets)(this)).FileName.ToString();
		}
	}
}
