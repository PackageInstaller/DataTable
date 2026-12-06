using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[Serializable]
[DisplayName("定制镜头轨道")]
[TrackColor(1f, 20f / 255f, 147f / 255f)]
[TrackBindingType(typeof(CutsceneInstance))]
[MenuCategory("SLG演出系统")]
public class CameraTrack : TrackAsset
{
	public GameObject m_virtualCameraprefab;

	public int id;

	public int Priority = -1;

	public ELBEKOLBICK KLADHEIJKML()
	{
		return new ALBEGEGGPKM(m_virtualCameraprefab, id, Priority);
	}
}
