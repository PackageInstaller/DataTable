using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using Spine.Unity;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapPlayerUIController : UIControllerBase
{
	private GDTribulationMapUIController m_ownerCtrl;

	private bool m_isMoving;

	private float m_time;

	private bool m_isWaitTeleport;

	private Queue<Vector3> m_pathPosList = new Queue<Vector3>();

	[AutoBind("./menpaiqizi_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public SkeletonGraphic m_spine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_teleportStateCtrl;

	public int StandIndex { get; set; }

	public bool IsMoving => m_isMoving;

	private event Action EventOnPlayEnd;

	public void Init(GDTribulationMapUIController p1)
	{
		m_ownerCtrl = p1;
		m_spine.Initialize(overwrite: false);
		m_spine.AnimationState.SetAnimation(0, "idle", loop: true);
	}

	public void SetPosition(Vector3 p1)
	{
		gameObject.transform.localPosition = p1;
	}

	public void StopMove()
	{
		StopCoroutine(PlayMoveCoroutine());
		m_isMoving = false;
		m_pathPosList.Clear();
		m_spine.AnimationState.SetAnimation(0, "idle", loop: true);
	}

	public void PlayMove(List<Vector3> p1, Action p2 = null)
	{
		if (m_isMoving)
		{
			m_pathPosList.Clear();
			{
				foreach (Vector3 item in p1)
				{
					m_pathPosList.Enqueue(item);
				}
				return;
			}
		}
		StopCoroutine(PlayMoveCoroutine());
		if (p1 == null || p1.Count == 0)
		{
			p2?.Invoke();
			return;
		}
		if (p1.Count == 1)
		{
			SetPosition(p1.get_Item(0));
			p2?.Invoke();
		}
		EventOnPlayEnd += p2;
		m_pathPosList.Clear();
		foreach (Vector3 item2 in p1)
		{
			m_pathPosList.Enqueue(item2);
		}
		StartCoroutine(PlayMoveCoroutine());
	}

	private IEnumerator PlayMoveCoroutine()
	{
		m_isMoving = true;
		bool isFastMove = m_pathPosList.Count > 2;
		Vector3 startPos = m_pathPosList.Dequeue();
		Vector3 endPos = m_pathPosList.Peek();
		StandIndex = m_ownerCtrl.GetPathIndexByPathPos(endPos);
		while (1 <= m_pathPosList.Count)
		{
			m_time = 0f;
			JianghuStoryMapPathPointParam.MoveType moveTypeByPathPos = m_ownerCtrl.GetMoveTypeByPathPos(startPos, endPos);
			string text;
			if (moveTypeByPathPos == JianghuStoryMapPathPointParam.MoveType.Teleport)
			{
				text = "move";
			}
			else
			{
				text = (isFastMove ? "move1" : "move");
			}
			if (m_spine.AnimationState.Tracks.Items[0].Animation.Name != text)
			{
				m_spine.AnimationState.SetAnimation(0, text, loop: true);
			}
			if (moveTypeByPathPos == JianghuStoryMapPathPointParam.MoveType.Teleport)
			{
				if (m_teleportStateCtrl != null)
				{
					m_isWaitTeleport = true;
					PlayTeleportEffect(endPos);
					while (m_isWaitTeleport)
					{
						if (!m_isMoving)
						{
							yield break;
						}
						yield return null;
					}
				}
				else
				{
					SetPosition(endPos);
				}
			}
			else
			{
				while (m_time < 0.5f)
				{
					if (!m_isMoving)
					{
						yield break;
					}
					m_time += Time.deltaTime;
					float t = Mathf.Lerp(0f, 1f, m_time / 0.5f);
					SetPosition(new Vector3
					{
						x = Mathf.Lerp(startPos.x, endPos.x, t),
						y = Mathf.Lerp(startPos.y, endPos.y, t),
						z = Mathf.Lerp(startPos.z, endPos.z, t)
					});
					yield return null;
				}
			}
			startPos = m_pathPosList.Dequeue();
			endPos = ((m_pathPosList.Count > 0) ? m_pathPosList.Peek() : endPos);
			StandIndex = m_ownerCtrl.GetPathIndexByPathPos(endPos);
		}
		m_isMoving = false;
		m_spine.AnimationState.SetAnimation(0, "idle", loop: true);
		if (EventOnPlayEnd != null)
		{
			EventOnPlayEnd();
			EventOnPlayEnd = null;
		}
	}

	private void PlayTeleportEffect(Vector3 p1)
	{
		m_teleportStateCtrl.SetToUIStateExtra("Disappear", p2: false, p3: true, (bool flag) =>
		{
			SetPosition(p1);
			m_teleportStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag2) =>
			{
				m_isWaitTeleport = false;
			});
		});
	}
}
