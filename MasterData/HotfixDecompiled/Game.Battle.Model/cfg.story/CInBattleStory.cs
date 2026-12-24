namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CInBattleStory : BeanBase
	{
		[fsSerializeAs("SceneId")]
		[LubanName("SceneId")]
		private int __SceneId;

		[fsSerializeAs("RoundNum")]
		[LubanName("RoundNum")]
		private int __RoundNum;

		[fsSerializeAs("PreStoryID")]
		[LubanName("PreStoryID")]
		private int __PreStoryID;

		[fsSerializeAs("PostStoryID")]
		[LubanName("PostStoryID")]
		private int __PostStoryID;

		public const int __ID__ = -838781106;

		public int SceneId
		{
			get
			{
				return __SceneId;
			}
			set
			{
				__SceneId = value;
			}
		}

		public int RoundNum
		{
			get
			{
				return __RoundNum;
			}
			set
			{
				__RoundNum = value;
			}
		}

		public int PreStoryID
		{
			get
			{
				return __PreStoryID;
			}
			set
			{
				__PreStoryID = value;
			}
		}

		public int PostStoryID
		{
			get
			{
				return __PostStoryID;
			}
			set
			{
				__PostStoryID = value;
			}
		}

		public CInBattleStory(ByteBuf _buf)
		{
			((CInBattleStory)(this)).SceneId = (((ByteBuf)(_buf)).ReadInt());
			((CInBattleStory)(this)).RoundNum = (((ByteBuf)(_buf)).ReadInt());
			((CInBattleStory)(this)).PreStoryID = (((ByteBuf)(_buf)).ReadInt());
			((CInBattleStory)(this)).PostStoryID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CInBattleStory)(this)).SceneId = (((ByteBuf)(_buf)).ReadInt());
			((CInBattleStory)(this)).RoundNum = (((ByteBuf)(_buf)).ReadInt());
			((CInBattleStory)(this)).PreStoryID = (((ByteBuf)(_buf)).ReadInt());
			((CInBattleStory)(this)).PostStoryID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CInBattleStory DeserializeCInBattleStory(ByteBuf _buf)
		{
			return new CInBattleStory(_buf);
		}

		public override int GetTypeId()
		{
			return -838781106;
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
			array[0] = "{ SceneId:";
			array[1] = ((CInBattleStory)(this)).SceneId.ToString();
			array[2] = ",RoundNum:";
			array[3] = ((CInBattleStory)(this)).RoundNum.ToString();
			array[4] = ",PreStoryID:";
			array[5] = ((CInBattleStory)(this)).PreStoryID.ToString();
			array[6] = ",PostStoryID:";
			array[7] = ((CInBattleStory)(this)).PostStoryID.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
