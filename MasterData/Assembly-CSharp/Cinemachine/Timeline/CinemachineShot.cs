using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Cinemachine.Timeline;

public sealed class CinemachineShot : PlayableAsset, IPropertyPreview
{
	public ExposedReference<CinemachineVirtualCameraBase> VirtualCamera;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		ScriptPlayable<CinemachineShotPlayable> scriptPlayable = ScriptPlayable<CinemachineShotPlayable>.Create(_1);
		scriptPlayable.GetBehaviour().VirtualCamera = VirtualCamera.Resolve(_1.GetResolver());
		return scriptPlayable;
	}

	public void GatherProperties(PlayableDirector _1, IPropertyCollector _1)
	{
		_1.AddFromName<Transform>("m_LocalPosition.x");
		_1.AddFromName<Transform>("m_LocalPosition.y");
		_1.AddFromName<Transform>("m_LocalPosition.z");
		_1.AddFromName<Transform>("m_LocalRotation.x");
		_1.AddFromName<Transform>("m_LocalRotation.y");
		_1.AddFromName<Transform>("m_LocalRotation.z");
		_1.AddFromName<Camera>("field of view");
		_1.AddFromName<Camera>("near clip plane");
		_1.AddFromName<Camera>("far clip plane");
	}
}
