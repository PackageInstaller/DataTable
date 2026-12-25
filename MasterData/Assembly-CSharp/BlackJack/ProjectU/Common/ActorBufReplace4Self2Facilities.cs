using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReplace4Self2Facilities : ActorBufReplaceOnDeath
{
	protected ActorBufReplace4Self2Facilities(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override int _0024HnC()
	{
		return 2;
	}

	protected override bool _0024jnC()
	{
		return true;
	}

	protected override int _0024JnC()
	{
		int num = m_confInfo.FuncParams.get_Item(1);
		if (num == 0)
		{
			return m_owner._0024WgC();
		}
		if (num < 0)
		{
			return _0024El()._0024ied().DefaultNpcLevel;
		}
		return num;
	}
}
