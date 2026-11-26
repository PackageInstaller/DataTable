using System;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

[Serializable]
public class AreaSwitchConfig
{
	public MoveDirection moveDirection = MoveDirection.None;

	public string areaName;

	public EAreaSwitchType areaSwitchType;

	public int targetIndex = -1;

	public int targetSubIndex = -1;
}
