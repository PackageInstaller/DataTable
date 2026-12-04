using UnityEngine;

namespace CSnap.Client;

public class SoundRangeShow : MonoBehaviour
{
	public Color color = Color.yellow;

	private bool isSelected;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDrawGizmos()
	{
		if (!Application.isPlaying || isSelected)
		{
			DrawOutline();
		}
	}

	private void DrawOutline()
	{
		Gizmos.color = color;
		Gizmos.DrawWireCube(transform.position, transform.localScale);
	}
}
