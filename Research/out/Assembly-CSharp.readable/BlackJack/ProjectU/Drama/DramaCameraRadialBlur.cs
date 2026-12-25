using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaCameraRadialBlur : DramaBase
{
	private Camera m_camera;

	private Tweener m_tweener;

	private float m_duration = 0.1f;

	private float m_intensity = 0.025f;

	public override bool TryGet(string p1, ref float p2)
	{
		switch (p1)
		{
		case "Duration":
			p2 = m_duration;
			return true;
		case "Intensity":
			p2 = m_intensity;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override void Set(string p1, float p2)
	{
		switch (p1)
		{
		case "Duration":
			m_duration = p2;
			break;
		case "Intensity":
			m_intensity = p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		m_camera = Camera.main;
		if (m_camera == null)
		{
			return false;
		}
		base.ParseData();
		return true;
	}

	public override bool SetDataFromActionProcess(ActionProcess p1)
	{
		return base.SetDataFromActionProcess(p1);
	}

	protected override void OnStart()
	{
		if (m_camera != null)
		{
			if (m_tweener != null)
			{
				m_tweener.Kill(complete: true);
			}
			MonoSingleton<BattleSceneCameraManager>.Instance.UnitySceneRadialBlur(p1: true, m_intensity);
			int i = 1;
			m_tweener = DOTween.To(() => i, (int p1) =>
			{
				i = p1;
			}, 1, m_duration).OnComplete(() =>
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.UnitySceneRadialBlur(p1: false);
				OnCompelteShake();
			});
		}
		base.OnStart();
	}

	private void OnCompelteShake()
	{
		mbCheckEnd = true;
	}

	public override void Stop()
	{
		if (!mbCheckEnd && m_tweener != null && m_tweener.IsActive())
		{
			m_tweener.Kill(complete: true);
		}
		base.Stop();
	}
}
