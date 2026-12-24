namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorCameraAnimTable : BeanBase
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

		public const int __ID__ = 2037294593;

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

		public CEditorCameraAnimTable(ByteBuf _buf)
		{
			((CEditorCameraAnimTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorCameraAnimTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorCameraAnimTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorCameraAnimTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorCameraAnimTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorCameraAnimTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorCameraAnimTable DeserializeCEditorCameraAnimTable(ByteBuf _buf)
		{
			return new CEditorCameraAnimTable(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1078019658), (959438923));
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorCameraAnimTable)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorCameraAnimTable)(this)).FileName;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Detail:";
			array[5] = ((CEditorCameraAnimTable)(this)).Detail;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorCameraAnimTable)(this)).FileName.ToString();
		}
	}
}
