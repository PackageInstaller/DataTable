using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Azur.Gameplay.SkipTip;

public class PlayableSkipTipUIOptions : UIModuleOptions
{
	public UnityAction OnConfirm;

	public UnityAction OnCancel;

	public List<string> skipTipTextList;

	public string skipTipMainText;

	public bool visible;

	public override void OnReset()
	{
		base.OnReset();
		OnConfirm = null;
		OnCancel = null;
		skipTipTextList = null;
		skipTipMainText = null;
		visible = true;
	}
}
