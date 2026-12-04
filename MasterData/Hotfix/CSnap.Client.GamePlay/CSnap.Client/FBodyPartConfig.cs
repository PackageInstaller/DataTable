using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct FBodyPartConfig
{
	[Header("部位Name")]
	public string Name;

	[Header("希望刷上的Tag")]
	public string TagName;
}
