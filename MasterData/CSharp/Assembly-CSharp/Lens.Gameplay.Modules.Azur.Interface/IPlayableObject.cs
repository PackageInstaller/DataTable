using Azur.Gameplay.Scan;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Interface;

public interface IPlayableObject : ICheckScan
{
	int id { get; }

	Vector3 Pos { get; }

	string tag { get; }

	PlayableObjectConfig Cfg { get; }

	PlayableUnit belongUnit { get; }

	int StateStep { get; }

	bool StateComplete { get; }

	Vector3 GetWorldPosition();
}
