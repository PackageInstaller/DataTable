using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReplace4Self2Facilities : ActorBufReplaceOnDeath
{
	protected ActorBufReplace4Self2Facilities(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override int _0024kmC()
	{
		return 2;
	}

	protected override bool _0024LmC()
	{
		return true;
	}

	protected override int _0024mmC()
	{
		int num = m_confInfo.FuncParams.get_Item(1);
		if (num == 0)
		{
			return m_owner._0024bFC();
		}
		if (num < 0)
		{
			return _0024El()._0024gdd().DefaultNpcLevel;
		}
		return num;
	}
}
