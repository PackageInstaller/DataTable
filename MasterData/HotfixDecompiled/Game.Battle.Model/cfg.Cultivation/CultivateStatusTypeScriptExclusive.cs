namespace cfg.Cultivation
{
	[Serializable]
	[Name("剧本专属状态", 0)]
	public sealed class CultivateStatusTypeScriptExclusive : CultivateStatusTypeBase
	{
		[fsSerializeAs("ScriptId")]
		[LubanName("ScriptId")]
		private int __ScriptId;

		public const int __ID__ = -39983524;

		public int ScriptId
		{
			get
			{
				return __ScriptId;
			}
			set
			{
				__ScriptId = value;
			}
		}

		public CultivateStatusTypeScriptExclusive(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CultivateStatusTypeScriptExclusive DeserializeCultivateStatusTypeScriptExclusive(ByteBuf _buf)
		{
			return new CultivateStatusTypeScriptExclusive(_buf);
		}

		public override int GetTypeId()
		{
			return -39983524;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CultivateStatusTypeBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Cultivation.CultivateStatusTypeBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ ScriptId:" + ((cfg.Cultivation.CultivateStatusTypeScriptExclusive)(this)).ScriptId + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
