using System.Collections.Generic;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[ExecuteAlways]
[RequireComponent(typeof(PlayableDirector))]
public class SyncAssetActive : MonoBehaviour, IStreamRefHolder
{
	public List<GameObject> syncAssetList = new List<GameObject>();

	public TimelineAssetActiveManager manager;

	public bool EnabledMark { get; private set; }

	public EStreamRefHolder HolderKind => EStreamRefHolder.SyncAssetActive;

	private void OnEnable()
	{
		EnabledMark = true;
		if ((bool)manager)
		{
			manager.OnChildActiveChange(this);
		}
	}

	private void OnDisable()
	{
		EnabledMark = false;
		if ((bool)manager)
		{
			manager.OnChildActiveChange(this);
		}
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (syncAssetList == null)
		{
			return;
		}
		for (int i = 0; i < syncAssetList.Count; i++)
		{
			if ((bool)syncAssetList.get_Item(i))
			{
				outSlots.Add(new StreamRefSlot
				{
					slot = i,
					target = syncAssetList.get_Item(i).transform
				});
			}
		}
	}

	public void RestoreStreamRef(int slot, Transform newTarget)
	{
		if (!newTarget)
		{
			return;
		}
		if (syncAssetList == null)
		{
			syncAssetList = new List<GameObject>();
		}
		GameObject gameObject = newTarget.gameObject;
		if (!syncAssetList.Contains(gameObject))
		{
			syncAssetList.Add(gameObject);
			if ((bool)manager)
			{
				manager.RefreshActiveState(gameObject);
			}
		}
	}
}
