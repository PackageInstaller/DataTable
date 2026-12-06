using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleSelectEnemyTipCtrl : HotBehaviour
{
	public Transform up;

	public Transform down;

	public RawImage Head;

	public Slider HPBar;

	public Slider ArmorBar;

	public Slider RealHPBar;

	public Slider RealArmorBar;

	public Image ArmyType;

	public Text Name;

	public Text LevelTxt;

	public Text HpValue;

	public Text ArmorValue;

	public Text WeaponForce;

	public Text Defense;

	public GameObject DeadTag;

	public GameObject CannotAttackBackTag;

	public GameObject TriggerFirstStrikeTag;

	public GameObject CounterAttackTag;

	public Image EliteLv;

	public Transform DeadSign;

	private CanvasGroup _realHPCanvasGroup;

	private CanvasGroup _realArmorCanvasGroup;

	private CanvasGroup _hPCanvasGroup;

	private CanvasGroup _armorCanvasGroup;

	private Sequence _realHPSq;

	private Sequence _realArmorSq;

	private const int _counterAttackStatusId = 29;

	private bool _hasLoadCannotAttackBackTag;

	private bool _hasLoadCounterAttackTag;

	public static BattleSelectEnemyTipCtrl GetBattleAttackTip(GameObject parent, UnitForces type)
	{
		return LogicUtils.AddGameObjectChild(path: (!UnitForcesManager.Inst.IsPlayerFriend(type)) ? "ScenePrefabs/Battle/BattleUI/UnitSelectTargetInfoEnemy" : "ScenePrefabs/Battle/BattleUI/UnitSelectTargetInfo", parent: parent.transform, siblingIndex: -1, goName: string.Empty).GetHotComponent<BattleSelectEnemyTipCtrl>().InitOnLoad(type);
	}

	private void OnDisable()
	{
		if (_realHPSq != null)
		{
			_realHPSq.Kill();
			_realHPSq = null;
			_realHPCanvasGroup.alpha = 1f;
			_hPCanvasGroup.alpha = 1f;
		}
		if (_realArmorSq != null)
		{
			_realArmorSq.Kill();
			_realArmorSq = null;
			_realArmorCanvasGroup.alpha = 1f;
			_armorCanvasGroup.alpha = 1f;
		}
	}

	private BattleSelectEnemyTipCtrl InitOnLoad(UnitForces type)
	{
		_realHPCanvasGroup = RealHPBar.GetComponent<CanvasGroup>();
		_realArmorCanvasGroup = RealArmorBar.GetComponent<CanvasGroup>();
		_hPCanvasGroup = HPBar.GetComponent<CanvasGroup>();
		_armorCanvasGroup = ArmorBar.GetComponent<CanvasGroup>();
		return this;
	}

	public float InitShow(BaseUnitCtrl unit, BaseUnitCtrl attacker, bool showCantAttackBackIcon, PerformData performParam)
	{
		BaseUnitModel model = unit.model;
		float num = 0f;
		float num2 = 0f;
		num = ((!performParam.PreviewUnits.get_Item(model.dynamicId).AttributeDic.ContainsKey(AttributeType.WeaponForce)) ? ((float)(int)model.WeaponForce) : performParam.PreviewUnits.get_Item(model.dynamicId).AttributeDic.get_Item(AttributeType.WeaponForce));
		num2 = ((!performParam.PreviewUnits.get_Item(model.dynamicId).AttributeDic.ContainsKey(AttributeType.Defense)) ? ((float)(int)model.Defense) : performParam.PreviewUnits.get_Item(model.dynamicId).AttributeDic.get_Item(AttributeType.Defense));
		return InitShowWithAttribute(unit, num, num2, attacker, showCantAttackBackIcon, performParam);
	}

	public float InitShowWithAttribute(BaseUnitCtrl unit, float unitForce, float unitDefense, BaseUnitCtrl attacker, bool showCantAttackBackIcon, PerformData performParam)
	{
		BaseUnitModel model = unit.model;
		if (unit.view.bottomBar != null)
		{
			up.localScale = ((!unit.view.bottomBar.IsBuffUP) ? Vector3.zero : Vector3.one);
			down.localScale = ((!unit.view.bottomBar.IsBuffDown) ? Vector3.zero : Vector3.one);
		}
		bool flag = !UnitForcesManager.Inst.IsPlayerFriend(model.unitForce);
		bool flag2 = flag && showCantAttackBackIcon;
		ShowCannotAttackBackTag(flag2 && !model.IsDead);
		if (flag2)
		{
			ShowFirstStrikeTag(show: false);
			ShowCounterAttackTag(show: false);
		}
		else
		{
			bool isFirstStrike = performParam.IsFirstStrike;
			ShowFirstStrikeTag(flag && isFirstStrike);
			if (isFirstStrike)
			{
				ShowCounterAttackTag(show: false);
			}
			else
			{
				ShowCounterAttackTag(flag && CheckCanCounterAttack(unit));
			}
		}
		ShowDeadTag(model.IsDead);
		Name.text = model.NumberBasic;
		float beforeAttr = model.GetOrigin(AttributeType.WeaponForce);
		WeaponForce.text = GetAttributeStr(beforeAttr, unitForce);
		float beforeAttr2 = model.GetOrigin(AttributeType.Defense);
		Defense.text = GetAttributeStr(beforeAttr2, unitDefense);
		LevelTxt.text = HotBehaviour.LANG("20") + model.level;
		if (model.Info.Elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(EliteLv, "CardAttribute", StringConcatCache.GetEliteImgName(model.Info.Elite));
			EliteLv.SetNativeSize();
		}
		else
		{
			EliteLv.gameObject.SetActive(value: false);
		}
		LevelTxt.gameObject.SetActive(value: true);
		WMResourcesHelper.LoadSpriteToImage(ArmyType, "SoldierType", StringConcatCache.GetArmySoldierImgName(model.ArmySoldier));
		ArmyType.SetNativeSize();
		WMResourcesHelper.LoadTextureToRawImage(Head, model.smallHeadPath);
		float num = (((int)model.MaxArmor == 0) ? 1 : ((int)model.MaxArmor));
		float num2 = (int)model.MaxHp;
		PreviewUnit previewUnit = performParam.PreviewUnits.get_Item(model.dynamicId);
		float num3 = (int)model.Armor;
		float num4 = (int)model.Hp;
		ArmorBar.value = num3 / num;
		HPBar.value = num4 / num2;
		RealArmorBar.value = (float)previewUnit.OldArmor / num;
		ArmorValue.text = string.Concat(new object[4] { num3, "/<color=#8D8C7F>", model.MaxArmor, "</color>" });
		RealHPBar.value = (float)previewUnit.OldHp / num2;
		HpValue.text = num4 + "/<color=#8D8C7F>" + num2 + "</color>";
		if (previewUnit.OldArmor > 0 && num3 < (float)previewUnit.OldArmor)
		{
			ShowRealArmorFadeAnim();
		}
		if (num4 < (float)previewUnit.OldHp)
		{
			ShowRealHPFadeAnim();
		}
		RefreshDeadSign(model.IsDead);
		gameObject.SetActive(value: true);
		return num4;
	}

	public float InitShowForAddHp(BaseUnitCtrl unit, BaseUnitCtrl attacker, PerformData performParam, bool unitIsRealAttacker)
	{
		ShowDeadTag(show: false);
		ShowCannotAttackBackTag(show: false);
		ShowFirstStrikeTag(show: false);
		ShowCounterAttackTag(show: false);
		BaseUnitModel model = unit.model;
		Name.text = model.NumberBasic;
		AttributeUpState state;
		if (unitIsRealAttacker)
		{
			float beforeAttr = model.GetOrigin(AttributeType.WeaponForce);
			float afterAttr = performParam.PreviewUnits.get_Item(model.dynamicId).AttributeDic.get_Item(AttributeType.WeaponForce);
			WeaponForce.text = GetAttributeStr(beforeAttr, afterAttr);
		}
		else
		{
			WeaponForce.text = model.GetAttributeStr(AttributeType.WeaponForce, out state);
		}
		if (unitIsRealAttacker)
		{
			float beforeAttr2 = model.GetOrigin(AttributeType.Defense);
			float afterAttr2 = performParam.PreviewUnits.get_Item(model.dynamicId).AttributeDic.get_Item(AttributeType.Defense);
			Defense.text = GetAttributeStr(beforeAttr2, afterAttr2);
		}
		else
		{
			Defense.text = model.GetAttributeStr(AttributeType.Defense, out state);
		}
		LevelTxt.text = HotBehaviour.LANG("20") + model.level;
		LevelTxt.gameObject.SetActive(value: true);
		WMResourcesHelper.LoadSpriteToImage(ArmyType, "SoldierType", StringConcatCache.GetArmySoldierImgName(model.ArmySoldier));
		ArmyType.SetNativeSize();
		WMResourcesHelper.LoadTextureToRawImage(Head, model.smallHeadPath);
		float num = (((int)model.MaxArmor == 0) ? 1 : ((int)model.MaxArmor));
		float num2 = (int)model.MaxHp;
		PreviewUnit previewUnit = performParam.PreviewUnits.get_Item(model.dynamicId);
		float num3 = (int)model.Armor;
		float num4 = (int)model.Hp;
		ArmorBar.value = (float)previewUnit.OldArmor / num;
		HPBar.value = (float)previewUnit.OldHp / num2;
		RealArmorBar.value = num3 / num;
		ArmorValue.text = string.Concat(new object[4] { num3, "/<color=#797D6E>", model.MaxArmor, "</color>" });
		RealHPBar.value = num4 / num2;
		HpValue.text = num4 + "/<color=#797D6E>" + num2 + "</color>";
		if (num3 > (float)previewUnit.OldArmor)
		{
			ShowRealArmorFadeAnim();
		}
		if (num4 > (float)previewUnit.OldHp)
		{
			ShowRealHPFadeAnim();
		}
		RefreshDeadSign(dead: false);
		gameObject.SetActive(value: true);
		return num4;
	}

	private void RefreshDeadSign(bool dead)
	{
		DeadSign.localScale = ((!dead) ? Vector3.zero : Vector3.one);
		Head.ToGray(dead ? 1 : 0);
	}

	private void ShowRealHPFadeAnim()
	{
		if (_realHPSq != null)
		{
			_realHPSq.Kill();
		}
		_realHPCanvasGroup.alpha = 1f;
		_hPCanvasGroup.alpha = 1f;
		CanvasGroup target = ((!(RealHPBar.value > HPBar.value)) ? _hPCanvasGroup : _realHPCanvasGroup);
		_realHPSq = DOTween.Sequence();
		_realHPSq.Append(target.DOFade(0f, 1f));
		_realHPSq.Append(target.DOFade(1f, 1f));
		_realHPSq.SetLoops(-1);
	}

	private void ShowRealArmorFadeAnim()
	{
		if (_realArmorSq != null)
		{
			_realArmorSq.Kill();
		}
		_realArmorCanvasGroup.alpha = 1f;
		_armorCanvasGroup.alpha = 1f;
		CanvasGroup target = ((!(RealArmorBar.value > ArmorBar.value)) ? _armorCanvasGroup : _realArmorCanvasGroup);
		_realArmorSq = DOTween.Sequence();
		_realArmorSq.Append(target.DOFade(0f, 1f));
		_realArmorSq.Append(target.DOFade(1f, 1f));
		_realArmorSq.SetLoops(-1);
	}

	public void Hide()
	{
	}

	private bool CheckCanTriggerFirstStrike(BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		List<BaseSkillStatus> hadTagBuff = target.BuffContainer.GetHadTagBuff(BuffTag.FirstStrikeTag);
		if (hadTagBuff.Count == 0)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < hadTagBuff.Count; i++)
		{
			IBuffFirstStrikeTag buffFirstStrikeTag = hadTagBuff.get_Item(i) as IBuffFirstStrikeTag;
			if (buffFirstStrikeTag.CanTriggerFirstStrike(attacker))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool CheckCanCounterAttack(BaseUnitCtrl target)
	{
		return target.BuffContainer.GetStatus(29) != null;
	}

	public string GetAttributeStr(float beforeAttr, float AfterAttr)
	{
		if (beforeAttr > AfterAttr)
		{
			return "<color=#D24D51>" + AfterAttr + "</color>";
		}
		if (beforeAttr < AfterAttr)
		{
			return "<color=#009051>" + AfterAttr + "</color>";
		}
		return "<color=#373632>" + AfterAttr + "</color>";
	}

	private void ShowCannotAttackBackTag(bool show)
	{
		if (show)
		{
			if (!_hasLoadCannotAttackBackTag)
			{
				_hasLoadCannotAttackBackTag = true;
			}
			CannotAttackBackTag.SetActive(value: true);
		}
		else
		{
			CannotAttackBackTag.SetActive(value: false);
		}
	}

	private void ShowFirstStrikeTag(bool show)
	{
		TriggerFirstStrikeTag.SetActive(show);
	}

	private void ShowCounterAttackTag(bool show)
	{
		if (show)
		{
			if (!_hasLoadCounterAttackTag)
			{
				_hasLoadCounterAttackTag = true;
			}
			CounterAttackTag.SetActive(value: true);
		}
		else
		{
			CounterAttackTag.SetActive(value: false);
		}
	}

	private void ShowDeadTag(bool show)
	{
		DeadTag.SetActive(show);
	}
}
