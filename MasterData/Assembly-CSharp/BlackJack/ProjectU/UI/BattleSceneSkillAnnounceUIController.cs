using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleSceneSkillAnnounceUIController : UIControllerBase
{
	private readonly Queue<SkillHeadAnnounceUIController> m_skillAnnounceContainer = new Queue<SkillHeadAnnounceUIController>();

	protected readonly List<SkillHeadAnnounceUIController> m_skillAnnounces = new List<SkillHeadAnnounceUIController>();

	private GameObject m_skillAnnouncePrefab;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected PrefabResourceContainer m_resourceContainer;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_skillAnnounceRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillAnnouncePrefab = m_resourceContainer.GetAsset<GameObject>("SkillAnnouncePrefab");
	}

	public override void Clear()
	{
		base.Clear();
		foreach (SkillHeadAnnounceUIController item in m_skillAnnounceContainer)
		{
			item.Clear();
		}
		m_skillAnnounceContainer.Clear();
		foreach (SkillHeadAnnounceUIController skillAnnounce in m_skillAnnounces)
		{
			skillAnnounce.Clear();
		}
		m_skillAnnounces.Clear();
	}

	public void ShowAnnounce(SceneActorBase _1, EAnnounceType _1, int _1, int _1, Action _1 = null)
	{
		SkillHeadAnnounceUIController skillHeadAnnounceUIController;
		if (m_skillAnnounceContainer.Count > 0)
		{
			skillHeadAnnounceUIController = m_skillAnnounceContainer.Dequeue();
			skillHeadAnnounceUIController.gameObject.SetActive(value: true);
		}
		else
		{
			if (!(m_skillAnnouncePrefab != null))
			{
				Debug.LogError("SkillAnnouncePrefab not exist");
				return;
			}
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_skillAnnouncePrefab);
			PrefabControllerCreater.CreateAllControllers(gameObject);
			skillHeadAnnounceUIController = gameObject.GetComponent<SkillHeadAnnounceUIController>();
		}
		skillHeadAnnounceUIController.transform.SetParent(m_skillAnnounceRoot, worldPositionStays: false);
		skillHeadAnnounceUIController.transform.localScale = Vector3.one;
		skillHeadAnnounceUIController.transform.SetAsLastSibling();
		float num = skillHeadAnnounceUIController.Initialize(_1, _1, _1, _1);
		m_skillAnnounces.Add(skillHeadAnnounceUIController);
		StartCoroutine(IESkillAnnounce(skillHeadAnnounceUIController, num, _1));
	}

	private IEnumerator IESkillAnnounce(SkillHeadAnnounceUIController _1, float _1, Action _1 = null)
	{
		yield return new WaitForSeconds(_1);
		if (_1.gameObject.activeSelf)
		{
			_1.gameObject.SetActive(value: false);
		}
		m_skillAnnounces.Remove(_1);
		m_skillAnnounceContainer.Enqueue(_1);
		_1?.Invoke();
	}
}
