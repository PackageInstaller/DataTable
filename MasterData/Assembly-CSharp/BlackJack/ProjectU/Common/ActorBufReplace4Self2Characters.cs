using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReplace4Self2Characters : ActorBufReplaceOnDeath
{
	protected ActorBufReplace4Self2Characters(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override int _0024NHC()
	{
		return 3;
	}

	protected override int _0024oHC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024OHC()
	{
		int num = m_confInfo.FuncParams.get_Item(2);
		if (num == 0)
		{
			return m_owner._0024fbC();
		}
		if (num < 0)
		{
			return _0024El()._0024eYC().DefaultNpcLevel;
		}
		return num;
	}
}
