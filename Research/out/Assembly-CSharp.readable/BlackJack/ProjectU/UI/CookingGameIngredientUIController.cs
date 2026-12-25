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

	public void InitCtrl(int p1, int p2, IngredientType p3, GameObject p4, Vector3 p5, Location p6)
	{
		m_id = p1;
		m_speedCoefficient = p2;
		m_type = p3;
		m_speed = MiniGameUtility.GetRandomizedSpeed(p6);
		m_isCollected = false;
		gameObject.SetParent(p4);
		gameObject.transform.localPosition = MiniGameUtility.GetRandomizedStartPosition(p5);
		Vector3 localPosition = gameObject.transform.localPosition;
		localPosition.z = 0f;
		gameObject.transform.localPosition = localPosition;
	}

	public void SetSpineObj(GameObjectPool.PoolObjHolder p1)
	{
		GameObject obj = p1.obj;
		obj.SetParent(m_monsterDummy);
		obj.transform.localPosition = Vector3.zero;
		m_spineActor = obj.GetComponent<SpineActor>();
		m_graphic = obj.GetComponent<SkeletonGraphic>();
		m_spineActor.Init();
		m_spineActor.Play("idle", 0f, p3: false);
	}

	public void DeltaMove(float p1)
	{
		float num = p1 * (float)(m_speedCoefficient / 10);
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

	public void TappedByPlayer(int p1)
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

	public void OnCollceted(Action p1, bool p2, Vector3 p3)
	{
		if (p2)
		{
			PlayHurtThenFallAnimation(p1, p3);
		}
		else
		{
			PlayHurtAnimation(p1);
		}
	}

	public void OnArrive()
	{
		Clear();
	}

	private void PlayHurtAnimation(Action p1)
	{
		m_spineActor.Play("hurt", 0f, p3: false, p1);
	}

	private void PlayHurtThenFallAnimation(Action p1, Vector3 p2)
	{
		m_spineActor.Play("hurt", 0f, p3: false, () =>
		{
			transform.localPosition = p2;
			m_spineActor.Play("fall", 0f, p3: false, p1);
		});
	}
}
