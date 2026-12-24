namespace cfg.GloryMemory
{
	[Serializable]
	[Name("荣耀回忆-故事", 0)]
	public sealed class CGloryMemoryStory : BeanBase
	{
		[fsSerializeAs("ChapterID")]
		[LubanName("ChapterID")]
		private int __ChapterID;

		[fsSerializeAs("TeamID")]
		[LubanName("TeamID")]
		private cfg.TeamName.TeamID __TeamID;

		[fsSerializeAs("Title")]
		[LubanName("Title")]
		private string __Title;

		[fsSerializeAs("Text")]
		[LubanName("Text")]
		private string __Text;

		[fsSerializeAs("Image1")]
		[LubanName("Image1")]
		private string __Image1;

		[fsSerializeAs("Image2")]
		[LubanName("Image2")]
		private string __Image2;

		[fsSerializeAs("Image3")]
		[LubanName("Image3")]
		private string __Image3;

		public const int __ID__ = -964908182;

		public int ChapterID
		{
			get
			{
				return __ChapterID;
			}
			set
			{
				__ChapterID = value;
			}
		}

		public cfg.TeamName.TeamID TeamID
		{
			get
			{
				return __TeamID;
			}
			set
			{
				__TeamID = value;
			}
		}

		public string Title
		{
			get
			{
				return __Title;
			}
			set
			{
				__Title = value;
			}
		}

		public string Text
		{
			get
			{
				return __Text;
			}
			set
			{
				__Text = value;
			}
		}

		public string Image1
		{
			get
			{
				return __Image1;
			}
			set
			{
				__Image1 = value;
			}
		}

		public string Image2
		{
			get
			{
				return __Image2;
			}
			set
			{
				__Image2 = value;
			}
		}

		public string Image3
		{
			get
			{
				return __Image3;
			}
			set
			{
				__Image3 = value;
			}
		}

		public CGloryMemoryStory(ByteBuf _buf)
		{
			((cfg.GloryMemory.CGloryMemoryStory)(this)).ChapterID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).TeamID = (cfg.TeamName.TeamID)(((ByteBuf)(_buf)).ReadInt());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Title = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Image1 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Image2 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Image3 = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.GloryMemory.CGloryMemoryStory)(this)).ChapterID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).TeamID = (cfg.TeamName.TeamID)(((ByteBuf)(_buf)).ReadInt());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Title = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Image1 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Image2 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.GloryMemory.CGloryMemoryStory)(this)).Image3 = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CGloryMemoryStory DeserializeCGloryMemoryStory(ByteBuf _buf)
		{
			return new CGloryMemoryStory(_buf);
		}

		public override int GetTypeId()
		{
			return -964908182;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ ChapterID:";
			array[1] = ((cfg.GloryMemory.CGloryMemoryStory)(this)).ChapterID.ToString();
			array[2] = ",TeamID:";
			array[3] = ((cfg.GloryMemory.CGloryMemoryStory)(this)).TeamID.ToString();
			array[4] = ",Title:";
			array[5] = ((cfg.GloryMemory.CGloryMemoryStory)(this)).Title;
			array[6] = ",Text:";
			array[7] = ((cfg.GloryMemory.CGloryMemoryStory)(this)).Text;
			array[8] = ",Image1:";
			array[9] = ((cfg.GloryMemory.CGloryMemoryStory)(this)).Image1;
			array[10] = ",Image2:";
			array[11] = ((cfg.GloryMemory.CGloryMemoryStory)(this)).Image2;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Image3:";
			array[13] = ((cfg.GloryMemory.CGloryMemoryStory)(this)).Image3;
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
