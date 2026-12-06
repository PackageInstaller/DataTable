using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class FAPPGOAKGPG
{
	private List<OCFPHHGGCGI>[] AINNCLBBPLM = new List<OCFPHHGGCGI>[4];

	private List<IJKBDEFCBOC>[] CDCBLGPPFAJ = new List<IJKBDEFCBOC>[2];

	[CompilerGenerated]
	private int DAPFCAEAPBP__BackingField = -1;

	private List<int> ODMJIGENPFP = new List<int>();

	private List<OCFPHHGGCGI> CNBGNIAPLJG = new List<OCFPHHGGCGI>();

	public int HLMCCDDOJDN
	{
		[CompilerGenerated]
		get
		{
			return DAPFCAEAPBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DAPFCAEAPBP__BackingField = value;
		}
	}

	[CompilerGenerated]
	private void FKGKMPCOHEO(int MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	public FAPPGOAKGPG(int HLMCCDDOJDN)
	{
		LDOPKFBJBNB(HLMCCDDOJDN);
	}

	public IJKBDEFCBOC CJLJMGIDPHE()
	{
		List<IJKBDEFCBOC> list = CDCBLGPPFAJ[1];
		return list.get_Item(UnityEngine.Random.Range(0, list.Count));
	}

	public OCFPHHGGCGI JKPCMKMGLAO(ANECEPMBLEG PAPJDGEPNMB)
	{
		ODMJIGENPFP.Clear();
		CNBGNIAPLJG.Clear();
		List<OCFPHHGGCGI> list = AINNCLBBPLM[(int)(PAPJDGEPNMB - 1)];
		foreach (FOKAAFLOCFA item in LKPKEOCIFAI.EJDKFGDLOFN.GetList())
		{
			if (!((double)(item.DCCILBICMHA * 100) <= Singleton<OILGONAIODM>.Instance.IEFGENCIPPO()))
			{
				continue;
			}
			switch (PAPJDGEPNMB)
			{
			case ANECEPMBLEG.eBuy:
				item.CNJBACJCCKP.ToList().ForEach((int MDLJCPCEJCM) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xBC*/;
				});
				break;
			case ANECEPMBLEG.eTouch:
				item.KPPDLDMJKGB.ToList().ForEach((int MDLJCPCEJCM) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xBC*/;
				});
				break;
			}
		}
		foreach (OCFPHHGGCGI item2 in list)
		{
			if (ODMJIGENPFP.Contains((int)item2.BJHIGAPDGBP))
			{
				CNBGNIAPLJG.Add(item2);
			}
		}
		if (CNBGNIAPLJG.Count == 0)
		{
			return null;
		}
		return CNBGNIAPLJG.get_Item(UnityEngine.Random.Range(0, CNBGNIAPLJG.Count));
	}

	[CompilerGenerated]
	private void EPCDFJGILIJ(int MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	public void LDOPKFBJBNB(int HLMCCDDOJDN)
	{
		this.HLMCCDDOJDN = HLMCCDDOJDN;
		for (int i = 0; i < 4; i++)
		{
			AINNCLBBPLM[i] = new List<OCFPHHGGCGI>();
		}
		foreach (OCFPHHGGCGI item in LKPKEOCIFAI.AIGJCGBLGHJ.GetList())
		{
			if (item.BMGHKLDDAKK > HLMCCDDOJDN)
			{
				continue;
			}
			foreach (uint item2 in item.JDPLBAMGNAN)
			{
				if (item2 != 0)
				{
					AINNCLBBPLM[item2 - 1].Add(item);
				}
			}
		}
		for (int j = 0; j < 2; j++)
		{
			CDCBLGPPFAJ[j] = new List<IJKBDEFCBOC>();
		}
		foreach (IJKBDEFCBOC item3 in LKPKEOCIFAI.JABAFIIHGLM.GetList())
		{
			if (item3.BMGHKLDDAKK <= HLMCCDDOJDN && item3.KGPAJGNMILN != 0 && LNKKCGKNPEN(item3.MPJJOIGJFID))
			{
				CDCBLGPPFAJ[item3.KGPAJGNMILN - 1].Add(item3);
			}
		}
	}

	private bool LNKKCGKNPEN(string IPKAPGCLKJA)
	{
		if (string.IsNullOrEmpty(IPKAPGCLKJA))
		{
			return true;
		}
		DateTime now = DateTime.Now;
		string value;
		if (IPKAPGCLKJA.Length == 4)
		{
			value = $"{now.Year}-{IPKAPGCLKJA.Substring(0, 2)}-{IPKAPGCLKJA.Substring(2, 2)}";
		}
		else
		{
			if (IPKAPGCLKJA.Length != 8)
			{
				Debug.LogError("错误的日期配置 ‘" + IPKAPGCLKJA + "’");
				return false;
			}
			value = IPKAPGCLKJA.Substring(0, 4) + "-" + IPKAPGCLKJA.Substring(4, 2) + "-" + IPKAPGCLKJA.Substring(4, 2);
		}
		DateTime dateTime = Convert.ToDateTime(value);
		if (now.Year == dateTime.Year && now.Month == dateTime.Month)
		{
			return now.Day == dateTime.Day;
		}
		return false;
	}

	public IJKBDEFCBOC JPLBDHLJGBA()
	{
		List<IJKBDEFCBOC> list = CDCBLGPPFAJ[0];
		return list.get_Item(UnityEngine.Random.Range(0, list.Count));
	}
}
