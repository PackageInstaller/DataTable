using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class BtnSkillCtrl : HotBehaviour
{
	public RawImage SkillIcon;

	public Image SkillBan;

	public Image SkillCDMask;

	public Text CDText;

	private BaseUnitCtrl _unit;

	private SkillInfo _skillInfo;

	protected BattleUISelectUnitTipCtrl _tipCtrl;

	private UIButtonLongPress _skillLongPressBtn;

	private bool _showEffect = true;

	private Transform _skillEffect;

	private StringBuilder _sb = new StringBuilder();

	private IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _skillActiveConfig = LogicCache.DicActiveSkill;

	private IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _skillAppendConfig = LogicCache.DicCommandSkill;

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
			ShowEffect(show: false);
			SkillCDMask.gameObject.SetActive(value: false);
			SkillIcon.gameObject.SetActive(value: false);
			WMResourcesHelper.LoadSpriteToImage(SkillBan, "Battle", "ui-zd-jnan-kb");
			SkillBan.SetNativeSize();
			return;
		}
		_skillLongPressBtn = SkillIcon.GetComponent<UIButtonLongPress>();
		_skillLongPressBtn.LongPressed = LongPressSkillBtn;
		_skillLongPressBtn.LongPressedUpCB = LongPressFinish;
		switch (skillType)
		{
		case SkillMode.Active:
			ShowActiveSkill();
			_skillLongPressBtn.OnPointerUpCB = OnClickActiveSkillBtn;
			break;
		case SkillMode.Command:
			ShowAppendSkill();
			_skillLongPressBtn.OnPointerUpCB = OnClickAppendSkillBtn;
			break;
		}
	}

	public void InitOnlyShowUI(SkillMode skillType, SkillInfo skillInfo, BaseUnitCtrl unit)
	{
		_unit = unit;
		_skillInfo = skillInfo;
		_showEffect = false;
		if (skillInfo == null)
		{
			ShowEffect(show: false);
			SkillCDMask.gameObject.SetActive(value: false);
			SkillIcon.gameObject.SetActive(value: false);
			WMResourcesHelper.LoadSpriteToImage(SkillBan, "Battle", "ui-zd-jnan-kb");
			SkillBan.SetNativeSize();
			return;
		}
		switch (skillType)
		{
		case SkillMode.Active:
			ShowActiveSkill();
			break;
		case SkillMode.Command:
			ShowAppendSkill();
			break;
		}
	}

	private void ShowActiveSkill()
	{
		SkillIcon.gameObject.SetActive(value: true);
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillInfo.ID);
		if (activeSkill.SkillDisabled)
		{
			SkillBan.gameObject.SetActive(value: true);
			WMResourcesHelper.LoadSpriteToImage(SkillBan, "Battle", "ui-zd-jn-jy");
			SkillBan.SetNativeSize();
		}
		else
		{
			SkillBan.gameObject.SetActive(value: false);
		}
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
			string path = _sb.ToString();
			WMResourcesHelper.LoadTextureToRawImage(SkillIcon, path, (Texture tex) =>
			{
				SkillIcon.SetNativeSize();
			});
		}
		else
		{
			Debug.LogError("当前主动技能表中不存在" + _skillInfo.ID);
		}
		transform.localScale = Vector3.one;
	}

	private void ShowActiveSkillCD(SkillInfo skillInfo)
	{
		int skillCD = _unit.skillCtrl.GetSkillCD(skillInfo.ID);
		if (skillCD == 0)
		{
			if (_showEffect)
			{
				ShowEffect(skillInfo.skBase.needClick);
			}
			else
			{
				ShowEffect(show: false);
			}
			SkillCDMask.gameObject.SetActive(value: false);
		}
		else
		{
			float fillAmount = (float)skillCD / (float)skillInfo.skBase.MaxCD;
			SkillCDMask.fillAmount = fillAmount;
			CDText.text = skillCD.ToString();
			SkillCDMask.gameObject.SetActive(value: true);
			ShowEffect(show: false);
		}
	}

	private void OnClickActiveSkillBtn()
	{
		SkillInfo skillInfo = _skillInfo;
		if (skillInfo != null)
		{
			int skillCD = _unit.skillCtrl.GetSkillCD(skillInfo.ID);
			if (skillCD <= 0)
			{
				_unit.view.RecordBonePosOnSkillClick();
				SelectSkillParam selectSkillParam = new SelectSkillParam();
				selectSkillParam.skillInfo = skillInfo;
				_unit.UnitAI.SetAIStateEvent(AIStateEventType.ClickSkillBtn, selectSkillParam);
				BattleEventParam.OnlyUnitIdEvtParam.dynamicId = _unit.model.dynamicId;
				BattleEventSystem.Inst.DispatchEvent(62, BattleEventParam.OnlyUnitIdEvtParam);
			}
		}
	}

	public void ShowAppendSkill()
	{
		if (_skillInfo.ID != _unit.model.CommandSkill.ID)
		{
			_skillInfo = _unit.model.CommandSkill;
		}
		SkillIcon.gameObject.SetActive(value: true);
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillInfo.ID);
		if (activeSkill.SkillDisabled)
		{
			SkillBan.gameObject.SetActive(value: true);
			WMResourcesHelper.LoadSpriteToImage(SkillBan, "Battle", "ui-zd-jn-jy");
			SkillBan.SetNativeSize();
		}
		else
		{
			SkillBan.gameObject.SetActive(value: false);
		}
		ShowAppendSkillCD(_unit, _skillInfo);
		SkillInfo commandSkill = _unit.model.CommandSkill;
		_sb.Clear();
		_sb.Append(commandSkill.ID);
		_sb.Append("_");
		_sb.Append(commandSkill.Lv);
		string key = _sb.ToString();
		if (_skillAppendConfig.ContainsKey(key))
		{
			_sb.Clear();
			_sb.Append("Textures/SkillIcons/");
			_sb.Append(_skillAppendConfig.get_Item(key).get_Item("icon"));
			string path = _sb.ToString();
			WMResourcesHelper.LoadTextureToRawImage(SkillIcon, path, (Texture tex) =>
			{
				SkillIcon.SetNativeSize();
			});
		}
		else
		{
			Debug.LogError("当前t_skill_command表中不存在" + commandSkill.Lv + "等级的" + commandSkill.ID.ToString());
		}
		transform.localScale = Vector3.one;
	}

	private void ShowAppendSkillCD(BaseUnitCtrl unit, SkillInfo skillInfo)
	{
		int skillCD = _unit.skillCtrl.GetSkillCD(skillInfo.ID);
		if (skillCD == 0)
		{
			if (_showEffect)
			{
				ShowEffect(skillInfo.skBase.needClick);
			}
			else
			{
				ShowEffect(show: false);
			}
			SkillCDMask.gameObject.SetActive(value: false);
		}
		else
		{
			float fillAmount = (float)skillCD / (float)skillInfo.skBase.MaxCD;
			SkillCDMask.fillAmount = fillAmount;
			CDText.text = skillCD.ToString();
			SkillCDMask.gameObject.SetActive(value: true);
			ShowEffect(show: false);
		}
	}

	private void OnClickAppendSkillBtn()
	{
		SkillInfo commandSkill = _unit.model.CommandSkill;
		if (commandSkill != null && commandSkill.skBase.needClick && _unit.skillCtrl.GetSkillCD(commandSkill.ID) <= 0)
		{
			_unit.UnitAI.SetAIStateEvent(AIStateEventType.ClickAppendSkillBtn, null);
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

	private void ShowEffect(bool show)
	{
	}
}
