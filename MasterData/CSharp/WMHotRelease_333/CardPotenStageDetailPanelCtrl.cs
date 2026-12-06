using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardPotenStageDetailPanelCtrl : WMBaseDialog
{
	public RawImage Bg;

	public Image SpecStageImg;

	public Text SpecStageText;

	public GameObject SpecialityUp;

	public GameObject AttritubeUp;

	public Transform SpecContentView;

	public GameObject SpecNameAndLevel;

	public GameObject SpecDesc;

	public GameObject AttributeTypeObj;

	public GameObject LeftArrow;

	public GameObject RightArrow;

	private Dictionary<AttributeType, string> _attrImgNameDic = new Dictionary<AttributeType, string>
	{
		{
			AttributeType.Hp,
			"ui-rwzl-sxtb2"
		},
		{
			AttributeType.Armor,
			"ui-rwzl-sxtb3"
		},
		{
			AttributeType.WeaponForce,
			"ui-rwzl-sxtb4"
		},
		{
			AttributeType.Defense,
			"ui-rwzl-sxtb5"
		},
		{
			AttributeType.MotorValue,
			"ui-rwzl-sxtb6"
		}
	};

	private List<IReadOnlyDictionary<string, string>> _config;

	private int _curPotenLv;

	private int _maxPotenLv = 5;

	private int _minPotenLv = 1;

	private CardBaseModel _cardModel;

	public static CardPotenStageDetailPanelCtrl GetPanel()
	{
		return LogicUtils.AddChild<CardPotenStageDetailPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardPotential/CardPotenStageDetailPanel", -1, string.Empty);
	}

	public void Show(CardBaseModel model, int curPotenLv)
	{
		EffectUtils.ShowBlurEffect(gameObject, Bg);
		_cardModel = model;
		_config = LogicCache.DicCardPotenConfig.get_Item(model.CardId.ToString());
		_curPotenLv = curPotenLv;
		RefreshModel(model, curPotenLv);
	}

	public void RefreshModel(CardBaseModel model, int curPotenLv)
	{
		Common.ClearChilds(SpecContentView);
		Common.ClearChilds(AttritubeUp.transform);
		SpecContentView.parent.GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;
		WMResourcesHelper.LoadSpriteToImage(SpecStageImg, "CardPoten", "ui-rwzl-qn-qnjb" + curPotenLv);
		SpecStageImg.SetNativeSize();
		SpecStageText.text = string.Format(HotBehaviour.LANG("1638"), curPotenLv);
		IReadOnlyDictionary<string, string> readOnlyDictionary = _config.get_Item(curPotenLv);
		string text = readOnlyDictionary.get_Item("attributeBonusType");
		bool flag = string.IsNullOrEmpty(text);
		SpecialityUp.SetActive(value: false);
		AttritubeUp.SetActive(value: false);
		if (flag)
		{
			SpecialityUp.SetActive(value: true);
			AttritubeUp.SetActive(value: false);
			List<string> tacticsSkillId = model.TacticsSkillId;
			List<string> list = new List<string>(LogicCache.DicCardSkillConfig.get_Item(model.CardId.ToString()).get_Item("speciality_skill").Split(';'));
			string[] array = LogicCache.DicSpecialitySkillLvUpConfig.get_Item(curPotenLv).get_Item("now_tactics_lv").Split(';');
			for (int i = 0; i < list.Count; i++)
			{
				string item = list.get_Item(i);
				bool flag2 = !tacticsSkillId.Contains(item);
				int num = int.Parse(array[i]);
				string arg = LogicCache.DicSpecSkillLockConfig.get_Item(model.Stars + "_" + (i + 1)).get_Item(0).get_Item("elite");
				SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, int.Parse(list.get_Item(i)), num);
				Transform transform = Object.Instantiate(SpecNameAndLevel).transform;
				transform.SetParent(SpecContentView);
				transform.localScale = Vector3.one;
				transform.localPosition = Vector3.zero;
				transform.localEulerAngles = Vector3.zero;
				transform.Find("Name").GetComponent<Text>().text = ((!flag2) ? skillInfo.skBase.Name : string.Format(HotBehaviour.LANG("1706"), skillInfo.skBase.Name, arg));
				transform.Find("Level").GetComponent<Text>().text = string.Format(HotBehaviour.LANG("1639"), num + 1);
				transform.gameObject.SetActive(value: true);
				Text component = Object.Instantiate(SpecDesc).GetComponent<Text>();
				component.transform.SetParent(SpecContentView);
				component.transform.localScale = Vector3.one;
				component.transform.localPosition = Vector3.zero;
				component.transform.localEulerAngles = Vector3.zero;
				component.gameObject.SetActive(value: true);
				component.text = skillInfo.skBase.Desc;
				component.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, component.preferredHeight);
			}
		}
		else
		{
			SpecialityUp.SetActive(value: false);
			AttritubeUp.SetActive(value: true);
			string[] array2 = text.Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				GameObject gameObject = Object.Instantiate(AttributeTypeObj).gameObject;
				gameObject.transform.SetParent(AttritubeUp.transform);
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localEulerAngles = Vector3.zero;
				gameObject.gameObject.SetActive(value: true);
				string[] array3 = array2[j].Split(',');
				int key = int.Parse(array3[0]);
				int num2 = int.Parse(array3[1]);
				if (_attrImgNameDic.ContainsKey((AttributeType)key))
				{
					Image component2 = gameObject.FindChild("Icon").GetComponent<Image>();
					WMResourcesHelper.LoadSpriteToImage(component2, "CardAttribute", _attrImgNameDic.get_Item((AttributeType)key));
				}
				gameObject.FindChild("Title").GetComponent<Text>().text = string.Format(HotBehaviour.LANG("2217"), LogicCache.DicAttributeInfoById.get_Item(key).get_Item("name"), $"<color=#dc4e07>{num2}%</color>");
			}
		}
		CheckArrow();
	}

	public void OnClickLeft()
	{
		if (_curPotenLv > _minPotenLv)
		{
			_curPotenLv--;
			RefreshModel(_cardModel, _curPotenLv);
		}
	}

	public void OnClickRight()
	{
		if (_curPotenLv < _maxPotenLv)
		{
			_curPotenLv++;
			RefreshModel(_cardModel, _curPotenLv);
		}
	}

	public void CheckArrow()
	{
		LeftArrow.SetActive(_curPotenLv > _minPotenLv);
		RightArrow.SetActive(_curPotenLv < _maxPotenLv);
	}
}
