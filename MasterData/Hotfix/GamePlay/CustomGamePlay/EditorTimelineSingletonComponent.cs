using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class EditorTimelineSingletonComponent : BaseComponent
{
	public Dictionary<string, EditorLogicTimelineDataBase> EditorLogicTimelineDataBases = new Dictionary<string, EditorLogicTimelineDataBase>();

	public override void OnReset()
	{
		EditorLogicTimelineDataBases.Clear();
	}
}
