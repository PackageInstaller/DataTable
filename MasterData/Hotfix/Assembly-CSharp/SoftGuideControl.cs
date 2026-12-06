using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class SoftGuideControl : MonoBehaviour
{
	public int SoftGuideId;

	public GameObject uiObj_content;

	public GameObject uiObj_dialogBR;

	public GameObject uiObj_dialogBL;

	public GameObject uiObj_dialogTL;

	public GameObject uiObj_dialogTR;

	public UILabel label_dialogBR;

	public UILabel label_dialogBL;

	public UILabel label_dialogTL;

	public UILabel label_dialogTR;

	private bool _inited;

	private bool _isEnd;

	private GameData_SoftGuide softGuideData;

	private List<int> conflictList;

	private float totalTime;

	private void Awake()
	{
		Init();
	}

	private void OnEnable()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_EnableUIContent>(CallBack_UIMainEnableContent);
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_EnableUIContent>(CallBack_UIMainEnableContent);
	}

	private void CallBack_UIMainEnableContent(bool enable)
	{
		if (!enable)
		{
			Refresh();
		}
	}

	private void Update()
	{
		totalTime += Time.deltaTime;
		if (totalTime >= 1f)
		{
			totalTime = 0f;
			Refresh();
		}
	}

	public void Init()
	{
		if (!_inited)
		{
			_inited = true;
			softGuideData = Singleton<DataHub>.Get().GetData<GameData_SoftGuide>(SoftGuideId);
			InitData();
			CheckShowSoftGuide();
			ShowSoftGuideArrow(isShow: false);
		}
	}

	private void InitData()
	{
		if (softGuideData == null)
		{
			return;
		}
		GLMisc.SetText(label_dialogTR, softGuideData.Dialog);
		GLMisc.SetText(label_dialogTL, softGuideData.Dialog);
		GLMisc.SetText(label_dialogBR, softGuideData.Dialog);
		GLMisc.SetText(label_dialogBL, softGuideData.Dialog);
		string[] array = softGuideData.DialogPos.Split("|");
		if (array.Length >= 2)
		{
			Vector3 localPosition = new Vector3(0f, 0f, 0f);
			string[] array2 = array[1].Split(";");
			if (array2.Length >= 2)
			{
				localPosition = new Vector3(array2[0].ToInt(), array2[1].ToInt(), 0f);
			}
			switch (array[0].ToInt())
			{
			case 0:
				GLMisc.SetActive(uiObj_dialogTL, in_enable: true);
				GLMisc.SetActive(uiObj_dialogBL, in_enable: false);
				GLMisc.SetActive(uiObj_dialogTR, in_enable: false);
				GLMisc.SetActive(uiObj_dialogBR, in_enable: false);
				uiObj_dialogTL.transform.localPosition = localPosition;
				break;
			case 1:
				GLMisc.SetActive(uiObj_dialogTL, in_enable: false);
				GLMisc.SetActive(uiObj_dialogBL, in_enable: true);
				GLMisc.SetActive(uiObj_dialogTR, in_enable: false);
				GLMisc.SetActive(uiObj_dialogBR, in_enable: false);
				uiObj_dialogBL.transform.localPosition = localPosition;
				break;
			case 2:
				GLMisc.SetActive(uiObj_dialogTL, in_enable: false);
				GLMisc.SetActive(uiObj_dialogBL, in_enable: false);
				GLMisc.SetActive(uiObj_dialogTR, in_enable: true);
				GLMisc.SetActive(uiObj_dialogBR, in_enable: false);
				uiObj_dialogTR.transform.localPosition = localPosition;
				break;
			case 3:
				GLMisc.SetActive(uiObj_dialogTL, in_enable: false);
				GLMisc.SetActive(uiObj_dialogBL, in_enable: false);
				GLMisc.SetActive(uiObj_dialogTR, in_enable: false);
				GLMisc.SetActive(uiObj_dialogBR, in_enable: true);
				uiObj_dialogBR.transform.localPosition = localPosition;
				break;
			}
		}
	}

	public void Refresh()
	{
		if (_inited && !_isEnd)
		{
			if (CheckSoftGuideConflict())
			{
				GLMisc.SetActive(uiObj_content, in_enable: false);
				return;
			}
			bool isShow = CheckShowSoftGuide();
			ShowSoftGuideArrow(isShow);
		}
	}

	private bool CheckSoftGuideConflict()
	{
		if (Singleton<TutorialManager>.Get().IsAnyShowing())
		{
			return true;
		}
		if (softGuideData == null)
		{
			return false;
		}
		if (conflictList == null)
		{
			conflictList = softGuideData.Conflict.ParseIntFromStr_noCache();
		}
		for (int i = 0; i < conflictList.Count; i++)
		{
			switch (conflictList.get_Item(i))
			{
			case 1:
				if (MonoSingleton<UIMgr>.Get().GetTopUI(UIType.Window) != null)
				{
					return true;
				}
				break;
			case 2:
			{
				UIBase topUI = MonoSingleton<UIMgr>.Get().GetTopUI(UIType.MajorPopup);
				UIBase topUI2 = MonoSingleton<UIMgr>.Get().GetTopUI(UIType.MinorPopup);
				if (topUI != null || topUI2 != null)
				{
					return true;
				}
				break;
			}
			}
		}
		return false;
	}

	private bool CheckShowSoftGuide()
	{
		if (softGuideData == null)
		{
			return false;
		}
		if (CheckIsConditionAlready(softGuideData.Type, softGuideData.Param2))
		{
			_isEnd = true;
			return false;
		}
		return CheckIsConditionAlready(softGuideData.Type, softGuideData.Param1);
	}

	private void ShowSoftGuideArrow(bool isShow)
	{
		if (isShow)
		{
			GLMisc.SetActive(uiObj_content, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_content, in_enable: false);
		}
	}

	private bool CheckIsConditionAlready(int type, int param)
	{
		switch (type)
		{
		case 3:
			return Singleton<DungeonDataManager>.Get().IsDungeonPassed(param);
		case 4:
			return Singleton<PlayerManager>.Get().Master.Level >= param;
		case 5:
		{
			bool flag = !MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().IsNewPlayerOpen();
			if (param != 1)
			{
				return !flag;
			}
			return flag;
		}
		default:
			return false;
		}
	}
}
