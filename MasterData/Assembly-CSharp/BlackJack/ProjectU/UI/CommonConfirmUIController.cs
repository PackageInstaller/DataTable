using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CommonConfirmUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn1;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_closeBtn2;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	public event Action EventOnConfirm;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (null != m_closeBtn)
		{
			m_closeBtn.OnClick.AddListener(OnCloseBtnClick);
		}
		if (null != m_closeBtn1)
		{
			m_closeBtn1.OnClick.AddListener(OnCloseBtnClick);
		}
		if (null != m_closeBtn2)
		{
			m_closeBtn2.OnClick.AddListener(OnCloseBtnClick);
		}
		if (null != m_confirmBtn)
		{
			m_confirmBtn.onClick.AddListener(OnConfirmBtnClick);
		}
	}

	private void OnCloseBtnClick()
	{
		ShowOrCloseEffect(p1: false);
	}

	private void OnConfirmBtnClick()
	{
		OnCloseBtnClick();
		if (EventOnConfirm != null)
		{
			EventOnConfirm();
		}
	}

	public static CommonConfirmUIController CreateCtrl(Transform p1, string p2 = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengshenDialogUIPrefab.prefab")
	{
		return GameObjectUtility.AddControllerToGameObject<CommonConfirmUIController>(GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>(p2), p1));
	}

	public void ShowOrCloseEffect(bool p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close");
	}
}
