using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[CreateAssetMenu(fileName = "GameplayTagSetting", menuName = "Gameplay/GameplayTagSetting")]
public class GameplayTagSetting : ScriptableObject
{
	[SerializeField]
	public List<string> tags;

	[SerializeField]
	public List<string> uniqueTags;
}
