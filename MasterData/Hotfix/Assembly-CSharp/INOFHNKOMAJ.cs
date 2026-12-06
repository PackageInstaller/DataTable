using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using CommonFrameWork;
using HybridCLR;
using LogEngine;
using UnityEngine;
using XLuaBase;

public class INOFHNKOMAJ : global::MMAJNENNFBA<INOFHNKOMAJ>
{
	private delegate byte[] GAAFHPBGOOH(ref string KFOGJENMMGB);

	public Dictionary<string, string> HPCODLDPHOL;

	public Dictionary<string, string> NOECHNHKOLM = new Dictionary<string, string>();

	private const string GAFNIFHMDHA = "/XLua/LuaScripts/src/";

	private const string EONJMJHFNLC = "/LuaHotFix/";

	private string EJBGFIKBHGO;

	private APNHOPGJGHN GHMMHBPKEJA;

	private LACJHPEEBJD NDGFLJBODJG;

	private const string BHJMDFHNILL = ".lua.txt";

	private string PJKCOFMBHFF;

	public bool IDNFILPDGND;

	public APNHOPGJGHN CPPMMOBCNFB => GHMMHBPKEJA;

	private void CFAEPNDJNPD(Dictionary<string, string> ELPCHDDGFPI)
	{
		string text = Application.dataPath + "/XLua/LuaScripts/src/";
		FileInfo[] files = new DirectoryInfo(text).GetFiles("*.lua", SearchOption.AllDirectories);
		for (int i = 0; i < files.Length; i++)
		{
			string fullName = files[i].FullName;
			string key = fullName.Replace(text.Replace("/", "\\"), "").Replace(Path.DirectorySeparatorChar, '.');
			ELPCHDDGFPI.Add(key, fullName);
		}
	}

	[Conditional("UNITY_EDITOR")]
	private void AIEABLAMCHF(string EMECNODHIJE)
	{
		if (!ResUpdateConfig.Instance.KDABLLJNGIN)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		CFAEPNDJNPD(dictionary);
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.Key);
			if (!string.IsNullOrEmpty(fileNameWithoutExtension))
			{
				EMECNODHIJE.Contains(fileNameWithoutExtension);
			}
		}
	}

	public void LDNJMDJEBOI(string HMFHCAOFMHO, string MNIMGEJOJEM, params object[] BLBAOLKJKLI)
	{
		if (GHMMHBPKEJA == null || string.IsNullOrWhiteSpace(HMFHCAOFMHO) || string.IsNullOrWhiteSpace(MNIMGEJOJEM))
		{
			return;
		}
		string[] array = HMFHCAOFMHO.Split(FOLNGIKNDAM.NPALCHGPCEG);
		string text = array[array.Length - 1];
		GHMMHBPKEJA.AELMLAMOPKM("require '" + HMFHCAOFMHO + "'", HMFHCAOFMHO + ".lua");
		LACJHPEEBJD lACJHPEEBJD = GHMMHBPKEJA.KOIIOBGODOE.BEFHLEKGEFL<LACJHPEEBJD>(text);
		if (lACJHPEEBJD == null)
		{
			LoggerHelper.Error("InvokeGlobalLuaFunction LuaTable Not Found:" + text);
			return;
		}
		HEMOFEBKPBA hEMOFEBKPBA = lACJHPEEBJD.BEFHLEKGEFL<HEMOFEBKPBA>(MNIMGEJOJEM);
		if (hEMOFEBKPBA == null)
		{
			LoggerHelper.Error("InvokeGlobalLuaFunction luaFunction Not Found:" + MNIMGEJOJEM);
			return;
		}
		hEMOFEBKPBA.BHHGAOODPKH(BLBAOLKJKLI);
		hEMOFEBKPBA.Dispose();
	}

	private string DGLCMJLBEFN(string LKCJLOJFMAI)
	{
		if (NOECHNHKOLM.TryGetValue(LKCJLOJFMAI, out var value))
		{
			return value.TrimEnd();
		}
		return CIFOAHCMNPI.GPPADECFEFH(LKCJLOJFMAI).TrimEnd();
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		if (GGLHLEOGHMA())
		{
			EJBGFIKBHGO = CIFOAHCMNPI.GPPADECFEFH("LuaScripts");
			KHOOHIMMFGI();
		}
		Lua.lua_tostring_empty_check = KGKIHIGKKEJ;
		APNHOPGJGHN.OAOJOOILCAP = OAOJOOILCAP;
		PJKCOFMBHFF = string.Format("{0}/{1}.{2}", "Assets/Config/LuaHotFix", ClientConfig.ClientVersion.Major, ClientConfig.ClientVersion.Minor);
		GHMMHBPKEJA = new APNHOPGJGHN();
		GHMMHBPKEJA.JNNFFBFNFGJ(FPMDIGPBPBA);
		NDGFLJBODJG = GHMMHBPKEJA.OKIIEEJGHAH();
		LACJHPEEBJD lACJHPEEBJD = GHMMHBPKEJA.OKIIEEJGHAH();
		lACJHPEEBJD.FEFCMDCNIAL("__index", GHMMHBPKEJA.KOIIOBGODOE);
		NDGFLJBODJG.EJDGKGJDJDH(lACJHPEEBJD);
		lACJHPEEBJD.Dispose();
		NDGFLJBODJG.FEFCMDCNIAL("self", this);
		try
		{
			OOMNDHMGAKF();
			GHMMHBPKEJA.AELMLAMOPKM("require(\"Main\")", "Main.lua", NDGFLJBODJG);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	public void LDNJMDJEBOI<T>(string HMFHCAOFMHO, string MNIMGEJOJEM, T BLBAOLKJKLI)
	{
		if (GHMMHBPKEJA == null || string.IsNullOrWhiteSpace(HMFHCAOFMHO) || string.IsNullOrWhiteSpace(MNIMGEJOJEM))
		{
			return;
		}
		string[] array = HMFHCAOFMHO.Split(FOLNGIKNDAM.NPALCHGPCEG);
		string text = array[array.Length - 1];
		GHMMHBPKEJA.AELMLAMOPKM("require '" + HMFHCAOFMHO + "'", HMFHCAOFMHO + ".lua");
		LACJHPEEBJD lACJHPEEBJD = GHMMHBPKEJA.KOIIOBGODOE.BEFHLEKGEFL<LACJHPEEBJD>(text);
		if (lACJHPEEBJD == null)
		{
			LoggerHelper.Error("InvokeGlobalLuaFunction LuaTable Not Found:" + text);
			return;
		}
		HEMOFEBKPBA hEMOFEBKPBA = lACJHPEEBJD.BEFHLEKGEFL<HEMOFEBKPBA>(MNIMGEJOJEM);
		if (hEMOFEBKPBA == null)
		{
			LoggerHelper.Error("InvokeGlobalLuaFunction luaFunction Not Found:" + MNIMGEJOJEM);
			return;
		}
		hEMOFEBKPBA.BHHGAOODPKH(BLBAOLKJKLI);
		hEMOFEBKPBA.Dispose();
	}

	private void OOMNDHMGAKF()
	{
		string lJOKKHADJFE = PJKCOFMBHFF + "/MainFix.lua.txt";
		if (Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(lJOKKHADJFE))
		{
			TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>(lJOKKHADJFE);
			if (textAsset != null)
			{
				GHMMHBPKEJA.AELMLAMOPKM(textAsset.text, "MainFix.lua.txt", NDGFLJBODJG);
			}
			else
			{
				LoggerHelper.Error("未加载HotFix");
			}
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		}
	}

	[ReversePInvokeWrapperGeneration(1000)]
	private static int GNMLKFBNOLO(IntPtr KAMIBMCMPJA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private static string KGKIHIGKKEJ(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		JPKBLHJDOAI jPKBLHJDOAI = (JPKBLHJDOAI)OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).LAJPFDEADNI(KAMIBMCMPJA, JFDBEBMJNEE);
		if (jPKBLHJDOAI != null)
		{
			LoggerHelper.Error("[LanguageDataString Check]<color='#FF0000'>" + jPKBLHJDOAI.EFBNCCHMFCE + "</color>所在的变量赋值未加.str");
			return jPKBLHJDOAI.EFBNCCHMFCE;
		}
		return null;
	}

	public void KHDDBOAKIAM()
	{
		GHMMHBPKEJA?.NHCPDNCABEI();
	}

	public HEMOFEBKPBA OOBNNNAIION(string HMFHCAOFMHO, string MNIMGEJOJEM)
	{
		if (GHMMHBPKEJA == null)
		{
			return null;
		}
		if (string.IsNullOrWhiteSpace(HMFHCAOFMHO))
		{
			return null;
		}
		if (string.IsNullOrWhiteSpace(MNIMGEJOJEM))
		{
			return null;
		}
		string[] array = HMFHCAOFMHO.Split(FOLNGIKNDAM.NPALCHGPCEG);
		string text = array[array.Length - 1];
		GHMMHBPKEJA.AELMLAMOPKM("require '" + HMFHCAOFMHO + "'", HMFHCAOFMHO + ".lua");
		LACJHPEEBJD lACJHPEEBJD = GHMMHBPKEJA.KOIIOBGODOE.BEFHLEKGEFL<LACJHPEEBJD>(text);
		if (lACJHPEEBJD == null)
		{
			LoggerHelper.Error("InvokeGlobalLuaFunction LuaTable Not Found:" + text);
			return null;
		}
		HEMOFEBKPBA hEMOFEBKPBA = lACJHPEEBJD.BEFHLEKGEFL<HEMOFEBKPBA>(MNIMGEJOJEM);
		if (hEMOFEBKPBA == null)
		{
			LoggerHelper.Error("InvokeGlobalLuaFunction luaFunction Not Found:" + MNIMGEJOJEM);
		}
		return hEMOFEBKPBA;
	}

	private bool GGLHLEOGHMA()
	{
		return DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.LuaCodeEncrypt);
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		GHMMHBPKEJA.AELMLAMOPKM("local util = require 'xlua.util' util.print_func_ref_by_csharp()");
		GHMMHBPKEJA.Dispose();
	}

	public override void ClearSysData()
	{
		EBLAHGMBBIA();
		base.ClearSysData();
	}

	public object[] HMLOOEGDCLA(string HMFHCAOFMHO, string MNIMGEJOJEM, params object[] BLBAOLKJKLI)
	{
		return OOBNNNAIION(HMFHCAOFMHO, MNIMGEJOJEM)?.NBEIDALGGAH(BLBAOLKJKLI);
	}

	private void EBLAHGMBBIA()
	{
		LDNJMDJEBOI("UI.ClearSysData", "Clear");
	}

	public override void HIMGLOBHPPI()
	{
		if (GHMMHBPKEJA != null)
		{
			GHMMHBPKEJA.GKPJCMFJFMB(20);
			GHMMHBPKEJA.OKLKJLAPMGP();
		}
		base.HIMGLOBHPPI();
	}

	public byte[] FPMDIGPBPBA(ref string IKCNPHMIMKB)
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.UseCodeUpdater))
		{
			_ = 1;
		}
		else
			_ = ResUpdateConfig.Instance.updateSource == HEJCIMGNHCH.E_Addressable_RemoteAB;
		bool flag = GGLHLEOGHMA();
		string empty = string.Empty;
		if (flag)
		{
			empty = FFHMEDHDOCG.APFKDLODLOC() + EJBGFIKBHGO + "/" + DGLCMJLBEFN(IKCNPHMIMKB) + ".bytes";
		}
		else
		{
			string path = IKCNPHMIMKB.Replace('.', '/') + ".lua";
			empty = Path.Combine(FFHMEDHDOCG.BMCOFOHFOCI(), path);
		}
		byte[] array = Singleton<JIHMNDGPNMF>.Instance.ACAJDKEMHAM(empty);
		if (flag)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] ^= 0xFF;
			}
		}
		return array;
	}

	public void IKJJOEOAEIF(string OICLNGFHCKK)
	{
		GHMMHBPKEJA.AELMLAMOPKM("require '" + OICLNGFHCKK + "'");
	}

	private byte[] HPFKKIMGOCB(ref string LOFOELMBDBM)
	{
		if (LOFOELMBDBM.StartsWith("Fix."))
		{
			LOFOELMBDBM = LOFOELMBDBM.Replace('.', '/') + ".lua.txt";
			TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>(PJKCOFMBHFF + "/" + LOFOELMBDBM);
			byte[] bytes = textAsset.bytes;
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
			return bytes;
		}
		LOFOELMBDBM = LOFOELMBDBM.Replace('.', '/') + ".lua";
		using Stream stream = new FileStream("Assets/XLua/LuaScripts/src/" + LOFOELMBDBM, FileMode.Open);
		if (stream != null)
		{
			int num = (int)stream.Length;
			byte[] array = new byte[num];
			if (stream.Read(array, 0, num) != num)
			{
				LoggerHelper.Error("读取lua文件出现错误！");
			}
			stream.Close();
			return array;
		}
		LoggerHelper.Error("读取lua文件出现错误！");
		return null;
	}

	private void KHOOHIMMFGI()
	{
		NOECHNHKOLM.Clear();
		string path = FFHMEDHDOCG.APFKDLODLOC() + EJBGFIKBHGO + "/" + CIFOAHCMNPI.GPPADECFEFH("CacheLuaRequirePath") + ".bytes";
		if (!File.Exists(path))
		{
			return;
		}
		using FileStream fileStream = File.Open(path, FileMode.Open, FileAccess.Read);
		byte[] array = new byte[fileStream.Length];
		fileStream.Read(array, 0, array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] ^= 0xFF;
		}
		string[] array2 = Encoding.ASCII.GetString(array, 0, array.Length).Split(FOLNGIKNDAM.BBGAPLBKDPF);
		for (int j = 0; j < array2.Length; j++)
		{
			string[] array3 = array2[j].Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array3.Length == 2)
			{
				NOECHNHKOLM.Add(array3[0], array3[1]);
			}
		}
	}

	private static string OAOJOOILCAP(string MNNHNNOLHGL)
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.LuaJump))
		{
			MNNHNNOLHGL = FJONMOLGDKF.PDGPKFNLIIC(MNNHNNOLHGL);
		}
		return MNNHNNOLHGL;
	}
}
