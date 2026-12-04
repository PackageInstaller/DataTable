using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryNpc : IReusableClass
{
	private StoryNpcEntity _entity;

	public GameObject gameObject;

	public Transform transform;

	public Animator animator;

	private List<Renderer> _enableRenderers;

	public StoryNpcEntity entity
	{
		get
		{
			return _entity;
		}
		set
		{
			if (_entity != null)
			{
				StoryNpcEntity storyNpcEntity = _entity;
				_entity = null;
				ManagerCenter.Entity.HideEntity(storyNpcEntity);
			}
			_entity = value;
		}
	}

	public uint MaxStore => 5u;

	public void Show()
	{
		if (_enableRenderers == null)
		{
			return;
		}
		for (int i = 0; i < _enableRenderers.Count; i++)
		{
			if (_enableRenderers != null)
			{
				_enableRenderers.get_Item(i).enabled = true;
			}
		}
		ListPool<Renderer>.Put(_enableRenderers);
		_enableRenderers = null;
	}

	public void Hide()
	{
		_enableRenderers = ListPool<Renderer>.Get();
		CharacterToneShading component = gameObject.GetComponent<CharacterToneShading>();
		Renderer[] array = ((component != null && component.meshRenderers != null) ? component.meshRenderers : gameObject.GetComponentsInChildren<Renderer>(includeInactive: true));
		foreach (Renderer renderer in array)
		{
			if (renderer.enabled)
			{
				renderer.enabled = false;
				_enableRenderers.Add(renderer);
			}
		}
	}

	public void OnReset()
	{
		Show();
		entity = null;
		gameObject = null;
		transform = null;
		animator = null;
	}
}
