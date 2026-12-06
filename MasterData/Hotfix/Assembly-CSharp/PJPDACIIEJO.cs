using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;

public class PJPDACIIEJO
{
	[CompilerGenerated]
	private bool DJNENGJJBCB__BackingField;

	private Dictionary<uint, GPLEPCHEFDE> OJGIGMPHAON = new Dictionary<uint, GPLEPCHEFDE>();

	[CompilerGenerated]
	private uint LJIFJOBOGPM__BackingField;

	public bool INEGGPDKOCI
	{
		[CompilerGenerated]
		get
		{
			return DJNENGJJBCB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DJNENGJJBCB__BackingField = value;
		}
	}

	public uint PCIMHDAGFFE
	{
		[CompilerGenerated]
		get
		{
			return LJIFJOBOGPM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LJIFJOBOGPM__BackingField = value;
		}
	}

	public void BNGDDHFCLGG(uint FJLPDJOIEAI, uint MLIPNCDBNMN)
	{
		if (OJGIGMPHAON.TryGetValue(FJLPDJOIEAI, out var value))
		{
			value.LJJGFELKABK(MLIPNCDBNMN);
		}
	}

	public void HIEEPMPIBJD()
	{
		INEGGPDKOCI = false;
		OJGIGMPHAON.Clear();
		PCIMHDAGFFE = 0u;
	}

	public void MCKNOGKMBHO(AIBBIKEOIOJ MEBDPEGBBNL)
	{
		if (MEBDPEGBBNL == null)
		{
			HIEEPMPIBJD();
			return;
		}
		PCIMHDAGFFE = MEBDPEGBBNL.FKCGMDOLMEF;
		OJGIGMPHAON.Clear();
		for (int i = 0; i < MEBDPEGBBNL.IDLLAADLCJF.Count; i++)
		{
			HINGJMJIIBK(MEBDPEGBBNL.IDLLAADLCJF[i]);
		}
		INEGGPDKOCI = true;
	}

	public int HFBJNBJKEPA()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void HAKJPFBLBKD(List<GPLEPCHEFDE> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ != null)
		{
			JPFCMHEDDEJ.Clear();
			JPFCMHEDDEJ.AddRange(OJGIGMPHAON.Values);
		}
	}

	public void HINGJMJIIBK(DOLMMFBECKG MEBDPEGBBNL)
	{
		if (OJGIGMPHAON.TryGetValue(MEBDPEGBBNL.EEKPIJAHOFK, out var value))
		{
			LoggerHelper.Error($"[Mayling]重复添加供应商商品({MEBDPEGBBNL.EEKPIJAHOFK})，将改为覆盖原id的数据");
			value.PKBKGFGNFBL(MEBDPEGBBNL);
		}
		else
		{
			value = new GPLEPCHEFDE();
			value.PKBKGFGNFBL(MEBDPEGBBNL);
			OJGIGMPHAON.Add(value.EEKPIJAHOFK, value);
		}
	}
}
