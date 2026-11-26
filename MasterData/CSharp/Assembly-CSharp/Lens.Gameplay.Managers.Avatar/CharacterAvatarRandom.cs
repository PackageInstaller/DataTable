using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class CharacterAvatarRandom : MonoBehaviour
{
	public List<Randomizer> Randomizers;

	public GameObject prefab;

	public GameObject ParentObject;

	public bool ShowPlaceholder;

	public bool GenerateGrid;

	public int GridXSize = 5;

	public int GridZSize = 4;

	public float GridDistance = 1.5f;

	public float RandomOffset;

	public bool RandomRotation;

	public string NameBase = "Pat";

	public RandomAvatarEvent RandomAvatarGenerated;

	private DynamicCharacterAvatar RandomAvatar;

	private GameObject character;

	private void Start()
	{
		if (ParentObject == null)
		{
			ParentObject = gameObject;
		}
		if (!GenerateGrid)
		{
			if (RandomRotation)
			{
				GenerateRandomCharacter(transform.position, RandRotation(transform.rotation), NameBase);
			}
			else
			{
				GenerateRandomCharacter(transform.position, transform.rotation, NameBase);
			}
			return;
		}
		float num = 0f - (float)GridXSize * GridDistance / 2f;
		int num2 = 0;
		for (int i = 0; i < GridXSize; i++)
		{
			float num3 = 0f - (float)GridZSize * GridDistance / 2f;
			for (int j = 0; j < GridZSize; j++)
			{
				Vector3 pos = new Vector3(transform.position.x + num, transform.position.y, transform.position.z + num3);
				if (RandomOffset != 0f)
				{
					pos.x += Random.Range(0f - RandomOffset, RandomOffset);
					pos.z += Random.Range(0f - RandomOffset, RandomOffset);
				}
				if (RandomRotation)
				{
					GenerateRandomCharacter(pos, RandRotation(transform.rotation), NameBase + " " + num2);
				}
				else
				{
					GenerateRandomCharacter(pos, transform.rotation, NameBase + " " + num2);
				}
				num2++;
				num3 += GridDistance;
			}
			num += GridDistance;
		}
	}

	private Quaternion RandRotation(Quaternion src)
	{
		Vector3 eulerAngles = src.eulerAngles;
		return Quaternion.Euler(eulerAngles.x, Random.Range(0f, 359.9f), eulerAngles.z);
	}

	public void GenerateRandomCharacter(Vector3 Pos, Quaternion Rot, string Name)
	{
		if ((bool)prefab)
		{
			GameObject result = AzurAssets.Instantiate(prefab, isAsync: false).Result;
			result.transform.position = Pos;
			result.transform.rotation = Rot;
			if (ParentObject != null)
			{
				result.transform.parent = ParentObject.transform;
			}
			RandomAvatar = result.GetComponent<DynamicCharacterAvatar>();
			result.name = Name;
			if (RandomAvatarGenerated != null)
			{
				RandomAvatarGenerated.Invoke(gameObject, result);
			}
		}
		Randomize(RandomAvatar);
		RandomAvatar.BuildCharacter(!RandomAvatar.BundleCheck);
	}

	public RandomWardrobeSlot GetRandomWardrobe(List<RandomWardrobeSlot> wardrobeSlots)
	{
		int num = 0;
		foreach (RandomWardrobeSlot wardrobeSlot in wardrobeSlots)
		{
			num += wardrobeSlot.Chance;
		}
		foreach (RandomWardrobeSlot wardrobeSlot2 in wardrobeSlots)
		{
			if (Random.Range(0, num) < wardrobeSlot2.Chance)
			{
				return wardrobeSlot2;
			}
		}
		return wardrobeSlots.get_Item(wardrobeSlots.Count - 1);
	}

	private OverlayColorData GetRandomColor(RandomColors rc)
	{
		int num = Random.Range(0, rc.ColorTable.colors.Length);
		return rc.ColorTable.colors[num];
	}

	private void AddRandomSlot(DynamicCharacterAvatar Avatar, RandomWardrobeSlot uwr)
	{
		Avatar.SetSlot(uwr.WardrobeSlot);
		if (uwr.Colors == null)
		{
			return;
		}
		foreach (RandomColors color in uwr.Colors)
		{
			if (color.ColorTable != null)
			{
				OverlayColorData randomColor = GetRandomColor(color);
				Avatar.SetColor(color.ColorName, randomColor, UpdateTexture: false);
			}
		}
	}

	public void Randomize(DynamicCharacterAvatar Avatar)
	{
		Avatar.WardrobeRecipes.Clear();
		Randomizer randomizer = null;
		if (Randomizers != null)
		{
			if (Randomizers.Count == 0)
			{
				return;
			}
			randomizer = ((Randomizers.Count != 1) ? Randomizers.get_Item(Random.Range(0, Randomizers.Count)) : Randomizers.get_Item(0));
		}
		if (!(Avatar != null) || !(randomizer != null))
		{
			return;
		}
		RandomAvatar randomAvatar = randomizer.GetRandomAvatar();
		Avatar.ChangeRaceData(randomAvatar.RaceName);
		PredefinedDNA randomDNA = randomAvatar.GetRandomDNA();
		Avatar.predefinedDNA = randomDNA;
		Dictionary<string, List<RandomWardrobeSlot>> randomSlots = randomAvatar.GetRandomSlots();
		if (randomAvatar.SharedColors != null && randomAvatar.SharedColors.Count > 0)
		{
			foreach (RandomColors sharedColor in randomAvatar.SharedColors)
			{
				if (sharedColor.ColorTable != null)
				{
					Avatar.SetColor(sharedColor.ColorName, GetRandomColor(sharedColor), UpdateTexture: false);
				}
			}
		}
		foreach (string key in randomSlots.Keys)
		{
			List<RandomWardrobeSlot> wardrobeSlots = randomSlots.get_Item(key);
			RandomWardrobeSlot randomWardrobe = GetRandomWardrobe(wardrobeSlots);
			if (randomWardrobe.WardrobeSlot != null)
			{
				AddRandomSlot(Avatar, randomWardrobe);
			}
		}
	}
}
