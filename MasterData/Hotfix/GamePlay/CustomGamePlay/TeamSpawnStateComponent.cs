using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Game]
[DontSerialize]
public class TeamSpawnStateComponent : BaseComponent
{
	public Dictionary<uint, TeamSpawnState> DeathPointDictionary = new Dictionary<uint, TeamSpawnState>();

	public override void OnReset()
	{
		DeathPointDictionary.Clear();
	}
}
