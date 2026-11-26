using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("家园宠物播放动画", 0)]
[Description("家园宠物播放动画")]
public class HomePetPlayAnimation : HomeUpdateBaseAction
{
	public enum EExitType
	{
		[InspectorName("动画播完")]
		AniEnd,
		[InspectorName("最小播放时间")]
		MinTime,
		[InspectorName("退出条件为true")]
		ExitConditionTrue,
		[InspectorName("退出条件为false")]
		ExitConditionFalse
	}

	[Name("动画名", 0)]
	public BBParameter<string> animName;

	[Name("动画过度时间", 0)]
	public BBParameter<float> crossfadeTime = 0.25f;

	[Name("退出类型", 0)]
	public EExitType exitType;

	[Name("最小播放时间", 0)]
	[ShowIf("exitType", 1, false)]
	public BBParameter<float> minTime = 0f;

	[Name("退出条件", 0)]
	[ShowIf("canShowExitCondition", 1, false)]
	public BBParameter<bool> exitCondition = false;

	[Name("等待动画结束", 0)]
	public bool waitAnimationEnd = true;

	private float m_passTime;

	private float m_exitTime;

	private string m_curAnimName;

	private float m_curAnimLength;

	protected override string info => $"播放动画 [{animName}]";

	private int canShowExitCondition
	{
		get
		{
			if (exitType != EExitType.ExitConditionTrue && exitType != EExitType.ExitConditionFalse)
			{
				return 0;
			}
			return 1;
		}
	}

	protected override EStartStatus OnStart()
	{
		if (string.IsNullOrEmpty(animName.value) || !entity.GetEntity<AliveEntity>().data.animator)
		{
			return EStartStatus.Failure;
		}
		string value = animName.value;
		if (string.Equals(value, m_curAnimName))
		{
			return EStartStatus.Failure;
		}
		m_curAnimName = value;
		if (crossfadeTime.value > 0f)
		{
			entity.GetEntity<AliveEntity>().CrossFade(value, crossfadeTime.value);
		}
		else
		{
			entity.GetEntity<AliveEntity>().Play(value);
		}
		float? stateLength = entity.GetEntity<AliveEntity>().data.animator.GetStateLength(value);
		if (stateLength.HasValue)
		{
			m_curAnimLength = stateLength.Value;
		}
		else
		{
			m_curAnimLength = 0.01f;
		}
		if (exitType == EExitType.AniEnd)
		{
			m_exitTime = m_curAnimLength;
		}
		else if (exitType == EExitType.MinTime)
		{
			m_exitTime = Mathf.Ceil(minTime.value / m_curAnimLength) * m_curAnimLength;
		}
		else if (exitType == EExitType.ExitConditionTrue || exitType == EExitType.ExitConditionFalse)
		{
			m_exitTime = 0f;
		}
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		m_passTime += deltaTime;
		bool flag = false;
		if (exitType == EExitType.AniEnd)
		{
			flag = true;
		}
		else if (exitType == EExitType.MinTime)
		{
			flag = true;
		}
		else if (exitType == EExitType.ExitConditionTrue)
		{
			if (exitCondition.value)
			{
				if (Mathf.Approximately(m_exitTime, 0f))
				{
					m_exitTime = Mathf.Ceil(m_passTime / m_curAnimLength) * m_curAnimLength;
				}
				flag = true;
			}
		}
		else if (exitType == EExitType.ExitConditionFalse && !exitCondition.value)
		{
			if (Mathf.Approximately(m_exitTime, 0f))
			{
				m_exitTime = Mathf.Ceil(m_passTime / m_curAnimLength) * m_curAnimLength;
			}
			flag = true;
		}
		if (flag && m_passTime >= m_exitTime)
		{
			OnEndPlay();
			return true;
		}
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		m_passTime = 0f;
		m_exitTime = 0f;
		m_curAnimName = string.Empty;
		m_curAnimLength = 0f;
	}
}
