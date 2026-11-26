namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;

public interface IMissingRecoverable
{
	string missingType { get; set; }

	string recoveryState { get; set; }
}
