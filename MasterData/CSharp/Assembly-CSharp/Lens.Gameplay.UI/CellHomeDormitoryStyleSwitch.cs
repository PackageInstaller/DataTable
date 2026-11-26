using System;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellHomeDormitoryStyleSwitch : UIModule
{
	public struct RefreshViewParams
	{
		public string imgPath;

		public bool isSpecial;

		public Color nameTextColor;

		public Color nameDecoTextColor;

		public Color nameStarColor;

		public string frameImgPath;

		public bool isSelect;

		public bool isCurUse;

		public bool isUnlock;

		public bool isShowSwitchBtn;

		public bool isShowJumpBtn;

		public string name;
	}

	public struct RefreshSpecialViewParams
	{
		public bool isSpecial;

		public Color nameTextColor;

		public Color nameDecoTextColor;

		public Color nameStarColor;
	}

	public LImage img { get; private set; }

	public LImage frameImg { get; private set; }

	public RectTransform specialRectTrans { get; private set; }

	public RectTransform useRectTrans { get; private set; }

	public RectTransform unlockRectTrans { get; private set; }

	public LTextMeshProUGUI nameText { get; private set; }

	public LTextMeshProUGUI nameDecoText { get; private set; }

	public LImage nameLeftStarImg { get; private set; }

	public LImage nameRightStarImg { get; private set; }

	public LImage selectImg { get; private set; }

	public LImage selectDecoImg { get; private set; }

	public LButton selectBtn { get; private set; }

	public LButton jumpBtn { get; private set; }

	public LButton switchBtn { get; private set; }

	public LButton cellBtn { get; private set; }

	public override void Created()
	{
		InitBind();
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		DisposeRefresh();
		DisposeBind();
	}

	private void InitBind()
	{
		img = bind.GetComponent<LImage>("img");
		frameImg = bind.GetComponent<LImage>("frameImg");
		specialRectTrans = bind.GetComponent<RectTransform>("specialRectTrans");
		useRectTrans = bind.GetComponent<RectTransform>("useRectTrans");
		unlockRectTrans = bind.GetComponent<RectTransform>("unlockRectTrans");
		nameText = bind.GetComponent<LTextMeshProUGUI>("nameText");
		nameDecoText = bind.GetComponent<LTextMeshProUGUI>("nameDecoText");
		nameLeftStarImg = bind.GetComponent<LImage>("nameLeftStarImg");
		nameRightStarImg = bind.GetComponent<LImage>("nameRightStarImg");
		selectImg = bind.GetComponent<LImage>("selectImg");
		selectDecoImg = bind.GetComponent<LImage>("selectDecoImg");
		selectBtn = bind.GetComponent<LButton>("selectBtn");
		jumpBtn = bind.GetComponent<LButton>("jumpBtn");
		switchBtn = bind.GetComponent<LButton>("switchBtn");
		cellBtn = bind.GetComponent<LButton>("cellHomeDormitoryStyleSwitch");
	}

	private void DisposeBind()
	{
		img = null;
		frameImg = null;
		specialRectTrans = null;
		useRectTrans = null;
		unlockRectTrans = null;
		nameText = null;
		nameDecoText = null;
		nameLeftStarImg = null;
		nameRightStarImg = null;
		selectImg = null;
		selectDecoImg = null;
		selectBtn = null;
		jumpBtn = null;
		switchBtn = null;
		cellBtn = null;
	}

	public void RefreshView(RefreshViewParams refreshViewParams)
	{
		RefreshImg(refreshViewParams.imgPath);
		RefreshSpecialView(new RefreshSpecialViewParams
		{
			isSpecial = refreshViewParams.isSpecial,
			nameTextColor = refreshViewParams.nameTextColor,
			nameDecoTextColor = refreshViewParams.nameDecoTextColor,
			nameStarColor = refreshViewParams.nameStarColor
		});
		RefreshFrameImg(refreshViewParams.frameImgPath);
		RefreshSelect(refreshViewParams.isSelect);
		RefreshUseRectTrans(refreshViewParams.isCurUse);
		RefreshUnlockTrans(refreshViewParams.isUnlock);
		RefreshSwitchBtn(refreshViewParams.isShowSwitchBtn);
		RefreshJumpBtn(refreshViewParams.isShowJumpBtn);
		RefreshName(refreshViewParams.name);
	}

	public void RefreshImg(string imgPath)
	{
		img.LoadSprite(imgPath, isAtlas: false);
	}

	public void RefreshSpecialView(RefreshSpecialViewParams refreshSpecialViewParams)
	{
		specialRectTrans.gameObject.TrySetActive(refreshSpecialViewParams.isSpecial);
		nameText.color = refreshSpecialViewParams.nameTextColor;
		nameDecoText.color = refreshSpecialViewParams.nameDecoTextColor;
		nameLeftStarImg.color = refreshSpecialViewParams.nameStarColor;
		nameRightStarImg.color = refreshSpecialViewParams.nameStarColor;
	}

	public void RefreshFrameImg(string frameImgPath)
	{
		frameImg.LoadSprite(frameImgPath, isAtlas: false);
	}

	public void RefreshSelect(bool isSelect)
	{
		selectImg.gameObject.TrySetActive(isSelect);
		selectDecoImg.gameObject.TrySetActive(isSelect);
		UIInputActionBinding component = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		if ((bool)component)
		{
			component.enabled = isSelect;
		}
	}

	public void RefreshUseRectTrans(bool isCurUse)
	{
		useRectTrans.gameObject.TrySetActive(isCurUse);
	}

	public void RefreshUnlockTrans(bool isUnlock)
	{
		unlockRectTrans.gameObject.TrySetActive(!isUnlock);
	}

	public void RefreshSwitchBtn(bool isShowSwitchBtn)
	{
		switchBtn.gameObject.TrySetActive(isShowSwitchBtn);
	}

	public void RefreshJumpBtn(bool isShowJumpBtn)
	{
		jumpBtn.gameObject.TrySetActive(isShowJumpBtn);
	}

	public void RefreshName(string name)
	{
		nameText.text = name;
	}

	public void RefreshSelectBtnCallback(Action action)
	{
		selectBtn.onClick.RemoveAllListeners();
		selectBtn.onClick.AddListener(() =>
		{
			action?.Invoke();
		});
	}

	public void RefreshJumpBtnCallback(Action action)
	{
		jumpBtn.onClick.RemoveAllListeners();
		jumpBtn.onClick.AddListener(() =>
		{
			action?.Invoke();
		});
	}

	public void RefreshSwitchBtnCallback(Action action)
	{
		switchBtn.onClick.RemoveAllListeners();
		switchBtn.onClick.AddListener(() =>
		{
			action?.Invoke();
		});
	}

	public void PerformClick()
	{
		PerformSelect();
		selectBtn?.PerformClick();
	}

	public void PerformSelect()
	{
		if (InputManager.IsEnableGamePad)
		{
			cellBtn.OnPointerEnter(null);
		}
	}

	public void PerformDeselect()
	{
		if (InputManager.IsEnableGamePad)
		{
			cellBtn.OnPointerExit(null);
		}
	}

	private void DisposeRefresh()
	{
		selectBtn.onClick.RemoveAllListeners();
		jumpBtn.onClick.RemoveAllListeners();
	}
}
