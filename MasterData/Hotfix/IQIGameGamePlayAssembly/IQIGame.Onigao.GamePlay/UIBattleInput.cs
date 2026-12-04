using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBattleInput : UIEntityWindow
{
	protected class UIB_UIBattleInput
	{
		public Joystick joystick { get; protected set; }

		public SkillJoystick slot2 { get; protected set; }

		public RectTransform cancelArea { get; protected set; }

		public SkillJoystick slot1 { get; protected set; }

		public SkillJoystick slot3 { get; protected set; }

		public SkillJoystick slot4 { get; protected set; }

		public ExButton stanBy { get; protected set; }

		public GameObject skillBtn { get; protected set; }

		public GameObject panel { get; protected set; }

		public SkillJoystick slotPet { get; protected set; }

		public RectTransform skillDesc { get; protected set; }

		public ExHrefText skillDesc_Txt { get; protected set; }

		public ExText skillTitle { get; protected set; }

		public GameObject tagItem { get; protected set; }

		public ExText text_SkillType { get; protected set; }

		public RectTransform elementFx { get; protected set; }

		public ExCanvas canvas { get; protected set; }

		public RectTransform bigSkillFx { get; protected set; }

		public GameObject cancelHoverFx { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<Joystick>("joystick", out var value);
			joystick = value;
			__binding.TryGetVariableValue<SkillJoystick>("slot2", out var value2);
			slot2 = value2;
			__binding.TryGetVariableValue<RectTransform>("cancelArea", out var value3);
			cancelArea = value3;
			__binding.TryGetVariableValue<SkillJoystick>("slot1", out var value4);
			slot1 = value4;
			__binding.TryGetVariableValue<SkillJoystick>("slot3", out var value5);
			slot3 = value5;
			__binding.TryGetVariableValue<SkillJoystick>("slot4", out var value6);
			slot4 = value6;
			__binding.TryGetVariableValue<ExButton>("stanBy", out var value7);
			stanBy = value7;
			__binding.TryGetVariableValue<GameObject>("skillBtn", out var value8);
			skillBtn = value8;
			__binding.TryGetVariableValue<GameObject>("panel", out var value9);
			panel = value9;
			__binding.TryGetVariableValue<SkillJoystick>("slotPet", out var value10);
			slotPet = value10;
			__binding.TryGetVariableValue<RectTransform>("skillDesc", out var value11);
			skillDesc = value11;
			__binding.TryGetVariableValue<ExHrefText>("skillDesc_Txt", out var value12);
			skillDesc_Txt = value12;
			__binding.TryGetVariableValue<ExText>("skillTitle", out var value13);
			skillTitle = value13;
			__binding.TryGetVariableValue<GameObject>("tagItem", out var value14);
			tagItem = value14;
			__binding.TryGetVariableValue<ExText>("text_SkillType", out var value15);
			text_SkillType = value15;
			__binding.TryGetVariableValue<RectTransform>("elementFx", out var value16);
			elementFx = value16;
			__binding.TryGetVariableValue<ExCanvas>("canvas", out var value17);
			canvas = value17;
			__binding.TryGetVariableValue<RectTransform>("bigSkillFx", out var value18);
			bigSkillFx = value18;
			__binding.TryGetVariableValue<GameObject>("cancelHoverFx", out var value19);
			cancelHoverFx = value19;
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

	private static readonly UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBattleInput",
		parentPath = "Battle",
		layer = EUILayer.Normal
	};

	private ListScrollAdapter<UIN_BattleDetailSkillTagItem> _tagList;

	private List<int> _skillTags = new List<int>();

	private Action<Vector2> _onJoystickMove;

	private Action _onJoystickUp;

	private Action<int, Vector2> _onSkillJoystickMove;

	private Action<int, bool> _onSkillJoystickUp;

	private Action _onStanBy;

	private SkillViewComponent _curView;

	private int _skillInputIndex = -1;

	private EBattleInputPart _skillViewCanUseSkill;

	private EBattleInputPart _curDisplayPart = EBattleInputPart.All;

	private EBattleInputPart _functionInput = EBattleInputPart.All;

	private bool _partActiveDirty;

	private bool _cancelInput;

	private EDamageType _curBigSkillType;

	private bool _curBigSkillCanCast;

	private Dictionary<EDamageType, UIEffectEntityView> _bigSkillEffectViews = new Dictionary<EDamageType, UIEffectEntityView>();

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBattleInput ui { get; set; }

	protected override void OnInit()
	{
		HidePanel();
		ui.cancelArea.gameObject.SetActive(value: false);
		ui.cancelHoverFx.SetActive(value: false);
		_skillViewCanUseSkill = EBattleInputPart.None;
		_tagList = InitListScroll<UIN_BattleDetailSkillTagItem>(ui.tagItem, OnSkillTagChanged);
		_partActiveDirty = true;
		isLateUpdate = true;
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
		ui.joystick.onTouchMove += OnJoystickMove;
		ui.joystick.onTouchUp += OnJoystickUp;
		ui.slot1.onTouchDown += () =>
		{
			OnSkillSlotDown(0, ui.slot1.enable);
		};
		ui.slot1.onTouchMove += (JoystickData x) =>
		{
			OnSkillSlotMove(0, ui.slot1, x);
		};
		ui.slot1.onTouchUp += () =>
		{
			OnSkillSlotUp(0);
		};
		ui.slot1.onReset += () =>
		{
			OnSkillReset(0);
		};
		ui.slot2.onTouchDown += () =>
		{
			OnSkillSlotDown(1, ui.slot2.enable);
		};
		ui.slot2.onTouchMove += (JoystickData x) =>
		{
			OnSkillSlotMove(1, ui.slot2, x);
		};
		ui.slot2.onTouchUp += () =>
		{
			OnSkillSlotUp(1);
		};
		ui.slot2.onReset += () =>
		{
			OnSkillReset(1);
		};
		ui.slot3.onTouchDown += () =>
		{
			OnSkillSlotDown(2, ui.slot3.enable);
		};
		ui.slot3.onTouchMove += (JoystickData x) =>
		{
			OnSkillSlotMove(2, ui.slot3, x);
		};
		ui.slot3.onTouchUp += () =>
		{
			OnSkillSlotUp(2);
		};
		ui.slot3.onReset += () =>
		{
			OnSkillReset(2);
		};
		ui.slot4.onTouchDown += () =>
		{
			OnSkillSlotDown(3, ui.slot4.enable);
		};
		ui.slot4.onTouchMove += (JoystickData x) =>
		{
			OnSkillSlotMove(3, ui.slot4, x);
		};
		ui.slot4.onTouchUp += () =>
		{
			OnSkillSlotUp(3);
		};
		ui.slot4.onReset += () =>
		{
			OnSkillReset(3);
		};
		ui.slotPet.onTouchDown += () =>
		{
			OnSkillSlotDown(4, ui.slotPet.enable);
		};
		ui.slotPet.onTouchMove += (JoystickData x) =>
		{
			OnSkillSlotMove(4, ui.slotPet, x);
		};
		ui.slotPet.onTouchUp += () =>
		{
			OnSkillSlotUp(4);
		};
		ui.slotPet.onReset += () =>
		{
			OnSkillReset(4);
		};
		ui.stanBy.AddClickEvent(OnStanBy);
	}

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleInput();
		ui.StartBinding(gameObject);
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.slot1.Initialize(this);
		ui.slot1.RegisterLongTouch(OnSkillSlot1LongPress);
		ui.slot2.Initialize(this);
		ui.slot2.RegisterLongTouch(OnSkillSlot2LongPress);
		ui.slot3.Initialize(this);
		ui.slot3.RegisterLongTouch(OnSkillSlot3LongPress);
		ui.slot4.Initialize(this);
		ui.slot4.RegisterLongTouch(OnSkillSlot4LongPress);
		ui.slotPet.Initialize(this);
		ui.slotPet.RegisterLongTouch(OnSkillSlotPetLongPress);
		ui.skillDesc.gameObject.SetActive(value: false);
		Renderer[] componentsInChildren = ui.bigSkillFx.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer obj in componentsInChildren)
		{
			obj.sortingLayerName = ui.canvas.sortingLayerName;
			obj.sortingOrder = ui.canvas.sortingOrder + 1;
		}
		ui.bigSkillFx.gameObject.SetActive(value: false);
	}

	protected override void OnHide()
	{
		_skillInputIndex = -1;
		ui.slot1.Reset();
		ui.slot2.Reset();
		ui.slot3.Reset();
		ui.slot4.Reset();
		ui.slotPet.Reset();
		_onStanBy = null;
		_onJoystickMove = null;
		_onJoystickUp = null;
		_onSkillJoystickMove = null;
		_onSkillJoystickUp = null;
		_cancelInput = false;
		Singleton<BattleManager>.Instance.ctrl.orderCtrl.cancelHoverVisible = false;
		_curView = null;
		_skillViewCanUseSkill = EBattleInputPart.None;
		_curDisplayPart = EBattleInputPart.All;
		_functionInput = EBattleInputPart.All;
		_partActiveDirty = true;
		_skillTags.Clear();
		_curBigSkillType = EDamageType.None;
		_curBigSkillCanCast = false;
		ui.cancelArea.gameObject.SetActive(value: false);
		ui.cancelHoverFx.SetActive(value: false);
		ui.skillDesc.gameObject.SetActive(value: false);
		ui.bigSkillFx.gameObject.SetActive(value: false);
		Dictionary<EDamageType, UIEffectEntityView> dictionary = DictionaryPool<EDamageType, UIEffectEntityView>.Get();
		dictionary.AddRange(_bigSkillEffectViews);
		_bigSkillEffectViews.Clear();
		foreach (UIEffectEntityView value in dictionary.Values)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(value);
		}
		DictionaryPool<EDamageType, UIEffectEntityView>.Put(dictionary);
	}

	protected override void OnDispose()
	{
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		bool cancelHoverVisible = Singleton<BattleManager>.Instance.ctrl.orderCtrl.cancelHoverVisible;
		if (ui.cancelHoverFx.activeSelf != cancelHoverVisible)
		{
			ui.cancelHoverFx.SetActive(cancelHoverVisible);
		}
		if (_partActiveDirty)
		{
			_partActiveDirty = false;
			RefreshButtonActive();
		}
	}

	public void ShowPanel()
	{
		ui.panel.SetActive(value: true);
	}

	public void HidePanel()
	{
		_skillInputIndex = -1;
		_cancelInput = false;
		Singleton<BattleManager>.Instance.ctrl.orderCtrl.cancelHoverVisible = false;
		ui.cancelArea.gameObject.SetActive(value: false);
		ui.cancelHoverFx.SetActive(value: false);
		ui.panel.SetActive(value: false);
	}

	private void OnJoystickMove(JoystickData rInput)
	{
		_onJoystickMove?.Invoke(rInput.direction.normalized * rInput.power);
	}

	private void OnJoystickUp()
	{
		_onJoystickUp?.Invoke();
	}

	private void OnSkillSlotDown(int nIndex, bool bCanUse)
	{
		if (_skillInputIndex < 0)
		{
			_cancelInput = false;
			Singleton<BattleManager>.Instance.ctrl.orderCtrl.cancelHoverVisible = false;
			_skillInputIndex = -1;
			if (bCanUse && _curView != null && 5 > nIndex && _curView.slotSkills[nIndex] != null && _onSkillJoystickMove != null)
			{
				_skillInputIndex = nIndex;
				_onSkillJoystickMove(_curView.slotSkills[nIndex].skillID, Vector2.zero);
			}
		}
	}

	private void OnSkillSlotMove(int nIndex, SkillJoystick joystick, JoystickData rInput)
	{
		if (nIndex != _skillInputIndex || _curView == null || 5 <= nIndex || _curView.slotSkills[nIndex] == null)
		{
			return;
		}
		int skillID = _curView.slotSkills[nIndex].skillID;
		_onSkillJoystickMove?.Invoke(skillID, rInput.direction.normalized * rInput.power);
		if (joystick.TryGetPointerPosition(out var position))
		{
			bool flag = RectTransformUtility.RectangleContainsScreenPoint(ui.cancelArea, position, ManagerCenter.UI.UICamera);
			if (_cancelInput != flag)
			{
				_cancelInput = flag;
				Singleton<BattleManager>.Instance.ctrl.orderCtrl.cancelHoverVisible = flag;
				if (flag)
				{
					Handheld.Vibrate();
				}
			}
		}
		ui.cancelArea.gameObject.SetActive(value: true);
		ui.stanBy.SetActive(isActive: false);
	}

	private void OnSkillSlotUp(int nIndex)
	{
		if (nIndex == _skillInputIndex)
		{
			_skillInputIndex = -1;
			bool cancelInput = _cancelInput;
			_cancelInput = false;
			Singleton<BattleManager>.Instance.ctrl.orderCtrl.cancelHoverVisible = false;
			ui.cancelArea.gameObject.SetActive(value: false);
			if (_curView == null || 5 <= nIndex || _curView.slotSkills[nIndex] == null)
			{
				RefreshButtonActive();
				return;
			}
			int skillID = _curView.slotSkills[nIndex].skillID;
			_onSkillJoystickUp?.Invoke(skillID, cancelInput);
			RefreshButtonActive();
		}
	}

	private void OnSkillReset(int index)
	{
		if (index < 0 || index != _skillInputIndex)
		{
			return;
		}
		_skillInputIndex = -1;
		_cancelInput = false;
		BattleRenderContrller ctrl = Singleton<BattleManager>.Instance.ctrl;
		if (ctrl?.orderCtrl != null)
		{
			ctrl.orderCtrl.cancelHoverVisible = false;
		}
		ui.cancelArea.gameObject.SetActive(value: false);
		ui.cancelHoverFx.SetActive(value: false);
		ui.stanBy.gameObject.SetActive((_curDisplayPart & _functionInput & EBattleInputPart.StanBy) > EBattleInputPart.None);
		if (_curView != null && 5 > index && ctrl != null && ctrl.queueCtrl.InWaitCastSkill(out var _))
		{
			int num = _curView.slotSkills[index]?.skillID ?? 0;
			if (num > 0)
			{
				_onSkillJoystickUp?.Invoke(num, arg2: true);
			}
		}
	}

	private void OnStanBy()
	{
		_onStanBy?.Invoke();
	}

	private async UniTaskVoid ChangeAutoBattle()
	{
		bool autoBattle = Singleton<BattleManager>.Instance.ctrl.data.autoBattle;
		await Singleton<BattleManager>.Instance.AutoBattle(!autoBattle);
	}

	public void SetJoystickListener(Action<Vector2> onTouchMove, Action onTouchUp)
	{
		_onJoystickMove = onTouchMove;
		_onJoystickUp = onTouchUp;
	}

	public void SetSkillSlotListener(Action<int, Vector2> onSkillMove, Action<int, bool> onSkillUp)
	{
		_onSkillJoystickMove = onSkillMove;
		_onSkillJoystickUp = onSkillUp;
	}

	public void SetStanBy(Action onStanBy)
	{
		_onStanBy = onStanBy;
	}

	public void RefreshSkillBtn(SkillViewComponent rComp)
	{
		_skillInputIndex = -1;
		_cancelInput = false;
		BattleRenderContrller ctrl = Singleton<BattleManager>.Instance.ctrl;
		if (ctrl?.orderCtrl != null)
		{
			ctrl.orderCtrl.cancelHoverVisible = false;
		}
		ui.cancelArea.gameObject.SetActive(value: false);
		ui.cancelHoverFx.SetActive(value: false);
		ui.skillDesc.gameObject.SetActive(value: false);
		ui.stanBy.gameObject.SetActive((_curDisplayPart & _functionInput & EBattleInputPart.StanBy) > EBattleInputPart.None);
		ui.slot1.Reset();
		ui.slot2.Reset();
		ui.slot3.Reset();
		ui.slot4.Reset();
		ui.slotPet.Reset();
		_curView = rComp;
		_partActiveDirty = true;
		_skillViewCanUseSkill = EBattleInputPart.None;
		SkillViewComponent.SkillView skillView = _curView.slotSkills[0];
		SkillViewComponent.SkillView skillView2 = _curView.slotSkills[1];
		SkillViewComponent.SkillView skillView3 = _curView.slotSkills[2];
		if (skillView != null)
		{
			string skillSprite = GetSkillSprite(skillView);
			_skillViewCanUseSkill |= (EBattleInputPart)((!string.IsNullOrEmpty(skillSprite)) ? 4 : 0);
			CfgSkill cfgSkill = TableCenter.skill.Get(skillView.skillID);
			ui.slot1.SetSkillIcon(skillSprite, rComp.SkillCanCast(skillView, out var nCD), nCD, cfgSkill.WeaknessHit, APIUIBattle.GetSkillElementIcon(cfgSkill.ElementType));
			ui.slot1.SetSkillCost(rComp.SkillSpCost(skillView));
		}
		if (skillView2 != null)
		{
			string skillSprite2 = GetSkillSprite(skillView2);
			_skillViewCanUseSkill |= (EBattleInputPart)((skillSprite2 != null) ? 8 : 0);
			CfgSkill cfgSkill2 = TableCenter.skill.Get(skillView2.skillID);
			ui.slot2.SetSkillIcon(skillSprite2, rComp.SkillCanCast(skillView2, out var nCD2), nCD2, cfgSkill2.WeaknessHit, APIUIBattle.GetSkillElementIcon(cfgSkill2.ElementType));
			ui.slot2.SetSkillCost(rComp.SkillSpCost(skillView2));
		}
		if (skillView3 != null)
		{
			string skillSprite3 = GetSkillSprite(skillView3);
			_skillViewCanUseSkill |= (EBattleInputPart)((skillSprite3 != null) ? 16 : 0);
			CfgSkill cfgSkill3 = TableCenter.skill.Get(skillView3.skillID);
			ui.slot3.SetSkillIcon(skillSprite3, rComp.SkillCanCast(skillView3, out var nCD3), nCD3, cfgSkill3.WeaknessHit, APIUIBattle.GetSkillElementIcon(cfgSkill3.ElementType));
			ui.slot3.SetSkillCost(rComp.SkillSpCost(skillView3));
		}
		SkillViewComponent.SkillView skillView4 = _curView.slotSkills[3];
		if (skillView4 != null)
		{
			int num = _curView.SkillSpCost(skillView4);
			float spRate = Mathf.Clamp((float)rComp.unit.GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent).Get(EAttributeType.SP) / (float)num, 0f, 1f);
			CfgSkill cfgSkill4 = TableCenter.skill.Get(skillView4.skillID);
			EDamageType eDamageType = (EDamageType)(1 << cfgSkill4.ElementType);
			bool flag = rComp.SkillCanCast(skillView4, out var nCD4);
			ui.slot4.SetSetSkillIconWithSp(GetSkillSprite(skillView4), flag, nCD4, spRate, num, cfgSkill4.WeaknessHit, APIUIBattle.GetSkillElementIcon(eDamageType));
			RefreshBigSkillEffect(eDamageType, flag).Forget();
			_skillViewCanUseSkill |= EBattleInputPart.SkillSlot4;
		}
		SkillViewComponent.SkillView skillView5 = _curView.slotSkills[4];
		if (skillView5 != null)
		{
			string skillSprite4 = GetSkillSprite(skillView5);
			CfgSkill cfgSkill5 = TableCenter.skill.Get(skillView5.skillID);
			ui.slotPet.SetSkillIcon(skillSprite4, rComp.SkillCanCast(skillView5, out var nCD5), nCD5, cfgSkill5.WeaknessHit, APIUIBattle.GetSkillElementIcon(cfgSkill5.ElementType));
			ui.slotPet.SetSkillCost(rComp.SkillSpCost(skillView5));
			_skillViewCanUseSkill |= (EBattleInputPart)((skillSprite4 != null) ? 64 : 0);
		}
	}

	private void RefreshButtonActive()
	{
		EBattleInputPart eBattleInputPart = _skillViewCanUseSkill & _curDisplayPart & _functionInput;
		EBattleInputPart eBattleInputPart2 = _curDisplayPart & _functionInput;
		bool flag = (eBattleInputPart2 & EBattleInputPart.Joystick) > EBattleInputPart.None;
		ui.joystick.gameObject.SetActive(flag);
		if (!flag)
		{
			OnJoystickUp();
		}
		ui.stanBy.gameObject.SetActive((eBattleInputPart2 & EBattleInputPart.StanBy) > EBattleInputPart.None);
		ui.slot1.gameObject.SetActive((eBattleInputPart & EBattleInputPart.SkillSlot1) > EBattleInputPart.None);
		ui.slot2.gameObject.SetActive((eBattleInputPart & EBattleInputPart.SkillSlot2) > EBattleInputPart.None);
		ui.slot3.gameObject.SetActive((eBattleInputPart & EBattleInputPart.SkillSlot3) > EBattleInputPart.None);
		ui.slot4.gameObject.SetActive((eBattleInputPart & EBattleInputPart.SkillSlot4) > EBattleInputPart.None);
		ui.slotPet.gameObject.SetActive((eBattleInputPart & EBattleInputPart.SkillPet) > EBattleInputPart.None);
	}

	private string GetSkillSprite(SkillViewComponent.SkillView skill)
	{
		if (skill == null)
		{
			return null;
		}
		CfgSkill cfgSkill = TableCenter.skill.Get(skill.skillID);
		if (!string.IsNullOrEmpty(cfgSkill.Icon))
		{
			return cfgSkill.Icon_fullPath;
		}
		return null;
	}

	public void DisablePart(EBattleInputPart disable, int displaySkillId)
	{
		_partActiveDirty = true;
		if (displaySkillId > 0 && _curView != null)
		{
			SkillViewComponent.SkillView obj = _curView.slotSkills[0];
			if (obj != null && obj.skillID == displaySkillId)
			{
				disable &= ~EBattleInputPart.SkillSlot1;
			}
			else
			{
				SkillViewComponent.SkillView obj2 = _curView.slotSkills[1];
				if (obj2 != null && obj2.skillID == displaySkillId)
				{
					disable &= ~EBattleInputPart.SkillSlot2;
				}
				else
				{
					SkillViewComponent.SkillView obj3 = _curView.slotSkills[2];
					if (obj3 != null && obj3.skillID == displaySkillId)
					{
						disable &= ~EBattleInputPart.SkillSlot3;
					}
					else
					{
						SkillViewComponent.SkillView obj4 = _curView.slotSkills[3];
						if (obj4 != null && obj4.skillID == displaySkillId)
						{
							disable &= ~EBattleInputPart.SkillSlot4;
						}
						else
						{
							SkillViewComponent.SkillView obj5 = _curView.slotSkills[4];
							if (obj5 != null && obj5.skillID == displaySkillId)
							{
								disable &= ~EBattleInputPart.SkillPet;
							}
						}
					}
				}
			}
		}
		_curDisplayPart = ~disable;
	}

	public void SetFunctionOpen(EBattleFunction function)
	{
		_functionInput = EBattleInputPart.None;
		if ((function & EBattleFunction.Move) > EBattleFunction.None)
		{
			_functionInput |= EBattleInputPart.Joystick;
		}
		if ((function & EBattleFunction.Skill) > EBattleFunction.None)
		{
			_functionInput |= EBattleInputPart.SkillSlot1 | EBattleInputPart.SkillSlot2 | EBattleInputPart.SkillSlot3 | EBattleInputPart.SkillSlot4 | EBattleInputPart.SkillPet;
		}
		if ((function & EBattleFunction.StanBy) > EBattleFunction.None)
		{
			_functionInput |= EBattleInputPart.StanBy;
		}
		_partActiveDirty = true;
	}

	public void ResetMoveJoystick()
	{
		OnJoystickUp();
		ui.joystick.Reset();
	}

	public async UniTask SetSkillIconSpriteAsync(string icon, ExImage image)
	{
		if (!(image == null))
		{
			if (string.IsNullOrEmpty(icon))
			{
				SetImageSprite(image, icon);
			}
			else
			{
				await SetImageSpriteAsync(image, icon);
			}
		}
	}

	private void OnSkillSlot1LongPress(bool start, SkillJoystick joystick)
	{
		ShowSkillDesc(0, start, joystick);
	}

	private void OnSkillSlot2LongPress(bool start, SkillJoystick joystick)
	{
		ShowSkillDesc(1, start, joystick);
	}

	private void OnSkillSlot3LongPress(bool start, SkillJoystick joystick)
	{
		ShowSkillDesc(2, start, joystick);
	}

	private void OnSkillSlot4LongPress(bool start, SkillJoystick joystick)
	{
		ShowSkillDesc(3, start, joystick);
	}

	private void OnSkillSlotPetLongPress(bool start, SkillJoystick joystick)
	{
		ShowSkillDesc(4, start, joystick);
	}

	private void ShowSkillDesc(int index, bool show, SkillJoystick joystick)
	{
		if (!show)
		{
			ui.skillDesc.gameObject.SetActive(value: false);
			return;
		}
		SkillViewComponent curView = _curView;
		SkillViewComponent.SkillView skillView = ((curView != null) ? curView.slotSkills[index] : null);
		if (skillView == null)
		{
			return;
		}
		CfgSkill cfgSkill = TableCenter.skill.Get(skillView.skillID);
		CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(skillView.skillID, skillView.lv);
		if (cfgSkill == null || cfg == null)
		{
			return;
		}
		ui.skillTitle.text = cfgSkill.Name;
		ui.skillDesc_Txt.text = cfg.EffectText;
		ui.skillDesc.anchoredPosition = (joystick.transform as RectTransform).anchoredPosition + APIUIBattle.SkillJoystickLongPressPos;
		ui.skillDesc.gameObject.SetActive(value: true);
		ui.text_SkillType.text = APIUIHeroInfo.GetStrSkillType(cfgSkill.SkillType);
		_skillTags.Clear();
		foreach (int item in cfgSkill.SkillTag)
		{
			if (TableCenter.skillTag.DataMap.TryGetValue(item, out var _))
			{
				_skillTags.Add(item);
			}
		}
		_tagList.RefillCells(_skillTags.Count);
	}

	private void OnSkillTagChanged(UIN_BattleDetailSkillTagItem item, int index)
	{
		CfgSkillTag cfgSkillTag = TableCenter.skillTag.Get(_skillTags.get_Item(index));
		item.SetTag(cfgSkillTag.Desc);
	}

	private async UniTaskVoid RefreshBigSkillEffect(EDamageType bigSkillType, bool bBigSkillCanCast)
	{
		_curBigSkillType = bigSkillType;
		_curBigSkillCanCast = bBigSkillCanCast;
		ui.bigSkillFx.gameObject.SetActive(_curBigSkillCanCast);
		foreach (var (eDamageType2, uIEffectEntityView2) in _bigSkillEffectViews)
		{
			bool active = bBigSkillCanCast && eDamageType2 == bigSkillType;
			if (uIEffectEntityView2.isLoaded)
			{
				uIEffectEntityView2.gameObject.SetActive(active);
			}
		}
		if (!bBigSkillCanCast || _bigSkillEffectViews.ContainsKey(bigSkillType))
		{
			return;
		}
		string bigSkillElementEffect = APIUIBattle.GetBigSkillElementEffect(bigSkillType);
		if (string.IsNullOrEmpty(bigSkillElementEffect))
		{
			return;
		}
		UIEffectEntityView rEffectView = Singleton<UIEffectManager>.Instance.CreateEntity(bigSkillElementEffect);
		_bigSkillEffectViews.Add(bigSkillType, rEffectView);
		if (await Singleton<UIEffectManager>.Instance.LoadEntity(rEffectView, ui.elementFx) == EntityLoadState.Error)
		{
			if (_bigSkillEffectViews.Remove(bigSkillType))
			{
				Singleton<UIEffectManager>.Instance.HideEntity(rEffectView);
			}
		}
		else if (isActive)
		{
			Renderer[] renderers = rEffectView.renderers;
			foreach (Renderer obj in renderers)
			{
				obj.sortingLayerName = ui.canvas.sortingLayerName;
				obj.sortingOrder = ui.canvas.sortingOrder + 1;
			}
			rEffectView.gameObject.SetActive(_curBigSkillType == bigSkillType && _curBigSkillCanCast);
		}
	}
}
