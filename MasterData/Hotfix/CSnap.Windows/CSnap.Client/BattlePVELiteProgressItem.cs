using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class BattlePVELiteProgressItem : AUIItemView
{
	public GameObject imgProgress1;

	public GameObject imgProgress2;

	public void SetState(int offsetRound)
	{
		UIUtils.SetActive(imgProgress1, offsetRound < 0);
		UIUtils.SetActive(imgProgress2, offsetRound == 0);
	}
}
