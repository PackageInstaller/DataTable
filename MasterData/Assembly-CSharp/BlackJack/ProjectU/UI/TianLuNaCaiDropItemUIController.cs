using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianLuNaCaiDropItemUIController : UIControllerBase
{
	public int m_id;

	private int m_maxHp;

	private int m_curHp;

	private float m_speed;

	private Vector3 m_startPos;

	private Vector3 m_endPos;

	private Transform m_transform;

	public SpineActor m_spineActor;

	public SkeletonGraphic m_graphic;

	[AutoBind("./MonsterDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterDummy;

	[AutoBind("./BloodBarGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_hpImage;

	[AutoBind("./BloodBarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hpGroup;

	private Vector3 Direction => Vector3.Normalize(m_endPos - m_startPos);

	private float TotalDistance => Vector2.Distance(m_startPos, m_endPos);

	public void SetAvatarObj(GameObject _1)
	{
		_1.SetParent(m_monsterDummy);
		_1.transform.localPosition = Vector3.zero;
		m_spineActor = _1.GetComponent<SpineActor>();
		m_graphic = _1.GetComponent<SkeletonGraphic>();
	}

	public void InitInstance(int _1, Vector3 _1, Vector3 _1, float _1, int _1)
	{
		m_id = _1;
		m_speed = _1;
		m_curHp = _1;
		m_maxHp = _1;
		RefreshHpBar(_1: false);
		m_transform = gameObject.transform;
		m_startPos = _1;
		m_transform.position = _1;
		Vector3 localPosition = m_transform.localPosition;
		localPosition.z = 0f;
		m_transform.localPosition = localPosition;
		m_endPos = _1;
		m_spineActor.Init();
		PlayMoveAnime();
	}

	public void DeltaMove(float _1)
	{
		Vector3 vector = _1 * Direction * m_speed;
		m_transform.position += vector;
	}

	public void TappedByPlayer(int _1)
	{
		m_curHp -= _1;
		RefreshHpBar(_1: true);
		PlayTappedAnime();
	}

	public bool isArrived()
	{
		return Vector2.Distance(m_transform.position, m_startPos) >= TotalDistance;
	}

	public override void Clear()
	{
		base.Clear();
	}

	public bool isAlive()
	{
		return m_curHp > 0;
	}

	public void OnCollected(Action _1)
	{
		PlayCollectedAnime(_1);
	}

	public void OnArrive()
	{
		Clear();
	}

	private void RefreshHpBar(bool _1)
	{
		m_hpGroup.SetActiveSafely(_1);
		m_hpImage.fillAmount = (float)m_curHp / (float)m_maxHp;
	}

	private void PlayTappedAnime()
	{
		AudioPlayUtility.PlayUISound("UI_TianLuNaCaiGame_Attacked", gameObject);
		m_spineActor.Play("hurt", 0f, false);
	}

	private void PlayCollectedAnime(Action _1)
	{
		HideHpBar();
		m_spineActor.Play("dead", 0f, _1: false, _1);
	}

	private void PlayMoveAnime()
	{
		m_spineActor.Play("move", 0f, false);
	}

	private void HideHpBar()
	{
		m_hpGroup.SetActiveSafely(_1: false);
	}
}
