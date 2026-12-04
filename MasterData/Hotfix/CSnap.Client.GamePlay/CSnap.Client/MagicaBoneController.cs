using System.Collections.Generic;
using CustomGamePlay;
using MagicaCloth;
using UnityEngine;

namespace CSnap.Client;

public class MagicaBoneController : MonoBehaviour
{
	public List<MagicaBoneContainer> MagicaBoneContainers = new List<MagicaBoneContainer>();

	private void OnDisable()
	{
		bool flag = MagicaBoneContainers == null || MagicaBoneContainers.Count == 0;
		if (!flag)
		{
			foreach (MagicaBoneContainer magicaBoneContainer in MagicaBoneContainers)
			{
				if (magicaBoneContainer.Cloth == null)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			InitController();
		}
	}

	public void InitController()
	{
		MagicaBoneContainers = new List<MagicaBoneContainer>();
		MagicaBoneCloth[] componentsInChildren = GetComponentsInChildren<MagicaBoneCloth>(includeInactive: true);
		List<MagicaBoneContainer> list = new List<MagicaBoneContainer>();
		MagicaBoneCloth[] array = componentsInChildren;
		foreach (MagicaBoneCloth magicaBoneCloth in array)
		{
			MagicaBoneContainer magicaBoneContainer = new MagicaBoneContainer(magicaBoneCloth);
			if (magicaBoneCloth.name.Contains("Hair"))
			{
				magicaBoneContainer.BoneType = EMagicaBoneType.Hair;
			}
			else
			{
				magicaBoneContainer.BoneType = EMagicaBoneType.Cloth;
			}
			foreach (MagicaBoneContainer magicaBoneContainer2 in MagicaBoneContainers)
			{
				if (magicaBoneContainer2.Cloth == magicaBoneCloth)
				{
					magicaBoneContainer.BoneType = magicaBoneContainer2.BoneType;
					magicaBoneContainer.MinimumQuality = magicaBoneContainer2.MinimumQuality;
				}
			}
			list.Add(magicaBoneContainer);
		}
		MagicaBoneContainers = list;
	}

	public void SetMagicaQuality(EMagicaBoneQuality targetQuality)
	{
		foreach (MagicaBoneContainer magicaBoneContainer in MagicaBoneContainers)
		{
			if (magicaBoneContainer.Cloth != null)
			{
				magicaBoneContainer.Cloth.enabled = targetQuality >= magicaBoneContainer.MinimumQuality;
			}
		}
	}

	public void ResetMagica()
	{
		foreach (MagicaBoneContainer magicaBoneContainer in MagicaBoneContainers)
		{
			if (magicaBoneContainer != null && magicaBoneContainer.Cloth != null)
			{
				magicaBoneContainer.Cloth.ResetCloth();
			}
		}
	}

	public void SetMagicaBoneCloth(EMagicaBoneType targetBone, bool clothEnabled)
	{
		foreach (MagicaBoneContainer magicaBoneContainer in MagicaBoneContainers)
		{
			if ((targetBone == EMagicaBoneType.All || magicaBoneContainer.BoneType == targetBone) && magicaBoneContainer.Cloth != null)
			{
				magicaBoneContainer.Cloth.enabled = clothEnabled;
			}
		}
	}
}
