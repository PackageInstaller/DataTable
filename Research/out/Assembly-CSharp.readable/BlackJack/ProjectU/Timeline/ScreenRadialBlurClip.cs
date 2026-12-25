using System;
using UnityEngine;

namespace BlackJack.ProjectU.Timeline;

[Serializable]
public class ScreenRadialBlurClip : TimelineClipEx<ScreenRadialBlurBehaviour>
{
	public float m_blurFactor;

	public Vector2 m_blurCenter;
}
