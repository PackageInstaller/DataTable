using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompEquip : BattleActorCompBase, IBattleActorCompEquip, IBattleActorComp, ICommonActorComp, IBattleActorEquip
{
	protected IBattleActorCompBufContainer m_compBufContainer;

	private ICommonActorCompEquip _0024bo;

	public BattleActorCompEquip(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024bo = m_owner._0024Pcd();
		m_compBufContainer = m_owner._0024WNC();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024bo._0024ZIC((CharacterEquipType characterEquipType, int num) =>
		{
			_0024SbA(characterEquipType, num);
		});
		_0024bo._0024ajC((CharacterEquipType characterEquipType) =>
		{
			_0024tbA(characterEquipType);
		});
		return true;
	}

	public void _0024SbA(CharacterEquipType _1, int _1)
	{
	}

	public void _0024tbA(CharacterEquipType _1)
	{
	}

	private void _0024TbA(CharacterEquipType _1, int _1)
	{
		_0024SbA(_1, _1);
	}

	private void _0024ubA(CharacterEquipType _1)
	{
		_0024tbA(_1);
	}
}
