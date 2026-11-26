using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("Entity碰撞与显示开关", 0)]
[Description("Entity碰撞与显示开关")]
public class EntityColliderAndViewActiveAction : EntityUpdateBaseAction
{
	[Name("是否激活", 0)]
	public BBParameter<bool> isActive;

	[Name("是否有渐隐/渐显过程", 0)]
	public BBParameter<int> useFade = 0;

	[Name("Fade时间", 0)]
	[ShowIf("useFadeInt", 1, false)]
	public BBParameter<float> fadeDuration = 1f;

	[Name("显示来源", 0)]
	public EntityVisibleData.EEntityVisibleSourceType visibleSourceType;

	private bool m_Finished = true;

	private bool m_Success;

	protected override EStartStatus OnStart()
	{
		if (entity == null || !entity.IsValid())
		{
			return EStartStatus.Failure;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return EStartStatus.Failure;
		}
		m_Finished = false;
		if (isActive.value)
		{
			DoSetActive(active: true);
			if (useFade.value == 1)
			{
				aliveEntity.GraduallyFade(visible: true, fadeDuration.value, () =>
				{
					m_Finished = true;
				});
			}
			else
			{
				m_Finished = true;
			}
		}
		else if (useFade.value == 1)
		{
			aliveEntity.GraduallyFade(visible: false, fadeDuration.value, () =>
			{
				DoSetActive(active: false);
				m_Finished = true;
			});
		}
		else
		{
			DoSetActive(active: false);
			m_Finished = true;
		}
		return EStartStatus.Running;
	}

	private void DoSetActive(bool active)
	{
		if (entity == null || !entity.IsValid())
		{
			m_Success = false;
			return;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			m_Success = false;
			return;
		}
		aliveEntity.SetColliderAndViewActive(active, visibleSourceType);
		m_Success = true;
	}

	protected override bool OnPlay()
	{
		if (m_Finished)
		{
			OnEndPlay(m_Success);
		}
		return true;
	}
}
