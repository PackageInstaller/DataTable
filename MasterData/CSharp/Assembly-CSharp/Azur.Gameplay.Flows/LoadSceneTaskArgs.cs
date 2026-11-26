using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class LoadSceneTaskArgs : FlowTaskArgs
{
	public int worldId;

	public string sceneName;

	public bool isNoGameplayLogic;

	public Vector3 transferPos;

	public List<string> whiteBoxSceneNames;

	public override void Reset()
	{
		worldId = 0;
		sceneName = string.Empty;
		transferPos = Vector3.zero;
		isNoGameplayLogic = false;
		whiteBoxSceneNames = null;
	}
}
