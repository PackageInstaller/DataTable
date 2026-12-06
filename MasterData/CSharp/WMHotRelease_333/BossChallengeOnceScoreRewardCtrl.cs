using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossChallengeOnceScoreRewardCtrl : WMBaseDialog
{
	public Text ScoreText;

	public Transform ItemScroll;

	public RawImage ScoreImg;

	public RawImage ChanllgenLevelImg;

	public RawImage BG;

	private int _bossId = 1;

	private int _level;

	private int _bestScore;

	private Dictionary<int, BossChallengeOnceScoreRewardItemCtrl> _onceScoreItemDic = new Dictionary<int, BossChallengeOnceScoreRewardItemCtrl>();

	private CallBackIntList _OnClickAllGetback;

	private bool _isCanGetAllAward;

	public static BossChallengeOnceScoreRewardCtrl GetDialog()
	{
		BossChallengeOnceScoreRewardCtrl bossChallengeOnceScoreRewardCtrl = LogicUtils.AddChild<BossChallengeOnceScoreRewardCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/BossChallenge/BossChallengeOnceScoreReward", -1, string.Empty);
		Common.InitFullRect(bossChallengeOnceScoreRewardCtrl.transform);
		return bossChallengeOnceScoreRewardCtrl;
	}

	public void Init(int bossId, int bestScore, int level, List<int> ClaimedList, CallBackInt OnClickGetCallback, CallBackIntList OnClickAllGetback)
	{
		_level = level;
		_OnClickAllGetback = OnClickAllGetback;
		EffectUtils.ShowBlurEffect(gameObject, BG);
		WMClientLanguage.SetLanguageTexture(ScoreImg, "Textures/BossChallenge/ui-zy-ljpf-pfjlbt.png");
		_bossId = bossId;
		_bestScore = bestScore;
		ScoreText.text = _bestScore.ToString();
		WMResourcesHelper.LoadTextureToRawImage(ChanllgenLevelImg, BossMapInfoPanelCtrl.FindBossScoreLevelPath(_bossId, level, bestScore), (Texture tex) =>
		{
			ChanllgenLevelImg.SetNativeSize();
		});
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicBossOneceScoreStageListConfig.get_Item(bossId + "_" + level);
		foreach (IReadOnlyDictionary<string, string> item2 in list)
		{
			bool isAchieved = false;
			bool isGet = false;
			if (_bestScore >= int.Parse(item2.get_Item("need_score")))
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
			BossChallengeOnceScoreRewardItemCtrl item = BossChallengeOnceScoreRewardItemCtrl.GetItem(ItemScroll.gameObject);
			item.Init(_bossId, int.Parse(item2.get_Item("stage")), level, int.Parse(item2.get_Item("need_score")), item2.get_Item("award_res"), isAchieved, isGet, OnClickGetCallback);
			_onceScoreItemDic.Add(int.Parse(item2.get_Item("stage")), item);
		}
		foreach (KeyValuePair<int, BossChallengeOnceScoreRewardItemCtrl> item3 in _onceScoreItemDic)
		{
			if (ClaimedList.Contains(item3.Key))
			{
				item3.Value.transform.SetAsLastSibling();
			}
		}
	}

	public void OnClickGetAllButton()
	{
		if (!_isCanGetAllAward)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("bossId", (object)_bossId);
		dictionary.set_Item("bossLevel", (object)_level);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getBossOneMapAllAward", dictionary, (object rst) =>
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
				if (_onceScoreItemDic.ContainsKey(num))
				{
					_onceScoreItemDic.get_Item(num).RefreshGet();
				}
			}
			if (_OnClickAllGetback != null)
			{
				_OnClickAllGetback(list);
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
}
