using System;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[Serializable]
public class TeamColorItem : VFXExtensionItemBase
{
	public ParticleSystem particleSystem;

	private ParticleSystemRenderer _renderer;

	public ParticleSystem.MinMaxGradient ally;

	public ParticleSystem.MinMaxGradient enemy;

	public ParticleSystemRenderer Renderer
	{
		get
		{
			if (_renderer == null)
			{
				_renderer = particleSystem.GetComponent<ParticleSystemRenderer>();
			}
			return _renderer;
		}
	}

	public void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam, VFXSpawnerTeamFlag teamFlag)
	{
		base.OnInit(owner, spawnParam);
		if (!(particleSystem == null))
		{
			particleSystem.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
			switch (teamFlag)
			{
			case VFXSpawnerTeamFlag.Enemy:
			{
				ParticleSystem.MainModule main2 = particleSystem.main;
				main2.startColor = enemy;
				Renderer.enabled = enemy.color.a > 0.01f;
				break;
			}
			case VFXSpawnerTeamFlag.Player:
			case VFXSpawnerTeamFlag.Teammate:
			{
				ParticleSystem.MainModule main = particleSystem.main;
				main.startColor = ally;
				Renderer.enabled = ally.color.a > 0.01f;
				break;
			}
			}
			particleSystem.Play(withChildren: false);
		}
	}

	public void SetSideViewCullEffect(bool active)
	{
		if (!(particleSystem == null))
		{
			particleSystem.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
			if (active)
			{
				ParticleSystem.MinMaxGradient startColor = enemy;
				startColor.color = new Color(enemy.color.r, enemy.color.g, enemy.color.b, enemy.color.a / 2f);
				ParticleSystem.MainModule main = particleSystem.main;
				main.startColor = startColor;
				Renderer.enabled = startColor.color.a > 0.01f;
			}
			else
			{
				ParticleSystem.MainModule main2 = particleSystem.main;
				main2.startColor = enemy;
				Renderer.enabled = enemy.color.a > 0.01f;
			}
			particleSystem.Play(withChildren: false);
		}
	}
}
