using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class HomeDecorateActor : HomeSceneActorBase, IPointerClickHandler, IEventSystemHandler
{
	private float m_curPlayActionTime;

	private bool m_isPlayInteractAnimation;

	public ConfigDataHomeSceneCustsomizeObjectInfo ConfHomeSceneCustsomizeObjectInfo { get; private set; }

	public DecorateType DecorateType { get; set; }

	public static HomeDecorateActor Create(BagItem _1, HomeCustomizeSlotSetting _1)
	{
		ConfigDataHomeSceneCustsomizeObjectInfo configDataHomeSceneCustsomizeObjectInfo = ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizeObjectInfo(_1.m_itemId);
		if (configDataHomeSceneCustsomizeObjectInfo == null || _1 == null)
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(configDataHomeSceneCustsomizeObjectInfo.ObjectModel);
		if ((bool)asset)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, _1.transform, _1: false);
			gameObject.name = gameObject.name.Replace("(Clone)", "");
			HomeDecorateActor homeDecorateActor = GameObjectUtility.AddControllerToGameObject<HomeDecorateActor>(gameObject);
			homeDecorateActor.ConfHomeSceneCustsomizeObjectInfo = ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizeObjectInfo(_1.m_itemId);
			homeDecorateActor.Init(_1.InstanceId, _1);
			return homeDecorateActor;
		}
		return null;
	}

	protected override void OnInit()
	{
		base.OnInit();
	}

	protected override void Init(long _1, HomeCustomizeSlotSetting _1)
	{
		base.Init(_1, _1);
		m_animator = gameObject.GetComponent<Animator>();
		DefaultAni();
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

	private void DefaultAni()
	{
		RepeatedField<string> actionList = ConfHomeSceneCustsomizeObjectInfo.ActionList;
		PlayRandAnimation(actionList);
	}

	private float PlayRandAnimation(List<string> _1)
	{
		float result = 0f;
		if (_1.Count > 0)
		{
			int index = new System.Random().Next(_1.Count);
			string text = _1.get_Item(index);
			result = PlayAnimation(text);
		}
		return result;
	}

	public void PlayStepSound(AnimationEvent _1)
	{
	}

	public void PlaySound(AnimationEvent _1)
	{
	}

	public void OnPointerClick(PointerEventData _1)
	{
		PointClick();
	}

	public override void PointClick()
	{
		if (!m_isPlayInteractAnimation)
		{
			m_curPlayActionTime = PlayRandAnimation(ConfHomeSceneCustsomizeObjectInfo.InteractActionList);
			Debug.Log("OnPointerClick , t is " + m_curPlayActionTime);
			if (!string.IsNullOrEmpty(ConfHomeSceneCustsomizeObjectInfo.ClickSound))
			{
				AudioPlayUtility.PlaySpeechSound(ConfHomeSceneCustsomizeObjectInfo.ClickSound);
			}
			m_isPlayInteractAnimation = true;
		}
	}

	protected override void OnUnIt()
	{
		HomeCustomizeSlotSetting.mIsInUse = false;
		HomeCustomizeSlotSetting.EnableCollider(_1: true);
		UnityEngine.Object.DestroyImmediate(gameObject);
		base.OnUnIt();
	}

	public override Transform HudRoot()
	{
		if (m_hudRoot == null)
		{
			m_hudRoot = base.gameObject.transform.Find("HudRoot");
			if (m_hudRoot == null)
			{
				GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject.gameObject, "HudRoot");
				if (gameObject != null)
				{
					m_hudRoot = gameObject.transform;
				}
			}
		}
		if (m_hudRoot == null)
		{
			m_hudRoot = base.gameObject.transform;
		}
		return m_hudRoot;
	}
}
