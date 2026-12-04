using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct PlayableAsset_BossTitle_Params
{
	public int BossNameLanguageID;

	public int BossDescLanguageID;

	[Header("几秒后出现skip")]
	public float TimeToShowSkip;
}
