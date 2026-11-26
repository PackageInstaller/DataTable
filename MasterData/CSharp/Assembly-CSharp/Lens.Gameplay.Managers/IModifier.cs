using System.Collections.Generic;

namespace Lens.Gameplay.Managers;

public interface IModifier
{
	T GetModify<T>() where T : class, IModify;

	void GetModifiesNoAlloc<T>(List<T> list) where T : class, IModify;
}
