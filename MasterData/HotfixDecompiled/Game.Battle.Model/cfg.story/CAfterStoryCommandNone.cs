namespace cfg.story
{
	[Serializable]
	[Name("无", 0)]
	public sealed class CAfterStoryCommandNone : AfterStoryCommandBase
	{
		[fsSerializeAs("Param1")]
		[LubanName("Param1")]
		private int __Param1;

		[fsSerializeAs("Param2")]
		[LubanName("Param2")]
		private int __Param2;

		[fsSerializeAs("Param3")]
		[LubanName("Param3")]
		private int __Param3;

		public const int __ID__ = 1312677760;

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

		public int Param3
		{
			get
			{
				return __Param3;
			}
			set
			{
				__Param3 = value;
			}
		}

		public CAfterStoryCommandNone(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.story.CAfterStoryCommandNone)(this)).Param1 = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.CAfterStoryCommandNone)(this)).Param2 = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.CAfterStoryCommandNone)(this)).Param3 = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.story.CAfterStoryCommandNone)(this)).Param1 = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.CAfterStoryCommandNone)(this)).Param2 = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.CAfterStoryCommandNone)(this)).Param3 = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CAfterStoryCommandNone DeserializeCAfterStoryCommandNone(ByteBuf _buf)
		{
			return new CAfterStoryCommandNone(_buf);
		}

		public override int GetTypeId()
		{
			return 0x5207E923 ^ 473577123;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.story.AfterStoryCommandBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.story.AfterStoryCommandBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Param1:";
			array[1] = ((cfg.story.CAfterStoryCommandNone)(this)).Param1.ToString();
			array[2] = ",Param2:";
			array[3] = ((cfg.story.CAfterStoryCommandNone)(this)).Param2.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Param3:";
			array[5] = ((cfg.story.CAfterStoryCommandNone)(this)).Param3.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
