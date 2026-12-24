namespace cfg.story
{
	[Serializable]
	[Name("无", 0)]
	public sealed class CStorySkipTransistionNone : CStorySkipTransistionBase
	{
		[fsSerializeAs("Param1")]
		[LubanName("Param1")]
		private int __Param1;

		[fsSerializeAs("Param2")]
		[LubanName("Param2")]
		private int __Param2;

		public const int __ID__ = 809257268;

		public int Param1
		{
			get
			{
				return __Param1;
			}
			set
			{
				__Param1 = value;
			}
		}

		public int Param2
		{
			get
			{
				return __Param2;
			}
			set
			{
				__Param2 = value;
			}
		}

		public CStorySkipTransistionNone(ByteBuf _buf)
			: base(_buf)
		{
			((CStorySkipTransistionNone)(this)).Param1 = (((ByteBuf)(_buf)).ReadInt());
			((CStorySkipTransistionNone)(this)).Param2 = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CStorySkipTransistionNone)(this)).Param1 = (((ByteBuf)(_buf)).ReadInt());
			((CStorySkipTransistionNone)(this)).Param2 = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CStorySkipTransistionNone DeserializeCStorySkipTransistionNone(ByteBuf _buf)
		{
			return new CStorySkipTransistionNone(_buf);
		}

		public override int GetTypeId()
		{
			return 809257268;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((CStorySkipTransistionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((CStorySkipTransistionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Param1:";
			array[1] = ((CStorySkipTransistionNone)(this)).Param1.ToString();
			array[2] = ",Param2:";
			array[3] = ((CStorySkipTransistionNone)(this)).Param2.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
