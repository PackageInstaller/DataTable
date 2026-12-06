using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvEngineStarter")]
public class AdvEngineStarter : MonoBehaviour
{
	public enum StrageType
	{
		Local,
		StreamingAssets,
		Server,
		StreamingAssetsAndLocalScenario,
		ServerAndLocalScenario,
		LocalAndServerScenario
	}

	[CompilerGenerated]
	private sealed class _003CLoadEngineAsync_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngineStarter _003C_003E4__this;

		public Action onFailed;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (long)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				}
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
				checked
				{
					_ = (long)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				}
			}
		}

		[DebuggerHidden]
		public _003CLoadEngineAsync_003Ed__43(int _003C_003E1__state)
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
			AdvEngineStarter advEngineStarter = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = advEngineStarter.LoadEngineAsyncSub(loadManifestFromCache: false, onFailed);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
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
	private sealed class _003CLoadEngineAsyncFromCacheManifest_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngineStarter _003C_003E4__this;

		public Action onFailed;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (ulong)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				}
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
				checked
				{
					_ = (ulong)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				}
			}
		}

		[DebuggerHidden]
		public _003CLoadEngineAsyncFromCacheManifest_003Ed__44(int _003C_003E1__state)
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
			AdvEngineStarter advEngineStarter = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = advEngineStarter.LoadEngineAsyncSub(loadManifestFromCache: true, onFailed);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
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
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public bool isFailed;

		public _003C_003Ec__DisplayClass45_0()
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

		internal void _003CLoadEngineAsyncSub_003Eb__0()
		{
			isFailed = true;
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadEngineAsyncSub_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngineStarter _003C_003E4__this;

		public bool loadManifestFromCache;

		private _003C_003Ec__DisplayClass45_0 _003C_003E8__1;

		public Action onFailed;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
				/*Error near IL_0003: Read out of bounds.*/;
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
				_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadEngineAsyncSub_003Ed__45(int _003C_003E1__state)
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
			AdvEngineStarter advEngineStarter = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E8__1 = new _003C_003Ec__DisplayClass45_0();
				advEngineStarter.IsLoadStart = true;
				_003C_003E8__1.isFailed = false;
				if (advEngineStarter.Strage != StrageType.Local)
				{
					_003C_003E2__current = advEngineStarter.LoadAssetBundleManifestAsync(loadManifestFromCache, () =>
					{
						_003C_003E8__1.isFailed = true;
					});
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0082;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0082;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0082:
				if (_003C_003E8__1.isFailed)
				{
					onFailed();
					break;
				}
				_003C_003E2__current = advEngineStarter.LoadEngineAsyncSub();
				_003C_003E1__state = 2;
				return true;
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
	private sealed class _003CLoadEngineAsyncSub_003Ed__46 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngineStarter _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF4*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF4*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadEngineAsyncSub_003Ed__46(int _003C_003E1__state)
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
			AdvEngineStarter advEngineStarter = _003C_003E4__this;
			StrageType strage;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (!string.IsNullOrEmpty(advEngineStarter.startScenario))
				{
					advEngineStarter.Engine.StartScenarioLabel = advEngineStarter.startScenario;
				}
				switch (advEngineStarter.Strage)
				{
				case StrageType.Local:
				case StrageType.LocalAndServerScenario:
					AssetFileManager.InitLoadTypeSetting(AssetFileManagerSettings.LoadType.Local);
					break;
				case StrageType.StreamingAssets:
				case StrageType.StreamingAssetsAndLocalScenario:
					AssetFileManager.InitLoadTypeSetting(AssetFileManagerSettings.LoadType.StreamingAssets);
					break;
				case StrageType.Server:
				case StrageType.ServerAndLocalScenario:
					AssetFileManager.InitLoadTypeSetting(AssetFileManagerSettings.LoadType.Server);
					break;
				default:
					UnityEngine.Debug.LogError("Unkonw Strage" + advEngineStarter.Strage);
					break;
				}
				bool flag = false;
				strage = advEngineStarter.Strage;
				if (strage != StrageType.Local && (uint)(strage - 3) > 1u)
				{
					flag = true;
				}
				if (!flag)
				{
					break;
				}
				if (advEngineStarter.UseChapter)
				{
					if (advEngineStarter.Engine.SystemSaveData.IsAutoSaveOnQuit)
					{
						UnityEngine.Debug.LogError("Check Off AdvEnigne SystemSaveData IsAutoSaveOnQuit\n「AdvEnigne SystemSaveData IsAutoSaveOnQuit」のチェックをオフにして起動してください\nチャプター機能を使う場合、追加シナリオをDLする前にシステムセーブデータを上書きされないように、アプリ終了・スリープでのオートセーブを無効にする必要があります");
						advEngineStarter.Engine.SystemSaveData.IsAutoSaveOnQuit = false;
					}
					_003C_003E2__current = advEngineStarter.LoadChaptersAsync(advEngineStarter.GetDynamicStrageRoot());
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = advEngineStarter.LoadScenariosAsync(advEngineStarter.GetDynamicStrageRoot());
				_003C_003E1__state = 2;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (advEngineStarter.Scenarios == null)
			{
				UnityEngine.Debug.LogError("Scenarios is Blank. Please set .scenarios Asset", advEngineStarter);
				return false;
			}
			strage = advEngineStarter.Strage;
			if (strage == StrageType.Local || strage == StrageType.LocalAndServerScenario)
			{
				advEngineStarter.Engine.BootFromExportData(advEngineStarter.Scenarios, advEngineStarter.RootResourceDir);
			}
			else
			{
				advEngineStarter.Engine.BootFromExportData(advEngineStarter.Scenarios, advEngineStarter.GetDynamicStrageRoot());
			}
			if (advEngineStarter.isAutomaticPlay)
			{
				advEngineStarter.StartEngine();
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
	private sealed class _003C_003Ec__DisplayClass48_0
	{
		public Action onFailed;

		public _003C_003Ec__DisplayClass48_0()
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

		internal void _003CLoadAssetBundleManifestAsync_003Eb__1()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF0*/;
		}

		internal void _003CLoadAssetBundleManifestAsync_003Eb__3()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF0*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAssetBundleManifestAsync_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action onFailed;

		public AdvEngineStarter _003C_003E4__this;

		public bool fromCache;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFB*/;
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
				/*Error near IL_0002: Unknown opcode: 0xFB*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadAssetBundleManifestAsync_003Ed__48(int _003C_003E1__state)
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
			AdvEngineStarter advEngineStarter = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003Ec__DisplayClass48_0 CS_0024_003C_003E8__locals1 = new _003C_003Ec__DisplayClass48_0();
				CS_0024_003C_003E8__locals1.onFailed = onFailed;
				if (advEngineStarter.Strage == StrageType.Local)
				{
					return false;
				}
				if (fromCache)
				{
					_003C_003E2__current = AssetFileManager.GetInstance().AssetBundleInfoManager.LoadCacheManifestAsync(advEngineStarter.GetDynamicStrageRoot(), AssetBundleHelper.RuntimeAssetBundleTarget().ToString(), () =>
					{
					}, () =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xF0*/;
					});
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = AssetFileManager.GetInstance().AssetBundleInfoManager.DownloadManifestAsync(advEngineStarter.GetDynamicStrageRoot(), AssetBundleHelper.RuntimeAssetBundleTarget().ToString(), () =>
				{
				}, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xF0*/;
				});
				_003C_003E1__state = 2;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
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
	private sealed class _003CLoadScenariosAsync_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngineStarter _003C_003E4__this;

		public string rootDir;

		private string _003Curl_003E5__2;

		private AssetFile _003Cfile_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (nuint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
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
				_ = (nuint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadScenariosAsync_003Ed__49(int _003C_003E1__state)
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
			AdvEngineStarter advEngineStarter = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Curl_003E5__2 = advEngineStarter.ToScenariosFilePath(rootDir);
				_003Cfile_003E5__3 = AssetFileManager.Load(_003Curl_003E5__2, advEngineStarter);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003Cfile_003E5__3.IsLoadEnd)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			AdvImportScenarios advImportScenarios = _003Cfile_003E5__3.UnityObject as AdvImportScenarios;
			if (advImportScenarios == null)
			{
				UnityEngine.Debug.LogError(_003Curl_003E5__2 + " is  not scenario file");
				return false;
			}
			advEngineStarter.Scenarios = advImportScenarios;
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
	private sealed class _003CLoadChaptersAsync_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngineStarter _003C_003E4__this;

		public string rootDir;

		private AdvImportScenarios _003Cscenarios_003E5__2;

		private List<string>.Enumerator _003C_003E7__wrap2;

		private string _003Curl_003E5__4;

		private AssetFile _003Cfile_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE6*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE6*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadChaptersAsync_003Ed__51(int _003C_003E1__state)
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

		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = _003C_003E1__state;
				AdvEngineStarter advEngineStarter = _003C_003E4__this;
				if (num == 0)
				{
					_003C_003E1__state = -1;
					_003Cscenarios_003E5__2 = ScriptableObject.CreateInstance<AdvImportScenarios>();
					_003C_003E7__wrap2 = advEngineStarter.ChapterNames.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0115;
				}
				if (num == 1)
				{
					_003C_003E1__state = -3;
					goto IL_00b4;
				}
				result = false;
				goto end_IL_0000;
				IL_00b4:
				if (!_003Cfile_003E5__5.IsLoadEnd)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					result = true;
				}
				else
				{
					AdvChapterData chapterData = _003Cfile_003E5__5.UnityObject as AdvChapterData;
					if (!(_003Cscenarios_003E5__2 == null))
					{
						_003Cscenarios_003E5__2.AddChapter(chapterData);
						_003Curl_003E5__4 = null;
						_003Cfile_003E5__5 = null;
						goto IL_0115;
					}
					UnityEngine.Debug.LogError(_003Curl_003E5__4 + " is  not scenario file");
					result = false;
					_003C_003Em__Finally1();
				}
				goto end_IL_0000;
				IL_0115:
				if (_003C_003E7__wrap2.MoveNext())
				{
					string current = _003C_003E7__wrap2.Current;
					_003Curl_003E5__4 = FilePathUtil.Combine(rootDir, current) + ".chapter.asset";
					_003Cfile_003E5__5 = AssetFileManager.Load(_003Curl_003E5__4, advEngineStarter);
					goto IL_00b4;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap2 = default;
				advEngineStarter.Scenarios = _003Cscenarios_003E5__2;
				result = false;
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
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

	[CompilerGenerated]
	private sealed class _003CCoPlayEngine_003Ed__53 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngineStarter _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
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
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			}
		}

		[DebuggerHidden]
		public _003CCoPlayEngine_003Ed__53(int _003C_003E1__state)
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
			AdvEngineStarter advEngineStarter = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (advEngineStarter.Engine.IsWaitBootLoading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (string.IsNullOrEmpty(advEngineStarter.startScenario))
			{
				advEngineStarter.Engine.StartGame();
			}
			else
			{
				advEngineStarter.Engine.StartGame(advEngineStarter.startScenario);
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

	[SerializeField]
	private bool isLoadOnAwake = true;

	[SerializeField]
	private bool isAutomaticPlay;

	[SerializeField]
	private string startScenario = "";

	[SerializeField]
	private AdvEngine engine;

	[SerializeField]
	private StrageType strageType;

	[SerializeField]
	private AdvImportScenarios scenarios;

	[SerializeField]
	private string rootResourceDir;

	[SerializeField]
	private string serverUrl;

	[SerializeField]
	private string scenariosName;

	[SerializeField]
	private bool useChapter;

	[SerializeField]
	private List<string> chapterNames = new List<string>();

	public AdvEngine Engine => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	public StrageType Strage
	{
		get
		{
			return strageType;
		}
		set
		{
			strageType = value;
		}
	}

	public AdvImportScenarios Scenarios
	{
		get
		{
			return scenarios;
		}
		set
		{
			scenarios = value;
		}
	}

	public string RootResourceDir
	{
		get
		{
			return rootResourceDir;
		}
		set
		{
			rootResourceDir = value;
		}
	}

	public string ServerUrl
	{
		get
		{
			return serverUrl;
		}
		set
		{
			serverUrl = value;
		}
	}

	public string ScenariosName
	{
		get
		{
			return scenariosName;
		}
		set
		{
			scenariosName = value;
		}
	}

	public bool UseChapter
	{
		get
		{
			return useChapter;
		}
		set
		{
			useChapter = value;
		}
	}

	public List<string> ChapterNames => chapterNames;

	public bool IsLoadStart { get; set; }

	public bool IsLoadErrorOnAwake { get; set; }

	private void Awake()
	{
		if (isLoadOnAwake)
		{
			StartCoroutine(LoadEngineAsync(() =>
			{
				IsLoadErrorOnAwake = true;
			}));
		}
	}

	[IteratorStateMachine(typeof(_003CLoadEngineAsync_003Ed__43))]
	public IEnumerator LoadEngineAsync(Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadEngineAsync_003Ed__43(0)
		{
			_003C_003E4__this = this,
			onFailed = onFailed
		};
	}

	[IteratorStateMachine(typeof(_003CLoadEngineAsyncFromCacheManifest_003Ed__44))]
	public IEnumerator LoadEngineAsyncFromCacheManifest(Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadEngineAsyncFromCacheManifest_003Ed__44(0)
		{
			_003C_003E4__this = this,
			onFailed = onFailed
		};
	}

	[IteratorStateMachine(typeof(_003CLoadEngineAsyncSub_003Ed__45))]
	private IEnumerator LoadEngineAsyncSub(bool loadManifestFromCache, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadEngineAsyncSub_003Ed__45(0)
		{
			_003C_003E4__this = this,
			loadManifestFromCache = loadManifestFromCache,
			onFailed = onFailed
		};
	}

	[IteratorStateMachine(typeof(_003CLoadEngineAsyncSub_003Ed__46))]
	private IEnumerator LoadEngineAsyncSub()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadEngineAsyncSub_003Ed__46(0)
		{
			_003C_003E4__this = this
		};
	}

	private string GetDynamicStrageRoot()
	{
		switch (Strage)
		{
		case StrageType.Server:
		case StrageType.ServerAndLocalScenario:
		case StrageType.LocalAndServerScenario:
			return FilePathUtil.Combine(ServerUrl, AssetBundleHelper.RuntimeAssetBundleTarget().ToString());
		case StrageType.StreamingAssets:
		case StrageType.StreamingAssetsAndLocalScenario:
			return FilePathUtil.ToStreamingAssetsPath(FilePathUtil.Combine(RootResourceDir, AssetBundleHelper.RuntimeAssetBundleTarget().ToString()));
		default:
			UnityEngine.Debug.LogError("UnDefine");
			return "";
		}
	}

	[IteratorStateMachine(typeof(_003CLoadAssetBundleManifestAsync_003Ed__48))]
	private IEnumerator LoadAssetBundleManifestAsync(bool fromCache, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAssetBundleManifestAsync_003Ed__48(0)
		{
			_003C_003E4__this = this,
			fromCache = fromCache,
			onFailed = onFailed
		};
	}

	[IteratorStateMachine(typeof(_003CLoadScenariosAsync_003Ed__49))]
	private IEnumerator LoadScenariosAsync(string rootDir)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadScenariosAsync_003Ed__49(0)
		{
			_003C_003E4__this = this,
			rootDir = rootDir
		};
	}

	private string ToScenariosFilePath(string rootDir)
	{
		string text = ScenariosName;
		if (string.IsNullOrEmpty(text))
		{
			text = RootResourceDir + ".scenarios.asset";
		}
		return FilePathUtil.Combine(rootDir, text);
	}

	[IteratorStateMachine(typeof(_003CLoadChaptersAsync_003Ed__51))]
	private IEnumerator LoadChaptersAsync(string rootDir)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadChaptersAsync_003Ed__51(0)
		{
			_003C_003E4__this = this,
			rootDir = rootDir
		};
	}

	public void StartEngine()
	{
		StartCoroutine(CoPlayEngine());
	}

	[IteratorStateMachine(typeof(_003CCoPlayEngine_003Ed__53))]
	private IEnumerator CoPlayEngine()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoPlayEngine_003Ed__53(0)
		{
			_003C_003E4__this = this
		};
	}
}
