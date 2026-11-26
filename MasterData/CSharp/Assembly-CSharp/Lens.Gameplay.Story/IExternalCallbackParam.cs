using Lens.Framework;

namespace Lens.Gameplay.Story;

public interface IExternalCallbackParam : IClass
{
	void OnPlayStart(bool succeed, int cfgId);

	void OnPlayEnd(bool succeed, int cfgId);
}
