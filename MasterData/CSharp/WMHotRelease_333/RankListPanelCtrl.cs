using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RankListPanelCtrl : WMBaseDialog
{
	public GameObject RankLight;

	public WmCommonToggle RankToggle;

	public GameObject AwardLight;

	public WmCommonToggle AwardToggle;

	public WMScrollGridGroup ScrollGridGroup;

	public RectTransform NoRankParent;

	public Transform Hideparent;

	public GameObject RankPanel;

	public GameObject AwardPanel;

	public Transform AwardParent;

	private Dictionary<int, RankItemCtrl> _rankItemDic = new Dictionary<int, RankItemCtrl>();

	private Queue<RankItemCtrl> _rankItemPool = new Queue<RankItemCtrl>();

	private List<RankData> _rankDataList = new List<RankData>();

	private List<RankAwardItemCtrl> _rankAwardList = new List<RankAwardItemCtrl>();

	private RankData _playerRankData;

	private new void OnDestroy()
	{
		base.OnDestroy();
		RankToggle.onValueChanged.RemoveAllListeners();
		AwardToggle.onValueChanged.RemoveAllListeners();
	}

	public static RankListPanelCtrl Show()
	{
		RankListPanelCtrl rankListPanelCtrl = LogicUtils.AddChild<RankListPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/BossChallenge/RankListPanel", -1, string.Empty);
		rankListPanelCtrl.Init();
		return rankListPanelCtrl;
	}

	public void Init()
	{
		RankToggle.onValueChanged.AddListener(ToggleRank);
		AwardToggle.onValueChanged.AddListener(ToggleAward);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uid", (object)LoginBase.inst.lastLoginRst.uid);
		dictionary.set_Item("areaId", (object)LoginBase.inst.lastLoginRst.areaId);
		_rankDataList.Clear();
		RpcClient.inst.RpcWait("main.logic_chapter.on_getRankList", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("rankList") as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<string, object> netRst = list.get_Item(i) as Dictionary<string, object>;
				RankData item = new RankData(netRst, i + 1);
				_rankDataList.Add(item);
			}
			_playerRankData = new RankData(dictionary2.get_Item("playerRank"));
			if (_playerRankData.RankNumber <= 0 || _playerRankData.RankNumber > 50)
			{
				ScrollGridGroup.PaddingButtom = new Vector2(0f, 250f);
				NoRankParent.parent.gameObject.SetActive(value: true);
				RankItemCtrl rankItemCtrl = RankItemCtrl.Show(NoRankParent);
				rankItemCtrl.Init(_playerRankData, isPlayer: true);
			}
			else
			{
				ScrollGridGroup.PaddingButtom = new Vector2(0f, 20f);
			}
			RankToggle.isOn = true;
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void ShowRankList()
	{
		ScrollGridGroup.Init(ShowItem, HideItem, RefreshItemIndex, RefreshItemPos);
		ScrollGridGroup.RefreshShow(_rankDataList.Count);
	}

	private void ShowAwardsPanel()
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicRankAwardConfig = LogicCache.DicRankAwardConfig;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicRankAwardConfig)
		{
			RankAwardItemCtrl rankAwardItemCtrl = RankAwardItemCtrl.Show(AwardParent);
			rankAwardItemCtrl.Init(int.Parse(item.Value.get_Item("id")), _playerRankData);
			_rankAwardList.Add(rankAwardItemCtrl);
		}
	}

	private void ToggleRank(bool isChange)
	{
		RankLight.SetActive(isChange);
		if (isChange)
		{
			if (_rankItemDic.Count == 0)
			{
				ShowRankList();
			}
			RankPanel.SetActive(value: true);
			AwardPanel.SetActive(value: false);
		}
	}

	private void ToggleAward(bool isChange)
	{
		AwardLight.SetActive(isChange);
		if (isChange)
		{
			if (_rankAwardList.Count == 0)
			{
				ShowAwardsPanel();
			}
			RankPanel.SetActive(value: false);
			AwardPanel.SetActive(value: true);
		}
	}

	private void ShowItem(int index, Vector2 pos, ScrollRect scroll)
	{
		int rankNumber = _rankDataList.get_Item(index).RankNumber;
		if (!_rankItemDic.ContainsKey(rankNumber))
		{
			RankItemCtrl item = GetItem(ScrollGridGroup.transform);
			bool isPlayer = rankNumber == _playerRankData.RankNumber;
			item.transform.SetParent(ScrollGridGroup.transform);
			item.transform.localPosition = pos;
			item.Init(_rankDataList.get_Item(index), isPlayer);
			_rankItemDic.Add(rankNumber, item);
		}
	}

	private void HideItem(int index)
	{
		int rankNumber = _rankDataList.get_Item(index).RankNumber;
		if (_rankItemDic.ContainsKey(rankNumber))
		{
			RankItemCtrl rankItemCtrl = _rankItemDic.get_Item(rankNumber);
			rankItemCtrl.transform.SetParent(Hideparent);
			_rankItemDic.Remove(rankNumber);
			_rankItemPool.Enqueue(rankItemCtrl);
		}
	}

	private void RefreshItemIndex(int index, int newIndex, Vector2 pos)
	{
		int rankNumber = _rankDataList.get_Item(index).RankNumber;
		RankItemCtrl rankItemCtrl = _rankItemDic.get_Item(rankNumber);
		int rankNumber2 = _rankDataList.get_Item(newIndex).RankNumber;
		rankItemCtrl.transform.localPosition = pos;
		bool isPlayer = rankNumber2 == _playerRankData.RankNumber;
		rankItemCtrl.Init(_rankDataList.get_Item(newIndex), isPlayer);
		_rankItemDic.Remove(rankNumber);
		_rankItemDic.Add(rankNumber2, rankItemCtrl);
	}

	private void RefreshItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		int rankNumber = _rankDataList.get_Item(index).RankNumber;
		RankItemCtrl rankItemCtrl = _rankItemDic.get_Item(rankNumber);
		rankItemCtrl.transform.localPosition = pos;
	}

	private RankItemCtrl GetItem(Transform parent)
	{
		if (_rankItemPool.Count == 0)
		{
			return RankItemCtrl.Show(parent);
		}
		return _rankItemPool.Dequeue();
	}

	public void OnClickReturn()
	{
		HideDialog();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}
}
