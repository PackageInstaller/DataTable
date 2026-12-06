using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace UniRx;

[Serializable]
public class ReactiveCollection<T> : Collection<T>, IReactiveCollection<T>, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyReactiveCollection<T>, IDisposable
{
	[NonSerialized]
	private bool isDisposed;

	[NonSerialized]
	private Subject<int> countChanged;

	[NonSerialized]
	private Subject<Unit> collectionReset;

	[NonSerialized]
	private Subject<CollectionAddEvent<T>> collectionAdd;

	[NonSerialized]
	private Subject<CollectionMoveEvent<T>> collectionMove;

	[NonSerialized]
	private Subject<CollectionRemoveEvent<T>> collectionRemove;

	[NonSerialized]
	private Subject<CollectionReplaceEvent<T>> collectionReplace;

	private bool disposedValue;

	public ReactiveCollection()
	{
	}

	public ReactiveCollection(IEnumerable<T> collection)
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		foreach (T item in collection)
		{
			Add(item);
		}
	}

	public ReactiveCollection(List<T> list)
		: base((IList<T>)((list != null) ? new List<T>(list) : null))
	{
	}

	protected override void ClearItems()
	{
		int count = Count;
		base.ClearItems();
		if (collectionReset != null)
		{
			collectionReset.OnNext(Unit.Default);
		}
		if (count > 0 && countChanged != null)
		{
			countChanged.OnNext(Count);
		}
	}

	protected override void InsertItem(int index, T item)
	{
		base.InsertItem(index, item);
		if (collectionAdd != null)
		{
			collectionAdd.OnNext(new CollectionAddEvent<T>(index, item));
		}
		if (countChanged != null)
		{
			countChanged.OnNext(Count);
		}
	}

	public void Move(int oldIndex, int newIndex)
	{
		MoveItem(oldIndex, newIndex);
	}

	protected virtual void MoveItem(int oldIndex, int newIndex)
	{
		T val = base.get_Item(oldIndex);
		base.RemoveItem(oldIndex);
		base.InsertItem(newIndex, val);
		if (collectionMove != null)
		{
			collectionMove.OnNext(new CollectionMoveEvent<T>(oldIndex, newIndex, val));
		}
	}

	protected override void RemoveItem(int index)
	{
		T value = base.get_Item(index);
		base.RemoveItem(index);
		if (collectionRemove != null)
		{
			collectionRemove.OnNext(new CollectionRemoveEvent<T>(index, value));
		}
		if (countChanged != null)
		{
			countChanged.OnNext(Count);
		}
	}

	protected override void SetItem(int index, T item)
	{
		T oldValue = base.get_Item(index);
		base.SetItem(index, item);
		if (collectionReplace != null)
		{
			collectionReplace.OnNext(new CollectionReplaceEvent<T>(index, oldValue, item));
		}
	}

	public IObservable<int> ObserveCountChanged(bool notifyCurrentCount = false)
	{
		if (isDisposed)
		{
			return Observable.Empty<int>();
		}
		Subject<int> subject = countChanged ?? (countChanged = new Subject<int>());
		if (notifyCurrentCount)
		{
			return subject.StartWith(() => Count);
		}
		return subject;
	}

	public IObservable<Unit> ObserveReset()
	{
		if (isDisposed)
		{
			return Observable.Empty<Unit>();
		}
		return collectionReset ?? (collectionReset = new Subject<Unit>());
	}

	public IObservable<CollectionAddEvent<T>> ObserveAdd()
	{
		if (isDisposed)
		{
			return Observable.Empty<CollectionAddEvent<T>>();
		}
		return collectionAdd ?? (collectionAdd = new Subject<CollectionAddEvent<T>>());
	}

	public IObservable<CollectionMoveEvent<T>> ObserveMove()
	{
		if (isDisposed)
		{
			return Observable.Empty<CollectionMoveEvent<T>>();
		}
		return collectionMove ?? (collectionMove = new Subject<CollectionMoveEvent<T>>());
	}

	public IObservable<CollectionRemoveEvent<T>> ObserveRemove()
	{
		if (isDisposed)
		{
			return Observable.Empty<CollectionRemoveEvent<T>>();
		}
		return collectionRemove ?? (collectionRemove = new Subject<CollectionRemoveEvent<T>>());
	}

	public IObservable<CollectionReplaceEvent<T>> ObserveReplace()
	{
		if (isDisposed)
		{
			return Observable.Empty<CollectionReplaceEvent<T>>();
		}
		return collectionReplace ?? (collectionReplace = new Subject<CollectionReplaceEvent<T>>());
	}

	private void DisposeSubject<TSubject>(ref Subject<TSubject> subject)
	{
		//Discarded unreachable code: IL_0004
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (int.MinValue == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0016: Stack underflow*/ > 2)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0017: Stack underflow*/>> (int)/*Error near IL_0017: Stack underflow*/;
		/*Error near IL_0017: Unknown opcode: 0xEC*/;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				DisposeSubject(ref collectionReset);
				DisposeSubject(ref collectionAdd);
				DisposeSubject(ref collectionMove);
				DisposeSubject(ref collectionRemove);
				DisposeSubject(ref collectionReplace);
				DisposeSubject(ref countChanged);
			}
			disposedValue = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}
}
