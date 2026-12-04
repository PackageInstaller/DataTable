using System;
using System.Collections;
using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class IntFloatKvList : IEnumerable<KeyValuePair<int, float>>, IEnumerable
{
	[Serializable]
	public struct Enumerator : IEnumerator<KeyValuePair<int, float>>, IEnumerator, IDisposable
	{
		private int _index;

		private readonly int _count;

		private readonly IReadOnlyList<int> _keyArray;

		private readonly IReadOnlyList<float> _valueArray;

		private KeyValuePair<int, float> current;

		public KeyValuePair<int, float> Current => current;

		object IEnumerator.Current => Current;

		internal Enumerator(IntFloatKvList parent)
		{
			_keyArray = parent.key;
			_valueArray = parent.value;
			_index = -1;
			_count = _keyArray.Count;
			current = default;
		}

		public bool MoveNext()
		{
			if (++_index < _count)
			{
				current = new KeyValuePair<int, float>(_keyArray.get_Item(_index), _valueArray.get_Item(_index));
				return true;
			}
			return false;
		}

		public void Reset()
		{
			_index = -1;
			current = default;
		}

		public void Dispose()
		{
		}
	}

	public IReadOnlyList<int> key { get; private set; }

	public IReadOnlyList<float> value { get; private set; }

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<KeyValuePair<int, float>> IEnumerable<KeyValuePair<int, float>>.GetEnumerator()
	{
		return new Enumerator(this);
	}

	public IntFloatKvList(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		int[] array = (int[])(key = new int[num]);
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadInt();
			array[i] = num2;
		}
		int num3 = _buf.ReadSize();
		float[] array2 = (float[])(value = new float[num3]);
		for (int j = 0; j < num3; j++)
		{
			float num4 = _buf.ReadFloat();
			array2[j] = num4;
		}
	}
}
