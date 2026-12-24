namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class BEditorStoryConfigTable : BeanBase
	{
		[fsSerializeAs("ClipID")]
		[LubanName("ClipID")]
		private int __ClipID;

		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("DialogueNodeID")]
		[LubanName("DialogueNodeID")]
		private int __DialogueNodeID;

		[fsSerializeAs("CharacterAvatar")]
		[LubanName("CharacterAvatar")]
		private string __CharacterAvatar;

		[fsSerializeAs("Section")]
		[LubanName("Section")]
		private int __Section;

		[fsSerializeAs("StartFrame")]
		[LubanName("StartFrame")]
		private int __StartFrame;

		[fsSerializeAs("EndFrame")]
		[LubanName("EndFrame")]
		private int __EndFrame;

		[fsSerializeAs("IsLoop")]
		[LubanName("IsLoop")]
		private bool __IsLoop;

		[fsSerializeAs("AnimName")]
		[LubanName("AnimName")]
		private string __AnimName;

		[fsSerializeAs("FOV")]
		[LubanName("FOV")]
		private float __FOV;

		public const int __ID__ = -877206035;

		public int ClipID
		{
			get
			{
				return __ClipID;
			}
			set
			{
				__ClipID = value;
			}
		}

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

		public int DialogueNodeID
		{
			get
			{
				return __DialogueNodeID;
			}
			set
			{
				__DialogueNodeID = value;
			}
		}

		public string CharacterAvatar
		{
			get
			{
				return __CharacterAvatar;
			}
			set
			{
				__CharacterAvatar = value;
			}
		}

		public int Section
		{
			get
			{
				return __Section;
			}
			set
			{
				__Section = value;
			}
		}

		public int StartFrame
		{
			get
			{
				return __StartFrame;
			}
			set
			{
				__StartFrame = value;
			}
		}

		public int EndFrame
		{
			get
			{
				return __EndFrame;
			}
			set
			{
				__EndFrame = value;
			}
		}

		public bool IsLoop
		{
			get
			{
				return __IsLoop;
			}
			set
			{
				__IsLoop = value;
			}
		}

		public string AnimName
		{
			get
			{
				return __AnimName;
			}
			set
			{
				__AnimName = value;
			}
		}

		public float FOV
		{
			get
			{
				return __FOV;
			}
			set
			{
				__FOV = value;
			}
		}

		public BEditorStoryConfigTable(ByteBuf _buf)
		{
			((BEditorStoryConfigTable)(this)).ClipID = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).DialogueNodeID = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).CharacterAvatar = (string)(((ByteBuf)(_buf)).ReadString());
			((BEditorStoryConfigTable)(this)).Section = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).StartFrame = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).EndFrame = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((BEditorStoryConfigTable)(this)).AnimName = (string)(((ByteBuf)(_buf)).ReadString());
			((BEditorStoryConfigTable)(this)).FOV = (((ByteBuf)(_buf)).ReadFloat());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((BEditorStoryConfigTable)(this)).ClipID = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).DialogueNodeID = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).CharacterAvatar = (string)(((ByteBuf)(_buf)).ReadString());
			((BEditorStoryConfigTable)(this)).Section = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).StartFrame = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).EndFrame = (((ByteBuf)(_buf)).ReadInt());
			((BEditorStoryConfigTable)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((BEditorStoryConfigTable)(this)).AnimName = (string)(((ByteBuf)(_buf)).ReadString());
			((BEditorStoryConfigTable)(this)).FOV = (((ByteBuf)(_buf)).ReadFloat());
		}

		public static BEditorStoryConfigTable DeserializeBEditorStoryConfigTable(ByteBuf _buf)
		{
			return new BEditorStoryConfigTable(_buf);
		}

		public override int GetTypeId()
		{
			return -877206035;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((-225272162), (225272183))];
			array[0] = "{ ClipID:";
			array[1] = ((BEditorStoryConfigTable)(this)).ClipID.ToString();
			array[2] = ",StoryID:";
			array[3] = ((BEditorStoryConfigTable)(this)).StoryID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",DialogueNodeID:";
			array[5] = ((BEditorStoryConfigTable)(this)).DialogueNodeID.ToString();
			array[6] = ",CharacterAvatar:";
			array[7] = ((BEditorStoryConfigTable)(this)).CharacterAvatar;
			array[8] = ",Section:";
			array[9] = ((BEditorStoryConfigTable)(this)).Section.ToString();
			array[10] = ",StartFrame:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((BEditorStoryConfigTable)(this)).StartFrame.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",EndFrame:";
			array[13] = ((BEditorStoryConfigTable)(this)).EndFrame.ToString();
			array[14] = ",IsLoop:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((BEditorStoryConfigTable)(this)).IsLoop.ToString();
			array[16] = ",AnimName:";
			array[17] = ((BEditorStoryConfigTable)(this)).AnimName;
			array[18] = ",FOV:";
			array[19] = ((BEditorStoryConfigTable)(this)).FOV.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((BEditorStoryConfigTable)(this)).AnimName.ToString();
		}
	}
}
