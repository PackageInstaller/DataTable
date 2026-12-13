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
		pointDescComponent.SetGameObject(gameObject, _1: false, null, m_skillDescItem);
		pointDescComponent.EventOnClose += () =>
		{
			gameObject.SetActive(value: false);
		};
		m_skillDescPanelLeft.SetActiveSafely(_1: false);
		m_skillDescPanelRight.SetActiveSafely(_1: true);
		m_buffDescPanel.SetActiveSafely(_1: false);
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

	public static void ShowSkillDesc(int _1, SkillTypeEnum _1, Transform _1, Vector2 _1 = default(Vector2))
	{
		CommonSkillSimpleDescUIController instance = GetInstance();
		if (null != _1)
		{
			instance.transform.SetParent(_1, worldPositionStays: false);
			if (_1 != default(Vector2))
			{
				instance.GetComponent<RectTransform>().anchoredPosition = _1;
			}
		}
		instance.SetActiveSafely(_1: true);
		instance.ShowDesc(_1, _1);
	}

	public static void ShowSkillDesc(string _1, Transform _1, Vector2 _1 = default(Vector2))
	{
		CommonSkillSimpleDescUIController instance = GetInstance();
		if (null != _1)
		{
			instance.transform.SetParent(_1, worldPositionStays: false);
			if (_1 != default(Vector2))
			{
				instance.GetComponent<RectTransform>().anchoredPosition = _1;
			}
		}
		instance.SetActiveSafely(_1: true);
		instance.ShowDesc(_1);
	}

	public static void ShowBuffDesc(string _1, Transform _1, Vector2 _1 = default(Vector2))
	{
		CommonSkillSimpleDescUIController instance = GetInstance();
		if (null != _1)
		{
			instance.transform.SetParent(_1, worldPositionStays: false);
			if (_1 != default(Vector2))
			{
				instance.GetComponent<RectTransform>().anchoredPosition = _1;
			}
		}
		instance.SetActiveSafely(_1: true);
		instance.ShowBuff(_1);
	}

	public void ShowDesc(int _1, SkillTypeEnum _1)
	{
		m_skillDescPanelRight.SetActiveSafely(_1: true);
		m_skillDescPanelLeft.SetActiveSafely(_1: false);
		m_buffDescPanel.SetActiveSafely(_1: false);
		m_rightSkillDescCtrl.ShowSkillDesc(_1, _1);
	}

	public void ShowDesc(string _1)
	{
		if (int.TryParse(_1, out var result))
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

	public void ShowBuff(string _1)
	{
		if (int.TryParse(_1, out var result))
		{
			m_buffDescPanel.SetActiveSafely(_1: true);
			m_skillDescPanelRight.SetActiveSafely(_1: false);
			m_skillDescPanelLeft.SetActiveSafely(_1: false);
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
