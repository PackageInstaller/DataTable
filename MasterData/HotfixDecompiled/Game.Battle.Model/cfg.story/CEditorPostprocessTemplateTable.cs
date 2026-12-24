namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorPostprocessTemplateTable : BeanBase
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

		public const int __ID__ = -659757924;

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

		public CEditorPostprocessTemplateTable(ByteBuf _buf)
		{
			((CEditorPostprocessTemplateTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorPostprocessTemplateTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorPostprocessTemplateTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorPostprocessTemplateTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorPostprocessTemplateTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorPostprocessTemplateTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorPostprocessTemplateTable DeserializeCEditorPostprocessTemplateTable(ByteBuf _buf)
		{
			return new CEditorPostprocessTemplateTable(_buf);
		}

		public override int GetTypeId()
		{
			return -659757924;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorPostprocessTemplateTable)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorPostprocessTemplateTable)(this)).FileName;
			array[4] = ",Detail:";
			array[5] = ((CEditorPostprocessTemplateTable)(this)).Detail;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorPostprocessTemplateTable)(this)).FileName.ToString();
		}
	}
}
