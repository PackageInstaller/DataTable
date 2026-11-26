using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public enum EDormProcessFragmentBgAudio
{
	[InspectorName("不处理")]
	None,
	[InspectorName("禁用大世界音效(frag结束后自动恢复)")]
	MuteBg
}
