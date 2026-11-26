using System;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class EEPRandomSelectEntryData<T> where T : new()
{
	public EEPRandomSelectMode mode;

	public float weightOrProb = 1f;

	public T value = new T();
}
