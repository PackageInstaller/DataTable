namespace CSnap.UIFramework;

public interface IScreenProperties
{
	bool IgnoreRaycasts { get; set; }

	bool AlwaysPlayAnim { get; set; }

	IParameterData Data { get; set; }
}
