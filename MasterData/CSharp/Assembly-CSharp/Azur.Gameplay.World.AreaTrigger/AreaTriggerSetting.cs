using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using UnityEngine;

namespace Azur.Gameplay.World.AreaTrigger;

[CreateAssetMenu(fileName = "AreaTriggerSetting", menuName = "AreaTrigger/AreaTriggerSetting")]
public class AreaTriggerSetting : ScriptableObject
{
	[SerializeReference]
	public List<CommonActionDataBase> InActionList;

	[SerializeReference]
	public List<CommonActionDataBase> StayActionList;

	[SerializeReference]
	public List<CommonActionDataBase> OutActionList;

	public List<int> playerChangeInFire;

	public List<int> playerChangeOutFire;
}
