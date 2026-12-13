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

	public override bool TryGet(string _1, ref float _1)
	{
		switch (_1)
		{
		case "Duration":
			_1 = m_duration;
			return true;
		case "Intensity":
			_1 = m_intensity;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, float _1)
	{
		switch (_1)
		{
		case "Duration":
			m_duration = _1;
			break;
		case "Intensity":
			m_intensity = _1;
			break;
		}
		base.Set(_1, _1);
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

	public override bool SetDataFromActionProcess(ActionProcess _1)
	{
		return base.SetDataFromActionProcess(_1);
	}

	protected override void OnStart()
	{
		if (m_camera != null)
		{
			if (m_tweener != null)
			{
				m_tweener.Kill(complete: true);
			}
			MonoSingleton<BattleSceneCameraManager>.Instance.UnitySceneRadialBlur(_1: true, m_intensity);
			int i = 1;
			m_tweener = DOTween.To(() => i, (int num) =>
			{
				i = num;
			}, 1, m_duration).OnComplete(() =>
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.UnitySceneRadialBlur(false);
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
