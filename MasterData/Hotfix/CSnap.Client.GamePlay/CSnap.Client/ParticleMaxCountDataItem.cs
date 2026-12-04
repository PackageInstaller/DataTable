using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct ParticleMaxCountDataItem
{
	public ParticleSystem particleSystem;

	public int maxCount;
}
