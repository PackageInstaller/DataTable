using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public interface IMaxHeap<T> where T : IComparable<T>
{
	int Count { get; }

	bool IsEmpty { get; }

	void Initialize(IList<T> p1);

	void Add(T p1);

	T Peek();

	void RemoveMax();

	T ExtractMax();

	void Clear();

	void RebuildHeap();

	T[] ToArray();

	List<T> ToList();

	IMinHeap<T> ToMinHeap();
}
