using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FestivalShiTangSceneController : UIControllerBase
{
	private Dictionary<string, GameObject> m_actorRootDic = new Dictionary<string, GameObject>();

	private Dictionary<int, FestivalShiTangSceneActorController> m_actorsDic = new Dictionary<int, FestivalShiTangSceneActorController>();

	private CustomFlexibleCamera m_customCamera;

	private Action m_effectEndCb;

	public override void Clear()
	{
		base.Clear();
		DespawnActors();
	}

	public void InitLayer(UnitySceneLayer p1)
	{
		GameObject gameObject = p1.UnitySceneRootObjs.Find((GameObject gameObject3) => string.Equals(gameObject3.name, "CampMapCinemachineCamera", StringComparison.OrdinalIgnoreCase));
		if (null != gameObject)
		{
			m_customCamera = new CustomFlexibleCamera(gameObject.gameObject, p2: false);
		}
		m_actorRootDic.Clear();
		GameObject gameObject2 = p1.UnitySceneRootObjs.Find((GameObject gameObject3) => string.Equals(gameObject3.name, "CampConfig", StringComparison.OrdinalIgnoreCase));
		if (null != gameObject2)
		{
			for (int num = 0; num < gameObject2.transform.childCount; num++)
			{
				Transform child = gameObject2.transform.GetChild(num);
				m_actorRootDic.set_Item(child.name, child.gameObject);
			}
		}
	}

	public void ShowEffect(ConfigDataUnrealSeaInfo p1, Action p2)
	{
		ConfigDataFestiveShiTang configDataFestiveShiTang = ((p1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataFestiveShiTang(p1.ID));
		if (configDataFestiveShiTang == null)
		{
			p2?.Invoke();
			return;
		}
		foreach (ShenMoActorInfo actor in configDataFestiveShiTang.ActorList)
		{
			int actorId = actor.ActorId;
			GameObject gameObject = (m_actorRootDic.ContainsKey(actor.PosName) ? m_actorRootDic.get_Item(actor.PosName) : null);
			if (!(null == gameObject))
			{
				m_actorsDic.set_Item(actorId, new FestivalShiTangSceneActorController(actor, gameObject.transform));
			}
		}
		m_effectEndCb = p2;
		StartCoroutine(StartPlayEffect());
	}

	private IEnumerator StartPlayEffect()
	{
		float fadeDelta = 0f;
		float fadeTotal = 0.5f;
		float startAlpha = 0.5f;
		float endAlpha = 1f;
		foreach (KeyValuePair<int, FestivalShiTangSceneActorController> item in m_actorsDic)
		{
			item.Value.SetAlpha(startAlpha);
		}
		float num = 0f;
		foreach (KeyValuePair<int, FestivalShiTangSceneActorController> item2 in m_actorsDic)
		{
			num = Mathf.Max(num, item2.Value.PlayAnimation());
		}
		float animEndTime = Time.realtimeSinceStartup + num;
		while (fadeDelta <= fadeTotal)
		{
			fadeDelta += Time.deltaTime;
			float alpha = Mathf.Lerp(startAlpha, endAlpha, fadeDelta / fadeTotal);
			foreach (KeyValuePair<int, FestivalShiTangSceneActorController> item3 in m_actorsDic)
			{
				item3.Value.SetAlpha(alpha);
			}
			yield return null;
		}
		while (animEndTime > Time.realtimeSinceStartup)
		{
			yield return null;
		}
		if (m_effectEndCb != null)
		{
			Action effectEndCb = m_effectEndCb;
			m_effectEndCb = null;
			effectEndCb();
		}
		yield return null;
	}

	public void DespawnActors()
	{
		foreach (KeyValuePair<int, FestivalShiTangSceneActorController> item in m_actorsDic)
		{
			item.Value.DespawnActor();
		}
		m_actorsDic.Clear();
	}

	private void Update()
	{
		if (m_customCamera != null)
		{
			m_customCamera.Tick(Time.deltaTime);
		}
	}
}
