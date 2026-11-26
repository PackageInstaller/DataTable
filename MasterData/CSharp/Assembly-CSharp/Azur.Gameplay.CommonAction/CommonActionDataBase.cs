using System;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public abstract class CommonActionDataBase : ICommonActionData
{
	public void SaveAsset()
	{
		OnSaveAsset();
	}

	protected abstract void OnSaveAsset();

	public bool GetEditorDirty()
	{
		return OnGetEditorDirty();
	}

	protected abstract bool OnGetEditorDirty();
}
