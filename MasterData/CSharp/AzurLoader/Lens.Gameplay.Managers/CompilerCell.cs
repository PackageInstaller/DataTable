using UnityEngine;

namespace Lens.Gameplay.Managers;

public class CompilerCell : MonoBehaviour
{
	private bool m_IsOpenCell;

	public void SetCompilerState(bool isStart)
	{
		m_IsOpenCell = isStart;
	}

	public void PlayerStartAnimator()
	{
	}

	public void PlayerStopAnimator()
	{
	}
}
