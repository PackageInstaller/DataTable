using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("躲猫猫箱子移动", 0)]
[Category("世界/玩法")]
[Description("执行箱子移动动画")]
public class HideAndSeekMoveBoxNode : WorldUpdatableFlowNode
{
	public AnimationCurve curve;

	private ValueInput<List<int>> m_BoxIdList;

	private ValueInput<List<Vector2Int>> m_MoveBoxIndexList;

	private ValueInput<string> m_MoveSpeed;

	private ValueInput<float> m_OffsetDistance;

	private FlowOutput m_MoveEndOutput;

	private Flow m_flow;

	private List<int> m_BoxIdListInternal;

	private List<Vector2Int> m_MoveBoxIndexListInternal;

	private List<float> m_MoveSpeedList = new List<float>();

	private PlayableObject m_MoveObject1;

	private PlayableObject m_MoveObject2;

	private float m_MoveBoxLimitTime;

	private float m_ElapsedMoveBoxTime;

	private Vector3 m_Pos1;

	private Vector3 m_Pos2;

	private int m_MoveNum;

	protected override void RegisterPorts()
	{
		m_MoveEndOutput = AddFlowOutput("移动结束");
		m_BoxIdList = AddValueInput<List<int>>("箱子ID列表");
		m_MoveBoxIndexList = AddValueInput<List<Vector2Int>>("箱子移动序列");
		m_MoveSpeed = AddValueInput<string>("每次箱子移动的速度(用|分隔，如:1|2|3)");
		m_OffsetDistance = AddValueInput<float>("偏移距离");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		m_flow = flow;
		m_MoveNum = 0;
		m_ElapsedMoveBoxTime = 0f;
		m_MoveBoxIndexListInternal = new List<Vector2Int>(m_MoveBoxIndexList.value);
		m_BoxIdListInternal = new List<int>(m_BoxIdList.value);
		ParseMoveSpeed();
		if (!GetMoveBoxPos())
		{
			m_MoveEndOutput.Call(flow);
		}
		else
		{
			StartUpdateRunning();
		}
	}

	private void ParseMoveSpeed()
	{
		m_MoveSpeedList.Clear();
		string text = m_MoveSpeed.value;
		if (string.IsNullOrEmpty(text))
		{
			text = "1|2|3";
		}
		string[] array = text.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (float.TryParse(array[i].Trim(), out var result))
			{
				m_MoveSpeedList.Add(result);
			}
		}
		if (m_MoveSpeedList.Count == 0)
		{
			m_MoveSpeedList.Add(1f);
			m_MoveSpeedList.Add(2f);
			m_MoveSpeedList.Add(3f);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_ElapsedMoveBoxTime >= m_MoveBoxLimitTime)
		{
			MoveBoxToFinalPosition();
			if (!GetMoveBoxPos())
			{
				OpenMoveEffect(m_MoveObject1, isShow: false);
				OpenMoveEffect(m_MoveObject2, isShow: false);
				StopUpdateRunning();
				m_MoveEndOutput.Call(m_flow);
			}
			else
			{
				m_ElapsedMoveBoxTime = 0f;
			}
		}
		else
		{
			MoveBoxAction();
			m_ElapsedMoveBoxTime += deltaTime;
		}
	}

	protected override void OnStop()
	{
		m_MoveObject1 = null;
		m_MoveObject2 = null;
		m_MoveBoxLimitTime = 0f;
		m_ElapsedMoveBoxTime = 0f;
		m_MoveNum = 0;
		StopUpdateRunning();
	}

	private void GetMoveBox(out PlayableObject value1, out PlayableObject value2)
	{
		if (m_MoveBoxIndexListInternal.Count > 0)
		{
			Vector2Int vector2Int = m_MoveBoxIndexListInternal.get_Item(0);
			int id = m_BoxIdListInternal.get_Item(vector2Int.x);
			int id2 = m_BoxIdListInternal.get_Item(vector2Int.y);
			value1 = GetPlayableById(id);
			value2 = GetPlayableById(id2);
			m_MoveBoxIndexListInternal.RemoveAt(0);
		}
		else
		{
			value1 = null;
			value2 = null;
		}
	}

	private PlayableObject GetPlayableById(int id)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObject(id);
	}

	private void MoveBox(PlayableObject moveObject, Vector3 startPos, Vector3 endPos, float progress, Vector3 perpendicular, bool isRight)
	{
		Vector3 vector = Vector3.Lerp(startPos, endPos, progress);
		float num = curve.Evaluate(progress) * m_OffsetDistance.value;
		if (isRight)
		{
			moveObject.entity.SetPosition(vector + perpendicular * num);
		}
		else
		{
			moveObject.entity.SetPosition(vector - perpendicular * num);
		}
	}

	private bool GetMoveBoxPos()
	{
		if (m_MoveNum >= m_MoveSpeedList.Count)
		{
			return false;
		}
		GetMoveBox(out m_MoveObject1, out m_MoveObject2);
		if (m_MoveObject1 == null || m_MoveObject2 == null)
		{
			return false;
		}
		OpenMoveEffect(m_MoveObject1, isShow: true);
		OpenMoveEffect(m_MoveObject2, isShow: true);
		m_Pos1 = m_MoveObject1.entity.worldData.GetPosition();
		m_Pos2 = m_MoveObject2.entity.worldData.GetPosition();
		Vector3 vector = m_Pos2 - m_Pos1;
		float num = m_MoveSpeedList.get_Item(m_MoveNum);
		m_MoveBoxLimitTime = vector.magnitude / num;
		m_ElapsedMoveBoxTime = 0f;
		m_MoveNum++;
		return true;
	}

	private void OpenMoveEffect(PlayableObject playableObject, bool isShow)
	{
		if (playableObject != null && playableObject.entity != null)
		{
			playableObject.entity.model.Get<EffectControl>("pre_umi_01_move").gameObject.SetActive(isShow);
		}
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
			OpenMoveEffect(m_MoveObject1, isShow: false);
			OpenMoveEffect(m_MoveObject2, isShow: false);
		}
	}
}
