using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;
using Ionic.Zip;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

public class DownloadSys : global::MMAJNENNFBA<DownloadSys>
{
	[CompilerGenerated]
	private sealed class JBBPGNENIIC
	{
		public string zipFileName;

		public string desPath;

		public bool bIsLongPath;

		public string tempPath;

		public DownloadSys _003C_003E4__this;

		public string tempZipFileName;

		public long uncompressedSize;

		internal void JALHNBAFFOI(object _003Cp0_003E)
		{
			ZipFile zipFile = new ZipFile(zipFileName);
			foreach (string entryFileName in zipFile.EntryFileNames)
			{
				if ((desPath + "/" + entryFileName).Length > 240)
				{
					bIsLongPath = true;
					break;
				}
			}
			zipFile.Dispose();
			if (zipFileName.Length > 240)
			{
				bIsLongPath = true;
			}
			if (bIsLongPath)
			{
				string fileName = Path.GetFileName(zipFileName);
				string text = zipFileName.Substring(0, 2);
				tempPath = text + "/gftemp";
				bIsLongPath = true;
				_003C_003E4__this.JAGACLFBGJC = tempPath;
				if (!Directory.Exists(tempPath))
				{
					Directory.CreateDirectory(tempPath);
				}
				tempZipFileName = _003C_003E4__this.JAGACLFBGJC + "/" + fileName;
				new FileInfo("\\\\?\\" + zipFileName).CopyTo("\\\\?\\" + tempZipFileName, overwrite: true);
			}
			string[] array;
			using (ZipFile zipFile2 = new ZipFile(tempZipFileName))
			{
				foreach (ZipEntry item in zipFile2)
				{
					uncompressedSize += item.UncompressedSize;
				}
				zipFile2.ExtractProgress += _003C_003E4__this.GPLPDGOJGLH;
				zipFile2.ExtractAll(tempPath, ExtractExistingFileAction.OverwriteSilently);
				zipFile2.Dispose();
				array = zipFile2.EntryFileNames.ToArray();
			}
			if (bIsLongPath)
			{
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					string iMJEPJKHLDA = tempPath + "/" + text2;
					string iHGGDAAAJIO = desPath + "/" + text2;
					KBEBLHEANKM.NPLHDJANGAI(iMJEPJKHLDA, iHGGDAAAJIO);
				}
			}
			string lJOKKHADJFE = zipFileName.Replace(_003C_003E4__this.EJAIDKNCGKN, "");
			lock (EEIGLOEJKJM)
			{
				Singleton<ResUpdateSys>.Instance.CCGIHMIOHHI(lJOKKHADJFE, array, NEKKDAPIFPA.eVerState_UnPackOK);
				_003C_003E4__this.MLPHCIBFJFO++;
				_003C_003E4__this.KPHDOCPJMDI--;
				KBEBLHEANKM.MJDJGCKFIPP(tempZipFileName);
				_003C_003E4__this.BACHHELMNHL.Add(tempZipFileName, uncompressedSize);
			}
		}

		public JBBPGNENIIC()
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
	private sealed class LLEADPNNEDH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DownloadSys _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF7*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF7*/;
			}
		}

		[DebuggerHidden]
		public LLEADPNNEDH(int _003C_003E1__state)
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
			DownloadSys downloadSys = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(1f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				downloadSys.NIDOCEKFLMI = true;
				if (Singleton<ResUpdateSys>.Instance.FGNFKLDIGFC)
				{
					Singleton<ResUpdateSys>.Instance.GECIMDDILEI();
				}
				downloadSys.JJNPEHCNEOG();
				downloadSys.BOCONNJIEEL();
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
	private sealed class MGKKIKBGFKG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DownloadSys _003C_003E4__this;

		public string fileName;

		private string _003CsrcPath_003E5__2;

		private string _003CoutPath_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFA*/;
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
				/*Error near IL_0002: Unknown opcode: 0xFA*/;
			}
		}

		[DebuggerHidden]
		public MGKKIKBGFKG(int _003C_003E1__state)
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
			DownloadSys downloadSys = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (downloadSys.MKEIIHADKNJ == null)
				{
					downloadSys.MKEIIHADKNJ = new List<string>();
				}
				downloadSys.MKEIIHADKNJ.Add(fileName);
				downloadSys.EJAIDKNCGKN = FFHMEDHDOCG.AFCJHBHEIOE();
				string text = fileName;
				_003CsrcPath_003E5__2 = downloadSys.EJAIDKNCGKN + text;
				_003CsrcPath_003E5__2 = _003CsrcPath_003E5__2.Replace("//", "/");
				int length = text.LastIndexOf("/");
				string text2 = text.Substring(0, length);
				_003CoutPath_003E5__3 = downloadSys.EJAIDKNCGKN + text2;
				_003CoutPath_003E5__3 = _003CoutPath_003E5__3.Replace("//", "/");
				goto IL_00e9;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_00e9;
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_00e9:
				if (downloadSys.KPHDOCPJMDI >= NGIDKBJOHAH)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				downloadSys.KPHDOCPJMDI++;
				downloadSys.EPKOCMOFBNP(_003CsrcPath_003E5__2, _003CoutPath_003E5__3);
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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
	private sealed class PCIMBGDHMLF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DownloadSys _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)unchecked((nint)(nuint)/*Error near IL_0003: Stack underflow*/)))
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
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)unchecked((nint)(nuint)/*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public PCIMBGDHMLF(int _003C_003E1__state)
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
			DownloadSys downloadSys = _003C_003E4__this;
			string text;
			string text2;
			int length;
			string text3;
			string text4;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				downloadSys.EJAIDKNCGKN = FFHMEDHDOCG.AFCJHBHEIOE();
				downloadSys.AMFCHNLNGON = downloadSys.JHNPGCBNIAD.Count;
				downloadSys.CKAMNPPMJMB = downloadSys.AMFCHNLNGON;
				downloadSys.MLPHCIBFJFO = 0;
				downloadSys.KEAAANMKFEO = 0L;
				downloadSys.EMAAHJCEDOE = downloadSys.JHNPGCBNIAD.get_Item(0);
				downloadSys.MKEIIHADKNJ?.Clear();
				downloadSys.GJEHMEKMBEO();
				goto IL_01de;
			case 1:
				_003C_003E1__state = -1;
				goto IL_01de;
			case 2:
				_003C_003E1__state = -1;
				goto IL_01b8;
			case 3:
				_003C_003E1__state = -1;
				goto IL_01de;
			case 4:
				{
					_003C_003E1__state = -1;
					downloadSys.BDMICBNGPCK();
					break;
				}
				IL_01b8:
				if (downloadSys.KPHDOCPJMDI >= NGIDKBJOHAH)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
				IL_01de:
				while (downloadSys.JHNPGCBNIAD != null && downloadSys.AMFCHNLNGON > downloadSys.MLPHCIBFJFO)
				{
					if (downloadSys.IPANLODMEOE != null && downloadSys.EOFLODAKHJO != downloadSys.EMPCNKILCPL)
					{
						downloadSys.EAKEPBPKFFJ(downloadSys.IPANLODMEOE, downloadSys.EMPCNKILCPL);
						downloadSys.EOFLODAKHJO = downloadSys.EMPCNKILCPL;
					}
					if (downloadSys.JHNPGCBNIAD.Count == 0)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					text = downloadSys.JHNPGCBNIAD.get_Item(0);
					text2 = downloadSys.EJAIDKNCGKN + text;
					text2 = text2.Replace("//", "/");
					if (!text2.EndsWith(".gf"))
					{
						downloadSys.JHNPGCBNIAD.RemoveAt(0);
						continue;
					}
					goto IL_0142;
				}
				if (downloadSys.BDMICBNGPCK != null)
				{
					downloadSys.IPANLODMEOE = null;
					if (Singleton<ResUpdateSys>.Instance.FGNFKLDIGFC)
					{
						Singleton<ResUpdateSys>.Instance.GECIMDDILEI();
					}
					else
					{
						Singleton<ResUpdateSys>.Instance.GECIMDDILEI();
					}
					_003C_003E2__current = new WaitForSeconds(1f);
					_003C_003E1__state = 4;
					return true;
				}
				break;
				IL_0142:
				length = text.LastIndexOf("/");
				text3 = text.Substring(0, length);
				text4 = downloadSys.EJAIDKNCGKN + text3;
				text4 = text4.Replace("//", "/");
				downloadSys.JHNPGCBNIAD.RemoveAt(0);
				downloadSys.KPHDOCPJMDI++;
				downloadSys.EPKOCMOFBNP(text2, text4);
				goto IL_01b8;
			}
			downloadSys.BOCONNJIEEL();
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

	private DINABAHKHEF IOGOOLPMGLO;

	private IEHHFHGCIJH PNDJHNKEFLO;

	private LAOEKEMCHJI EAKEPBPKFFJ;

	private FDGPAPABOAC BDMICBNGPCK;

	private List<string> JHNPGCBNIAD;

	private List<string> MKEIIHADKNJ;

	private int AMFCHNLNGON;

	private string EMAAHJCEDOE = "";

	public static uint NGIDKBJOHAH = 5u;

	private int KPHDOCPJMDI;

	private string EJAIDKNCGKN;

	private string IPANLODMEOE;

	private float EMPCNKILCPL;

	private float EOFLODAKHJO;

	private List<Thread> GHDMDBADBDL = new List<Thread>();

	private string JAGACLFBGJC;

	private Dictionary<string, long> BACHHELMNHL = new Dictionary<string, long>();

	private AsyncOperationHandle FGMAIHOEEKN;

	private int CKAMNPPMJMB;

	private int MLPHCIBFJFO;

	public static object EEIGLOEJKJM = new object();

	public static object LNJJNCINMPG = new object();

	private long OEBNPEKMOBN;

	private long KEAAANMKFEO;

	private float LMABGHKAGCM;

	private bool HCFGDHCIBFD;

	private bool NIDOCEKFLMI;

	private Dictionary<string, long> HIBOLMHEIKP = new Dictionary<string, long>();

	private int AAHIFCLCMAB = -1;

	private const string OLMFICOIBJB = "gftemp";

	public int IDMAFMDJJHC => CKAMNPPMJMB;

	public int HABMPGEMHBA => MLPHCIBFJFO;

	public DINABAHKHEF DINABAHKHEF => IOGOOLPMGLO;

	public long OKOAHNNNEMI()
	{
		if (ResUpdateConfig.Instance.MBFBHEIKDCF)
		{
			if (FGMAIHOEEKN.IsValid())
			{
				return FGMAIHOEEKN.GetDownloadStatus().TotalBytes;
			}
			return 0L;
		}
		return DINABAHKHEF.CDEHOGPHEEP;
	}

	private void EPKOCMOFBNP(string JHDCGHJKLBG, string JNMBMOCECJC)
	{
		JBBPGNENIIC jBBPGNENIIC = new JBBPGNENIIC();
		jBBPGNENIIC.zipFileName = JHDCGHJKLBG;
		jBBPGNENIIC.desPath = JNMBMOCECJC;
		jBBPGNENIIC._003C_003E4__this = this;
		jBBPGNENIIC.bIsLongPath = false;
		jBBPGNENIIC.tempPath = jBBPGNENIIC.desPath;
		jBBPGNENIIC.tempZipFileName = jBBPGNENIIC.zipFileName;
		jBBPGNENIIC.uncompressedSize = 0L;
		Thread thread = new Thread((ParameterizedThreadStart)delegate
		{
			ZipFile zipFile = new ZipFile(jBBPGNENIIC.zipFileName);
			foreach (string entryFileName in zipFile.EntryFileNames)
			{
				if ((jBBPGNENIIC.desPath + "/" + entryFileName).Length > 240)
				{
					jBBPGNENIIC.bIsLongPath = true;
					break;
				}
			}
			zipFile.Dispose();
			if (jBBPGNENIIC.zipFileName.Length > 240)
			{
				jBBPGNENIIC.bIsLongPath = true;
			}
			if (jBBPGNENIIC.bIsLongPath)
			{
				string fileName = Path.GetFileName(jBBPGNENIIC.zipFileName);
				string text = jBBPGNENIIC.zipFileName.Substring(0, 2);
				jBBPGNENIIC.tempPath = text + "/gftemp";
				jBBPGNENIIC.bIsLongPath = true;
				jBBPGNENIIC._003C_003E4__this.JAGACLFBGJC = jBBPGNENIIC.tempPath;
				if (!Directory.Exists(jBBPGNENIIC.tempPath))
				{
					Directory.CreateDirectory(jBBPGNENIIC.tempPath);
				}
				jBBPGNENIIC.tempZipFileName = jBBPGNENIIC._003C_003E4__this.JAGACLFBGJC + "/" + fileName;
				new FileInfo("\\\\?\\" + jBBPGNENIIC.zipFileName).CopyTo("\\\\?\\" + jBBPGNENIIC.tempZipFileName, overwrite: true);
			}
			string[] array;
			using (ZipFile zipFile2 = new ZipFile(jBBPGNENIIC.tempZipFileName))
			{
				foreach (ZipEntry item in zipFile2)
				{
					jBBPGNENIIC.uncompressedSize += item.UncompressedSize;
				}
				zipFile2.ExtractProgress += jBBPGNENIIC._003C_003E4__this.GPLPDGOJGLH;
				zipFile2.ExtractAll(jBBPGNENIIC.tempPath, ExtractExistingFileAction.OverwriteSilently);
				zipFile2.Dispose();
				array = zipFile2.EntryFileNames.ToArray();
			}
			if (jBBPGNENIIC.bIsLongPath)
			{
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					string iMJEPJKHLDA = jBBPGNENIIC.tempPath + "/" + text2;
					string iHGGDAAAJIO = jBBPGNENIIC.desPath + "/" + text2;
					KBEBLHEANKM.NPLHDJANGAI(iMJEPJKHLDA, iHGGDAAAJIO);
				}
			}
			string lJOKKHADJFE = jBBPGNENIIC.zipFileName.Replace(jBBPGNENIIC._003C_003E4__this.EJAIDKNCGKN, "");
			lock (EEIGLOEJKJM)
			{
				Singleton<ResUpdateSys>.Instance.CCGIHMIOHHI(lJOKKHADJFE, array, NEKKDAPIFPA.eVerState_UnPackOK);
				jBBPGNENIIC._003C_003E4__this.MLPHCIBFJFO = jBBPGNENIIC._003C_003E4__this.MLPHCIBFJFO + 1;
				jBBPGNENIIC._003C_003E4__this.KPHDOCPJMDI = jBBPGNENIIC._003C_003E4__this.KPHDOCPJMDI - 1;
				KBEBLHEANKM.MJDJGCKFIPP(jBBPGNENIIC.tempZipFileName);
				jBBPGNENIIC._003C_003E4__this.BACHHELMNHL.Add(jBBPGNENIIC.tempZipFileName, jBBPGNENIIC.uncompressedSize);
			}
		});
		thread.Start();
		thread.IsBackground = true;
		GHDMDBADBDL.Add(thread);
	}

	public bool COABGMBIADE()
	{
		return NIDOCEKFLMI;
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		IOGOOLPMGLO = new DINABAHKHEF();
	}

	[IteratorStateMachine(typeof(PCIMBGDHMLF))]
	private IEnumerator HDDDBOHHOLI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PCIMBGDHMLF(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(MGKKIKBGFKG))]
	private IEnumerator GFEINJNPJON(string OICLNGFHCKK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MGKKIKBGFKG(0)
		{
			_003C_003E4__this = this,
			fileName = OICLNGFHCKK
		};
	}

	public void FKKLDFICFNE()
	{
		HCFGDHCIBFD = true;
	}

	public void GGMBBFPLMHH()
	{
		BOCONNJIEEL();
		IOGOOLPMGLO.GLDGMLKEJMI();
	}

	private void JJNPEHCNEOG()
	{
		string[] files = Directory.GetFiles(FFHMEDHDOCG.AFCJHBHEIOE() + FFHMEDHDOCG.MKPLGHLIBOA, "*.gf");
		KNNHGFHIHAM(files);
		if (JAGACLFBGJC != null)
		{
			KBEBLHEANKM.PPCFHJPCAHI(JAGACLFBGJC);
		}
	}

	public void KNPLAMCIIIA()
	{
		NIDOCEKFLMI = false;
	}

	public void DeleteUselessZip()
	{
		if (PlayerPrefs.HasKey("ZIP_TO_DELETE"))
		{
			string[] fJIPEKFAJMD = PlayerPrefs.GetString("ZIP_TO_DELETE").Split(FOLNGIKNDAM.DLOCGCPIOLD);
			KNNHGFHIHAM(fJIPEKFAJMD);
		}
	}

	public float KIPJMPPFIEL()
	{
		if (ResUpdateConfig.Instance.MBFBHEIKDCF)
		{
			if (FGMAIHOEEKN.IsValid())
			{
				return FGMAIHOEEKN.GetDownloadStatus().Percent;
			}
			return 0f;
		}
		if (IOGOOLPMGLO != null)
		{
			return IOGOOLPMGLO.EELICHIAGME;
		}
		return 0f;
	}

	public void PFGELIJBIBP(AsyncOperationHandle CJKIMHCCNEJ)
	{
		FGMAIHOEEKN = CJKIMHCCNEJ;
	}

	public void DKKNIPCLNGP()
	{
		HCFGDHCIBFD = true;
		for (int i = 0; i < GHDMDBADBDL.Count; i++)
		{
			GHDMDBADBDL.get_Item(i).Abort();
		}
		MLPHCIBFJFO = 0;
	}

	private void KNNHGFHIHAM(string[] FJIPEKFAJMD)
	{
		string text = string.Empty;
		foreach (string text2 in FJIPEKFAJMD)
		{
			try
			{
				string text3 = text2;
				if (string.IsNullOrEmpty(text3))
				{
					return;
				}
				KBEBLHEANKM.MJDJGCKFIPP(text3);
			}
			catch (Exception)
			{
				text = text + text2 + ",";
			}
		}
		text = text.TrimEnd(',');
		PlayerPrefs.SetString("ZIP_TO_DELETE", text);
	}

	public void MJJIHFMJLKP(LAOEKEMCHJI ELMJLIJDADC)
	{
		EAKEPBPKFFJ = ELMJLIJDADC;
		GJEHMEKMBEO(KHFLNHFPMOE: false);
	}

	public bool FIKELKBLIEF()
	{
		return CKAMNPPMJMB <= MLPHCIBFJFO;
	}

	public void EMJDKLOHPCE(PPLCDHEFCKC OCHCFNECHMJ)
	{
		IOGOOLPMGLO.NEIEHFJPHFD(OCHCFNECHMJ);
	}

	private void IKJNIHLHJCH()
	{
		long num = 0L;
		lock (EEIGLOEJKJM)
		{
			foreach (KeyValuePair<string, long> item in HIBOLMHEIKP)
			{
				num += item.Value;
			}
		}
		LMABGHKAGCM = (float)(KEAAANMKFEO + num) / (0.01f * (float)OEBNPEKMOBN);
		LMABGHKAGCM = Mathf.Min(LMABGHKAGCM, 100f);
		if (LMABGHKAGCM > 0f && EAKEPBPKFFJ != null)
		{
			EAKEPBPKFFJ(EMAAHJCEDOE, LMABGHKAGCM / 100f);
		}
		if (MLPHCIBFJFO != AAHIFCLCMAB)
		{
			AAHIFCLCMAB = MLPHCIBFJFO;
		}
	}

	private void GPLPDGOJGLH(object KLEKEKBHFIK, ExtractProgressEventArgs ILCDDLDDHCM)
	{
		if (HCFGDHCIBFD)
		{
			ILCDDLDDHCM.Cancel = true;
		}
		if (ILCDDLDDHCM.EventType == ZipProgressEventType.Extracting_EntryBytesWritten)
		{
			lock (EEIGLOEJKJM)
			{
				HIBOLMHEIKP.set_Item(ILCDDLDDHCM.ArchiveName, ILCDDLDDHCM.BytesTransferred);
			}
		}
		if (ILCDDLDDHCM.EventType == ZipProgressEventType.Extracting_AfterExtractEntry)
		{
			KEAAANMKFEO += HIBOLMHEIKP.get_Item(ILCDDLDDHCM.ArchiveName);
			lock (EEIGLOEJKJM)
			{
				HIBOLMHEIKP.Remove(ILCDDLDDHCM.ArchiveName);
			}
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		IOGOOLPMGLO.KBMGOHFNBCI();
		IKJNIHLHJCH();
	}

	public void PACENJGELAL()
	{
		if (KBEBLHEANKM.KLBPDDKEIKG(FFHMEDHDOCG.AFCJHBHEIOE() + FFHMEDHDOCG.MKPLGHLIBOA))
		{
			string[] files = Directory.GetFiles(FFHMEDHDOCG.AFCJHBHEIOE() + FFHMEDHDOCG.MKPLGHLIBOA, "*.tmp");
			for (int i = 0; i < files.Length; i++)
			{
				KBEBLHEANKM.MJDJGCKFIPP(files[i]);
			}
			files = Directory.GetFiles(FFHMEDHDOCG.AFCJHBHEIOE() + FFHMEDHDOCG.MKPLGHLIBOA, "*.temp");
			for (int i = 0; i < files.Length; i++)
			{
				KBEBLHEANKM.MJDJGCKFIPP(files[i]);
			}
			KBEBLHEANKM.PPCFHJPCAHI(FFHMEDHDOCG.AFCJHBHEIOE().Substring(0, 2) + "/gftemp");
		}
	}

	[IteratorStateMachine(typeof(LLEADPNNEDH))]
	public IEnumerator GFMONMNLFKJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LLEADPNNEDH(0)
		{
			_003C_003E4__this = this
		};
	}

	public void ELOHLHLJEOE()
	{
		IOGOOLPMGLO.GLDGMLKEJMI();
		IOGOOLPMGLO.PCJPAHHAADK();
	}

	public long MJMCAMBMBJJ()
	{
		if (ResUpdateConfig.Instance.MBFBHEIKDCF)
		{
			if (FGMAIHOEEKN.IsValid())
			{
				return FGMAIHOEEKN.GetDownloadStatus().DownloadedBytes;
			}
			return 0L;
		}
		return DINABAHKHEF.JPEOOJDIPAK;
	}

	public void IHNJJBLICLP()
	{
		GJEHMEKMBEO();
	}

	private void BOCONNJIEEL()
	{
		MKEIIHADKNJ?.Clear();
		JHNPGCBNIAD = null;
		PNDJHNKEFLO = null;
		EAKEPBPKFFJ = null;
		BDMICBNGPCK = null;
		MLPHCIBFJFO = 0;
		OEBNPEKMOBN = 0L;
		KEAAANMKFEO = 0L;
		LMABGHKAGCM = 0f;
		HCFGDHCIBFD = false;
		CKAMNPPMJMB = 0;
	}

	private void GJEHMEKMBEO(bool KHFLNHFPMOE = true)
	{
		if (KHFLNHFPMOE)
		{
			OEBNPEKMOBN = 0L;
		}
		if (JHNPGCBNIAD != null)
		{
			foreach (string item in JHNPGCBNIAD)
			{
				string text = EJAIDKNCGKN + item;
				text = text.Replace("//", "/");
				if (!text.EndsWith(".gf") || BACHHELMNHL.ContainsKey(text))
				{
					continue;
				}
				ZipFile zipFile = new ZipFile(text);
				foreach (ZipEntry item2 in zipFile)
				{
					OEBNPEKMOBN += item2.UncompressedSize;
				}
				zipFile.Dispose();
			}
		}
		if (MKEIIHADKNJ != null)
		{
			foreach (string item3 in MKEIIHADKNJ)
			{
				string text2 = EJAIDKNCGKN + item3;
				text2 = text2.Replace("//", "/");
				if (!text2.EndsWith(".gf") || BACHHELMNHL.ContainsKey(text2))
				{
					continue;
				}
				ZipFile zipFile2 = new ZipFile(text2);
				foreach (ZipEntry item4 in zipFile2)
				{
					OEBNPEKMOBN += item4.UncompressedSize;
				}
				zipFile2.Dispose();
			}
			if (JHNPGCBNIAD == null)
			{
				CKAMNPPMJMB = MKEIIHADKNJ.Count;
			}
		}
		foreach (KeyValuePair<string, long> item5 in BACHHELMNHL)
		{
			OEBNPEKMOBN += item5.Value;
		}
		BACHHELMNHL.Clear();
	}

	public void DJDHLGCODGM(FJNGGLNOJLE AHDOKLONLOH, long HMKELCAIOLA)
	{
		IOGOOLPMGLO.IAIBHLHDNJG(AHDOKLONLOH, HMKELCAIOLA);
		List<PPLCDHEFCKC> list = AHDOKLONLOH.GCLBNFJLGMA();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).PMONIKDOOBB)
			{
				CKAMNPPMJMB++;
			}
		}
	}

	public void PDFKAIAHBFM(List<string> MFGPHOGPJCE, IEHHFHGCIJH FNHFBAGAMBN = null, LAOEKEMCHJI ELMJLIJDADC = null, FDGPAPABOAC MFFMDLMNHAJ = null)
	{
		HIBOLMHEIKP.Clear();
		JHNPGCBNIAD = new List<string>();
		foreach (string item in MFGPHOGPJCE)
		{
			if (item.EndsWith(".gf"))
			{
				JHNPGCBNIAD.Add(item);
			}
		}
		PNDJHNKEFLO = FNHFBAGAMBN;
		EAKEPBPKFFJ = ELMJLIJDADC;
		BDMICBNGPCK = MFFMDLMNHAJ;
		GameRoot.Instance.StartCoroutineSys(HDDDBOHHOLI());
	}

	public void OKCOGKOFOGJ(string FBIHLBMACFJ)
	{
		GameRoot.Instance.StartCoroutineSys(GFEINJNPJON(FBIHLBMACFJ));
	}
}
