namespace cfg.Cultivation
{
	[Serializable]
	public sealed class StoryScriptSettleWinCfg : BeanBase
	{
		[fsSerializeAs("IPID")]
		[LubanName("IPID")]
		private cfg.ip_character.IPCharacterEnum __IPID;

		[fsSerializeAs("WinImage")]
		[LubanName("WinImage")]
		private string __WinImage;

		public const int __ID__ = 302204755;

		public cfg.ip_character.IPCharacterEnum IPID
		{
			get
			{
				return __IPID;
			}
			set
			{
				__IPID = value;
			}
		}

		public string WinImage
		{
			get
			{
				return __WinImage;
			}
			set
			{
				__WinImage = value;
			}
		}

		public StoryScriptSettleWinCfg(ByteBuf _buf)
		{
			((cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static StoryScriptSettleWinCfg DeserializeStoryScriptSettleWinCfg(ByteBuf _buf)
		{
			return new StoryScriptSettleWinCfg(_buf);
		}

		public override int GetTypeId()
		{
			return 302204755;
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
			array[0] = "{ IPID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID.ToString();
			array[2] = ",WinImage:";
			array[3] = ((cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
