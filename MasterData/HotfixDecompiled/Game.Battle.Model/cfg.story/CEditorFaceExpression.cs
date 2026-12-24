namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorFaceExpression : BeanBase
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

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private string __Type;

		[fsSerializeAs("IsReady")]
		[LubanName("IsReady")]
		private bool __IsReady;

		[fsSerializeAs("IsLoop")]
		[LubanName("IsLoop")]
		private bool __IsLoop;

		public const int __ID__ = 1392361548;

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

		public string Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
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

		public CEditorFaceExpression(ByteBuf _buf)
		{
			((CEditorFaceExpression)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceExpression)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceExpression)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceExpression)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceExpression)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorFaceExpression)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorFaceExpression)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceExpression)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceExpression)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceExpression)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceExpression)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorFaceExpression)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CEditorFaceExpression DeserializeCEditorFaceExpression(ByteBuf _buf)
		{
			return new CEditorFaceExpression(_buf);
		}

		public override int GetTypeId()
		{
			return 1392361548;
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
			array[1] = ((CEditorFaceExpression)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorFaceExpression)(this)).FileName;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Detail:";
			array[5] = ((CEditorFaceExpression)(this)).Detail;
			array[6] = ",Type:";
			array[7] = ((CEditorFaceExpression)(this)).Type;
			array[8] = ",IsReady:";
			array[9] = ((CEditorFaceExpression)(this)).IsReady.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",IsLoop:";
			array[11] = ((CEditorFaceExpression)(this)).IsLoop.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorFaceExpression)(this)).FileName.ToString();
		}
	}
}
