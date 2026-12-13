using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class NewCharacterManager
{
	private static bool m_characterOutlineEnable = true;

	private static bool m_outlineEnable = true;

	private static bool m_birghtenEffectEnable = true;

	private static NewCharacterPass.BrightenQualityMode m_brightenEffectQualityMode = NewCharacterPass.BrightenQualityMode.Medium;

	private readonly Dictionary<int, List<Renderer>> m_actorDict = new Dictionary<int, List<Renderer>>();

	private readonly List<Renderer> m_tempRenderers = new List<Renderer>();

	private bool m_isDataDirty;

	private NewCharacterPass m_newCharacterPass;

	public static void TestCharacterOutline(bool _1)
	{
		m_characterOutlineEnable = _1;
	}

	public static void TestPostOutline(bool _1)
	{
		m_outlineEnable = _1;
	}

	public static void TestBirghtenEffect(bool _1)
	{
		m_birghtenEffectEnable = _1;
	}

	public static void TestBirghtenEffectQualityMode(int _1)
	{
		switch (_1)
		{
		case 0:
			m_brightenEffectQualityMode = NewCharacterPass.BrightenQualityMode.High;
			break;
		case 1:
			m_brightenEffectQualityMode = NewCharacterPass.BrightenQualityMode.Medium;
			break;
		default:
			Debug.Log("BrightenEffectQualityMode只有0，1两种模式。");
			break;
		}
	}

	public void Init(NewCharacterPass _1, Camera _1)
	{
		m_newCharacterPass = _1;
		if (m_newCharacterPass != null)
		{
			m_newCharacterPass.Init(_1 ?? Camera.main);
			m_newCharacterPass.EnableCharacterOutline = m_characterOutlineEnable;
			m_newCharacterPass.EnablePostOutline = m_outlineEnable;
			m_newCharacterPass.EnableBrightenEffect = m_birghtenEffectEnable;
			m_newCharacterPass.UpdateBrightenQualityMode = m_brightenEffectQualityMode;
		}
		Singleton<EventManager>.Instance._0024MNb(EventID.Character_Materail_Change, SetDataDirty);
	}

	public void AddActor(int _1, ActorBase _1)
	{
		if (!m_actorDict.ContainsKey(_1) && (!(m_newCharacterPass == null) || Singleton<BJCustomShadowMananger>.Instance.GetCustomShadowEnabled()) && !(_1 == null))
		{
			AddToDict(_1, GetRenderers(_1.gameObject));
			m_isDataDirty = true;
		}
	}

	public void AddActor(int _1, GameObject _1)
	{
		if (!m_actorDict.ContainsKey(_1) && (!(m_newCharacterPass == null) || Singleton<BJCustomShadowMananger>.Instance.GetCustomShadowEnabled()) && !(_1 == null))
		{
			AddToDict(_1, GetRenderers(_1));
			m_isDataDirty = true;
		}
	}

	private Renderer[] GetRenderers(GameObject _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return _1.GetComponentsInChildren<Renderer>(includeInactive: true);
	}

	private void AddToDict(int _1, Renderer[] _1)
	{
		if (!m_actorDict.TryGetValue(_1, out var value))
		{
			value = new List<Renderer>();
			m_actorDict.set_Item(_1, value);
		}
		value.Clear();
		foreach (Renderer renderer in _1)
		{
			if (!(renderer == null))
			{
				value.Add(renderer);
			}
		}
	}

	public void RemoveActor(int _1)
	{
		if (m_actorDict.ContainsKey(_1) && (!(m_newCharacterPass == null) || Singleton<BJCustomShadowMananger>.Instance.GetCustomShadowEnabled()))
		{
			m_actorDict.Remove(_1);
			m_isDataDirty = true;
		}
	}

	public void RemoveAll()
	{
		m_actorDict.Clear();
		m_isDataDirty = true;
	}

	public void Update()
	{
		if (!m_isDataDirty || (m_newCharacterPass == null && !Singleton<BJCustomShadowMananger>.Instance.GetCustomShadowEnabled()))
		{
			return;
		}
		m_tempRenderers.Clear();
		foreach (KeyValuePair<int, List<Renderer>> item in m_actorDict)
		{
			m_tempRenderers.AddRange(item.Value);
		}
		if (m_newCharacterPass != null)
		{
			m_newCharacterPass.SetCharacterInfos(m_tempRenderers);
		}
		Singleton<BJCustomShadowMananger>.Instance.DynamicObjRendersList = m_tempRenderers;
		m_isDataDirty = false;
	}

	public void SetDataDirty()
	{
		m_isDataDirty = true;
	}

	public void Clear()
	{
		m_actorDict.Clear();
		m_newCharacterPass = null;
		Singleton<EventManager>.Instance._0024pNb(EventID.Character_Materail_Change, SetDataDirty);
	}
}
