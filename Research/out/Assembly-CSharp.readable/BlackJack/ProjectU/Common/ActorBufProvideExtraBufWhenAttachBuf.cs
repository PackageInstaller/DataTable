using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufProvideExtraBufWhenAttachBuf : ActorBufTriggerable
{
	public ActorBufProvideExtraBufWhenAttachBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024QlC()
	{
		_0024cLC();
		_0024Ll();
		m_owner._0024ghC()._0024jYA(this);
		m_owner._0024NGC(new LogicEventBufIsTrigger(this));
		if (BattleLogSetting._0024JEb())
		{
			_0024El()._0024nfd(this._0024izA(), p2: true);
		}
		_0024FlC();
		m_owner._0024ghC()._0024JYA(this);
		return true;
	}

	protected override void _0024FlC()
	{
	}

	public int _0024SQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024tQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
