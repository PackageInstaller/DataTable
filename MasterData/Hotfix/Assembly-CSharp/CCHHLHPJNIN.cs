using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class CCHHLHPJNIN : global::ONKMKGKDLOA<object>
{
	public enum MLCKNBOHMIN
	{
		Setting,
		Resource
	}

	private MFDMNDHHKHL MPAEEPBKAFK;

	private global::EPGIOMOOBAK<MLCKNBOHMIN, MLCKNBOHMIN> PHKGDBAKJAK;

	private List<global::KMKBDEOCMGL<MLCKNBOHMIN>> HGIHBCLMEKB = new List<global::KMKBDEOCMGL<MLCKNBOHMIN>>();

	[CompilerGenerated]
	private void IFNLMAEAIAB()
	{
		EGPCBGCOIEG();
	}

	protected override void IBFLLHDMMKE()
	{
		base.IBFLLHDMMKE();
	}

	public CCHHLHPJNIN(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		MPAEEPBKAFK = new MFDMNDHHKHL(IIHMKDNGOAA);
		PHKGDBAKJAK = new global::EPGIOMOOBAK<MLCKNBOHMIN, MLCKNBOHMIN>();
		PHKGDBAKJAK.LPGHBBNLIFA(LEDMDHLNKCJ, PAJLEMDGHCA, null, BLJFJJDBHPC);
		PHKGDBAKJAK.MLOGMAKDOEA(MLCKNBOHMIN.Setting);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.LFNCABMEFAG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.OEJGCDJEKOG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.NHFEFEBLOMO).onClick = null;
	}

	private global::ILIPKMFINDP<MLCKNBOHMIN> LEDMDHLNKCJ(MLCKNBOHMIN GGFKMNJJDLE)
	{
		global::KMKBDEOCMGL<MLCKNBOHMIN> kMKBDEOCMGL = new global::KMKBDEOCMGL<MLCKNBOHMIN>(MPAEEPBKAFK.BPFIEJPMONJ.AGKMMNILDEP());
		switch (GGFKMNJJDLE)
		{
		case MLCKNBOHMIN.Setting:
			kMKBDEOCMGL.FEHDHJECLIB(HOMJKCMHFCE.OEFJKLGKDEC(104329));
			break;
		case MLCKNBOHMIN.Resource:
			kMKBDEOCMGL.FEHDHJECLIB(HOMJKCMHFCE.OEFJKLGKDEC(104328));
			break;
		}
		HGIHBCLMEKB.Add(kMKBDEOCMGL);
		return kMKBDEOCMGL;
	}

	private void LOGFNCCFMIC(GameObject ILBHDFODPJI)
	{
		Singleton<GLPNLDJOLPF>.Instance.JILHHGEPGNP(() =>
		{
			//IL_0005: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ < 51)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xBB*/;
		});
	}

	private global::ONKMKGKDLOA<MLCKNBOHMIN> PAJLEMDGHCA(MLCKNBOHMIN PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			MLCKNBOHMIN.Setting => (global::ONKMKGKDLOA<MLCKNBOHMIN>)new DCHEDCGFGJB(MPAEEPBKAFK.LNPFGLMCMJF, CIKOMNEDFOD), 
			MLCKNBOHMIN.Resource => new DONIIBBPKGH(MPAEEPBKAFK.LNPFGLMCMJF, CIKOMNEDFOD)
			{
				EOHCEFFDNDH = () =>
				{
					EGPCBGCOIEG();
				}
			}, 
			_ => null, 
		};
	}

	[CompilerGenerated]
	private void GGKFEKEOJDJ()
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ < 51)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xBB*/;
	}

	[CompilerGenerated]
	private void EGJDJMAMIED(bool COCGMCBLMKI)
	{
		MPAEEPBKAFK.OEJGCDJEKOG.NPHPGCCJMMO(COCGMCBLMKI);
	}

	protected override UniTask ABFGFMNBKDO()
	{
		BAPLPIKFMKH();
		MPAEEPBKAFK.NHFEFEBLOMO.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MPAEEPBKAFK.MIICAGCKKPB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		PHKGDBAKJAK.PPLJNFLDJLE();
		PHKGDBAKJAK.CNMPMJAMKAG.MBIMCDNKBDI?.FJCKNDEFDKB();
		for (int i = 0; i < HGIHBCLMEKB.Count; i++)
		{
			HGIHBCLMEKB.get_Item(i).FPNPPHIPMGF(ECACABAAFDJ: true);
		}
		MPAEEPBKAFK.CAPIFGGBNBA.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MPAEEPBKAFK.JKIMOFLPBBN.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MPAEEPBKAFK.GGGGAJDBJEF.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MPAEEPBKAFK.BAMPNEAOMPD.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MPAEEPBKAFK.LIGJABGOBFI.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MPAEEPBKAFK.JKKDMOLJCLJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MPAEEPBKAFK.GHLINIJBGMB.EJIOKCJNFOL(PHKGDBAKJAK.CNMPMJAMKAG.MEHMEIGAFLP == MLCKNBOHMIN.Resource);
		MPAEEPBKAFK.KBJCNCEBFMM.EJIOKCJNFOL(PHKGDBAKJAK.CNMPMJAMKAG.MEHMEIGAFLP == MLCKNBOHMIN.Resource);
		if (PHKGDBAKJAK.CNMPMJAMKAG.MEHMEIGAFLP == MLCKNBOHMIN.Resource)
		{
			EGPCBGCOIEG();
		}
		return base.ABFGFMNBKDO();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.LFNCABMEFAG).onClick = LIJMECPEEMF;
		MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.OEJGCDJEKOG).onClick = LOGFNCCFMIC;
		MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.NHFEFEBLOMO).onClick = LIKGPBPHAHE;
	}

	[CompilerGenerated]
	private void IJCCCOMFINO()
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ < 51)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xBB*/;
	}

	private void LIJMECPEEMF(GameObject ILBHDFODPJI)
	{
		Singleton<GLPNLDJOLPF>.Instance.POJNEKOHOFC(() =>
		{
			//IL_0005: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ < 51)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xBB*/;
		});
	}

	private void EGPCBGCOIEG()
	{
		MPAEEPBKAFK.LFNCABMEFAG.NPHPGCCJMMO(ResUtils.EGPAAEHCNBF());
		ResUtils.GJHFEEPGKFP((bool COCGMCBLMKI) =>
		{
			MPAEEPBKAFK.OEJGCDJEKOG.NPHPGCCJMMO(COCGMCBLMKI);
		});
	}

	public override void OOBMAFNFHCM()
	{
		base.OOBMAFNFHCM();
	}

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		Singleton<BJMKLHLNMJL>.Instance.NGNMNNJEEIP();
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(108), null, (object o) =>
		{
			Singleton<AccountNetCmdHandler>.Instance.PNIIGKDJKCO();
		});
	}

	private void BLJFJJDBHPC(MLCKNBOHMIN EOIJJAOADOC, MLCKNBOHMIN JEEJEINCEHB)
	{
		if (JEEJEINCEHB == MLCKNBOHMIN.Resource)
		{
			MPAEEPBKAFK.GHLINIJBGMB.EJIOKCJNFOL(JMIBAFKJDJF: true);
			MPAEEPBKAFK.KBJCNCEBFMM.EJIOKCJNFOL(JMIBAFKJDJF: true);
			EGPCBGCOIEG();
		}
		else
		{
			MPAEEPBKAFK.GHLINIJBGMB.EJIOKCJNFOL(JMIBAFKJDJF: false);
			MPAEEPBKAFK.KBJCNCEBFMM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
	}

	protected override UniTask HAPIHHEIADM()
	{
		GIJKHKOKNJF();
		PHKGDBAKJAK.CNMPMJAMKAG.MBIMCDNKBDI?.BNMIMODLHDJ();
		for (int i = 0; i < HGIHBCLMEKB.Count; i++)
		{
			HGIHBCLMEKB.get_Item(i).FPNPPHIPMGF(ECACABAAFDJ: false);
		}
		MPAEEPBKAFK.GHLINIJBGMB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MPAEEPBKAFK.KBJCNCEBFMM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		return base.HAPIHHEIADM();
	}
}
