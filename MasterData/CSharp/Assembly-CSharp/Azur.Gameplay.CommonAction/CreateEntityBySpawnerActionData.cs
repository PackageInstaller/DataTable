using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class CreateEntityBySpawnerActionData : CommonActionDataBase
{
	public int index;

	public int spawnerId;

	public Vector3 position;

	public Vector3 rotation;

	protected override void OnSaveAsset()
	{
	}

	protected override bool OnGetEditorDirty()
	{
		return false;
	}
}
