namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorCameraAsset : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("UnityName")]
		[LubanName("UnityName")]
		private string __UnityName;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		public const int __ID__ = 1748756148;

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

		public string UnityName
		{
			get
			{
				return __UnityName;
			}
			set
			{
				__UnityName = value;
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

		public CEditorCameraAsset(ByteBuf _buf)
		{
			((CEditorCameraAsset)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorCameraAsset)(this)).UnityName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorCameraAsset)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorCameraAsset)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorCameraAsset)(this)).UnityName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorCameraAsset)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorCameraAsset DeserializeCEditorCameraAsset(ByteBuf _buf)
		{
			return new CEditorCameraAsset(_buf);
		}

		public override int GetTypeId()
		{
			return 1748756148;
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
			array[1] = ((CEditorCameraAsset)(this)).ID.ToString();
			array[2] = ",UnityName:";
			array[3] = ((CEditorCameraAsset)(this)).UnityName;
			array[4] = ",Detail:";
			array[5] = ((CEditorCameraAsset)(this)).Detail;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorCameraAsset)(this)).UnityName.ToString();
		}
	}
}
