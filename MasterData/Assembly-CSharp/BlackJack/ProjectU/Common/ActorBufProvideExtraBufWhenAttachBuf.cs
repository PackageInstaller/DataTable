using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufProvideExtraBufWhenAttachBuf : ActorBufTriggerable
{
	public ActorBufProvideExtraBufWhenAttachBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024WFC()
	{
		_0024igC();
		_0024Ll();
		m_owner._0024OBC()._0024NyA(this);
		m_owner._0024wbC(new LogicEventBufIsTrigger(this));
		if (BattleLogSetting._0024Ceb())
		{
			_0024El()._0024jZC(this._0024mYA(), _1: true);
		}
		_0024LFC();
		m_owner._0024OBC()._0024oyA(this);
		return true;
	}

	protected override void _0024LFC()
	{
	}

	public int _0024sQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024SQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
