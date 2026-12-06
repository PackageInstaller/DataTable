using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkyKnightDecisionAwrdItemCtrl : HotBehaviour
{
	public Text Desc;

	public Text NeedScore;

	public GameObject Jump;

	public GameObject ComPlete;

	public GameObject Got;

	public Transform ResParent;

	private int _awardId;

	private CallBackVoid _onGetAwardBack;

	public static SkyKnightDecisionAwrdItemCtrl Show(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ActivityScene/SkyKnight/SkyKnightDecisionAwrdItem.prefab", -1, string.Empty).GetHotComponent<SkyKnightDecisionAwrdItemCtrl>();
	}

	public void Init(int awardId, bool haveFinish, bool hadGot, CallBackVoid getAwardBack)
	{
		_awardId = awardId;
		_onGetAwardBack = getAwardBack;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSkyKnightDicisionAward.get_Item(awardId);
		Desc.text = HotBehaviour.LANG("2149");
		Desc.rectTransform.sizeDelta = new Vector2((!(Desc.preferredWidth <= 330f)) ? 330f : Desc.preferredWidth, Desc.rectTransform.sizeDelta.y);
		NeedScore.text = readOnlyDictionary.get_Item("need_score");
		string[] array = readOnlyDictionary.get_Item("award").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(ResParent.gameObject, null);
			item.CommonShowRes(array2[1], array2[2], showResNum: true, isJump: false);
		}
		SetBtnState(haveFinish, hadGot);
	}

	public void SetBtnState(bool haveFinish, bool hadGot)
	{
		if (hadGot)
		{
			Got.SetActive(value: true);
			ComPlete.SetActive(value: false);
			Jump.SetActive(value: false);
		}
		else if (haveFinish)
		{
			Got.SetActive(value: false);
			ComPlete.SetActive(value: true);
			Jump.SetActive(value: false);
			ComPlete.GetComponent<WmCommonButton>().onClick.AddListener(OnClickGetAward);
		}
		else
		{
			Got.SetActive(value: false);
			ComPlete.SetActive(value: false);
			Jump.SetActive(value: true);
			Jump.GetComponent<WmCommonButton>().onClick.AddListener(OnClickJump);
		}
	}

	private void OnClickJump()
	{
		GotoManager.CheckGotoCondition(GotoType.Chapter, "4_2_3_1001_4020101", (bool back) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("763"));
		});
	}

	private void OnClickGetAward()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("awardId", (object)_awardId);
		dictionary.set_Item("activityId", (object)19);
		RpcClient.inst.RpcWait("main.logic_activity.on_get_reshaDecisionAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			string text = dictionary2.get_Item("award").ToString();
			if (!string.IsNullOrEmpty(text))
			{
				CommonResSceneCtrl.inst.ShowItems(text, null, isDrawCard: false);
			}
			if (_onGetAwardBack != null)
			{
				_onGetAwardBack();
			}
			_onGetAwardBack = null;
			SetBtnState(haveFinish: true, hadGot: true);
		}, (string err) =>
		{
			Debug.LogError("OnClickGetAward error: " + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}
}
