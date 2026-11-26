using System.Collections.Generic;

namespace Lens.Gameplay.Managers;

public sealed class SetterDebugSnapshot
{
	public readonly string title;

	public readonly ISetter setter;

	public readonly int foldKey;

	internal SetterDebugSnapshotBuilder.ISetterDebugAdapter drawAdapter;

	public string headerText;

	public bool isValid;

	public string invalidTypeText;

	public string defaultText;

	public string strategyText;

	public bool hasCurrentLine;

	public SetterDataLineSnapshot currentLine;

	public int conflictCount;

	public string conflictTitle;

	public List<SetterDataLineSnapshot> conflictLines;

	public SetterDebugSnapshot(string title, ISetter setter, int foldKey)
	{
		this.title = title;
		this.setter = setter;
		this.foldKey = foldKey;
	}

	public bool CancelLayer(object layer)
	{
		if (drawAdapter != null && setter != null)
		{
			return drawAdapter.Cancel(setter, layer);
		}
		return false;
	}

	internal void AddConflictLine(SetterDataLineSnapshot line)
	{
		if (conflictLines == null)
		{
			conflictLines = new List<SetterDataLineSnapshot>(conflictCount);
		}
		conflictLines.Add(line);
	}
}
