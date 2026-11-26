using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class WardrobeGroupClipData
{
	public List<WardrobeClipData> wardrobeClips = new List<WardrobeClipData>();

	public void Start(ref List<Transform> transList)
	{
		for (int i = 0; i < wardrobeClips.Count; i++)
		{
			WardrobeClipData wardrobeClipData = wardrobeClips.get_Item(i);
			if (!(wardrobeClipData != null))
			{
				continue;
			}
			wardrobeClipData.time = 0f;
			for (int j = 0; j < wardrobeClipData.list.Count; j++)
			{
				AnimationData animationData = wardrobeClipData.list.get_Item(j);
				for (int k = 0; k < transList.Count; k++)
				{
					if (transList.get_Item(k).name == animationData.path)
					{
						wardrobeClipData.clips.get_Item(j).trans = transList.get_Item(k);
						break;
					}
				}
			}
		}
	}

	public void Reset()
	{
		for (int i = 0; i < wardrobeClips.Count; i++)
		{
			WardrobeClipData wardrobeClipData = wardrobeClips.get_Item(i);
			if (wardrobeClipData != null)
			{
				wardrobeClipData.time = 0f;
			}
		}
	}

	public void Update()
	{
		for (int i = 0; i < wardrobeClips.Count; i++)
		{
			WardrobeClipData wardrobeClipData = wardrobeClips.get_Item(i);
			if (!(wardrobeClipData != null))
			{
				continue;
			}
			for (int j = 0; j < wardrobeClipData.list.Count; j++)
			{
				AnimationData animationData = wardrobeClipData.list.get_Item(j);
				ClipData clipData = wardrobeClipData.clips.get_Item(j);
				if (!(clipData.trans != null))
				{
					continue;
				}
				Vector3 zero = Vector3.zero;
				Quaternion identity = Quaternion.identity;
				Vector3 one = Vector3.one;
				for (int k = 0; k < animationData.curves.Count; k++)
				{
					float num = animationData.curves.get_Item(k).Evaluate(wardrobeClipData.time);
					if (animationData.propertyNames.get_Item(k) == 0)
					{
						zero.x = num;
					}
					if (animationData.propertyNames.get_Item(k) == 1)
					{
						zero.y = num;
					}
					if (animationData.propertyNames.get_Item(k) == 2)
					{
						zero.z = num;
					}
					if (animationData.propertyNames.get_Item(k) == 4)
					{
						identity.x = num;
					}
					if (animationData.propertyNames.get_Item(k) == 5)
					{
						identity.y = num;
					}
					if (animationData.propertyNames.get_Item(k) == 6)
					{
						identity.z = num;
					}
					if (animationData.propertyNames.get_Item(k) == 7)
					{
						identity.w = num;
					}
					if (animationData.propertyNames.get_Item(k) == 8)
					{
						one.x = num;
					}
					if (animationData.propertyNames.get_Item(k) == 9)
					{
						one.y = num;
					}
					if (animationData.propertyNames.get_Item(k) == 10)
					{
						one.z = num;
					}
				}
				clipData.localPosition = zero;
				clipData.localRotation = identity;
				clipData.localScale = one;
			}
			wardrobeClipData.time += Time.deltaTime;
			if (wardrobeClipData.time > wardrobeClipData.length)
			{
				wardrobeClipData.time -= wardrobeClipData.length;
			}
		}
	}

	public void GetClips(ref List<ClipData> list)
	{
		for (int i = 0; i < wardrobeClips.Count; i++)
		{
			WardrobeClipData wardrobeClipData = wardrobeClips.get_Item(i);
			if (!(wardrobeClipData == null))
			{
				for (int j = 0; j < wardrobeClipData.clips.Count; j++)
				{
					list.Add(wardrobeClipData.clips.get_Item(j));
				}
			}
		}
	}

	public void Combine(ref List<ClipData> list, float sWeight, float weight)
	{
		for (int i = 0; i < wardrobeClips.Count; i++)
		{
			WardrobeClipData wardrobeClipData = wardrobeClips.get_Item(i);
			if (wardrobeClipData == null)
			{
				continue;
			}
			for (int j = 0; j < wardrobeClipData.clips.Count; j++)
			{
				bool flag = false;
				ClipData clipData = wardrobeClipData.clips.get_Item(j);
				for (int k = 0; k < list.Count; k++)
				{
					if (clipData.trans == list.get_Item(k).trans)
					{
						ClipData clipData2 = list.get_Item(k);
						clipData2.localPosition = clipData2.localPosition * sWeight + clipData.localPosition * weight;
						clipData2.localRotation = new Quaternion(clipData2.localRotation.x * sWeight + clipData.localRotation.x * weight, clipData2.localRotation.y * sWeight + clipData.localRotation.y * weight, clipData2.localRotation.z * sWeight + clipData.localRotation.z * weight, clipData2.localRotation.w * sWeight + clipData.localRotation.w * weight);
						clipData2.localScale = clipData2.localScale * sWeight + clipData.localScale * weight;
						flag = true;
					}
				}
				if (!flag)
				{
					list.Add(clipData);
				}
			}
		}
	}
}
