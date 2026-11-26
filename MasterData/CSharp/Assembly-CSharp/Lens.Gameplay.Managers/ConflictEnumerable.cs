using System.Collections.Generic;

namespace Lens.Gameplay.Managers;

public readonly struct ConflictEnumerable<T, TLayer>
{
	public struct Enumerator
	{
		private readonly bool m_hasDict;

		private Dictionary<TLayer, SetterData<T, TLayer>>.Enumerator m_enumerator;

		public SetterData<T, TLayer> Current => m_enumerator.Current.Value;

		internal Enumerator(Dictionary<TLayer, SetterData<T, TLayer>> layerDict)
		{
			m_hasDict = layerDict != null;
			m_enumerator = (m_hasDict ? layerDict.GetEnumerator() : default(Dictionary<TLayer, SetterData<T, TLayer>>.Enumerator));
		}

		public bool MoveNext()
		{
			if (m_hasDict)
			{
				return m_enumerator.MoveNext();
			}
			return false;
		}
	}

	private readonly Dictionary<TLayer, SetterData<T, TLayer>> m_layerDict;

	internal ConflictEnumerable(Dictionary<TLayer, SetterData<T, TLayer>> layerDict)
	{
		m_layerDict = layerDict;
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_layerDict);
	}
}
