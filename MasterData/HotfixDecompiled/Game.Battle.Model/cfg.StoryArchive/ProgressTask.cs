namespace cfg.StoryArchive
{
	[Serializable]
	[Name("进度taskid", 0)]
	public sealed class ProgressTask : BeanBase
	{
		[fsSerializeAs("Progress")]
		[LubanName("Progress")]
		private int __Progress;

		[fsSerializeAs("TaskID")]
		[LubanName("TaskID")]
		private int __TaskID;

		public const int __ID__ = 1605334931;

		public int Progress
		{
			get
			{
				return __Progress;
			}
			set
			{
				__Progress = value;
			}
		}

		public int TaskID
		{
			get
			{
				return __TaskID;
			}
			set
			{
				__TaskID = value;
			}
		}

		public ProgressTask(ByteBuf _buf)
		{
			((cfg.StoryArchive.ProgressTask)(this)).Progress = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryArchive.ProgressTask)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.StoryArchive.ProgressTask)(this)).Progress = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryArchive.ProgressTask)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ProgressTask DeserializeProgressTask(ByteBuf _buf)
		{
			return new ProgressTask(_buf);
		}

		public override int GetTypeId()
		{
			return 1605334931;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Progress:";
			array[1] = ((cfg.StoryArchive.ProgressTask)(this)).Progress.ToString();
			array[2] = ",TaskID:";
			array[3] = ((cfg.StoryArchive.ProgressTask)(this)).TaskID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
