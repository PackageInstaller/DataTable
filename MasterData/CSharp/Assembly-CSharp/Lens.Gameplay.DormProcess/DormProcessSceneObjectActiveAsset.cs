using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessSceneObjectActiveAsset : PlayableBehaviour
{
	[Serializable]
	public enum ESceneObjectType
	{
		WorldObject,
		DormFurniture
	}

	[Serializable]
	public class SceneObjectParam
	{
		public ESceneObjectType TargetType;

		public int TargetId;
	}

	public List<SceneObjectParam> ParamList;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		OnHideAllObject();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		OnResetAllObject();
	}

	private void OnHideAllObject()
	{
		if (!Application.isPlaying || ParamList == null || ParamList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < ParamList.Count; i++)
		{
			SceneObjectParam sceneObjectParam = ParamList.get_Item(i);
			if (sceneObjectParam.TargetId > 0)
			{
				if (sceneObjectParam.TargetType == ESceneObjectType.WorldObject)
				{
					AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldMapId(isVisible: false, AzurWorld.Instance.CurWorldId, sceneObjectParam.TargetId, EEntityHideSource.DormProcess);
				}
				else if (sceneObjectParam.TargetType == ESceneObjectType.DormFurniture)
				{
					AzurWorld.HomeDormMgr.OnSetFurnitureVisible(isVisible: false, sceneObjectParam.TargetId, EEntityHideSource.DormProcess);
				}
			}
		}
	}

	private void OnResetAllObject()
	{
		if (!Application.isPlaying || ParamList == null || ParamList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < ParamList.Count; i++)
		{
			SceneObjectParam sceneObjectParam = ParamList.get_Item(i);
			if (sceneObjectParam.TargetId > 0)
			{
				if (sceneObjectParam.TargetType == ESceneObjectType.WorldObject)
				{
					AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldMapId(isVisible: true, AzurWorld.Instance.CurWorldId, sceneObjectParam.TargetId, EEntityHideSource.DormProcess);
				}
				else if (sceneObjectParam.TargetType == ESceneObjectType.DormFurniture)
				{
					AzurWorld.HomeDormMgr.OnSetFurnitureVisible(isVisible: true, sceneObjectParam.TargetId, EEntityHideSource.DormProcess);
				}
			}
		}
	}
}
