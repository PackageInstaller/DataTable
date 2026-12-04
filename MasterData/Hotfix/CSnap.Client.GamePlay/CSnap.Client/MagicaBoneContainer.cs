using System;
using CustomGamePlay;
using MagicaCloth;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class MagicaBoneContainer
{
	[Header("布料骨骼类型")]
	public EMagicaBoneType BoneType;

	[Header("启用布料的最低质量，目前没用")]
	public EMagicaBoneQuality MinimumQuality;

	public MagicaBoneCloth Cloth;

	public MagicaBoneContainer(MagicaBoneCloth cloth)
	{
		Cloth = cloth;
	}
}
