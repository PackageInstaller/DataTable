using System;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Scripting;

public sealed class VietnameseIMEHotfixManager : MonoBehaviour
{
	private static VietnameseIMEHotfixManager DLFFJDGAKOM;

	private readonly GBHPMKIHNEG LGJACNOPGNL = new GBHPMKIHNEG();

	private readonly long[] HGHIHFIKCAF = new long[32];

	private PMKGNKLJMND CBJFKCCEMBP;

	private PMKGNKLJMND NMGEHDLCPEO;

	private bool HGDMAFBJOGM;

	private int CMLAODMMGAL;

	private int FFFOFADJNBI;

	[CompilerGenerated]
	private Func<string, string> IHIPNKJNANF__BackingField;

	private static bool MHPMCELJOJJ;

	public static VietnameseIMEHotfixManager IMEHFOJFKKB => DLFFJDGAKOM;

	public Func<string, string> GAKJCPMPDGD
	{
		[CompilerGenerated]
		get
		{
			return IHIPNKJNANF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IHIPNKJNANF__BackingField = value;
		}
	}

	private int CKFPAFEOEDN()
	{
		CMLAODMMGAL++;
		if (CMLAODMMGAL == 0)
		{
			CMLAODMMGAL++;
		}
		return CMLAODMMGAL;
	}

	private void LateUpdate()
	{
		if (!HGDMAFBJOGM)
		{
			return;
		}
		GDGGPIMFEJL();
		if (NMGEHDLCPEO != null)
		{
			if (!NMGEHDLCPEO.AFFJPPPMDLD || !NMGEHDLCPEO.JOCCKNHMDJA || NMGEHDLCPEO.EDGDNELDKML)
			{
				JIGHAFLKCHN();
				return;
			}
			CNBINNPPONM();
			DIOMMDCHMNB();
		}
	}

	public void JIGHAFLKCHN()
	{
		int fFFOFADJNBI = FFFOFADJNBI;
		FFFOFADJNBI = 0;
		NMGEHDLCPEO = null;
		if (fFFOFADJNBI != 0)
		{
			DGDDJGGCIBF("[IME] SessionEnd id=" + fFFOFADJNBI);
			LGJACNOPGNL.OPOPPKCJGOG(fFFOFADJNBI);
		}
	}

	public static void DGDDJGGCIBF(string DKMPBDOFJNA)
	{
		if (!MHPMCELJOJJ)
		{
			return;
		}
		try
		{
			string path = Application.dataPath;
			if (!Application.isEditor)
			{
				path = Path.GetDirectoryName(Application.dataPath);
			}
			string path2 = Path.Combine(path, "ime_diag.log");
			string contents = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + DKMPBDOFJNA + Environment.NewLine;
			File.AppendAllText(path2, contents);
		}
		catch
		{
		}
	}

	[Preserve]
	private void Awake()
	{
		DLFFJDGAKOM = this;
	}

	public bool IAFLLIPECAA()
	{
		if (!LGJACNOPGNL.NPDMGKJOMDO())
		{
			HGDMAFBJOGM = false;
			return false;
		}
		HGDMAFBJOGM = true;
		return true;
	}

	public void BPLNKOPIPML(PMKGNKLJMND IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null)
		{
			if (CBJFKCCEMBP == IEELGIJIDAL)
			{
				CBJFKCCEMBP = null;
			}
			if (NMGEHDLCPEO == IEELGIJIDAL)
			{
				JIGHAFLKCHN();
			}
		}
	}

	private void CNBINNPPONM()
	{
		int fFFOFADJNBI = FFFOFADJNBI;
		if (fFFOFADJNBI == 0)
		{
			return;
		}
		PMKGNKLJMND nMGEHDLCPEO = NMGEHDLCPEO;
		if (nMGEHDLCPEO == null || !nMGEHDLCPEO.AFFJPPPMDLD || !nMGEHDLCPEO.JOCCKNHMDJA || nMGEHDLCPEO.EDGDNELDKML)
		{
			return;
		}
		nMGEHDLCPEO.PALNCDFIDBH();
		bool flag = false;
		int num;
		do
		{
			num = LGJACNOPGNL.AONDCAEIOMA(HGHIHFIKCAF);
			if (num <= 0)
			{
				break;
			}
			for (int i = 0; i < num; i++)
			{
				long nOOJNKCNAOM = HGHIHFIKCAF[i];
				int num2 = GBHPMKIHNEG.EIALMGMPFDD(nOOJNKCNAOM);
				if (num2 != fFFOFADJNBI)
				{
					DGDDJGGCIBF("[IME] DropEvent session=" + num2 + " (current=" + fFFOFADJNBI + ")");
					continue;
				}
				ushort num3 = GBHPMKIHNEG.MMOJOPFEFKC(nOOJNKCNAOM);
				switch (num3)
				{
				case 8:
					nMGEHDLCPEO.LEEGBAHHIMG();
					flag = true;
					continue;
				case 0:
					continue;
				}
				string text = new string((char)num3, 1);
				if (GAKJCPMPDGD != null)
				{
					try
					{
						text = GAKJCPMPDGD(text);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						continue;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					DGDDJGGCIBF("[IME] InsertText: [" + text + "]");
					nMGEHDLCPEO.GLNNPFCLAPD(text);
					flag = true;
				}
			}
		}
		while (num >= HGHIHFIKCAF.Length);
		if (flag)
		{
			nMGEHDLCPEO.GFAPNMMEGOO();
		}
	}

	private void OnDisable()
	{
		CBJFKCCEMBP = null;
		JIGHAFLKCHN();
		if (LGJACNOPGNL.GPLALFMHHMK)
		{
			LGJACNOPGNL.APGGMPKOCFG();
		}
	}

	private void OnApplicationFocus(bool KFOLAJBBDIA)
	{
		if (!KFOLAJBBDIA)
		{
			CBJFKCCEMBP = null;
			JIGHAFLKCHN();
		}
	}

	private void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void IPEIBOEGCBE()
	{
		HGDMAFBJOGM = false;
		CBJFKCCEMBP = null;
		JIGHAFLKCHN();
		if (LGJACNOPGNL.GPLALFMHHMK)
		{
			LGJACNOPGNL.AMCBMNHGEEB();
			LGJACNOPGNL.APGGMPKOCFG();
		}
	}

	public void MMAGLPNPCNF(PMKGNKLJMND IEELGIJIDAL)
	{
		if (HGDMAFBJOGM && IEELGIJIDAL != null && IEELGIJIDAL.AFFJPPPMDLD)
		{
			CBJFKCCEMBP = IEELGIJIDAL;
		}
	}

	private void DIOMMDCHMNB()
	{
		if (MHPMCELJOJJ)
		{
			string text = LGJACNOPGNL.ADKOEGPEFCK();
			if (!string.IsNullOrEmpty(text))
			{
				DGDDJGGCIBF("[IME] HookReject: " + text);
			}
		}
	}

	public void IMMODPMHIJB(bool DOPNDNCHIAB)
	{
		MHPMCELJOJJ = DOPNDNCHIAB;
		LGJACNOPGNL.OHGNDKDHBLP(DOPNDNCHIAB);
	}

	private void OnApplicationQuit()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void GDGGPIMFEJL()
	{
		PMKGNKLJMND cBJFKCCEMBP = CBJFKCCEMBP;
		if (cBJFKCCEMBP == null || !cBJFKCCEMBP.AFFJPPPMDLD || !cBJFKCCEMBP.JOCCKNHMDJA || cBJFKCCEMBP.EDGDNELDKML)
		{
			return;
		}
		CBJFKCCEMBP = null;
		if (NMGEHDLCPEO != cBJFKCCEMBP || FFFOFADJNBI == 0)
		{
			JIGHAFLKCHN();
			int num = CKFPAFEOEDN();
			if (!LGJACNOPGNL.CCHHKCDBJJC(num))
			{
				Debug.LogWarning("Vietnamese IME Hook unavailable. Error=" + LGJACNOPGNL.MPOJPAOJBHC());
				return;
			}
			NMGEHDLCPEO = cBJFKCCEMBP;
			FFFOFADJNBI = num;
			DGDDJGGCIBF("[IME] SessionBegin id=" + num);
		}
	}
}
