using CSnap.Core;
using UnityEngine;

public class LobbyRoleAnimationEffect
{
	public string vfxName;

	public GameObject gObj;

	public ParticleSystem particle;

	public void Play()
	{
		if (particle != null)
		{
			particle.Play();
		}
	}

	public void ClearData()
	{
		particle.Stop();
		MonoSingleton<LobbyFactory>.Instance.RecycleLobbyRoleAnimEffectGObj(this);
	}
}
