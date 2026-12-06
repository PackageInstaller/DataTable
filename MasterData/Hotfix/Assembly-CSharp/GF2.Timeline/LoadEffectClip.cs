using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Timeline;

public class LoadEffectClip : PlayableAsset, ITimelineClipAsset
{
	[Header("特效设置")]
	[SerializeField]
	public List<GameObject> LoadEffectEntityList;

	[SerializeField]
	public string CurrentCostumeName = "";

	[SerializeField]
	public List<CostumeEffectObj> LoadEffectObjList;

	[SerializeField]
	public int CurrentMiscId;

	[SerializeField]
	public List<MiscEffectObj> MiscEffectObjList;

	[SerializeField]
	[Header("特效绑定设置")]
	public PIMILFHPNJI Modeltype;

	[SerializeField]
	public Vector3 positionOffset;

	[SerializeField]
	public Vector3 rotationOffset;

	[SerializeField]
	public Vector3 scaleOffset = Vector3.one;

	[SerializeField]
	public List<string> EffectTrackNameList;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		LoadEffectBehaviour template = new LoadEffectBehaviour
		{
			LoadEffectEntityList = LDNIBLDFKCJ(),
			Modeltype = Modeltype,
			positionOffset = positionOffset,
			rotationOffset = rotationOffset,
			scaleOffset = scaleOffset,
			EffectTrackNameList = EffectTrackNameList
		};
		return ScriptPlayable<LoadEffectBehaviour>.Create(AGPJGJBJACB, template);
	}

	public void NHDGEAMENKG(int GBIBGBLNKHN)
	{
		CurrentMiscId = GBIBGBLNKHN;
	}

	public void DLMMFBOMLCK(string PHIKJNHGPAA)
	{
		CurrentCostumeName = PHIKJNHGPAA;
	}

	private List<GameObject> LDNIBLDFKCJ()
	{
		List<GameObject> list = NHHMJFHFPLI();
		List<GameObject> list2 = JGNADDHAKPE();
		bool flag = CurrentMiscId != 0 && list != null && list.Count > 0;
		bool flag2 = !string.IsNullOrWhiteSpace(CurrentCostumeName) && list2 != null && list2.Count > 0;
		if (flag & flag2)
		{
			List<GameObject> list3 = new List<GameObject>(list.Count + list2.Count);
			foreach (GameObject item in list2)
			{
				list3.Add(item);
			}
			{
				foreach (GameObject item2 in list)
				{
					list3.Add(item2);
				}
				return list3;
			}
		}
		if (flag)
		{
			return list;
		}
		if (flag2)
		{
			return list2;
		}
		return LoadEffectEntityList;
	}

	private List<GameObject> JGNADDHAKPE()
	{
		if (string.IsNullOrWhiteSpace(CurrentCostumeName))
		{
			return LoadEffectEntityList;
		}
		List<GameObject> result = null;
		foreach (CostumeEffectObj loadEffectObj in LoadEffectObjList)
		{
			if (loadEffectObj.CostumeName.Equals(CurrentCostumeName))
			{
				result = loadEffectObj.EffectObj;
				break;
			}
		}
		return result;
	}

	private List<GameObject> NHHMJFHFPLI()
	{
		if (CurrentMiscId == 0)
		{
			return null;
		}
		foreach (MiscEffectObj miscEffectObj in MiscEffectObjList)
		{
			if (miscEffectObj.MiscId == CurrentMiscId)
			{
				return miscEffectObj.EffectObj;
			}
		}
		return null;
	}
}
