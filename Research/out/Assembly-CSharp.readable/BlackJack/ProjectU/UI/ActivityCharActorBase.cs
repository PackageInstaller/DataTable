using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class ActivityCharActorBase : HomeActorBase, IPointerClickHandler, IEventSystemHandler
{
	public Transform m_hudRoot;

	public NormalSceneActor m_chrObj;

	private float m_curPlayActionTime;

	private bool m_isPlayInteractAnimation;

	public int CharId { get; protected set; }

	public ActivityCharSlotSetting ActivityCharSlotSetting { get; protected set; }

	protected void Init(int p1, ActivityCharSlotSetting p2)
	{
		CharId = p1;
		ActivityCharSlotSetting = p2;
		m_chrObj = gameObject.GetOrAddComponent<NormalSceneActor>();
		m_animator = gameObject.GetComponent<Animator>();
		gameObject.transform.localPosition = Vector3.zero;
		DefaultAni();
	}

	public static ActivityCharActorBase Create(int p1, ActivityCharSlotSetting p2, int p3 = 0)
	{
		p3 = ((p3 == 0) ? GameStaticVar.playerContext.GetSkinId(p1) : p3);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(p1, p3, p2.transform, p4: false);
		transform.name = transform.name.Replace("(Clone)", "");
		transform.transform.localPosition = Vector3.zero;
		transform.transform.localRotation = Quaternion.Euler(Vector3.zero);
		ActivityCharActorBase activityCharActorBase = GameObjectUtility.AddControllerToGameObject<ActivityCharActorBase>(transform.gameObject);
		activityCharActorBase.Init(p1, p2);
		return activityCharActorBase;
	}

	public void Refresh()
	{
		DefaultAni(p1: false);
	}

	public void OnPointerClick(PointerEventData p1)
	{
		PointClick();
	}

	public override void Stop()
	{
		m_chrObj.UnInitialize();
		SceneActorUtility.DespawnTransform(m_chrObj.transform);
		UnityEngine.Object.Destroy(this);
		m_chrObj = null;
	}

	public virtual void PointClick()
	{
		if (!m_isPlayInteractAnimation)
		{
			m_curPlayActionTime = PlayAnimation(GetRandomAnimation());
			Debug.Log("OnPointerClick , t is " + m_curPlayActionTime);
			m_isPlayInteractAnimation = true;
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_isPlayInteractAnimation)
		{
			m_curPlayActionTime -= Time.deltaTime;
			if (m_curPlayActionTime <= 0f)
			{
				m_isPlayInteractAnimation = false;
				DefaultAni();
			}
		}
	}

	private void DefaultAni(bool p1 = true)
	{
		RepeatedField<string> actionList = ActivityCharSlotSetting.ConfCharInfo.ActionList;
		if (actionList.Count > 0 && m_animator != null)
		{
			int index = new System.Random().Next(actionList.Count);
			string p2 = actionList.get_Item(index);
			PlayAnimation(p2, p1);
		}
	}

	private string GetRandomAnimation()
	{
		if (ActivityCharSlotSetting.ConfCharInfo == null || ActivityCharSlotSetting.ConfCharInfo.InteractActionList.Count == 0)
		{
			return string.Empty;
		}
		RepeatedField<string> interactActionList = ActivityCharSlotSetting.ConfCharInfo.InteractActionList;
		int index = new System.Random().Next(interactActionList.Count);
		return interactActionList.get_Item(index);
	}

	public virtual Transform HudRoot()
	{
		return gameObject.transform;
	}
}
