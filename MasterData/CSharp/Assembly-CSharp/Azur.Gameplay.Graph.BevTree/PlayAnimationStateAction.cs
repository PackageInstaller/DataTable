using Azur.Gameplay.EditorTool.NpcAnimation;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("播放Entity动画状态", 0)]
[Description("根据选取的动画名切换动画状态，如果存在start-loop-end动画，会自动切换")]
public class PlayAnimationStateAction : CommonUpdateBaseAction
{
	public enum EAnimStateType
	{
		NPC
	}

	[Name("动画状态类型", 0)]
	public EAnimStateType animStateType;

	[Name("NPC动画状态名", 0)]
	[NpcAnimationCanvas]
	public BBParameter<string> npcAnimName;

	[Name("最大时间", 0)]
	public BBParameter<float> maxTime = 0f;

	[Name("正在播放时不重播", 0)]
	public BBParameter<bool> lazyRestart = false;

	[Name("输出: 是否预加载完成", 0)]
	public BBParameter<bool> isPreloadFinish;

	private int m_AnimPlayRID;

	private string m_PlayingAnimName;

	protected override EStartStatus OnStart()
	{
		BBParameter<bool> bBParameter = lazyRestart;
		if (bBParameter != null && bBParameter.value && m_AnimPlayRID != 0 && m_PlayingAnimName == npcAnimName.value)
		{
			return EStartStatus.Running;
		}
		if (entity.entity is WorldEntity worldEntity)
		{
			SetPreloadFinish(value: false);
			string value = npcAnimName.value;
			worldEntity.PlayWorldAnimation(value, maxTime.value, OnAnimationEnd, OnAnimationStart, 0, OnPreloadFinish);
			return EStartStatus.Running;
		}
		SetPreloadFinish(value: true);
		return EStartStatus.Failure;
	}

	protected override bool OnPlay()
	{
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (m_AnimPlayRID != 0)
		{
			if (entity.entity is WorldEntity worldEntity)
			{
				worldEntity.StopWorldAnimation(m_AnimPlayRID);
			}
			m_AnimPlayRID = 0;
			m_PlayingAnimName = null;
		}
	}

	private void OnAnimationStart(int animRID)
	{
		m_AnimPlayRID = animRID;
		if (m_AnimPlayRID != 0)
		{
			m_PlayingAnimName = npcAnimName.value;
		}
	}

	private void OnPreloadFinish(bool complete)
	{
		SetPreloadFinish(value: true);
	}

	private void OnAnimationEnd(bool success)
	{
		m_AnimPlayRID = 0;
		m_PlayingAnimName = null;
		OnEndPlay(success);
	}

	private void SetPreloadFinish(bool value)
	{
		if (isPreloadFinish != null)
		{
			isPreloadFinish.value = value;
		}
	}
}
