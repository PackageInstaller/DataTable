using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
[CreateAssetMenu(fileName = "AutoReloadConfig_Default.asset", menuName = "ProjectX/AutoReloadConfig")]
public class AutoReloadConfig : ScriptableObject
{
	public float time = 5f;
}
