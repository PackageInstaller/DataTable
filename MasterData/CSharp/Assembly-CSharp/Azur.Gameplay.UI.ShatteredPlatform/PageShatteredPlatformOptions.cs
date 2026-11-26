using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable.ShatteredPlatform;
using UnityEngine;

namespace Azur.Gameplay.UI.ShatteredPlatform;

public class PageShatteredPlatformOptions : UIOptions
{
	public ISpTargetSelectable targetSelectable;

	public IReadOnlyList<Transform> shootTargets;

	public Action<int> onTargetChange;

	public Action<int> onShortcutTargetChange;

	public Action onAttackClick;

	public Action onQuit;
}
