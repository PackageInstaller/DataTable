using System;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class ActorLightChangeDirClip : TimelineClipEx<ActorLightChangeDirBehaviour>
{
	public Vector3 dir;

	public float lerpTime;

	public bool m_isUseLocalDir;

	public Transform Owner { get; private set; }

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		Owner = _1.transform;
		return base.CreatePlayable(_1, _1);
	}
}
