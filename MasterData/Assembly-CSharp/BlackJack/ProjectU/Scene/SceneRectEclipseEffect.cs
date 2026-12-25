using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class SceneRectEclipseEffect
{
	private bool m_isInit;

	private long m_upInstanceId;

	private long m_downInstanceId;

	private long m_leftInstanceId;

	private long m_rightInstanceId;

	private long m_leftUpInstanceId;

	private long m_leftDownInstanceId;

	private long m_rightUpInstanceId;

	private long m_rightDownInstanceId;

	private Transform m_up;

	private Transform m_down;

	private Transform m_left;

	private Transform m_right;

	private Transform m_leftUp;

	private Transform m_leftDown;

	private Transform m_rightUp;

	private Transform m_rightDown;

	private void Init()
	{
		Transform transform = Singleton<BattleSceneManager>.Instance.SceneEffectRoot.transform;
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX4_ABS/Fog_FX/Prefab/FX_FogHorn.prefab");
		if (resource != null)
		{
			m_leftUpInstanceId = Singleton<BattleSceneEffectManager>.Instance.Play4LoopEffect(resource.transform, MapType.E_MAIN, transform);
			m_leftUp = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_leftUpInstanceId);
			if (m_leftUp != null)
			{
				m_leftUp.eulerAngles = new Vector3(-90f, 0f, 0f);
			}
			m_rightUpInstanceId = Singleton<BattleSceneEffectManager>.Instance.Play4LoopEffect(resource.transform, MapType.E_MAIN, transform);
			m_rightUp = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_rightUpInstanceId);
			if (m_rightUp != null)
			{
				m_rightUp.eulerAngles = new Vector3(-90f, 90f, 0f);
			}
			m_leftDownInstanceId = Singleton<BattleSceneEffectManager>.Instance.Play4LoopEffect(resource.transform, MapType.E_MAIN, transform);
			m_leftDown = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_leftDownInstanceId);
			if (m_leftDown != null)
			{
				m_leftDown.eulerAngles = new Vector3(-90f, -90f, 0f);
			}
			m_rightDownInstanceId = Singleton<BattleSceneEffectManager>.Instance.Play4LoopEffect(resource.transform, MapType.E_MAIN, transform);
			m_rightDown = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_rightDownInstanceId);
			if (m_rightDown != null)
			{
				m_rightDown.eulerAngles = new Vector3(-90f, 180f, 0f);
			}
		}
		GameObject resource2 = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX4_ABS/Fog_FX/Prefab/FX_FogEdge.prefab");
		if (resource2 != null)
		{
			m_upInstanceId = Singleton<BattleSceneEffectManager>.Instance.Play4LoopEffect(resource2.transform, MapType.E_MAIN, transform);
			m_up = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_upInstanceId);
			if (m_up != null)
			{
				m_up.eulerAngles = new Vector3(-90f, 0f, 0f);
			}
			m_downInstanceId = Singleton<BattleSceneEffectManager>.Instance.Play4LoopEffect(resource2.transform, MapType.E_MAIN, transform);
			m_down = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_downInstanceId);
			if (m_down != null)
			{
				m_down.eulerAngles = new Vector3(-90f, 180f, 0f);
			}
			m_leftInstanceId = Singleton<BattleSceneEffectManager>.Instance.Play4LoopEffect(resource2.transform, MapType.E_MAIN, transform);
			m_left = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_leftInstanceId);
			if (m_left != null)
			{
				m_left.eulerAngles = new Vector3(-90f, -90f, 0f);
			}
			m_rightInstanceId = Singleton<BattleSceneEffectManager>.Instance.Play4LoopEffect(resource2.transform, MapType.E_MAIN, transform);
			m_right = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_rightInstanceId);
			if (m_right != null)
			{
				m_right.eulerAngles = new Vector3(-90f, 90f, 0f);
			}
		}
	}

	public void Clear()
	{
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_upInstanceId);
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_downInstanceId);
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_leftInstanceId);
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_rightInstanceId);
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_leftUpInstanceId);
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_leftDownInstanceId);
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_rightUpInstanceId);
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_rightDownInstanceId);
		m_upInstanceId = 0L;
		m_downInstanceId = 0L;
		m_leftInstanceId = 0L;
		m_rightInstanceId = 0L;
		m_leftUpInstanceId = 0L;
		m_leftDownInstanceId = 0L;
		m_rightUpInstanceId = 0L;
		m_rightDownInstanceId = 0L;
		m_isInit = false;
	}

	public void UpdateEffectPosition(Grid2D p1, Grid2D p2)
	{
		if (!m_isInit)
		{
			Init();
			m_isInit = true;
		}
		if (m_up != null)
		{
			m_up.position = new Vector3((float)p1.m_x + (float)(p2.m_x - p1.m_x) / 2f, 0f, p2.m_y + 1);
			m_up.localScale = new Vector3(p2.m_x - p1.m_x, 1f, 1f);
		}
		if (m_down != null)
		{
			m_down.position = new Vector3((float)p1.m_x + (float)(p2.m_x - p1.m_x) / 2f, 0f, p1.m_y - 1);
			m_down.localScale = new Vector3(p2.m_x - p1.m_x, 1f, 1f);
		}
		if (m_left != null)
		{
			m_left.position = new Vector3(p1.m_x - 1, 0f, (float)p1.m_y + (float)(p2.m_y - p1.m_y) / 2f);
			m_left.localScale = new Vector3(p2.m_y - p1.m_y, 1f, 1f);
		}
		if (m_right != null)
		{
			m_right.position = new Vector3(p2.m_x + 1, 0f, (float)p1.m_y + (float)(p2.m_y - p1.m_y) / 2f);
			m_right.localScale = new Vector3(p2.m_y - p1.m_y, 1f, 1f);
		}
		if (m_leftUp != null)
		{
			m_leftUp.position = new Vector3(p1.m_x - 1, 0f, p2.m_y + 1);
		}
		if (m_leftDown != null)
		{
			m_leftDown.position = new Vector3(p1.m_x - 1, 0f, p1.m_y - 1);
		}
		if (m_rightUp != null)
		{
			m_rightUp.position = new Vector3(p2.m_x + 1, 0f, p2.m_y + 1);
		}
		if (m_rightDown != null)
		{
			m_rightDown.position = new Vector3(p2.m_x + 1, 0f, p1.m_y - 1);
		}
	}
}
