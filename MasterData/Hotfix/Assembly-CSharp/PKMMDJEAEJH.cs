using System.Collections.Generic;
using System.Diagnostics;
using LogEngine;
using UnityEngine;

public class PKMMDJEAEJH : BGNHLBBMIAL
{
	private uint KKCEFCMAOEJ;

	private MDJCKLFHKFC IJENDJACFMD;

	private List<NLNOBANFGHG> DMDLPOAJLHA;

	protected override uint KOADEIGFGMP => KKCEFCMAOEJ;

	protected override List<NLNOBANFGHG> OGDBPDLFLEA => DMDLPOAJLHA;

	public override bool LCNBMABLKPC => true;

	public override void EJKACELDLFE()
	{
		JIGGOPONGPN(new MEEAPLAMAPD
		{
			LNOOKDODCKB = IJENDJACFMD
		});
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private static void OKAJHJGJPAN(int OGEENPOFACC)
	{
		if (OGEENPOFACC < 0 || OGEENPOFACC > 1000)
		{
			LoggerHelper.Error($"[DarKovOp] BulletHit.damage_decay 越界 value={OGEENPOFACC} 允许区间=[0,{1000}]" + "，千分比字段越界只可能是上报路径上又换算了一次，服务端按同一套配置复算必然对不上账");
		}
	}

	protected override void OBHDEJPIIHL()
	{
		NNABMOBNCML(DMDLPOAJLHA);
	}

	protected override bool FEIBPPLPJJF()
	{
		return true;
	}

	protected override void DMHFBALIHPG()
	{
		JGENOOKCDCF(DMDLPOAJLHA, OBLPGKNMAGO: true);
	}

	protected override void BLDAIEKGHJG()
	{
		JGENOOKCDCF(DMDLPOAJLHA, OBLPGKNMAGO: false);
	}

	public override void AIIBAAAOEDI()
	{
	}

	public unsafe PKMMDJEAEJH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE3*/;
	}

	protected override void GOKOCNLLLKJ(BAHDMNOPHGH FFGMMGJLELC)
	{
		LEAICBGAHCB(DMDLPOAJLHA);
	}

	public PKMMDJEAEJH FEFCMDCNIAL(uint MKCJOCBBDMM, uint LICLLHBLMAP, uint BLPNEFLEBLC, bool DFOHHLDOJHC, int LOKMLJIFKIO, bool GKHMECDGIPG, Vector3 JFJOLKAKLIE, Dictionary<int, int> DCIAPEFGHDL = null, bool OPMMEAEIHAH = false, Vector3? KDOGBLGEPFJ = null, bool CDIDCFPBEHB = false, int OGEENPOFACC = 1000, int HNHCCAJFDEG = 0, List<uint> BCCNKFCBCFJ = null, NLNOBANFGHG HBPIDIGCCAA = null)
	{
		KKCEFCMAOEJ = MKCJOCBBDMM;
		uint num = 0u;
		if (CDIDCFPBEHB)
		{
			num |= 1;
		}
		if (OGEENPOFACC != 1000)
		{
			num |= 2;
		}
		IJENDJACFMD = new MDJCKLFHKFC
		{
			OEGEIPJPMFH = LICLLHBLMAP,
			BHIOBENDMLP = BLPNEFLEBLC,
			DOIKNOJGGDL = LOKMLJIFKIO,
			FBNGPDLOGJI = DFOHHLDOJHC,
			LCHNGBEKAGI = ((BLPNEFLEBLC != 0) ? NFLFABMOIHN.CGGGOHOJPGL(IFDFPIGHBAG.JGOBFFOHCHL?.ENIPBCKKFFB ?? 0, NFLFABMOIHN.DGAPPPDCFAD(OPMMEAEIHAH)) : 0u),
			MIOJKMECLEO = num,
			PGHDMHHPBCD = HNHCCAJFDEG,
			BFOOLIADKKB = OGEENPOFACC
		};
		if (KDOGBLGEPFJ.HasValue)
		{
			IJENDJACFMD.HNEDANLHLHP = KDOGBLGEPFJ.Value.AEMJODJAIPA();
		}
		if (BCCNKFCBCFJ != null)
		{
			IJENDJACFMD.NBLJEGMCCML.AddRange(BCCNKFCBCFJ);
		}
		if (GKHMECDGIPG)
		{
			IJENDJACFMD.GCBNNBNEIDI = JFJOLKAKLIE.AEMJODJAIPA();
		}
		if (DCIAPEFGHDL != null)
		{
			foreach (KeyValuePair<int, int> item in DCIAPEFGHDL)
			{
				if (item.Key != 0)
				{
					IJENDJACFMD.DMLLCKODJPJ.Add(new FCCBPBKGKCN
					{
						BJHIGAPDGBP = item.Key,
						DNKINNAGKKE = item.Value
					});
				}
			}
		}
		if (HBPIDIGCCAA != null)
		{
			if (DMDLPOAJLHA == null)
			{
				DMDLPOAJLHA = new List<NLNOBANFGHG>();
			}
			DMDLPOAJLHA.Add(HBPIDIGCCAA);
		}
		return this;
	}

	public override void KDOAIAJNBPB(uint OHIEAEDCIGB)
	{
		if (DMDLPOAJLHA == null)
		{
			return;
		}
		foreach (NLNOBANFGHG item in DMDLPOAJLHA)
		{
			item.CCHLCPIKCCH(OHIEAEDCIGB, IAFJDOGNNLM.JFDBEBMJNEE);
			if (item.AHJPDMPGKDO == 1001)
			{
				DebugDarKovCalculate.FAGIEJBBLFA(OHIEAEDCIGB, item.ACIBPBNJPFD, item.JMICAHDKNCE, item.NLFABMFOEDH, item.FMJHLHDGAPD);
			}
		}
	}

	protected override void OLBDJFHGJFG()
	{
		OPDPDIECGLO(DMDLPOAJLHA);
	}

	protected override void MHEEICBDOEE()
	{
		IJENDJACFMD = null;
		KKCEFCMAOEJ = 0u;
		if (DMDLPOAJLHA != null)
		{
			DMMLHHHGHOH(DMDLPOAJLHA);
			DMDLPOAJLHA.Clear();
			DMDLPOAJLHA = null;
		}
	}
}
