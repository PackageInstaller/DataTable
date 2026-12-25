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
		Singleton<EventManager>.Instance._0024Wob<bool>(EventID.BaseSceneCameraSwitch, EventOnBaseCameraSwitch);
		m_damageUIPrefab = m_resourceContainer.GetAsset<GameObject>("DamageUIPrefab");
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024zob<bool>(EventID.BaseSceneCameraSwitch, EventOnBaseCameraSwitch);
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

	public void ShowDamageText(ActorDamageParam p1)
	{
		if (!CheckIsFireImmediately(p1.m_actorId))
		{
			m_damageParam.Add(p1);
		}
		else if (Grid2D._0024HFb(p1.m_grid, Grid2D.Null) && !CheckIsFireImmediately(p1.m_grid))
		{
			m_damageParam.Add(p1);
		}
		else
		{
			ShowDamage(p1, 1.1f);
		}
	}

	private void ShowDamage(ActorDamageParam p1, float p2)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1.m_actorId);
		if (sceneActor == null && Grid2D._0024hFb(p1.m_grid, Grid2D.Null))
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
		damageUIController.ShowDamage(p1, sceneActor, m_cameraTopViewFlag);
		m_skillAnnounces.Add(damageUIController);
		StartCoroutine(ReleaseDamageText(damageUIController, p2));
	}

	private IEnumerator ReleaseDamageText(DamageUIController p1, float p2)
	{
		yield return new WaitForSeconds(p2);
		if (p1.gameObject.activeSelf)
		{
			p1.SetActiveSafely(p2: false);
		}
		m_skillAnnounces.Remove(p1);
		m_skillAnnounceContainer.Enqueue(p1);
		ProcessNextDamage(p1.ActorId, p1.Grid);
	}

	private bool CheckIsFireImmediately(int p1)
	{
		foreach (DamageUIController skillAnnounce in m_skillAnnounces)
		{
			if (p1 == skillAnnounce.ActorId)
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckIsFireImmediately(Grid2D p1)
	{
		foreach (DamageUIController skillAnnounce in m_skillAnnounces)
		{
			if (Grid2D._0024hFb(p1, skillAnnounce.Grid))
			{
				return false;
			}
		}
		return true;
	}

	private void ProcessNextDamage(int p1, Grid2D p2)
	{
		ActorDamageParam actorDamageParam = null;
		if (Grid2D._0024HFb(p2, Grid2D.Null))
		{
			foreach (ActorDamageParam item in m_damageParam)
			{
				if (Grid2D._0024hFb(item.m_grid, p2))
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
				if (item2.m_actorId == p1)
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

	private void EventOnBaseCameraSwitch(bool p1)
	{
		m_cameraTopViewFlag = p1;
	}
}
