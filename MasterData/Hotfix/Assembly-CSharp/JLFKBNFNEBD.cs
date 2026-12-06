using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using LogEngine;

public class JLFKBNFNEBD
{
	public enum CECPENCICKD
	{
		eNone,
		eBeginErr,
		eUnpackErr,
		eProcess,
		eFinish
	}

	public delegate void EDMHMEFOHJD(CECPENCICKD CLPIBAHMDDP, object DMLAAAJAFLL);

	[CompilerGenerated]
	private sealed class HKNCCIFOFMB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string targetPath;

		public Stream inStream;

		public EDMHMEFOHJD callback;

		private FastZip _003Czipfile2_003E5__2;

		private uint _003CfileNumInZip_003E5__3;

		private uint _003CcurFileNum_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0002: ldarg 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0002: ldarg 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public HKNCCIFOFMB(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				int length = targetPath.LastIndexOf("/");
				string text = targetPath.Substring(0, length);
				text = text.Replace("//", "/");
				FastZipEvents events = new FastZipEvents();
				_003Czipfile2_003E5__2 = new FastZip(events);
				if (!_003Czipfile2_003E5__2.BeginExtractZipSelf(inStream, text, ""))
				{
					LoggerHelper.Error("开始解压错误" + targetPath);
					_003Czipfile2_003E5__2.EndExtractZipSelf();
					if (callback != null)
					{
						callback(CECPENCICKD.eBeginErr, null);
					}
					return false;
				}
				_003CfileNumInZip_003E5__3 = _003Czipfile2_003E5__2.GetNumInZipFile();
				_003CcurFileNum_003E5__4 = 0u;
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003CcurFileNum_003E5__4 < _003CfileNumInZip_003E5__3)
			{
				if (!_003Czipfile2_003E5__2.ExtractZipSelf())
				{
					LoggerHelper.Error("解压错误" + targetPath);
					_003Czipfile2_003E5__2.EndExtractZipSelf();
					if (callback != null)
					{
						callback(CECPENCICKD.eUnpackErr, null);
					}
				}
				else
				{
					_003CcurFileNum_003E5__4++;
					if (_003CcurFileNum_003E5__4 < _003CfileNumInZip_003E5__3)
					{
						if (callback != null)
						{
							callback(CECPENCICKD.eProcess, (float)_003CcurFileNum_003E5__4 / (float)_003CfileNumInZip_003E5__3);
						}
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
				}
			}
			if (callback != null)
			{
				List<string> list = new List<string>();
				if (list != null)
				{
					for (int i = 0; i < _003CfileNumInZip_003E5__3; i++)
					{
						ZipEntry fileEntry = _003Czipfile2_003E5__2.GetFileEntry(i);
						if (fileEntry != null)
						{
							list.Add(fileEntry.Name);
						}
					}
				}
				callback(CECPENCICKD.eFinish, list);
			}
			_003Czipfile2_003E5__2.EndExtractZipSelf();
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

	public JLFKBNFNEBD()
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

	[IteratorStateMachine(typeof(HKNCCIFOFMB))]
	public static IEnumerator NGDKFMNEADC(Stream DJCKKBBONPH, string EJPGHAJGCPP, EDMHMEFOHJD JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HKNCCIFOFMB(0)
		{
			inStream = DJCKKBBONPH,
			targetPath = EJPGHAJGCPP,
			callback = JJKNCOLEFOO
		};
	}

	public static bool GJEBDLNDODK(Stream DJCKKBBONPH, string LHFOFCLMAGF, CompletedFileHandler AJJBAFKEIKG = null)
	{
		bool result = true;
		try
		{
			FastZipEvents fastZipEvents = new FastZipEvents();
			if (AJJBAFKEIKG != null)
			{
				fastZipEvents.CompletedFile = AJJBAFKEIKG;
			}
			new FastZip(fastZipEvents).ExtractZip(DJCKKBBONPH, LHFOFCLMAGF, string.Empty);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message);
			result = false;
		}
		return result;
	}

	public static bool GJEBDLNDODK(string POOEDICIFHC, string LHFOFCLMAGF, CompletedFileHandler AJJBAFKEIKG = null)
	{
		bool result = true;
		try
		{
			FastZipEvents fastZipEvents = new FastZipEvents();
			if (AJJBAFKEIKG != null)
			{
				fastZipEvents.CompletedFile = AJJBAFKEIKG;
			}
			new FastZip(fastZipEvents).ExtractZip(POOEDICIFHC, LHFOFCLMAGF, string.Empty);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message);
			result = false;
		}
		return result;
	}
}
