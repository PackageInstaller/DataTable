using System.Collections.Generic;
using Cinemachine;
using GF2.FixedMath;
using UnityEngine;

public class BKLABHAFBJA : OCFOJOHFIGM
{
	private CinemachineCustomConfiner APLKAFLIJLH;

	private bool KLAENFIBNLO;

	private List<IIOJAFBIFDB> FPLOJJLALDF;

	public override string GDFKCANJPHO => "CMTopViewCamera";

	public override JFMFIBLOPCJ NEEEBMNANPD
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	private bool FOILFIGDNKA(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		MBLPKENIAKM(BJGCNJKPAGC);
		return true;
	}

	private bool BNNGFBOANFK(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		CinemachineBrain component = NKKIJGDCLGA.NKAPEHMHMDB.GetComponent<CinemachineBrain>();
		if ((bool)component)
		{
			BNNGFBOANFK(0f);
			component.ManualUpdate();
			BNNGFBOANFK(1f);
			return true;
		}
		return false;
	}

	protected override void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
		base.MADNNPCIJGL(LCHDHKPOFMB);
		if (BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.DIMLPEDMIBI.HKIAHPPIIPP)
		{
			MBLPKENIAKM(BJGCNJKPAGC);
		}
		APLKAFLIJLH = MNCGEGOLCPO.GetComponent<CinemachineCustomConfiner>();
		APLKAFLIJLH.OICKKMCHFEE(FPLOJJLALDF);
	}

	private bool MLBDFICKKCF(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		MBLPKENIAKM(BJGCNJKPAGC);
		return true;
	}

	private bool BENPIOLFCNL(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		OBOONDNMPED<GDEDDGIKKPD>();
		CBKKMGEBFPF("CameraEffectConfig", AKFBPHIKGDJ);
		return true;
	}

	protected override void BACOJANLEIE()
	{
		base.BACOJANLEIE();
		NIMAJCCANDJ(1101003u, APOJJPILAAK);
		NIMAJCCANDJ(1100021u, BNNGFBOANFK);
		NIMAJCCANDJ(1110003u, BENPIOLFCNL);
		NIMAJCCANDJ(1000062u, FOILFIGDNKA);
		NIMAJCCANDJ(1110005u, OADOGLKCEPP);
		NIMAJCCANDJ(2000043u, ANBLEHAKMJK);
		NIMAJCCANDJ(2000044u, MLBDFICKKCF);
	}

	private bool APOJJPILAAK(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (4294967202u <= 4294967202u)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Read out of bounds.*/;
	}

	private void LLGFIJELPAG(List<BOGLKKHBNEL> PNALLEPMBIM)
	{
		FPLOJJLALDF = new List<IIOJAFBIFDB>();
		for (int i = 0; i < PNALLEPMBIM.Count; i++)
		{
			BOGLKKHBNEL bOGLKKHBNEL = PNALLEPMBIM.get_Item(i);
			Bounds cDNBHCNCOFM = default;
			fix64 fix65 = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(bOGLKKHBNEL.LECFINBNEIO.x), IPDOOONLBFL.PLPKEGNMGJD);
			fix64 fix66 = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(bOGLKKHBNEL.LECFINBNEIO.z), IPDOOONLBFL.PLPKEGNMGJD);
			fix64 fix67 = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(bOGLKKHBNEL.EGJKHBMFPOB.x), IPDOOONLBFL.PLPKEGNMGJD);
			fix64 fix68 = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(bOGLKKHBNEL.EGJKHBMFPOB.z), IPDOOONLBFL.PLPKEGNMGJD);
			Vector3 min = new Vector3(fix65.AEGDKGKFIEC(), 0f, fix66.AEGDKGKFIEC());
			cDNBHCNCOFM.SetMinMax(max: new Vector3(min.x + fix67.AEGDKGKFIEC(), 0f, min.z + fix68.AEGDKGKFIEC()), min: min);
			IIOJAFBIFDB item = new IIOJAFBIFDB
			{
				CDNBHCNCOFM = cDNBHCNCOFM,
				JFDBEBMJNEE = i
			};
			FPLOJJLALDF.Add(item);
		}
	}

	protected virtual void KPHJFENMGCF()
	{
		MBLPKENIAKM(BJGCNJKPAGC);
	}

	private bool ANBLEHAKMJK(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		MBLPKENIAKM(DMAIBPDOCDD.LHPMBLEIAIJ.NNJCNLKGHFA);
		return true;
	}

	private bool OADOGLKCEPP(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (4294967205u <= 4294967205u)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Read out of bounds.*/;
	}

	protected override void FFCKIDCPOGO()
	{
		base.FFCKIDCPOGO();
		LLGFIJELPAG(DMAIBPDOCDD.JOFCDBFLMNO.PNALLEPMBIM);
		POKNMPLHGLK(1101003u, APOJJPILAAK);
		POKNMPLHGLK(1100021u, BNNGFBOANFK);
		POKNMPLHGLK(1110003u, BENPIOLFCNL);
		POKNMPLHGLK(1000062u, FOILFIGDNKA);
		POKNMPLHGLK(1110005u, OADOGLKCEPP);
		POKNMPLHGLK(2000043u, ANBLEHAKMJK);
		POKNMPLHGLK(2000044u, MLBDFICKKCF);
	}
}
