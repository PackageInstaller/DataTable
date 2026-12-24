namespace cfg.buff
{
	[Serializable]
	public abstract class LimitedOverlayType : OverlayType
	{
		[fsSerializeAs("num")]
		[LubanName("num")]
		private int __num;

		public int Num
		{
			get
			{
				return __num;
			}
			set
			{
				__num = value;
			}
		}

		public LimitedOverlayType(ByteBuf _buf)
			: base(_buf)
		{
			((LimitedOverlayType)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((LimitedOverlayType)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static LimitedOverlayType DeserializeLimitedOverlayType(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 == ExprUtility.Add((-832823249), (812596093)))
					{
						num = 2;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				case 2:
					return new IdLimitedOverlay(_buf);
				case 3:
					return new IdAndFromLimitedOverlay(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 != ExprUtility.Add((1692338954), (1329854391))) ? 1 : 3);
					break;
				}
			}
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
			return "{ Num:" + ((LimitedOverlayType)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
