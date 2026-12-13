using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordBGChainController : PrefabControllerBase
{
	private WangZuoParam m_wangZuoParam;

	public GameObject m_chainObj;

	public ParticleSystem m_particleSystem;

	public int EndingId { get; set; }

	private event Action<int> EventOnChainBreakEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		List<GameObject> list = new List<GameObject>(gameObject.GetChildren());
		if (list.Count < 2)
		{
			Debug.LogError("XuanYuanSwordBGChainController.OnBindFiledsCompleted chain in Scene is not correct");
			return;
		}
		m_chainObj = list.get_Item(0);
		List<GameObject> list2 = new List<GameObject>(list.get_Item(1).GetChildren());
		m_particleSystem = list2.get_Item(0).GetComponent<ParticleSystem>();
	}

	public void PlayDisappearEffect(WangZuoParam _1, Action<int> _1)
	{
		m_wangZuoParam = _1;
		EventOnChainBreakEnd = _1;
		StartCoroutine(OnPlayDisappearEffect());
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (m_chainObj != null)
		{
			m_chainObj.SetActiveSafely(_1);
		}
		if (m_particleSystem != null)
		{
			m_particleSystem.SetActiveSafely(_1: false);
		}
	}

	private IEnumerator OnPlayDisappearEffect()
	{
		m_particleSystem.Stop();
		m_particleSystem.SetActiveSafely(_1: true);
		m_particleSystem.Play();
		yield return new WaitForSeconds(m_wangZuoParam.chainDisappearTime);
		m_chainObj.SetActiveSafely(_1: false);
		float num = m_wangZuoParam.chainBreakTime - m_wangZuoParam.chainDisappearTime;
		yield return new WaitForSeconds((num > 0f) ? num : 0f);
		OnPlayDisappearEffectEnd();
	}

	private void OnPlayDisappearEffectEnd()
	{
		SetActive(_1: false);
		if (EventOnChainBreakEnd != null)
		{
			EventOnChainBreakEnd(EndingId);
		}
	}
}
