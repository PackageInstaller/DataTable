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

	public void Create(GameObject _1)
	{
		mBtn = _1.GetComponent<ButtonEx>();
		muiState = _1.GetComponent<CommonUIStateController>();
		if (mBtn != null)
		{
			mBtn.onClick.AddListener(OnClick);
		}
	}

	public void SetState(bool _1, bool _1)
	{
		if (muiState == null)
		{
			return;
		}
		mbSel = false;
		mbEnable = false;
		if (_1)
		{
			mbEnable = true;
			if (_1)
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
