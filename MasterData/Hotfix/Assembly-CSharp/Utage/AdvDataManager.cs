using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvDataManager ")]
public class AdvDataManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoBootInitScenariodData_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvDataManager _003C_003E4__this;

		private int _003CcountScenario_003E5__2;

		private Dictionary<string, AdvScenarioData>.ValueCollection.Enumerator _003C_003E7__wrap2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0004: Stack underflow*/ > checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0004: Stack underflow*/ > checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoBootInitScenariodData_003Ed__27(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
		}

		private unsafe bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				AdvDataManager CS_0024_003C_003E8__locals6 = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (CS_0024_003C_003E8__locals6.settingDataManager.ImportedScenarios != null)
					{
						CS_0024_003C_003E8__locals6.settingDataManager.ImportedScenarios.Chapters.ForEach((AdvChapterData x) =>
						{
							//IL_0004: Invalid comparison between Unknown and I4
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((int)/*Error near IL_0009: Stack underflow*/ >= checked((int)unchecked((uint)(*(short*)(nint)/*Error near IL_0003: Stack underflow*/))))
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0009: Unknown opcode: 0xC8*/;
						});
					}
					_003CcountScenario_003E5__2 = 0;
					_003C_003E7__wrap2 = CS_0024_003C_003E8__locals6.scenarioDataTbl.Values.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap2.MoveNext())
				{
					_003C_003E7__wrap2.Current.Init(CS_0024_003C_003E8__locals6.settingDataManager);
					int num2 = _003CcountScenario_003E5__2 + 1;
					_003CcountScenario_003E5__2 = num2;
					if (_003CcountScenario_003E5__2 >= CS_0024_003C_003E8__locals6.MaxSenarioCountOnInitAsync)
					{
						_003CcountScenario_003E5__2 = 0;
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap2 = default;
				CS_0024_003C_003E8__locals6.StartBackGroundDownloadResource();
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private bool isBackGroundDownload = true;

	[SerializeField]
	private int maxSenarioCountOnInitAsync = 1;

	[SerializeField]
	private bool legacyAutoChangeSoundExt;

	private AdvSettingDataManager settingDataManager = new AdvSettingDataManager();

	private Dictionary<string, AdvScenarioData> scenarioDataTbl = new Dictionary<string, AdvScenarioData>();

	private AdvMacroManager macroManager = new AdvMacroManager();

	public bool IsBackGroundDownload
	{
		get
		{
			return isBackGroundDownload;
		}
		set
		{
			isBackGroundDownload = value;
		}
	}

	public int MaxSenarioCountOnInitAsync
	{
		get
		{
			return maxSenarioCountOnInitAsync;
		}
		set
		{
			maxSenarioCountOnInitAsync = value;
		}
	}

	public bool LegacyAutoChangeSoundExt
	{
		get
		{
			return legacyAutoChangeSoundExt;
		}
		set
		{
			legacyAutoChangeSoundExt = value;
		}
	}

	public AdvSettingDataManager SettingDataManager => settingDataManager;

	public Dictionary<string, AdvScenarioData> ScenarioDataTbl => scenarioDataTbl;

	public bool IsReadySettingData => settingDataManager != null;

	public AdvMacroManager MacroManager => macroManager;

	public virtual void BootInit(string rootDirResource)
	{
		settingDataManager.BootInit(rootDirResource, this);
	}

	public virtual void BootInitScenario(bool async)
	{
		if (async)
		{
			StartCoroutine(CoBootInitScenariodData());
			return;
		}
		BootInitScenariodData();
		StartBackGroundDownloadResource();
	}

	public virtual void BootInitChapter(AdvChapterData chapter)
	{
		chapter.BootInit(SettingDataManager);
		Dictionary<string, AdvScenarioData> dictionary = new Dictionary<string, AdvScenarioData>();
		chapter.AddScenario(dictionary);
		foreach (KeyValuePair<string, AdvScenarioData> item in dictionary)
		{
			scenarioDataTbl.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<string, AdvScenarioData> item2 in dictionary)
		{
			item2.Value.Init(settingDataManager);
		}
	}

	public unsafe virtual void BootInitScenariodData()
	{
		if (settingDataManager.ImportedScenarios != null)
		{
			settingDataManager.ImportedScenarios.Chapters.ForEach((AdvChapterData x) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0009: Stack underflow*/ >= checked((int)unchecked((uint)(*(short*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0009: Unknown opcode: 0xC8*/;
			});
		}
		foreach (AdvScenarioData value in scenarioDataTbl.Values)
		{
			value.Init(settingDataManager);
		}
	}

	[IteratorStateMachine(typeof(_003CCoBootInitScenariodData_003Ed__27))]
	public virtual IEnumerator CoBootInitScenariodData()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoBootInitScenariodData_003Ed__27(0)
		{
			_003C_003E4__this = this
		};
	}

	public virtual void StartBackGroundDownloadResource()
	{
		if (isBackGroundDownload)
		{
			DownloadAll();
		}
	}

	public virtual HashSet<AssetFile> GetAllFileSet()
	{
		HashSet<AssetFile> hashSet = new HashSet<AssetFile>();
		foreach (AdvScenarioData value in scenarioDataTbl.Values)
		{
			value.AddToFileSet(hashSet);
		}
		return hashSet;
	}

	public virtual void DownloadAll()
	{
		foreach (AdvScenarioData value in scenarioDataTbl.Values)
		{
			value.Download(this);
		}
		SettingDataManager.DownloadAll();
	}

	public virtual void DownloadAllFileUsed()
	{
		foreach (AdvScenarioData value in scenarioDataTbl.Values)
		{
			value.Download(this);
		}
	}

	public virtual bool IsLoadEndScenarioLabel(AdvScenarioJumpData jumpData)
	{
		return IsLoadEndScenarioLabel(jumpData.ToLabel);
	}

	public virtual bool IsLoadEndScenarioLabel(string label)
	{
		AdvScenarioData advScenarioData = FindScenarioData(label);
		if (advScenarioData != null)
		{
			return true;
		}
		UnityEngine.Debug.LogError(LanguageAdvErrorMsg.LocalizeTextFormat(AdvErrorMsg.NotFoundScnarioLabel, label));
		return false;
	}

	public virtual AdvScenarioData FindScenarioData(string label)
	{
		foreach (AdvScenarioData value in scenarioDataTbl.Values)
		{
			if (value.IsContainsScenarioLabel(label))
			{
				return value;
			}
		}
		return null;
	}

	public virtual AdvScenarioLabelData FindScenarioLabelData(string scenarioLabel)
	{
		foreach (AdvScenarioData value in scenarioDataTbl.Values)
		{
			AdvScenarioLabelData advScenarioLabelData = value.FindScenarioLabelData(scenarioLabel);
			if (advScenarioLabelData != null)
			{
				return advScenarioLabelData;
			}
		}
		return null;
	}

	public virtual AdvScenarioLabelData NextScenarioLabelData(string scenarioLabel)
	{
		foreach (AdvScenarioData value in scenarioDataTbl.Values)
		{
			AdvScenarioLabelData advScenarioLabelData = value.FindNextScenarioLabelData(scenarioLabel);
			if (advScenarioLabelData != null)
			{
				return advScenarioLabelData;
			}
		}
		return null;
	}

	public virtual void SetSubroutineRetunInfo(string scenarioLabel, int subroutineCommandIndex, SubRoutineInfo info)
	{
		foreach (AdvScenarioData value in scenarioDataTbl.Values)
		{
			AdvScenarioLabelData advScenarioLabelData = value.FindScenarioLabelData(scenarioLabel);
			if (advScenarioLabelData != null)
			{
				if (!advScenarioLabelData.TrySetSubroutineRetunInfo(subroutineCommandIndex, info))
				{
					AdvScenarioLabelData advScenarioLabelData2 = NextScenarioLabelData(scenarioLabel);
					info.ReturnLabel = advScenarioLabelData2.ScenarioLabel;
					info.ReturnPageNo = 0;
					info.ReturnCommand = null;
				}
				break;
			}
		}
	}

	public virtual HashSet<AssetFile> MakePreloadFileList(string scenarioLabel, int page, int maxFilePreload, int preloadDeep)
	{
		foreach (AdvScenarioData value in scenarioDataTbl.Values)
		{
			if (value.IsContainsScenarioLabel(scenarioLabel))
			{
				return value.FindScenarioLabelData(scenarioLabel)?.MakePreloadFileListSub(this, page, maxFilePreload, preloadDeep);
			}
		}
		return null;
	}
}
