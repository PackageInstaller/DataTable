using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniGameShiLiPoEnemyUIController : UIControllerBase
{
	public int m_enemyId;

	private Vector3 m_startPos;

	private Vector3 m_targetPos;

	private float m_baseSpeed;

	private float m_afterBonusSpeed;

	private int m_maxHp;

	private int m_currentHp;

	private bool m_isAlive;

	private Vector2 m_moveDirection;

	private float m_totalDistance;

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

	public void InitEnemy(int _1, Vector3 _1, Vector3 _1, float _1, int _1, bool _1)
	{
		if (_1)
		{
			OnShowIceBuffSpine();
		}
		else
		{
			OnHideIceBuffSpine();
		}
		m_buffHitSpineActor.gameObject.SetActiveSafely(_1: false);
		m_transform = gameObject.transform;
		m_enemyId = _1;
		SetStartPos(_1);
		SetTargetPos(_1);
		m_moveDirection = Vector3.Normalize(m_targetPos - m_startPos);
		m_totalDistance = Vector2.Distance(m_startPos, m_targetPos);
		SetSpeed(_1);
		InitHp(_1);
		m_isAlive = true;
		m_enemySpineActor.Init();
		PlayMoveAnim();
	}

	public void SetEnemyObj(GameObjectPool _1, GameObject _1, GameObjectPool _1)
	{
		m_enemyObjectPool = _1;
		m_isBuff = _1 == null;
		m_monsterObjectPool = _1;
		_1.SetParent(m_monsterDummy);
		_1.transform.localPosition = Vector3.zero;
		m_enemySpineActor = _1.GetComponent<SpineActor>();
		m_enemyGraphic = _1.GetComponent<SkeletonGraphic>();
	}

	public void DeltaMove(float _1, int _1)
	{
		m_afterBonusSpeed = (float)(-_1 * 10 + 100) * m_baseSpeed / 300f;
		Vector2 vector = m_afterBonusSpeed * _1 * m_moveDirection;
		m_transform.position += (Vector3)vector;
	}

	public bool IsAlive()
	{
		return m_isAlive;
	}

	public void BeAttacked(int _1)
	{
		m_currentHp -= _1;
		m_currentHp = Mathf.Max(0, m_currentHp);
		RefreshHPBar();
		if (m_currentHp == 0)
		{
			m_isAlive = false;
		}
		PlayHurtAnim();
	}

	public bool IsArrive()
	{
		return Vector2.Distance(m_transform.position, m_startPos) >= m_totalDistance;
	}

	public void OnKilled(List<MiniGameShiLiPoEnemyUIController> _1)
	{
		PlayDeadAnim(() =>
		{
			Clear();
		});
	}

	public void OnArrive(List<MiniGameShiLiPoEnemyUIController> _1)
	{
		Clear();
	}

	public void InitBuffSpine(GameObject _1, GameObject _1)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(_1, m_monsterDummy.transform);
		m_buffHitSpineActor = gameObject.GetComponent<SpineActor>();
		m_buffHitSpineActor.gameObject.SetActiveSafely(_1: false);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(_1, m_monsterDummy.transform);
		m_buffIceSpineActor = gameObject2.GetComponent<SpineActor>();
	}

	public void OnShowHitBuffSpine()
	{
		m_buffHitSpineActor.gameObject.SetActiveSafely(_1: true);
		m_buffHitSpineActor.transform.SetAsLastSibling();
		m_buffHitSpineActor.Init();
		StartCoroutine(ShowBuffHitCoroutine());
		m_buffHitSpineActor.Play("CriticalHit", 0f, _1: false, () =>
		{
		});
	}

	private IEnumerator ShowBuffHitCoroutine()
	{
		yield return new WaitForSeconds(0.267f);
		m_buffHitSpineActor.gameObject.SetActiveSafely(_1: false);
	}

	public void OnShowIceBuffSpine()
	{
		m_buffIceSpineActor.Init();
		m_buffIceSpineActor.transform.SetAsLastSibling();
		m_buffIceSpineActor.Play("iceDebuff", 0f, true);
	}

	public void OnHideIceBuffSpine()
	{
		m_buffIceSpineActor.Play("idle", 0f, true);
	}

	private void SetSpeed(float _1)
	{
		m_baseSpeed = _1;
	}

	private void SetStartPos(Vector3 _1)
	{
		m_startPos = _1;
		gameObject.transform.position = m_startPos;
		Vector3 localPosition = gameObject.transform.localPosition;
		localPosition.z = 0f;
		gameObject.transform.localPosition = localPosition;
	}

	private void SetTargetPos(Vector3 _1)
	{
		m_targetPos = _1;
	}

	private void InitHp(int _1)
	{
		m_maxHp = _1;
		m_currentHp = _1;
		m_hpGroup.SetActiveSafely(_1: true);
		RefreshHPBar();
	}

	private void RefreshHPBar()
	{
		m_hpImage.fillAmount = (float)m_currentHp / (float)m_maxHp;
	}

	private void PlayMoveAnim()
	{
		m_enemySpineActor.Play("move", 0f, false);
	}

	private void PlayHurtAnim(Action _1 = null)
	{
		m_enemySpineActor.Play("hurt", 0f, _1: false, _1);
	}

	private void PlayDeadAnim(Action _1 = null)
	{
		StartCoroutine(HideHPGroup());
		m_enemySpineActor.Play("dead", 0f, _1: false, _1);
	}

	private IEnumerator HideHPGroup()
	{
		yield return new WaitForSeconds(0.2f);
		m_hpGroup.SetActiveSafely(_1: false);
	}

	private new void Clear()
	{
		m_enemyId = 0;
		m_startPos = Vector2.zero;
		m_targetPos = Vector2.zero;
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
