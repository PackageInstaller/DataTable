namespace Azur.Gameplay;

public interface IUIProfile
{
	void BeginSample(string pageName);

	void EndSample(string pageName);

	void Mark(string pageName, string key);
}
