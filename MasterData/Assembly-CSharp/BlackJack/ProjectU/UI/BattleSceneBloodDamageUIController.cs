using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleSceneBloodDamageUIController : UIControllerBase
{
	private readonly Queue<DamageUIController> m_skillAnnounceContainer = new Queue<DamageUIController>();

	protected readonly List<DamageUIController> m_skillAnnounces = new List<DamageUIController>();

	protected readonly List<ActorDamageParam> m_damageParam = new List<ActorDamageParam>();

	private bool m_cameraTopViewFlag;

	private GameObject m_damageUIPrefab;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected PrefabResourceContainer m_resourceContainer;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_sceneDamageRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Singleton<EventManager>.Instance._0024QNb<bool>(EventID.BaseSceneCameraSwitch, EventOnBaseCameraSwitch);
		m_damageUIPrefab = m_resourceContainer.GetAsset<GameObject>("DamageUIPrefab");
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024tNb<bool>(EventID.BaseSceneCameraSwitch, EventOnBaseCameraSwitch);
		foreach (DamageUIController item in m_skillAnnounceContainer)
		{
			item.Clear();
		}
		foreach (DamageUIController skillAnnounce in m_skillAnnounces)
		{
			skillAnnounce.Clear();
		}
		m_skillAnnounceContainer.Clear();
		m_skillAnnounces.Clear();
		m_damageParam.Clear();
	}

	public void ShowDamageText(ActorDamageParam _1)
	{
		if (!CheckIsFireImmediately(_1.m_actorId))
		{
			m_damageParam.Add(_1);
		}
		else if (Grid2D._0024Bfb(_1.m_grid, Grid2D.Null) && !CheckIsFireImmediately(_1.m_grid))
		{
			m_damageParam.Add(_1);
		}
		else
		{
			ShowDamage(_1, 1.1f);
		}
	}

	private void ShowDamage(ActorDamageParam _1, float _1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1.m_actorId);
		if (sceneActor == null && Grid2D._0024bfb(_1.m_grid, Grid2D.Null))
		{
			return;
		}
		DamageUIController damageUIController;
		if (m_skillAnnounceContainer.Count > 0)
		{
			damageUIController = m_skillAnnounceContainer.Dequeue();
			damageUIController.gameObject.SetActive(value: true);
		}
		else
		{
			if (!(m_damageUIPrefab != null))
			{
				Debug.LogError("SkillAnnouncePrefab not exist");
				return;
			}
			damageUIController = GameObjectUtility.AddControllerToGameObject<DamageUIController>(GameObjectInstanteUtil.Instantiate(m_damageUIPrefab));
			damageUIController.transform.SetParent(m_sceneDamageRoot, worldPositionStays: false);
			damageUIController.transform.localScale = Vector3.one;
		}
		damageUIController.transform.SetAsLastSibling();
		damageUIController.ShowDamage(_1, sceneActor, m_cameraTopViewFlag);
		m_skillAnnounces.Add(damageUIController);
		StartCoroutine(ReleaseDamageText(damageUIController, _1));
	}

	private IEnumerator ReleaseDamageText(DamageUIController _1, float _1)
	{
		yield return new WaitForSeconds(_1);
		if (_1.gameObject.activeSelf)
		{
			_1.SetActiveSafely(_1: false);
		}
		m_skillAnnounces.Remove(_1);
		m_skillAnnounceContainer.Enqueue(_1);
		ProcessNextDamage(_1.ActorId, _1.Grid);
	}

	private bool CheckIsFireImmediately(int _1)
	{
		foreach (DamageUIController skillAnnounce in m_skillAnnounces)
		{
			if (_1 == skillAnnounce.ActorId)
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckIsFireImmediately(Grid2D _1)
	{
		foreach (DamageUIController skillAnnounce in m_skillAnnounces)
		{
			if (Grid2D._0024bfb(_1, skillAnnounce.Grid))
			{
				return false;
			}
		}
		return true;
	}

	private void ProcessNextDamage(int _1, Grid2D _1)
	{
		ActorDamageParam actorDamageParam = null;
		if (Grid2D._0024Bfb(_1, Grid2D.Null))
		{
			foreach (ActorDamageParam item in m_damageParam)
			{
				if (Grid2D._0024bfb(item.m_grid, _1))
				{
					actorDamageParam = item;
					break;
				}
			}
		}
		else
		{
			foreach (ActorDamageParam item2 in m_damageParam)
			{
				if (item2.m_actorId == _1)
				{
					actorDamageParam = item2;
					break;
				}
			}
		}
		m_damageParam.Remove(actorDamageParam);
		if (actorDamageParam != null)
		{
			ShowDamage(actorDamageParam, 0.3f);
		}
	}

	private void EventOnBaseCameraSwitch(bool _1)
	{
		m_cameraTopViewFlag = _1;
	}
}
