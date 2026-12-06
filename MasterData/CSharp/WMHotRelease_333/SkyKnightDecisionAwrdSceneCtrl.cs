using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkyKnightDecisionAwrdSceneCtrl : WMBaseScene
{
	public RawImage Title;

	public Transform DecisionAwardItemLoadGroup;

	public GameObject GetAllAwardBtn;

	public GameObject GetBtnMask;

	public Text ScoreNumText;

	private List<int> _hadGetAwardIdList = new List<int>();

	private List<int> _canGetIdList = new List<int>();

	private int _resId = 5010;

	private Dictionary<int, SkyKnightDecisionAwrdItemCtrl> _allItemDic = new Dictionary<int, SkyKnightDecisionAwrdItemCtrl>();

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(Title, "Textures/SkyKnight/ui-tkqs-zstj-bt.png");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		InitScene();
	}

	private void InitScene()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)19);
		RpcClient.inst.RpcWait("main.logic_activity.on_enter_reshaDecisionAwardPanel", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("haveGetAward") as List<object>;
			foreach (object item in list)
			{
				_hadGetAwardIdList.Add(int.Parse(item.ToString()));
			}
			LoadAwardList();
		}, (string err) =>
		{
			Debug.LogError("ReShaDecisionAwrdDialog.Init error: " + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void LoadAwardList()
	{
		ResourceModel resById = ClientCache.GetResourceContainer().GetResById(_resId);
		long r_num = resById.r_num;
		ScoreNumText.text = r_num.ToString();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicSkyKnightDicisionAward = LogicCache.DicSkyKnightDicisionAward;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicSkyKnightDicisionAward)
		{
			int key = item.Key;
			if (_hadGetAwardIdList.Contains(key))
			{
				list2.Add(key);
				continue;
			}
			int num = int.Parse(item.Value.get_Item("need_score").ToString());
			if (r_num >= num)
			{
				_canGetIdList.Add(key);
			}
			else
			{
				list.Add(key);
			}
		}
		LoadAwardItem(_canGetIdList, haveFinish: true, haveGot: false);
		LoadAwardItem(list, haveFinish: false, haveGot: false);
		LoadAwardItem(list2, haveFinish: true, haveGot: true);
		SetAllGetBtnState();
	}

	private void LoadAwardItem(List<int> awardList, bool haveFinish, bool haveGot)
	{
		awardList.Sort();
		foreach (int id in awardList)
		{
			SkyKnightDecisionAwrdItemCtrl awardItem = SkyKnightDecisionAwrdItemCtrl.Show(DecisionAwardItemLoadGroup);
			awardItem.Init(id, haveFinish, haveGot, () =>
			{
				_canGetIdList.Remove(id);
				_hadGetAwardIdList.Add(id);
				awardItem.transform.SetAsLastSibling();
				SetAllGetBtnState();
			});
			_allItemDic.Add(id, awardItem);
		}
		float num = 12f + 166f * (float)_allItemDic.Count + 16.72f * (float)(_allItemDic.Count - 1);
		float height = DecisionAwardItemLoadGroup.parent.GetComponent<RectTransform>().rect.height;
		if (num < height)
		{
			num = height;
		}
		RectTransform component = DecisionAwardItemLoadGroup.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.sizeDelta.x, num);
	}

	public void OnClickGetAllAward()
	{
		if (_canGetIdList.Count == 0)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)19);
		RpcClient.inst.RpcWait("main.logic_activity.on_get_reshaDecisionAllAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			string text = dictionary2.get_Item("award").ToString();
			if (!string.IsNullOrEmpty(text))
			{
				CommonResSceneCtrl.inst.ShowItems(text, null, isDrawCard: false);
			}
			List<object> list = dictionary2.get_Item("getAwardId") as List<object>;
			foreach (object item in list)
			{
				int num = int.Parse(item.ToString());
				_canGetIdList.Remove(num);
				_hadGetAwardIdList.Add(num);
				_allItemDic.get_Item(num).transform.SetAsLastSibling();
				_allItemDic.get_Item(num).SetBtnState(haveFinish: true, hadGot: true);
				SetAllGetBtnState();
			}
		}, (string err) =>
		{
			Debug.LogError("OnClickGetAllAward error: " + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void SetAllGetBtnState()
	{
		GetBtnMask.SetActive(_canGetIdList.Count == 0);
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
