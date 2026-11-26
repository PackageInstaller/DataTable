using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public interface IPrefabVisibilityProvider : IDisposable
{
	bool IsDirty { get; }

	int ConfigVersion { get; }

	List<PrefabInfo> PrefabInfoList { get; }

	List<string> PrefabNames { get; }

	string SettingsPrefabPath { get; }

	void LoadConfig(string sceneName, string platform);

	void Update(Vector3 cameraPos);

	HashSet<int> GetDynamicVisiblePrefabs();

	List<int> GetStablePrefabIndices();

	void Clear();
}
