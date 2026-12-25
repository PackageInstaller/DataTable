using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompEquip : BattleActorCompBase, IBattleActorCompEquip, IBattleActorComp, ICommonActorComp, IBattleActorEquip
{
	protected IBattleActorCompBufContainer m_compBufContainer;

	private ICommonActorCompEquip _0024co;

	public BattleActorCompEquip(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024co = m_owner._0024THd();
		m_compBufContainer = m_owner._0024stC();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024co._0024UoC((CharacterEquipType p1, int p2) =>
		{
			_0024vbA(p1, p2);
		});
		_0024co._0024voC((CharacterEquipType p1) =>
		{
			_0024VbA(p1);
		});
		return true;
	}

	public void _0024vbA(CharacterEquipType p1, int p2)
	{
	}

	public void _0024VbA(CharacterEquipType p1)
	{
	}

	private void _0024wbA(CharacterEquipType p1, int p2)
	{
		_0024vbA(p1, p2);
	}

	private void _0024WbA(CharacterEquipType p1)
	{
		_0024VbA(p1);
	}
}
