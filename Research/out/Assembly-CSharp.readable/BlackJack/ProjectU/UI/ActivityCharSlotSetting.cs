using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

[DisallowMultipleComponent]
public class ActivityCharSlotSetting : MonoBehaviour
{
	[Tooltip("插槽类型")]
	public ActivityEntryPosType SlotType;

	[Tooltip("插槽参数")]
	public int P1;

	public ConfigDataActivitySceneEntryCharInfo ConfCharInfo;

	public void Init(ConfigDataActivitySceneEntryCharInfo p1)
	{
		ConfCharInfo = p1;
	}
}
