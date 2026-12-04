using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class BattlePVPLeftTimePanelController : APanelController
{
	public List<ModeOffset> m_ModeOffset;

	[SerializeField]
	private TimeNode m_DefaultNode;

	[SerializeField]
	private List<TimeNode> m_TimeNodes = new List<TimeNode>();

	private HashSet<int> m_TriggeredOneTimeAnimations = new HashSet<int>();

	[SerializeField]
	private Animation m_Anim;

	private MonoBattlePVPLeftTimePanelController monoData;

	private int m_TimeTxtId;

	private bool m_UseMMSSFFF;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	[SerializeField]
	private int currentStateIndex = -1;

	[SerializeField]
	private int lastNonDefaultStateIndex = -1;

	private int lastPeriodicAnimationTime;

	[SerializeField]
	private TimeNode currentNode;

	private int FrontSeconds;

	protected override void OnOpen()
	{
		if (m_ModeOffset != null && m_ModeOffset.Count > 0)
		{
			int modeId = LevelUtils.GetModeId(MonoSingleton<UIViewManager>.Instance.GetWorld());
			foreach (ModeOffset item in m_ModeOffset)
			{
				if (item.modeId == modeId)
				{
					Vector3 localPosition = monoData.transOffset.localPosition;
					localPosition.y += item.offset;
					monoData.transOffset.localPosition = localPosition;
					break;
				}
			}
		}
		m_TriggeredOneTimeAnimations.Clear();
		m_TimeNodes.Sort((TimeNode a, TimeNode b) => b.threshold.CompareTo(a.threshold));
		InitializeAnimationLengths();
		AddUpdate();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		RemoveUpdate();
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("BattlePVPLeftTimePanelController");
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void AnimOver()
	{
		if (currentNode != null)
		{
			currentNode.animationCompleted = true;
		}
	}

	protected override void OnUpdate()
	{
		UpdateTime();
	}

	private void InitializeAnimationLengths()
	{
		if (m_Anim == null)
		{
			Debug.LogError("Animation component is not assigned!");
			return;
		}
		foreach (TimeNode timeNode in m_TimeNodes)
		{
			if (!string.IsNullOrEmpty(timeNode.animationName))
			{
				AnimationClip clip = m_Anim.GetClip(timeNode.animationName);
				if (clip != null)
				{
					timeNode.animationLength = clip.length;
					timeNode.hasAnimation = true;
				}
				else
				{
					timeNode.hasAnimation = false;
					Debug.LogWarning("Animation clip '" + timeNode.animationName + "' not found!");
				}
			}
		}
	}

	protected void UpdateTime()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.CheckBeforeInprogressPhase(world))
		{
			Hide();
			return;
		}
		if (!LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchRoundInProgress))
		{
			CloseSelf();
			return;
		}
		float num = LevelUtils.GetMatchPhaseEndTime(world) - world.CommandFrameTime;
		if (num < 0f)
		{
			CloseSelf();
			return;
		}
		Show();
		SetTime(num);
	}

	private void SetTime(float seconds)
	{
		int num = Mathf.FloorToInt(seconds);
		currentNode = null;
		bool flag = false;
		for (int i = ((lastNonDefaultStateIndex != -1) ? lastNonDefaultStateIndex : 0); i < m_TimeNodes.Count; i++)
		{
			TimeNode timeNode = m_TimeNodes.get_Item(i);
			if (num > timeNode.threshold)
			{
				continue;
			}
			if (timeNode.animationStartTime > 0f && Time.time - timeNode.animationStartTime >= timeNode.animationLength)
			{
				timeNode.animationCompleted = true;
			}
			int num2 = i + 1;
			if (num2 < m_TimeNodes.Count)
			{
				TimeNode timeNode2 = m_TimeNodes.get_Item(num2);
				if ((!timeNode.hasAnimation || (timeNode.animationStartTime <= 0f && timeNode.threshold != timeNode2.threshold) || timeNode.animationCompleted) && num < timeNode2.threshold)
				{
					continue;
				}
			}
			if (timeNode.animationTriggerType == AnimationTriggerType.OnceAndEnd && timeNode.animationCompleted)
			{
				continue;
			}
			currentNode = timeNode;
			lastNonDefaultStateIndex = i;
			if (i != currentStateIndex)
			{
				currentStateIndex = i;
				flag = true;
			}
			if (!timeNode.hasAnimation)
			{
				continue;
			}
			switch (timeNode.animationTriggerType)
			{
			case AnimationTriggerType.Once:
			case AnimationTriggerType.OnceAndEnd:
				if (timeNode.animationStartTime <= 0f)
				{
					PlayAnimation(timeNode);
				}
				break;
			case AnimationTriggerType.Periodic:
				if (flag)
				{
					FrontSeconds = num;
					PlayAnimation(timeNode);
					lastPeriodicAnimationTime = num;
				}
				else if (FrontSeconds != num)
				{
					int num3 = lastPeriodicAnimationTime - num;
					FrontSeconds = num;
					if (num3 >= timeNode.animationInterval)
					{
						PlayAnimation(timeNode);
						lastPeriodicAnimationTime = num;
					}
				}
				break;
			}
			break;
		}
		if (currentNode == null)
		{
			currentNode = m_DefaultNode;
			currentStateIndex = -1;
		}
		if (currentNode != null)
		{
			monoData.txtTime.color = currentNode.textColor;
			SetText(currentNode.txtId, currentNode.useFFF, seconds);
		}
	}

	private void PlayAnimation(TimeNode node)
	{
		if (m_Anim != null && !string.IsNullOrEmpty(node.animationName))
		{
			m_Anim.get_Item(node.animationName).time = 0f;
			m_Anim.Play(node.animationName);
			if (node.animationStartTime <= 0f)
			{
				node.animationStartTime = Time.time;
			}
		}
		else
		{
			Debug.LogWarning("Cannot play animation: " + node.animationName);
		}
	}

	private void SetText(ulong txtId, bool useFFF, float time)
	{
		if (txtId != 0)
		{
			monoData.txtTime.SetText(txtId, useFFF ? Util.SecondsToMMSSFFF(time) : Util.SecondsToMMSS(Mathf.FloorToInt(time)));
		}
		else
		{
			monoData.txtTime.SetText(useFFF ? Util.SecondsToMMSSFFF(time) : Util.SecondsToMMSS(Mathf.FloorToInt(time)));
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattlePVPLeftTimePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
