using System.Collections;
using System.Collections.Generic;

public class FrameLoader : HotBehaviour
{
	public bool finish;

	public float progress;

	private List<CallbackString> _loadList = new List<CallbackString>();

	private List<string> _loadParams = new List<string>();

	private int _totalCount;

	public void PrepareLoad(CallbackString loadOne, string param)
	{
		_loadList.Add(loadOne);
		_loadParams.Add(param);
	}

	public void Run()
	{
		_totalCount = _loadList.Count;
		StartCoroutine(load());
	}

	private IEnumerator load()
	{
		float tick = WMUtils.Tick;
		for (int i = 0; i < _totalCount; i++)
		{
			_loadList.get_Item(i)(_loadParams.get_Item(i));
			progress = (float)(i + 1) * 1f / (float)_totalCount;
			if ((float)WMUtils.Tick - tick > Define.LoadPerFrameCost)
			{
				tick = WMUtils.Tick;
				yield return 0;
			}
		}
		finish = true;
	}
}
