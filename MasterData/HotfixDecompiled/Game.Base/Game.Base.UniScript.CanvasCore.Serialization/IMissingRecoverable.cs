namespace Game.Base.UniScript.CanvasCore.Serialization
{
	public interface IMissingRecoverable
	{
		long missingType { get; set; }

		string missingTypeName { get; set; }

		string recoveryState { get; set; }
	}
}
