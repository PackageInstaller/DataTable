using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.CommonAction;

public interface ICommonBlackBoard : IClass
{
	void SetValue<T>(string name, T value);

	bool GetValue<T>(string name, out T value);

	bool RemoveValue<T>(string name);

	bool ContainsKey(string name);

	bool ContainsKey<T>(string name);

	IEnumerable<string> GetAllKeys();

	IEnumerable<string> GetKeysOfType<T>();

	bool TryGetValue<T>(string name, out T value);
}
