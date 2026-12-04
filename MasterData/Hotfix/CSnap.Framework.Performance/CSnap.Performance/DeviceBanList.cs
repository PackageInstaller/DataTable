using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Performance;

[CreateAssetMenu(fileName = "DeviceBanList", menuName = "ScriptableObjects/DeviceBanList", order = 101)]
public class DeviceBanList : ScriptableObject
{
	public float passingSOCScore = -1f;

	public List<string> socBanList;

	public int minMemorySize_android = 2048;

	public int minMemorySize_ios = 3072;

	public string FireControlFaceBookURL = "https://www.facebook.com/GirlsFrontlineFireControl/";
}
