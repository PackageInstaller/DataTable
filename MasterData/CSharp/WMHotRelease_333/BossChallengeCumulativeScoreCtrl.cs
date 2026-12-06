using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossChallengeCumulativeScoreCtrl : WMBaseDialog
{
	public Text ScoreText;

	public Transform ItemScroll;

	public RawImage ScoreImg;

	private int _bossId;

	private int _cumulativeScore;

	private Dictionary<int, BossChallengeCumulativeScorItemCtrl> _cumulativeScorItemDic = new Dictionary<int, BossChallengeCumulativeScorItemCtrl>();

	private CallBackIntList _onClickAllGetback;

	private bool _isCanGetAllAward;

	public static BossChallengeCumulativeScoreCtrl GetDialog()
	{
		BossChallengeCumulativeScoreCtrl bossChallengeCumulativeScoreCtrl = LogicUtils.AddChild<BossChallengeCumulativeScoreCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/BossChallenge/BossChallengeCumulativeScore", -1, string.Empty);
		Common.InitFullRect(bossChallengeCumulativeScoreCtrl.transform);
		return bossChallengeCumulativeScoreCtrl;
	}

	public void Init(int bossId, int CumulativeScore, List<int> ClaimedList, CallBackInt OnClickGetCallback, CallBackIntList OnClickAllGetback)
	{
		_bossId = bossId;
		_cumulativeScore = CumulativeScore;
		_onClickAllGetback = OnClickAllGetback;
		WMClientLanguage.SetLanguageTexture(ScoreImg, "Textures/BossChallenge/ui-zy-ljpf-ljpfbt.png");
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicBossWeekScoreStageListConfig.get_Item(_bossId.ToString());
		foreach (IReadOnlyDictionary<string, string> item2 in list)
		{
			bool isAchieved = false;
			bool isGet = false;
			if (CumulativeScore >= int.Parse(item2.get_Item("need_score")))
			{
				isAchieved = true;
				if (ClaimedList.Contains(int.Parse(item2.get_Item("stage"))))
				{
					isGet = true;
				}
				else
				{
					_isCanGetAllAward = true;
				}
			}
			BossChallengeCumulativeScorItemCtrl item = BossChallengeCumulativeScorItemCtrl.GetItem(ItemScroll.gameObject);
			item.Init(_bossId, int.Parse(item2.get_Item("stage")), int.Parse(item2.get_Item("need_score")), item2.get_Item("award_res"), isAchieved, isGet, OnClickReturn, OnClickGetCallback);
			_cumulativeScorItemDic.Add(int.Parse(item2.get_Item("stage")), item);
		}
		foreach (KeyValuePair<int, BossChallengeCumulativeScorItemCtrl> item3 in _cumulativeScorItemDic)
		{
			if (ClaimedList.Contains(item3.Key))
			{
				item3.Value.transform.SetAsLastSibling();
			}
		}
		ScoreText.text = "<color=#FFA422>" + _cumulativeScore + "</color>/" + list.get_Item(list.Count - 1).get_Item("need_score");
	}

	public void OnClickGetAllButton()
	{
		if (!_isCanGetAllAward)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("bossId", (object)_bossId);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getBossWeekAllAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (!string.IsNullOrEmpty(dictionary2.get_Item("award").ToString()))
			{
				CommonResSceneCtrl.inst.ShowItems(dictionary2.get_Item("award").ToString(), null, isDrawCard: false);
			}
			List<int> list = new List<int>();
			List<object> list2 = dictionary2.get_Item("stageIdArr") as List<object>;
			for (int i = 0; i < list2.Count; i++)
			{
				int num = int.Parse(list2.get_Item(i).ToString());
				list.Add(num);
				if (_cumulativeScorItemDic.ContainsKey(num))
				{
					_cumulativeScorItemDic.get_Item(num).RefreshGet();
				}
			}
			if (_onClickAllGetback != null)
			{
				_onClickAllGetback(list);
			}
			_isCanGetAllAward = false;
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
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
