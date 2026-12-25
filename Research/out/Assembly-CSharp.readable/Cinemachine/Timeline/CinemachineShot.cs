using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Cinemachine.Timeline;

public sealed class CinemachineShot : PlayableAsset, IPropertyPreview
{
	public ExposedReference<CinemachineVirtualCameraBase> VirtualCamera;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		ScriptPlayable<CinemachineShotPlayable> scriptPlayable = ScriptPlayable<CinemachineShotPlayable>.Create(p1);
		scriptPlayable.GetBehaviour().VirtualCamera = VirtualCamera.Resolve(p1.GetResolver());
		return scriptPlayable;
	}

	public void GatherProperties(PlayableDirector p1, IPropertyCollector p2)
	{
		p2.AddFromName<Transform>("m_LocalPosition.x");
		p2.AddFromName<Transform>("m_LocalPosition.y");
		p2.AddFromName<Transform>("m_LocalPosition.z");
		p2.AddFromName<Transform>("m_LocalRotation.x");
		p2.AddFromName<Transform>("m_LocalRotation.y");
		p2.AddFromName<Transform>("m_LocalRotation.z");
		p2.AddFromName<Camera>("field of view");
		p2.AddFromName<Camera>("near clip plane");
		p2.AddFromName<Camera>("far clip plane");
	}
}
