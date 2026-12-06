using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class EPGMGGKBELD : PFBMJGNNMAN
{
	[CompilerGenerated]
	private sealed class DMIOBNIFHBL
	{
		public EPGMGGKBELD _003C_003E4__this;

		public bool showMapInfo;

		public DMIOBNIFHBL()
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

		internal void OOKPOCKGBOO()
		{
			_003C_003E4__this.DNEKEKKNIBH(IHFBLBCKPEO.DzStart);
			if (_003C_003E4__this.BHOOOODHACL.TryGetValue(IHFBLBCKPEO.DzMainTipsDialog, out var value))
			{
				value.FPNPPHIPMGF(ECACABAAFDJ: true);
				value.PIBAGGFGAMD();
			}
			if (_003C_003E4__this.BHOOOODHACL.TryGetValue(IHFBLBCKPEO.DzCameraState, out var value2))
			{
				value2.FPNPPHIPMGF(ECACABAAFDJ: true);
				value2.PIBAGGFGAMD();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(110045u, null);
			if (showMapInfo)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000029u, null);
			}
		}
	}

	private bool AEGLHKANJBO;

	private bool MJHDCBBHNNO;

	private HashSet<IHFBLBCKPEO> EICNBHJGPDG = new HashSet<IHFBLBCKPEO>();

	private Dictionary<IHFBLBCKPEO, GMCHOKOPEID> BHOOOODHACL = new Dictionary<IHFBLBCKPEO, GMCHOKOPEID>();

	private NICIGELIEIJ GDDIBCLHPKK;

	public override void NICOKPIEMHN()
	{
		GGMBBFPLMHH();
		AEGLHKANJBO = true;
		foreach (GMCHOKOPEID value in BHOOOODHACL.Values)
		{
			value.NIJCKENBIHJ();
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000008u, CNDEPJIDGGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000009u, ADPGECBFCEN);
	}

	public override void FLEEKHBILKG()
	{
		GDDIBCLHPKK = new NICIGELIEIJ(this);
		MPODFNIIGGC(IHFBLBCKPEO.DzStart, ECACABAAFDJ: false);
		MPODFNIIGGC(IHFBLBCKPEO.DzMainTipsDialog, ECACABAAFDJ: false);
		MPODFNIIGGC(IHFBLBCKPEO.DzCameraState, ECACABAAFDJ: false);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!MJHDCBBHNNO || AEGLHKANJBO)
		{
			return;
		}
		foreach (IHFBLBCKPEO item in EICNBHJGPDG)
		{
			ACCFEBJPNDO(item);
		}
		EICNBHJGPDG.Clear();
		foreach (GMCHOKOPEID value in BHOOOODHACL.Values)
		{
			value.Update(PHLIBECGKMO);
		}
	}

	public void EGKKOMFFJDB(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BBMNEBPFMPL)
	{
	}

	public void DNEKEKKNIBH(IHFBLBCKPEO PEBIEFNMIGM)
	{
		EICNBHJGPDG.Add(PEBIEFNMIGM);
	}

	private void ADPGECBFCEN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DMIOBNIFHBL dMIOBNIFHBL = new DMIOBNIFHBL();
		dMIOBNIFHBL._003C_003E4__this = this;
		GDDIBCLHPKK.IAEAODFINFO((GameObject)DKMPBDOFJNA.PGLIFEADPLM);
		bool flag = DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsReconnectDzGame);
		dMIOBNIFHBL.showMapInfo = !flag && DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzEthnic;
		new OKJKJNMNNEL(() =>
		{
			dMIOBNIFHBL._003C_003E4__this.DNEKEKKNIBH(IHFBLBCKPEO.DzStart);
			if (dMIOBNIFHBL._003C_003E4__this.BHOOOODHACL.TryGetValue(IHFBLBCKPEO.DzMainTipsDialog, out var value))
			{
				value.FPNPPHIPMGF(ECACABAAFDJ: true);
				value.PIBAGGFGAMD();
			}
			if (dMIOBNIFHBL._003C_003E4__this.BHOOOODHACL.TryGetValue(IHFBLBCKPEO.DzCameraState, out var value2))
			{
				value2.FPNPPHIPMGF(ECACABAAFDJ: true);
				value2.PIBAGGFGAMD();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(110045u, null);
			if (dMIOBNIFHBL.showMapInfo)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000029u, null);
			}
		}).DKFGGMGIDHM(IHFBLBCKPEO.DzStart);
	}

	public override void GHPCAEGMIMN()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000009u, ADPGECBFCEN);
		Singleton<MessageSystemEx>.Instance.AddListener(1000008u, CNDEPJIDGGM);
	}

	public void OGOCLLGKOKB()
	{
		MJHDCBBHNNO = true;
		if (BHOOOODHACL.TryGetValue(IHFBLBCKPEO.DzStart, out var value))
		{
			value.FPNPPHIPMGF(ECACABAAFDJ: true);
			value.PIBAGGFGAMD();
		}
	}

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzGameSettle) && (BLBAOLKJKLI.DIELMGHDLAP || DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF != NODFEJPDEFA.DzCar))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, true, CPNPJMDIHLD.InDzBattle);
			if (BHOOOODHACL.TryGetValue(IHFBLBCKPEO.DzCameraState, out var value))
			{
				value.FPNPPHIPMGF(ECACABAAFDJ: true);
				value.PIBAGGFGAMD();
			}
		}
	}

	public void CHKBGALPBCC()
	{
		if (BHOOOODHACL.TryGetValue(IHFBLBCKPEO.DzMainTipsDialog, out var value))
		{
			value.GGMBBFPLMHH();
		}
	}

	public void MPODFNIIGGC(IHFBLBCKPEO PEBIEFNMIGM, bool ECACABAAFDJ = true, bool EJFEMFMGODJ = false)
	{
		if (BHOOOODHACL.ContainsKey(PEBIEFNMIGM))
		{
			LoggerHelper.Error($"重复添加此类表演者，dzPerformType:{PEBIEFNMIGM}");
			return;
		}
		GMCHOKOPEID gMCHOKOPEID = new GMCHOKOPEID();
		gMCHOKOPEID.FPNPPHIPMGF(ECACABAAFDJ);
		gMCHOKOPEID.AHNFMFJOCDD(EJFEMFMGODJ);
		BHOOOODHACL.Add(PEBIEFNMIGM, gMCHOKOPEID);
	}

	public void ACCFEBJPNDO(IHFBLBCKPEO PEBIEFNMIGM)
	{
		if (!BHOOOODHACL.ContainsKey(PEBIEFNMIGM))
		{
			LoggerHelper.Error($"没有添加此类表演者，移除失败，dzPerformType:{PEBIEFNMIGM}");
			return;
		}
		BHOOOODHACL.get_Item(PEBIEFNMIGM).NIJCKENBIHJ();
		BHOOOODHACL.Remove(PEBIEFNMIGM);
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, false, CPNPJMDIHLD.InDzBattle);
		foreach (GMCHOKOPEID value in BHOOOODHACL.Values)
		{
			value.FPNPPHIPMGF(ECACABAAFDJ: false);
		}
	}

	private void GGMBBFPLMHH()
	{
		foreach (GMCHOKOPEID value in BHOOOODHACL.Values)
		{
			value.GGMBBFPLMHH();
		}
	}

	public void BBFCNOCJFFF(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BBMNEBPFMPL)
	{
		foreach (GMCHOKOPEID value in BHOOOODHACL.Values)
		{
			if (value.NLJHCANPAJO is MEJLAAEMNJB mEJLAAEMNJB && mEJLAAEMNJB.MBCIGPCPKGD(BBMNEBPFMPL))
			{
				mEJLAAEMNJB.HOBJOPKIAIN(DMABCFMOFHP: true);
			}
		}
	}

	public void BINKAFDADCM(IHFBLBCKPEO PEBIEFNMIGM, BPDMJCEPANF BOPHBKDDLNI)
	{
		if (BHOOOODHACL.TryGetValue(PEBIEFNMIGM, out var value))
		{
			value.HJHPGPOBCNK(BOPHBKDDLNI);
			if (value.CFMOLPEIGBJ)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine($"[B_LOG] 暗区 PerformNodeExecutor, type({PEBIEFNMIGM}):");
				value.MGJHMHJCICJ(stringBuilder);
			}
		}
	}

	public bool NKELJAFCIED(IHFBLBCKPEO PEBIEFNMIGM, out GMCHOKOPEID NMKKGABGLBH)
	{
		return BHOOOODHACL.TryGetValue(PEBIEFNMIGM, out NMKKGABGLBH);
	}

	private void CNDEPJIDGGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzGameSettle) && BHOOOODHACL.TryGetValue(IHFBLBCKPEO.DzMainTipsDialog, out var value))
		{
			value.FPNPPHIPMGF(ECACABAAFDJ: true);
			value.PIBAGGFGAMD();
		}
	}
}
