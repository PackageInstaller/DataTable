using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardEliteCompletePanelCtrl : WMBaseDialog
{
	public RawImage EliteLevelRawImg;

	public RectTransform RolePaintingRectrans;

	public RawImage RoleImage;

	public RawImage RoleShadowImage;

	public List<Text> ImprovesDesc;

	public Text HpTxt;

	public Text HpNewTxt;

	public GameObject HpUpArrow;

	public Text ArmorTxt;

	public Text ArmorNewTxt;

	public GameObject ArmorUpArrow;

	public Text WeaponForceTxt;

	public Text WeaponForceNewTxt;

	public GameObject WeaponForceUpArrow;

	public Text DefenseTxt;

	public Text DefenseNewTxt;

	public GameObject DefenseUpArrow;

	public Text MotorTxt;

	public Text MotorNewTxt;

	public GameObject MotorUpArrow;

	public Text DestroyTxt;

	public Text DestroyNewTxt;

	public GameObject DestroyUpArrow;

	public Text FireCtrlTxt;

	public Text FireCtrlNewTxt;

	public GameObject FireCtrlUpArrow;

	private CardBaseModel _model;

	public static CardEliteCompletePanelCtrl GetPanel()
	{
		return LogicUtils.AddChild<CardEliteCompletePanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardElite/CardEliteCompletePanel", -1, string.Empty);
	}

	public void Show(CardBaseModel model)
	{
		_model = model;
		RefreshModel(_model);
	}

	public void RefreshModel(CardBaseModel model)
	{
		_model = model;
		WMResourcesHelper.LoadTextureToRawImage(EliteLevelRawImg, "Textures/CardLevelUp/ui-bd-qhejq-qhtb" + _model.Elite + ".png", (Texture tex) =>
		{
			EliteLevelRawImg.SetNativeSize();
		});
		ShowEliteAttributes(CalcOldVal(), CalcNewVal());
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

	private int CalcOldVal()
	{
		CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(_model.CardId, _model.Elite - 1, 1, initNew: true);
		string key = cardByCardId.Stars + "_" + cardByCardId.Elite;
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(key, LogicCache.DicCardExpConfig);
		int num = int.Parse(listByKey.get_Item(listByKey.Count - 1).get_Item("level"));
		HpTxt.text = CardFormulaManager.Calc_Hp(cardByCardId.EliteStaticInfo, num, 0, 0).ToString();
		ArmorTxt.text = CardFormulaManager.Calc_Armor(cardByCardId.EliteStaticInfo, num, 0, 0).ToString();
		WeaponForceTxt.text = CardFormulaManager.Calc_MainWeaponForce(cardByCardId.EliteStaticInfo, num, 0, 0).ToString();
		DefenseTxt.text = CardFormulaManager.Calc_Defense(cardByCardId.EliteStaticInfo, num, 0, 0).ToString();
		MotorTxt.text = CardFormulaManager.Calc_MotorValue(cardByCardId.EliteStaticInfo, num, 0, 0).ToString();
		DestroyTxt.text = CardFormulaManager.Calc_Destroy(cardByCardId.EliteStaticInfo, num, 0).ToString();
		FireCtrlTxt.text = CardFormulaManager.Calc_FireCtrl(cardByCardId.EliteStaticInfo, num, 0, 0).ToString();
		return num;
	}

	private int CalcNewVal()
	{
		CardEliteStaticInfo eliteStaticInfo = _model.EliteStaticInfo;
		string key = _model.Stars + "_" + _model.Elite;
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(key, LogicCache.DicCardExpConfig);
		int num = int.Parse(listByKey.get_Item(listByKey.Count - 1).get_Item("level"));
		bool flag = false;
		HpNewTxt.text = CardFormulaManager.Calc_Hp(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(HpNewTxt.text) > int.Parse(HpTxt.text);
		HpUpArrow.SetActive(flag);
		HpNewTxt.gameObject.SetActive(flag);
		ArmorNewTxt.text = CardFormulaManager.Calc_Armor(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(ArmorNewTxt.text) > int.Parse(ArmorTxt.text);
		ArmorUpArrow.SetActive(flag);
		ArmorNewTxt.gameObject.SetActive(flag);
		WeaponForceNewTxt.text = CardFormulaManager.Calc_MainWeaponForce(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(WeaponForceNewTxt.text) > int.Parse(WeaponForceTxt.text);
		WeaponForceUpArrow.SetActive(flag);
		WeaponForceNewTxt.gameObject.SetActive(flag);
		DefenseNewTxt.text = CardFormulaManager.Calc_Defense(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(DefenseNewTxt.text) > int.Parse(DefenseTxt.text);
		DefenseUpArrow.SetActive(flag);
		DefenseNewTxt.gameObject.SetActive(flag);
		MotorNewTxt.text = CardFormulaManager.Calc_MotorValue(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(MotorNewTxt.text) > int.Parse(MotorTxt.text);
		MotorUpArrow.SetActive(flag);
		MotorNewTxt.gameObject.SetActive(flag);
		DestroyNewTxt.text = CardFormulaManager.Calc_Destroy(eliteStaticInfo, num, 0).ToString();
		flag = int.Parse(DestroyNewTxt.text) > int.Parse(DestroyTxt.text);
		DestroyUpArrow.SetActive(flag);
		DestroyNewTxt.gameObject.SetActive(flag);
		FireCtrlNewTxt.text = CardFormulaManager.Calc_FireCtrl(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(FireCtrlNewTxt.text) > int.Parse(FireCtrlTxt.text);
		FireCtrlUpArrow.SetActive(flag);
		FireCtrlNewTxt.gameObject.SetActive(flag);
		return num;
	}

	private void ShowEliteAttributes(int oldMaxLevel, int newMaxLevel)
	{
		ImprovesDesc.get_Item(0).text = string.Format(HotBehaviour.LANG("1828"), oldMaxLevel, newMaxLevel);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardEliteConfig.get_Item(_model.CardId).get_Item(_model.Elite);
		string[] array = readOnlyDictionary.get_Item("extr_desc").Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			ImprovesDesc.get_Item(i + 1).text = array[i];
			ImprovesDesc.get_Item(i + 1).gameObject.SetActive(value: true);
		}
		for (int j = array.Length + 1; j < ImprovesDesc.Count; j++)
		{
			ImprovesDesc.get_Item(j).gameObject.SetActive(value: false);
		}
	}
}
