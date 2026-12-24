namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorPersonality : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Personality")]
		[LubanName("Personality")]
		private string __Personality;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		public const int __ID__ = -706655657;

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

		public string Personality
		{
			get
			{
				return __Personality;
			}
			set
			{
				__Personality = value;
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

		public CEditorPersonality(ByteBuf _buf)
		{
			((CEditorPersonality)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorPersonality)(this)).Personality = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorPersonality)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorPersonality)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorPersonality)(this)).Personality = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorPersonality)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorPersonality DeserializeCEditorPersonality(ByteBuf _buf)
		{
			return new CEditorPersonality(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1605688625), (-1487167993));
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorPersonality)(this)).ID.ToString();
			array[2] = ",Personality:";
			array[3] = ((CEditorPersonality)(this)).Personality;
			array[4] = ",Detail:";
			array[5] = ((CEditorPersonality)(this)).Detail;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
