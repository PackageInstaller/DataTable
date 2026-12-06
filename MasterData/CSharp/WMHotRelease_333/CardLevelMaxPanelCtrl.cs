using System;
using UnityEngine;
using UnityEngine.UI;

public class CardLevelMaxPanelCtrl : WMBaseDialog
{
	public Text LevelTxt;

	public Text EliteTipsTxt;

	public RectTransform RolePaintingRectrans;

	public RawImage RoleImage;

	public RawImage RoleShadowImage;

	public GameObject btnSkinPosModify;

	public Text HpTxt;

	public Text ArmorTxt;

	public Text WeaponForceTxt;

	public Text DefenseTxt;

	public Text MotorTxt;

	public Text DestroyTxt;

	public Text FireCtrlTxt;

	private CardBaseModel _model;

	private CallBackVoid _onClickEliteCb;

	public static CardLevelMaxPanelCtrl GetPanel()
	{
		return LogicUtils.AddChild<CardLevelMaxPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardLevelUp/CardLevelMaxPanel", -1, string.Empty);
	}

	public void Show(CardBaseModel model, CallBackVoid onClickEliteCb)
	{
		_model = model;
		_onClickEliteCb = onClickEliteCb;
		RefreshModel(_model);
		GameAudioManger.Inst.PlayAudioByName("g_ui_Role_LevelUpMax_Play");
		if (TestSettingBase.isOpen)
		{
			btnSkinPosModify.SetActive(value: true);
		}
	}

	public void RefreshModel(CardBaseModel model)
	{
		_model = model;
		LevelTxt.text = _model.Level.ToString();
		EliteTipsTxt.text = string.Format(HotBehaviour.LANG("1826"), _model.Level, _model.Level);
		ShowCurVal();
		SkinInfo skinInfo = _model.SkinInfo;
		Vector2 vector = new Vector2(skinInfo.PaintingPosXlQh.x, skinInfo.PaintingPosXlQh.y);
		RolePaintingRectrans.localPosition = vector;
		RolePaintingRectrans.localScale = skinInfo.PaintingScaleXlQh;
		WMResourcesHelper.LoadTextureToRawImage(RoleImage, RawImageLoader.CardPaint + "/" + _model.CardId + "/" + skinInfo.PaintingNormal + ".png", (Texture tex) =>
		{
			RoleImage.SetNativeSize();
		});
		WMResourcesHelper.LoadTextureToRawImage(RoleShadowImage, RawImageLoader.CardPaint + "/" + _model.CardId + "/" + skinInfo.PaintingNormal + ".png", (Texture tex) =>
		{
			RoleShadowImage.SetNativeSize();
		});
	}

	private void ShowCurVal()
	{
		HpTxt.text = CardFormulaManager.Calc_Hp(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		ArmorTxt.text = CardFormulaManager.Calc_Armor(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		WeaponForceTxt.text = CardFormulaManager.Calc_MainWeaponForce(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		DefenseTxt.text = CardFormulaManager.Calc_Defense(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		MotorTxt.text = CardFormulaManager.Calc_MotorValue(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		DestroyTxt.text = CardFormulaManager.Calc_Destroy(_model.EliteStaticInfo, _model.Level, 0).ToString();
		FireCtrlTxt.text = CardFormulaManager.Calc_FireCtrl(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
	}

	public void OnClickElite()
	{
		if (_onClickEliteCb != null)
		{
			_onClickEliteCb();
		}
		HideDialog();
	}

	public void OnClickModifyPos()
	{
		string key = TestSettingBase.GetKey(_model.CardId, _model.SkinId);
		string posKeyStr = "painting_pos_xlqh";
		string scaleKeyStr = "painting_scale_xlqh";
		if (GameCtrl.IsTestModel())
		{
			TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
			testSettingBase.Show(transform, RolePaintingRectrans, RolePaintingRectrans, key, posKeyStr, scaleKeyStr);
		}
	}
}
