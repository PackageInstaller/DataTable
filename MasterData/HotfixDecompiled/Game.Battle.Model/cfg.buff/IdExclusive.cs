namespace cfg.buff
{
	[Serializable]
	[Name("[叠加类型]ID互斥", 0)]
	public sealed class IdExclusive : OverlayType
	{
		public const int __ID__ = -1854002552;

		public IdExclusive(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static IdExclusive DeserializeIdExclusive(ByteBuf _buf)
		{
			return new IdExclusive(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-320978581), (-1533023971));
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
