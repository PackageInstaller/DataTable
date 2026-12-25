using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDivideMapAuraFixedDir : ActorBufDivideMapAura
{
	public ActorBufDivideMapAuraFixedDir(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024PmC()
	{
		int p = _0024xo();
		m_fixedDir = new Grid2D(p);
	}

	protected int _0024xo()
	{
		return m_confInfo.FuncParams.get_Item(9);
	}

	public void _0024Xo()
	{
		_0024to();
	}
}
