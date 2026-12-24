namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorHangingBoneName : BeanBase
	{
		[fsSerializeAs("HangingName")]
		[LubanName("HangingName")]
		private string __HangingName;

		[fsSerializeAs("BoneName")]
		[LubanName("BoneName")]
		private string __BoneName;

		public const int __ID__ = -876320472;

		public string HangingName
		{
			get
			{
				return __HangingName;
			}
			set
			{
				__HangingName = value;
			}
		}

		public string BoneName
		{
			get
			{
				return __BoneName;
			}
			set
			{
				__BoneName = value;
			}
		}

		public CEditorHangingBoneName(ByteBuf _buf)
		{
			((CEditorHangingBoneName)(this)).HangingName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHangingBoneName)(this)).BoneName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorHangingBoneName)(this)).HangingName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorHangingBoneName)(this)).BoneName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorHangingBoneName DeserializeCEditorHangingBoneName(ByteBuf _buf)
		{
			return new CEditorHangingBoneName(_buf);
		}

		public override int GetTypeId()
		{
			return -876320472;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ HangingName:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorHangingBoneName)(this)).HangingName;
			array[2] = ",BoneName:";
			array[3] = ((CEditorHangingBoneName)(this)).BoneName;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorHangingBoneName)(this)).HangingName.ToString();
		}
	}
}
