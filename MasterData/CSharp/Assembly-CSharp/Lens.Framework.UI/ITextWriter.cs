namespace Lens.Framework.UI;

public interface ITextWriter : ITextEffect
{
	void PlayText(string contents);

	void SetText(string contents);

	void ShowText();

	void ClearText();
}
