using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public static class EOJJINNJCPN
{
	public static string ODIBKEOMJNE
	{
		get
		{
			if (!Application.isEditor)
			{
				return Path.Combine(Application.persistentDataPath, "LeashTrace");
			}
			return Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? ".", "Logs", "LeashTrace");
		}
	}

	public static string GIEEHAKHJHP(string FGDMIMFMCFD = null)
	{
		IKOOONCBKGC iKOOONCBKGC = DMAIBPDOCDD.OGEJIHNMBNJ;
		if (iKOOONCBKGC == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(65536);
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		stringBuilder.Append("# DarKov leash trace\n");
		stringBuilder.Append("exported=").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append(" gameTime=")
			.Append(OMHIICNDGBA.FJGEBJEBPJG.ToString("F2"))
			.Append("s tick=")
			.Append(OMHIICNDGBA.PBPGNMMNBNC)
			.Append(" ticksPerSecond=")
			.Append(OMHIICNDGBA.OGFJJJNPFAM)
			.Append(" traceEnabled=")
			.Append(iKOOONCBKGC.ALJKMEEBECK)
			.Append('\n');
		if (nOIBENINIII != null)
		{
			stringBuilder.Append("player=#").Append(nOIBENINIII.DECAHODEMEC).Append(" pos=")
				.Append(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI.ToString("F1"))
				.Append('\n');
		}
		IReadOnlyList<AGGEBKLHHBE> readOnlyList = iKOOONCBKGC.DINOAIELMGP();
		int num = 0;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i) is NOIBENINIII { IGIGMFBACPM: not false, BLLNJPPEOKF: not null } nOIBENINIII2 && IKOOONCBKGC.FHPMGHMDCHE(nOIBENINIII2.BLLNJPPEOKF))
			{
				num++;
			}
		}
		stringBuilder.Append("combatCap: engaged=").Append(num).Append(" max=")
			.Append(10)
			.Append(" drainTo=")
			.Append(8)
			.Append(" draining=")
			.Append(iKOOONCBKGC.NICLFLMFEAH)
			.Append(" idleMs=")
			.Append(5000L)
			.Append('\n');
		List<OMEHGPONIBP.OGHAAHJBHMN> gDLGMNDDNFJ = new List<OMEHGPONIBP.OGHAAHJBHMN>();
		stringBuilder.Append("\n== units in world (").Append(readOnlyList.Count).Append(") ==\n");
		for (int j = 0; j < readOnlyList.Count; j++)
		{
			NOIBENINIII nOIBENINIII3 = readOnlyList.get_Item(j) as NOIBENINIII;
			NCKPFMJOBJH nCKPFMJOBJH = nOIBENINIII3?.BLLNJPPEOKF;
			if (nCKPFMJOBJH != null)
			{
				stringBuilder.Append("\n## #").Append(nOIBENINIII3.DECAHODEMEC).Append(nOIBENINIII3.IGIGMFBACPM ? string.Empty : " (dead)");
				OMEHGPONIBP oMEHGPONIBP = nCKPFMJOBJH.GMLKLKAPGJJ;
				if (oMEHGPONIBP != null)
				{
					stringBuilder.Append(' ').Append(oMEHGPONIBP.FOAOBKCPCCJ);
				}
				else
				{
					stringBuilder.Append(" enemy=").Append(nOIBENINIII3.LCJGEJKPIFD?.JMMBCAFFMFE ?? 0).Append(" ai=")
						.Append(nOIBENINIII3.LCJGEJKPIFD?.AKFBPHIKGDJ?.NNCMGOEMLFN ?? "-")
						.Append(" canReturnHome=")
						.Append(nCKPFMJOBJH.IHJCGKDLLNK);
				}
				stringBuilder.Append('\n');
				if (BBKMJOEJEMP.OPPPCKPHBKM(nCKPFMJOBJH, out var HIBJHKBGELE))
				{
					stringBuilder.Append("entry=").Append(HIBJHKBGELE.ToString("F1")).Append('\n');
				}
				stringBuilder.Append("now: ").Append(BBKMJOEJEMP.CNDIBCMHBNL(nCKPFMJOBJH)).Append('\n');
				IAGCAMFNFPJ(stringBuilder, oMEHGPONIBP, gDLGMNDDNFJ);
			}
		}
		IReadOnlyList<OMEHGPONIBP> readOnlyList2 = iKOOONCBKGC.KMHKPCNKPFB;
		stringBuilder.Append("\n== departed units (").Append(readOnlyList2.Count).Append(") ==\n");
		for (int k = 0; k < readOnlyList2.Count; k++)
		{
			OMEHGPONIBP oMEHGPONIBP2 = readOnlyList2.get_Item(k);
			stringBuilder.Append("\n## #").Append(oMEHGPONIBP2.EEKPIJAHOFK).Append(' ')
				.Append(oMEHGPONIBP2.FOAOBKCPCCJ)
				.Append(" departed=")
				.Append(oMEHGPONIBP2.DCAOLGHABMO)
				.Append('\n');
			IAGCAMFNFPJ(stringBuilder, oMEHGPONIBP2, gDLGMNDDNFJ);
		}
		if (!string.IsNullOrEmpty(FGDMIMFMCFD))
		{
			stringBuilder.Append('\n').Append(FGDMIMFMCFD);
			if (FGDMIMFMCFD.get_Chars(FGDMIMFMCFD.Length - 1) != '\n')
			{
				stringBuilder.Append('\n');
			}
		}
		string text = ODIBKEOMJNE;
		Directory.CreateDirectory(text);
		string text2 = Path.Combine(text, $"leash_trace_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
		File.WriteAllText(text2, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		return text2;
	}

	private static void IAGCAMFNFPJ(StringBuilder NLPHAFMBOPM, OMEHGPONIBP GMCJGMBIKIP, List<OMEHGPONIBP.OGHAAHJBHMN> GDLGMNDDNFJ)
	{
		if (GMCJGMBIKIP == null)
		{
			NLPHAFMBOPM.Append("(no trace recorded)\n");
			return;
		}
		if (GMCJGMBIKIP.NJLDLDKFIFG > 0)
		{
			NLPHAFMBOPM.Append("(").Append(GMCJGMBIKIP.NJLDLDKFIFG).Append(" older entries dropped)\n");
		}
		GDLGMNDDNFJ.Clear();
		GMCJGMBIKIP.LAHNGHFCINH(GDLGMNDDNFJ);
		for (int i = 0; i < GDLGMNDDNFJ.Count; i++)
		{
			OMEHGPONIBP.OGHAAHJBHMN oGHAAHJBHMN = GDLGMNDDNFJ.get_Item(i);
			NLPHAFMBOPM.Append(oGHAAHJBHMN.FJGEBJEBPJG.ToString("F2").PadLeft(9)).Append("s [").Append(oGHAAHJBHMN.HPJHGCMDJAB)
				.Append("] ")
				.Append(oGHAAHJBHMN.BJLHMOBMAMJ);
			if (!string.IsNullOrEmpty(oGHAAHJBHMN.AOKHNOKFMIC))
			{
				NLPHAFMBOPM.Append("  | ").Append(oGHAAHJBHMN.AOKHNOKFMIC);
			}
			NLPHAFMBOPM.Append('\n');
		}
	}
}
