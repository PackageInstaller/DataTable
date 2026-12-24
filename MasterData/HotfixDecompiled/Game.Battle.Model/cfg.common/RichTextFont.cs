namespace cfg.common
{
	[Serializable]
	[Name("", 0)]
	public sealed class RichTextFont : BeanBase
	{
		[fsSerializeAs("fontTag")]
		[LubanName("fontTag")]
		private string __fontTag;

		[fsSerializeAs("assetPath")]
		[LubanName("assetPath")]
		private string __assetPath;

		public const int __ID__ = 192455515;

		public string FontTag
		{
			get
			{
				return __fontTag;
			}
			set
			{
				__fontTag = value;
			}
		}

		public string AssetPath
		{
			get
			{
				return __assetPath;
			}
			set
			{
				__assetPath = value;
			}
		}

		public RichTextFont(ByteBuf _buf)
		{
			((RichTextFont)(this)).FontTag = (string)(((ByteBuf)(_buf)).ReadString());
			((RichTextFont)(this)).AssetPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((RichTextFont)(this)).FontTag = (string)(((ByteBuf)(_buf)).ReadString());
			((RichTextFont)(this)).AssetPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static RichTextFont DeserializeRichTextFont(ByteBuf _buf)
		{
			return new RichTextFont(_buf);
		}

		public override int GetTypeId()
		{
			return 192455515;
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
			array[0] = "{ FontTag:";
			array[1] = ((RichTextFont)(this)).FontTag;
			array[2] = ",AssetPath:";
			array[3] = ((RichTextFont)(this)).AssetPath;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
