using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossChallengeCumulativeScorItemCtrl : HotBehaviour
{
	public GameObject GetButton;

	public GameObject JumpButton;

	public GameObject CompletedButten;

	public Text ScoreText;

	public Transform Parent;

	private CallbackVoid _Jump;

	private CallBackInt _OnClickGetCallback;

	private int _stageId;

	private int _bossId;

	public static BossChallengeCumulativeScorItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/BossChallenge/BossChallengeCumulativeScorItem", -1, string.Empty).GetHotComponent<BossChallengeCumulativeScorItemCtrl>();
	}

	public void Init(int bossId, int stageId, int score, string res, bool isAchieved, bool isGet, CallbackVoid Jump, CallBackInt OnClickGetCallback)
	{
		_Jump = Jump;
		_bossId = bossId;
		_stageId = stageId;
		_OnClickGetCallback = OnClickGetCallback;
		ScoreText.text = score.ToString();
		string[] array = res.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('-');
			BossChallengeResItemCtrl item = BossChallengeResItemCtrl.GetItem(Parent.gameObject);
			item.Init(int.Parse(array3[1].ToString()), array3[2]);
		}
		CompletedButten.SetActive(isAchieved && isGet);
		GetButton.SetActive(isAchieved && !isGet);
		JumpButton.SetActive(!isAchieved);
	}

	public void OnClickGetButton()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("bossId", (object)_bossId);
		dictionary.set_Item("awardStageId", (object)_stageId);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getBossWeekAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (!string.IsNullOrEmpty(dictionary2.get_Item("award").ToString()))
			{
				CommonResSceneCtrl.inst.ShowItems(dictionary2.get_Item("award").ToString(), null, isDrawCard: false);
			}
			RefreshGet();
			if (_OnClickGetCallback != null)
			{
				_OnClickGetCallback(_stageId);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	public void RefreshGet()
	{
		CompletedButten.SetActive(value: true);
		GetButton.SetActive(value: false);
		JumpButton.SetActive(value: false);
		gameObject.transform.SetAsLastSibling();
	}

	public void OnClickJumpButton()
	{
		if (_Jump != null)
		{
			_Jump();
		}
	}
}
