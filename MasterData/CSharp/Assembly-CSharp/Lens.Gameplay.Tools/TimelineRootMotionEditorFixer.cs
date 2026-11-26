using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteAlways]
[RequireComponent(typeof(Animator))]
public class TimelineRootMotionEditorFixer : MonoBehaviour
{
	private Animator animator;

	private Transform global;

	private Vector3 m_lastRootPosition;
}
