using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AISpecialStateComponent : BaseComponent
{
	[DontSerialize]
	public List<FAISpecialStateExitWrapper> Checkers = new List<FAISpecialStateExitWrapper>();

	[DontSerialize]
	public List<int> RemovalCheckerIndex = new List<int>();

	public override void OnReset()
	{
		Checkers.Clear();
		RemovalCheckerIndex.Clear();
	}
}
