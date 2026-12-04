using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PlayerOrderComponent : TComponent
{
	private UnitView _unit;

	private bool _enable = true;

	private Vector2 _skillMoveStart = Vector2.zero;

	private bool _skillMoving;

	private PlayerCommandQueue commands { get; } = new PlayerCommandQueue();

	public override void OnUpdate(float deltaTime)
	{
		if (!_enable)
		{
			return;
		}
		base.OnUpdate(deltaTime);
		for (PlayerCommand playerCommand = commands.Next(); playerCommand != null; playerCommand = commands.Next())
		{
			if (Singleton<BattleManager>.Instance.ctrl.queueCtrl.InWaitCastSkill(out var _, _unit))
			{
				playerCommand.Execute(_unit);
			}
			playerCommand.Free();
		}
	}

	public void CollectCommand(PlayerCommand rCommand)
	{
		if (rCommand != null)
		{
			ReceiveCommand(rCommand);
		}
	}

	private void ReceiveCommand(PlayerCommand rCommand)
	{
		commands.Add(rCommand);
	}

	public void SkillMove(int nSkillID, Vector2 rDir)
	{
		if (_skillMoveStart == Vector2.zero)
		{
			_skillMoveStart = rDir;
			Singleton<BattleManager>.Instance.ctrl.sceneCtrl.SetLight(bOn: false);
		}
		SkillViewComponent component = _unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		Quaternion rotation = ManagerCenter.UI.MainCamera.transform.rotation;
		Vector3 dir = Vector3.zero;
		if (rDir != Vector2.zero)
		{
			dir = rotation * Vector3.forward * rDir.y + rotation * Vector3.right * rDir.x;
			dir.y = 0f;
			dir = dir.normalized * rDir.magnitude;
		}
		Vector2 vector = rDir - _skillMoveStart;
		_skillMoving = _skillMoving || vector.sqrMagnitude >= 0.01f;
		component?.ShowSelect(nSkillID, dir);
	}

	public void Cancel(int nSkill)
	{
		_skillMoveStart = Vector2.zero;
		_skillMoving = false;
		_unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent).CancelSelect(nSkill);
		Singleton<BattleManager>.Instance.ctrl.cameraCtrl.SetCameraState(EBattleCameraState.Main);
		Singleton<BattleManager>.Instance.ctrl.sceneCtrl.SetLight(bOn: true);
	}

	public void Cast(int nSkill)
	{
		Singleton<BattleManager>.Instance.ctrl.sceneCtrl.SetLight(bOn: true);
		_skillMoveStart = Vector2.zero;
		_skillMoving = false;
		SkillViewComponent component = _unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		if (nSkill != component.curSkill)
		{
			LogGame.LogWarning($"尝试释放的技能与技能展示中选择的技能不符，取消释放。unit={_unit.guid}, requestedSkill={nSkill}, selectedSkill={component.curSkill}, frame={Time.frameCount}");
			Cancel(component.curSkill);
			return;
		}
		if (nSkill > 0 && TableCenter.skill.Get(nSkill).IsLockTarget && !component.HasSelectedTarget())
		{
			Cancel(component.curSkill);
			return;
		}
		UnitViewComponent component2 = _unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (component2 != null)
		{
			Vector3 position = component2.position;
			Vector3 forward = component2.forward;
			Vector3 vector = forward;
			Vector3 vector2 = position;
			if (component.hasTargetSelectInput)
			{
				vector = component.targetSelectForward;
				vector2 = component.targetSelectPosition;
			}
			UnitView selectUnit = component.selectUnit;
			if (selectUnit != null)
			{
				vector = selectUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).position - position;
			}
			BattleSkillPOD rPOD = new BattleSkillPOD
			{
				skillId = component.curSkill,
				unitId = _unit.guid,
				pos = new Vector2POD(position.x, position.z),
				forward = new Vector2POD(forward.x, forward.z),
				targetId = (component.selectUnit?.guid ?? 0),
				targetAspect = new Vector2POD(vector.x, vector.z),
				targetPos = new Vector2POD(vector2.x, vector2.z)
			};
			Singleton<BattleManager>.Instance.Cast(rPOD);
			component.CancelSelect(nSkill);
			_unit.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).Stop();
		}
	}

	protected override void OnDispose()
	{
		commands.Clear();
	}

	public override void OnCreate(TEntity entity)
	{
		_unit = entity as UnitView;
	}
}
