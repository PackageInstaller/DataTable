using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiStoryPlayerUIController : UIControllerBase
{
	public RectTransform m_goCacheRoot;

	public RectTransform m_actorRoot;

	private SpineActor m_currActor;

	private Dictionary<string, SpineActor> m_actorCache = new Dictionary<string, SpineActor>();

	public SpineActor actor => m_currActor;

	public string actorName
	{
		get
		{
			if (!(m_currActor != null))
			{
				return string.Empty;
			}
			return m_currActor.name;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		m_currActor = null;
		foreach (KeyValuePair<string, SpineActor> item in m_actorCache)
		{
			item.Value.Clear();
		}
		m_actorCache.Clear();
		base.Clear();
	}

	public void ChangeActor(string _1, RectTransform _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryPlayerUIController ChangeActor Error. actorName is null");
			return;
		}
		if (_1 == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryPlayerUIController ChangeActor Error. parent is null");
			return;
		}
		m_actorRoot = _1;
		if (m_currActor == null || m_currActor.name != _1)
		{
			if (m_currActor != null)
			{
				m_currActor.transform.SetParent(m_goCacheRoot);
			}
			m_currActor = LoadActor(_1);
		}
		if (m_currActor != null && m_currActor.transform.parent != m_actorRoot)
		{
			m_currActor.transform.SetParent(m_actorRoot);
			(m_currActor.transform as RectTransform).anchorMin = new Vector2(0f, 0.5f);
			(m_currActor.transform as RectTransform).anchorMax = new Vector2(0f, 0.5f);
			m_currActor.transform.localRotation = Quaternion.identity;
		}
	}

	public void SetPos(Vector2 _1, int _1)
	{
		if (!(m_currActor == null))
		{
			m_currActor.transform.localPosition = _1;
			m_currActor.transform.SetLocalScaleX(-_1);
		}
	}

	public Vector2 GetPos()
	{
		if (m_currActor == null)
		{
			return Vector3.zero;
		}
		return m_currActor.transform.localPosition;
	}

	public int GetDirection()
	{
		if (m_currActor == null)
		{
			return 1;
		}
		if (!(m_currActor.transform.localScale.x < 0f))
		{
			return -1;
		}
		return 1;
	}

	public void PlayAnim(string _1, bool _1 = true, Action _1 = null)
	{
		m_currActor.Play(_1, 0.2f, _1, _1);
	}

	private SpineActor LoadActor(string _1)
	{
		SpineActor value = null;
		if (m_actorCache.TryGetValue(_1, out value))
		{
			return value;
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(_1);
		if (gameObject == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryPlayerUIController LoadActor failed. actorName={0}", _1);
			return null;
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, m_goCacheRoot);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localRotation = Quaternion.identity;
		gameObject2.name = _1;
		value = gameObject2.GetComponent<SpineActor>();
		value.Init();
		m_actorCache.set_Item(_1, value);
		return value;
	}
}
