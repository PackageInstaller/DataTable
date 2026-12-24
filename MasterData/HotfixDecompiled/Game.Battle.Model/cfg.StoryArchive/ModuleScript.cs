namespace cfg.StoryArchive
{
	[Serializable]
	[Name("剧本", 0)]
	public sealed class ModuleScript : ModuleSystem
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		public const int __ID__ = 2144128152;

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public ModuleScript(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.StoryArchive.ModuleScript)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.StoryArchive.ModuleScript)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ModuleScript DeserializeModuleScript(ByteBuf _buf)
		{
			return new ModuleScript(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1949598747), (194529405));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.StoryArchive.ModuleSystem)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.StoryArchive.ModuleSystem)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ ScriptID:" + ((cfg.StoryArchive.ModuleScript)(this)).ScriptID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
