using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaResultSlotSetting : MonoBehaviour
{
	[Tooltip("停留动作")]
	public string Animation = "NormalIdle";

	[Tooltip("从motions.asset中替换该State的Motion的Clip名（为空则不替换）")]
	public string OverrideClipName = "";
}
