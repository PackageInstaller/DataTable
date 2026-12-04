using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleHeroHeadItem : UIBaseNode
{
	protected class UIB_UIHeroHeadItem
	{
		public GameObject bigSkillBG { get; protected set; }

		public ExImage icon { get; protected set; }

		public ExText lv { get; protected set; }

		public ExImage hp { get; protected set; }

		public ExImage shield { get; protected set; }

		public ExImage sp { get; protected set; }

		public ExImage emotion { get; protected set; }

		public ExImage heroClass { get; protected set; }

		public ExImage heroElementType { get; protected set; }

		public GameObject BuffIconPrefab { get; protected set; }

		public GameObject bGTurn { get; protected set; }

		public ExButton button { get; protected set; }

		public ExImage damage { get; protected set; }

		public ExText sp_Text { get; protected set; }

		public RectTransform spTag { get; protected set; }

		public ExButton buffList { get; protected set; }

		public GameObject spFx { get; protected set; }

		public ExCanvas canvas { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("bigSkillBG", out var value);
			bigSkillBG = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
			__binding.TryGetVariableValue<ExText>("lv", out var value3);
			lv = value3;
			__binding.TryGetVariableValue<ExImage>("hp", out var value4);
			hp = value4;
			__binding.TryGetVariableValue<ExImage>("shield", out var value5);
			shield = value5;
			__binding.TryGetVariableValue<ExImage>("sp", out var value6);
			sp = value6;
			__binding.TryGetVariableValue<ExImage>("emotion", out var value7);
			emotion = value7;
			__binding.TryGetVariableValue<ExImage>("heroClass", out var value8);
			heroClass = value8;
			__binding.TryGetVariableValue<ExImage>("heroElementType", out var value9);
			heroElementType = value9;
			__binding.TryGetVariableValue<GameObject>("BuffIconPrefab", out var value10);
			BuffIconPrefab = value10;
			__binding.TryGetVariableValue<GameObject>("bGTurn", out var value11);
			bGTurn = value11;
			__binding.TryGetVariableValue<ExButton>("button", out var value12);
			button = value12;
			__binding.TryGetVariableValue<ExImage>("damage", out var value13);
			damage = value13;
			__binding.TryGetVariableValue<ExText>("sp_Text", out var value14);
			sp_Text = value14;
			__binding.TryGetVariableValue<RectTransform>("spTag", out var value15);
			spTag = value15;
			__binding.TryGetVariableValue<ExButton>("buffList", out var value16);
			buffList = value16;
			__binding.TryGetVariableValue<GameObject>("spFx", out var value17);
			spFx = value17;
			__binding.TryGetVariableValue<ExCanvas>("canvas", out var value18);
			canvas = value18;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private ListScrollAdapter<UICommonImageItem> _buffList;

	private List<(int buffGuid, int previewCid)> _buffs = new List<(int, int)>();

	private UnitView _unit;

	protected UIB_UIHeroHeadItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIHeroHeadItem();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		ui.BuffIconPrefab.SetActive(value: false);
		_buffList = InitListScroll<UICommonImageItem>(ui.BuffIconPrefab, OnBuffChanged);
		isLateUpdate = true;
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
		ui.button.onClick.AddListener(OnClick);
		ui.buffList.onClick.AddListener(OnBuffClicked);
	}

	protected override void OnShow()
	{
		Renderer[] componentsInChildren = ui.spFx.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer obj in componentsInChildren)
		{
			obj.sortingLayerName = ui.canvas.sortingLayerName;
			obj.sortingOrder = ui.canvas.sortingOrder + 1;
		}
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (ui.damage.fillAmount > ui.hp.fillAmount)
		{
			ui.damage.fillAmount = Mathf.Lerp(ui.damage.fillAmount, ui.hp.fillAmount, 0.1f);
		}
		else
		{
			ui.damage.fillAmount = ui.hp.fillAmount;
		}
		RefreshBigSkillCanCast();
	}

	public void Initialize(UnitView unit)
	{
		ClearData();
		_unit = unit;
		int configID = unit.configID;
		int lv = unit.lv;
		int skinID = unit.skinID;
		TableCenter.hero.Get(configID);
		CfgSkin cfgSkin = TableCenter.skin.Get(skinID);
		if (cfgSkin != null)
		{
			string battleStateHeadIcon_fullPath = cfgSkin.BattleStateHeadIcon_fullPath;
			SetImageSprite(ui.icon, battleStateHeadIcon_fullPath);
		}
		ui.lv.text = APIUIBattle.GetLvText(lv);
	}

	public void ClearData()
	{
		_buffs.Clear();
		_unit = null;
	}

	public void SetHp(LFloat nHp, LFloat nMaxHp, LFloat nShield)
	{
		LFloat zero = LFloat.zero;
		LFloat zero2 = LFloat.zero;
		if (nHp + nShield <= nMaxHp)
		{
			zero = nHp / nMaxHp;
			zero2 = (nShield + nHp) / nMaxHp;
		}
		else
		{
			zero = nHp / (nMaxHp + nShield);
			zero2 = LFloat.one;
		}
		ui.hp.fillAmount = zero.ToFloat();
		ui.shield.fillAmount = zero2.ToFloat();
	}

	public void SetSp(LFloat nSp, LFloat nMaxSp)
	{
		ui.sp_Text.text = nSp.ToString();
		ui.sp.fillAmount = ((nMaxSp > 0) ? (nSp / nMaxSp).ToFloat() : 0f);
		int num = 0;
		foreach (KeyValuePair<int, SkillViewComponent.SkillView> item in _unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent).skillMap)
		{
			SkillViewComponent.SkillView value = item.Value;
			if (value != null && value.skillType == ESkillType.BigSkill && value.cost > 0)
			{
				num = value.cost;
				break;
			}
		}
		ui.spTag.gameObject.SetActive(num > 0);
		if (num > 0)
		{
			float num2 = (float)num / nMaxSp.ToFloat();
			ui.spTag.anchoredPosition = new Vector2(num2 * ((RectTransform)ui.spTag.parent).sizeDelta.x, ui.spTag.anchoredPosition.y);
		}
		RefreshBigSkillCanCast();
	}

	public void SyncBuff(List<BuffView> buffs)
	{
		_buffs.Clear();
		for (int i = 0; i < buffs.Count; i++)
		{
			BuffView buffView = buffs.get_Item(i);
			if (buffView.visible)
			{
				CfgBuff cfgBuff = TableCenter.buff.Get(buffView.buffID);
				if (cfgBuff != null && !string.IsNullOrEmpty(cfgBuff.Icon))
				{
					_buffs.Add((buffView.guid != 0) ? (buffView.guid, 0) : (0, buffView.buffID));
				}
			}
		}
		BuffViewComponent rBuffComp = _unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		_buffs.Sort(((int buffGuid, int previewCid) x, (int buffGuid, int previewCid) y) =>
		{
			rBuffComp.TryGetView(x, out var view);
			rBuffComp.TryGetView(y, out var view2);
			if (view.isSpBuff != view2.isSpBuff)
			{
				return -view.isSpBuff.CompareTo(view2.isSpBuff);
			}
			return (view.buffID == view2.buffID) ? buffs.IndexOf(view).CompareTo(buffs.IndexOf(view2)) : view.buffID.CompareTo(view2.buffID);
		});
		if (_buffs.Count > 4)
		{
			_buffs.RemoveRange(4, _buffs.Count - 4);
		}
		_buffList.RefillCells(_buffs.Count);
	}

	private void OnBuffChanged(UICommonImageItem item, int index)
	{
		BuffViewComponent buffViewComponent = _unit?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (buffViewComponent == null || !buffViewComponent.TryGetView(_buffs.get_Item(index), out var view) || !view.visible)
		{
			item.Hide();
			return;
		}
		CfgBuff cfgBuff = TableCenter.buff.Get(view.buffID);
		item.Show();
		item.SetImage(cfgBuff.Icon_fullPath);
	}

	public void Refresh(UnitView unit)
	{
		if (!unit.disposed)
		{
			_unit = unit;
			AttributeViewComponent component = _unit.GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent);
			BuffViewComponent component2 = _unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
			LFloat nHp = component.Get(EAttributeType.Hp);
			LFloat nMaxHp = component.Get(EAttributeType.MaxHp);
			SetHp(nHp, nMaxHp, component2.shield.ToLFloat());
			SetSp(component.Get(EAttributeType.SP), component.Get(EAttributeType.MaxSP));
			SyncBuff(component2.buffs);
			RefreshBigSkillCanCast();
		}
	}

	public void OnTurn(UnitView actUnit)
	{
		ui.bGTurn.SetActive(actUnit == _unit);
	}

	private void OnClick()
	{
		if (belongWindow is UIBattlePad { canShowDetail: not false } && _unit != null)
		{
			UD_BattleDetail data = UD_BattleDetail.Create(_unit.teamIndex, _unit.configID);
			ManagerCenter.UI.ShowWindow<UIBattleDetail>(data);
		}
	}

	private void OnBuffClicked()
	{
		BuffViewComponent buffViewComponent = _unit?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (buffViewComponent != null && buffViewComponent.buffs.Count > 0)
		{
			ManagerCenter.UI.ShowWindow<UIBattleBuffTip>(UD_BattleBuffTip.Create(_unit.guid, buffViewComponent.buffs));
		}
	}

	private void RefreshBigSkillCanCast()
	{
		SkillViewComponent rSkillViewComp = _unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		bool active = rSkillViewComp.allSkills.Exists((SkillViewComponent.SkillView x) => 1 << TableCenter.skill.Get(x.skillID).SkillType == 8 && rSkillViewComp.SkillCanCast(x, out var _));
		ui.bigSkillBG.SetActive(active);
		ui.spFx.SetActive(active);
	}
}
