using System.Collections.Generic;

public static class UndoHelper
{
	public const int INVALID_UNDO = -1;

	public const Dictionary<string, object> INVALID_DATA = null;

	public static int Undo(this List<int> lst)
	{
		if (lst.Count >= 2)
		{
			lst.RemoveAt(lst.Count - 1);
			return lst.get_Item(lst.Count - 1);
		}
		return -1;
	}

	public static void Record(this List<int> lst, int data)
	{
		if (lst.Count >= UndoCtrl.inst.MaxUndoCount + 1)
		{
			lst.RemoveAt(0);
		}
		lst.Add(data);
	}

	public static Dictionary<string, object> Undo(this List<Dictionary<string, object>> lst)
	{
		if (lst.Count >= 2)
		{
			lst.RemoveAt(lst.Count - 1);
			return lst.get_Item(lst.Count - 1);
		}
		return null;
	}

	public static void Record(this List<Dictionary<string, object>> lst, Dictionary<string, object> data)
	{
		if (lst.Count >= UndoCtrl.inst.MaxUndoCount + 1)
		{
			lst.RemoveAt(0);
		}
		lst.Add(data);
	}

	public static void RemoveUndo(this IUndo undo)
	{
		UndoCtrl.inst.Remove(undo);
	}
}
