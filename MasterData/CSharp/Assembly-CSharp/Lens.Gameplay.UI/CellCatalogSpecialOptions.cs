using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellCatalogSpecialOptions : UIOptions
{
	public int id;

	public bool activeLock;

	public bool activeLine;

	public bool activeIndex;

	public string indexText;

	public Action<int> clickCallback;

	public override void OnReset()
	{
		base.OnReset();
		id = 0;
		activeLock = false;
		activeLine = false;
		activeIndex = false;
		indexText = null;
		clickCallback = null;
	}

	public CellCatalogSpecialOptions Init(int id = 0, bool activeLock = false, bool activeLine = false, bool activeIndex = true, string indexText = "", Action<int> clickCallback = null)
	{
		this.id = id;
		this.activeLock = activeLock;
		this.activeLine = activeLine;
		this.activeIndex = activeIndex;
		this.indexText = indexText;
		this.clickCallback = clickCallback;
		return this;
	}
}
