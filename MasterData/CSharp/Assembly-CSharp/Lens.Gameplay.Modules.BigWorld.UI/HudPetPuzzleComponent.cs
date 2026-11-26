using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudPetPuzzleComponent : HudSubBaseComponent
{
	public GameObject guid;

	public LImage scan;

	public override void Reset2Cache()
	{
		base.Reset2Cache();
	}

	public void SetScan(bool isScan, string path)
	{
		if (isScan)
		{
			ShowScan(path);
		}
		else
		{
			HideScan();
		}
	}

	public void ShowCountdown(long endTime)
	{
	}

	public override void Refresh()
	{
		if (m_UserToken == null)
		{
			HideScan();
		}
		else if (!(m_UserToken is PuzzleToken puzzleToken))
		{
			HideScan();
		}
		else if (!puzzleToken.isScan)
		{
			HideScan();
		}
		else
		{
			ShowScan(puzzleToken.path);
		}
	}

	private void ShowScan(string path)
	{
		guid.SetActive(value: false);
		scan.gameObject.SetActive(value: true);
		scan.LoadSprite(path);
	}

	private void HideScan()
	{
		guid.SetActive(value: true);
		scan.gameObject.SetActive(value: false);
	}
}
