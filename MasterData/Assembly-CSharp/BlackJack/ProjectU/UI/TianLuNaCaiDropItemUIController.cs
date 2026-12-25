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

	public void SetAvatarObj(GameObject p1)
	{
		p1.SetParent(m_monsterDummy);
		p1.transform.localPosition = Vector3.zero;
		m_spineActor = p1.GetComponent<SpineActor>();
		m_graphic = p1.GetComponent<SkeletonGraphic>();
	}

	public void InitInstance(int p1, Vector3 p2, Vector3 p3, float p4, int p5)
	{
		m_id = p1;
		m_speed = p4;
		m_curHp = p5;
		m_maxHp = p5;
		RefreshHpBar(p1: false);
		m_transform = gameObject.transform;
		m_startPos = p2;
		m_transform.position = p2;
		Vector3 localPosition = m_transform.localPosition;
		localPosition.z = 0f;
		m_transform.localPosition = localPosition;
		m_endPos = p3;
		m_spineActor.Init();
		PlayMoveAnime();
	}

	public void DeltaMove(float p1)
	{
		Vector3 vector = p1 * Direction * m_speed;
		m_transform.position += vector;
	}

	public void TappedByPlayer(int p1)
	{
		m_curHp -= p1;
		RefreshHpBar(p1: true);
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

	public void OnCollected(Action p1)
	{
		PlayCollectedAnime(p1);
	}

	public void OnArrive()
	{
		Clear();
	}

	private void RefreshHpBar(bool p1)
	{
		m_hpGroup.SetActiveSafely(p1);
		m_hpImage.fillAmount = (float)m_curHp / (float)m_maxHp;
	}

	private void PlayTappedAnime()
	{
		AudioPlayUtility.PlayUISound("UI_TianLuNaCaiGame_Attacked", gameObject);
		m_spineActor.Play("hurt", 0f, p3: false);
	}

	private void PlayCollectedAnime(Action p1)
	{
		HideHpBar();
		m_spineActor.Play("dead", 0f, p3: false, p1);
	}

	private void PlayMoveAnime()
	{
		m_spineActor.Play("move", 0f, p3: false);
	}

	private void HideHpBar()
	{
		m_hpGroup.SetActiveSafely(p2: false);
	}
}
