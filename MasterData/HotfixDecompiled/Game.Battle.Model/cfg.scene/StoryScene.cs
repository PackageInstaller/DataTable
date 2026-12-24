namespace cfg.scene
{
	[Serializable]
	[Name("文戏场景", 0)]
	public sealed class StoryScene : CBasesScene
	{
		[fsSerializeAs("comment")]
		[LubanName("comment")]
		private string __comment;

		public const int __ID__ = 1183961945;

		public string Comment
		{
			get
			{
				return __comment;
			}
			set
			{
				__comment = value;
			}
		}

		public StoryScene(ByteBuf _buf)
			: base(_buf)
		{
			((StoryScene)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((StoryScene)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static StoryScene DeserializeStoryScene(ByteBuf _buf)
		{
			return new StoryScene(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1551759203), (1329126675));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((CBasesScene)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((CBasesScene)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "{ Id:";
			array[1] = ((CBasesScene)(this)).Id.ToString();
			array[2] = ",SceneReskey:";
			array[3] = ((CBasesScene)(this)).SceneReskey;
			array[4] = ",AdditiveSceneReskeys:";
			array[5] = StringUtil.CollectionToString((IEnumerable<string>)(((CBasesScene)(this)).AdditiveSceneReskeys));
			array[6] = ",IsDestoryImmediately:";
			array[7] = ((CBasesScene)(this)).IsDestoryImmediately.ToString();
			array[8] = ",Comment:";
			array[9] = ((StoryScene)(this)).Comment;
			array[10] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
