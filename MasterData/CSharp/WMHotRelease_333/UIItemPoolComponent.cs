using System.Collections.Generic;

public class UIItemPoolComponent<T>
{
	public delegate T CreateObjectCallBack();

	public delegate void HideObjectCallBack(T t);

	private List<T> _hideQueue = new List<T>();

	private CreateObjectCallBack _createCallBack;

	private HideObjectCallBack _hideCallBack;

	public void Init(CreateObjectCallBack createCallBack, HideObjectCallBack hideCallBack)
	{
		_createCallBack = createCallBack;
		_hideCallBack = hideCallBack;
	}

	public T GetObject()
	{
		if (_hideQueue.Count == 0)
		{
			_hideQueue.Add(_createCallBack());
		}
		T val = _hideQueue.get_Item(0);
		_hideQueue.Remove(val);
		return val;
	}

	public void HideObject(T t)
	{
		_hideCallBack(t);
		_hideQueue.Insert(0, t);
	}

	public void Clear()
	{
		_hideQueue.Clear();
		_createCallBack = null;
		_hideCallBack = null;
	}
}
