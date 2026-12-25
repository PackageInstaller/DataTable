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

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		Owner = p2.transform;
		return base.CreatePlayable(p1, p2);
	}
}
