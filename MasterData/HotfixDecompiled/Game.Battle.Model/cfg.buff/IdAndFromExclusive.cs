namespace cfg.buff
{
	[Serializable]
	[Name("[叠加类型]ID和来源相同互斥", 0)]
	public sealed class IdAndFromExclusive : OverlayType
	{
		public const int __ID__ = -429544877;

		public IdAndFromExclusive(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static IdAndFromExclusive DeserializeIdAndFromExclusive(ByteBuf _buf)
		{
			return new IdAndFromExclusive(_buf);
		}

		public override int GetTypeId()
		{
			return -429544877;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((OverlayType)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((OverlayType)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ }";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
