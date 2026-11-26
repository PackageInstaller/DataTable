using System;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public abstract class BaseDebugAction
{
	public string Category;

	public string Group;

	public string SaveKey;

	public string DisplayName;

	public KeyCode ShortCut;

	public KeyCode SubShortCut;

	public IPanelProvider extraPanelProvider;

	public Action<bool> OnActiveChanged;

	public Action<float> OnActiveUpdate;

	public bool ButtonOnclick { get; set; }

	public bool Active { get; set; }
}
