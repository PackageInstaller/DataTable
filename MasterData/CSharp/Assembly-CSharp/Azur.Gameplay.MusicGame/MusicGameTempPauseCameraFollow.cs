using Azur.Gameplay.Graph.Blueprint;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

[Name("音乐节奏玩法 临时暂停相机跟随", 0)]
[Category("世界/玩法")]
[Description("音乐节奏玩法 临时暂停相机跟随")]
public class MusicGameTempPauseCameraFollow : WorldFlowNode
{
	private bool m_IsPausing;

	private Transform m_CachedTransform;

	protected override void RegisterPorts()
	{
		AddFlowInput("CacheHeroEntity", CacheHeroEntity, "CacheHeroEntity");
		AddFlowInput("Pause", OnPause, "Pause");
		AddFlowInput("Resume", OnResume, "Resume");
	}

	protected override void OnStop()
	{
		if (m_IsPausing)
		{
			ResumeCamera();
		}
	}

	private void OnPause(Flow f)
	{
		PauseCamera();
	}

	private void OnResume(Flow f)
	{
		ResumeCamera();
	}

	private void CacheHeroEntity(Flow f)
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			m_CachedTransform = heroEntity.transform.GetRawTransform();
		}
	}

	private void PauseCamera()
	{
		if ((bool)m_CachedTransform)
		{
			CameraManager.SetFollowTarget(m_CachedTransform);
			m_IsPausing = true;
		}
	}

	private void ResumeCamera()
	{
		if (m_IsPausing)
		{
			CameraManager.SetFollowTarget(null);
			m_IsPausing = false;
		}
	}
}
