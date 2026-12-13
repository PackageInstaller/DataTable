using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class HomeCharActor : HomeSceneActorBase, IPointerClickHandler, IEventSystemHandler
{
	private CapsuleCollider mCollider;

	public int m_skinId;

	public NormalSceneActor m_chrObj;

	private float m_curPlayActionTime;

	private bool m_isPlayInteractAnimation;

	public int CharId => (int)Id;

	public static HomeCharActor Create(int _1, HomeCustomizeSlotSetting _1, int _1 = 0)
	{
		_1 = ((_1 == 0) ? GameStaticVar.playerContext.GetSkinId(_1) : _1);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(_1, _1, _1.transform, _1: false);
		transform.name = transform.name.Replace("(Clone)", "");
		HomeCharActor homeCharActor = GameObjectUtility.AddControllerToGameObject<HomeCharActor>(transform.gameObject);
		homeCharActor.m_skinId = _1;
		homeCharActor.Init(_1, _1);
		return homeCharActor;
	}

	protected override void Init(long _1, HomeCustomizeSlotSetting _1)
	{
		base.Init(_1, _1);
		m_animator = GetComponent<Animator>();
		m_chrObj = gameObject.GetOrAddComponent<NormalSceneActor>();
		m_chrObj.Initialize(CharId, GameStaticVar.playerContext.GetWeaponGrade(CharId), m_skinId);
		gameObject.transform.localPosition = Vector3.zero;
		DefaultAni();
	}

	public void Refresh()
	{
		DefaultAni();
	}

	private void DefaultAni()
	{
		RepeatedField<string> actionList = HomeCustomizeSlotSetting.PosInfo.ActionList;
		if (actionList.Count > 0 && m_animator != null)
		{
			int index = new System.Random().Next(actionList.Count);
			string text = actionList.get_Item(index);
			PlayAnimation(text);
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		PointClick();
	}

	public override void PointClick()
	{
		if (!m_isPlayInteractAnimation)
		{
			m_curPlayActionTime = PlayAnimation(GetRandomAnimation());
			Debug.Log("OnPointerClick , t is " + m_curPlayActionTime);
			m_isPlayInteractAnimation = true;
			Singleton<EventManager>.Instance._0024VNb(EventID.HomeBuilding_CharClick, CharId);
		}
	}

	private string GetRandomAnimation()
	{
		if (HomeCustomizeSlotSetting.PosInfo == null || HomeCustomizeSlotSetting.PosInfo.InteractActionList.Count == 0)
		{
			return HomeCustomizeSlotSetting.Animation;
		}
		RepeatedField<string> interactActionList = HomeCustomizeSlotSetting.PosInfo.InteractActionList;
		int index = new System.Random().Next(interactActionList.Count);
		string text = interactActionList.get_Item(index);
		ConfigDataHomeCharReplaceAni configDataHomeCharReplaceAni = ConfigDataLoader.Instance.GetConfigDataHomeCharReplaceAni(CharId);
		if (configDataHomeCharReplaceAni != null && configDataHomeCharReplaceAni.OriginAction.Contains(text))
		{
			int num = configDataHomeCharReplaceAni.OriginAction.IndexOf(text);
			text = ((num >= 0) ? configDataHomeCharReplaceAni.ReplaceAction.get_Item(num) : text);
		}
		return text;
	}

	public override void Stop()
	{
		OnUnIt();
	}

	protected override void OnUnIt()
	{
		HomeCustomizeSlotSetting.mIsInUse = false;
		HomeCustomizeSlotSetting.EnableCollider(_1: true);
		m_chrObj.UnInitialize();
		SceneActorUtility.DespawnTransform(m_chrObj.transform);
		m_chrObj = null;
		base.OnUnIt();
		UnityEngine.Object.DestroyImmediate(this);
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

	public void UpdateCollider()
	{
		if (!(m_chrObj == null) && !(mCollider == null) && !(HudRoot() == null))
		{
			float num = HudRoot().transform.position.y - m_chrObj.transform.position.y;
			mCollider.height = num;
			mCollider.center = new Vector3(0f, num * 0.5f, 0f);
		}
	}

	public override Transform HudRoot()
	{
		if (m_chrObj == null)
		{
			return null;
		}
		if (m_hudRoot == null)
		{
			if (m_chrObj.isActiveAndEnabled)
			{
				CharacterBoneBinder boneBinder = m_chrObj.BoneBinder;
				if (boneBinder != null)
				{
					m_hudRoot = boneBinder.Head;
				}
			}
			if (m_hudRoot == null)
			{
				m_hudRoot = m_chrObj.transform.Find("HudRoot");
				if (m_hudRoot == null)
				{
					GameObject gameObject = GameObjectUtility.FindChildGameObject_R(m_chrObj.gameObject, "HudRoot");
					if (gameObject != null)
					{
						m_hudRoot = gameObject.transform;
					}
				}
			}
		}
		if (m_hudRoot == null)
		{
			m_hudRoot = m_chrObj.transform;
		}
		return m_hudRoot;
	}
}
