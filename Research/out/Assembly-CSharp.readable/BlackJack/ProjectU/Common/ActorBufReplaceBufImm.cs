using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceBufImm : ActorBufReplaceBuf
{
	public ActorBufReplaceBufImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024xr(), _0024qr(), _0024Qr());
	}

	protected int _0024xr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}
}
