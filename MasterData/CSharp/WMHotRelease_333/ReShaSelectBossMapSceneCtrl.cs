using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReShaSelectBossMapSceneCtrl : WMBaseScene
{
	public Transform VideoBG;

	public ToggleGroup MapLoadGroup;

	public Text ChapterName;

	public Text BossName;

	public BossMapInfoPanelCtrl BossMapInfoPanelCtrl;

	private int _bossId;

	private int _firstSelectIndex;

	private Dictionary<string, List<int>> _mapGetAwardDic = new Dictionary<string, List<int>>();

	private Dictionary<string, int> _mapGetHighestScoreDic = new Dictionary<string, int>();

	private Dictionary<string, MapRecord> _mapInfoDic = new Dictionary<string, MapRecord>();

	private List<string> _thisBossAllMap = new List<string>();

	private List<BossMapItemCtrl> mapItemList = new List<BossMapItemCtrl>();

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		string[] array = sceneData.objParam.ToString().Split('_');
		if (array.Length != 2)
		{
			Debug.LogError("传入场景参数有误：" + sceneData.objParam.ToString());
			return;
		}
		_bossId = int.Parse(array[0]);
		_firstSelectIndex = int.Parse(array[1]);
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicOneBossMapsConfig.get_Item(_bossId.ToString());
		foreach (IReadOnlyDictionary<string, string> item in list)
		{
			_thisBossAllMap.Add(item.get_Item("id"));
		}
		if (_thisBossAllMap.Count == 0)
		{
			Debug.LogError("当前boss没有关卡信息：" + _bossId);
			return;
		}
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(11, _bossId, _bossId);
		GameObject gameObject = LogicUtils.AddGameObjectChild(VideoBG, "Effect/UIEffect/" + storyLineConfigByKey.get_Item("bg"), -1, string.Empty);
		gameObject.SetActive(value: true);
		ChapterName.text = LogicCache.DicBossChapterInfos.get_Item(_bossId).get_Item("chapterNumber");
		BossName.text = LogicCache.DicBossChapterInfos.get_Item(_bossId).get_Item("chapterName");
		ReqBossMapInfo();
		GameAudioManger.Inst.PlayBGM(ChapterDialogBGM.GetValue(11 + "_" + _bossId));
	}

	private void ReqBossMapInfo()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("bossId", (object)_bossId);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getReshaBossMapsInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("bossInfo") as Dictionary<string, object>;
			if (dictionary3.Count == 0)
			{
				Debug.LogError("检查当前boss没有解锁关卡");
			}
			else
			{
				foreach (KeyValuePair<string, object> item in dictionary3)
				{
					string key = item.Key;
					Dictionary<string, object> dictionary4 = dictionary3.get_Item(key) as Dictionary<string, object>;
					_mapGetHighestScoreDic.Add(key, int.Parse(dictionary4.get_Item("highestScore").ToString()));
					List<int> list = new List<int>();
					foreach (object item2 in dictionary4.get_Item("haveGotAward") as List<object>)
					{
						list.Add(int.Parse(item2.ToString()));
					}
					_mapGetAwardDic.Add(key, list);
				}
				Dictionary<string, object> dictionary5 = dictionary2.get_Item("NomalMapInfo") as Dictionary<string, object>;
				Dictionary<string, object> dictionary6 = dictionary5.get_Item("mapsInfo") as Dictionary<string, object>;
				foreach (KeyValuePair<string, object> item3 in dictionary6)
				{
					string key2 = item3.Key;
					MapRecord value = new MapRecord(key2, item3.Value as Dictionary<string, object>)
					{
						bossId = _bossId,
						bossHighestScore = _mapGetHighestScoreDic.get_Item(key2)
					};
					_mapInfoDic.Add(key2, value);
				}
				foreach (string mapId in _thisBossAllMap)
				{
					BossMapItemCtrl mapItem = BossMapItemCtrl.Show(MapLoadGroup.transform);
					mapItemList.Add(mapItem);
					mapItem.Init(mapId, _mapInfoDic.ContainsKey(mapId), () =>
					{
						sceneData.objParam = _bossId + "_" + mapItemList.IndexOf(mapItem);
						ShowMapPanelInfo(mapId);
					});
				}
				mapItemList.get_Item(_firstSelectIndex).Toggle.isOn = true;
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void ShowMapPanelInfo(string mapId)
	{
		BossMapInfoPanelCtrl.Init(mapId, _mapInfoDic.get_Item(mapId), _mapGetHighestScoreDic.get_Item(mapId), _mapGetAwardDic.get_Item(mapId));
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
}
