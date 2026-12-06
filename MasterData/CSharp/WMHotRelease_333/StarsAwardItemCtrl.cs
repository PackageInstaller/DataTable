using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StarsAwardItemCtrl : HotBehaviour
{
	public Text StarsCount;

	public GameObject ResGroup;

	public GameObject HadFinish;

	public GameObject NoFinish;

	public Button CanGet;

	private bool _isGet;

	private bool _canGet;

	private int _id;

	private CallBackInt _callback;

	public static StarsAwardItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterScene/StarsAwardItem", -1, string.Empty).GetHotComponent<StarsAwardItemCtrl>();
	}

	private void OnDisable()
	{
		CanGet.onClick.RemoveAllListeners();
	}

	public void Init(int id, IReadOnlyDictionary<string, string> config, bool isGet, bool canGet, CallBackInt callback)
	{
		_canGet = canGet;
		_id = id;
		_isGet = isGet;
		_callback = callback;
		StarsCount.text = config.get_Item("star_count");
		ResGroup.transform.DestroyAllChildren();
		string[] array = config.get_Item("award").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(ResGroup, null);
			item.ShowResUINewFrame(array2[1], array2[2]);
		}
		HadFinish.SetActive(isGet);
		CanGet.gameObject.SetActive(canGet);
		NoFinish.SetActive(!isGet && !canGet);
		if (canGet)
		{
			CanGet.onClick.AddListener(OnClickAward);
		}
	}

	public void OnClickAward()
	{
		if (!_canGet)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("starAwardsId", (object)_id);
		RpcClient.inst.Rpc("main.logic_chapter.on_getStarAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("fail"))
			{
				AlertManager.ShowMini(dictionary2.get_Item("fail").ToString());
			}
			else
			{
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary2.get_Item("resList") as List<object>)
				};
				CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, data, (bool isAward) =>
				{
				}, isDrawCard: false);
				_canGet = false;
				_isGet = true;
				HadFinish.SetActive(value: true);
				CanGet.gameObject.SetActive(value: false);
				NoFinish.SetActive(value: false);
				GameAudioManger.Inst.PlayAudioByName("g_ui_default_Play");
				if (dictionary2.ContainsKey("get_star_awards"))
				{
					List<object> starAwardList = dictionary2.get_Item("get_star_awards") as List<object>;
					LocalPlayer.inst.model.RefreshStarAwardsList(starAwardList);
				}
				else if (dictionary2.ContainsKey("get_hard_raid_star_awards"))
				{
					LocalPlayer.inst.model.RefreshHardRaidInfo(dictionary2);
				}
				if (_callback != null)
				{
					_callback(_id);
				}
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}
}
