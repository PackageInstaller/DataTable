using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class BattleInfoMono : BattleMonoBehaviour
{
	[SerializeField]
	public BattleFieldInfo battleField;

	public override BattleSerializable GetSerData()
	{
		return battleField;
	}
}
