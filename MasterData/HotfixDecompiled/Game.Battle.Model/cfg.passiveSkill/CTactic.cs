namespace cfg.passiveSkill
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTactic : BeanBase
	{
		[fsSerializeAs("type")]
		[LubanName("type")]
		private cfg.passive.EAgainstTag __type;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		public const int __ID__ = 732106967;

		public cfg.passive.EAgainstTag Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string Icon
		{
			get
			{
				return __icon;
			}
			set
			{
				__icon = value;
			}
		}

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public CTactic(ByteBuf _buf)
		{
			((CTactic)(this)).Type = (cfg.passive.EAgainstTag)(((ByteBuf)(_buf)).ReadInt());
			((CTactic)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CTactic)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((CTactic)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CTactic)(this)).Type = (cfg.passive.EAgainstTag)(((ByteBuf)(_buf)).ReadInt());
			((CTactic)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CTactic)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((CTactic)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CTactic DeserializeCTactic(ByteBuf _buf)
		{
			return new CTactic(_buf);
		}

		public override int GetTypeId()
		{
			return 0x6C76D6B0 ^ 1205192295;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Type:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CTactic)(this)).Type.ToString();
			array[2] = ",Name:";
			array[3] = ((CTactic)(this)).Name;
			array[4] = ",Icon:";
			array[5] = ((CTactic)(this)).Icon;
			array[6] = ",Desc:";
			array[7] = ((CTactic)(this)).Desc;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CTactic)(this)).Name.ToString();
		}
	}
}
