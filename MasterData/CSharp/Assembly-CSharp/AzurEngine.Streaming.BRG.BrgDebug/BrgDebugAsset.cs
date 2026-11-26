using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.Streaming.BRG.BrgDebug;

[CreateAssetMenu(fileName = "BrgDebugAsset", menuName = "Brg/BrgDebugAsset")]
public class BrgDebugAsset : ScriptableObject
{
	[SerializeField]
	public List<Material> materials = new List<Material>();

	public string[] matNames;

	public void OnEnable()
	{
		matNames = materials.ConvertAll((Material x) => (!x) ? "无" : x.name).ToArray();
	}
}
