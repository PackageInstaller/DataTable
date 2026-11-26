using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Serialization;

namespace Azur.Gameplay.WorldAbility;

[CreateAssetMenu(fileName = "AbilityTagSetting", menuName = "Gameplay/AbilityTagSetting")]
public class AbilityTagSetting : ScriptableObject
{
	public List<GameplayTag> CancelTags;

	public List<GameplayTag> BlockedTags;

	[FormerlySerializedAs("ActivationOwnedTags")]
	public List<GameplayTag> OwnedTags;

	[SerializeReference]
	public List<CommonActionDataBase> ActionList;

	private IEnumerable TreeViewOfGameplayTag;

	private void OnEnable()
	{
	}

	private void OnValidate()
	{
	}
}
