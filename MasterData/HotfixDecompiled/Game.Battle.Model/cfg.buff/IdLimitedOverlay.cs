namespace cfg.buff
{
	[Serializable]
	[Name("[叠加类型]ID相同叠加", 0)]
	public sealed class IdLimitedOverlay : LimitedOverlayType
	{
		public const int __ID__ = -20227156;

		public IdLimitedOverlay(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static IdLimitedOverlay DeserializeIdLimitedOverlay(ByteBuf _buf)
		{
			return new IdLimitedOverlay(_buf);
		}

		public override int GetTypeId()
		{
			return -20227156;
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
