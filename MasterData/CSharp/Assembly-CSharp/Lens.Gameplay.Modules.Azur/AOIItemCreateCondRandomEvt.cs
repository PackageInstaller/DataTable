using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondRandomEvt : AOIItemCreateCondBase
{
	private AOIEnemyRandomEvtCreateCheck m_RandomEvtCheck = new AOIEnemyRandomEvtCreateCheck();

	protected override void OnInit()
	{
		m_RandomEvtCheck.Init();
		base.OnInit();
	}

	public override bool CanCreate(AOIItemBase itemBase, AABB2D checkBounds, out EAOIOutOfRangeReason reason)
	{
		return base.CanCreate(itemBase, checkBounds, out reason);
	}

	public override void ChangeCount(bool add, AOIItemBase itemBase)
	{
		base.ChangeCount(add, itemBase);
		if (itemBase is AOIItemEnemy aOIItemEnemy)
		{
			m_RandomEvtCheck.ChangeEnemyState(aOIItemEnemy.GetCheckData(), add);
		}
	}

	public override bool IsBelongs(AOIItemBase itemBase)
	{
		if (!(itemBase is AOIItemEnemy aOIItemEnemy))
		{
			return false;
		}
		AOIEnemyCheckData checkData = aOIItemEnemy.GetCheckData();
		if (m_RandomEvtCheck.IsBelongs(checkData))
		{
			return m_RandomEvtCheck.CanCreate(null, checkData);
		}
		return false;
	}
}
