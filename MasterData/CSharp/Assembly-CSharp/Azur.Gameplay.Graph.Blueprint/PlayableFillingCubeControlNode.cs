using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FillingCube;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("魔方拼接玩法 控制操作对象", 0)]
[Category("世界/玩法")]
[Description("魔方拼接玩法 控制旋转和拼合确认")]
public class PlayableFillingCubeControlNode : WorldFlowNode
{
	public enum ERotateDirection
	{
		Left,
		Right,
		Up,
		Down
	}

	[Name("旋转方向", 0)]
	public BBParameter<ERotateDirection> rotateDirection;

	[Name("Piece ID", 0)]
	public BBParameter<int> pieceId;

	private ValueInput<EntityHandle> m_ManipulateEntity;

	private FlowOutput m_OnRotateComplete;

	private FlowOutput m_OnAssembleSuccess;

	private FlowOutput m_OnAssembleFailed;

	private PlayableUnit m_BelongUnit;

	private PlayableFillingCubeModule m_Module;

	private Vector3 m_FixedRightAxis;

	private Vector3 m_FixedUpAxis;

	private PlayableObjectBase m_MainObject;

	protected override void RegisterPorts()
	{
		AddFlowInput("旋转", OnRotateInput);
		AddFlowInput("拼合", OnAssembleInput);
		m_ManipulateEntity = AddValueInput<EntityHandle>("ManipulateTarget");
		m_OnRotateComplete = AddFlowOutput("旋转完成时");
		m_OnAssembleSuccess = AddFlowOutput("拼合成功时");
		m_OnAssembleFailed = AddFlowOutput("拼合失败时");
	}

	protected override void OnStart()
	{
		m_BelongUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		m_BelongUnit?.TryGetFirstPlayableObject("master", out m_MainObject);
		TryGetModule();
	}

	protected override void OnStop()
	{
		m_Module = null;
	}

	private void OnRotateInput(Flow f)
	{
		if (m_Module == null)
		{
			TryGetModule();
		}
		if (m_Module == null)
		{
			MJLog.LogError("[魔方拼接] 旋转 找不到 PlayableFillingCubeModule!", ELogModule.Playable);
		}
		else
		{
			if (m_Module.IsRotating)
			{
				return;
			}
			AliveEntity aliveEntity = m_ManipulateEntity?.value?.GetEntity<AliveEntity>();
			if (aliveEntity == null)
			{
				MJLog.LogError("[魔方拼接] 旋转 未找到操作对象Entity!", ELogModule.Playable);
				return;
			}
			if (m_FixedRightAxis == Vector3.zero && m_FixedUpAxis == Vector3.zero && m_MainObject != null && m_MainObject.TryGetWorldEntity(out var entityHandle))
			{
				RelativeTransform relativeTransform = entityHandle.entity?.transform;
				if (relativeTransform != null)
				{
					m_FixedRightAxis = (aliveEntity.transform.position + relativeTransform.TransformDirection(relativeTransform.right)).normalized;
					m_FixedUpAxis = (aliveEntity.transform.position + relativeTransform.TransformDirection(relativeTransform.up)).normalized;
				}
			}
			Vector3 axis = Vector3.zero;
			float direction = 1f;
			switch (rotateDirection.value)
			{
			case ERotateDirection.Up:
				axis = m_FixedRightAxis;
				direction = -1f;
				break;
			case ERotateDirection.Down:
				axis = m_FixedRightAxis;
				direction = 1f;
				break;
			case ERotateDirection.Left:
				axis = m_FixedUpAxis;
				direction = -1f;
				break;
			case ERotateDirection.Right:
				axis = m_FixedUpAxis;
				direction = 1f;
				break;
			}
			m_Module.RotatePiece(aliveEntity.transform.GetRawTransform(), axis, direction, OnRotateComplete);
		}
	}

	private void OnRotateComplete()
	{
		m_OnRotateComplete?.Call(default);
	}

	private void OnAssembleInput(Flow f)
	{
		AliveEntity aliveEntity = m_ManipulateEntity?.value?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			MJLog.LogError("[魔方拼接] 拼合 未找到操作对象Entity!", ELogModule.Playable);
			m_OnAssembleFailed?.Call(default);
			return;
		}
		if (m_Module == null)
		{
			TryGetModule();
		}
		if (m_Module == null)
		{
			MJLog.LogError("[魔方拼接] 拼合 找不到 PlayableFillingCubeModule!", ELogModule.Playable);
			m_OnAssembleFailed?.Call(default);
			return;
		}
		if (m_Module.IsRotating)
		{
			m_OnAssembleFailed?.Call(default);
			return;
		}
		int num = pieceId?.value ?? (-1);
		Quaternion rotation = aliveEntity.transform.rotation;
		if (m_Module.TryAssemble(num, rotation) == PlayableFillingCubeModule.EAssembleResult.Success)
		{
			m_OnAssembleSuccess?.Call(default);
		}
		else
		{
			m_OnAssembleFailed?.Call(default);
		}
	}

	private void TryGetModule()
	{
		if (m_BelongUnit != null)
		{
			m_BelongUnit.GetComponent<PlayableModuleComponent>()?.TryGetPlayableModule<PlayableFillingCubeModule>(out m_Module);
		}
	}
}
