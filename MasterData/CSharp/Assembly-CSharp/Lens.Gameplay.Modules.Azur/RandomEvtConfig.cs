using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[CreateAssetMenu(fileName = "random_evt_config", menuName = "AzurWorld/RandomEvt/CreateConfig")]
public class RandomEvtConfig : GameplayElementsData
{
	public string randomEvtDesc;

	public int blueprintId;

	public int aiId;

	public List<RandomEvtObjectConfig> objects = new List<RandomEvtObjectConfig>();
}
