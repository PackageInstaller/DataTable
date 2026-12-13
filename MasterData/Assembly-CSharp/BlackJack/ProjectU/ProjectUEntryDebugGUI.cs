using System.Collections;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU;

public class ProjectUEntryDebugGUI : DebugGUI
{
	private void Awake()
	{
		StartCoroutine(OnEnterGame());
	}

	private IEnumerator OnEnterGame()
	{
		ProjectUGameLauncher.IsDebugUITaskEntry = false;
		yield return null;
		Object.Destroy(this);
	}

	private void OnGUI()
	{
	}
}
