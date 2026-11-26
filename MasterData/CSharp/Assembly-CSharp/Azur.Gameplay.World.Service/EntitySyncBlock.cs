using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service;

public struct EntitySyncBlock
{
	private bool hasSp;

	private bool hasHp;

	public int hp;

	public int sp;

	public int rescueVal;

	public AliveStateType aliveState;

	public ulong killerUID;

	public List<int> bornElementConfigIds;

	public void SetHp(int _hp)
	{
		hasHp = true;
		hp = _hp;
	}

	public bool GetHp(out int _hp)
	{
		_hp = hp;
		return hasHp;
	}

	public void SetSp(int _sp)
	{
		hasSp = true;
		sp = _sp;
	}

	public bool GetSp(out int _sp)
	{
		_sp = sp;
		return hasSp;
	}
}
