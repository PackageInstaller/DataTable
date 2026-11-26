using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("玩法躲猫猫", 0)]
[Category("世界/玩法")]
[Description("躲猫猫整体逻辑运行脚本")]
public class PlayableMoveHideAndSeekNode : WorldUpdatableFlowNode
{
	private enum MoveStatus
	{
		None,
		Start,
		Move,
		MoveEnd,
		SelectStart,
		SelectIng,
		SelectEnd,
		EntityMoveEnd
	}

	public AnimationCurve curve;

	private ValueInput<string> m_SeekTargetTags;

	private ValueInput<string> m_BoxTags;

	private ValueInput<List<float>> m_MoveSpeed;

	private ValueInput<float> m_TargetMoveSpeed;

	private ValueInput<float> m_MoveSpeedRatio;

	private ValueInput<float> m_AngularVelocity;

	private ValueInput<float> m_DirChangeSlerpTime;

	private ValueInput<float> m_MoveEndTime;

	private ValueInput<float> m_Radian;

	private ValueInput<float> m_BoxRange;

	private ValueInput<float> m_InteractiveAngle;

	private int m_HidBoxId;

	private int m_SelectBoxId;

	private float m_ElapsedMovePointTime;

	private float m_MovePointLimitTime;

	private PlayableObject m_HidePlayable;

	private List<PlayableObject> m_BoxObjectList = new List<PlayableObject>();

	private List<Vector2Int> m_MoveBoxIndexList = new List<Vector2Int>();

	private PlayableObject m_MoveObject1;

	private PlayableObject m_MoveObject2;

	private float m_MoveBoxLimitTime;

	private float m_ElapsedMoveBoxTime;

	private float m_MoveEndRunningTime;

	private Vector3 m_Pos1;

	private Vector3 m_Pos2;

	private int m_MoveNum;

	private MoveStatus m_MoveStatus;

	private FlowOutput m_SuccOutput;

	private FlowOutput m_FailOutput;

	private FlowOutput m_StartOutput;

	private FlowOutput m_MoveEndOutput;

	private List<int> m_InteractRidList = new List<int>();

	private DoMoveHandler m_MoveHandle;

	private float[] m_SpeedRTPCMap;

	private AudioSourceWrap m_curAudio_1;

	private AudioSourceWrap m_curAudio_2;

	protected override void RegisterPorts()
	{
		m_SuccOutput = AddFlowOutput("成功");
		m_FailOutput = AddFlowOutput("失败");
		m_StartOutput = AddFlowOutput("开始");
		m_MoveEndOutput = AddFlowOutput("移动结束");
		m_SeekTargetTags = AddValueInput<string>("躲藏对象Tag");
		m_BoxTags = AddValueInput<string>("躲藏的箱子Tag");
		m_TargetMoveSpeed = AddValueInput<float>("移动到目标箱子速度");
		m_MoveSpeed = AddValueInput<List<float>>("每次箱子移动的速度");
		m_Radian = AddValueInput<float>("弧度比例");
		m_BoxRange = AddValueInput<float>("箱子交互半径");
		m_InteractiveAngle = AddValueInput<float>("角色交互角度");
		m_MoveEndTime = AddValueInput<float>("移动结束停顿时间");
		AddValueOutput("躲藏的箱子", () => m_HidBoxId);
		AddValueOutput("选择的箱子", () => m_SelectBoxId);
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		ClearValue();
		m_MovePointLimitTime = 10f;
		List<PlayableObject> playable = GetPlayable(m_SeekTargetTags.value);
		if (playable == null || playable.Count == 0)
		{
			StopUpdateRunning();
			m_FailOutput.Call(default);
			return;
		}
		m_BoxObjectList = GetPlayable(m_BoxTags.value);
		if (m_BoxObjectList == null || m_BoxObjectList.Count == 0)
		{
			StopUpdateRunning();
			m_FailOutput.Call(default);
			return;
		}
		StartUpdateRunning();
		RandomBoxMove(m_BoxObjectList.Count, ref m_MoveBoxIndexList);
		BuildSpeedRTPCMap();
		m_MoveNum = 0;
		int index = RandomBoxIndex(m_BoxObjectList.Count);
		m_HidePlayable = playable.get_Item(0);
		StopAI(m_HidePlayable.entity);
		PlayableObject playableObject = m_BoxObjectList.get_Item(index);
		m_HidBoxId = playableObject.id;
		MovePoint(m_HidePlayable.entityHandle, playableObject.GetWorldPosition());
		m_MoveStatus = MoveStatus.Start;
	}

	private void StopAI(Entity entity)
	{
		GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
		graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Stop;
		graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
		entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		ClassManager.Free(graphOwnerOperateData);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_MoveStatus == MoveStatus.Start)
		{
			if (m_ElapsedMovePointTime >= m_MovePointLimitTime)
			{
				MovePointEnd(isSuccess: false);
			}
			else
			{
				m_ElapsedMovePointTime += deltaTime;
				UpdatePointMove();
			}
			UpdateMovePos();
		}
		if (m_MoveStatus == MoveStatus.EntityMoveEnd)
		{
			m_MoveEndRunningTime += deltaTime;
			if (m_MoveEndRunningTime >= m_MoveEndTime.value)
			{
				m_MoveStatus = MoveStatus.Move;
				m_MoveEndRunningTime = 0f;
			}
		}
		if (m_MoveStatus == MoveStatus.Move)
		{
			if (m_ElapsedMoveBoxTime >= m_MoveBoxLimitTime)
			{
				MoveBoxToFinalPosition();
				if (!GetMoveBoxPos())
				{
					m_MoveStatus = MoveStatus.MoveEnd;
					ReleaseBoxMoveAudio();
				}
			}
			else
			{
				MoveBoxAction();
				m_ElapsedMoveBoxTime += deltaTime;
			}
		}
		if (m_MoveStatus == MoveStatus.MoveEnd)
		{
			AddBoxInteractive();
			m_MoveStatus = MoveStatus.SelectStart;
			m_StartOutput.Call(default);
		}
	}

	protected override void OnStop()
	{
		ClearValue();
	}

	private void ClearValue()
	{
		StopUpdateRunning();
		m_BoxObjectList?.Clear();
		m_InteractRidList.Clear();
		m_ElapsedMovePointTime = 0f;
		m_ElapsedMoveBoxTime = 0f;
		m_MoveStatus = MoveStatus.None;
		m_HidBoxId = 0;
		m_MoveObject1 = null;
		m_MoveObject2 = null;
		m_MoveBoxLimitTime = 0f;
		m_MovePointLimitTime = 0f;
		ReleaseBoxMoveAudio();
	}

	private List<PlayableObject> GetPlayable(string tag)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObjects(tag);
	}

	private void MovePoint(EntityHandle aliveEntity, Vector3 targetPos)
	{
		m_Pos1 = aliveEntity.entity.data.GetPosition();
		m_Pos2 = targetPos;
		m_MovePointLimitTime = (m_Pos2 - m_Pos1).magnitude / m_TargetMoveSpeed.value;
	}

	private void UpdatePointMove()
	{
		MovePos(m_Pos2);
	}

	private void MovePos(Vector3 pos)
	{
		m_MoveHandle = m_HidePlayable.entity.DoMoveToWorldPoint(pos);
		if (m_MoveHandle.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.SetWorldMoveSpeed(EWorldMoveSpeedType.Walk, m_TargetMoveSpeed.value);
		}
		m_MoveHandle.WithAutoFinish(autoFinish: true);
	}

	private void MovePointEnd(bool isSuccess)
	{
		SetGameObjectAction(m_SeekTargetTags.value, isAction: false);
		m_MoveHandle.Kill();
		m_MoveHandle = null;
		m_MoveStatus = MoveStatus.EntityMoveEnd;
		m_ElapsedMovePointTime = 0f;
		m_MoveEndOutput.Call(default);
	}

	private void UpdateMovePos()
	{
		if (m_MoveHandle != null)
		{
			if (!m_MoveHandle.IsValid)
			{
				MovePointEnd(isSuccess: false);
			}
			else if (m_MoveHandle.IsFinish())
			{
				MovePointEnd(isSuccess: true);
			}
		}
	}

	private void SetGameObjectAction(string tag, bool isAction)
	{
		List<PlayableObject> playable = GetPlayable(tag);
		if (playable != null && playable.Count != 0)
		{
			for (int i = 0; i < playable.Count; i++)
			{
				AzurWorld.visbleMgr.SetEntityVisible(isAction, playable.get_Item(i).entityId, EEntityHideSource.PlayablePreloadHide);
			}
		}
	}

	private int RandomBoxIndex(int count)
	{
		return Random.Range(0, count);
	}

	private void RandomBoxMove(int count, ref List<Vector2Int> value)
	{
		for (int i = 0; i < count; i++)
		{
			for (int j = i + 1; j < count; j++)
			{
				value.Add(new Vector2Int(i, j));
			}
		}
		for (int k = 0; k < value.Count; k++)
		{
			int num = Random.Range(k, value.Count);
			List<Vector2Int> obj = value;
			int index = k;
			List<Vector2Int> list = value;
			int index2 = num;
			Vector2Int vector2Int = value.get_Item(num);
			Vector2Int vector2Int2 = value.get_Item(k);
			Vector2Int vector2Int3;
			obj.set_Item(index, vector2Int3 = vector2Int);
			list.set_Item(index2, vector2Int3 = vector2Int2);
		}
	}

	private void GetMoveBox(out PlayableObject value1, out PlayableObject value2)
	{
		if (m_MoveBoxIndexList.Count > 0)
		{
			Vector2Int vector2Int = m_MoveBoxIndexList.get_Item(0);
			value1 = m_BoxObjectList.get_Item(vector2Int.x);
			value2 = m_BoxObjectList.get_Item(vector2Int.y);
			m_MoveBoxIndexList.RemoveAt(0);
		}
		else
		{
			value1 = null;
			value2 = null;
		}
	}

	private void MoveBox(PlayableObject moveObject, Vector3 startPos, Vector3 endPos, float progress, Vector3 perpendicular, bool isRight)
	{
		Vector3 vector = Vector3.Lerp(startPos, endPos, progress);
		float num = Vector3.Distance(startPos, endPos);
		float num2 = curve.Evaluate(progress) * num / m_Radian.value;
		if (isRight)
		{
			moveObject.entity.SetPosition(vector + perpendicular * num2);
		}
		else
		{
			moveObject.entity.SetPosition(vector - perpendicular * num2);
		}
	}

	private bool GetMoveBoxPos()
	{
		if (m_MoveNum >= m_MoveSpeed.value.Count)
		{
			return false;
		}
		GetMoveBox(out m_MoveObject1, out m_MoveObject2);
		if (m_MoveObject1 == null || m_MoveObject2 == null)
		{
			return false;
		}
		m_Pos1 = m_MoveObject1.entity.worldData.GetPosition();
		m_Pos2 = m_MoveObject2.entity.worldData.GetPosition();
		Vector3 vector = m_Pos2 - m_Pos1;
		float num = m_MoveSpeed.value.get_Item(m_MoveNum);
		m_MoveBoxLimitTime = vector.magnitude / num;
		m_ElapsedMoveBoxTime = 0f;
		if (m_curAudio_1.IsValid())
		{
			m_curAudio_1.Stop();
			m_curAudio_2.Stop();
		}
		m_curAudio_1 = CreateBoxMoveAudio(m_MoveObject1);
		m_curAudio_2 = CreateBoxMoveAudio(m_MoveObject2);
		SetBoxMoveRTPC(m_MoveNum, m_MoveObject1, m_MoveObject2);
		m_curAudio_1.Play();
		m_curAudio_2.Play();
		m_MoveNum++;
		return true;
	}

	private bool MoveBoxAction()
	{
		float num = m_ElapsedMoveBoxTime / m_MoveBoxLimitTime;
		if (num > 1f)
		{
			num = 1f;
		}
		Vector3 normalized = (m_Pos2 - m_Pos1).normalized;
		Vector3 perpendicular = new Vector3(0f - normalized.z, 0f, normalized.x);
		MoveBox(m_MoveObject1, m_Pos1, m_Pos2, num, perpendicular, isRight: true);
		MoveBox(m_MoveObject2, m_Pos2, m_Pos1, num, perpendicular, isRight: false);
		return true;
	}

	private void MoveBoxToFinalPosition()
	{
		if (m_MoveObject1 != null && m_MoveObject2 != null)
		{
			Vector3 normalized = (m_Pos2 - m_Pos1).normalized;
			Vector3 perpendicular = new Vector3(0f - normalized.z, 0f, normalized.x);
			MoveBox(m_MoveObject1, m_Pos1, m_Pos2, 1f, perpendicular, isRight: true);
			MoveBox(m_MoveObject2, m_Pos2, m_Pos1, 1f, perpendicular, isRight: false);
		}
	}

	private void AddBoxInteractive()
	{
		for (int i = 0; i < m_BoxObjectList.Count; i++)
		{
			AddInteractive(m_BoxObjectList.get_Item(i).entityHandle);
		}
	}

	private void AddInteractive(EntityHandle handle)
	{
		WorldInteractCustomData worldInteractCustomData = ClassManager.Get<WorldInteractCustomData>();
		worldInteractCustomData.interactId = 4106;
		worldInteractCustomData.btnName = "藏在这里？";
		worldInteractCustomData.range = m_BoxRange.value;
		worldInteractCustomData.playerAngle = m_InteractiveAngle.value;
		worldInteractCustomData.actionCb = () =>
		{
			SelectBox(handle.entity);
		};
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(handle, worldInteractCustomData.interactId);
		if (worldInteractObject != null)
		{
			worldInteractObject.InitCustomData(worldInteractCustomData);
			m_InteractRidList.Add(worldInteractObject.GetSID());
		}
		else
		{
			ClassManager.Free(worldInteractCustomData);
		}
	}

	private void SelectBox(Entity entity)
	{
		for (int i = 0; i < m_BoxObjectList.Count; i++)
		{
			if (i < m_InteractRidList.Count)
			{
				AzurWorld.InteractMgr.RemoveInteractBySId(m_BoxObjectList.get_Item(i).entityHandle, m_InteractRidList.get_Item(i));
			}
		}
		if (entity is WorldEntity worldEntity)
		{
			PlayableUnitHelper.GetEntityPlayableObject(worldEntity, out var playableObject);
			if (playableObject.id == m_HidBoxId)
			{
				StopUpdateRunning();
				m_SuccOutput.Call(default);
				return;
			}
			m_SelectBoxId = playableObject.id;
		}
		StopUpdateRunning();
		m_FailOutput.Call(default);
	}

	private static AudioSourceWrap CreateBoxMoveAudio(PlayableObject box)
	{
		AudioSourceWrap result = AudioManager.CreateSource("Play_SFX_World_GPO_Puzzle_SCQZ_Solving_Move");
		if (!result.IsValid())
		{
			return default;
		}
		GameObject gameObject = box.entity.transform.gameObject;
		result.SetAudioGameObject(gameObject);
		result.SetPositionTransform(gameObject.transform);
		result.SetEndCallBack(null);
		result.SetAutoRelease(isAutoRelease: true);
		return result;
	}

	private void BuildSpeedRTPCMap()
	{
		List<float> value = m_MoveSpeed.value;
		if (value == null || value.Count == 0)
		{
			m_SpeedRTPCMap = null;
			return;
		}
		m_SpeedRTPCMap = new float[value.Count];
		float num = value.get_Item(0);
		float num2 = value.get_Item(0);
		for (int i = 1; i < value.Count; i++)
		{
			if (value.get_Item(i) < num)
			{
				num = value.get_Item(i);
			}
			if (value.get_Item(i) > num2)
			{
				num2 = value.get_Item(i);
			}
		}
		float num3 = num2 - num;
		for (int j = 0; j < value.Count; j++)
		{
			if (num3 <= 0f)
			{
				m_SpeedRTPCMap[j] = 5f;
			}
			else
			{
				m_SpeedRTPCMap[j] = 1f + (value.get_Item(j) - num) / num3 * 8f;
			}
		}
	}

	private void SetBoxMoveRTPC(int moveIndex, PlayableObject box1, PlayableObject box2)
	{
		if (m_SpeedRTPCMap != null && moveIndex >= 0 && moveIndex < m_SpeedRTPCMap.Length)
		{
			float volume = m_SpeedRTPCMap[moveIndex];
			AudioManager.SetRTPCValue("RTPC_World_GPO_Puzzle_SCQZ", volume, box1.entity?.transform.gameObject);
			AudioManager.SetRTPCValue("RTPC_World_GPO_Puzzle_SCQZ", volume, box2.entity?.transform.gameObject);
		}
	}

	private void ReleaseBoxMoveAudio()
	{
		m_curAudio_1.Stop();
		m_curAudio_1.ManualFree();
		m_curAudio_2.Stop();
		m_curAudio_2.ManualFree();
		m_curAudio_1 = default;
		m_curAudio_2 = default;
	}
}
