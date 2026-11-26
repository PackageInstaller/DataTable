using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(LScrollRect))]
public class LScrollRectAnim : MonoBehaviour
{
	public float rowDelay;

	public float colDelay;

	public float globalDelay;

	public bool onlyInReloading;

	public bool forceCompleteOnDisable;

	public string showAnim;

	public string hideAnim;

	private LScrollRect m_ScrollRect;

	private HashSet<int> m_AnimatingItems = new HashSet<int>();

	private Dictionary<int, Coroutine> m_CoroutineDict = new Dictionary<int, Coroutine>();

	private Dictionary<int, LTableViewCell> m_AnimatingCellDict = new Dictionary<int, LTableViewCell>();

	public bool HasUnfinishedAnimation
	{
		get
		{
			if (m_AnimatingItems.Count > 0)
			{
				return true;
			}
			IReadOnlyList<LTableViewCell> usingCells = m_ScrollRect.usingCells;
			for (int i = 0; i < usingCells.Count; i++)
			{
				Animation animation = usingCells.get_Item(i).Animation;
				if ((bool)animation && animation.IsPlaying(showAnim))
				{
					return true;
				}
			}
			return false;
		}
	}

	private void Awake()
	{
		m_ScrollRect = GetComponent<LScrollRect>();
		LScrollRect scrollRect = m_ScrollRect;
		scrollRect.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(scrollRect.cellOnUseDelegate, new CellOnUseDelegate(CellOnUse));
		LScrollRect scrollRect2 = m_ScrollRect;
		scrollRect2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(scrollRect2.cellOnUnuseDelegate, new CellOnUnUseDelegate(CellOnUnuse));
	}

	private void OnDisable()
	{
		if (forceCompleteOnDisable && !string.IsNullOrEmpty(showAnim))
		{
			foreach (KeyValuePair<int, LTableViewCell> item in m_AnimatingCellDict)
			{
				LTableViewCell value = item.Value;
				if (value == null)
				{
					continue;
				}
				Animation animation = value.Animation;
				if (!animation || !animation.enabled)
				{
					continue;
				}
				AnimationState animationState = animation.get_Item(showAnim);
				if ((bool)animationState)
				{
					animation.Play(showAnim);
					animationState.time = animationState.length;
					animation.Sample();
					if (!animation.isPlaying)
					{
						animation.Stop();
					}
				}
			}
		}
		foreach (KeyValuePair<int, Coroutine> item2 in m_CoroutineDict)
		{
			StopCoroutine(item2.Value);
		}
		m_CoroutineDict.Clear();
		m_AnimatingItems.Clear();
		m_AnimatingCellDict.Clear();
	}

	private void OnDestroy()
	{
		LScrollRect scrollRect = m_ScrollRect;
		scrollRect.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(scrollRect.cellOnUseDelegate, new CellOnUseDelegate(CellOnUse));
		LScrollRect scrollRect2 = m_ScrollRect;
		scrollRect2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Remove(scrollRect2.cellOnUnuseDelegate, new CellOnUnUseDelegate(CellOnUnuse));
		foreach (KeyValuePair<int, Coroutine> item in m_CoroutineDict)
		{
			StopCoroutine(item.Value);
		}
		m_CoroutineDict.Clear();
		m_AnimatingItems.Clear();
	}

	private void CellOnUse(LTableViewCell cell, bool isStart, bool inReloading)
	{
		if (string.IsNullOrEmpty(showAnim))
		{
			return;
		}
		Animation animation = cell.Animation;
		if (!animation || !animation.enabled)
		{
			return;
		}
		if (m_CoroutineDict.TryGetValue(cell.id, out var value))
		{
			StopCoroutine(value);
			m_CoroutineDict.Remove(cell.id);
			m_AnimatingItems.Remove(cell.id);
		}
		m_AnimatingItems.Add(cell.id);
		m_AnimatingCellDict.set_Item(cell.id, cell);
		int count = m_AnimatingItems.Count;
		int contentConstraintCount = m_ScrollRect.contentConstraintCount;
		if (!string.IsNullOrEmpty(hideAnim))
		{
			AnimationState animationState = animation.get_Item(hideAnim);
			animation.Play(hideAnim);
			animationState.time = animationState.length;
			animation.Sample();
			if (!animation.isPlaying)
			{
				animation.Stop();
			}
		}
		int num = ((count % contentConstraintCount == 0) ? contentConstraintCount : (count % contentConstraintCount));
		int num2 = (count - 1) / contentConstraintCount;
		int num3 = (isStart ? (contentConstraintCount - num) : num);
		bool flag = onlyInReloading && !inReloading;
		float delay = (flag ? 0f : (rowDelay * (float)num2 + (float)num3 * colDelay + globalDelay));
		m_CoroutineDict.set_Item(cell.id, StartCoroutine(PlayAnim(cell, animation, delay, flag)));
	}

	private void CellOnUnuse(LTableViewCell cell)
	{
		if (m_CoroutineDict.TryGetValue(cell.id, out var value))
		{
			StopCoroutine(value);
			m_CoroutineDict.Remove(cell.id);
		}
		m_AnimatingItems.Remove(cell.id);
		m_AnimatingCellDict.Remove(cell.id);
	}

	private IEnumerator PlayAnim(LTableViewCell cell, Animation anim, float delay, bool instantly)
	{
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		AnimationState animationState = anim.get_Item(showAnim);
		if ((bool)animationState)
		{
			float speed = (instantly ? 99999f : 1f);
			animationState.speed = speed;
			anim.Play(showAnim);
			if (delay <= 0f)
			{
				anim.Sample();
			}
		}
		if (delay <= 0f)
		{
			yield return null;
		}
		m_AnimatingItems.Remove(cell.id);
		m_CoroutineDict.Remove(cell.id);
		m_AnimatingCellDict.Remove(cell.id);
	}
}
