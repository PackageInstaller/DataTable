namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CFestival : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Text")]
		[LubanName("Text")]
		private string __Text;

		public const int __ID__ = 1524861947;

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

		public string Text
		{
			get
			{
				return __Text;
			}
			set
			{
				__Text = value;
			}
		}

		public CFestival(ByteBuf _buf)
		{
			((cfg.Cultivation.CFestival)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CFestival)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CFestival)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CFestival)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CFestival DeserializeCFestival(ByteBuf _buf)
		{
			return new CFestival(_buf);
		}

		public override int GetTypeId()
		{
			return 1524861947;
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
			array[0] = "{ ID:";
			array[1] = ((cfg.Cultivation.CFestival)(this)).ID.ToString();
			array[2] = ",Text:";
			array[3] = ((cfg.Cultivation.CFestival)(this)).Text;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
