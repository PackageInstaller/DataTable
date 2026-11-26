using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class moduleCommonTeamEditParams : UIOptions
{
	public ETeamEditMode editMode;

	public ulong initGuid;

	public Action<ulong> clickSelectHero;

	public Action<ulong> clickSelectPet;

	public Func<ulong, int> getTeamIndexByGuid;

	public Func<bool> checkInfoJump;

	public Action closeAction;

	public Action<GameObject, ulong> dragEndFunc;

	public Action<GameObject, ulong> dragStartFunc;

	public Action<GameObject, ulong> dragMoveFunc;

	public bool HideDetailBtn;

	public override void OnReset()
	{
		base.OnReset();
		editMode = ETeamEditMode.None;
		initGuid = 0uL;
		closeAction = null;
		dragEndFunc = null;
		dragStartFunc = null;
		dragMoveFunc = null;
		clickSelectHero = null;
		clickSelectPet = null;
	}
}
