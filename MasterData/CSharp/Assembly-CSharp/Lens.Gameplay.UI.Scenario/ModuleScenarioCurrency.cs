using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleScenarioCurrency : UIModule
{
	protected const string IMG_ITEM = "img_item";

	protected const string TXT_CURRENT = "txt_current";

	protected const string BTN_TIP = "btn_tip";

	protected const string TXT_NEXT_NUM = "txt_nextNum";

	protected const string TXT_UP = "txt_up";

	protected const string GO_UP = "go_up";

	protected const string RECT_ROOT = "rect_root";

	protected const string GO_DEBT = "go_debt";

	protected LImageBinderWrap<string> m_imgItem;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurrent;

	protected LButtonBinderWrap<UnityAction> m_btnTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUp;

	protected GameObjectBinderWrapBool m_goUp;

	protected RectTransformBinderWrapVector2 m_rectRoot;

	protected GameObjectBinderWrapBool m_goDebt;

	protected const string STATE_CTRL = "stateCtrl";

	protected const string ANIM = "anim";

	protected LUIStateController m_stateCtrl;

	protected Animation m_anim;

	private const float CURRENCY_TWEEN_DELAY = 1f;

	private const float CURRENCY_TWEEN_DURATION = 1f;

	private const float TRAINING_ROOT_POSITION_Y = 28f;

	private TimerComponent m_timer;

	private int _current;

	private int _newCurrency;

	private TweenerCore<int, int, NoOptions> _tween;

	public override void BindComponent()
	{
		base.BindComponent();
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrl");
		m_anim = bind.GetComponent<Animation>("anim");
		m_imgItem = new LImageBinderWrap<string>("img_item", bind);
		m_txtCurrent = new LTextMeshProUGUIBinderWrap<string>("txt_current", bind);
		m_btnTip = new LButtonBinderWrap<UnityAction>("btn_tip", bind);
		m_txtNextNum = new LTextMeshProUGUIBinderWrap<string>("txt_nextNum", bind);
		m_txtUp = new LTextMeshProUGUIBinderWrap<string>("txt_up", bind);
		m_goUp = new GameObjectBinderWrapBool("go_up", bind);
		m_rectRoot = new RectTransformBinderWrapVector2("rect_root", bind);
		m_goDebt = new GameObjectBinderWrapBool("go_debt", bind);
	}

	public override void Created()
	{
		m_btnTip.Add = OnTipClick;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		InitData();
		m_timer = AddComponent<TimerComponent>();
	}

	public override void Destroy()
	{
		KillCurrencyTween();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		base.Destroy();
		RemoveComponent<TimerComponent>();
	}

	private void InitData()
	{
		_current = AzurWorld.scenarioManager.RuntimeData.Currency;
		_newCurrency = _current;
		SetCurrentText(_current);
		m_goUp.Value = false;
		m_txtUp.Value = string.Empty;
		m_txtNextNum.Value = AzurWorld.scenarioManager.RuntimeData.GetNextStageLiability().ToString();
	}

	public void SetTrainingState(bool isTraining)
	{
		int index = ((!isTraining) ? 1 : 0);
		if (isTraining)
		{
			m_stateCtrl.ChangeStatus(index);
		}
		m_goDebt.Value = !isTraining;
	}

	private void OnDataChange(EScenarioEvent id, VarList args)
	{
		RefreshData();
	}

	private void RefreshData()
	{
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		int currency = runtimeData.Currency;
		m_txtNextNum.Value = runtimeData.GetNextStageLiability().ToString();
		EStateType curStateType = AzurWorld.scenarioManager.StateMachine.curStateType;
		if (curStateType != EStateType.StateTrainReady && curStateType != EStateType.StateTraining && curStateType != EStateType.StateTravelReady && curStateType != EStateType.StateResting && curStateType != EStateType.StateRaisingMainTrain)
		{
			KillCurrencyTween();
			_current = currency;
			_newCurrency = currency;
			m_goUp.Value = false;
			m_txtUp.Value = string.Empty;
			SetCurrentText(currency);
		}
		else if (currency != _newCurrency)
		{
			_newCurrency = currency;
			if (_newCurrency == _current)
			{
				KillCurrencyTween();
				m_goUp.Value = false;
				m_txtUp.Value = string.Empty;
				SetCurrentText(_current);
			}
			else
			{
				CurrencyChange();
			}
		}
	}

	private void CurrencyChange()
	{
		KillCurrencyTween();
		int current = _current;
		int targetValue = _newCurrency;
		m_timer.RemoveTimer("txtCurrent");
		_tween?.Kill(complete: true);
		m_goUp.Value = true;
		m_txtUp.Value = FormatDelta(targetValue - current);
		m_anim?.Stop();
		string text = "anim_scenario_currency_" + ((current > targetValue) ? "down" : "up");
		if (m_anim?.GetClip(text) != null)
		{
			m_anim?.Play(text);
		}
		m_timer.AddTimerOnce("txtCurrent", (float _) =>
		{
			_tween = DOTween.To(() => _current, (int x) =>
			{
				_current = x;
				SetCurrentText(_current);
			}, targetValue, 1f);
			_tween.SetEase(Ease.OutCubic);
			_tween.OnComplete(() =>
			{
				_current = targetValue;
				_newCurrency = targetValue;
				SetCurrentText(_current);
				m_goUp.Value = false;
				_tween = null;
			});
		}, 1f);
	}

	private void KillCurrencyTween()
	{
		if (_tween != null)
		{
			if (_tween.IsActive())
			{
				_tween.Kill();
			}
			_tween = null;
		}
	}

	private void SetCurrentText(int value)
	{
		m_txtCurrent.Value = value.ToString();
	}

	private string FormatDelta(int delta)
	{
		if (delta > 0)
		{
			return $"+{delta}";
		}
		return delta.ToString();
	}

	private void OnTipClick()
	{
		UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
		uITipBubbleParams.OnReset();
		uITipBubbleParams.bCanTouch = true;
		uITipBubbleParams.bHideArrow = false;
		uITipBubbleParams.alpha = 1f;
		uITipBubbleParams.trans = bind.Get<LButton>("btn_tip").gameObject.transform;
		uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Cul104001/ModuleScenarioCurrencyDesc.prefab";
		uITipBubbleParams.moduleType = typeof(ModuleScenarioCurrencyDesc);
		uITipBubbleParams.pointTo = 3;
		uITipBubbleParams.posOffset = new Vector3(-142f, 15f, 0f);
		uITipBubbleParams.bubbleOffset = new Vector2(0f, 8f);
		uITipBubbleParams.borderDistance = new Vector2(0f, -20f);
		uITipBubbleParams.bgBorderAlpha = 0.7f;
		UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
	}
}
