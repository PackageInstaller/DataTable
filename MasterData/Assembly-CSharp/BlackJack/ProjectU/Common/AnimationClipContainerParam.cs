using System;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class AnimationClipContainerParam
{
	[Header("动画")]
	public AnimationClip m_clip;

	[Header("参数1")]
	public string Param1;

	[Header("参数2")]
	public string Param2;
}
