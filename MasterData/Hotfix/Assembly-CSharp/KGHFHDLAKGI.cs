using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class KGHFHDLAKGI
{
	public readonly PlayableAsset MLCGMDINDOK;

	private readonly List<AnimationPlayableAsset> CMNNOFMCCLM = new List<AnimationPlayableAsset>();

	private readonly List<AnimationClip> NOODGEIKGEM = new List<AnimationClip>();

	public bool DPINEBNONJO => NOODGEIKGEM.Count == 0;

	public bool MAILKJNHCIJ => CMNNOFMCCLM.Count == 0;

	public void HBADCEFODGB(AnimationPlayableAsset PDPDNNHGBML, AnimationClip OGJBIGNIFEL)
	{
		CMNNOFMCCLM.Add(PDPDNNHGBML);
		NOODGEIKGEM.Add(OGJBIGNIFEL);
	}

	public void LBCDGHGLDAP()
	{
		foreach (AnimationPlayableAsset item in CMNNOFMCCLM)
		{
			item.clip = null;
		}
		CMNNOFMCCLM.Clear();
	}

	public KGHFHDLAKGI(PlayableAsset FMDMOPMBGMK)
	{
		MLCGMDINDOK = FMDMOPMBGMK;
	}

	public void DEAGFOOGAHP()
	{
		foreach (AnimationClip item in NOODGEIKGEM)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
		}
		NOODGEIKGEM.Clear();
	}
}
