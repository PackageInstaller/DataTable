using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(menuName = "ScriptableObjects/PreloadSetting")]
public class PreloadSetting : ScriptableObject
{
	public PrefabPreloadItem[] prefabItems;
}
