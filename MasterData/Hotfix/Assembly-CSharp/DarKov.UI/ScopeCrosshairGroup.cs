using UnityEngine;
using UnityEngine.UI;

namespace DarKov.UI;

public class ScopeCrosshairGroup : CrosshairGroup
{
	public Image x4Center;

	public Image x8Center;

	public override void BCFDGEGLHOO(Crosshair.JEMHMOLIMMD PAPJDGEPNMB, Sprite IFECOKPIPNB)
	{
		x4Center?.gameObject.SetActive(PAPJDGEPNMB == Crosshair.JEMHMOLIMMD.X4);
		x8Center?.gameObject.SetActive(PAPJDGEPNMB == Crosshair.JEMHMOLIMMD.X8);
	}
}
