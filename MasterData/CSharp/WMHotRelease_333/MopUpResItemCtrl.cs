using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MopUpResItemCtrl : HotBehaviour
{
	public Text Index;

	public GameObject ResGroup;

	private int _index;

	private Dictionary<string, int> _resInfo;

	private UIItemPoolComponent<CommonResItemCtrl> _mopUpResPool;

	private List<CommonResItemCtrl> _resList = new List<CommonResItemCtrl>();

	public static MopUpResItemCtrl Show(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ChapterStoryLine/MopUpResItem", -1, string.Empty).GetHotComponent<MopUpResItemCtrl>();
	}

	private void OnDestroy()
	{
		_mopUpResPool.Clear();
	}

	private void Awake()
	{
		_mopUpResPool = new UIItemPoolComponent<CommonResItemCtrl>();
		_mopUpResPool.Init(CreateMopUpRes, HideMopUpRes);
	}

	public void Init(Dictionary<string, int> resInfo, int index)
	{
		_resInfo = resInfo;
		_index = index;
		Index.text = _index.ToString("00");
		for (int i = 0; i < _resList.Count; i++)
		{
			_mopUpResPool.HideObject(_resList.get_Item(i));
		}
		_resList.Clear();
		foreach (KeyValuePair<string, int> item in _resInfo)
		{
			string key = item.Key;
			int value = item.Value;
			CommonResItemCtrl commonResItemCtrl = _mopUpResPool.GetObject();
			commonResItemCtrl.transform.SetAsLastSibling();
			commonResItemCtrl.gameObject.SetActive(value: true);
			commonResItemCtrl.ShowResUIWithoutCount(key, isJump: false);
			commonResItemCtrl.ChangeCount(value);
			_resList.Add(commonResItemCtrl);
		}
	}

	private CommonResItemCtrl CreateMopUpRes()
	{
		return CommonResItemCtrl.GetItemParent(ResGroup);
	}

	private void HideMopUpRes(CommonResItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}
}
