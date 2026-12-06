using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using CriWare;
using LogEngine;
using UnityEngine;

namespace Utage;

public class Adx2AssetFile : AssetFileBase
{
	[CompilerGenerated]
	private sealed class _003CLoadAsync_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Adx2AssetFile _003C_003E4__this;

		public Action onComplete;

		private CriAtomCueSheet _003Csheet_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				throw checked((ulong)/*Error near IL_0003: Stack underflow*/);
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
				throw checked((ulong)/*Error near IL_0003: Stack underflow*/);
			}
		}

		[DebuggerHidden]
		public _003CLoadAsync_003Ed__21(int _003C_003E1__state)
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
			Adx2AssetFile adx2AssetFile = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_00f7;
			}
			_003C_003E1__state = -1;
			if (CriAtom.GetCueSheet(adx2AssetFile.CueSheet) == null)
			{
				string text = ((adx2AssetFile.Dir == "Voice") ? CriWareAudioController.POCDNCEIBAI() : string.Empty);
				string text2 = (MFOJJCADFLK.FNGCCMMKDEK(text) ? adx2AssetFile.Dir : (adx2AssetFile.Dir + "/" + text));
				string dCBMCEFFOAN = text;
				string text3 = ABJOBFFEDIH.KMBLLHONBBA(text2, adx2AssetFile.CueSheet, dCBMCEFFOAN);
				string awbFile = ABJOBFFEDIH.IHKKOLBCFLJ(text2, adx2AssetFile.CueSheet, dCBMCEFFOAN, GCKPICGHAPN: true);
				if (!string.IsNullOrEmpty(text3))
				{
					_003Csheet_003E5__2 = null;
					_003Csheet_003E5__2 = CriAtom.AddCueSheetAsync(adx2AssetFile.CueSheet, text3, awbFile);
					if (!m_LoadedSheet.Contains(adx2AssetFile.CueSheet))
					{
						m_LoadedSheet.Add(adx2AssetFile.CueSheet);
					}
					goto IL_00f7;
				}
				LoggerHelper.Error("[CriWare Audio] CueSheet 文件不存在！");
			}
			goto IL_013a;
			IL_013a:
			adx2AssetFile.IsLoadEnd = true;
			if (onComplete != null)
			{
				onComplete();
			}
			return false;
			IL_00f7:
			if (_003Csheet_003E5__2.loaderStatus == CriAtomExAcbLoader.Status.Loading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			_003Csheet_003E5__2.acb?.Decrypt(7152097263845921uL, 0uL);
			_003Csheet_003E5__2 = null;
			goto IL_013a;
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

	private static List<string> m_LoadedSheet = new List<string>();

	private string[] cueSheets = new string[2];

	private string[] cueNames = new string[2];

	public Adx2LeForUtage Adx2LeForUtage { get; protected set; }

	public string Dir { get; protected set; }

	public string CueSheet
	{
		get
		{
			string text = "";
			text = ((!string.IsNullOrEmpty(cueSheets[1])) ? cueSheets[Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD] : cueSheets[0]);
			if (Dir != "Voice")
			{
				return text;
			}
			return text + "_" + CriWareAudioController.POCDNCEIBAI();
		}
	}

	public string CueName
	{
		get
		{
			if (string.IsNullOrEmpty(cueNames[1]))
			{
				return cueNames[0];
			}
			return cueNames[Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD];
		}
	}

	public IAssetFileSoundSettingData SoundSetting { get; protected set; }

	public Adx2AssetFile(AssetFileManager mangager, AssetFileInfo fileInfo, IAssetFileSettingData settingData, Adx2LeForUtage adx2LeForUtage)
		: base(mangager, fileInfo, settingData)
	{
		Adx2LeForUtage = adx2LeForUtage;
		cueNames[0] = FilePathUtil.GetFileNameWithoutExtension(FileName);
		SoundSetting = settingData as IAssetFileSoundSettingData;
		if (SoundSetting.RowData != null)
		{
			if (SoundSetting.RowData.Grid.ContainsColumn(AdvColumnName.Voice1.ToString()))
			{
				Dir = "Voice";
				for (int i = 0; i < 2; i++)
				{
					int num = settingData.RowData.ParseCellOptional("Voice" + ((i == 0) ? "" : "1"), 0);
					if (num == 0)
					{
						continue;
					}
					PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(num);
					if (dataById != null)
					{
						string[] array = dataById.OALBLBHCHJH.Split('/');
						if (array.Length == 2)
						{
							cueSheets[i] = array[0];
							cueNames[i] = array[1];
						}
						else
						{
							UnityEngine.Debug.LogError($"{num}的audio_name有误，请检查静态表！！");
						}
					}
					else
					{
						UnityEngine.Debug.LogError($"找不到有效的voiceId({num})，请检查静态表！！");
					}
				}
			}
			else
			{
				Dir = settingData.RowData.ParseCellOptional("Dir", Adx2LeForUtage.DefaultDir);
				cueSheets[0] = settingData.RowData.ParseCellOptional("CueSheet", Adx2LeForUtage.DefaultQueSheet);
			}
		}
		else
		{
			cueSheets[0] = Adx2LeForUtage.DefaultQueSheet;
		}
	}

	public override bool CheckCacheOrLocal()
	{
		return true;
	}

	[IteratorStateMachine(typeof(_003CLoadAsync_003Ed__21))]
	public override IEnumerator LoadAsync(Action onComplete, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAsync_003Ed__21(0)
		{
			_003C_003E4__this = this,
			onComplete = onComplete
		};
	}

	public override void Unload(bool all = false)
	{
		IsLoadEnd = false;
		if (!all)
		{
			return;
		}
		foreach (string item in m_LoadedSheet)
		{
			CriAtom.RemoveCueSheet(item);
		}
	}
}
