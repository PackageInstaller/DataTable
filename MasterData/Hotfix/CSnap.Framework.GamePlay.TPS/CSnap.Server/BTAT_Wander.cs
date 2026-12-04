using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("漫游", 0)]
[Description("随机方向移动")]
[Category("行为树/移动")]
public class BTAT_Wander : BTAT_CharacterNavMeshMovement
{
	[Name("最短漫游距离", 0)]
	public BBParameter<float> MinWanderDistance = 5f;

	[Name("最长漫游距离", 0)]
	public BBParameter<float> MaxWanderDistance = 20f;

	[Name("开启重复", 0)]
	public BBParameter<bool> Repeat = true;

	[Name("最小停顿时间", 0)]
	public BBParameter<float> MinPauseDuration = 0f;

	[Name("最大停顿时间", 0)]
	public BBParameter<float> MaxPauseDuration = 2f;

	private float m_TargetRetries = 5f;

	private float m_CurrentPauseTime;

	private float m_StartPauseTime = -1f;

	protected override void OnExecute()
	{
		base.OnExecute();
		m_StartPauseTime = -1f;
		startSuccess = MoveToDestination(GetWanderLocation());
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (!startSuccess)
		{
			EndAction(success: false);
		}
		else
		{
			if (!HasArrived())
			{
				return;
			}
			if (MaxPauseDuration.value > 0f)
			{
				if (Mathf.Approximately(m_StartPauseTime, -1f))
				{
					m_StartPauseTime = Time.time;
					m_CurrentPauseTime = Random.Range(MinPauseDuration.value, MaxPauseDuration.value);
				}
				if (!(m_StartPauseTime + m_CurrentPauseTime <= Time.time))
				{
					return;
				}
				if (Repeat.value)
				{
					if (MoveToDestination(GetWanderLocation()))
					{
						m_StartPauseTime = -1f;
					}
				}
				else
				{
					EndAction(success: true);
				}
			}
			else if (Repeat.value)
			{
				MoveToDestination(GetWanderLocation());
			}
			else
			{
				EndAction(success: true);
			}
		}
	}

	private Vector3 GetWanderLocation()
	{
		Transform transform = ownerSystemAgent.transform;
		Vector3 forward = transform.forward;
		_ = transform.position;
		Vector3 vector = forward;
		bool flag = false;
		float num = m_TargetRetries;
		Vector3 vector2 = AIUtility.InvalidLocation.ToVector3();
		while (!flag && num > 0f)
		{
			Vector2 insideUnitCircle = Random.insideUnitCircle;
			vector += new Vector3(insideUnitCircle.x, 0f, insideUnitCircle.y);
			vector2 = transform.position + vector.normalized * Random.Range(MinWanderDistance.value, MaxWanderDistance.value);
			flag = SamplePosition(vector2, out var samplePosition);
			if (flag)
			{
				vector2 = samplePosition;
			}
			num--;
		}
		return vector2;
	}
}
