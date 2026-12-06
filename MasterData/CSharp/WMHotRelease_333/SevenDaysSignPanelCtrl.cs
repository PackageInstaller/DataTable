using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SevenDaysSignPanelCtrl : ActivityBaseCtrl
{
	public Toggle FirstRound;

	public Toggle SecondRound;

	public GameObject OneToSixAwardPos;

	public GameObject SevenAwardPos;

	private GameObject[] _roundUIArr = new GameObject[2];

	public GameObject FirstRed;

	public GameObject SecondRed;

	public Dictionary<int, SevenSignItemCtrl> _dicSign = new Dictionary<int, SevenSignItemCtrl>();

	public RawImage RoleImg;

	public Text Num1;

	public Text Num2;

	public static string CanSignRoundStr = "3_1";

	private List<int> _canSignFirst = new List<int>();

	private List<int> _canSignSecond = new List<int>();

	private Dictionary<int, List<int>> _dicRound = new Dictionary<int, List<int>>();

	private int _nowRound;

	private List<int> _signIds;

	private int _canSignId;

	private ActivitySceneCtrl _activitySceneCtrl;

	private bool _beforeFirst;

	private bool _beforeSecond;

	private Dictionary<int, int> resDic = new Dictionary<int, int>();

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activitySceneCtrl = activitySceneCtrl;
		_activityId = activityId;
		RedPoint.Show(FirstRed.transform);
		RedPoint.Show(SecondRed.transform);
		FirstRed.SetActive(value: false);
		SecondRed.SetActive(value: false);
		RpcClient.inst.RpcWait("main.logic_activity.on_guide_sign_in", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			List<object> list = dictionary.get_Item("signIds") as List<object>;
			_signIds = new List<int>();
			for (int i = 0; i < list.Count; i++)
			{
				_signIds.Add(int.Parse(list.get_Item(i).ToString()));
			}
			_canSignId = int.Parse(dictionary.get_Item("canSignId").ToString());
			bool flag = bool.Parse(dictionary.get_Item("canSign").ToString());
			_roundUIArr[0] = FirstRound.transform.GetChild(1).gameObject;
			_roundUIArr[1] = SecondRound.transform.GetChild(1).gameObject;
			FirstRound.onValueChanged.AddListener(ToggleFirstRound);
			SecondRound.onValueChanged.AddListener(ToggleSecondRound);
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicGuideSignInConfig = LogicCache.DicGuideSignInConfig;
			_dicSign.Clear();
			_dicRound.Clear();
			_canSignFirst.Clear();
			_canSignSecond.Clear();
			foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicGuideSignInConfig)
			{
				int num = int.Parse(item.Value.get_Item("id"));
				int num2 = int.Parse(item.Value.get_Item("rounds"));
				bool flag2 = num % 7 == 0;
				SevenSignItemCtrl sevenSignItemCtrl = (flag2 ? SevenSignItemCtrl.GetItem(SevenAwardPos, flag2) : SevenSignItemCtrl.GetItem(OneToSixAwardPos, flag2));
				bool flag3 = _signIds.Contains(num);
				bool flag4 = false;
				if (num <= _canSignId && !flag3)
				{
					flag4 = true;
				}
				if (!flag)
				{
					flag4 = false;
				}
				sevenSignItemCtrl.Init(num, flag3, flag4, GetSignAward, 3, GetRes);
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
				if (flag4 && num2 == 1)
				{
					_canSignFirst.Add(num);
					FirstRed.SetActive(value: true);
				}
				else if (flag4 && num2 == 2)
				{
					_canSignSecond.Add(num);
					SecondRed.SetActive(value: true);
				}
			}
			ShowResNum();
			if (_nowRound == 1)
			{
				FirstRound.isOn = true;
			}
			else if (_nowRound == 2)
			{
				SecondRound.isOn = true;
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void ToggleFirstRound(bool isChange)
	{
		if (isChange != _beforeFirst)
		{
			_beforeFirst = isChange;
			_roundUIArr[0].SetActive(isChange);
			ChangeDifferentRoundImg(1);
			ShowSignItems(1);
		}
	}

	private void ToggleSecondRound(bool isChange)
	{
		if (isChange != _beforeSecond)
		{
			_beforeSecond = isChange;
			_roundUIArr[1].SetActive(isChange);
			ChangeDifferentRoundImg(2);
			ShowSignItems(2);
		}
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
		RpcClient.inst.RpcWait("main.logic_activity.on_guide_get_awards", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.get_Item("rst").ToString() == "0")
			{
				AlertManager.ShowMini(HotBehaviour.LANG("764"));
			}
			else if (dictionary2.get_Item("result").ToString() == "issued")
			{
				IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(Id, LogicCache.DicGuideSignInConfig);
				CommonResSceneCtrl.inst.ShowItems(dicByKey.get_Item("award"), null, isDrawCard: false);
				_dicSign.get_Item(Id).RefreshUI();
				_signIds.Add(Id);
				if (_canSignFirst.Contains(Id))
				{
					_canSignFirst.Remove(Id);
					if (_canSignFirst.Count == 0)
					{
						FirstRed.SetActive(value: false);
					}
				}
				else if (_canSignSecond.Contains(Id))
				{
					_canSignSecond.Remove(Id);
					if (_canSignSecond.Count == 0)
					{
						SecondRed.SetActive(value: false);
					}
				}
				if (_signIds.Count >= LogicCache.DicGuideSignInConfig.Count)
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

	private void ChangeDifferentRoundImg(int round)
	{
		switch (round)
		{
		case 1:
			WMResourcesHelper.LoadTextureToRawImage(RoleImg, "Activity/round_1.png", (Texture tex) =>
			{
				RoleImg.SetNativeSize();
				RoleImg.transform.localPosition = new Vector2(-264f, 165f);
			});
			_activitySceneCtrl.ActivityItemDic.get_Item(_activityId).ChangeChapterImage("3_1");
			break;
		case 2:
			WMResourcesHelper.LoadTextureToRawImage(RoleImg, "Activity/round_2.png", (Texture tex) =>
			{
				RoleImg.SetNativeSize();
				RoleImg.transform.localPosition = new Vector2(-263.5f, 157f);
			});
			_activitySceneCtrl.ActivityItemDic.get_Item(_activityId).ChangeChapterImage("3_2");
			break;
		default:
			Debug.LogError("没有当前轮数需要的图片：" + round);
			break;
		}
	}

	private void GetRes(int resId, int num)
	{
		if (resDic.ContainsKey(resId))
		{
			resDic.set_Item(resId, resDic.get_Item(resId) + num);
		}
		else
		{
			resDic.Add(resId, num);
		}
	}

	private void ShowResNum()
	{
		if (resDic.ContainsKey(9001))
		{
			Num1.text = resDic.get_Item(9001).ToString();
		}
		else
		{
			Num1.text = "0";
		}
		if (resDic.ContainsKey(9002))
		{
			Num2.text = resDic.get_Item(9002).ToString();
		}
		else
		{
			Num2.text = "0";
		}
	}
}
