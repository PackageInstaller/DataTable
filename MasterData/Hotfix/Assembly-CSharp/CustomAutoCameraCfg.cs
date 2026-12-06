using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class CustomAutoCameraCfg : MonoBehaviour
{
	[Serializable]
	public struct Config
	{
		public GPHDGKJFFKG type;

		public string path;

		public BuffCondition[] OrGroup;
	}

	[Serializable]
	public class BuffCondition
	{
		public int[] AndGroup;

		public BuffCondition()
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

	public List<Config> Configs;

	public static bool JDFNFBCAGKJ(Config KJLDMPIDMEC, GEDOJPFMCMG DJKCIMOBOCM)
	{
		if (KJLDMPIDMEC.OrGroup.Length == 0)
		{
			return true;
		}
		BuffCondition[] orGroup = KJLDMPIDMEC.OrGroup;
		foreach (BuffCondition buffCondition in orGroup)
		{
			if (buffCondition.AndGroup.Length == 0)
			{
				continue;
			}
			bool flag = true;
			int[] andGroup = buffCondition.AndGroup;
			foreach (int dBCHCFJJJJO in andGroup)
			{
				if (!DJKCIMOBOCM.GBBEGEEJPOA(dBCHCFJJJJO))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public bool EAAJJGEMLMA(GPHDGKJFFKG PAPJDGEPNMB, out Config KJLDMPIDMEC)
	{
		foreach (Config config in Configs)
		{
			if (config.type == PAPJDGEPNMB)
			{
				KJLDMPIDMEC = config;
				return true;
			}
		}
		KJLDMPIDMEC = default;
		return false;
	}

	public CustomAutoCameraCfg()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
