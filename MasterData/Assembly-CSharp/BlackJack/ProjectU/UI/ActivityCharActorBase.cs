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

	protected void Init(int _1, ActivityCharSlotSetting _1)
	{
		CharId = _1;
		ActivityCharSlotSetting = _1;
		m_chrObj = gameObject.GetOrAddComponent<NormalSceneActor>();
		m_animator = gameObject.GetComponent<Animator>();
		gameObject.transform.localPosition = Vector3.zero;
		DefaultAni();
	}

	public static ActivityCharActorBase Create(int _1, ActivityCharSlotSetting _1, int _1 = 0)
	{
		_1 = ((_1 == 0) ? GameStaticVar.playerContext.GetSkinId(_1) : _1);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(_1, _1, _1.transform, _1: false);
		transform.name = transform.name.Replace("(Clone)", "");
		transform.transform.localPosition = Vector3.zero;
		transform.transform.localRotation = Quaternion.Euler(Vector3.zero);
		ActivityCharActorBase activityCharActorBase = GameObjectUtility.AddControllerToGameObject<ActivityCharActorBase>(transform.gameObject);
		activityCharActorBase.Init(_1, _1);
		return activityCharActorBase;
	}

	public void Refresh()
	{
		DefaultAni(_1: false);
	}

	public void OnPointerClick(PointerEventData _1)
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

	private void DefaultAni(bool _1 = true)
	{
		RepeatedField<string> actionList = ActivityCharSlotSetting.ConfCharInfo.ActionList;
		if (actionList.Count > 0 && m_animator != null)
		{
			int index = new System.Random().Next(actionList.Count);
			string text = actionList.get_Item(index);
			PlayAnimation(text, _1);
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
