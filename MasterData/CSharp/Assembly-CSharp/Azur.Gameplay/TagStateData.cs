using System.Collections;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay;

[CreateAssetMenu(fileName = "TagStateSetting", menuName = "Gameplay/State")]
public class TagStateData : ScriptableObject
{
	public List<GameplayTag> ownedTags = new List<GameplayTag>();

	public List<GameplayTag> canBeCanceledByTags = new List<GameplayTag>();

	public List<GameplayTag> dependenceTags = new List<GameplayTag>();

	public List<GameplayTag> blockedByTags = new List<GameplayTag>();

	public List<GameplayTag> waitTags = new List<GameplayTag>();

	public int prority;

	private IEnumerable TreeViewOfGameplayTag;

	private void OnEnable()
	{
	}

	private void OnValidate()
	{
	}
}
