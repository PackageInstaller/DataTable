using System.Collections.Generic;

namespace Lens.Gameplay.Story;

public struct FreedomDialogGroupData
{
	public Dictionary<int, FreedomDialogData> freedomDialogDataDict;

	public int groupId;

	public bool invokeExternalEndCbOnPlayEnd;

	public FreedomDialogData GetDataById(int id)
	{
		if (freedomDialogDataDict == null)
		{
			return default;
		}
		if (!freedomDialogDataDict.TryGetValue(id, out var value))
		{
			return default;
		}
		return value;
	}
}
