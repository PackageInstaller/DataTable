namespace cfg.ip_character
{
	[Serializable]
	[Name("机体技能", 0)]
	public sealed class VtypeSkill : RewardBase
	{
		[fsSerializeAs("SkillNumberID")]
		[LubanName("SkillNumberID")]
		private int __SkillNumberID;

		public const int __ID__ = -2066916450;

		public int SkillNumberID
		{
			get
			{
				return __SkillNumberID;
			}
			set
			{
				__SkillNumberID = value;
			}
		}

		public VtypeSkill(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.ip_character.VtypeSkill)(this)).SkillNumberID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.VtypeSkill)(this)).SkillNumberID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static VtypeSkill DeserializeVtypeSkill(ByteBuf _buf)
		{
			return new VtypeSkill(_buf);
		}

		public override int GetTypeId()
		{
			return -2066916450;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.ip_character.RewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.ip_character.RewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ SkillNumberID:" + ((cfg.ip_character.VtypeSkill)(this)).SkillNumberID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
