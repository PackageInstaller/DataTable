namespace cfg.Loading
{
	[Serializable]
	[Name("转场界面参数", 0)]
	public sealed class ScreenTransitionParam : LoadingPanelParamBase
	{
		[fsSerializeAs("Color")]
		[LubanName("Color")]
		private string __Color;

		public const int __ID__ = 2144251578;

		public string Color
		{
			get
			{
				return __Color;
			}
			set
			{
				__Color = value;
			}
		}

		public ScreenTransitionParam(ByteBuf _buf)
			: base(_buf)
		{
			((ScreenTransitionParam)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((ScreenTransitionParam)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static ScreenTransitionParam DeserializeScreenTransitionParam(ByteBuf _buf)
		{
			return new ScreenTransitionParam(_buf);
		}

		public override int GetTypeId()
		{
			return 2144251578;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((LoadingPanelParamBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((LoadingPanelParamBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ Color:" + ((ScreenTransitionParam)(this)).Color + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
