using System;
using CriWare;
using CriWare.CriTimeline.Atom;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class CriwareAudioClip : CriAtomClip
{
	[SerializeField]
	public int audioID;

	[SerializeField]
	public bool followTimeScale;

	public override string AcbPath
	{
		get
		{
			if (CriAtom.GetCueSheet(cueSheet) == null)
			{
				LogGame.LogWarning($"[CriwareAudioClip] CueSheet 未加载，触发保底加载，请检查 Mixer 的资源持有登记。audioID={audioID}, cueSheet={cueSheet}, cueName={cueName}");
			}
			ManagerCenter.Audio.GetOrAddCueSheet(cueSheet, AudioSourceType.SfxSource);
			return base.AcbPath;
		}
	}

	public override string AwbPath => base.AwbPath;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
