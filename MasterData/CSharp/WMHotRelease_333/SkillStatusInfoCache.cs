public class SkillStatusInfoCache : BaseStaticInfoCache<SkillStatusInfo>
{
	private static SkillStatusInfoCache _inst;

	public static SkillStatusInfoCache inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new SkillStatusInfoCache();
				_inst.Init((int statusId) => new SkillStatusInfo(statusId));
			}
			return _inst;
		}
	}
}
