using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhineTigerSignPanelCtrl : ActivityBaseCtrl
{
	public RawImage RoleImage;

	public Text NameText;

	public GameObject Tag;

	public GameObject OneToSixAwardPos;

	public GameObject SevenAwardPos;

	public Dictionary<int, SevenSignItemCtrl> _dicSign = new Dictionary<int, SevenSignItemCtrl>();

	public Text Time;

	private Dictionary<int, List<int>> _dicRound = new Dictionary<int, List<int>>();

	private int _nowRound;

	private List<int> _signIds;

	private int _canSignId;

	private ActivitySceneCtrl _activitySceneCtrl;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _signInConfig;

	private long _endTime;

	public bool _haveClosePanel { get; set; }

	private void RefreshUI(string config)
	{
		string[] array = config.Split(';');
		WMResourcesHelper.LoadTextureToRawImage(RoleImage, "Textures/Activity/" + array[0] + ".png", (Texture tex) =>
		{
			RoleImage.SetNativeSize();
		});
		NameText.text = HotBehaviour.LANG(array[1]);
		string[] array2 = array[2].Split(':');
		string[] array3 = array[3].Split(':');
		RoleImage.transform.localPosition = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
		Tag.transform.localPosition = new Vector3(float.Parse(array3[0]), float.Parse(array3[1]), 0f);
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activitySceneCtrl = activitySceneCtrl;
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId);
		_endTime = LogicUtils.DateTimeToUnixTimeStamp(readOnlyDictionary.get_Item("close_time"));
		RefreshUI(readOnlyDictionary.get_Item("custom_param").ToString());
		StartCoroutine(ShowCD());
		string rpcCmd = ((_activityId != 13) ? "main.logic_activity.on_activity_sign_in" : "main.logic_activity.on_guide_rhinetiger_sign_in");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait(rpcCmd, dictionary, (object rst) =>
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
			if (activityId == 13)
			{
				_signInConfig = LogicCache.DicRhineTigerSignInConfig;
			}
			else
			{
				_signInConfig = LogicCache.DicReLiSignInConfig.get_Item(activityId);
			}
			_dicSign.Clear();
			_dicRound.Clear();
			foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in _signInConfig)
			{
				int num = int.Parse(item.Value.get_Item("id"));
				int num2 = int.Parse(item.Value.get_Item("rounds"));
				bool flag2 = num % 7 == 0;
				SevenSignItemCtrl sevenSignItemCtrl = (flag2 ? SevenSignItemCtrl.GetItem(SevenAwardPos, flag2) : SevenSignItemCtrl.GetItem(OneToSixAwardPos, flag2));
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
				sevenSignItemCtrl.Init(num, flag3, isSelect, GetSignAward, activityId);
				_dicSign.Add(num, sevenSignItemCtrl);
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
		foreach (KeyValuePair<int, SevenSignItemCtrl> item in _dicSign)
		{
			item.Value.gameObject.SetActive(list.Contains(item.Key));
		}
	}

	private void GetSignAward(int Id)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("signId", (object)Id);
		dictionary.set_Item("activityId", (object)_activityId);
		string rpcCmd = ((_activityId != 13) ? "main.logic_activity.on_activity_sign_in_get_awards" : "main.logic_activity.on_guide_rhinetiger_get_awards");
		RpcClient.inst.RpcWait(rpcCmd, dictionary, (object rst) =>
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
					_activitySceneCtrl.CompleteActivityDelete(_activityId);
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
			yield return new WaitForSeconds(1f);
		}
	}
}
