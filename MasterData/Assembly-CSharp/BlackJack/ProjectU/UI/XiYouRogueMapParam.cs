using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueMapParam : MonoBehaviour
{
	public int RandomSeed = 4;

	public float WayPointGroupLengthRatio = 1f;

	public float LineCtrlPointPosXRandomRatio = 1.5f;

	public float LineCtrlPointPosYMaxRandomRatio = 0.7f;

	public float LineCtrlPointPosYMinRandomRatio = 0.3f;

	public int LineAccuracy = 20;

	public int LineWidth = 60;

	public bool ShowPreLine = true;

	public bool ShowDynamicLine = true;
}
