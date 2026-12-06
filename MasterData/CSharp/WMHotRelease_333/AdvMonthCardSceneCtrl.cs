using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdvMonthCardSceneCtrl : WMBaseScene
{
	public RawImage Bg;

	public Text LevelText;

	public Text ExpProgressText;

	public Text WeeklyExpProgressText;

	public Text CDText;

	public RawImage TitleImg;

	public RawImage RoleImg;

	public Text RoleNameText;

	public Slider ExpSlider;

	public Slider WeeklyExpSlider;

	public GameObject LeftMask;

	public GameObject RightMask;

	public GameObject BuyStageBtn;

	public Text BuyStageBtnText;

	public Transform GetAwardsBtnRP;

	public RectTransform LvAwardsArea;

	public GameObject LevelAwardsPanel;

	public Transform LvAwardsItemParent;

	public Transform LvAwardsItemHideParent;

	public WMScrollGridGroup ScrollGridGroup;

	public Transform CurLevelBg;

	public Transform LvAwardsItemLvLineParent;

	public GameObject GetAllMissionAwardsBtn;

	public GameObject GetAllMissionAwardsBtnRP;

	public GameObject MissionsPanel;

	public GameObject DailyMission;

	public GameObject WeeklyMission;

	public GameObject NormalMission;

	public Transform DailyMissionAnchor;

	public Transform WeeklyMissionAnchor;

	public Transform NormalMissionAnchor;

	public Text KeyLvAwardText;

	public GameObject KeyBaseAwardAnchor;

	public GameObject KeyBaseAwardLockImg;

	public GameObject[] KeyAdvAwardResItems;

	public GameObject[] KeyAdvAwardAnchors;

	public GameObject[] KeyAdvAwardLockImgs;

	public Button KeyLvAwardBtn;

	public Toggle AwardsToggle;

	public Toggle DailyMissionToggle;

	public Toggle WeeklyMissionToggle;

	public Toggle NormalMissionToggle;

	public GameObject DailyMissionTabRP;

	public GameObject WeeklyMissionTabRP;

	public GameObject NormalMissionTabRP;

	public GameObject BuyLevelBtn;

	public GameObject MaxLevelBtn;

	public GameObject WeeklyExp;

	private const string COOKIE_KEY_ACTIVITY_ID = "AMC_activityId";

	private const string COOKIE_KEY_DAILY = "AMC_haveShowedRPDailyMissionIdList";

	private const string COOKIE_KEY_WEEKLY = "AMC_haveShowedRPWeeklyMissionIdList";

	private const string COOKIE_KEY_NORMAL = "AMC_haveShowedRPNormalMissionIdList";

	private CommonResItemCtrl _keyBaseAwardItem;

	private List<CommonResItemCtrl> _keyAdvAwardItemList = new List<CommonResItemCtrl>();

	private float _lvAwardItemWidth;

	private int _curKeyAwardLevel = -1;

	private int _curExp;

	private int _curWeekExp;

	private int _curLevel;

	private int _curStage;

	private int _maxLevel;

	private string _activtiyId;

	private bool _inited;

	private bool _isMaxLv;

	private bool _isReachWeeklyExpLimit;

	private Dictionary<int, AMCLvAwardsItemCtrl> _itemCtrlDic = new Dictionary<int, AMCLvAwardsItemCtrl>();

	private UIItemPoolComponent<AMCLvAwardsItemCtrl> _lvAwardsItemPool;

	private List<int> _haveGotBaseAwardLvList;

	private List<int> _haveGotAdvAwardLvList;

	private List<IReadOnlyDictionary<string, string>> _levelAwardsConfig;

	private IReadOnlyDictionary<string, string> _baseConfig;

	private int _maxLevelNeedExp;

	private List<int> _canGetAwardsDaliyMissionIdList = new List<int>();

	private List<int> _canGetAwardsWeeklyMissionIdList = new List<int>();

	private List<int> _canGetAwardsNormalMissionIdList = new List<int>();

	private List<AdvMonthCardMissionData> _dailyMissionDataList = new List<AdvMonthCardMissionData>();

	private List<AdvMonthCardMissionData> _weeklyMissionDataList = new List<AdvMonthCardMissionData>();

	private List<AdvMonthCardMissionData> _normalMissionDataList = new List<AdvMonthCardMissionData>();

	private Dictionary<string, AdvMonthCardMissionItemCtrl> _dailyMissionItemDic = new Dictionary<string, AdvMonthCardMissionItemCtrl>();

	private Dictionary<string, AdvMonthCardMissionItemCtrl> _weeklyMissionItemDic = new Dictionary<string, AdvMonthCardMissionItemCtrl>();

	private Dictionary<string, AdvMonthCardMissionItemCtrl> _normalMissionItemDic = new Dictionary<string, AdvMonthCardMissionItemCtrl>();

	private UIItemPoolComponent<AdvMonthCardMissionItemCtrl> _dailyMissionItemPool;

	private UIItemPoolComponent<AdvMonthCardMissionItemCtrl> _weeklyMissionItemPool;

	private UIItemPoolComponent<AdvMonthCardMissionItemCtrl> _normalMissionItemPool;

	private Color _selectedColor = new Color(243f / 255f, 213f / 255f, 154f / 255f, 1f);

	private Color _unselectedColor = new Color(155f / 255f, 152f / 255f, 146f / 255f, 1f);

	private List<string> _hideWeeklyMission = new List<string> { "4", "5", "10" };

	private List<string> _hideNormalMission = new List<string> { "2" };

	private string _needHideActivityId = "8";

	private bool _clickAwardsParentNeedSetPos;

	private Coroutine _countDownCoroutine;

	private void Awake()
	{
		SwitchToggleState(canBeInteractedWith: false);
		RedPoint.Show(GetAwardsBtnRP);
		GetAwardsBtnRP.gameObject.SetActive(value: false);
		RedPoint.Show(DailyMissionTabRP.transform);
		DailyMissionTabRP.SetActive(value: false);
		RedPoint.Show(WeeklyMissionTabRP.transform);
		WeeklyMissionTabRP.SetActive(value: false);
		RedPoint.Show(NormalMissionTabRP.transform);
		NormalMissionTabRP.SetActive(value: false);
		RedPoint.Show(GetAllMissionAwardsBtnRP.transform);
		_dailyMissionItemPool = new UIItemPoolComponent<AdvMonthCardMissionItemCtrl>();
		_dailyMissionItemPool.Init(CreateDailyMissionItem, HideMissionItem);
		_weeklyMissionItemPool = new UIItemPoolComponent<AdvMonthCardMissionItemCtrl>();
		_weeklyMissionItemPool.Init(CreateWeeklyMissionItem, HideMissionItem);
		_normalMissionItemPool = new UIItemPoolComponent<AdvMonthCardMissionItemCtrl>();
		_normalMissionItemPool.Init(CreateNormalMissionItem, HideMissionItem);
	}

	private void OnEnable()
	{
		RpcClient.inst.On("RFH_BIG_MON_CARD_DAY_MIS", (object rst) =>
		{
			DailyMissionTabRP.SetActive(value: false);
			if (_dailyMissionDataList.Count > 0)
			{
				_dailyMissionDataList = new List<AdvMonthCardMissionData>();
				ReqAndInitMission(MissionType.AdvMonCardDaily);
			}
		}, this);
		RpcClient.inst.On("RFH_BIG_MON_CARD_WEEK_MIS", (object rst) =>
		{
			WeeklyMissionTabRP.SetActive(value: false);
			if (_inited)
			{
				WeeklyExpSlider.value = 0f;
				WeeklyExpProgressText.text = "<color=#EA6D08>0</color>/" + int.Parse(_baseConfig.get_Item("weekly_exp_limit"));
				_isReachWeeklyExpLimit = false;
				foreach (KeyValuePair<string, AdvMonthCardMissionItemCtrl> item in _dailyMissionItemDic)
				{
					item.Value.RefreshMaxLvAndReachWeeklyExpLimitStatus(_isMaxLv, _isReachWeeklyExpLimit);
				}
				foreach (KeyValuePair<string, AdvMonthCardMissionItemCtrl> item2 in _normalMissionItemDic)
				{
					item2.Value.RefreshMaxLvAndReachWeeklyExpLimitStatus(_isMaxLv, _isReachWeeklyExpLimit);
				}
				if (!NormalMission.activeSelf)
				{
					List<object> list = new List<object>();
					foreach (int canGetAwardsNormalMissionId in _canGetAwardsNormalMissionIdList)
					{
						list.Add(canGetAwardsNormalMissionId);
					}
					NormalMissionTabRP.SetActive(!_isMaxLv && !_isReachWeeklyExpLimit && NeedShowMissionRP(MissionType.AdvMonCardNormal, list));
				}
			}
			if (_weeklyMissionDataList.Count > 0)
			{
				_weeklyMissionDataList = new List<AdvMonthCardMissionData>();
				ReqAndInitMission(MissionType.AdvMonCardWeekly);
			}
		}, this);
	}

	private void OnDisable()
	{
		RpcClient.inst.RemoveOn("RFH_BIG_MON_CARD_DAY_MIS", this);
		RpcClient.inst.RemoveOn("RFH_BIG_MON_CARD_WEEK_MIS", this);
	}

	private void SwitchToggleState(bool canBeInteractedWith)
	{
		AwardsToggle.interactable = canBeInteractedWith;
		DailyMissionToggle.interactable = canBeInteractedWith;
		WeeklyMissionToggle.interactable = canBeInteractedWith;
		NormalMissionToggle.interactable = canBeInteractedWith;
	}

	public override void Update()
	{
		base.Update();
		if (_inited)
		{
			int curKeyAwardLevel = GetCurKeyAwardLevel();
			if (_curKeyAwardLevel != curKeyAwardLevel)
			{
				RefreshKeyLvAwards(curKeyAwardLevel);
			}
		}
	}

	private int GetCurKeyAwardLevel()
	{
		int num = Mathf.CeilToInt((LvAwardsArea.sizeDelta.x / 2f + Mathf.Abs(LvAwardsItemParent.localPosition.x)) / _lvAwardItemWidth);
		int num2 = num / 10;
		int a = 10 * (num2 + 1);
		return Mathf.Min(a, _maxLevel);
	}

	private void RefreshKeyLvAwards(int level)
	{
		KeyLvAwardText.text = level.ToString("00");
		bool flag = _haveGotBaseAwardLvList.Contains(level);
		bool flag2 = _haveGotAdvAwardLvList.Contains(level);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + level);
		if (_keyBaseAwardItem == null)
		{
			_keyBaseAwardItem = CommonResItemCtrl.GetItemParent(KeyBaseAwardAnchor);
		}
		string text = readOnlyDictionary.get_Item("base_rewards");
		_keyBaseAwardItem.ShowResUI(text, useNew: false, "132", 1, (!(text.Split('-')[0] == "6")) ? "96" : "132");
		_keyBaseAwardItem.SetCanClick(flag || level > _curLevel);
		if (flag)
		{
			_keyBaseAwardItem.ShowHaveGotMask();
		}
		else
		{
			_keyBaseAwardItem.HideHaveGotMask();
		}
		string[] array = readOnlyDictionary.get_Item("advanced_rewards").Split(';');
		KeyAdvAwardResItems[1].SetActive(array.Length > 1);
		for (int i = 0; i < KeyAdvAwardAnchors.Length && i < array.Length; i++)
		{
			if (_keyAdvAwardItemList.Count < i + 1)
			{
				CommonResItemCtrl itemParent = CommonResItemCtrl.GetItemParent(KeyAdvAwardAnchors[i]);
				_keyAdvAwardItemList.Add(itemParent);
			}
			string text2 = array[i];
			_keyAdvAwardItemList.get_Item(i).ShowResUI(text2, useNew: false, "132", 1, (!(text2.Split('-')[0] == "6")) ? "96" : "132");
			_keyAdvAwardItemList.get_Item(i).SetCanClick(flag2 || level > _curLevel);
			if (_curStage > 0 && flag2)
			{
				_keyAdvAwardItemList.get_Item(i).ShowHaveGotMask();
			}
			else
			{
				_keyAdvAwardItemList.get_Item(i).HideHaveGotMask();
			}
		}
		KeyBaseAwardLockImg.SetActive(level > _curLevel);
		GameObject[] keyAdvAwardLockImgs = KeyAdvAwardLockImgs;
		foreach (GameObject gameObject in keyAdvAwardLockImgs)
		{
			gameObject.SetActive(_curStage == 0 || level > _curLevel);
		}
		KeyLvAwardBtn.onClick.RemoveAllListeners();
		if (level <= _curLevel && (!flag || !flag2))
		{
			KeyLvAwardBtn.onClick.AddListener(() =>
			{
				OnGetOneLevelAwards(level);
			});
		}
		_curKeyAwardLevel = level;
	}

	private void SetKeyLvAwardsHaveGot()
	{
		if (_curKeyAwardLevel > _curLevel)
		{
			return;
		}
		_keyBaseAwardItem.ShowHaveGotMask();
		_keyBaseAwardItem.SetCanClick(can: true);
		foreach (CommonResItemCtrl keyAdvAwardItem in _keyAdvAwardItemList)
		{
			keyAdvAwardItem.SetCanClick(can: true);
			if (_curStage > 0)
			{
				keyAdvAwardItem.ShowHaveGotMask();
			}
		}
		KeyLvAwardBtn.onClick.RemoveAllListeners();
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		ReqAndInit();
	}

	public void ReqAndInit()
	{
		_lvAwardsItemPool = new UIItemPoolComponent<AMCLvAwardsItemCtrl>();
		_lvAwardsItemPool.Init(CreateLvAwardsItem, HideLvAwardsItem);
		ScrollGridGroup.Init(ShowLvAwardsItem, HideLvAwardsItemByPool, RefreshLvAwardsItemIndex, RefreshLvAwardsItemPos);
		RpcClient.inst.RpcWait("main.logic_activity.on_getAdvancedMonthlyCardInfo", null, (object rst) =>
		{
			Dictionary<string, object> rstDic = rst as Dictionary<string, object>;
			InitAndRefreshUI(rstDic);
			_inited = true;
			OnClickAwards(isOn: true);
			if (sceneData.objParam != null)
			{
				switch ((MissionType)int.Parse(sceneData.objParam.ToString()))
				{
				case MissionType.AdvMonCardDaily:
					DailyMissionToggle.isOn = true;
					break;
				case MissionType.AdvMonCardWeekly:
					WeeklyMissionToggle.isOn = true;
					break;
				default:
					NormalMissionToggle.isOn = true;
					break;
				}
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("AdvMonthCardSceneCtrl.OnSceneForwarded error: " + err.ToString());
		});
	}

	private void InitAndRefreshUI(Dictionary<string, object> rstDic)
	{
		_activtiyId = rstDic.get_Item("id").ToString();
		_levelAwardsConfig = LogicCache.GetListByKey(_activtiyId, LogicCache.DicAdvMonthCardLevelAwardsInfoList);
		_baseConfig = LogicCache.GetDicByKey(_activtiyId, LogicCache.DicAdvMonthCardBaseConfig);
		Dictionary<string, object> dictionary = rstDic.get_Item("info") as Dictionary<string, object>;
		Dictionary<string, object> dictionary2 = dictionary.get_Item("bigCard") as Dictionary<string, object>;
		_curStage = int.Parse(dictionary.get_Item("stage").ToString());
		_curExp = int.Parse(dictionary.get_Item("exp").ToString());
		_curWeekExp = int.Parse(dictionary2.get_Item("curWeekExp").ToString());
		_curLevel = GetCurLevel(_curExp);
		_maxLevel = GetMaxLevel();
		TitleImg.transform.localPosition = LogicUtils.StringToVector2(_baseConfig.get_Item("adv_main_scene_title_pos"), ",");
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/AdvMonthCard/" + _baseConfig.get_Item("title_texture"), (Texture tex) =>
		{
			TitleImg.SetNativeSize();
			TitleImg.transform.localScale = LogicUtils.StringToVector2(_baseConfig.get_Item("adv_main_scene_title_scale"), ",");
		});
		RoleImg.transform.localPosition = LogicUtils.StringToVector2(_baseConfig.get_Item("adv_main_scene_painting_pos"), ",");
		WMResourcesHelper.LoadTextureToRawImage(RoleImg, "Textures/AdvMonthCard/" + _baseConfig.get_Item("adv_main_scene_painting_texture"), (Texture tex) =>
		{
			RoleImg.SetNativeSize();
		});
		RoleNameText.text = _baseConfig.get_Item("role_name");
		WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/AdvMonthCard/" + _baseConfig.get_Item("adv_main_scene_bg_texture"));
		_maxLevelNeedExp = GetMaxLevelNeedExp();
		RefreshLevelInfo(_curExp, _curWeekExp);
		BuyStageBtn.SetActive(_curStage < 2);
		BuyStageBtnText.text = ((_curStage != 0) ? HotBehaviour.LANG("1529") : HotBehaviour.LANG("1515"));
		LeftMask.SetActive(_curStage == 0);
		RightMask.SetActive(_curStage == 0);
		if (_countDownCoroutine != null)
		{
			StopCoroutine(_countDownCoroutine);
		}
		_countDownCoroutine = StartCoroutine(CountDown(long.Parse(rstDic.get_Item("closeTime").ToString())));
		List<object> list = dictionary2.get_Item("recvdBaseAwardsLv") as List<object>;
		_haveGotBaseAwardLvList = new List<int>();
		foreach (object item in list)
		{
			_haveGotBaseAwardLvList.Add(int.Parse(item.ToString()));
		}
		List<object> list2 = dictionary2.get_Item("recvdAdvAwardsLv") as List<object>;
		_haveGotAdvAwardLvList = new List<int>();
		foreach (object item2 in list2)
		{
			_haveGotAdvAwardLvList.Add(int.Parse(item2.ToString()));
		}
		if (_itemCtrlDic.Count != 0)
		{
			foreach (KeyValuePair<int, AMCLvAwardsItemCtrl> item3 in _itemCtrlDic)
			{
				int num = item3.Key + 1;
				item3.Value.RefreshStage(_curStage, _curLevel, _haveGotBaseAwardLvList.Contains(num), _haveGotAdvAwardLvList.Contains(num));
				if (num == _curLevel)
				{
					CurLevelBg.localPosition = item3.Value.transform.localPosition;
					CurLevelBg.gameObject.SetActive(value: true);
				}
			}
			if (LevelAwardsPanel.activeSelf)
			{
				ScrollGridGroup.RefreshShow(_maxLevel, onlyReposition: false, Mathf.Max(_curLevel - 1, 0));
			}
			else
			{
				_clickAwardsParentNeedSetPos = true;
			}
		}
		else
		{
			ScrollGridGroup.RefreshShow(_maxLevel, onlyReposition: false, Mathf.Max(_curLevel - 1, 0));
		}
		GetAwardsBtnRP.gameObject.SetActive(HaveLvAwardsCanGet());
		Dictionary<string, object> dictionary3 = rstDic.get_Item("canGetAwardsAMCMissionIds") as Dictionary<string, object>;
		List<object> list3 = dictionary3.get_Item("daily") as List<object>;
		_canGetAwardsDaliyMissionIdList.Clear();
		foreach (object item4 in list3)
		{
			_canGetAwardsDaliyMissionIdList.Add(int.Parse(item4.ToString()));
		}
		DailyMissionTabRP.SetActive(!_isMaxLv && !_isReachWeeklyExpLimit && NeedShowMissionRP(MissionType.AdvMonCardDaily, list3));
		List<object> list4 = dictionary3.get_Item("weekly") as List<object>;
		_canGetAwardsWeeklyMissionIdList.Clear();
		foreach (object item5 in list4)
		{
			_canGetAwardsWeeklyMissionIdList.Add(int.Parse(item5.ToString()));
		}
		WeeklyMissionTabRP.SetActive(!_isMaxLv && !_isReachWeeklyExpLimit && NeedShowMissionRP(MissionType.AdvMonCardWeekly, list4));
		List<object> list5 = dictionary3.get_Item("normal") as List<object>;
		_canGetAwardsNormalMissionIdList.Clear();
		foreach (object item6 in list5)
		{
			_canGetAwardsNormalMissionIdList.Add(int.Parse(item6.ToString()));
		}
		NormalMissionTabRP.SetActive(!_isMaxLv && !_isReachWeeklyExpLimit && NeedShowMissionRP(MissionType.AdvMonCardNormal, list5));
		GetAllMissionAwardsBtn.SetActive(list3.Count > 0 || list4.Count > 0 || _canGetAwardsNormalMissionIdList.Count > 0);
		AwardsToggle.onValueChanged.AddListener(OnClickAwards);
		DailyMissionToggle.onValueChanged.AddListener(OnClickDailyMission);
		WeeklyMissionToggle.onValueChanged.AddListener(OnClickWeeklyMission);
		NormalMissionToggle.onValueChanged.AddListener(OnClickNormalMission);
		SwitchToggleState(canBeInteractedWith: true);
	}

	private void RefreshLevelInfo(int curExp, int curWeekExp)
	{
		LevelText.text = _curLevel.ToString("00");
		int num = int.Parse(_baseConfig.get_Item("weekly_exp_limit"));
		WeeklyExpSlider.maxValue = num;
		WeeklyExpSlider.value = curWeekExp;
		WeeklyExpProgressText.text = "<color=#EA6D08>" + curWeekExp + "</color>/" + num;
		_isReachWeeklyExpLimit = curWeekExp >= num;
		_isMaxLv = curExp >= _maxLevelNeedExp;
		int num2 = ((_curLevel != 0 && !_isMaxLv) ? int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + _curLevel).get_Item("need_exp")) : 0);
		int num3 = ((!_isMaxLv) ? int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + (_curLevel + 1)).get_Item("need_exp")) : 0);
		int num4 = (_isMaxLv ? 1 : (curExp - num2));
		int num5 = (_isMaxLv ? 1 : (num3 - num2));
		ExpSlider.maxValue = num5;
		ExpSlider.value = num4;
		ExpProgressText.text = ((!_isMaxLv) ? (num4 + "/" + num5) : string.Format("<color=#ffffff>{0}</color>", HotBehaviour.LANG("624")));
		RefreshBuyLevelBtn();
	}

	private int GetCurLevel(int exp)
	{
		int num = 0;
		for (int i = 0; i < _levelAwardsConfig.Count; i++)
		{
			int num2 = int.Parse(_levelAwardsConfig.get_Item(i).get_Item("level"));
			int num3 = int.Parse(_levelAwardsConfig.get_Item(i).get_Item("need_exp"));
			if (exp >= num3 && num < num2)
			{
				num = num2;
			}
		}
		return num;
	}

	private int GetMaxLevelNeedExp()
	{
		int num = 0;
		for (int i = 0; i < _levelAwardsConfig.Count; i++)
		{
			int num2 = int.Parse(_levelAwardsConfig.get_Item(i).get_Item("level"));
			if (num < num2)
			{
				num = num2;
			}
		}
		return int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + num).get_Item("need_exp"));
	}

	private int GetMaxLevel()
	{
		int num = 0;
		for (int i = 0; i < _levelAwardsConfig.Count; i++)
		{
			int num2 = int.Parse(_levelAwardsConfig.get_Item(i).get_Item("level"));
			if (num < num2)
			{
				num = num2;
			}
		}
		return num;
	}

	private IEnumerator CountDown(long endTime)
	{
		for (int lastTime = (int)(endTime - RpcClient.inst.ServerTime); lastTime > 0; lastTime--)
		{
			ShowCdText(lastTime);
			yield return new WaitForSecondsRealtime(1f);
		}
		StopCoroutine(_countDownCoroutine);
		OnClickReturnMainscene();
	}

	private void ShowCdText(int lastTime)
	{
		int num = lastTime / 86400;
		int num2 = (lastTime - num * 86400) / 3600;
		CDText.text = string.Format(HotBehaviour.LANG("1527"), num, num2);
	}

	private AMCLvAwardsItemCtrl CreateLvAwardsItem()
	{
		return AMCLvAwardsItemCtrl.GetItem(LvAwardsItemParent, LvAwardsItemLvLineParent);
	}

	private void HideLvAwardsItem(AMCLvAwardsItemCtrl item)
	{
		item.transform.SetParent(LvAwardsItemHideParent);
	}

	private void ShowLvAwardsItem(int index, Vector2 pos, ScrollRect scroll)
	{
		if (!_itemCtrlDic.ContainsKey(index))
		{
			int num = index + 1;
			AMCLvAwardsItemCtrl aMCLvAwardsItemCtrl = _lvAwardsItemPool.GetObject();
			aMCLvAwardsItemCtrl.gameObject.SetActive(value: true);
			aMCLvAwardsItemCtrl.transform.SetParent(LvAwardsItemParent);
			aMCLvAwardsItemCtrl.InitAndRefresh(_activtiyId, _curStage, num, _curLevel, _maxLevel, _haveGotBaseAwardLvList.Contains(num), _haveGotAdvAwardLvList.Contains(num), OnGetOneLevelAwards);
			aMCLvAwardsItemCtrl.SetLocalPos(pos);
			_itemCtrlDic.Add(index, aMCLvAwardsItemCtrl);
			if (_lvAwardItemWidth == 0f)
			{
				_lvAwardItemWidth = aMCLvAwardsItemCtrl.GetComponent<RectTransform>().sizeDelta.x + ScrollGridGroup.Spacing.x;
			}
			if (num == _curLevel)
			{
				CurLevelBg.localPosition = pos;
				CurLevelBg.gameObject.SetActive(value: true);
			}
		}
	}

	private void HideLvAwardsItemByPool(int index)
	{
		if (_itemCtrlDic.ContainsKey(index))
		{
			AMCLvAwardsItemCtrl t = _itemCtrlDic.get_Item(index);
			_lvAwardsItemPool.HideObject(t);
			_itemCtrlDic.Remove(index);
		}
	}

	private void RefreshLvAwardsItemIndex(int index, int newIndex, Vector2 pos)
	{
		if (_itemCtrlDic.ContainsKey(index))
		{
			int num = index + 1;
			AMCLvAwardsItemCtrl aMCLvAwardsItemCtrl = _itemCtrlDic.get_Item(index);
			aMCLvAwardsItemCtrl.InitAndRefresh(_activtiyId, _curStage, num, _curLevel, _maxLevel, _haveGotBaseAwardLvList.Contains(num), _haveGotAdvAwardLvList.Contains(num), OnGetOneLevelAwards);
			aMCLvAwardsItemCtrl.SetLocalPos(pos);
			if (num == _curLevel)
			{
				CurLevelBg.localPosition = pos;
				CurLevelBg.gameObject.SetActive(value: true);
			}
			_itemCtrlDic.Remove(index);
			_itemCtrlDic.Add(newIndex, aMCLvAwardsItemCtrl);
		}
	}

	private void RefreshLvAwardsItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		if (_itemCtrlDic.ContainsKey(index))
		{
			AMCLvAwardsItemCtrl aMCLvAwardsItemCtrl = _itemCtrlDic.get_Item(index);
			aMCLvAwardsItemCtrl.transform.localPosition = pos;
			if (index + 1 == _curLevel)
			{
				CurLevelBg.localPosition = pos;
				CurLevelBg.gameObject.SetActive(value: true);
			}
		}
	}

	private bool HaveLvAwardsCanGet()
	{
		for (int i = 1; i <= _curLevel; i++)
		{
			if (!_haveGotBaseAwardLvList.Contains(i))
			{
				return true;
			}
			if (!_haveGotAdvAwardLvList.Contains(i) && _curStage > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void OnClickAwards(bool isOn)
	{
		AwardsToggle.transform.GetChild(0).gameObject.SetActive(!isOn);
		AwardsToggle.transform.GetChild(1).gameObject.SetActive(isOn);
		AwardsToggle.transform.GetChild(2).GetComponent<Text>().color = ((!isOn) ? _unselectedColor : _selectedColor);
		if (isOn && !LevelAwardsPanel.activeSelf)
		{
			sceneData.objParam = null;
			LevelAwardsPanel.SetActive(value: true);
			MissionsPanel.SetActive(value: false);
			if (_clickAwardsParentNeedSetPos)
			{
				ScrollGridGroup.RefreshShow(_maxLevel, onlyReposition: false, Mathf.Max(_curLevel - 1, 0));
				_clickAwardsParentNeedSetPos = false;
			}
		}
		else if (!isOn && LevelAwardsPanel.activeSelf)
		{
			LevelAwardsPanel.SetActive(value: false);
			MissionsPanel.SetActive(value: true);
		}
	}

	private void OnClickDailyMission(bool isOn)
	{
		DailyMissionToggle.transform.GetChild(0).gameObject.SetActive(!isOn);
		DailyMissionToggle.transform.GetChild(1).gameObject.SetActive(isOn);
		DailyMissionToggle.transform.GetChild(2).GetComponent<Text>().color = ((!isOn) ? _unselectedColor : _selectedColor);
		if (isOn && !DailyMission.activeSelf)
		{
			MissionType missionType = MissionType.AdvMonCardDaily;
			sceneData.objParam = (int)missionType;
			DailyMission.SetActive(value: true);
			if (_dailyMissionDataList.Count == 0)
			{
				ReqAndInitMission(missionType, DailyMissionTabRP.activeSelf, needOprSwitchToggle: true);
				if (DailyMissionTabRP.activeSelf)
				{
					DailyMissionTabRP.SetActive(value: false);
				}
			}
		}
		else if (!isOn && DailyMission.activeSelf)
		{
			DailyMission.SetActive(value: false);
		}
	}

	private void OnClickWeeklyMission(bool isOn)
	{
		WeeklyMissionToggle.transform.GetChild(0).gameObject.SetActive(!isOn);
		WeeklyMissionToggle.transform.GetChild(1).gameObject.SetActive(isOn);
		WeeklyMissionToggle.transform.GetChild(2).GetComponent<Text>().color = ((!isOn) ? _unselectedColor : _selectedColor);
		if (isOn && !WeeklyMission.activeSelf)
		{
			MissionType missionType = MissionType.AdvMonCardWeekly;
			sceneData.objParam = (int)missionType;
			WeeklyMission.SetActive(value: true);
			if (_weeklyMissionDataList.Count == 0)
			{
				ReqAndInitMission(missionType, WeeklyMissionTabRP.activeSelf, needOprSwitchToggle: true);
				if (WeeklyMissionTabRP.activeSelf)
				{
					WeeklyMissionTabRP.SetActive(value: false);
				}
			}
		}
		else if (!isOn && WeeklyMission.activeSelf)
		{
			WeeklyMission.SetActive(value: false);
		}
	}

	private void OnClickNormalMission(bool isOn)
	{
		NormalMissionToggle.transform.GetChild(0).gameObject.SetActive(!isOn);
		NormalMissionToggle.transform.GetChild(1).gameObject.SetActive(isOn);
		NormalMissionToggle.transform.GetChild(2).GetComponent<Text>().color = ((!isOn) ? _unselectedColor : _selectedColor);
		if (isOn && !NormalMission.activeSelf)
		{
			MissionType missionType = MissionType.AdvMonCardNormal;
			sceneData.objParam = (int)missionType;
			NormalMission.SetActive(value: true);
			if (_normalMissionDataList.Count == 0)
			{
				ReqAndInitMission(missionType, NormalMissionTabRP.activeSelf, needOprSwitchToggle: true);
				if (NormalMissionTabRP.activeSelf)
				{
					NormalMissionTabRP.SetActive(value: false);
				}
			}
		}
		else if (!isOn && NormalMission.activeSelf)
		{
			NormalMission.SetActive(value: false);
		}
	}

	private void ReqAndInitMission(MissionType type, bool needRefreshRPCookie = false, bool needOprSwitchToggle = false)
	{
		if (needOprSwitchToggle)
		{
			SwitchToggleState(canBeInteractedWith: false);
		}
		List<string> netCanGetAwardIdList = new List<string>();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("type", (object)(int)type);
		RpcClient.inst.RpcWait("main.logic_activity.on_getAdvMonthCardMissionInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("progressInfo") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item in dictionary3)
			{
				Dictionary<string, object> dictionary4 = item.Value as Dictionary<string, object>;
				AdvMonthCardMissionData advMonthCardMissionData = new AdvMonthCardMissionData
				{
					Id = item.Key,
					Type = type
				};
				IReadOnlyDictionary<string, string> readOnlyDictionary;
				if (type != MissionType.AdvMonCardDaily)
				{
					if (type == MissionType.AdvMonCardWeekly)
					{
						if (!LogicCache.DicAdvMonthCardWeeklyMissionInfo.ContainsKey(_activtiyId + "_" + advMonthCardMissionData.Id) || (_needHideActivityId == _activtiyId && _hideWeeklyMission.Contains(advMonthCardMissionData.Id)))
						{
							continue;
						}
						readOnlyDictionary = LogicCache.DicAdvMonthCardWeeklyMissionInfo.get_Item(_activtiyId + "_" + advMonthCardMissionData.Id);
						advMonthCardMissionData.EndTime = long.Parse(dictionary2.get_Item("endTime").ToString());
					}
					else
					{
						if (!LogicCache.DicAdvMonthCardNormalMissionInfo.ContainsKey(_activtiyId + "_" + advMonthCardMissionData.Id) || (_needHideActivityId == _activtiyId && _hideNormalMission.Contains(advMonthCardMissionData.Id)))
						{
							continue;
						}
						readOnlyDictionary = LogicCache.DicAdvMonthCardNormalMissionInfo.get_Item(_activtiyId + "_" + advMonthCardMissionData.Id);
						Dictionary<string, object> dictionary5 = dictionary2.get_Item("endTimeInfo") as Dictionary<string, object>;
						advMonthCardMissionData.EndTime = long.Parse(dictionary5.get_Item(advMonthCardMissionData.Id).ToString());
					}
				}
				else
				{
					if (!LogicCache.DicAdvMonthCardDailyMissionInfo.ContainsKey(_activtiyId + "_" + advMonthCardMissionData.Id))
					{
						continue;
					}
					readOnlyDictionary = LogicCache.DicAdvMonthCardDailyMissionInfo.get_Item(_activtiyId + "_" + advMonthCardMissionData.Id);
					advMonthCardMissionData.EndTime = long.Parse(dictionary2.get_Item("endTime").ToString());
				}
				advMonthCardMissionData.Name = readOnlyDictionary.get_Item("name");
				advMonthCardMissionData.Desc = readOnlyDictionary.get_Item("desc");
				advMonthCardMissionData.ConditionType = (MissionConditionType)int.Parse(readOnlyDictionary.get_Item("condition_type"));
				advMonthCardMissionData.Complete = bool.Parse(dictionary4.get_Item("complete").ToString());
				advMonthCardMissionData.Param = readOnlyDictionary.get_Item("param");
				advMonthCardMissionData.Progress = new List<int>();
				List<object> list = dictionary4.get_Item("progress") as List<object>;
				for (int i = 0; i < list.Count; i++)
				{
					advMonthCardMissionData.Progress.Add(int.Parse(list.get_Item(i).ToString()));
				}
				advMonthCardMissionData.GetTime = long.Parse(dictionary4.get_Item("getTime").ToString());
				advMonthCardMissionData.GotoType = (GotoType)int.Parse(readOnlyDictionary.get_Item("goto_type"));
				advMonthCardMissionData.GotoParam = readOnlyDictionary.get_Item("goto_param");
				advMonthCardMissionData.HaveGot = bool.Parse(dictionary4.get_Item("haveGet").ToString());
				advMonthCardMissionData.AddExp = int.Parse(readOnlyDictionary.get_Item("award"));
				if (type != MissionType.AdvMonCardDaily)
				{
					if (type == MissionType.AdvMonCardWeekly)
					{
						_weeklyMissionDataList.Add(advMonthCardMissionData);
					}
					else
					{
						_normalMissionDataList.Add(advMonthCardMissionData);
					}
				}
				else
				{
					_dailyMissionDataList.Add(advMonthCardMissionData);
				}
				if (needRefreshRPCookie && advMonthCardMissionData.Complete && !advMonthCardMissionData.HaveGot)
				{
					netCanGetAwardIdList.Add(advMonthCardMissionData.Id);
				}
			}
			if (type != MissionType.AdvMonCardDaily)
			{
				if (type == MissionType.AdvMonCardWeekly)
				{
					_weeklyMissionDataList = ReSort(_weeklyMissionDataList);
					foreach (KeyValuePair<string, AdvMonthCardMissionItemCtrl> item2 in _weeklyMissionItemDic)
					{
						_weeklyMissionItemPool.HideObject(item2.Value);
					}
					_weeklyMissionItemDic.Clear();
					foreach (AdvMonthCardMissionData weeklyMissionData in _weeklyMissionDataList)
					{
						AdvMonthCardMissionItemCtrl advMonthCardMissionItemCtrl = _weeklyMissionItemPool.GetObject();
						advMonthCardMissionItemCtrl.gameObject.SetActive(value: true);
						advMonthCardMissionItemCtrl.transform.SetAsLastSibling();
						advMonthCardMissionItemCtrl.InitAndRefresh(weeklyMissionData, OnAddExpAndReSortMissions, _isMaxLv, _isReachWeeklyExpLimit);
						_weeklyMissionItemDic.Add(weeklyMissionData.Id, advMonthCardMissionItemCtrl);
					}
					foreach (KeyValuePair<string, AdvMonthCardMissionItemCtrl> item3 in _weeklyMissionItemDic)
					{
						item3.Value.StartCountDown();
					}
				}
				else
				{
					_normalMissionDataList = ReSort(_normalMissionDataList);
					foreach (KeyValuePair<string, AdvMonthCardMissionItemCtrl> item4 in _normalMissionItemDic)
					{
						_normalMissionItemPool.HideObject(item4.Value);
					}
					_normalMissionItemDic.Clear();
					foreach (AdvMonthCardMissionData normalMissionData in _normalMissionDataList)
					{
						AdvMonthCardMissionItemCtrl advMonthCardMissionItemCtrl2 = _normalMissionItemPool.GetObject();
						advMonthCardMissionItemCtrl2.gameObject.SetActive(value: true);
						advMonthCardMissionItemCtrl2.transform.SetAsLastSibling();
						advMonthCardMissionItemCtrl2.InitAndRefresh(normalMissionData, OnAddExpAndReSortMissions, _isMaxLv, _isReachWeeklyExpLimit);
						_normalMissionItemDic.Add(normalMissionData.Id, advMonthCardMissionItemCtrl2);
					}
					foreach (KeyValuePair<string, AdvMonthCardMissionItemCtrl> item5 in _normalMissionItemDic)
					{
						item5.Value.StartCountDown();
					}
				}
			}
			else
			{
				_dailyMissionDataList = ReSort(_dailyMissionDataList);
				foreach (KeyValuePair<string, AdvMonthCardMissionItemCtrl> item6 in _dailyMissionItemDic)
				{
					_dailyMissionItemPool.HideObject(item6.Value);
				}
				_dailyMissionItemDic.Clear();
				foreach (AdvMonthCardMissionData dailyMissionData in _dailyMissionDataList)
				{
					AdvMonthCardMissionItemCtrl advMonthCardMissionItemCtrl3 = _dailyMissionItemPool.GetObject();
					advMonthCardMissionItemCtrl3.gameObject.SetActive(value: true);
					advMonthCardMissionItemCtrl3.transform.SetAsLastSibling();
					advMonthCardMissionItemCtrl3.InitAndRefresh(dailyMissionData, OnAddExpAndReSortMissions, _isMaxLv, _isReachWeeklyExpLimit);
					_dailyMissionItemDic.Add(dailyMissionData.Id, advMonthCardMissionItemCtrl3);
				}
				foreach (KeyValuePair<string, AdvMonthCardMissionItemCtrl> item7 in _dailyMissionItemDic)
				{
					item7.Value.StartCountDown();
				}
			}
			if (needRefreshRPCookie)
			{
				RefreshShowMissionRPCookie(type, netCanGetAwardIdList);
			}
			if (needOprSwitchToggle)
			{
				SwitchToggleState(canBeInteractedWith: true);
			}
		}, (string err) =>
		{
			if (needOprSwitchToggle)
			{
				SwitchToggleState(canBeInteractedWith: true);
			}
			AlertManager.ShowMini(err);
			Debug.LogError("AdvMonthCardSceneCtrl.ReqAndInitMission error: " + err.ToString());
		});
	}

	private void OnAddExpAndReSortMissions(List<object> listObj)
	{
		int num = (int)listObj.get_Item(0);
		if (num > 0)
		{
			CommonResSceneCtrl.inst.ShowItems("11-11001-" + num, null, isDrawCard: false);
			_curExp += num;
			_curWeekExp += num;
			int curLevel = GetCurLevel(_curExp);
			if (curLevel > _curLevel)
			{
				for (int i = 0; i < _maxLevel; i++)
				{
					if (_itemCtrlDic.ContainsKey(i))
					{
						AMCLvAwardsItemCtrl aMCLvAwardsItemCtrl = _itemCtrlDic.get_Item(i);
						int num2 = i + 1;
						aMCLvAwardsItemCtrl.RefreshCurLevel(curLevel, _haveGotBaseAwardLvList.Contains(num2), _haveGotAdvAwardLvList.Contains(num2));
						if (num2 == curLevel)
						{
							CurLevelBg.localPosition = aMCLvAwardsItemCtrl.transform.localPosition;
							CurLevelBg.gameObject.SetActive(value: true);
						}
					}
				}
				_curLevel = curLevel;
				RefreshKeyLvAwards(_curKeyAwardLevel);
				GetAwardsBtnRP.gameObject.SetActive(value: true);
			}
			RefreshLevelInfo(_curExp, _curWeekExp);
			if (_isMaxLv || _isReachWeeklyExpLimit)
			{
				DailyMissionTabRP.SetActive(value: false);
				WeeklyMissionTabRP.SetActive(value: false);
				NormalMissionTabRP.SetActive(value: false);
			}
		}
		int num3 = (int)listObj.get_Item(1);
		if (num3 == -1)
		{
			bool flag = false;
			if (_dailyMissionDataList.Count > 0)
			{
				foreach (AdvMonthCardMissionData dailyMissionData in _dailyMissionDataList)
				{
					if (dailyMissionData.Complete && !dailyMissionData.HaveGot)
					{
						dailyMissionData.HaveGot = true;
						flag = true;
						_dailyMissionItemDic.get_Item(dailyMissionData.Id).RefreshBtnUIHasGet();
					}
				}
				if (flag)
				{
					_dailyMissionDataList = ReSort(_dailyMissionDataList);
					for (int j = 0; j < _dailyMissionDataList.Count; j++)
					{
						AdvMonthCardMissionItemCtrl advMonthCardMissionItemCtrl = _dailyMissionItemDic.get_Item(_dailyMissionDataList.get_Item(j).Id);
						advMonthCardMissionItemCtrl.transform.SetSiblingIndex(j);
						if (num > 0)
						{
							advMonthCardMissionItemCtrl.RefreshMaxLvAndReachWeeklyExpLimitStatus(_isMaxLv, _isReachWeeklyExpLimit);
						}
					}
				}
			}
			if (_weeklyMissionDataList.Count > 0)
			{
				flag = false;
				foreach (AdvMonthCardMissionData weeklyMissionData in _weeklyMissionDataList)
				{
					if (weeklyMissionData.Complete && !weeklyMissionData.HaveGot)
					{
						weeklyMissionData.HaveGot = true;
						flag = true;
						_weeklyMissionItemDic.get_Item(weeklyMissionData.Id).RefreshBtnUIHasGet();
					}
				}
				if (flag)
				{
					_weeklyMissionDataList = ReSort(_weeklyMissionDataList);
					for (int k = 0; k < _weeklyMissionDataList.Count; k++)
					{
						AdvMonthCardMissionItemCtrl advMonthCardMissionItemCtrl2 = _weeklyMissionItemDic.get_Item(_weeklyMissionDataList.get_Item(k).Id);
						advMonthCardMissionItemCtrl2.transform.SetSiblingIndex(k);
						if (num > 0)
						{
							advMonthCardMissionItemCtrl2.RefreshMaxLvAndReachWeeklyExpLimitStatus(_isMaxLv, _isReachWeeklyExpLimit);
						}
					}
				}
			}
			if (_normalMissionDataList.Count > 0)
			{
				flag = false;
				foreach (AdvMonthCardMissionData normalMissionData in _normalMissionDataList)
				{
					if (normalMissionData.Complete && !normalMissionData.HaveGot)
					{
						normalMissionData.HaveGot = true;
						flag = true;
						_normalMissionItemDic.get_Item(normalMissionData.Id).RefreshBtnUIHasGet();
					}
				}
				if (flag)
				{
					_normalMissionDataList = ReSort(_normalMissionDataList);
					for (int l = 0; l < _normalMissionDataList.Count; l++)
					{
						AdvMonthCardMissionItemCtrl advMonthCardMissionItemCtrl3 = _normalMissionItemDic.get_Item(_normalMissionDataList.get_Item(l).Id);
						advMonthCardMissionItemCtrl3.transform.SetSiblingIndex(l);
						if (num > 0)
						{
							advMonthCardMissionItemCtrl3.RefreshMaxLvAndReachWeeklyExpLimitStatus(_isMaxLv, _isReachWeeklyExpLimit);
						}
					}
				}
			}
			_canGetAwardsDaliyMissionIdList.Clear();
			_canGetAwardsWeeklyMissionIdList.Clear();
			_canGetAwardsNormalMissionIdList.Clear();
			DailyMissionTabRP.SetActive(value: false);
			WeeklyMissionTabRP.SetActive(value: false);
			NormalMissionTabRP.SetActive(value: false);
			GetAllMissionAwardsBtn.SetActive(value: false);
			return;
		}
		MissionType missionType = (MissionType)num3;
		switch (missionType)
		{
		case MissionType.AdvMonCardDaily:
		{
			if (_dailyMissionDataList.Count <= 0)
			{
				break;
			}
			_dailyMissionDataList = ReSort(_dailyMissionDataList);
			for (int num4 = 0; num4 < _dailyMissionDataList.Count; num4++)
			{
				AdvMonthCardMissionItemCtrl advMonthCardMissionItemCtrl6 = _dailyMissionItemDic.get_Item(_dailyMissionDataList.get_Item(num4).Id);
				advMonthCardMissionItemCtrl6.transform.SetSiblingIndex(num4);
				if (num > 0)
				{
					advMonthCardMissionItemCtrl6.RefreshMaxLvAndReachWeeklyExpLimitStatus(_isMaxLv, _isReachWeeklyExpLimit);
				}
			}
			break;
		}
		case MissionType.AdvMonCardWeekly:
		{
			if (_weeklyMissionDataList.Count <= 0)
			{
				break;
			}
			_weeklyMissionDataList = ReSort(_weeklyMissionDataList);
			for (int n = 0; n < _weeklyMissionDataList.Count; n++)
			{
				AdvMonthCardMissionItemCtrl advMonthCardMissionItemCtrl5 = _weeklyMissionItemDic.get_Item(_weeklyMissionDataList.get_Item(n).Id);
				advMonthCardMissionItemCtrl5.transform.SetSiblingIndex(n);
				if (num > 0)
				{
					advMonthCardMissionItemCtrl5.RefreshMaxLvAndReachWeeklyExpLimitStatus(_isMaxLv, _isReachWeeklyExpLimit);
				}
			}
			break;
		}
		default:
		{
			if (_normalMissionDataList.Count <= 0)
			{
				break;
			}
			_normalMissionDataList = ReSort(_normalMissionDataList);
			for (int m = 0; m < _normalMissionDataList.Count; m++)
			{
				AdvMonthCardMissionItemCtrl advMonthCardMissionItemCtrl4 = _normalMissionItemDic.get_Item(_normalMissionDataList.get_Item(m).Id);
				advMonthCardMissionItemCtrl4.transform.SetSiblingIndex(m);
				if (num > 0)
				{
					advMonthCardMissionItemCtrl4.RefreshMaxLvAndReachWeeklyExpLimitStatus(_isMaxLv, _isReachWeeklyExpLimit);
				}
			}
			break;
		}
		}
		if (listObj.Count <= 2)
		{
			return;
		}
		bool flag2 = (bool)listObj.get_Item(2);
		int item = int.Parse(listObj.get_Item(3).ToString());
		switch (missionType)
		{
		case MissionType.AdvMonCardDaily:
			if (flag2 && _canGetAwardsDaliyMissionIdList.Contains(item))
			{
				_canGetAwardsDaliyMissionIdList.Remove(item);
			}
			else if (!flag2 && !_canGetAwardsDaliyMissionIdList.Contains(item))
			{
				_canGetAwardsDaliyMissionIdList.Add(item);
			}
			break;
		case MissionType.AdvMonCardWeekly:
			if (flag2 && _canGetAwardsWeeklyMissionIdList.Contains(item))
			{
				_canGetAwardsWeeklyMissionIdList.Remove(item);
			}
			else if (!flag2 && !_canGetAwardsWeeklyMissionIdList.Contains(item))
			{
				_canGetAwardsWeeklyMissionIdList.Add(item);
			}
			break;
		default:
			if (flag2 && _canGetAwardsNormalMissionIdList.Contains(item))
			{
				_canGetAwardsNormalMissionIdList.Remove(item);
			}
			else if (!flag2 && !_canGetAwardsNormalMissionIdList.Contains(item))
			{
				_canGetAwardsNormalMissionIdList.Add(item);
			}
			break;
		}
		GetAllMissionAwardsBtn.SetActive(_canGetAwardsDaliyMissionIdList.Count > 0 || _canGetAwardsWeeklyMissionIdList.Count > 0 || _canGetAwardsNormalMissionIdList.Count > 0);
	}

	private List<AdvMonthCardMissionData> ReSort(List<AdvMonthCardMissionData> originList)
	{
		List<AdvMonthCardMissionData> list = new List<AdvMonthCardMissionData>();
		List<AdvMonthCardMissionData> list2 = new List<AdvMonthCardMissionData>();
		List<AdvMonthCardMissionData> list3 = new List<AdvMonthCardMissionData>();
		List<AdvMonthCardMissionData> list4 = new List<AdvMonthCardMissionData>();
		List<AdvMonthCardMissionData> list5 = new List<AdvMonthCardMissionData>();
		long serverTime = RpcClient.inst.ServerTime;
		foreach (AdvMonthCardMissionData origin in originList)
		{
			if (origin.Complete && !origin.HaveGot)
			{
				list2.Add(origin);
			}
			else if (!origin.Complete && origin.EndTime >= serverTime)
			{
				list3.Add(origin);
			}
			else if (origin.HaveGot)
			{
				list4.Add(origin);
			}
			else
			{
				list5.Add(origin);
			}
		}
		list2.Sort(Sort);
		list3.Sort(Sort);
		list4.Sort(Sort);
		list5.Sort(Sort);
		list.AddRange(list2);
		list.AddRange(list3);
		list.AddRange(list4);
		list.AddRange(list5);
		return list;
	}

	private int Sort(AdvMonthCardMissionData a, AdvMonthCardMissionData b)
	{
		if (int.Parse(a.Id) < int.Parse(b.Id))
		{
			return -1;
		}
		return 1;
	}

	private void OnClickGetAllAwards()
	{
		if (_inited && HaveLvAwardsCanGet())
		{
			ReqGetAllAwards();
		}
	}

	private void ReqGetAllAwards()
	{
		RpcClient.inst.RpcWait("main.logic_activity.on_getAllAdvMonthCardLvAwards", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			CommonResSceneCtrl.inst.ShowItems(dictionary.get_Item("awardsInfo").ToString(), (bool isDrawAgain) =>
			{
				for (int i = 0; i < _curLevel; i++)
				{
					int item = i + 1;
					if (!_haveGotBaseAwardLvList.Contains(item))
					{
						_haveGotBaseAwardLvList.Add(item);
					}
					if (!_haveGotAdvAwardLvList.Contains(item) && _curStage != 0)
					{
						_haveGotAdvAwardLvList.Add(item);
					}
					if (_itemCtrlDic.ContainsKey(i))
					{
						_itemCtrlDic.get_Item(i).SetHaveGot(_haveGotBaseAwardLvList.Contains(item), _haveGotAdvAwardLvList.Contains(item));
					}
				}
				SetKeyLvAwardsHaveGot();
				GetAwardsBtnRP.gameObject.SetActive(value: false);
			}, isDrawCard: false);
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("AdvMonthCardSceneCtrl.OnClickGetAllAwards error: " + err.ToString());
		});
	}

	private void OnClickGetAllMissionAwards()
	{
		if (_isReachWeeklyExpLimit)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1704"));
			return;
		}
		RpcClient.inst.RpcWait("main.logic_mission.on_getAllAdvMonthlyCardAwards", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			int num = int.Parse(dictionary.get_Item("realAddExp").ToString());
			OnAddExpAndReSortMissions(new List<object> { num, -1 });
		}, (string err) =>
		{
			Debug.LogError("AdvMonthCardSceneCtrl.OnClickGetAllMissionAwards error: " + err);
			AlertManager.ShowMini(err);
		});
	}

	private void OnClickBuyLevel()
	{
		if (_inited)
		{
			AdvMonthBuyLevelDialogCtrl.GetDialog().Show(_activtiyId, _curLevel, _curExp, _levelAwardsConfig, _maxLevelNeedExp, _haveGotBaseAwardLvList, _haveGotAdvAwardLvList, ReqAndRefresh, _curStage);
		}
	}

	private void OnClickBuyStage()
	{
		if (_inited)
		{
			AdvMonthCardStageBuyDialogCtrl.GetDialog().Init(_activtiyId, _curStage);
		}
	}

	private void OnClickBuyMaxLevel()
	{
		AlertManager.ShowMini(WMClientLanguage.GetString(HotBehaviour.LANG("1539")));
	}

	private void OnGetOneLevelAwards(int level)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("level", (object)level);
		RpcClient.inst.RpcWait("main.logic_activity.on_getSpecLvAdvMonthCardAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			CommonResSceneCtrl.inst.ShowItems(dictionary2.get_Item("awardsInfo").ToString(), (bool isDrawAgain) =>
			{
				if (!_haveGotBaseAwardLvList.Contains(level))
				{
					_haveGotBaseAwardLvList.Add(level);
				}
				if (_curStage != 0 && !_haveGotAdvAwardLvList.Contains(level))
				{
					_haveGotAdvAwardLvList.Add(level);
				}
				if (_itemCtrlDic.ContainsKey(level - 1))
				{
					_itemCtrlDic.get_Item(level - 1).SetHaveGot(_haveGotBaseAwardLvList.Contains(level), _haveGotAdvAwardLvList.Contains(level));
				}
				GetAwardsBtnRP.gameObject.SetActive(HaveLvAwardsCanGet());
				if (level == _curKeyAwardLevel)
				{
					SetKeyLvAwardsHaveGot();
				}
			}, isDrawCard: false);
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("AdvMonthCardSceneCtrl.OnGetOneLevelAwards error, level: " + level + ", info: " + err.ToString());
		});
	}

	public void ReqAndRefresh()
	{
		AwardsToggle.onValueChanged.RemoveAllListeners();
		DailyMissionToggle.onValueChanged.RemoveAllListeners();
		WeeklyMissionToggle.onValueChanged.RemoveAllListeners();
		NormalMissionToggle.onValueChanged.RemoveAllListeners();
		_inited = false;
		RpcClient.inst.RpcWait("main.logic_activity.on_getAdvancedMonthlyCardInfoAndGetAllAward", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			InitAndRefreshUI(dictionary);
			_inited = true;
			if (dictionary.get_Item("awardsInfo").ToString() != string.Empty)
			{
				CommonResSceneCtrl.inst.ShowItems(dictionary.get_Item("awardsInfo").ToString(), (bool isDrawAgain) =>
				{
					SetKeyLvAwardsHaveGot();
					GetAwardsBtnRP.gameObject.SetActive(value: false);
				}, isDrawCard: false);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("AdvMonthCardSceneCtrl.OnSceneForwarded error: " + err.ToString());
		});
	}

	private void RefreshBuyLevelBtn()
	{
		if (_curExp >= _maxLevelNeedExp)
		{
			WeeklyExp.SetActive(value: false);
			MaxLevelBtn.SetActive(value: true);
			BuyLevelBtn.SetActive(value: false);
		}
		else
		{
			MaxLevelBtn.SetActive(value: false);
			BuyLevelBtn.SetActive(value: true);
		}
	}

	public static bool NeedShowMissionRP(MissionType type, List<object> netIdObjList)
	{
		if (netIdObjList.Count == 0)
		{
			return false;
		}
		string text = type switch
		{
			MissionType.AdvMonCardDaily => Cookie.GetPrivate("AMC_haveShowedRPDailyMissionIdList"), 
			MissionType.AdvMonCardWeekly => Cookie.GetPrivate("AMC_haveShowedRPWeeklyMissionIdList"), 
			_ => Cookie.GetPrivate("AMC_haveShowedRPNormalMissionIdList"), 
		};
		if (!string.IsNullOrEmpty(text))
		{
			List<string> list = new List<string>();
			foreach (object netIdObj in netIdObjList)
			{
				list.Add(netIdObj.ToString());
			}
			List<object> list2 = WMJson.Deserialize(text) as List<object>;
			List<string> list3 = new List<string>();
			foreach (object item in list2)
			{
				list3.Add(item.ToString());
			}
			foreach (string item2 in list)
			{
				if (!list3.Contains(item2))
				{
					return true;
				}
			}
		}
		else if (netIdObjList.Count > 0)
		{
			return true;
		}
		return false;
	}

	private void RefreshShowMissionRPCookie(MissionType type, List<string> netIdList)
	{
		string text = type switch
		{
			MissionType.AdvMonCardDaily => Cookie.GetPrivate("AMC_haveShowedRPDailyMissionIdList"), 
			MissionType.AdvMonCardWeekly => Cookie.GetPrivate("AMC_haveShowedRPWeeklyMissionIdList"), 
			_ => Cookie.GetPrivate("AMC_haveShowedRPNormalMissionIdList"), 
		};
		List<string> list;
		if (!string.IsNullOrEmpty(text))
		{
			list = new List<string>();
			List<object> list2 = WMJson.Deserialize(text) as List<object>;
			foreach (object item in list2)
			{
				list.Add(item.ToString());
			}
			foreach (string netId in netIdList)
			{
				if (!list.Contains(netId))
				{
					list.Add(netId);
				}
			}
		}
		else
		{
			list = netIdList;
		}
		switch (type)
		{
		case MissionType.AdvMonCardDaily:
			Cookie.SetPrivate("AMC_haveShowedRPDailyMissionIdList", WMJson.Serialize(list));
			break;
		case MissionType.AdvMonCardWeekly:
			Cookie.SetPrivate("AMC_haveShowedRPWeeklyMissionIdList", WMJson.Serialize(list));
			break;
		default:
			Cookie.SetPrivate("AMC_haveShowedRPNormalMissionIdList", WMJson.Serialize(list));
			break;
		}
	}

	public static void ClearShowMissionRPCookie(MissionType type)
	{
		switch (type)
		{
		case MissionType.AdvMonCardDaily:
			Cookie.SetPrivate("AMC_haveShowedRPDailyMissionIdList", null);
			break;
		case MissionType.AdvMonCardWeekly:
			Cookie.SetPrivate("AMC_haveShowedRPWeeklyMissionIdList", null);
			break;
		default:
			Cookie.SetPrivate("AMC_haveShowedRPNormalMissionIdList", null);
			break;
		}
	}

	public static void OperateRPCookieOnRoleEnter(Dictionary<string, object> netDic)
	{
		if (bool.Parse(netDic.get_Item("refreshAMCDailyMis").ToString()))
		{
			ClearShowMissionRPCookie(MissionType.AdvMonCardDaily);
		}
		if (bool.Parse(netDic.get_Item("refreshAMCWeeklyMis").ToString()))
		{
			ClearShowMissionRPCookie(MissionType.AdvMonCardWeekly);
		}
	}

	public static void OperateRPCookieOfNormalMission(string activityId)
	{
		string text = Cookie.GetPrivate("AMC_activityId");
		if (text == null)
		{
			Cookie.SetPrivate("AMC_activityId", activityId);
		}
		else if (text != activityId)
		{
			ClearShowMissionRPCookie(MissionType.AdvMonCardNormal);
			Cookie.SetPrivate("AMC_activityId", activityId);
		}
	}

	public static bool CheckAdvMonthIsOpen()
	{
		long serverTime = RpcClient.inst.ServerTime;
		long adv_month_end_time = LocalPlayer.inst.model.adv_month_end_time;
		long adv_month_start_time = LocalPlayer.inst.model.adv_month_start_time;
		return serverTime >= adv_month_start_time && serverTime <= adv_month_end_time;
	}

	private AdvMonthCardMissionItemCtrl CreateDailyMissionItem()
	{
		return AdvMonthCardMissionItemCtrl.GetItem(DailyMissionAnchor);
	}

	private AdvMonthCardMissionItemCtrl CreateWeeklyMissionItem()
	{
		return AdvMonthCardMissionItemCtrl.GetItem(WeeklyMissionAnchor);
	}

	private AdvMonthCardMissionItemCtrl CreateNormalMissionItem()
	{
		return AdvMonthCardMissionItemCtrl.GetItem(NormalMissionAnchor);
	}

	private void HideMissionItem(AdvMonthCardMissionItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	public void OnClickClose()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.MainScene);
	}

	private void OnDestroy()
	{
		_dailyMissionItemPool.Clear();
		_weeklyMissionItemPool.Clear();
		_normalMissionItemPool.Clear();
	}
}
