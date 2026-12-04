using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class MovementConfigInfoComponent : BaseComponent
{
	public Dictionary<int, MovementConfigBase> IdToMovementConfigDict = new Dictionary<int, MovementConfigBase>();

	public Dictionary<string, MovementConfigBase> NameToMovementConfigDict = new Dictionary<string, MovementConfigBase>();

	public override void OnReset()
	{
		IdToMovementConfigDict.Clear();
		NameToMovementConfigDict.Clear();
	}
}
