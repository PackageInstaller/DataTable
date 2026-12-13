using System.Collections.Generic;
using UnityEngine;

public class AOTGenericReferences : MonoBehaviour
{
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"Assembly-CSharp-firstpass.dll", "Cinemachine.dll", "DOTween.dll", "Newtonsoft.Json.dll", "ProBuilderCore-Unity5.dll", "Sirenix.Utilities.dll", "System.Core.dll", "System.dll", "Unity.Postprocessing.Runtime.dll", "Unity.Timeline.dll",
		"UnityEngine.AssetBundleModule.dll", "UnityEngine.CoreModule.dll", "UnityEngine.JSONSerializeModule.dll", "UnityEngine.UI.dll", "mscorlib.dll", "spine-unity.dll"
	};

	public void RefMethods()
	{
	}
}
