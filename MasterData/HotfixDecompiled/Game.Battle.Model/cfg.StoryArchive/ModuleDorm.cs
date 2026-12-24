namespace cfg.StoryArchive
{
	[Serializable]
	[Name("宿舍", 0)]
	public sealed class ModuleDorm : ModuleSystem
	{
		[fsSerializeAs("DormNavigation")]
		[LubanName("DormNavigation")]
		private DormNavigation __DormNavigation;

		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		public const int __ID__ = 122466067;

		public DormNavigation DormNavigation
		{
			get
			{
				return __DormNavigation;
			}
			set
			{
				__DormNavigation = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum IpId
		{
			get
			{
				return __IpId;
			}
			set
			{
				__IpId = value;
			}
		}

		public ModuleDorm(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.StoryArchive.ModuleDorm)(this)).DormNavigation = (cfg.StoryArchive.DormNavigation)(((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryArchive.ModuleDorm)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.StoryArchive.ModuleDorm)(this)).DormNavigation = (cfg.StoryArchive.DormNavigation)(((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryArchive.ModuleDorm)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ModuleDorm DeserializeModuleDorm(ByteBuf _buf)
		{
			return new ModuleDorm(_buf);
		}

		public override int GetTypeId()
		{
			return 122466067;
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
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ DormNavigation:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.StoryArchive.ModuleDorm)(this)).DormNavigation.ToString();
			array[2] = ",IpId:";
			array[3] = ((cfg.StoryArchive.ModuleDorm)(this)).IpId.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
