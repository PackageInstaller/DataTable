using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonGetInputTextUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn1;

	[AutoBind("./Detail/ButtonGroup/ImportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	public event Action<string> EventOnConfirm;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.OnClick.AddListener(OnCloseBtnClick);
		m_closeBtn1.OnClick.AddListener(OnCloseBtnClick);
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClick);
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
			EventOnConfirm(m_inputField.text);
		}
	}

	public static CommonGetInputTextUIController CreateCtrl(Transform p1, string p2 = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SoulStoneImportUIPrefab.prefab")
	{
		return GameObjectUtility.AddControllerToGameObject<CommonGetInputTextUIController>(GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>(p2), p1));
	}

	public void ShowOrCloseEffect(bool p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close");
	}
}
