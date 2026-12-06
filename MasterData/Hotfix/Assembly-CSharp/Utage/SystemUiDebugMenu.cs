using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/System UI/SystemUiDebugMenu")]
public class SystemUiDebugMenu : MonoBehaviour
{
	private enum Mode
	{
		Hide,
		Info,
		Log,
		Memu,
		Max
	}

	[CompilerGenerated]
	private sealed class _003CCoUpdateInfo_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SystemUiDebugMenu _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public _003CCoUpdateInfo_003Ed__19(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			SystemUiDebugMenu systemUiDebugMenu = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
				systemUiDebugMenu.buttonViewRoot.SetActive(value: true);
				systemUiDebugMenu.buttonText.Key = SystemText.DebugInfo.ToString();
				systemUiDebugMenu.debugInfo.SetActive(value: true);
			}
			systemUiDebugMenu.debugInfoText.text = DebugPrint.GetDebugString();
			_003C_003E2__current = null;
			_003C_003E1__state = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoUpdateLog_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SystemUiDebugMenu _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public _003CCoUpdateLog_003Ed__20(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			SystemUiDebugMenu systemUiDebugMenu = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			systemUiDebugMenu.buttonViewRoot.SetActive(value: true);
			systemUiDebugMenu.buttonText.Key = SystemText.DebugLog.ToString();
			systemUiDebugMenu.debugLog.SetActive(value: true);
			if (systemUiDebugMenu.autoUpdateLogText)
			{
				systemUiDebugMenu.debugLogText.text += DebugPrint.GetLogString();
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoUpdateMenu_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SystemUiDebugMenu _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
			}
		}

		[DebuggerHidden]
		public _003CCoUpdateMenu_003Ed__21(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			SystemUiDebugMenu systemUiDebugMenu = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			systemUiDebugMenu.buttonViewRoot.SetActive(value: true);
			systemUiDebugMenu.buttonText.Key = SystemText.DebugMenu.ToString();
			systemUiDebugMenu.rootDebugMenu.SetActive(value: true);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private GameObject buttonRoot;

	[SerializeField]
	private GameObject buttonViewRoot;

	[SerializeField]
	private UguiLocalize buttonText;

	[SerializeField]
	private GameObject debugInfo;

	[SerializeField]
	private Text debugInfoText;

	[SerializeField]
	private GameObject debugLog;

	[SerializeField]
	private Text debugLogText;

	[SerializeField]
	private bool autoUpdateLogText = true;

	[SerializeField]
	private GameObject rootDebugMenu;

	[SerializeField]
	private GameObject targetDeleteAllSaveData;

	[SerializeField]
	private bool enabeReleaseBuild;

	private Mode currentMode;

	private bool Ignore
	{
		get
		{
			if (!enabeReleaseBuild)
			{
				return !UnityEngine.Debug.isDebugBuild;
			}
			return false;
		}
	}

	private void Start()
	{
		if (Ignore)
		{
			buttonRoot.SetActive(value: false);
		}
		ClearAll();
		ChangeMode(currentMode);
	}

	public void OnClickSwitchButton()
	{
		if (!Ignore)
		{
			ChangeMode(currentMode + 1);
		}
	}

	private void ChangeMode(Mode mode)
	{
		if (currentMode != mode)
		{
			if (mode >= Mode.Max)
			{
				mode = Mode.Hide;
			}
			currentMode = mode;
			ClearAll();
			StopAllCoroutines();
			switch (currentMode)
			{
			case Mode.Info:
				StartCoroutine(CoUpdateInfo());
				break;
			case Mode.Log:
				StartCoroutine(CoUpdateLog());
				break;
			case Mode.Memu:
				StartCoroutine(CoUpdateMenu());
				break;
			case Mode.Hide:
				break;
			}
		}
	}

	private void ClearAll()
	{
		buttonViewRoot.SetActive(value: false);
		debugInfo.SetActive(value: false);
		debugLog.SetActive(value: false);
		rootDebugMenu.SetActive(value: false);
	}

	[IteratorStateMachine(typeof(_003CCoUpdateInfo_003Ed__19))]
	private IEnumerator CoUpdateInfo()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoUpdateInfo_003Ed__19(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CCoUpdateLog_003Ed__20))]
	private IEnumerator CoUpdateLog()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoUpdateLog_003Ed__20(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CCoUpdateMenu_003Ed__21))]
	private IEnumerator CoUpdateMenu()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoUpdateMenu_003Ed__21(0)
		{
			_003C_003E4__this = this
		};
	}

	public void OnClickDeleteAllSaveDataAndQuit()
	{
		LHNGKALMHLN.KCKMMCFDMMA(targetDeleteAllSaveData, "OnDeleteAllSaveDataAndQuit");
		PlayerPrefs.DeleteAll();
		Application.Quit();
	}

	public void OnClickDeleteAllCacheFiles()
	{
		AssetFileManager.GetInstance().AssetBundleInfoManager.DeleteAllCache();
	}

	public void OnClickChangeLanguage()
	{
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		if (!(instance == null) && instance.Languages.Count >= 1)
		{
			int num = instance.Languages.IndexOf(instance.CurrentLanguage);
			instance.CurrentLanguage = instance.Languages.get_Item((num + 1) % instance.Languages.Count);
		}
	}

	public void ChangeLanguage(string language)
	{
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		if (!(instance == null) && instance.Languages.Count >= 1)
		{
			instance.CurrentLanguage = language;
		}
	}

	public void ChangeVoiceLanguage(string language)
	{
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		if (!(instance == null))
		{
			instance.VoiceLanguage = language;
		}
	}

	public void ResetVoiceLanguage()
	{
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		if (!(instance == null))
		{
			instance.VoiceLanguage = "";
		}
	}
}
