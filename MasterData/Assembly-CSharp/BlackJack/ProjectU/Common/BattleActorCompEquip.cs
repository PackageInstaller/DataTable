using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompEquip : BattleActorCompBase, IBattleActorCompEquip, IBattleActorComp, ICommonActorComp, IBattleActorEquip
{
	protected IBattleActorCompBufContainer m_compBufContainer;

	private ICommonActorCompEquip _0024WN;

	public BattleActorCompEquip(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024WN = m_owner._0024RGd();
		m_compBufContainer = m_owner._0024TsC();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024WN._0024wnC((CharacterEquipType characterEquipType, int num) =>
		{
			_0024rbA(characterEquipType, num);
		});
		_0024WN._0024WnC((CharacterEquipType characterEquipType) =>
		{
			_0024RbA(characterEquipType);
		});
		return true;
	}

	public void _0024rbA(CharacterEquipType _1, int _1)
	{
	}

	public void _0024RbA(CharacterEquipType _1)
	{
	}

	private void _0024sbA(CharacterEquipType _1, int _1)
	{
		_0024rbA(_1, _1);
	}

	private void _0024SbA(CharacterEquipType _1)
	{
		_0024RbA(_1);
	}
}
