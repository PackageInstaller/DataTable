using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReturnTeamSevenDaysSignPanelCtrl : ActivityBaseCtrl
{
	public RawImage Tittle;

	public GameObject OneToSixAwardPos;

	public GameObject SevenAwardPos;

	public Dictionary<int, ReturnSevenSignItemCtrl> _dicSign = new Dictionary<int, ReturnSevenSignItemCtrl>();

	public Text Time;

	private long _endTime;

	private Dictionary<int, List<int>> _dicRound = new Dictionary<int, List<int>>();

	private int _nowRound;

	private List<int> _signIds;

	private int _canSignId;

	private ReturnTeamSceneCtrl _returnTeamSceneCtrl;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _signInConfig;

	public bool _haveClosePanel { get; set; }

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(Tittle, "Textures/Activity/ui-hg-cfjd-bt.png");
	}

	public override void InitReturnTeam(int activityId, ReturnTeamSceneCtrl returnTeamSceneCtrl)
	{
		_returnTeamSceneCtrl = returnTeamSceneCtrl;
		_activityId = activityId;
		_endTime = LocalPlayer.inst.model.return_team_closeTime;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId);
		StartCoroutine(ShowCD());
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_activity.on_activity_sign_in", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("signIds") as List<object>;
			_signIds = new List<int>();
			for (int i = 0; i < list.Count; i++)
			{
				_signIds.Add(int.Parse(list.get_Item(i).ToString()));
			}
			_canSignId = int.Parse(dictionary2.get_Item("canSignId").ToString());
			bool flag = bool.Parse(dictionary2.get_Item("canSign").ToString());
			_signInConfig = LogicCache.DicReLiSignInConfig.get_Item(activityId);
			_dicSign.Clear();
			_dicRound.Clear();
			foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in _signInConfig)
			{
				int num = int.Parse(item.Value.get_Item("id"));
				int num2 = int.Parse(item.Value.get_Item("rounds"));
				bool flag2 = num % 7 == 0;
				ReturnSevenSignItemCtrl returnSevenSignItemCtrl = (flag2 ? ReturnSevenSignItemCtrl.GetItem(SevenAwardPos, flag2) : ReturnSevenSignItemCtrl.GetItem(OneToSixAwardPos, flag2));
				bool flag3 = _signIds.Contains(num);
				bool isSelect = false;
				if (num <= _canSignId && !flag3)
				{
					isSelect = true;
				}
				if (!flag)
				{
					isSelect = false;
				}
				returnSevenSignItemCtrl.Init(num, flag3, isSelect, GetSignAward, activityId);
				_dicSign.Add(num, returnSevenSignItemCtrl);
				if (!_dicRound.ContainsKey(num2))
				{
					List<int> value = new List<int> { num };
					_dicRound.Add(num2, value);
				}
				else
				{
					_dicRound.get_Item(num2).Add(num);
				}
				if (num == _canSignId)
				{
					_nowRound = num2;
				}
			}
			ShowSignItems(1);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void ShowSignItems(int round)
	{
		List<int> list = _dicRound.get_Item(round);
		foreach (KeyValuePair<int, ReturnSevenSignItemCtrl> item in _dicSign)
		{
			item.Value.gameObject.SetActive(list.Contains(item.Key));
		}
	}

	private void GetSignAward(int Id)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("signId", (object)Id);
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_activity.on_activity_sign_in_get_awards", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.get_Item("rst").ToString() == "0")
			{
				AlertManager.ShowMini(HotBehaviour.LANG("764"));
			}
			else if (dictionary2.get_Item("result").ToString() == "issued")
			{
				IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(Id, _signInConfig);
				CommonResSceneCtrl.inst.ShowItems(dicByKey.get_Item("award"), (bool close) =>
				{
					_haveClosePanel = true;
				}, isDrawCard: false);
				_dicSign.get_Item(Id).RefreshUI();
				_signIds.Add(Id);
				if (_signIds.Count >= _signInConfig.Count)
				{
					_returnTeamSceneCtrl.CompleteActivityDelete(_activityId);
				}
			}
			else
			{
				AlertManager.ShowMini(dictionary2.get_Item("result").ToString());
			}
		}, (string err) =>
		{
			Debug.LogError(err.ToString());
		});
	}

	protected IEnumerator ShowCD()
	{
		while (true)
		{
			int deltaS = (int)(_endTime - RpcClient.inst.ServerTime);
			Time.text = string.Format(HotBehaviour.LANG("1378"), (deltaS / 86400).ToString(), (deltaS % 86400 / 3600).ToString("00"));
			if (deltaS <= 0)
			{
				break;
			}
			yield return new WaitForSeconds(1f);
		}
	}
}
