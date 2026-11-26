using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PuzzleStatePlayer : MonoBehaviour
{
	public string stateName;

	public bool defaultPlay;

	[SerializeReference]
	public List<PuzzleStateSubPlayerBase> subPlayerList = new List<PuzzleStateSubPlayerBase>();

	private bool m_IsPlaying;

	protected void OnEnable()
	{
		if (defaultPlay)
		{
			StartPlay();
		}
	}

	protected void OnDisable()
	{
		StopPlay();
	}

	public void StartPlay()
	{
		if (!m_IsPlaying)
		{
			m_IsPlaying = true;
			for (int i = 0; i < subPlayerList.Count; i++)
			{
				subPlayerList.get_Item(i).Start();
			}
		}
	}

	public void StopPlay()
	{
		if (m_IsPlaying)
		{
			m_IsPlaying = false;
			for (int i = 0; i < subPlayerList.Count; i++)
			{
				subPlayerList.get_Item(i).Stop();
			}
		}
	}
}
