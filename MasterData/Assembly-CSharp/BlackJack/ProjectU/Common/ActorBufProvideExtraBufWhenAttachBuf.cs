using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufProvideExtraBufWhenAttachBuf : ActorBufTriggerable
{
	public ActorBufProvideExtraBufWhenAttachBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024tkC()
	{
		_0024EKC();
		_0024Ll();
		m_owner._0024kgC()._0024pyA(this);
		m_owner._0024sFC(new LogicEventBufIsTrigger(this));
		if (BattleLogSetting._0024eeb())
		{
			_0024El()._0024led(this._0024nYA(), _1: true);
		}
		_0024ikC();
		m_owner._0024kgC()._0024PyA(this);
		return true;
	}

	protected override void _0024ikC()
	{
	}

	public int _0024RQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024sQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
