using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvMessageWindowManager")]
public class AdvMessageWindowManager : MonoBehaviour, IAdvSaveData, IBinaryIO
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public UIFadeOutHelper mUIFadeOutHelper_Root;

		public AdvMessageWindow window;

		public AdvMessageWindowManager _003C_003E4__this;

		public Action _003C_003E9__2;

		public _003C_003Ec__DisplayClass17_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CShowSkipDialog_003Eb__0()
		{
			mUIFadeOutHelper_Root.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				window.MessageWindow.gameObject.SetActive(value: false);
			});
		}

		internal void _003CShowSkipDialog_003Eb__2()
		{
			window.MessageWindow.gameObject.SetActive(value: false);
		}

		internal void _003CShowSkipDialog_003Eb__1()
		{
			mUIFadeOutHelper_Root.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				AdvEngineController.IMEHFOJFKKB.OMAAAOABIMI();
			});
			_003C_003E4__this._scene.ECACHAFPGOH = true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public AdvMessageWindow window;

		public bool recover;

		public AdvMessageWindowManager _003C_003E4__this;

		public Action callBack;

		public _003C_003Ec__DisplayClass19_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_1
	{
		public RectTransform mTrans_Arrow;

		public _003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass19_1()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CDisableClick_003Eb__0(object o)
		{
			CS_0024_003C_003E8__locals1.window.MessageWindow.gameObject.SetActive(value: false);
			if (CS_0024_003C_003E8__locals1.recover)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this._btnShowLog.interactable = true;
				CS_0024_003C_003E8__locals1._003C_003E4__this._btnVisual.interactable = true;
				CS_0024_003C_003E8__locals1._003C_003E4__this._btnAutoPlay.interactable = true;
				CS_0024_003C_003E8__locals1._003C_003E4__this._btnSkip.interactable = true;
				CS_0024_003C_003E8__locals1._003C_003E4__this._btnAllSkip.interactable = true;
				mTrans_Arrow.gameObject.SetActive(value: true);
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.ClickDisabled = false;
			CS_0024_003C_003E8__locals1.callBack?.Invoke();
		}
	}

	private JAFFCABNAIL _data;

	private IONHDDLBOPP _scene;

	private bool _autoClose;

	private Button _btnShowLog;

	private Button _btnVisual;

	private Button _btnAutoPlay;

	private Button _btnSkip;

	private Button _btnAllSkip;

	[SerializeField]
	[Interface(typeof(IAdvMessageWindowManager))]
	private MonoBehaviour uiMessageWindowManager;

	[SerializeField]
	private MessageWindowEvent onReset = new MessageWindowEvent();

	[SerializeField]
	private MessageWindowEvent onChangeActiveWindows = new MessageWindowEvent();

	[SerializeField]
	private MessageWindowEvent onChangeCurrentWindow = new MessageWindowEvent();

	[SerializeField]
	private MessageWindowEvent onTextChange = new MessageWindowEvent();

	private AdvEngine engine;

	[NonSerialized]
	private bool isInit;

	public static string defaultWindowName = "AVGWindow";

	public static string narratorWindowName = "AVGNarrator";

	private Dictionary<string, AdvMessageWindow> allWindows = new Dictionary<string, AdvMessageWindow>();

	private List<string> defaultActiveWindowNameList = new List<string>();

	private Dictionary<string, AdvMessageWindow> activeWindows = new Dictionary<string, AdvMessageWindow>();

	private const int Version = 0;

	public bool ClickDisabled { get; private set; }

	public bool AutoClose
	{
		get
		{
			return _autoClose;
		}
		set
		{
			_autoClose = value;
		}
	}

	public IAdvMessageWindowManager UiMessageWindowManager
	{
		get
		{
			if (uiMessageWindowManager == null)
			{
				uiMessageWindowManager = GetComponentInChildren<IAdvMessageWindowManager>(includeInactive: true) as MonoBehaviour;
			}
			return uiMessageWindowManager as IAdvMessageWindowManager;
		}
	}

	public MessageWindowEvent OnReset => onReset;

	public MessageWindowEvent OnChangeActiveWindows => onChangeActiveWindows;

	public MessageWindowEvent OnChangeCurrentWindow => onChangeCurrentWindow;

	public MessageWindowEvent OnTextChange => onTextChange;

	public AdvEngine Engine => LHNGKALMHLN.MCJFCCOOKJM(this, ref engine);

	public Dictionary<string, AdvMessageWindow> AllWindows
	{
		get
		{
			if (!isInit)
			{
				InitWindows();
			}
			return allWindows;
		}
	}

	private List<string> DefaultActiveWindowNameList
	{
		get
		{
			if (!isInit)
			{
				InitWindows();
			}
			return defaultActiveWindowNameList;
		}
	}

	public Dictionary<string, AdvMessageWindow> ActiveWindows => activeWindows;

	public AdvMessageWindow CurrentWindow { get; private set; }

	public AdvMessageWindow LastWindow { get; private set; }

	public string SaveKey
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	private void Awake()
	{
		if (_btnSkip == null)
		{
			SetButton(readAvgConfig: true);
		}
	}

	public void OpenSkipDialog()
	{
		if (_data == null)
		{
			return;
		}
		if (_data.OAGMJOBOMEP != 5 && _data.OAGMJOBOMEP != 6)
		{
			if (string.IsNullOrEmpty(_data.FOLBFGGBDAM.EFBNCCHMFCE) && _data.OAGMJOBOMEP != 1)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1375u, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(1376u, null);
				IONHDDLBOPP iONHDDLBOPP = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>();
				if (iONHDDLBOPP != null)
				{
					iONHDDLBOPP.ECACHAFPGOH = true;
				}
				AdvEngineController.IMEHFOJFKKB.OMAAAOABIMI();
			}
			else
			{
				Engine.UiManager.Status = AdvUiManager.UiStatus.AllSkip;
			}
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.GHGKDHJCBGK(NMBFAHLNFFF: true);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(16), HOMJKCMHFCE.OEFJKLGKDEC(240), null, (object obj) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1375u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1376u, null);
			if (_autoClose)
			{
				AdvEngineController.IMEHFOJFKKB.OMAAAOABIMI();
			}
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}

	private void ShowSkipDialog()
	{
		_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass17_0();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.window = FindWindow("AVGSkipDialog");
		CS_0024_003C_003E8__locals9.window.MessageWindow.gameObject.SetActive(value: true);
		LuaBindingNew component = CS_0024_003C_003E8__locals9.window.MessageWindow.gameObject.GetComponent<LuaBindingNew>();
		Button button = component.GMBACJEEACH<Button>("mBtn_Cancel");
		Button button2 = component.GMBACJEEACH<Button>("mBtn_Confirm");
		Text text = component.GMBACJEEACH<Text>("mText_Title");
		Text text2 = component.GMBACJEEACH<Text>("mText_Content");
		CS_0024_003C_003E8__locals9.mUIFadeOutHelper_Root = component.GMBACJEEACH<UIFadeOutHelper>("mUIFadeOutHelper_Root");
		button.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals9.mUIFadeOutHelper_Root.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				CS_0024_003C_003E8__locals9.window.MessageWindow.gameObject.SetActive(value: false);
			});
		});
		button2.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals9.mUIFadeOutHelper_Root.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				AdvEngineController.IMEHFOJFKKB.OMAAAOABIMI();
			});
			CS_0024_003C_003E8__locals9._003C_003E4__this._scene.ECACHAFPGOH = true;
		});
		text.text = _data.LOFOELMBDBM.EFBNCCHMFCE;
		text2.text = _data.FOLBFGGBDAM.EFBNCCHMFCE;
	}

	public void SetButton(bool readAvgConfig)
	{
		AdvMessageWindow advMessageWindow = FindWindow(defaultWindowName);
		if (advMessageWindow == null)
		{
			return;
		}
		LuaBindingNew component = advMessageWindow.MessageWindow.gameObject.GetComponent<LuaBindingNew>();
		_btnShowLog = component.GMBACJEEACH<Button>("mBtn_ShowLog");
		_btnVisual = component.GMBACJEEACH<Button>("mBtn_Visual");
		_btnAutoPlay = component.GMBACJEEACH<Button>("mBtn_AutoPlay");
		_btnSkip = component.GMBACJEEACH<Button>("mBtn_Skip");
		_btnAllSkip = component.GMBACJEEACH<Button>("mBtn_AllSkip");
		if (Singleton<FBMILMFLJFI>.Instance != null)
		{
			_scene = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>();
			if (_scene != null)
			{
				_data = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(_scene?.PGOIBKFGLIA ?? 0, ignoreEmpty: true);
			}
		}
		if (_data != null)
		{
			bool jLDANEKNAAH = _data.OAGMJOBOMEP != 2 && _data.OAGMJOBOMEP != 4 && _data.OAGMJOBOMEP != 6;
			bool jLDANEKNAAH2 = _data.OAGMJOBOMEP > 1 && _data.OAGMJOBOMEP != 4;
			HNPDKPBBNJF.EJIOKCJNFOL(_btnSkip, jLDANEKNAAH);
			HNPDKPBBNJF.EJIOKCJNFOL(_btnAllSkip, jLDANEKNAAH2);
		}
		else
		{
			if (_scene == null)
			{
				return;
			}
			FKDNMALGPJJ dataById = LKPKEOCIFAI.LJHBBHBCDBE.GetDataById(_scene.PGOIBKFGLIA, ignoreEmpty: true);
			if (dataById != null)
			{
				bool jLDANEKNAAH3 = dataById.OAGMJOBOMEP != 2;
				bool jLDANEKNAAH4 = dataById.OAGMJOBOMEP > 1;
				HNPDKPBBNJF.EJIOKCJNFOL(_btnSkip, jLDANEKNAAH3);
				HNPDKPBBNJF.EJIOKCJNFOL(_btnAllSkip, jLDANEKNAAH4);
			}
			else
			{
				AHBNJLPOPOA dataById2 = LKPKEOCIFAI.DFOBLFAIPFH.GetDataById(_scene.PGOIBKFGLIA, ignoreEmpty: true);
				if (dataById2 != null)
				{
					bool jLDANEKNAAH5 = dataById2.OAGMJOBOMEP != 2;
					bool jLDANEKNAAH6 = dataById2.OAGMJOBOMEP > 1;
					HNPDKPBBNJF.EJIOKCJNFOL(_btnSkip, jLDANEKNAAH5);
					HNPDKPBBNJF.EJIOKCJNFOL(_btnAllSkip, jLDANEKNAAH6);
				}
				else
				{
					HNPDKPBBNJF.EJIOKCJNFOL(_btnSkip, JLDANEKNAAH: true);
					HNPDKPBBNJF.EJIOKCJNFOL(_btnAllSkip, JLDANEKNAAH: false);
				}
			}
		}
		if (!readAvgConfig)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(_btnSkip, JLDANEKNAAH: true);
		}
	}

	public void DisableClick(float time, bool recover, Action callBack)
	{
		_003C_003Ec__DisplayClass19_0 obj = new _003C_003Ec__DisplayClass19_0();
		obj.recover = recover;
		obj._003C_003E4__this = this;
		obj.callBack = callBack;
		ClickDisabled = true;
		obj.window = FindWindow("AVGDisableClick");
		if (obj.window == null)
		{
			return;
		}
		_003C_003Ec__DisplayClass19_1 CS_0024_003C_003E8__locals14 = new _003C_003Ec__DisplayClass19_1();
		CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1 = obj;
		CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.window.MessageWindow.gameObject.SetActive(value: true);
		LuaBindingNew component = FindWindow(defaultWindowName).MessageWindow.gameObject.GetComponent<LuaBindingNew>();
		_btnShowLog = component.GMBACJEEACH<Button>("mBtn_ShowLog");
		_btnVisual = component.GMBACJEEACH<Button>("mBtn_Visual");
		_btnAutoPlay = component.GMBACJEEACH<Button>("mBtn_AutoPlay");
		_btnSkip = component.GMBACJEEACH<Button>("mBtn_Skip");
		_btnAllSkip = component.GMBACJEEACH<Button>("mBtn_AllSkip");
		CS_0024_003C_003E8__locals14.mTrans_Arrow = component.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		_btnShowLog.interactable = false;
		_btnVisual.interactable = false;
		_btnAutoPlay.interactable = false;
		_btnSkip.interactable = false;
		_btnAllSkip.interactable = false;
		CS_0024_003C_003E8__locals14.mTrans_Arrow.gameObject.SetActive(value: false);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(time, (object o) =>
		{
			CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.window.MessageWindow.gameObject.SetActive(value: false);
			if (CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.recover)
			{
				CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this._btnShowLog.interactable = true;
				CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this._btnVisual.interactable = true;
				CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this._btnAutoPlay.interactable = true;
				CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this._btnSkip.interactable = true;
				CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this._btnAllSkip.interactable = true;
				CS_0024_003C_003E8__locals14.mTrans_Arrow.gameObject.SetActive(value: true);
			}
			CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.ClickDisabled = false;
			CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.callBack?.Invoke();
		});
	}

	public void OnForceAutoPlay(bool forceAutoPlay)
	{
		_btnVisual?.gameObject.SetActive(!forceAutoPlay);
		_btnAutoPlay?.gameObject.SetActive(!forceAutoPlay);
	}

	public bool IsCurrent(string name)
	{
		return CurrentWindow.Name == name;
	}

	public bool IsActiveWindow(string name)
	{
		return ActiveWindows.ContainsKey(name);
	}

	private void InitWindows()
	{
		allWindows.Clear();
		foreach (KeyValuePair<string, IAdvMessageWindow> allWindow in UiMessageWindowManager.AllWindows)
		{
			AddWindowSub(allWindow.Value);
		}
		if (allWindows.Count <= 0)
		{
			Debug.LogError("No windows were found in the scene..");
		}
		foreach (KeyValuePair<string, AdvMessageWindow> allWindow2 in allWindows)
		{
			IAdvMessageWindow messageWindow = allWindow2.Value.MessageWindow;
			if (messageWindow.gameObject.activeSelf)
			{
				defaultActiveWindowNameList.Add(messageWindow.gameObject.name);
			}
		}
		isInit = true;
		foreach (KeyValuePair<string, AdvMessageWindow> allWindow3 in allWindows)
		{
			if (Application.isPlaying)
			{
				allWindow3.Value.MessageWindow.OnInit(this);
			}
		}
	}

	public void AddWindow(IAdvMessageWindow window)
	{
		AddWindowSub(window);
		if (Application.isPlaying)
		{
			window.OnInit(this);
		}
	}

	private void AddWindowSub(IAdvMessageWindow window)
	{
		string text = window.gameObject.name;
		if (allWindows.ContainsKey(text))
		{
			Debug.LogError(text + ". The same name already exists. Please change to a different name.");
		}
		else
		{
			allWindows.Add(text, new AdvMessageWindow(window));
		}
	}

	public void RemoveWindow(IAdvMessageWindow window)
	{
		string key = window.gameObject.name;
		if (AllWindows.ContainsKey(key))
		{
			AllWindows.Remove(window.gameObject.name);
		}
	}

	internal void EmbedWindow(IAdvMessageWindow window)
	{
		string key = window.gameObject.name;
		if (!AllWindows.ContainsKey(key))
		{
			AddWindow(window);
		}
		AllWindows.get_Item(key).MessageWindow = window;
	}

	internal void ChangeActiveWindows(List<string> names)
	{
		ActiveWindows.Clear();
		bool flag = false;
		foreach (string name in names)
		{
			if (!AllWindows.TryGetValue(name, out var value))
			{
				Debug.LogError(name + " is not found in message windows");
				continue;
			}
			if (!ActiveWindows.ContainsKey(name))
			{
				ActiveWindows.Add(name, value);
			}
			flag |= value.MessageWindow?.NeedHideDefaultTop ?? false;
		}
		CalllEventActiveWindows(flag);
	}

	private void CalllEventActiveWindows(bool needHideDefaultTop = false)
	{
		foreach (AdvMessageWindow value in AllWindows.Values)
		{
			value.ChangeActive(IsActiveWindow(value.Name), needHideDefaultTop);
		}
		OnChangeActiveWindows.Invoke(this);
	}

	internal void ChangeCurrentWindow(string name)
	{
		if (string.IsNullOrEmpty(name) || (CurrentWindow != null && CurrentWindow.Name == name))
		{
			return;
		}
		if (!ActiveWindows.TryGetValue(name, out var value))
		{
			if (!AllWindows.TryGetValue(name, out value))
			{
				name = DefaultActiveWindowNameList.get_Item(0);
				value = AllWindows.get_Item(name);
			}
			if (CurrentWindow != null)
			{
				ActiveWindows.Remove(CurrentWindow.Name);
			}
			ActiveWindows.Add(name, value);
			bool needHideDefaultTop = value.MessageWindow?.NeedHideDefaultTop ?? false;
			CalllEventActiveWindows(needHideDefaultTop);
		}
		LastWindow = CurrentWindow;
		CurrentWindow = value;
		if (LastWindow != null)
		{
			LastWindow.ChangeCurrent(isCurrent: false);
		}
		CurrentWindow.ChangeCurrent(isCurrent: true);
		OnChangeCurrentWindow.Invoke(this);
	}

	internal AdvMessageWindow FindWindow(string name)
	{
		AdvMessageWindow value = CurrentWindow;
		if (!string.IsNullOrEmpty(name) && !AllWindows.TryGetValue(name, out value))
		{
			Debug.LogError(name + "is not found in all message windows");
		}
		return value;
	}

	private void OnDestroy()
	{
		foreach (KeyValuePair<string, AdvMessageWindow> allWindow in allWindows)
		{
			allWindow.Value.Destroy();
		}
		allWindows.Clear();
	}

	internal void OnPageTextChange(AdvPage page, float textFadeTime)
	{
		CurrentWindow.PageTextChange(page, textFadeTime);
		OnTextChange.Invoke(this);
	}

	public virtual void OnClear()
	{
		if (DefaultActiveWindowNameList.Count <= 0)
		{
			return;
		}
		ChangeActiveWindows(DefaultActiveWindowNameList);
		ChangeCurrentWindow(DefaultActiveWindowNameList.get_Item(0));
		foreach (AdvMessageWindow value in AllWindows.Values)
		{
			value.Reset();
		}
		OnReset.Invoke(this);
	}

	public virtual void OnWrite(BinaryWriter writer)
	{
		writer.Write(0);
		writer.Write(ActiveWindows.Count);
		foreach (KeyValuePair<string, AdvMessageWindow> activeWindow in ActiveWindows)
		{
			writer.Write(activeWindow.Key);
			writer.DDMIGMGFADP(activeWindow.Value.WritePageData);
		}
		string value = ((CurrentWindow == null) ? "" : CurrentWindow.Name);
		writer.Write(value);
	}

	public virtual void OnRead(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num == 0)
		{
			List<string> list = new List<string>();
			int num2 = reader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				string item = reader.ReadString();
				byte[] bytes = reader.ReadBytes(reader.ReadInt32());
				list.Add(item);
				BinaryUtil.BinaryRead(bytes, FindWindow(item).ReadPageData);
			}
			string text = reader.ReadString();
			ChangeActiveWindows(list);
			ChangeCurrentWindow(text);
		}
		else
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
		}
	}
}
