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

	private static void OnTick(float p1)
	{
		if (m_needShowNextParam)
		{
			m_needShowNextParam = false;
			if (m_paramList.Count > 0)
			{
				MessageBoxParam p2 = m_paramList.get_Item(0);
				m_paramList.RemoveAt(0);
				ShowParam(p2);
			}
		}
	}

	public static void Close()
	{
		m_paramList.Clear();
		if (UIManager.Instance.FindUITaskWithName(typeof(MessageBoxUITask).Name, p2: false) is MessageBoxUITask messageBoxUITask)
		{
			messageBoxUITask.Stop();
		}
	}

	public static void Close(int p1)
	{
		int num = m_paramList.FindIndex((MessageBoxParam messageBoxParam) => messageBoxParam.id == p1);
		if (num != -1)
		{
			m_paramList.RemoveAt(num);
		}
		else if (UIManager.Instance.FindUITaskWithName(typeof(MessageBoxUITask).Name, p2: false) is MessageBoxUITask messageBoxUITask && messageBoxUITask.id == p1)
		{
			messageBoxUITask.Stop();
		}
	}

	public static int Show(string p1)
	{
		return ShowInternal(p1, MessageBoxShowingBtn.None, p3: true, null, null);
	}

	public static int Show(string p1, Action p2, MessageBoxType p3 = MessageBoxType.Normal, bool p4 = false)
	{
		return ShowInternal(p1, MessageBoxShowingBtn.Ensure, p4, p2, null, null, "", "", "", p3);
	}

	public static int Show(StringTableId p1, Action p2, Action p3, MessageBoxType p4 = MessageBoxType.Normal)
	{
		return Show(ConfigDataUtils._0024thb(p1), p2, p3, p4);
	}

	public static int ShowByScrollView(string p1, Action p2, Action p3, MessageBoxType p4 = MessageBoxType.Normal, bool p5 = false)
	{
		return ShowInternal(p1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel, p5, p2, p3, null, "", "", "", p4, p11: true);
	}

	public static int Show(string p1, Action p2, Action p3, MessageBoxType p4 = MessageBoxType.Normal, bool p5 = false)
	{
		return ShowInternal(p1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel, p5, p2, p3, null, "", "", "", p4);
	}

	public static int Show(string p1, Action p2, Action p3, Action<bool> p4, string p5 = "", MessageBoxType p6 = MessageBoxType.Normal, bool p7 = false)
	{
		return ShowInternal(p1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel | MessageBoxShowingBtn.Toggle, p7, p2, p3, p4, p5, "", "", p6);
	}

	public static int Show(string p1, Action p2, Action<bool> p3, string p4, MessageBoxType p5 = MessageBoxType.Normal, bool p6 = false)
	{
		return ShowInternal(p1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Toggle, p6, p2, null, p3, p4, "", "", p5);
	}

	public static int Show(string p1, Action p2, Action p3, Action<bool> p4, string p5, string p6, string p7, MessageBoxType p8 = MessageBoxType.Normal, bool p9 = false)
	{
		return ShowInternal(p1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel | MessageBoxShowingBtn.Toggle, p9, p2, p3, p4, p5, p6, p7, p8);
	}

	public static int Show(string p1, Action p2, Action p3, string p4, string p5, MessageBoxType p6 = MessageBoxType.Normal, bool p7 = false)
	{
		return ShowInternal(p1, MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel, p7, p2, p3, null, "", p4, p5, p6);
	}

	private static int ShowInternal(string p1, MessageBoxShowingBtn p2, bool p3, Action p4, Action p5, Action<bool> p6 = null, string p7 = "", string p8 = "", string p9 = "", MessageBoxType p10 = MessageBoxType.Normal, bool p11 = false)
	{
		m_idCursor++;
		if (m_idCursor == 0)
		{
			m_idCursor++;
		}
		int idCursor = m_idCursor;
		MessageBoxParam messageBoxParam = new MessageBoxParam();
		messageBoxParam.id = idCursor;
		messageBoxParam.contentStr = p1;
		messageBoxParam.actionOnBtn1Clicked1 = p4;
		messageBoxParam.actionOnBtn1Clicked2 = p5;
		messageBoxParam.showBtns = p2;
		messageBoxParam.canClose = p3;
		messageBoxParam.toggleContentStr = p7;
		messageBoxParam.actionOnToggleValueChanged = p6;
		messageBoxParam.btnContentStr1 = p8;
		messageBoxParam.btnContentStr2 = p9;
		messageBoxParam.messageBoxType = p10;
		messageBoxParam.scrollView = p11;
		Debug.Log($"[MsgBox]Show:{p1}");
		string name = typeof(MessageBoxUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name);
		if (uITaskBase != null && uITaskBase.State != Task.TaskState.Stopped && uITaskBase.State != Task.TaskState.Paused && p10 == MessageBoxType.Normal)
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

	private static UITaskBase ShowParam(MessageBoxParam p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(MessageBoxUITask).Name);
		uIIntentCustom.SetParam("Param", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom);
	}

	private static void OnStop(Task p1)
	{
		(p1 as UITask).EventOnPause -= OnPause;
		(p1 as UITask).EventOnStop -= OnStop;
	}

	private static void OnPause(Task p1)
	{
		if (m_paramList.Count > 0)
		{
			m_needShowNextParam = true;
		}
	}

	public static void Error(int p1)
	{
		ShowInternal(ConfigDataUtils._0024Thb(p1), MessageBoxShowingBtn.None, p3: false, null, null);
	}

	public static void Error(int p1, Action p2)
	{
		ShowInternal(ConfigDataUtils._0024Thb(p1), MessageBoxShowingBtn.Ensure, p3: false, p2, null);
	}

	public static void Error(int p1, Action p2, Action p3)
	{
		ShowInternal(ConfigDataUtils._0024Thb(p1), MessageBoxShowingBtn.Ensure | MessageBoxShowingBtn.Cancel, p3: false, p2, p3);
	}

	public static void SetConfirmMask(ENMessageBoxConfirmMask p1, bool p2)
	{
		if (p2)
		{
			m_boxConfirmMask.AddConfirmMask((int)p1);
		}
		else
		{
			m_boxConfirmMask.ClearConfirmMask((int)p1);
		}
	}

	public static void ResetConfirmMask()
	{
		m_boxConfirmMask.ResetConfirmMask();
		ArenaKOTipUIController.bIgnore = false;
	}

	public static bool NeedConfirm(ENMessageBoxConfirmMask p1)
	{
		return m_boxConfirmMask.IsNeedConfirm((int)p1);
	}

	public static void SetConfirmMask(ENMessageBoxConfirmMask p1, bool p2, MaskExpireType p3)
	{
		if (p2)
		{
			ClearMessageBoxConfirmMaskExpireDate(p1, p3);
		}
		else
		{
			SetMessageBoxConfirmMaskExpireDate(p1, p3);
		}
	}

	public static bool NeedConfirm(ENMessageBoxConfirmMask p1, MaskExpireType p2)
	{
		string messageBoxConfirmMaskKey = GetMessageBoxConfirmMaskKey(p1, p2);
		if (!PlayerPrefs.HasKey(messageBoxConfirmMaskKey))
		{
			return true;
		}
		return GetMessageBoxConfirmMaskExpireDateTime(PlayerPrefs.GetString(messageBoxConfirmMaskKey)) < GameStaticVar.playerContext.GetCurrServerTime();
	}

	private static void SetMessageBoxConfirmMaskExpireDate(ENMessageBoxConfirmMask p1, MaskExpireType p2)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = DateTime.MinValue;
		switch (p2)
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
		PlayerPrefs.SetString(GetMessageBoxConfirmMaskKey(p1, p2), dateTime.ToLongDateString());
	}

	private static void ClearMessageBoxConfirmMaskExpireDate(ENMessageBoxConfirmMask p1, MaskExpireType p2)
	{
		PlayerPrefs.DeleteKey(GetMessageBoxConfirmMaskKey(p1, p2));
	}

	private static DateTime GetMessageBoxConfirmMaskExpireDateTime(string p1)
	{
		if (!DateTime.TryParse(p1, out var result))
		{
			result = DateTime.MinValue;
			Debug.LogWarning("Can't Parse DateTime:", p1);
		}
		return result;
	}

	private static string GetMessageBoxConfirmMaskKey(ENMessageBoxConfirmMask p1, MaskExpireType p2)
	{
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return $"MessageBoxConfirmMaskKey_{arg}_{p1.ToString()}_{p2.ToString()}";
	}
}
