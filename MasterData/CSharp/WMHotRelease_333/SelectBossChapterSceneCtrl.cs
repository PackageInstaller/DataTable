using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectBossChapterSceneCtrl : WMBaseScene
{
	public Text LastRefreshTime;

	public Text RankLastRefreshTime;

	public Text RankLastBattleRefreshTime;

	public CanvasGroup NormalCanvas;

	public CanvasGroup RankCanvas;

	public Transform BossChaperLoadGroup;

	public GameObject NormalLight;

	public WmCommonToggle NormalToggle;

	public GameObject AdvanceLight;

	public WmCommonToggle AdvanceToggle;

	public GameObject TogglesParent;

	private Dictionary<int, int> _bossShowCountDic = new Dictionary<int, int>();

	private List<int> _bossList = new List<int>();

	private List<int> _rankBossList = new List<int>();

	private List<int> _allRankBossList = new List<int>();

	private Dictionary<int, BossChaterItemCtrl> _bossChaterItems = new Dictionary<int, BossChaterItemCtrl>();

	private Dictionary<int, BossChaterItemCtrl> _rankBossChaterItems = new Dictionary<int, BossChaterItemCtrl>();

	private Coroutine _cdCoroutine;

	private bool _jumpRank;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		TogglesParent.SetActive(value: false);
		_jumpRank = false;
		if (sceneData.objParam != null)
		{
			_jumpRank = bool.Parse(sceneData.objParam.ToString());
		}
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicBossChapterInfos = LogicCache.DicBossChapterInfos;
		_allRankBossList.Clear();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicBossChapterInfos)
		{
			string text = item.Value.get_Item("is_advance");
			if (!(text != "1"))
			{
				_allRankBossList.Add(int.Parse(item.Value.get_Item("chapterId")));
			}
		}
		ReqTodayBossInfo();
	}

	private void ReqTodayBossInfo()
	{
		RpcClient.inst.RpcWait("main.logic_chapter.on_getBossSelectSceneInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("bossShowCountDic") as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary.get_Item("rankBossShowCountDic") as Dictionary<string, object>;
			_bossShowCountDic.Clear();
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				_bossShowCountDic.Add(int.Parse(item.Key), int.Parse(item.Value.ToString()));
			}
			foreach (KeyValuePair<string, object> item2 in dictionary3)
			{
				if (_bossShowCountDic.ContainsKey(int.Parse(item2.Key)))
				{
					_bossShowCountDic.set_Item(int.Parse(item2.Key), int.Parse(item2.Value.ToString()));
				}
				else
				{
					_bossShowCountDic.Add(int.Parse(item2.Key), int.Parse(item2.Value.ToString()));
				}
			}
			if (dictionary.ContainsKey("resItems"))
			{
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary.get_Item("resItems") as List<object>)
				};
				CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, data, null, isDrawCard: false);
			}
			string[] array = dictionary.get_Item("bossIdArr").ToString().Split(';');
			string[] array2 = dictionary.get_Item("rankBossIdArr").ToString().Split(';');
			if (array.Length != 0)
			{
				_bossList.Clear();
				string[] array3 = array;
				foreach (string s in array3)
				{
					_bossList.Add(int.Parse(s));
				}
				_rankBossList.Clear();
				string[] array4 = array2;
				foreach (string s2 in array4)
				{
					_rankBossList.Add(int.Parse(s2));
				}
				NormalToggle.onValueChanged.AddListener(ToggleNormal);
				AdvanceToggle.onValueChanged.AddListener(ToggleAdvance);
				if (_jumpRank)
				{
					AdvanceToggle.isOn = true;
				}
				else
				{
					NormalToggle.isOn = true;
				}
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void LoadBossItem(List<int> bossList, bool isRank)
	{
		RectTransform rectTransform = BossChaperLoadGroup as RectTransform;
		if (bossList.Count <= 3)
		{
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
		}
		else
		{
			rectTransform.pivot = new Vector2(0f, 0.5f);
		}
		foreach (int boss in bossList)
		{
			BossChaterItemCtrl bossChaterItemCtrl = BossChaterItemCtrl.Show(BossChaperLoadGroup);
			int showCount = ((!_bossShowCountDic.ContainsKey(boss)) ? 1 : _bossShowCountDic.get_Item(boss));
			bossChaterItemCtrl.Init(boss, showCount);
			bossChaterItemCtrl.gameObject.SetActive(value: false);
			if (isRank)
			{
				_rankBossChaterItems.Add(boss, bossChaterItemCtrl);
				bool isLock = !_rankBossList.Contains(boss);
				bossChaterItemCtrl.ShowLock(isLock);
			}
			else
			{
				_bossChaterItems.Add(boss, bossChaterItemCtrl);
			}
		}
		ChangeGroupRect(bossList);
	}

	private void ChangeGroupRect(List<int> bossList)
	{
		RectTransform rectTransform = BossChaperLoadGroup as RectTransform;
		BossChaperLoadGroup.parent.GetComponent<ScrollRect>().normalizedPosition = new Vector2(0f, 1f);
		float x = -9f + 513f * (float)bossList.Count + 37f * (float)(bossList.Count - 1);
		rectTransform.sizeDelta = new Vector2(x, 710f);
	}

	private IEnumerator Tick()
	{
		int refreshDaySpace = int.Parse(LogicCache.DicBossRefreshCalendar.get_Item(0).get_Item("refresh_space"));
		long fiveTime = LocalPlayer.inst.model.past_monday_five_time;
		long serveTime = RpcClient.inst.ServerTime;
		int day = refreshDaySpace - 1 - (int)(serveTime - fiveTime) / 86400 % refreshDaySpace;
		int lastTime = (day + 1) * 24 * 60 * 60 - (int)(serveTime - fiveTime) % 86400;
		while (lastTime > 0)
		{
			day = refreshDaySpace - 1 - (int)(RpcClient.inst.ServerTime - fiveTime) / 86400 % refreshDaySpace;
			lastTime = (day + 1) * 24 * 60 * 60 - (int)(RpcClient.inst.ServerTime - fiveTime) % 86400;
			int hour = (lastTime - day * 24 * 3600) / 3600;
			int min = (lastTime - day * 24 * 3600 - hour * 3600) / 60;
			int ms = lastTime - day * 24 * 3600 - hour * 3600 - min * 60;
			if (hour > 0 || day > 0)
			{
				LastRefreshTime.text = HotBehaviour.LANG("1941") + string.Format(HotBehaviour.LANG("1527"), day, hour);
			}
			else
			{
				LastRefreshTime.text = HotBehaviour.LANG("1941") + string.Format(HotBehaviour.LANG("1681"), min, ms);
				if (ms <= 1 && min == 0)
				{
					break;
				}
			}
			yield return new WaitForSeconds(1f);
		}
		Common.ClearChilds(BossChaperLoadGroup);
		LastRefreshTime.text = HotBehaviour.LANG("1914");
		yield return new WaitForSeconds(5f);
		ReqTodayBossInfo();
	}

	private IEnumerator RankTick()
	{
		int refreshDaySpace = int.Parse(LogicCache.DicBossRefreshCalendar.get_Item(1).get_Item("refresh_space"));
		int refreshBattleDaySpace = int.Parse(LogicCache.DicBossRefreshCalendar.get_Item(1).get_Item("challenge_time"));
		long fiveTime = LocalPlayer.inst.model.past_monday_five_time;
		long serveTime = RpcClient.inst.ServerTime;
		int day = refreshDaySpace - 1 - (int)(serveTime - fiveTime) / 86400 % refreshDaySpace;
		int lastTime = (day + 1) * 24 * 60 * 60 - (int)(serveTime - fiveTime) % 86400;
		while (lastTime > 0)
		{
			day = refreshDaySpace - 1 - (int)(RpcClient.inst.ServerTime - fiveTime) / 86400 % refreshDaySpace;
			lastTime = (day + 1) * 24 * 60 * 60 - (int)(RpcClient.inst.ServerTime - fiveTime) % 86400;
			int hour = (lastTime - day * 24 * 3600) / 3600;
			int min = (lastTime - day * 24 * 3600 - hour * 3600) / 60;
			int ms = lastTime - day * 24 * 3600 - hour * 3600 - min * 60;
			if (day > refreshDaySpace - refreshBattleDaySpace)
			{
				int num = refreshBattleDaySpace - (refreshDaySpace - day);
				int num2 = (num + 1) * 24 * 60 * 60 - (int)(RpcClient.inst.ServerTime - fiveTime) % 86400;
				int num3 = (num2 - num * 24 * 3600) / 3600;
				int num4 = (num2 - num * 24 * 3600 - hour * 3600) / 60;
				int num5 = num2 - num * 24 * 3600 - hour * 3600 - min * 60;
				if (num3 > 0 || num > 0)
				{
					RankLastBattleRefreshTime.text = HotBehaviour.LANG("2129") + string.Format(HotBehaviour.LANG("1527"), num, num3);
				}
				else
				{
					RankLastBattleRefreshTime.text = HotBehaviour.LANG("2129") + string.Format(HotBehaviour.LANG("1681"), num4, num5);
				}
			}
			else if (hour > 0 || day > 0)
			{
				RankLastBattleRefreshTime.text = HotBehaviour.LANG("2130") + string.Format(HotBehaviour.LANG("1527"), day, hour);
			}
			else
			{
				RankLastBattleRefreshTime.text = HotBehaviour.LANG("2130") + string.Format(HotBehaviour.LANG("1681"), min, ms);
			}
			if (hour > 0 || day > 0)
			{
				RankLastRefreshTime.text = HotBehaviour.LANG("1941") + string.Format(HotBehaviour.LANG("1527"), day, hour);
			}
			else
			{
				RankLastRefreshTime.text = HotBehaviour.LANG("1941") + string.Format(HotBehaviour.LANG("1681"), min, ms);
				if (ms <= 1 && min == 0)
				{
					break;
				}
			}
			yield return new WaitForSeconds(1f);
		}
		Common.ClearChilds(BossChaperLoadGroup);
		RankLastRefreshTime.text = HotBehaviour.LANG("1914");
		yield return new WaitForSeconds(5f);
		ReqTodayBossInfo();
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	private void ToggleNormal(bool isChange)
	{
		NormalLight.SetActive(isChange);
		if (!isChange)
		{
			return;
		}
		if (_bossChaterItems.Count == 0)
		{
			LoadBossItem(_bossList, isRank: false);
		}
		else
		{
			ChangeGroupRect(_bossList);
		}
		foreach (KeyValuePair<int, BossChaterItemCtrl> bossChaterItem in _bossChaterItems)
		{
			bossChaterItem.Value.gameObject.SetActive(value: true);
		}
		foreach (KeyValuePair<int, BossChaterItemCtrl> rankBossChaterItem in _rankBossChaterItems)
		{
			rankBossChaterItem.Value.gameObject.SetActive(value: false);
		}
		if (_cdCoroutine != null)
		{
			StopCoroutine(_cdCoroutine);
		}
		_cdCoroutine = StartCoroutine(Tick());
		NormalCanvas.alpha = 1f;
		RankCanvas.alpha = 0f;
		sceneData.objParam = "false";
	}

	private void ToggleAdvance(bool isChange)
	{
		AdvanceLight.SetActive(isChange);
		if (!isChange)
		{
			return;
		}
		if (_rankBossChaterItems.Count == 0)
		{
			LoadBossItem(_allRankBossList, isRank: true);
		}
		else
		{
			ChangeGroupRect(_allRankBossList);
		}
		foreach (KeyValuePair<int, BossChaterItemCtrl> bossChaterItem in _bossChaterItems)
		{
			bossChaterItem.Value.gameObject.SetActive(value: false);
		}
		foreach (KeyValuePair<int, BossChaterItemCtrl> rankBossChaterItem in _rankBossChaterItems)
		{
			rankBossChaterItem.Value.gameObject.SetActive(value: true);
		}
		if (_cdCoroutine != null)
		{
			StopCoroutine(_cdCoroutine);
		}
		_cdCoroutine = StartCoroutine(RankTick());
		NormalCanvas.alpha = 0f;
		RankCanvas.alpha = 1f;
		sceneData.objParam = "true";
	}
}
