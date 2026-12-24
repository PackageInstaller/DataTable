namespace cfg.EditorUIName
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorUINameMap : BeanBase
	{
		[fsSerializeAs("UIName")]
		[LubanName("UIName")]
		private string __UIName;

		[fsSerializeAs("UIDisplayName")]
		[LubanName("UIDisplayName")]
		private string __UIDisplayName;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		public const int __ID__ = 361411247;

		public string UIName
		{
			get
			{
				return __UIName;
			}
			set
			{
				__UIName = value;
			}
		}

		public string UIDisplayName
		{
			get
			{
				return __UIDisplayName;
			}
			set
			{
				__UIDisplayName = value;
			}
		}

		public int Priority
		{
			get
			{
				return __Priority;
			}
			set
			{
				__Priority = value;
			}
		}

		public CEditorUINameMap(ByteBuf _buf)
		{
			((CEditorUINameMap)(this)).UIName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorUINameMap)(this)).UIDisplayName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorUINameMap)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorUINameMap)(this)).UIName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorUINameMap)(this)).UIDisplayName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorUINameMap)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CEditorUINameMap DeserializeCEditorUINameMap(ByteBuf _buf)
		{
			return new CEditorUINameMap(_buf);
		}

		public override int GetTypeId()
		{
			return 361411247;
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
			array[0] = "{ UIName:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorUINameMap)(this)).UIName;
			array[2] = ",UIDisplayName:";
			array[3] = ((CEditorUINameMap)(this)).UIDisplayName;
			array[4] = ",Priority:";
			array[5] = ((CEditorUINameMap)(this)).Priority.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorUINameMap)(this)).UIName.ToString();
		}
	}
}
