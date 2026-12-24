namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CrossStagePreloadStory : BeanBase
	{
		[fsSerializeAs("PreloadTriggerId")]
		[LubanName("PreloadTriggerId")]
		private int __PreloadTriggerId;

		[fsSerializeAs("PreloadStoryId")]
		[LubanName("PreloadStoryId")]
		private int __PreloadStoryId;

		[fsSerializeAs("CrossStage")]
		[LubanName("CrossStage")]
		private bool __CrossStage;

		public const int __ID__ = 1878883;

		public int PreloadTriggerId
		{
			get
			{
				return __PreloadTriggerId;
			}
			set
			{
				__PreloadTriggerId = value;
			}
		}

		public int PreloadStoryId
		{
			get
			{
				return __PreloadStoryId;
			}
			set
			{
				__PreloadStoryId = value;
			}
		}

		public bool CrossStage
		{
			get
			{
				return __CrossStage;
			}
			set
			{
				__CrossStage = value;
			}
		}

		public CrossStagePreloadStory(ByteBuf _buf)
		{
			((CrossStagePreloadStory)(this)).PreloadTriggerId = (((ByteBuf)(_buf)).ReadInt());
			((CrossStagePreloadStory)(this)).PreloadStoryId = (((ByteBuf)(_buf)).ReadInt());
			((CrossStagePreloadStory)(this)).CrossStage = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CrossStagePreloadStory)(this)).PreloadTriggerId = (((ByteBuf)(_buf)).ReadInt());
			((CrossStagePreloadStory)(this)).PreloadStoryId = (((ByteBuf)(_buf)).ReadInt());
			((CrossStagePreloadStory)(this)).CrossStage = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CrossStagePreloadStory DeserializeCrossStagePreloadStory(ByteBuf _buf)
		{
			return new CrossStagePreloadStory(_buf);
		}

		public override int GetTypeId()
		{
			return 1878883;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ PreloadTriggerId:";
			array[1] = ((CrossStagePreloadStory)(this)).PreloadTriggerId.ToString();
			array[2] = ",PreloadStoryId:";
			array[3] = ((CrossStagePreloadStory)(this)).PreloadStoryId.ToString();
			array[4] = ",CrossStage:";
			array[5] = ((CrossStagePreloadStory)(this)).CrossStage.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
