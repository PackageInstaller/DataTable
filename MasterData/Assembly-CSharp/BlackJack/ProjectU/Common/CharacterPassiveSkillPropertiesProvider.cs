using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterPassiveSkillPropertiesProvider : CommonPropertiesProvider
{
	[CompilerGenerated]
	private int _0024WW;

	public int PassiveSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024WW;
		}
		[CompilerGenerated]
		private set
		{
			_0024WW = value;
		}
	}

	public CharacterPassiveSkillPropertiesProvider(int p1)
	{
		PassiveSkillId = p1;
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
		if (configDataPassiveSkillInfo != null)
		{
			foreach (CommonPropertyInfo properties in configDataPassiveSkillInfo.PropertiesList)
			{
				_0024UBb(properties);
			}
		}
		_0024uBb();
	}
}
