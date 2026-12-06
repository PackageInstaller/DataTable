namespace BehaviorDesigner.Runtime.Tasks;

[TaskIcon("{SkinColor}LogIcon.png")]
[TaskDescription("Log is a simple task which will output the specified text and return success. It can be used for debugging.")]
public class Log : Action
{
	[Tooltip("Text to output to the log")]
	public SharedString text;

	[Tooltip("Is this text an error?")]
	public SharedBool logError;

	public override TaskStatus OnUpdate()
	{
		if (logError.Value)
		{
			Logger.LogError(text.ToString());
		}
		else
		{
			Logger.Log(text.ToString());
		}
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		text = "";
		logError = false;
	}
}
