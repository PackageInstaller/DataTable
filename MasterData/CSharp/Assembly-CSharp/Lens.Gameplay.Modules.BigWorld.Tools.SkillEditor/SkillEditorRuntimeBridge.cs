using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools.SkillEditor;

public static class SkillEditorRuntimeBridge
{
	public static RenderTexture previewRT;

	public static bool autoReload = true;

	public static bool autoReplay = true;

	public static int currentPreviewSkillId = -1;

	public static readonly HashSet<int> dirtySkillIds = new HashSet<int>();

	public static bool isPreviewSceneReady;

	public static event Action<int, bool> OnSkillHotReloadRequest;

	public static void NotifySkillChanged(int skillId)
	{
		if (autoReload)
		{
			OnSkillHotReloadRequest?.Invoke(skillId, arg2: false);
		}
	}

	public static void RequestManualReload(int skillId, bool forceRecreate = false)
	{
		if (skillId > 0)
		{
			OnSkillHotReloadRequest?.Invoke(skillId, forceRecreate);
		}
	}

	public static void Reset()
	{
		previewRT = null;
		currentPreviewSkillId = -1;
		OnSkillHotReloadRequest = null;
		dirtySkillIds.Clear();
		isPreviewSceneReady = false;
	}
}
