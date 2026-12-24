namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class StoryFlowPlacementPreset : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("FileName")]
		[LubanName("FileName")]
		private string __FileName;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private string __Type;

		public const int __ID__ = 1981308634;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public string FileName
		{
			get
			{
				return __FileName;
			}
			set
			{
				__FileName = value;
			}
		}

		public string Detail
		{
			get
			{
				return __Detail;
			}
			set
			{
				__Detail = value;
			}
		}

		public string Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public StoryFlowPlacementPreset(ByteBuf _buf)
		{
			((StoryFlowPlacementPreset)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((StoryFlowPlacementPreset)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((StoryFlowPlacementPreset)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((StoryFlowPlacementPreset)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((StoryFlowPlacementPreset)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((StoryFlowPlacementPreset)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((StoryFlowPlacementPreset)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((StoryFlowPlacementPreset)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static StoryFlowPlacementPreset DeserializeStoryFlowPlacementPreset(ByteBuf _buf)
		{
			return new StoryFlowPlacementPreset(_buf);
		}

		public override int GetTypeId()
		{
			return 1981308634;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ ID:";
			array[1] = ((StoryFlowPlacementPreset)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((StoryFlowPlacementPreset)(this)).FileName;
			array[4] = ",Detail:";
			array[5] = ((StoryFlowPlacementPreset)(this)).Detail;
			array[6] = ",Type:";
			array[7] = ((StoryFlowPlacementPreset)(this)).Type;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((StoryFlowPlacementPreset)(this)).FileName.ToString();
		}
	}
}
