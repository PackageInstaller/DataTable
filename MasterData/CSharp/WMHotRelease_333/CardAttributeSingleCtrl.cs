using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardAttributeSingleCtrl : HotBehaviour
{
	public RawImage RoleImage;

	public Text NumberBasic;

	public Text NumberNormal;

	public Image EliteIcon;

	public Image StarLevelIcon;

	public List<GameObject> StarList;

	public Text HPValue;

	public Text CalcValue;

	public Text LuckyValue;

	public Text CostValue;

	public Text ArmorValue;

	public Text DefenseValue;

	public Text MotorValue;

	public Text IgnoreValue;

	public RawImage WeaponImage;

	public Text ForceValue;

	public Text HitValue;

	public Text DestroyValue;

	public Text CritValue;

	public Text LevelValue;

	public Text LevelValue2;

	public Text ExpValue;

	public Slider ExpSlider;

	public Image ExpCircle;

	public Image ActiveSkillIcon;

	public Image PassiveSkillIcon;

	public GameObject Content;

	public GameObject ContentDetail;

	public InputField TestSkill;

	private CardBaseModel _model;

	public static void Show(CardBaseModel model)
	{
		CardAttributeSingleCtrl cardAttributeSingleCtrl = LogicUtils.AddChild<CardAttributeSingleCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Card/CardAttributeSingle", -1, string.Empty);
	}
}
