using System;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterEquipEnhantSortUIToggle
{
	public Action<CharacterEquipEnhantSortUIToggle> OnClickAction;

	public bool mbSel;

	public bool mbEnable;

	public int mIdx;

	public ButtonEx mBtn;

	public CommonUIStateController muiState;

	public void Create(GameObject p1)
	{
		mBtn = p1.GetComponent<ButtonEx>();
		muiState = p1.GetComponent<CommonUIStateController>();
		if (mBtn != null)
		{
			mBtn.onClick.AddListener(OnClick);
		}
	}

	public void SetState(bool p1, bool p2)
	{
		if (muiState == null)
		{
			return;
		}
		mbSel = false;
		mbEnable = false;
		if (p1)
		{
			mbEnable = true;
			if (p2)
			{
				muiState.SetToUIStateExtra("Selected");
				mbSel = true;
			}
			else
			{
				muiState.SetToUIStateExtra("Normal");
			}
		}
		else
		{
			muiState.SetToUIStateExtra("Gray");
		}
	}

	private void OnClick()
	{
		if (mbEnable && OnClickAction != null)
		{
			OnClickAction(this);
		}
	}
}
