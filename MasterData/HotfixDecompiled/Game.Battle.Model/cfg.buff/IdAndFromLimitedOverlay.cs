namespace cfg.buff
{
	[Serializable]
	[Name("[叠加类型]ID和来源相同叠加", 0)]
	public sealed class IdAndFromLimitedOverlay : LimitedOverlayType
	{
		public const int __ID__ = -1272773951;

		public IdAndFromLimitedOverlay(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static IdAndFromLimitedOverlay DeserializeIdAndFromLimitedOverlay(ByteBuf _buf)
		{
			return new IdAndFromLimitedOverlay(_buf);
		}

		public override int GetTypeId()
		{
			return -1272773951;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((LimitedOverlayType)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((LimitedOverlayType)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ Num:" + ((LimitedOverlayType)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
