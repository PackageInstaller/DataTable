using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleOrderController : BattleRenderBaseController
{
	private Vector2 _lastJoystickDir;

	private Vector2 _lastSkillJoystickDir;

	private int _lastSkillID;

	private bool _uiShow;

	private bool _inputShow;

	private int _restartVersion;

	private EBattleFunction _functionOpen = EBattleFunction.All;

	public UIBattleInput input { get; private set; }

	public UIBattlePad pad { get; private set; }

	public bool cancelHoverVisible { get; set; }

	public RectTransform padEffectParent => pad.effectParent;

	protected override async UniTask OnInitialize(CancellationToken cancel)
	{
		await base.OnInitialize(cancel);
		cancelHoverVisible = false;
		_inputShow = false;
		_functionOpen = EBattleFunction.All;
	}

	public async UniTask Start()
	{
		int restartVersion = _restartVersion;
		if (pad == null)
		{
			if (!(await ManagerCenter.UI.ShowWindowAsync<UIBattlePad>()) || restartVersion != _restartVersion)
			{
				return;
			}
			pad = ManagerCenter.UI.GetEntityUI<UIBattlePad>();
			if (pad == null)
			{
				return;
			}
		}
		if (input == null)
		{
			if (!(await ManagerCenter.UI.ShowWindowAsync<UIBattleInput>()) || restartVersion != _restartVersion)
			{
				return;
			}
			input = ManagerCenter.UI.GetEntityUI<UIBattleInput>();
			if (input == null)
			{
				return;
			}
			input.SetJoystickListener(OnJoystickMove, OnJoystickUp);
			input.SetSkillSlotListener(OnSkillJoystickMove, OnSkillJoystickUp);
			input.SetStanBy(OnStanBy);
		}
		await ManagerCenter.UI.ShowWindowAsync<UILightDialog>();
		if (restartVersion == _restartVersion)
		{
			RefreshFunction();
			_uiShow = true;
		}
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		_restartVersion++;
		cancelHoverVisible = false;
		_lastJoystickDir = Vector2.zero;
		_lastSkillJoystickDir = Vector2.zero;
		_lastSkillID = 0;
		_functionOpen = EBattleFunction.All;
		_uiShow = false;
		_inputShow = false;
		ManagerCenter.UI.CloseWindow<UIBattleInput>();
		ManagerCenter.UI.CloseWindow<UIBattlePad>();
		ManagerCenter.UI.CloseWindow<UIBattleDetail>();
		input = null;
		pad = null;
	}

	public void RefreshSkill(SkillViewComponent rComp)
	{
		input?.RefreshSkillBtn(rComp);
		pad?.RefreshHeroHead(rComp.unit);
	}

	public void SetFunctionOpen(EBattleFunction function)
	{
		_functionOpen = function;
		RefreshFunction();
	}

	private void RefreshFunction()
	{
		input?.SetFunctionOpen(_functionOpen);
		pad?.SetFunctionOpen(_functionOpen);
	}

	public void ShowUI(bool isShow)
	{
		if (_uiShow != isShow)
		{
			_uiShow = isShow;
			if (_uiShow)
			{
				pad?.ShowPanel();
				ShowInput(_inputShow);
			}
			else
			{
				pad?.HidePanel();
				input?.HidePanel();
			}
		}
	}

	public void ShowInput(bool isShow)
	{
		_inputShow = isShow;
		if (_uiShow)
		{
			if (isShow)
			{
				input?.ShowPanel();
			}
			else
			{
				input?.HidePanel();
			}
		}
	}

	public void SetUIPartDisable(EBattleInputPart disable, int displaySkillId)
	{
		input?.DisablePart(disable, displaySkillId);
		pad?.DisablePart(disable);
	}

	private void OnJoystickMove(Vector2 dir)
	{
		if (ctrl.queueCtrl.InWaitCastSkill(out var rPermit) && rPermit != null)
		{
			PlayerOrderComponent component = ctrl.data.GetUnit(rPermit.executorID).GetComponent<PlayerOrderComponent>(ETComponentType.PlayerOrderComponent);
			if (component != null)
			{
				PlayerMoveStartCommand playerMoveStartCommand = ClassPool.Get<PlayerMoveStartCommand>();
				playerMoveStartCommand.Initialize(dir);
				component.CollectCommand(playerMoveStartCommand);
				_lastJoystickDir = dir;
			}
		}
	}

	private void OnJoystickUp()
	{
		if (ctrl.queueCtrl.InWaitCastSkill(out var rPermit) && rPermit != null)
		{
			PlayerOrderComponent component = ctrl.data.GetUnit(rPermit.executorID).GetComponent<PlayerOrderComponent>(ETComponentType.PlayerOrderComponent);
			PlayerMoveEndCommand rCommand = ClassPool.Get<PlayerMoveEndCommand>();
			component.CollectCommand(rCommand);
		}
		_lastJoystickDir = Vector2.zero;
	}

	private void OnSkillJoystickMove(int nSkillID, Vector2 dir)
	{
		if ((_lastSkillID != nSkillID || _lastSkillJoystickDir != dir) && ctrl.queueCtrl.InWaitCastSkill(out var rPermit) && rPermit != null)
		{
			PlayerOrderComponent component = ctrl.data.GetUnit(rPermit.executorID).GetComponent<PlayerOrderComponent>(ETComponentType.PlayerOrderComponent);
			PlayerSkillMoveCommand playerSkillMoveCommand = ClassPool.Get<PlayerSkillMoveCommand>();
			playerSkillMoveCommand.Initialize(dir, nSkillID);
			component.CollectCommand(playerSkillMoveCommand);
			_lastSkillJoystickDir = dir;
		}
	}

	private void OnSkillJoystickUp(int nSkillID, bool bCancel)
	{
		if (ctrl.queueCtrl.InWaitCastSkill(out var rPermit) && rPermit != null)
		{
			PlayerOrderComponent component = ctrl.data.GetUnit(rPermit.executorID).GetComponent<PlayerOrderComponent>(ETComponentType.PlayerOrderComponent);
			PlayerMoveEndCommand rCommand = ClassPool.Get<PlayerMoveEndCommand>();
			component.CollectCommand(rCommand);
			PlayerSkillCommand playerSkillCommand = ClassPool.Get<PlayerSkillCommand>();
			playerSkillCommand.Initialize(nSkillID, bCancel);
			component.CollectCommand(playerSkillCommand);
		}
		_lastSkillID = -1;
		_lastSkillJoystickDir = Vector2.zero;
	}

	private void OnStanBy()
	{
		if (ctrl.queueCtrl.InWaitCastSkill(out var rPermit) && rPermit != null)
		{
			PlayerOrderComponent component = ctrl.data.GetUnit(rPermit.executorID).GetComponent<PlayerOrderComponent>(ETComponentType.PlayerOrderComponent);
			PlayerMoveEndCommand rCommand = ClassPool.Get<PlayerMoveEndCommand>();
			component.CollectCommand(rCommand);
			PlayerSkillCommand playerSkillCommand = ClassPool.Get<PlayerSkillCommand>();
			playerSkillCommand.Initialize(0, bCancel: false);
			component.CollectCommand(playerSkillCommand);
		}
		_lastSkillID = -1;
		_lastSkillJoystickDir = Vector2.zero;
	}

	protected override void OnDispose()
	{
		_inputShow = false;
		cancelHoverVisible = false;
		base.OnDispose();
		ManagerCenter.UI.CloseWindow<UIBattleInput>();
		ManagerCenter.UI.CloseWindow<UIBattlePad>();
		ManagerCenter.UI.CloseWindow<UIBattleDetail>();
		input = null;
		pad = null;
	}
}
