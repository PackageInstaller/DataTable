using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdvMonthCardMissionItemCtrl : BaseMissionItemCtrl
{
	public Text Name;

	public Text Desc;

	public Text Progress;

	public Text Countdown;

	public Text Exp;

	public Text GetBtnTxt;

	public Image BtnImg;

	public GameObject TimeOutTips;

	public GameObject Mask;

	public RectTransform ProgressBgRecTrans;

	private float _progressBgOriginWidth;

	private float _progressTextOriginWidth;

	private AdvMonthCardMissionData _advMonthCardMissiondata;

	private CallBackLst _onAddExpAndReSortMissions;

	private bool _isMaxLv;

	private bool _isReachWeeklyExpLimit;

	private bool _cdLock = true;

	private bool _canJump = true;

	private Coroutine _CDCoroutine;

	private bool _haveShowOvertime;

	private void Awake()
	{
		_progressBgOriginWidth = ProgressBgRecTrans.sizeDelta.x;
		_progressTextOriginWidth = Progress.rectTransform.sizeDelta.x;
	}

	public static AdvMonthCardMissionItemCtrl GetItem(Transform parentTrans)
	{
		return LogicUtils.AddGameObjectChild(parentTrans, "ScenePrefabs/AdvMonthCard/AdvMonthCardMissionItem", -1, string.Empty).GetHotComponent<AdvMonthCardMissionItemCtrl>();
	}

	public void InitAndRefresh(AdvMonthCardMissionData data, CallBackLst onAddExpAndReSortMissions, bool isMaxLv, bool isReachWeeklyExpLimit)
	{
		_data = data;
		_advMonthCardMissiondata = data;
		_onAddExpAndReSortMissions = onAddExpAndReSortMissions;
		RefreshMaxLvAndReachWeeklyExpLimitStatus(isMaxLv, isReachWeeklyExpLimit);
		Name.text = data.Name;
		Name.rectTransform.sizeDelta = new Vector2(Name.preferredWidth + 1f, Name.rectTransform.sizeDelta.y);
		Desc.text = data.Desc;
		Exp.text = data.AddExp.ToString();
		RefreshProgressUI();
		RefreshButton();
	}

	public void RefreshMaxLvAndReachWeeklyExpLimitStatus(bool isMaxLv, bool isReachWeeklyExpLimit)
	{
		_isMaxLv = isMaxLv;
		_isReachWeeklyExpLimit = isReachWeeklyExpLimit;
	}

	private void RefreshProgressUI()
	{
		Progress.text = GetProgressStr();
		if (Progress.preferredWidth > _progressTextOriginWidth)
		{
			ProgressBgRecTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Progress.preferredWidth - _progressTextOriginWidth + _progressBgOriginWidth);
		}
		else if (ProgressBgRecTrans.sizeDelta.x > _progressBgOriginWidth)
		{
			ProgressBgRecTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _progressBgOriginWidth);
		}
	}

	private void RefreshButton()
	{
		BtnImg.GetComponent<Button>().onClick.RemoveAllListeners();
		if (!_advMonthCardMissiondata.Complete)
		{
			WMResourcesHelper.LoadSpriteToImage(BtnImg, "AdvMonthCard", "ui-qc-btn2");
			GetBtnTxt.text = HotBehaviour.LANG("1535");
			BtnImg.GetComponent<Button>().onClick.AddListener(OnClickGoto);
		}
		else if (_advMonthCardMissiondata.Complete && !_advMonthCardMissiondata.HaveGot)
		{
			WMResourcesHelper.LoadSpriteToImage(BtnImg, "AdvMonthCard", "ui-qc-btn1");
			GetBtnTxt.text = HotBehaviour.LANG("1536");
			BtnImg.GetComponent<Button>().onClick.AddListener(OnClickGetAward);
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(BtnImg, "AdvMonthCard", "ui-qc-btn3");
			GetBtnTxt.text = HotBehaviour.LANG("1537");
			Mask.SetActive(value: true);
		}
	}

	private void OnEnable()
	{
		if (_advMonthCardMissiondata == null)
		{
			return;
		}
		if (_cdLock)
		{
			_cdLock = false;
			return;
		}
		if (_CDCoroutine != null)
		{
			StopCoroutine(_CDCoroutine);
		}
		_CDCoroutine = StartCoroutine(CountDown(_advMonthCardMissiondata.EndTime));
	}

	private void OnDisable()
	{
	}

	private void OnClickGoto()
	{
		if (_canJump)
		{
			GotoManager.CheckGotoCondition(_data.GotoType, _data.GotoParam, (bool back) =>
			{
				_canJump = back;
				ShowCannotGotoTips();
			});
		}
		else
		{
			ShowCannotGotoTips();
		}
	}

	private void ShowCannotGotoTips()
	{
		if (_data.GotoType == GotoType.Chapter)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("813"));
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("432"));
		}
	}

	private void OnClickGetAward()
	{
		if (!_advMonthCardMissiondata.Complete || _advMonthCardMissiondata.HaveGot)
		{
			return;
		}
		if (_isMaxLv)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1703"));
			return;
		}
		if (_isReachWeeklyExpLimit)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1704"));
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("missionId", (object)_data.Id);
		dictionary.set_Item("missionType", (object)(int)_data.Type);
		RpcClient.inst.RpcWait("main.logic_mission.on_getAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			string value = dictionary2.get_Item("missionIdArr").ToString();
			if (!string.IsNullOrEmpty(value))
			{
				_advMonthCardMissiondata.HaveGot = true;
				RefreshBtnUIHasGet();
				int num = int.Parse(dictionary2.get_Item("realAddExp").ToString());
				List<object> objs = new List<object>
				{
					num,
					(int)_data.Type,
					true,
					_data.Id
				};
				if (_onAddExpAndReSortMissions != null)
				{
					_onAddExpAndReSortMissions(objs);
				}
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
		}, (string err) =>
		{
			Debug.LogError("AdvMonthCardMissionItemCtrl.OnClickGetAward error: " + err);
			AlertManager.ShowMini(err);
		});
	}

	public void RefreshBtnUIHasGet()
	{
		WMResourcesHelper.LoadSpriteToImage(BtnImg, "AdvMonthCard", "ui-qc-btn3");
		GetBtnTxt.text = HotBehaviour.LANG("1537");
		Mask.SetActive(value: true);
	}

	public void StartCountDown()
	{
		if (_advMonthCardMissiondata != null)
		{
			if (_CDCoroutine != null)
			{
				StopCoroutine(_CDCoroutine);
			}
			_CDCoroutine = StartCoroutine(CountDown(_advMonthCardMissiondata.EndTime));
		}
	}

	private IEnumerator CountDown(long endTime)
	{
		for (int lastTime = (int)(endTime - RpcClient.inst.ServerTime); lastTime > 0; lastTime--)
		{
			ShowCdText(lastTime);
			yield return new WaitForSecondsRealtime(1f);
		}
		StopCoroutine(_CDCoroutine);
		if (_haveShowOvertime)
		{
			yield break;
		}
		_haveShowOvertime = true;
		Countdown.text = HotBehaviour.LANG("1524");
		if (!_data.Complete)
		{
			BtnImg.gameObject.SetActive(value: false);
			TimeOutTips.SetActive(value: true);
			Mask.SetActive(value: true);
			BtnImg.GetComponent<Button>().onClick.RemoveAllListeners();
			List<object> list = new List<object>();
			list.Add(0);
			list.Add((int)_data.Type);
			List<object> objs = list;
			if (_onAddExpAndReSortMissions != null)
			{
				_onAddExpAndReSortMissions(objs);
			}
		}
	}

	private void ShowCdText(int lastTime)
	{
		int num = lastTime / 86400;
		int num2 = (lastTime - num * 86400) / 3600;
		int num3 = (lastTime - num * 86400 - num2 * 3600) / 60;
		Countdown.text = ((_data.Type != MissionType.AdvMonCardDaily) ? string.Format(HotBehaviour.LANG("1528"), num, num2, num3) : string.Format(HotBehaviour.LANG("1532"), num2, num3));
	}

	private void AddDrawCardCount(int addCount)
	{
		int num = int.Parse(_data.Param);
		int num2 = ((_data.Progress.Count != 0) ? _data.Progress.get_Item(0) : 0);
		int num3 = Mathf.Min(num2 + addCount, num);
		if (_data.Progress.Count == 0)
		{
			_data.Progress.Add(num3);
		}
		else
		{
			_data.Progress.set_Item(0, num3);
		}
		RefreshProgressUI();
		if (num3 >= num)
		{
			_data.Complete = true;
			RefreshButton();
			List<object> list = new List<object>();
			list.Add(0);
			list.Add((int)_data.Type);
			list.Add(false);
			list.Add(_data.Id);
			List<object> objs = list;
			if (_onAddExpAndReSortMissions != null)
			{
				_onAddExpAndReSortMissions(objs);
			}
		}
	}
}
