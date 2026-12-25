using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaMiniGameEnemyUIController : UIControllerBase
{
	public int m_spawnCostSecondTime;

	public int m_currentRouteIndex;

	public int m_enemyId;

	public ConfigDataXianJianGameEnemyInfo m_enemyConfig;

	private Vector3 m_startPos;

	private Vector3 m_finalMoveTargetPos;

	private float m_baseSpeed;

	private float m_afterBonusSpeed;

	private int m_maxHp;

	private int m_currentHp;

	private bool m_isAlive;

	private Vector2 m_currentMoveTargetPos;

	private Transform m_transform;

	public bool m_isBuff;

	private GameObjectPool m_enemyObjectPool;

	private GameObjectPool m_monsterObjectPool;

	private SpineActor m_enemySpineActor;

	private SkeletonGraphic m_enemyGraphic;

	public SpineActor m_buffHitSpineActor;

	public SpineActor m_buffIceSpineActor;

	[AutoBind("./MonsterDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterDummy;

	[AutoBind("./BloodBarGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_hpImage;

	[AutoBind("./BloodBarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hpGroup;

	public void InitEnemy(int p1, Vector3 p2, Vector3 p3, float p4, int p5, bool p6, int p7, int p8)
	{
		m_currentRouteIndex = p7;
		m_spawnCostSecondTime = p8;
		if (p6)
		{
			OnShowIceBuffSpine();
		}
		else
		{
			OnHideIceBuffSpine();
		}
		m_buffHitSpineActor.gameObject.SetActiveSafely(p2: false);
		m_transform = gameObject.transform;
		m_enemyId = p1;
		m_enemyConfig = ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(m_enemyId);
		SetStartPos(p2);
		SetTargetPos(p3);
		SetSpeed(p4);
		InitHp(p5);
		m_isAlive = true;
		m_enemySpineActor.Init();
		PlayMoveAnim();
	}

	public void SetEnemyObj(GameObjectPool p1, GameObject p2, GameObjectPool p3)
	{
		m_enemyObjectPool = p1;
		m_isBuff = p1 == null;
		m_monsterObjectPool = p3;
		p2.SetParent(m_monsterDummy);
		p2.transform.localPosition = Vector3.zero;
		m_enemySpineActor = p2.GetComponent<SpineActor>();
		m_enemyGraphic = p2.GetComponent<SkeletonGraphic>();
	}

	public void ChangeRoute(Vector2 p1, Vector2 p2, int p3)
	{
		m_currentMoveTargetPos = p1;
		m_finalMoveTargetPos = p2;
		m_currentRouteIndex = p3;
	}

	public void DeltaMove(float p1, int p2)
	{
		m_afterBonusSpeed = (float)(-p2 * 10 + 100) * m_baseSpeed / 300f;
		Vector2 vector = transform.position;
		Vector2 vector2 = Vector3.Normalize(m_currentMoveTargetPos - vector);
		Vector2 vector3 = m_afterBonusSpeed * p1 * vector2;
		m_transform.position += (Vector3)vector3;
	}

	public bool IsAlive()
	{
		return m_isAlive;
	}

	public void BeAttacked(int p1)
	{
		m_currentHp -= p1;
		m_currentHp = Mathf.Max(0, m_currentHp);
		RefreshHPBar();
		if (m_currentHp == 0)
		{
			m_isAlive = false;
		}
		PlayHurtAnim();
	}

	public void UpdateCurrentTargetPos()
	{
		if (transform.position.x >= m_currentMoveTargetPos.x)
		{
			m_currentMoveTargetPos = m_finalMoveTargetPos;
		}
	}

	public bool IsArrive()
	{
		return m_transform.position.x >= m_finalMoveTargetPos.x;
	}

	public void OnKilled(List<UnRealSeaMiniGameEnemyUIController> p1)
	{
		PlayDeadAnim(() =>
		{
			Clear();
		});
	}

	public void OnArrive(List<UnRealSeaMiniGameEnemyUIController> p1)
	{
		Clear();
	}

	public void InitBuffSpine(GameObject p1, GameObject p2)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(p1, m_monsterDummy.transform);
		m_buffHitSpineActor = gameObject.GetComponent<SpineActor>();
		m_buffHitSpineActor.gameObject.SetActiveSafely(p2: false);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(p2, m_monsterDummy.transform);
		m_buffIceSpineActor = gameObject2.GetComponent<SpineActor>();
	}

	public void OnShowHitBuffSpine()
	{
		m_buffHitSpineActor.gameObject.SetActiveSafely(p2: true);
		m_buffHitSpineActor.transform.SetAsLastSibling();
		m_buffHitSpineActor.Init();
		StartCoroutine(ShowBuffHitCoroutine());
		m_buffHitSpineActor.Play("CriticalHit", 0f, p3: false, () =>
		{
		});
	}

	private IEnumerator ShowBuffHitCoroutine()
	{
		yield return new WaitForSeconds(0.267f);
		m_buffHitSpineActor.gameObject.SetActiveSafely(p2: false);
	}

	public void OnShowIceBuffSpine()
	{
		m_buffIceSpineActor.Init();
		m_buffIceSpineActor.transform.SetAsLastSibling();
		m_buffIceSpineActor.Play("iceDebuff", 0f, p3: true);
	}

	public void OnHideIceBuffSpine()
	{
		m_buffIceSpineActor.Play("idle", 0f, p3: true);
	}

	private void SetSpeed(float p1)
	{
		m_baseSpeed = p1;
	}

	private void SetStartPos(Vector3 p1)
	{
		m_startPos = p1;
		gameObject.transform.position = m_startPos;
		Vector3 localPosition = gameObject.transform.localPosition;
		localPosition.z = 0f;
		gameObject.transform.localPosition = localPosition;
	}

	private void SetTargetPos(Vector3 p1)
	{
		m_currentMoveTargetPos = p1;
		m_finalMoveTargetPos = p1;
	}

	private void InitHp(int p1)
	{
		m_maxHp = p1;
		m_currentHp = p1;
		m_hpGroup.SetActiveSafely(p2: true);
		RefreshHPBar();
	}

	private void RefreshHPBar()
	{
		m_hpImage.fillAmount = (float)m_currentHp / (float)m_maxHp;
	}

	private void PlayMoveAnim()
	{
		m_enemySpineActor.Play("move", 0f, p3: false);
	}

	private void PlayHurtAnim(Action p1 = null)
	{
		m_enemySpineActor.Play("hurt", 0f, p3: false, p1);
	}

	private void PlayDeadAnim(Action p1 = null)
	{
		StartCoroutine(HideHPGroup());
		m_enemySpineActor.Play("dead", 0f, p3: false, p1);
	}

	private IEnumerator HideHPGroup()
	{
		yield return new WaitForSeconds(0.2f);
		m_hpGroup.SetActiveSafely(p2: false);
	}

	private new void Clear()
	{
		m_enemyId = 0;
		m_startPos = Vector2.zero;
		m_currentMoveTargetPos = Vector2.zero;
		m_finalMoveTargetPos = Vector2.zero;
		m_baseSpeed = 0f;
		m_maxHp = (m_currentHp = 0);
		if (m_isBuff)
		{
			UnityEngine.Object.Destroy(m_enemySpineActor.gameObject);
		}
		else
		{
			m_enemyObjectPool.Release(m_enemySpineActor.gameObject);
		}
		m_enemyObjectPool = null;
		m_enemySpineActor = null;
		m_enemyGraphic = null;
		m_monsterObjectPool.Release(gameObject);
	}
}
