using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterPassiveSkillPropertiesProvider : CommonPropertiesProvider
{
	[CompilerGenerated]
	private int _0024dW;

	public int PassiveSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024dW;
		}
		[CompilerGenerated]
		private set
		{
			_0024dW = value;
		}
	}

	public CharacterPassiveSkillPropertiesProvider(int _1)
	{
		PassiveSkillId = _1;
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		if (configDataPassiveSkillInfo != null)
		{
			foreach (CommonPropertyInfo properties in configDataPassiveSkillInfo.PropertiesList)
			{
				_0024obb(properties);
			}
		}
		_0024Nbb();
	}
}
