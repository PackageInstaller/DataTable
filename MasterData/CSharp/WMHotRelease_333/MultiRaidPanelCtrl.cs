using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MultiRaidPanelCtrl : HotBehaviour
{
	public GameObject Panel;

	public Text NormalProgress;

	public Text HardProgress;

	public Text Time;

	public GameObject Lock;

	private long _refreshTimeNext;

	private CallbackVoid _callBack;

	private int _normalChapterId = 1;

	private int _normalStoryLineId;

	private int _hardChapterId = 1;

	private bool _isLock;

	public static MultiRaidPanelCtrl GetItem(GameObject parent)
	{
		MultiRaidPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterScene/MultiRaidPanel.prefab", -1, string.Empty).GetHotComponent<MultiRaidPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(CallbackVoid callBack)
	{
		_callBack = callBack;
		RpcClient.inst.RpcWait("main.logic_chapter.on_getRaidProgressInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			LocalPlayer.inst.model.RefreshHardRaidInfo(dictionary);
			int num = int.Parse(dictionary.get_Item("normalStars").ToString());
			int num2 = int.Parse(dictionary.get_Item("hardStars").ToString());
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMultiRaidConfigByType.get_Item(12.ToString() + "_" + _normalChapterId);
			_normalStoryLineId = int.Parse(readOnlyDictionary.get_Item("storyLineId"));
			IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicMultiRaidStoryLineConfig.get_Item(_normalStoryLineId);
			int num3 = int.Parse(readOnlyDictionary2.get_Item("max_count")) * 3;
			NormalProgress.text = Mathf.Round(num * 100 / num3).ToString();
			IReadOnlyDictionary<string, string> readOnlyDictionary3 = LogicCache.DicMultiRaidConfigByType.get_Item(13 + "_" + _hardChapterId);
			IReadOnlyDictionary<string, string> readOnlyDictionary4 = LogicCache.DicMultiRaidStoryLineConfig.get_Item(LocalPlayer.inst.model.hard_raid_id);
			int num4 = int.Parse(readOnlyDictionary4.get_Item("max_count")) * 3;
			HardProgress.text = Mathf.Round(num2 * 100 / num4).ToString();
			_refreshTimeNext = LocalPlayer.inst.model.hard_raid_last_refresh_time + int.Parse(readOnlyDictionary3.get_Item("refresh_time")) * 3600;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("bufferId") as Dictionary<string, object>;
			LocalPlayer.inst.model.RefreshRaidBufferId(int.Parse(dictionary2.get_Item("buffer").ToString()));
			int num5 = int.Parse(dictionary.get_Item("completeNormal").ToString());
			_isLock = num5 < int.Parse(readOnlyDictionary2.get_Item("max_count"));
			Lock.SetActive(_isLock);
			StartCoroutine(ShowCD());
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void ChangePanel(bool isActive)
	{
		Panel.SetActive(isActive);
	}

	public void OnClickNormal()
	{
		if (_callBack != null)
		{
			_callBack();
		}
		WMSceneManager.inst.Forward(Scenes.MultiRaidScene, 12 + "_" + _normalChapterId + "_" + _normalStoryLineId);
	}

	public void OnClickHard()
	{
		if (_isLock)
		{
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1770"), HotBehaviour.LANG("1729"), HotBehaviour.LANG("1739")));
			return;
		}
		if (_callBack != null)
		{
			_callBack();
		}
		WMSceneManager.inst.Forward(Scenes.MultiRaidScene, 13 + "_" + _hardChapterId + "_" + LocalPlayer.inst.model.hard_raid_id);
	}

	protected IEnumerator ShowCD()
	{
		while (true)
		{
			int deltaS = (int)(_refreshTimeNext - RpcClient.inst.ServerTime);
			Time.text = HotBehaviour.LANG("1699") + "   " + deltaS / 86400 + "D" + deltaS % 86400 / 3600 + "H";
			if (deltaS <= 0)
			{
				StopAllCoroutines();
				Time.text = HotBehaviour.LANG("1699") + "   0D0H";
				Init(_callBack);
			}
			yield return new WaitForSeconds(1f);
		}
	}

	public void OnClickBuffs()
	{
		MultiRaidBuffsPanelCtrl.GetPanel().Init();
	}

	public void OnClickLock()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1825"));
	}

	public void GotoShop()
	{
	}
}
