using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(LList))]
public class LListAnim : MonoBehaviour
{
	public float cellDelay;

	public float globalDelay;

	public string showAnim;

	public string hideAnim;

	private LList m_List;

	private HashSet<int> m_AnimatingItems = new HashSet<int>();

	private Dictionary<int, Coroutine> m_CoroutineDict = new Dictionary<int, Coroutine>();

	private void Awake()
	{
		m_List = GetComponent<LList>();
	}

	private void OnEnable()
	{
		LList list = m_List;
		list.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(list.onAddHandler, new Action<GameObject, int, bool>(CellOnUse));
		LList list2 = m_List;
		list2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(list2.onDeleteHandler, new Action<GameObject, int, bool>(CellOnUnuse));
	}

	private void OnDisable()
	{
		LList list = m_List;
		list.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(list.onAddHandler, new Action<GameObject, int, bool>(CellOnUse));
		LList list2 = m_List;
		list2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Remove(list2.onDeleteHandler, new Action<GameObject, int, bool>(CellOnUnuse));
		foreach (KeyValuePair<int, Coroutine> item in m_CoroutineDict)
		{
			StopCoroutine(item.Value);
		}
		m_CoroutineDict.Clear();
		m_AnimatingItems.Clear();
	}

	private void CellOnUse(GameObject cell, int id, bool isAnim)
	{
		if (!isAnim || string.IsNullOrEmpty(showAnim))
		{
			return;
		}
		Animation component = cell.GetComponent<Animation>();
		if (!component || !component.enabled)
		{
			return;
		}
		if (m_CoroutineDict.TryGetValue(id, out var value))
		{
			StopCoroutine(value);
			m_CoroutineDict.Remove(id);
			m_AnimatingItems.Remove(id);
		}
		m_AnimatingItems.Add(id);
		int count = m_AnimatingItems.Count;
		if (!string.IsNullOrEmpty(hideAnim))
		{
			AnimationState animationState = component.get_Item(hideAnim);
			component.Play(hideAnim);
			animationState.time = animationState.length;
			component.Sample();
			if (!component.isPlaying)
			{
				component.Stop();
			}
		}
		int num = count - 1;
		float delay = cellDelay * (float)num + globalDelay;
		m_CoroutineDict.set_Item(id, StartCoroutine(PlayAnim(component, id, delay)));
	}

	private void CellOnUnuse(GameObject cell, int id, bool isAnim)
	{
		if (!isAnim)
		{
			return;
		}
		if (!string.IsNullOrEmpty(hideAnim))
		{
			LAnimation component = cell.GetComponent<LAnimation>();
			if ((bool)component && component.enabled)
			{
				component.playAnimation = hideAnim;
			}
		}
		if (m_CoroutineDict.TryGetValue(id, out var value))
		{
			StopCoroutine(value);
			m_CoroutineDict.Remove(id);
		}
		m_AnimatingItems.Remove(id);
	}

	private IEnumerator PlayAnim(Animation anim, int id, float delay)
	{
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		AnimationState animationState = anim.get_Item(showAnim);
		if ((bool)animationState)
		{
			animationState.time = 0f;
			float speed = 1f;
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
		m_AnimatingItems.Remove(id);
		m_CoroutineDict.Remove(id);
	}
}
