namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorEyeAndBrowAssets : BeanBase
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

		public const int __ID__ = -1864247272;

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

		public CEditorEyeAndBrowAssets(ByteBuf _buf)
		{
			((CEditorEyeAndBrowAssets)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorEyeAndBrowAssets)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorEyeAndBrowAssets)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorEyeAndBrowAssets)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorEyeAndBrowAssets)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorEyeAndBrowAssets)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorEyeAndBrowAssets)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorEyeAndBrowAssets)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorEyeAndBrowAssets)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorEyeAndBrowAssets)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CEditorEyeAndBrowAssets DeserializeCEditorEyeAndBrowAssets(ByteBuf _buf)
		{
			return new CEditorEyeAndBrowAssets(_buf);
		}

		public override int GetTypeId()
		{
			return -1864247272;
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
			array[1] = ((CEditorEyeAndBrowAssets)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorEyeAndBrowAssets)(this)).FileName;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Detail:";
			array[5] = ((CEditorEyeAndBrowAssets)(this)).Detail;
			array[6] = ",IsReady:";
			array[7] = ((CEditorEyeAndBrowAssets)(this)).IsReady.ToString();
			array[8] = ",IsLoop:";
			array[9] = ((CEditorEyeAndBrowAssets)(this)).IsLoop.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorEyeAndBrowAssets)(this)).FileName.ToString();
		}
	}
}
