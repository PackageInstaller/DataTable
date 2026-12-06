using System;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class SkyDrawAwardSceneCtrl : WMBaseScene
{
	public enum DrawRewardType
	{
		ShowMasking,
		ChangeSpineState
	}

	public RawImage TitleImg;

	public Text ResNumText;

	public Text CurPoolTitle;

	public Text DrawTimesText;

	public Text CostResNumText;

	public Button DrawBtn;

	public Image LeftBtn;

	public Image RightBtn;

	public GameObject PointObj;

	public Transform PointGroup;

	public Transform AwardItemContent;

	public GameObject DrawOutMask;

	public GameObject LockMask;

	public GameObject DrawingMask;

	public GameObject DrawingMask2;

	public SkeletonGraphic Sg;

	public float DrawTime = 2f;

	public DrawRewardType DrawType = DrawRewardType.ChangeSpineState;

	public Text LastTimeText;

	private int _curChooseIndex;

	private int[] _allPoolArr;

	private Dictionary<int, Dictionary<int, int>> _curAwardData = new Dictionary<int, Dictionary<int, int>>();

	private int _resId = 4013;

	private UIItemPoolComponentV2 _rewardItemPool;

	private int _activityId = 19;

	private int _maxPoolIndex;

	private List<GameObject> _pointList = new List<GameObject>();

	private int _canDrawTimes;

	private bool _haveDrawOut;

	private bool _haveUnlock;

	private Dictionary<int, string> _titleImgDic = new Dictionary<int, string>
	{
		{ 19, "DrawReward/ui_tkqs_dhs_logo.png" },
		{ 31, "DrawReward/ui_xctbhd_dhs_logo.png" }
	};

	private Dictionary<int, int> _resIdDic = new Dictionary<int, int>
	{
		{ 19, 4013 },
		{ 31, 4015 }
	};

	private Dictionary<int, string> _selectedTextColorDic = new Dictionary<int, string>
	{
		{ 19, "365c34" },
		{ 31, "B08234" }
	};

	private Dictionary<int, string> _unSelectedTextColorDic = new Dictionary<int, string>
	{
		{ 19, "92d28e" },
		{ 31, "CD912A" }
	};

	private void Start()
	{
		if (_titleImgDic.ContainsKey(_activityId))
		{
			WMClientLanguage.SetLanguageTexture(TitleImg, _titleImgDic.get_Item(_activityId));
		}
		_rewardItemPool = new UIItemPoolComponentV2(CreateDrawAwardItem);
		int key = int.Parse(LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("use_draw_pool_group"));
		string[] array = LogicCache.DicRewardPoolGroupConfig.get_Item(key).get_Item("use_pool").Split(';');
		_allPoolArr = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			_allPoolArr[i] = int.Parse(array[i]);
		}
		if (LastTimeText != null)
		{
			LastTimeText.transform.parent.gameObject.SetActive(value: true);
			StartCoroutine(ChangeCd(LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId), LastTimeText));
		}
	}

	private void OnDestroy()
	{
		_rewardItemPool.Clear();
	}

	private void AddClickEvent()
	{
		DrawBtn.onClick.AddListener(() =>
		{
			if (_canDrawTimes <= 0)
			{
				if (!_haveUnlock)
				{
					AlertManager.ShowMini(HotBehaviour.LANG("2145"));
				}
				else if (_haveDrawOut)
				{
					AlertManager.ShowMini(HotBehaviour.LANG("2144"));
				}
				else
				{
					AlertManager.ShowMini(HotBehaviour.LANG("2143"));
				}
			}
			else
			{
				Dictionary<string, object> data = new Dictionary<string, object>
				{
					["activityId"] = _activityId,
					["poolId"] = _allPoolArr[_curChooseIndex]
				};
				RpcClient.inst.RpcWait("main.logic_draw_award.on_draw_award", data, (object rst) =>
				{
					Dictionary<string, object> rstDic = rst as Dictionary<string, object>;
					ResFinalData data2 = new ResFinalData();
					data2.ResList = rstDic.get_Item("getRes") as List<object>;
					if (DrawType == DrawRewardType.ShowMasking)
					{
						DrawingMask.SetActive(value: true);
						WMTimer.Delay(DrawTime, () =>
						{
							DrawingMask.SetActive(value: false);
							CommonResSceneCtrl.inst.ShowAll(data2, null, isDrawCard: false);
							OnRefreshData(rstDic.get_Item("poolData") as Dictionary<string, object>);
						});
					}
					else if (DrawType == DrawRewardType.ChangeSpineState)
					{
						DrawingMask2.SetActive(value: true);
						Sg.startingAnimation = "idle3";
						Sg.Initialize(overwrite: true);
						WMTimer.Delay(DrawTime, () =>
						{
							DrawingMask2.SetActive(value: false);
							CommonResSceneCtrl.inst.ShowAll(data2, null, isDrawCard: false);
							Sg.startingAnimation = "idle1";
							Sg.Initialize(overwrite: true);
							OnRefreshData(rstDic.get_Item("poolData") as Dictionary<string, object>);
						});
					}
					else
					{
						CommonResSceneCtrl.inst.ShowAll(data2, null, isDrawCard: false);
						OnRefreshData(rstDic.get_Item("poolData") as Dictionary<string, object>);
					}
				}, (string err) =>
				{
					Debug.LogError("SkyDrawAwardSceneCtrl.DrawBtn.onClick error: " + err.ToString());
					AlertManager.ShowMini(err.ToString());
				});
			}
		});
	}

	public void OnClickLeftBtn()
	{
		if (_curChooseIndex > 0)
		{
			_curChooseIndex--;
			RefreshPoint();
			RefreshUI();
		}
	}

	public void OnClickLRightBtn()
	{
		if (_curChooseIndex < _allPoolArr.Length - 1)
		{
			_curChooseIndex++;
			RefreshPoint();
			RefreshUI();
		}
	}

	private DrawAwardItemCtrl CreateDrawAwardItem()
	{
		return DrawAwardItemCtrl.GetItem(AwardItemContent.gameObject, _activityId);
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (sceneData.objParam == null)
		{
			Debug.LogError("抽奖场景没有传参，请检查");
			return;
		}
		_activityId = int.Parse(sceneData.objParam.ToString());
		_resId = _resIdDic.get_Item(_activityId);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_draw_award.on_enter_award_pool", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			OnRefreshData(dictionary2.get_Item("backInfo") as Dictionary<string, object>);
			AddClickEvent();
		}, (string err) =>
		{
			Debug.LogError("SkyDrawAwardSceneCtrl.InitScene error: " + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void OnRefreshData(Dictionary<string, object> data)
	{
		_maxPoolIndex = int.Parse(data.get_Item("rewardMaxPoolIndex").ToString());
		Dictionary<string, object> dictionary = data.get_Item("awardPool") as Dictionary<string, object>;
		foreach (string key in dictionary.Keys)
		{
			Dictionary<string, object> dictionary2 = dictionary.get_Item(key) as Dictionary<string, object>;
			_curAwardData.set_Item(int.Parse(key), new Dictionary<int, int>());
			foreach (string key2 in dictionary2.Keys)
			{
				_curAwardData.get_Item(int.Parse(key)).set_Item(int.Parse(key2), int.Parse(dictionary2.get_Item(key2).ToString()));
			}
		}
		if (_maxPoolIndex >= _allPoolArr.Length)
		{
			_curChooseIndex = _allPoolArr.Length - 1;
		}
		else
		{
			_curChooseIndex = _maxPoolIndex;
		}
		RefreshPoint();
		RefreshUI();
	}

	private void RefreshPoint()
	{
		if (_pointList.Count == 0)
		{
			int[] allPoolArr = _allPoolArr;
			for (int i = 0; i < allPoolArr.Length; i++)
			{
				int num = allPoolArr[i];
				GameObject gameObject = UnityEngine.Object.Instantiate(PointObj);
				gameObject.transform.SetParent(PointGroup);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = Vector3.one;
				gameObject.name = "Point_" + num;
				gameObject.SetActive(value: true);
				_pointList.Add(gameObject);
			}
		}
		string text = "365c34";
		if (_selectedTextColorDic.ContainsKey(_activityId))
		{
			text = _selectedTextColorDic.get_Item(_activityId);
		}
		string text2 = "92d28e";
		if (_unSelectedTextColorDic.ContainsKey(_activityId))
		{
			text2 = _unSelectedTextColorDic.get_Item(_activityId);
		}
		for (int j = 0; j < _pointList.Count; j++)
		{
			for (int k = 0; k < _pointList.get_Item(j).transform.childCount; k++)
			{
				_pointList.get_Item(j).transform.GetChild(k).gameObject.SetActive(value: false);
			}
			int num2 = _allPoolArr[j];
			if (LogicCache.DicRewardPoolConfig.get_Item(num2).get_Item("pool_type") == "1")
			{
				if (_allPoolArr[_curChooseIndex] == num2)
				{
					_pointList.get_Item(j).transform.GetChild(4).gameObject.SetActive(value: true);
				}
				else
				{
					_pointList.get_Item(j).transform.GetChild(3).gameObject.SetActive(value: true);
				}
				continue;
			}
			_pointList.get_Item(j).transform.GetChild(5).gameObject.SetActive(value: true);
			if (_allPoolArr[_curChooseIndex] == num2)
			{
				_pointList.get_Item(j).transform.GetChild(1).gameObject.SetActive(value: true);
				_pointList.get_Item(j).transform.GetChild(5).GetComponent<Text>().text = string.Format("<color=#" + text + ">{0}</color>", (j + 1).ToString());
				continue;
			}
			_pointList.get_Item(j).transform.GetChild(5).GetComponent<Text>().text = string.Format("<color=#" + text2 + ">{0}</color>", (j + 1).ToString());
			if (_maxPoolIndex > j)
			{
				_pointList.get_Item(j).transform.GetChild(0).gameObject.SetActive(value: true);
			}
			else
			{
				_pointList.get_Item(j).transform.GetChild(2).gameObject.SetActive(value: true);
			}
		}
		LeftBtn.color = ((_curChooseIndex > 0) ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 1f, 1f, 0.2f));
		RightBtn.color = ((_curChooseIndex < _allPoolArr.Length - 1) ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 1f, 1f, 0.2f));
	}

	private void RefreshUI()
	{
		int num = ((_curChooseIndex < _allPoolArr.Length - 1) ? (_curChooseIndex + 1) : Math.Max(_maxPoolIndex + 1, _allPoolArr.Length));
		CurPoolTitle.text = string.Format(HotBehaviour.LANG("2142"), num.ToString("00"));
		ResourceModel resById = ClientCache.GetResourceContainer().GetResById(_resId);
		ResNumText.text = LogicUtils.ConvertResNumToString(resById.r_num);
		string[] array = LogicCache.DicRewardPoolConfig.get_Item(_allPoolArr[_curChooseIndex]).get_Item("use_res").Split('-');
		int val = (int)resById.r_num / int.Parse(array[2]);
		string[] array2 = LogicCache.DicRewardPoolConfig.get_Item(_allPoolArr[_curChooseIndex]).get_Item("use_award").Split(';');
		int num2 = 0;
		_rewardItemPool.RecycleAll();
		AwardItemContent.parent.GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;
		_haveUnlock = _curAwardData.ContainsKey(_allPoolArr[_curChooseIndex]);
		string[] array3 = array2;
		foreach (string s in array3)
		{
			int num3 = int.Parse(LogicCache.DicRewardConfig.get_Item(int.Parse(s)).get_Item("max_draw_time"));
			int num4 = 0;
			if (_haveUnlock && _curAwardData.get_Item(_allPoolArr[_curChooseIndex]).ContainsKey(int.Parse(s)))
			{
				num4 = _curAwardData.get_Item(_allPoolArr[_curChooseIndex]).get_Item(int.Parse(s));
			}
			int num5 = Math.Max(num3 - num4, 0);
			DrawAwardItemCtrl drawAwardItemCtrl = _rewardItemPool.GetObject() as DrawAwardItemCtrl;
			drawAwardItemCtrl.Init(int.Parse(s), num5, _haveUnlock);
			num2 += num5;
		}
		RectTransform component = AwardItemContent.GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(component);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Math.Max(AwardItemContent.GetComponent<GridLayoutGroup>().preferredHeight + 1f, AwardItemContent.parent.GetComponent<RectTransform>().rect.height));
		_haveDrawOut = num2 == 0;
		if (_haveUnlock)
		{
			_canDrawTimes = Math.Min(val, num2);
		}
		else
		{
			_canDrawTimes = 0;
		}
		if (_canDrawTimes == 0)
		{
			int num6 = int.Parse(array[2]);
			DrawTimesText.text = string.Format(HotBehaviour.LANG("2141"), "<color=#da6516>" + 1 + "</color>");
			CostResNumText.text = "X" + num6;
		}
		else
		{
			int num7 = int.Parse(array[2]) * _canDrawTimes;
			DrawTimesText.text = string.Format(HotBehaviour.LANG("2141"), "<color=#da6516>" + _canDrawTimes + "</color>");
			CostResNumText.text = "X" + num7;
		}
		LockMask.SetActive(!_haveUnlock);
		DrawOutMask.SetActive(_haveDrawOut);
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene(sceneData.objParam);
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public void OnClickCoin()
	{
		StorageResInfoDialogCtrl.GetDialog().Show(_resId, isJump: true);
	}

	private IEnumerator ChangeCd(long endTime, Text ActivityLastTime)
	{
		int lastTime = (int)(endTime - RpcClient.inst.ServerTime);
		ActivityBaseCtrl.ShowCdText(lastTime, ActivityLastTime);
		while (lastTime >= 0)
		{
			yield return new WaitForSeconds(1f);
			lastTime--;
			ActivityBaseCtrl.ShowCdText(lastTime, ActivityLastTime);
		}
		if (lastTime <= 0)
		{
			ActivityLastTime.text = HotBehaviour.LANG("1109") + string.Format(HotBehaviour.LANG("1681"), 0, 0);
		}
	}
}
