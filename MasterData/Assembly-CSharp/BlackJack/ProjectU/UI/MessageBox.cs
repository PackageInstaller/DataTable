using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class MessageBox
{
	public enum MaskExpireType
	{
		ThisWeek,
		ThisSBSectSeason
	}

	private static List<MessageBoxParam> m_paramList;

	private static int m_idCursor;

	private static MessageBoxConfirmMask m_boxConfirmMask;

	private static bool m_needShowNextParam;

	private const string MessageBoxConfirmMaskKey = "MessageBoxConfirmMaskKey_{0}_{1}_{2}";

	static MessageBox()
	{
		m_paramList = new List<MessageBoxParam>();
		m_boxConfirmMask = new MessageBoxConfirmMask();
		Singleton<TickManager>.Instance.RegisterGlobalTick(OnTick);
	}

	private static void OnTick(float _1)
	{
		if (m_needShowNextParam)
		{
			m_needShowNextParam = false;
			if (m_paramList.Count > 0)
			{
				MessageBoxParam messageBoxParam = m_paramList.get_Item(0);
				m_paramList.RemoveAt(0);
				ShowParam(messageBoxParam);
			}
		}
	}

	public static void Close()
	{
		m_paramList.Clear();
		if (UIManager.Instance.FindUITaskWithName(typeof(MessageBoxUITask).Name, _1: false) is MessageBoxUITask messageBoxUITask)
		{
			messageBoxUITask.Stop();
		}
	}

	public static void Close(int _1)
	{
		int num = m_paramList.FindIndex((MessageBoxParam messageBoxParam) => messageBoxParam.id == _1);
		if (num != -1)
		{
			m_paramList.RemoveAt(num);
		}
		else if (UIManager.Instance.FindUITaskWithName(typeof(MessageBoxUITask).Name, _1: false) is MessageBoxUITask messageBoxUITask && messageBoxUITask.id == _1)
		{
			messageBoxUITask.Stop();
		}
	}

	public static int Show(string _1)
	{
		return ShowInternal(_1, MessageBoxShowingBtn.None, _1: true, null, null);
	}

	public static int Show(string _1, Action _1, MessageBoxType _1 = MessageBoxType.Normal, bool _1 = false)
	{
		return ShowInternal(_1, MessageBoxShowingBtn.Ensure, _1, _1, null, null, "", "", "", _1);
	}

	public static int Show(StringTableId _1, Action _1, Action _1, MessageBoxType _1 = MessageBoxType.Normal)
	{
		return Show(ConfigDataUtils._0024KGb(_1), _1, _1, _1);
	}

	public static int ShowByScrollView(string _1, Action _1, Action _1, MessageBoxType _1 = MessageBoxType.Normal, bool _1 = false)
	{
		return ShowInternal(_1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel, _1, _1, _1, null, "", "", "", _1, _1: true);
	}

	public static int Show(string _1, Action _1, Action _1, MessageBoxType _1 = MessageBoxType.Normal, bool _1 = false)
	{
		return ShowInternal(_1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel, _1, _1, _1, null, "", "", "", _1);
	}

	public static int Show(string _1, Action _1, Action _1, Action<bool> _1, string _1 = "", MessageBoxType _1 = MessageBoxType.Normal, bool _1 = false)
	{
		return ShowInternal(_1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel | MessageBoxShowingBtn.Toggle, _1, _1, _1, _1, _1, "", "", _1);
	}

	public static int Show(string _1, Action _1, Action<bool> _1, string _1, MessageBoxType _1 = MessageBoxType.Normal, bool _1 = false)
	{
		return ShowInternal(_1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Toggle, _1, _1, null, _1, _1, "", "", _1);
	}

	public static int Show(string _1, Action _1, Action _1, Action<bool> _1, string _1, string _1, string _1, MessageBoxType _1 = MessageBoxType.Normal, bool _1 = false)
	{
		return ShowInternal(_1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel | MessageBoxShowingBtn.Toggle, _1, _1, _1, _1, _1, _1, _1, _1);
	}

	public static int Show(string _1, Action _1, Action _1, string _1, string _1, MessageBoxType _1 = MessageBoxType.Normal, bool _1 = false)
	{
		return ShowInternal(_1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel, _1, _1, _1, null, "", _1, _1, _1);
	}

	private static int ShowInternal(string _1, MessageBoxShowingBtn _1, bool _1, Action _1, Action _1, Action<bool> _1 = null, string _1 = "", string _1 = "", string _1 = "", MessageBoxType _1 = MessageBoxType.Normal, bool _1 = false)
	{
		m_idCursor++;
		if (m_idCursor == 0)
		{
			m_idCursor++;
		}
		int idCursor = m_idCursor;
		MessageBoxParam messageBoxParam = new MessageBoxParam();
		messageBoxParam.id = idCursor;
		messageBoxParam.contentStr = _1;
		messageBoxParam.actionOnBtn1Clicked1 = _1;
		messageBoxParam.actionOnBtn1Clicked2 = _1;
		messageBoxParam.showBtns = _1;
		messageBoxParam.canClose = _1;
		messageBoxParam.toggleContentStr = _1;
		messageBoxParam.actionOnToggleValueChanged = _1;
		messageBoxParam.btnContentStr1 = _1;
		messageBoxParam.btnContentStr2 = _1;
		messageBoxParam.messageBoxType = _1;
		messageBoxParam.scrollView = _1;
		Debug.Log($"[MsgBox]Show:{_1}");
		string name = typeof(MessageBoxUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name);
		if (uITaskBase != null && uITaskBase.State != Task.TaskState.Stopped && uITaskBase.State != Task.TaskState.Paused && _1 == MessageBoxType.Normal)
		{
			m_paramList.Add(messageBoxParam);
		}
		else if (uITaskBase == null)
		{
			uITaskBase = ShowParam(messageBoxParam);
			if (uITaskBase != null)
			{
				uITaskBase.EventOnStop += OnStop;
				uITaskBase.EventOnPause += OnPause;
			}
		}
		else
		{
			ShowParam(messageBoxParam);
		}
		return idCursor;
	}

	private static UITaskBase ShowParam(MessageBoxParam _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(MessageBoxUITask).Name);
		uIIntentCustom.SetParam("Param", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom);
	}

	private static void OnStop(Task _1)
	{
		(_1 as UITask).EventOnPause -= OnPause;
		(_1 as UITask).EventOnStop -= OnStop;
	}

	private static void OnPause(Task _1)
	{
		if (m_paramList.Count > 0)
		{
			m_needShowNextParam = true;
		}
	}

	public static void Error(int _1)
	{
		ShowInternal(ConfigDataUtils._0024lGb(_1), MessageBoxShowingBtn.None, _1: false, null, null);
	}

	public static void Error(int _1, Action _1)
	{
		ShowInternal(ConfigDataUtils._0024lGb(_1), MessageBoxShowingBtn.Ensure, _1: false, _1, null);
	}

	public static void Error(int _1, Action _1, Action _1)
	{
		ShowInternal(ConfigDataUtils._0024lGb(_1), MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel, _1: false, _1, _1);
	}

	public static void SetConfirmMask(ENMessageBoxConfirmMask _1, bool _1)
	{
		if (_1)
		{
			m_boxConfirmMask.AddConfirmMask((int)_1);
		}
		else
		{
			m_boxConfirmMask.ClearConfirmMask((int)_1);
		}
	}

	public static void ResetConfirmMask()
	{
		m_boxConfirmMask.ResetConfirmMask();
		ArenaKOTipUIController.bIgnore = false;
	}

	public static bool NeedConfirm(ENMessageBoxConfirmMask _1)
	{
		return m_boxConfirmMask.IsNeedConfirm((int)_1);
	}

	public static void SetConfirmMask(ENMessageBoxConfirmMask _1, bool _1, MaskExpireType _1)
	{
		if (_1)
		{
			ClearMessageBoxConfirmMaskExpireDate(_1, _1);
		}
		else
		{
			SetMessageBoxConfirmMaskExpireDate(_1, _1);
		}
	}

	public static bool NeedConfirm(ENMessageBoxConfirmMask _1, MaskExpireType _1)
	{
		string messageBoxConfirmMaskKey = GetMessageBoxConfirmMaskKey(_1, _1);
		if (!PlayerPrefs.HasKey(messageBoxConfirmMaskKey))
		{
			return true;
		}
		return GetMessageBoxConfirmMaskExpireDateTime(PlayerPrefs.GetString(messageBoxConfirmMaskKey)) < GameStaticVar.playerContext.GetCurrServerTime();
	}

	private static void SetMessageBoxConfirmMaskExpireDate(ENMessageBoxConfirmMask _1, MaskExpireType _1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = DateTime.MinValue;
		switch (_1)
		{
		case MaskExpireType.ThisWeek:
		{
			DateTime dateTime2 = new DateTime(currServerTime.Year, currServerTime.Month, currServerTime.Day);
			int num = Convert.ToInt32(currServerTime.DayOfWeek);
			num = ((num == 0) ? 7 : num);
			dateTime = dateTime2.AddDays(1 - num + 7);
			break;
		}
		case MaskExpireType.ThisSBSectSeason:
			dateTime = SBSectAttackDefenseUtility.GetSBSectSeasonEndTime();
			break;
		}
		PlayerPrefs.SetString(GetMessageBoxConfirmMaskKey(_1, _1), dateTime.ToLongDateString());
	}

	private static void ClearMessageBoxConfirmMaskExpireDate(ENMessageBoxConfirmMask _1, MaskExpireType _1)
	{
		PlayerPrefs.DeleteKey(GetMessageBoxConfirmMaskKey(_1, _1));
	}

	private static DateTime GetMessageBoxConfirmMaskExpireDateTime(string _1)
	{
		if (!DateTime.TryParse(_1, out var result))
		{
			result = DateTime.MinValue;
			Debug.LogWarning("Can't Parse DateTime:", _1);
		}
		return result;
	}

	private static string GetMessageBoxConfirmMaskKey(ENMessageBoxConfirmMask _1, MaskExpireType _1)
	{
		string arg = GameStaticVar.gamePlayer._0024PeD();
		return $"MessageBoxConfirmMaskKey_{arg}_{_1.ToString()}_{_1.ToString()}";
	}
}
