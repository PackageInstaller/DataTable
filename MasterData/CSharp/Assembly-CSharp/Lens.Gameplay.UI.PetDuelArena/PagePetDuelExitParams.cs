using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.PetDuelArena;

public class PagePetDuelExitParams : UIOptions
{
	public string txtTitle;

	public string txtConfirm;

	public string txtCancel;

	public string txtContent;

	public Action confirmCallback;

	public Action cancelCallback;

	public Action closeCallbackTemp;

	public Action pageClosedCallback;

	public int duelId;

	public int leftTime;

	public bool isFull;

	public override void OnReset()
	{
		base.OnReset();
		txtTitle = null;
		txtConfirm = null;
		txtCancel = null;
		txtContent = null;
		confirmCallback = null;
		cancelCallback = null;
		closeCallbackTemp = null;
		pageClosedCallback = null;
		duelId = 0;
		leftTime = 0;
		isFull = false;
	}
}
