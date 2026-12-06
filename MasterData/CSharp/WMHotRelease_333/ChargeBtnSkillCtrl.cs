using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class ChargeBtnSkillCtrl : HotBehaviour
{
	public RawImage SkillIcon;

	public Text percentText;

	public Image SkillBan;

	public Image SkillCharge;

	public Transform LineParent;

	public Transform[] Lines;

	private BaseUnitCtrl _unit;

	private SkillInfo _skillInfo;

	protected BattleUISelectUnitTipCtrl _tipCtrl;

	private UIButtonLongPress _skillLongPressBtn;

	private int _maxPower;

	private int _nowPower;

	private bool _showEffect = true;

	private Transform _skillEffect;

	private IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _skillActiveConfig = LogicCache.DicActiveSkill;

	private StringBuilder _sb = new StringBuilder();

	private List<Transform> _lines;

	public Image darkMask;

	private Transform _chargeEffect;

	public void Init(SkillMode skillType, SkillInfo skillInfo, BaseUnitCtrl unit)
	{
		_unit = unit;
		_skillInfo = skillInfo;
		if (_tipCtrl == null)
		{
			_tipCtrl = BattleUISelectUnitTipCtrl.GetTip(BattleUI.inst.LeftSelectUnitTipParent.transform);
		}
		if (skillInfo == null)
		{
			ShowReadyEffect(show: false);
			SkillCharge.gameObject.SetActive(value: false);
			SkillIcon.gameObject.SetActive(value: false);
			WMResourcesHelper.LoadSpriteToImage(SkillBan, "Battle", "ui-zd-jnan-kb");
			SkillBan.SetNativeSize();
		}
		else
		{
			ShowActiveSkill();
			_skillLongPressBtn = SkillIcon.GetComponent<UIButtonLongPress>();
			_skillLongPressBtn.OnPointerUpCB = OnClickActiveSkillBtn;
			_skillLongPressBtn.LongPressed = LongPressSkillBtn;
			_skillLongPressBtn.LongPressedUpCB = LongPressFinish;
		}
	}

	public void InitOnlyShowUI(SkillInfo skillInfo, BaseUnitCtrl unit)
	{
		_unit = unit;
		_skillInfo = skillInfo;
		_showEffect = false;
		if (skillInfo == null)
		{
			ShowReadyEffect(show: false);
			SkillCharge.gameObject.SetActive(value: false);
			SkillIcon.gameObject.SetActive(value: false);
			WMResourcesHelper.LoadSpriteToImage(SkillBan, "Battle", "ui-zd-jnan-kb");
			SkillBan.SetNativeSize();
		}
		else
		{
			ShowActiveSkill();
		}
	}

	private void ShowActiveSkill()
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillInfo.ID);
		SkillBan.transform.localScale = ((!activeSkill.SkillDisabled) ? Vector3.zero : Vector3.one);
		ShowActiveSkillCD(_skillInfo);
		_sb.Clear();
		_sb.Append(_skillInfo.ID);
		_sb.Append("_");
		_sb.Append(_skillInfo.Lv);
		string key = _sb.ToString();
		if (_skillActiveConfig.ContainsKey(key))
		{
			_sb.Clear();
			_sb.Append("Textures/SkillIcons/");
			_sb.Append(_skillActiveConfig.get_Item(key).get_Item("icon"));
			WMResourcesHelper.LoadTextureToRawImage(SkillIcon, _sb.ToString(), (Texture tex) =>
			{
				SkillIcon.SetNativeSize();
			});
		}
		else
		{
			Debug.LogError("当前主动技能表中不存在" + _skillInfo.ID);
		}
		transform.localScale = Vector3.one;
		transform.SetAsLastSibling();
	}

	private void ShowActiveSkillCD(SkillInfo skillInfo)
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(skillInfo.ID);
		SkillChargeCtrl skillChargeCtrl = activeSkill.CDCtrl as SkillChargeCtrl;
		_maxPower = skillChargeCtrl.MaxPower;
		_nowPower = skillChargeCtrl.Power;
		float percent = (float)_nowPower / (float)_maxPower;
		UpdateChargeState(percent);
		bool show = _nowPower >= _maxPower;
		if (!_showEffect)
		{
			show = false;
		}
		ShowReadyEffect(show);
		HideLines();
		for (int i = 0; i < _maxPower; i++)
		{
			Transform transform;
			if (_lines.Count > i)
			{
				transform = _lines.get_Item(i);
			}
			else
			{
				transform = UnityEngine.Object.Instantiate(_lines.get_Item(0));
				_lines.Add(transform);
				transform.SetParent(LineParent);
			}
			float y = 57f * Mathf.Cos((float)i * 2f / (float)_maxPower * (float)Math.PI);
			float x = 57f * Mathf.Sin((float)i * 2f / (float)_maxPower * (float)Math.PI);
			transform.localScale = Vector3.one;
			transform.localPosition = new Vector2(x, y);
			transform.localRotation = Quaternion.Euler(0f, 0f, (0f - (float)i) * 360f / (float)_maxPower);
		}
	}

	private void HideLines()
	{
		if (_lines == null)
		{
			_lines = new List<Transform>();
			for (int i = 0; i < Lines.Length; i++)
			{
				_lines.Add(Lines[i]);
			}
		}
		else
		{
			for (int j = 0; j < _lines.Count; j++)
			{
				_lines.get_Item(j).localScale = Vector3.zero;
			}
		}
	}

	private void OnClickActiveSkillBtn()
	{
		SkillInfo skillInfo = _skillInfo;
		if (skillInfo != null && _nowPower >= _maxPower)
		{
			SelectSkillParam selectSkillParam = new SelectSkillParam();
			selectSkillParam.skillInfo = skillInfo;
			_unit.UnitAI.SetAIStateEvent(AIStateEventType.ClickSkillBtn, selectSkillParam);
			BattleEventParam.OnlyUnitIdEvtParam.dynamicId = _unit.model.dynamicId;
			BattleEventSystem.Inst.DispatchEvent(62, BattleEventParam.OnlyUnitIdEvtParam);
		}
	}

	private void LongPressSkillBtn(float time)
	{
		SkillInfo skillInfo = _skillInfo;
		if (skillInfo != null)
		{
			ShowLongPressInfo(skillInfo.skBase.Name, skillInfo.skBase.Desc);
		}
	}

	protected void ShowLongPressInfo(string name, string content)
	{
		_tipCtrl.ShowRight(name, content);
	}

	protected void LongPressFinish()
	{
		_tipCtrl.Hide(null);
	}

	private void ShowReadyEffect(bool show)
	{
		if (_skillEffect == null)
		{
			_skillEffect = Common.AddChild(transform, "Effect/UIEffect/effect_ui_skilready");
			if ((bool)_skillEffect)
			{
				_skillEffect.SetAsFirstSibling();
			}
		}
		if (_skillEffect != null)
		{
			_skillEffect.localScale = ((!show) ? Vector3.zero : Vector3.one);
		}
	}

	private void UpdateChargeState(float percent)
	{
		if (_chargeEffect == null)
		{
			_chargeEffect = Common.AddChild(SkillCharge.transform, "Effect/UIEffect/effect_ui_skiltips");
		}
		bool flag = percent >= 1f;
		SkillCharge.fillAmount = percent;
		_chargeEffect.localScale = ((!(percent > 0f)) ? Vector3.zero : Vector3.one);
		darkMask.fillAmount = ((!flag) ? (1f - percent) : 0f);
	}
}
