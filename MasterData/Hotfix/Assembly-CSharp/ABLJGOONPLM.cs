using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ABLJGOONPLM : LBLOGPKEDLI
{
	[CompilerGenerated]
	private sealed class HCFJACEPKDD
	{
		public uint targetId;

		public HCFJACEPKDD()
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

		internal void JFIOHGHCOMB(object o)
		{
			DMAIBPDOCDD.LJDOEGJAKGD.OLENJGDDCHA(GDMIFPMBKHP.InteractiveObject, targetId);
		}
	}

	private const float IEMALINHAOG = 8f;

	private uint DPHKIJKNJMH;

	private ILPGCLCBJNC NEEBPPIPBBP;

	private uint[] GDGKGOFMMGB;

	private bool HCKHNDLOOBC;

	private CNDGKNIKACK DANBGPCHCEB;

	private int JGAOKFOFCOJ;

	private List<(uint, Vector3)> FPCJDGEADHB = new List<(uint, Vector3)>();

	private bool MMHPKGGLNBG;

	private AJKNCHEJGEA AHFNMHACLIN;

	private bool FOMBCDLNPCJ;

	public override BLFLIPEJEAF MJFOKKLDAHN
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override void PBNECOCHBGP(JGPJCNIDCEF JCHFKGHKDAF)
	{
		DPHKIJKNJMH = MAOHHLJACDI.EECLMFDFDOC.NMDDKOLKCLD.PAPJDGEPNMB;
		GDGKGOFMMGB = MAOHHLJACDI.EECLMFDFDOC.NJOBDCOHGKD;
		NEEBPPIPBBP = ILPGCLCBJNC.MBJEKCKOAJM(JCHFKGHKDAF, DPHKIJKNJMH);
		if (NEEBPPIPBBP.FGKPAACLKHF != 0)
		{
			DANBGPCHCEB = new CNDGKNIKACK(NEEBPPIPBBP.FGKPAACLKHF, Vector3.zero, Vector3.zero, MCDJOPLHJDE);
			DANBGPCHCEB.POCADGMDGMN(NKAHDGEKOLI);
			HCKHNDLOOBC = DANBGPCHCEB.IHBMNLAGPCO;
		}
	}

	public override void ABBBNCGFAON()
	{
		if (NEEBPPIPBBP.FGKPAACLKHF != 0 && NEEBPPIPBBP.LPIKNPLDGDJ.Count > 0)
		{
			FPCJDGEADHB.Clear();
			JGAOKFOFCOJ = NEEBPPIPBBP.LPIKNPLDGDJ.Count;
			{
				foreach (uint item in NEEBPPIPBBP.LPIKNPLDGDJ)
				{
					JCFBEKBMEJI.MJPCBDEJIBN.LDKHLADMLFM(EPBPELKCMCK.InteractionDepotId, item, MJNEMKBNKFG);
				}
				return;
			}
		}
		base.ABBBNCGFAON();
	}

	private void DICLHHMAGML()
	{
		MMHPKGGLNBG = true;
		DANBGPCHCEB.IKFEKJOELCN(MAOHHLJACDI.DIMLPEDMIBI.EKJFIIHOJHE(), FPCJDGEADHB.get_Item(0).Item2);
		DANBGPCHCEB.DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		DMAIBPDOCDD.CNEGNMJOJDI.EPCECPPLHCO(GIIJFJBGHPE.COLPDHOGCCB.Camera);
		if (AHFNMHACLIN == null)
		{
			AHFNMHACLIN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(8f, (object BPHHALPPCME) =>
			{
				NKAHDGEKOLI();
			});
		}
		else
		{
			AHFNMHACLIN.ACKDNDALPJL(8f);
		}
	}

	private void AAKHFENLGGP()
	{
		FOMBCDLNPCJ = true;
		uint[] gDGKGOFMMGB = GDGKGOFMMGB;
		foreach (uint iHCHOJFOAAJ in gDGKGOFMMGB)
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(iHCHOJFOAAJ, out var PLJIMODMACH))
			{
				PLJIMODMACH.MOMHFPHDGEO.BHMFPGBDHBB(0f);
				PLJIMODMACH.DIMLPEDMIBI?.DABMFHCKJLB<NNLGHKEADFJ>(GMBCPLHBDMI.DzDecoPerformLocker)?.NBJJHOBMGMO();
			}
			else
			{
				DMAIBPDOCDD.LJDOEGJAKGD.OLENJGDDCHA(GDMIFPMBKHP.InteractiveObject, iHCHOJFOAAJ);
			}
		}
	}

	private void BFEAJENCCFP(uint MDGKPNMCALN)
	{
		HCFJACEPKDD CS_0024_003C_003E8__locals2 = new HCFJACEPKDD();
		CS_0024_003C_003E8__locals2.targetId = MDGKPNMCALN;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object o) =>
		{
			DMAIBPDOCDD.LJDOEGJAKGD.OLENJGDDCHA(GDMIFPMBKHP.InteractiveObject, CS_0024_003C_003E8__locals2.targetId);
		});
	}

	public override void GEBLNEFJAEG(int DCNCKLOKFJM, KEPKGPJDHAP LIGNEHLDCCF)
	{
		switch (LIGNEHLDCCF)
		{
		case KEPKGPJDHAP.FromUpdate:
			if (FPCJDGEADHB.Count > 0)
			{
				DICLHHMAGML();
			}
			break;
		case KEPKGPJDHAP.FromSync:
			if (FOMBCDLNPCJ)
			{
				MCDJOPLHJDE();
			}
			break;
		}
	}

	private void MJNEMKBNKFG(uint IHCHOJFOAAJ, Vector3 OPADFCOKLIM)
	{
		FPCJDGEADHB.Add((IHCHOJFOAAJ, OPADFCOKLIM));
		JGAOKFOFCOJ--;
		if (JGAOKFOFCOJ <= 0)
		{
			if (HCKHNDLOOBC)
			{
				AAKHFENLGGP();
			}
			base.ABBBNCGFAON();
		}
	}

	public ABLJGOONPLM(BDMBBEEBBJP JFBOPDPJMIN)
		: base(JFBOPDPJMIN)
	{
	}

	[CompilerGenerated]
	private void HKELHBFBOGP(object BPHHALPPCME)
	{
		NKAHDGEKOLI();
	}

	private void NKAHDGEKOLI()
	{
		if (AHFNMHACLIN != null)
		{
			if (!AHFNMHACLIN.LLLONELJNAG)
			{
				AHFNMHACLIN.OFCHJEBIIKP();
			}
			AHFNMHACLIN = null;
		}
		if (MMHPKGGLNBG)
		{
			MMHPKGGLNBG = false;
			DMAIBPDOCDD.CNEGNMJOJDI.EPCECPPLHCO(GIIJFJBGHPE.COLPDHOGCCB.Player);
		}
	}

	private void MCDJOPLHJDE()
	{
		FOMBCDLNPCJ = false;
		uint[] gDGKGOFMMGB = GDGKGOFMMGB;
		foreach (uint iHCHOJFOAAJ in gDGKGOFMMGB)
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(iHCHOJFOAAJ, out var PLJIMODMACH))
			{
				PLJIMODMACH.MOMHFPHDGEO.BHMFPGBDHBB();
			}
			DMAIBPDOCDD.LJDOEGJAKGD.OIAAFLKKHGH(GDMIFPMBKHP.InteractiveObject, iHCHOJFOAAJ);
		}
	}
}
