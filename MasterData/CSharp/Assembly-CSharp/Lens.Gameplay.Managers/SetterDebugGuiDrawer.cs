using System;
using System.Collections.Generic;
using Lens.Gameplay.Tools.RuntimeDebug;

namespace Lens.Gameplay.Managers;

public static class SetterDebugGuiDrawer
{
	private static readonly Dictionary<int, bool> s_fallbackFoldStates = new Dictionary<int, bool>();

	public static void DrawSetter(IDebugGui gui, string title, ISetter setter, Dictionary<int, bool> foldStates, int foldKey, bool showActions = false, Action onChanged = null)
	{
		DrawSetter(gui, SetterDebugSnapshotBuilder.CreateSnapshot(title, setter, foldKey), foldStates, showActions, onChanged);
	}

	public static void DrawSetter(IDebugGui gui, SetterDebugSnapshot snapshot, Dictionary<int, bool> foldStates, bool showActions = false, Action onChanged = null)
	{
		gui.BeginVertical(box: true);
		if (snapshot == null)
		{
			gui.Label("null", bold: true);
			gui.EndVertical();
			gui.Space(4f);
			return;
		}
		gui.Label(snapshot.headerText, bold: true);
		if (snapshot.setter == null)
		{
			gui.EndVertical();
			gui.Space(4f);
		}
		else if (!snapshot.isValid)
		{
			gui.Label(snapshot.invalidTypeText);
			DrawActions(gui, snapshot.setter, showActions, onChanged);
			gui.EndVertical();
			gui.Space(4f);
		}
		else
		{
			DrawSnapshotData(gui, snapshot, foldStates ?? s_fallbackFoldStates, showActions, onChanged);
			DrawActions(gui, snapshot.setter, showActions, onChanged);
			gui.EndVertical();
			gui.Space(4f);
		}
	}

	private static void DrawSnapshotData(IDebugGui gui, SetterDebugSnapshot snapshot, Dictionary<int, bool> foldStates, bool showActions, Action onChanged)
	{
		if (snapshot.hasCurrentLine)
		{
			if (DrawDataLine(gui, snapshot.currentLine, showActions))
			{
				snapshot.CancelLayer(snapshot.currentLine.layer);
				onChanged?.Invoke();
			}
		}
		else
		{
			gui.Label(snapshot.defaultText);
		}
		gui.Label(snapshot.strategyText);
		DrawConflictList(gui, snapshot, foldStates, showActions, onChanged);
	}

	private static void DrawConflictList(IDebugGui gui, SetterDebugSnapshot snapshot, Dictionary<int, bool> foldStates, bool showActions, Action onChanged)
	{
		if (snapshot.conflictCount <= 0)
		{
			return;
		}
		if (!foldStates.TryGetValue(snapshot.foldKey, out var value))
		{
			value = false;
		}
		value = gui.Foldout(value, snapshot.conflictTitle);
		foldStates.set_Item(snapshot.foldKey, value);
		if (!value || snapshot.conflictLines == null)
		{
			return;
		}
		for (int i = 0; i < snapshot.conflictLines.Count; i++)
		{
			SetterDataLineSnapshot line = snapshot.conflictLines.get_Item(i);
			if (DrawDataLine(gui, line, showActions))
			{
				snapshot.CancelLayer(line.layer);
				onChanged?.Invoke();
				break;
			}
		}
	}

	private static bool DrawDataLine(IDebugGui gui, SetterDataLineSnapshot line, bool showCancel)
	{
		bool result = false;
		gui.BeginHorizontal();
		gui.Label(line.valueText, bold: false, 240f);
		gui.Label(line.layerText, bold: false, 180f);
		gui.Label(line.priorityText, bold: false, 110f);
		if (line.statusText != null)
		{
			gui.Label(line.statusText, bold: false, 110f);
		}
		if (showCancel && gui.Button("取消", 70f))
		{
			result = true;
		}
		gui.EndHorizontal();
		return result;
	}

	private static void DrawActions(IDebugGui gui, ISetter setter, bool showActions, Action onChanged)
	{
		if (showActions)
		{
			gui.BeginHorizontal();
			if (gui.Button("取消全部"))
			{
				setter.CancelAll();
				onChanged?.Invoke();
			}
			gui.EndHorizontal();
		}
	}
}
