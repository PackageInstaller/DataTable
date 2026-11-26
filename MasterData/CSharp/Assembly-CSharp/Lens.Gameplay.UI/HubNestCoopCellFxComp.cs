using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class HubNestCoopCellFxComp : MonoBehaviour
{
	public int maxStrength = 5;

	[SerializeField]
	private GameObject ThunderEfxRoot;

	[SerializeField]
	private GameObject IceEfxRoot;

	[SerializeField]
	private GameObject WaterEfxRoot;

	[SerializeField]
	private GameObject FireEfxRoot;

	[SerializeField]
	private GameObject LightEfxRoot;

	[SerializeField]
	private GameObject DarkEfxRoot;

	[SerializeField]
	private GameObject EarthEfxRoot;

	[SerializeField]
	private GameObject WindEfxRoot;

	[SerializeField]
	private GameObject WoodEfxRoot;

	private int setEleType = -1;

	private int setStrength = -1;

	private GameObject curEfxRoot;

	private Dictionary<int, Transform> strengthMapping = new Dictionary<int, Transform>();

	public void SetEffectInfo(int elementType, int strength, bool refresh = false)
	{
		setEleType = elementType;
		setStrength = strength;
		if (refresh)
		{
			UpdateEffect();
		}
	}

	public void UpdateEffect()
	{
		int num = setEleType;
		int num2 = setStrength;
		if (num != -1 && num2 != -1)
		{
			EDamageElementalType eDamageElementalType = (EDamageElementalType)num;
			ThunderEfxRoot.SetActive(eDamageElementalType == EDamageElementalType.Thunder);
			IceEfxRoot.SetActive(eDamageElementalType == EDamageElementalType.Ice);
			WaterEfxRoot.SetActive(eDamageElementalType == EDamageElementalType.Aqua);
			FireEfxRoot.SetActive(eDamageElementalType == EDamageElementalType.Fire);
			LightEfxRoot.SetActive(eDamageElementalType == EDamageElementalType.Lumiere);
			DarkEfxRoot.SetActive(eDamageElementalType == EDamageElementalType.Dark);
			EarthEfxRoot.SetActive(eDamageElementalType == EDamageElementalType.Earth);
			WindEfxRoot.SetActive(eDamageElementalType == EDamageElementalType.Wind);
			WoodEfxRoot.SetActive(eDamageElementalType == EDamageElementalType.Wood);
			switch (eDamageElementalType)
			{
			case EDamageElementalType.Thunder:
				curEfxRoot = ThunderEfxRoot;
				break;
			case EDamageElementalType.Ice:
				curEfxRoot = IceEfxRoot;
				break;
			case EDamageElementalType.Aqua:
				curEfxRoot = WaterEfxRoot;
				break;
			case EDamageElementalType.Fire:
				curEfxRoot = FireEfxRoot;
				break;
			case EDamageElementalType.Lumiere:
				curEfxRoot = LightEfxRoot;
				break;
			case EDamageElementalType.Dark:
				curEfxRoot = DarkEfxRoot;
				break;
			case EDamageElementalType.Earth:
				curEfxRoot = EarthEfxRoot;
				break;
			case EDamageElementalType.Wind:
				curEfxRoot = WindEfxRoot;
				break;
			case EDamageElementalType.Wood:
				curEfxRoot = WoodEfxRoot;
				break;
			default:
				curEfxRoot = null;
				break;
			}
			UpdateStrengthMapping();
			UpdateStrength(num2);
		}
	}

	private void UpdateStrengthMapping()
	{
		strengthMapping.Clear();
		if (curEfxRoot == null)
		{
			return;
		}
		Transform child = curEfxRoot.transform.GetChild(0);
		if (!(child != null))
		{
			return;
		}
		int childCount = child.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child2 = child.GetChild(i);
			if (child2 != null && child2.name != null && int.TryParse(child2.name, out var result))
			{
				strengthMapping.TryAdd(result, child2);
			}
		}
	}

	private void UpdateStrength(int strength)
	{
		for (int i = 1; i <= maxStrength; i++)
		{
			if (strengthMapping.TryGetValue(i, out var value))
			{
				value.SetActive(i == strength);
			}
		}
	}
}
