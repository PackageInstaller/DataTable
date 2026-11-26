using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Graph.Blueprint;

public class BasePlayableFlowNode : WorldUpdatableFlowNode
{
	public PlayableUnit Playable
	{
		get
		{
			PlayableObject playableObject;
			return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject);
		}
	}

	protected virtual bool listenPlayableStartEvent => false;

	protected virtual bool listenPlayableStopEvent => false;

	protected override void OnStart()
	{
		if (Playable?.node != null)
		{
			if (listenPlayableStartEvent)
			{
				Playable.node.OnPlayableStartEvent -= OnPlayableStart;
				Playable.node.OnPlayableStartEvent += OnPlayableStart;
			}
			if (listenPlayableStopEvent)
			{
				Playable.node.OnPlayableStopEvent -= OnPlayableStop;
				Playable.node.OnPlayableStopEvent += OnPlayableStop;
			}
		}
	}

	protected override void OnStop()
	{
		if (Playable?.node != null)
		{
			if (listenPlayableStartEvent)
			{
				Playable.node.OnPlayableStartEvent -= OnPlayableStart;
			}
			if (listenPlayableStopEvent)
			{
				Playable.node.OnPlayableStopEvent -= OnPlayableStop;
			}
		}
	}

	protected override void RegisterPorts()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnPlayableStart(PlayableUnit playable)
	{
	}

	protected virtual void OnPlayableStop(PlayableUnit playable)
	{
	}

	protected T GetOrAddModule<T>() where T : class, IPlayableModule
	{
		if (Playable == null)
		{
			MJLog.LogError("蓝图节点【{0}】:获取PlayableUnit失败，Graph：[{1}]，GraphTarget:[{2}]。", GetType().Name, graph?.name, graph?.graphTarget, ELogModule.Playable);
			return null;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("蓝图节点【{0}】:获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			MJLog.LogError("蓝图节点【{0}】:获取PlayableModuleComponent失败,无法添加玩法:[{1}]，Graph：[{2}]，GraphTarget:[{3}]。", GetType().Name, typeof(T).Name, graph?.name, graph?.graphTarget, ELogModule.Playable);
			return null;
		}
		if (!component.TryGetPlayableModule<T>(out var module))
		{
			return component.AddPlayableModule<T>();
		}
		return module;
	}
}
