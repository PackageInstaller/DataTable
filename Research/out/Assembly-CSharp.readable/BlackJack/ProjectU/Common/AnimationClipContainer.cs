using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[CreateAssetMenu(menuName = "BlackJack/AnimationClipContainer")]
public class AnimationClipContainer : ScriptableObject
{
	[Header("存储动画列表")]
	public List<AnimationClipContainerParam> m_motions = new List<AnimationClipContainerParam>();
}
