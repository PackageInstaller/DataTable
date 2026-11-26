using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Name("Debug Log", 0)]
[Category("✫ Utility")]
[Description("Display a UI label on the agent's position if seconds to run is not 0 and also logs the message, which can also be mapped to any variable.")]
public class DebugLogText : ActionTask<Transform>
{
	public enum LogMode
	{
		Log,
		Warning,
		Error
	}

	public enum VerboseMode
	{
		LogAndDisplayLabel,
		LogOnly,
		DisplayLabelOnly
	}

	[RequiredField]
	public BBParameter<string> log = "Hello World";

	public float labelYOffset;

	public float secondsToRun = 1f;

	public VerboseMode verboseMode;

	public LogMode logMode;

	public CompactStatus finishStatus = CompactStatus.Success;

	protected override string info => "Log " + log.ToString() + ((secondsToRun > 0f) ? (" for " + secondsToRun + " sec.") : "");

	protected override void OnExecute()
	{
		if (verboseMode == VerboseMode.LogAndDisplayLabel || verboseMode == VerboseMode.LogOnly)
		{
			_ = $"[{Time.frameCount}](<b>{agent.gameObject.name}</b>) {log.value}";
			_ = logMode;
			_ = logMode;
			_ = 1;
			_ = logMode;
			_ = 2;
		}
	}

	protected override void OnStop()
	{
	}

	protected override void OnUpdate()
	{
		if (elapsedTime >= secondsToRun)
		{
			EndAction(finishStatus == CompactStatus.Success);
		}
		else if (verboseMode == VerboseMode.LogAndDisplayLabel || verboseMode == VerboseMode.DisplayLabelOnly)
		{
			VisualizeDebugManager.DrawString3D(agent.position + new Vector3(0f, labelYOffset, 0f), agent.rotation, log.value, Color.white);
		}
	}

	private void OnGUI()
	{
		if (!(Camera.main == null))
		{
			Vector3 vector = Camera.main.WorldToScreenPoint(agent.position + new Vector3(0f, labelYOffset, 0f));
			Vector2 vector2 = GUI.skin.label.CalcSize(new GUIContent(log.value));
			Rect position = new Rect(vector.x - vector2.x / 2f, (float)Screen.height - vector.y, vector2.x + 10f, vector2.y);
			GUI.color = Color.white.WithAlpha(0.5f);
			GUI.DrawTexture(position, Texture2D.whiteTexture);
			GUI.color = new Color(0.2f, 0.2f, 0.2f);
			position.x += 4f;
			GUI.Label(position, log.value);
			GUI.color = Color.white;
		}
	}
}
