using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CommonSkillSimpleDescUIController : UIControllerBase
{
	private static CommonSkillSimpleDescUIController m_instance;

	private SkillDescInternalUIControllder m_rightSkillDescCtrl;

	private BufDescInternalUIController m_buffDescCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescItem;

	[AutoBind("./Detail/SkillDescPanelLeft", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescPanelLeft;

	[AutoBind("./Detail/SkillDescPanelRight", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescPanelRight;

	[AutoBind("./Detail/BuffDescPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffDescPanel;

	private event Action eventOnGameObjectDestroy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PointDescComponent pointDescComponent = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
		pointDescComponent.SetGameObject(gameObject, p2: false, null, m_skillDescItem);
		pointDescComponent.EventOnClose += () =>
		{
			gameObject.SetActive(value: false);
		};
		m_skillDescPanelLeft.SetActiveSafely(p2: false);
		m_skillDescPanelRight.SetActiveSafely(p2: true);
		m_buffDescPanel.SetActiveSafely(p2: false);
		m_rightSkillDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescInternalUIControllder>(m_skillDescPanelRight);
		m_buffDescCtrl = GameObjectUtility.AddControllerToGameObject<BufDescInternalUIController>(m_buffDescPanel);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (eventOnGameObjectDestroy != null)
		{
			eventOnGameObjectDestroy();
		}
	}

	public static void ShowSkillDesc(int p1, SkillTypeEnum p2, Transform p3, Vector2 p4 = default(Vector2))
	{
		CommonSkillSimpleDescUIController instance = GetInstance();
		if (null != p3)
		{
			instance.transform.SetParent(p3, worldPositionStays: false);
			if (p4 != default(Vector2))
			{
				instance.GetComponent<RectTransform>().anchoredPosition = p4;
			}
		}
		instance.SetActiveSafely(p2: true);
		instance.ShowDesc(p1, p2);
	}

	public static void ShowSkillDesc(string p1, Transform p2, Vector2 p3 = default(Vector2))
	{
		CommonSkillSimpleDescUIController instance = GetInstance();
		if (null != p2)
		{
			instance.transform.SetParent(p2, worldPositionStays: false);
			if (p3 != default(Vector2))
			{
				instance.GetComponent<RectTransform>().anchoredPosition = p3;
			}
		}
		instance.SetActiveSafely(p2: true);
		instance.ShowDesc(p1);
	}

	public static void ShowBuffDesc(string p1, Transform p2, Vector2 p3 = default(Vector2))
	{
		CommonSkillSimpleDescUIController instance = GetInstance();
		if (null != p2)
		{
			instance.transform.SetParent(p2, worldPositionStays: false);
			if (p3 != default(Vector2))
			{
				instance.GetComponent<RectTransform>().anchoredPosition = p3;
			}
		}
		instance.SetActiveSafely(p2: true);
		instance.ShowBuff(p1);
	}

	public void ShowDesc(int p1, SkillTypeEnum p2)
	{
		m_skillDescPanelRight.SetActiveSafely(p2: true);
		m_skillDescPanelLeft.SetActiveSafely(p2: false);
		m_buffDescPanel.SetActiveSafely(p2: false);
		m_rightSkillDescCtrl.ShowSkillDesc(p1, p2);
	}

	public void ShowDesc(string p1)
	{
		if (int.TryParse(p1, out var result))
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(result);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(result);
			if (configDataSkillInfo != null)
			{
				ShowDesc(result, SkillTypeEnum.PositiveSkill);
			}
			else if (configDataPassiveSkillInfo != null)
			{
				ShowDesc(result, SkillTypeEnum.PassiveSkill);
			}
		}
	}

	public void ShowBuff(string p1)
	{
		if (int.TryParse(p1, out var result))
		{
			m_buffDescPanel.SetActiveSafely(p2: true);
			m_skillDescPanelRight.SetActiveSafely(p2: false);
			m_skillDescPanelLeft.SetActiveSafely(p2: false);
			m_buffDescCtrl.ShowView(result);
		}
	}

	private static CommonSkillSimpleDescUIController GetInstance()
	{
		if (null == m_instance || null == m_instance.transform)
		{
			m_instance = GameObjectUtility.AddControllerToGameObject<CommonSkillSimpleDescUIController>(GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath)));
			m_instance.eventOnGameObjectDestroy += OnGameObjectDestroy;
		}
		return m_instance;
	}

	private static void OnGameObjectDestroy()
	{
		m_instance = null;
	}
}
