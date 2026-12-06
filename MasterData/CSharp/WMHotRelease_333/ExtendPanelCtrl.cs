using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ExtendPanelCtrl : HotBehaviour
{
	public Transform GossipChapterLoadPos;

	public GameObject TrunkChapterPanel;

	public GameObject TrunkTipGroup;

	public GameObject LeftBtn;

	public GameObject RightBtn;

	private int _choseId = -1;

	private List<int> _extendChapters = new List<int>();

	private Dictionary<int, ExtendChapterCtrl> _chapterItemDic = new Dictionary<int, ExtendChapterCtrl>();

	private Dictionary<int, Image> _tipDic = new Dictionary<int, Image>();

	private CallBackInt _callback;

	private Dictionary<int, List<int>> _chapterDic = new Dictionary<int, List<int>>();

	private Dictionary<int, bool> _activityRedDic = new Dictionary<int, bool>();

	private float _startX;

	private bool _inChange;

	public static ExtendPanelCtrl GetPanel(GameObject parent)
	{
		ExtendPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterScene/ExtendPanel", -1, string.Empty).GetHotComponent<ExtendPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(CallBackInt callback, int jumpChapter = -1)
	{
		_callback = callback;
		RpcClient.inst.RpcWait("main.logic_activity.on_get_activity_open", null, (object rst) =>
		{
			_tipDic.Clear();
			_chapterItemDic.Clear();
			int tipId = 1;
			LocalPlayer.inst.model.RefreshActivityTime(rst);
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("activity_mission_award") as Dictionary<string, object>;
			_activityRedDic.Clear();
			foreach (KeyValuePair<string, object> item2 in dictionary2)
			{
				_activityRedDic.Add(int.Parse(item2.Key), bool.Parse(item2.Value.ToString()));
			}
			Dictionary<int, long> activation_activity_ids = LocalPlayer.inst.model.activation_activity_ids;
			_extendChapters.Clear();
			foreach (KeyValuePair<int, long> item3 in activation_activity_ids)
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(item3.Key);
				if (!(readOnlyDictionary.get_Item("activity_type") != "2"))
				{
					_extendChapters.Add(int.Parse(readOnlyDictionary.get_Item("extend_chapterId")));
				}
			}
			_extendChapters.Sort(SortByActivtiyOrder);
			LeftBtn.SetActive(value: false);
			RightBtn.SetActive(value: false);
			if (_extendChapters.Count <= 1)
			{
				GossipChapterLoadPos.gameObject.SetActive(value: true);
				TrunkChapterPanel.SetActive(value: false);
				RhineTigerExtendItemCtrl panel = RhineTigerExtendItemCtrl.GetPanel(GossipChapterLoadPos);
				panel.Init(_extendChapters.get_Item(0), _callback);
				panel.ChangeRed(_activityRedDic);
			}
			else
			{
				GossipChapterLoadPos.gameObject.SetActive(value: false);
				TrunkChapterPanel.SetActive(value: true);
				_chapterDic.Clear();
				int num = 1;
				foreach (int extendChapter in _extendChapters)
				{
					int item = extendChapter;
					if (!_chapterDic.ContainsKey(num))
					{
						_chapterDic.Add(num, new List<int>());
					}
					_chapterDic.get_Item(num).Add(item);
					if (_chapterDic.get_Item(num).Count >= 2)
					{
						num++;
					}
				}
				foreach (KeyValuePair<int, List<int>> item4 in _chapterDic)
				{
					int key = item4.Key;
					GameObject gameObject = LogicUtils.AddGameObjectChild(TrunkTipGroup.transform, "ScenePrefabs/ChapterScene/TrunkTipItem.prefab", -1, string.Empty);
					Image component = gameObject.GetComponent<Image>();
					_tipDic.Add(key, component);
					tipId = key;
				}
				if (jumpChapter != -1)
				{
					tipId = ReurnChapterTipId(jumpChapter);
				}
				ShowChapter(tipId);
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void ShowChapter(int tipId)
	{
		if (_choseId != tipId)
		{
			LeftBtn.SetActive(tipId > 1);
			RightBtn.SetActive(tipId < _chapterDic.Count);
			if (!_chapterItemDic.ContainsKey(tipId))
			{
				InitChapter(tipId, _chapterDic.get_Item(tipId));
			}
			if (_chapterItemDic.ContainsKey(_choseId))
			{
				_chapterItemDic.get_Item(_choseId).Hide();
				_chapterItemDic.get_Item(_choseId).gameObject.SetActive(value: false);
			}
			if (_tipDic.ContainsKey(_choseId))
			{
				_tipDic.get_Item(_choseId).color = new Color(1f, 1f, 1f, 0.3f);
			}
			_tipDic.get_Item(tipId).color = Color.white;
			_choseId = tipId;
			_chapterItemDic.get_Item(tipId).Show();
			_chapterItemDic.get_Item(tipId).gameObject.SetActive(value: true);
			_chapterItemDic.get_Item(tipId).transform.SetAsLastSibling();
		}
	}

	private void InitChapter(int tipId, List<int> activityIds)
	{
		ExtendChapterCtrl panel = ExtendChapterCtrl.GetPanel(TrunkChapterPanel.transform);
		panel.Init(activityIds, _callback);
		_chapterItemDic.Add(tipId, panel);
	}

	private void OnBeginDrag(PointerEventData eventData)
	{
		_startX = eventData.position.x;
	}

	private void OnEndDrag(PointerEventData eventData)
	{
		if (Mathf.Abs(eventData.delta.x) >= Mathf.Abs(eventData.delta.y))
		{
			if (eventData.position.x > _startX)
			{
				ClickToLeft();
			}
			else
			{
				ClickToRight();
			}
		}
	}

	public void ClickToLeft()
	{
		if (!_inChange && _choseId > 1)
		{
			int tipId = _choseId - 1;
			ShowChapter(tipId);
		}
	}

	public void ClickToRight()
	{
		if (!_inChange && _choseId < _chapterDic.Count)
		{
			int tipId = _choseId + 1;
			ShowChapter(tipId);
		}
	}

	private int SortByActivtiyOrder(int id1, int id2)
	{
		int num = int.Parse(LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + id1).get_Item("order"));
		int num2 = int.Parse(LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + id2).get_Item("order"));
		if (num >= num2)
		{
			return 1;
		}
		return -1;
	}

	private int ReurnChapterTipId(int chapterId)
	{
		int result = 1;
		foreach (KeyValuePair<int, List<int>> item in _chapterDic)
		{
			List<int> value = item.Value;
			if (value.Contains(chapterId))
			{
				return item.Key;
			}
			result = item.Key;
		}
		return result;
	}

	public void PlayTabAnimator()
	{
		if (_chapterItemDic.ContainsKey(_choseId))
		{
			_chapterItemDic.get_Item(_choseId).Hide();
			_chapterItemDic.get_Item(_choseId).Show();
		}
	}
}
