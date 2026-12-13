using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDivideMapAuraFixedDir : ActorBufDivideMapAura
{
	public ActorBufDivideMapAuraFixedDir(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024VGC()
	{
		int num = _0024xo();
		m_fixedDir = new Grid2D(num);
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
