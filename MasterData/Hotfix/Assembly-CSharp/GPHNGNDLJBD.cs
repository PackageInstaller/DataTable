using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utage;

public class GPHNGNDLJBD
{
	[CompilerGenerated]
	private IFNCGGPMOJH MLOOHDEFBMB__BackingField;

	[CompilerGenerated]
	private bool BBPOAGGOBNO__BackingField;

	[CompilerGenerated]
	private bool HFJNOAGLGJC__BackingField;

	[CompilerGenerated]
	private MBCIDHLGJAD AAPICHJMLEA__BackingField;

	[CompilerGenerated]
	private int MEIGIEKPOOB__BackingField;

	public IFNCGGPMOJH AGOMIGPDCAO
	{
		[CompilerGenerated]
		get
		{
			return MLOOHDEFBMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLOOHDEFBMB__BackingField = value;
		}
	}

	public int LFBGOBBCKDE => AGOMIGPDCAO.PLOJGEPEHHL;

	public bool ACICCCDGLIF
	{
		[CompilerGenerated]
		get
		{
			return BBPOAGGOBNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBPOAGGOBNO__BackingField = value;
		}
	}

	public bool PMMECHFMIIL
	{
		[CompilerGenerated]
		get
		{
			return HFJNOAGLGJC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HFJNOAGLGJC__BackingField = value;
		}
	}

	public bool MNNOGIGCLJI
	{
		get
		{
			if (!ACICCCDGLIF)
			{
				return PMMECHFMIIL;
			}
			return true;
		}
	}

	public MBCIDHLGJAD BHHDFGNPJGE
	{
		[CompilerGenerated]
		get
		{
			return AAPICHJMLEA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AAPICHJMLEA__BackingField = value;
		}
	}

	public int DDCEKMGIDPJ
	{
		[CompilerGenerated]
		get
		{
			return MEIGIEKPOOB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MEIGIEKPOOB__BackingField = value;
		}
	}

	public void EFKGJHFJFNE(MBCIDHLGJAD JCMPGFFGENB)
	{
		BHHDFGNPJGE = JCMPGFFGENB;
	}

	public bool LNKLGJANIII(MINCEENPJJJ KFFMELLHHDB)
	{
		if (AGOMIGPDCAO != null)
		{
			return !AGOMIGPDCAO.FCBOCDAMJEC(KFFMELLHHDB);
		}
		return true;
	}

	internal bool IADKKOKHDBH()
	{
		foreach (GPHNGNDLJBD item in BHHDFGNPJGE.LBPOADKAFHA)
		{
			if (!item.AGOMIGPDCAO.ACICCCDGLIF())
			{
				return false;
			}
		}
		return true;
	}

	public static bool LDMFHOHMOBC(MBCIDHLGJAD JCMPGFFGENB, StringGridRow DMLAAAJAFLL, Dictionary<MINCEENPJJJ, int> OHEOCFNELMO, out GPHNGNDLJBD KJOPGNCHDOD)
	{
		KJOPGNCHDOD = null;
		string[] strings = DMLAAAJAFLL.Strings;
		if (strings == null || strings.Length < 1)
		{
			return false;
		}
		if (!OHEOCFNELMO.TryGetValue(MINCEENPJJJ.Command, out var value) && value >= strings.Length)
		{
			return false;
		}
		IFNCGGPMOJH iFNCGGPMOJH = IFNCGGPMOJH.HFEKOMGOEBP(strings[value]);
		foreach (KeyValuePair<MINCEENPJJJ, int> item in OHEOCFNELMO)
		{
			MINCEENPJJJ key = item.Key;
			int value2 = item.Value;
			if (key != MINCEENPJJJ.Command && value2 < strings.Length && !string.IsNullOrEmpty(strings[value2]))
			{
				iFNCGGPMOJH.FEFCMDCNIAL(key, strings[value2]);
			}
		}
		KJOPGNCHDOD = new GPHNGNDLJBD(JCMPGFFGENB, iFNCGGPMOJH);
		return true;
	}

	public GPHNGNDLJBD(MBCIDHLGJAD CFCNJFPFCMK, IFNCGGPMOJH EFBNCCHMFCE)
	{
		AGOMIGPDCAO = EFBNCCHMFCE;
		EFKGJHFJFNE(CFCNJFPFCMK);
	}

	public T HILPMNCFCDD<T>(MINCEENPJJJ KFFMELLHHDB)
	{
		if (!JDIALHNKGME<T>(KFFMELLHHDB, out var AANCOLACKNB))
		{
			Debug.LogError(KFFMELLHHDB);
		}
		return AANCOLACKNB;
	}

	public bool JDIALHNKGME<T>(MINCEENPJJJ KFFMELLHHDB, out T AANCOLACKNB)
	{
		if (!LNKLGJANIII(KFFMELLHHDB))
		{
			if (FOAONKGEGFK<T>(AGOMIGPDCAO.GMBACJEEACH(KFFMELLHHDB), out AANCOLACKNB))
			{
				return true;
			}
			return false;
		}
		AANCOLACKNB = default;
		return false;
	}

	public string FADEOMNNLEI(string IHIJNGMLPPK)
	{
		if (!IHIJNGMLPPK.EndsWith("\n"))
		{
			IHIJNGMLPPK += "\n";
		}
		int num = DDCEKMGIDPJ + 1;
		string text = BHHDFGNPJGE.GOPLCJDKLKP;
		IHIJNGMLPPK = IHIJNGMLPPK + text + ":" + num + " ";
		return IHIJNGMLPPK + "\n<b>" + BHHDFGNPJGE.MOLMKCBPIAH + "</b>  : " + num;
	}

	private bool JDLLINNJCBI()
	{
		return AGOMIGPDCAO.ACICCCDGLIF();
	}

	private bool BPCILHHILCJ()
	{
		if (AGOMIGPDCAO.PLOJGEPEHHL <= 0)
		{
			return false;
		}
		return AGOMIGPDCAO.ODIPPLKJBBO();
	}

	public T FOCEDAMJHHB<T>(MINCEENPJJJ KFFMELLHHDB, T NOOLOMJBICO)
	{
		if (!JDIALHNKGME<T>(KFFMELLHHDB, out var AANCOLACKNB))
		{
			return NOOLOMJBICO;
		}
		return AANCOLACKNB;
	}

	public static bool FOAONKGEGFK<T>(string EFBNCCHMFCE, out T AANCOLACKNB)
	{
		int try0000_dispatch = -1;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				checked
				{
					switch (try0000_dispatch)
					{
					default:
						/*Error: Unknown opcode: 0xE9*/;
					case 310:
						if (/*Error near IL_0138: Stack underflow*/ > /*Error near IL_0138: Stack underflow*/)
						{
							_ = (short)/*Error near IL_0139: Stack underflow*/;
							/*Error near IL_0139: Invalid metadata token*/;
						}
						break;
					}
				}
			}
			catch (object obj)
			{
				if ((nint)obj >= 8)
				{
					if ((int)/*Error near IL_016e: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0170: Stack underflow*/ >= /*Error near IL_0170: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0170: Invalid metadata token*/;
				}
				try0000_dispatch = 310;
				continue;
			}
			break;
		}
		/*Error near IL_0176: Read out of bounds.*/;
	}

	public void CPDAJIDHBLK(IFNCGGPMOJH GGHJJLHEDNI)
	{
		AGOMIGPDCAO = GGHJJLHEDNI;
		ACICCCDGLIF = JDLLINNJCBI();
		PMMECHFMIIL = BPCILHHILCJ();
	}
}
