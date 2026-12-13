using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CookingGameIngredientUIController : UIControllerBase
{
	private SpineActor m_spineActor;

	private SkeletonGraphic m_graphic;

	private Vector3 m_speed;

	private int m_speedCoefficient;

	private IngredientType m_type;

	private int m_id;

	private bool m_isCollected;

	[AutoBind("./MonsterDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void InitCtrl(int _1, int _1, IngredientType _1, GameObject _1, Vector3 _1, Location _1)
	{
		m_id = _1;
		m_speedCoefficient = _1;
		m_type = _1;
		m_speed = MiniGameUtility.GetRandomizedSpeed(_1);
		m_isCollected = false;
		gameObject.SetParent(_1);
		gameObject.transform.localPosition = MiniGameUtility.GetRandomizedStartPosition(_1);
		Vector3 localPosition = gameObject.transform.localPosition;
		localPosition.z = 0f;
		gameObject.transform.localPosition = localPosition;
	}

	public void SetSpineObj(GameObjectPool.PoolObjHolder _1)
	{
		GameObject obj = _1.obj;
		obj.SetParent(m_monsterDummy);
		obj.transform.localPosition = Vector3.zero;
		m_spineActor = obj.GetComponent<SpineActor>();
		m_graphic = obj.GetComponent<SkeletonGraphic>();
		m_spineActor.Init();
		m_spineActor.Play("idle", 0f, false);
	}

	public void DeltaMove(float _1)
	{
		float num = _1 * (float)(m_speedCoefficient / 10);
		m_speed.y += Physics.gravity.y * num;
		float x = m_speed.x * num;
		float y = m_speed.y * num + 0.5f * Physics.gravity.y * Mathf.Pow(num, 2f);
		gameObject.transform.localPosition += new Vector3(x, y, 0f);
	}

	public bool IsCollected()
	{
		return m_isCollected;
	}

	public bool IsArrived()
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		if (uiSceneGroup1Camera.ViewportToWorldPoint(new Vector3(0.5f, 0f, 0f - uiSceneGroup1Camera.transform.position.z)).y - gameObject.transform.position.y >= 0f)
		{
			return m_speed.y < 0f;
		}
		return false;
	}

	public void TappedByPlayer(int _1)
	{
		if (m_type == IngredientType.Food)
		{
			AudioPlayUtility.PlayUISound("UI_SanXiaWuYi_Cai", gameObject);
		}
		else if (m_type == IngredientType.Season)
		{
			AudioPlayUtility.PlayUISound("UI_SanXiaWuYi_TiaoLiao", gameObject);
		}
		m_isCollected = true;
	}

	public IngredientType GetIngredientType()
	{
		return m_type;
	}

	public int GetIngredientId()
	{
		return m_id;
	}

	public GameObject GetSpineGo()
	{
		return m_spineActor.gameObject;
	}

	public void OnCollceted(Action _1, bool _1, Vector3 _1)
	{
		if (_1)
		{
			PlayHurtThenFallAnimation(_1, _1);
		}
		else
		{
			PlayHurtAnimation(_1);
		}
	}

	public void OnArrive()
	{
		Clear();
	}

	private void PlayHurtAnimation(Action _1)
	{
		m_spineActor.Play("hurt", 0f, _1: false, _1);
	}

	private void PlayHurtThenFallAnimation(Action _1, Vector3 _1)
	{
		m_spineActor.Play("hurt", 0f, _1: false, () =>
		{
			transform.localPosition = _1;
			m_spineActor.Play("fall", 0f, _1: false, _1);
		});
	}
}
