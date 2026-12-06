using UnityEngine;

[CreateAssetMenu(menuName = "VR/Game Version")]
public class GameVersion : ScriptableObject
{
	public int build;

	public int httpProtoVer;

	public int bProtoVer;

	public EnvInfo[] envInfos;
}
