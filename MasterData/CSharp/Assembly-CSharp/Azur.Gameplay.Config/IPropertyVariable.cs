using Azur.Gameplay.CommonAction;
using Lens.Framework;

namespace Azur.Gameplay.Config;

public interface IPropertyVariable : IClass
{
	void SetConfigData<T>(string name, T value);

	bool GetConfigValue<T>(string name, out T value);

	void SetRuntimeData<T>(string name, T value);

	bool GetRuntimeValue<T>(string name, out T value);

	ICommonBlackBoard GetCommonBlackBoard();
}
