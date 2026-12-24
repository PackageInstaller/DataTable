namespace cfg.CommonEffect
{
	[Serializable]
	[Name("降压药", 0)]
	public sealed class ReducePressurePill : CultivationEffectBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("ReduceValue")]
		[LubanName("ReduceValue")]
		private int __ReduceValue;

		public const int __ID__ = -1178419850;

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
			}
		}

		public cfg.story.CTbStoryLogic StoryID_Ref { get; private set; }

		public int ReduceValue
		{
			get
			{
				return __ReduceValue;
			}
			set
			{
				__ReduceValue = value;
			}
		}

		public ReducePressurePill(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ReducePressurePill)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ReducePressurePill)(this)).ReduceValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ReducePressurePill)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ReducePressurePill)(this)).ReduceValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ReducePressurePill DeserializeReducePressurePill(ByteBuf _buf)
		{
			return new ReducePressurePill(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((750320009), (-1928739859));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.ReducePressurePill)(this)).StoryID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.ReducePressurePill)(this)).StoryID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ StoryID:";
			array[1] = ((cfg.CommonEffect.ReducePressurePill)(this)).StoryID.ToString();
			array[2] = ",ReduceValue:";
			array[3] = ((cfg.CommonEffect.ReducePressurePill)(this)).ReduceValue.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
