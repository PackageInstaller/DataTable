using System;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public abstract class EEPCommonActionDataBase : ICommonActionData
{
	public ECommonActionFailMode failMode;

	public void SaveAsset()
	{
		OnSaveAsset();
	}

	protected virtual bool OnSaveAsset()
	{
		return true;
	}

	public bool GetEditorDirty()
	{
		return OnGetEditorDirty();
	}

	protected virtual bool OnGetEditorDirty()
	{
		return true;
	}
}
