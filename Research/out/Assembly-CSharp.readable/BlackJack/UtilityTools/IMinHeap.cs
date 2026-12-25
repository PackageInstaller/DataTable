using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public interface IMinHeap<T> where T : IComparable<T>
{
	int Count { get; }

	bool IsEmpty { get; }

	void Initialize(IList<T> p1);

	void Add(T p1);

	T Peek();

	void RemoveMin();

	T ExtractMin();

	void Clear();

	void RebuildHeap();

	T[] ToArray();

	List<T> ToList();

	IMaxHeap<T> ToMaxHeap();
}
