using System.Collections.Generic;

public class UIItemPoolComponentV2
{
	public delegate HotBehaviour CreateObjectCallBack();

	private List<HotBehaviour> _items = new List<HotBehaviour>();

	private CreateObjectCallBack _createCallBack;

	private int _index;

	public UIItemPoolComponentV2(CreateObjectCallBack createCallBack)
	{
		_createCallBack = createCallBack;
	}

	public HotBehaviour GetObject()
	{
		HotBehaviour hotBehaviour;
		if (_index < _items.Count)
		{
			hotBehaviour = _items.get_Item(_index);
			hotBehaviour.gameObject.SetActive(value: true);
		}
		else
		{
			hotBehaviour = _createCallBack();
			_items.Add(hotBehaviour);
		}
		_index++;
		return hotBehaviour;
	}

	public void RecycleAll()
	{
		while (--_index >= 0)
		{
			_items.get_Item(_index).gameObject.SetActive(value: false);
		}
		_index = 0;
	}

	public void Recycle(HotBehaviour t)
	{
		t.gameObject.SetActive(value: false);
		_items.Remove(t);
		_items.Add(t);
		_index--;
	}

	public void Clear()
	{
		_items.Clear();
		_createCallBack = null;
	}
}
