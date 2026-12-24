namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorLightTemplateTable : BeanBase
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

		public const int __ID__ = -568778251;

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

		public CEditorLightTemplateTable(ByteBuf _buf)
		{
			((CEditorLightTemplateTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorLightTemplateTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorLightTemplateTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorLightTemplateTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorLightTemplateTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorLightTemplateTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorLightTemplateTable DeserializeCEditorLightTemplateTable(ByteBuf _buf)
		{
			return new CEditorLightTemplateTable(_buf);
		}

		public override int GetTypeId()
		{
			return -568778251;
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
			array[0] = "{ ID:";
			array[1] = ((CEditorLightTemplateTable)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorLightTemplateTable)(this)).FileName;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Detail:";
			array[5] = ((CEditorLightTemplateTable)(this)).Detail;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorLightTemplateTable)(this)).FileName.ToString();
		}
	}
}
