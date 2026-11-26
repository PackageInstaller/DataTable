namespace Lens.Framework.UI;

public interface ILRendererGroup
{
	LRendererGroupController Controller { get; }

	void ApplyValues();

	void ResetValues();
}
