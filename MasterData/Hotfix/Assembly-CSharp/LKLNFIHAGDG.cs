using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public class LKLNFIHAGDG : GFPKAOMCCAD
{
	[CompilerGenerated]
	private sealed class EAMELOFFHCP
	{
		public NOIBENINIII player;

		internal void EAKOFJPALGA()
		{
			IFDFPIGHBAG.AOENIADPBDK(player.EJNJEKKMDMC, player.COAJIAIFHLN.NNIKPDKALCI, player.COAJIAIFHLN.GKNDENADGJN, JKALMNLNOGN.MoveStateWalk);
		}

		public EAMELOFFHCP()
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

	private Vector3 NDJJHOAGHHO;

	public static void OONADBGAAEP(Vector3 NDJJHOAGHHO)
	{
		EAMELOFFHCP CS_0024_003C_003E8__locals17 = new EAMELOFFHCP();
		CS_0024_003C_003E8__locals17.player = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (CS_0024_003C_003E8__locals17.player?.COAJIAIFHLN == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Teleport] Local player position is unavailable");
			return;
		}
		fixV3 fixV4 = fixV3.EPKDOJLJKKD(NDJJHOAGHHO.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB);
		if (CS_0024_003C_003E8__locals17.player.FEFHBDAHJNK != null && !CS_0024_003C_003E8__locals17.player.FEFHBDAHJNK.FOBPJKHOMBP && !CS_0024_003C_003E8__locals17.player.PCEENLDJAOB)
		{
			AGHPFPLIHLN eFNIKCHMADF = CS_0024_003C_003E8__locals17.player.EFNIKCHMADF;
			if (eFNIKCHMADF == null || !eFNIKCHMADF.KHPDGHODMFO)
			{
				FNHMGGCMMBG hPMHAMDGPII = CS_0024_003C_003E8__locals17.player.HPMHAMDGPII;
				if (hPMHAMDGPII == null || !hPMHAMDGPII.EOCNMDCIAOH)
				{
					CS_0024_003C_003E8__locals17.player.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Server).IKFEKJOELCN(fixV4);
					PJOIKHJECGH pJOIKHJECGH = new PJOIKHJECGH
					{
						HLPEHODEAKL = true,
						NKFBJONOBFP = true
					};
					pJOIKHJECGH.JEKAPBCHDAD(new FCGMMEFHDKB(NDJJHOAGHHO, CS_0024_003C_003E8__locals17.player));
					pJOIKHJECGH.KNGEEAGMJOE = () =>
					{
						IFDFPIGHBAG.AOENIADPBDK(CS_0024_003C_003E8__locals17.player.EJNJEKKMDMC, CS_0024_003C_003E8__locals17.player.COAJIAIFHLN.NNIKPDKALCI, CS_0024_003C_003E8__locals17.player.COAJIAIFHLN.GKNDENADGJN, JKALMNLNOGN.MoveStateWalk);
					};
					CS_0024_003C_003E8__locals17.player.FEFHBDAHJNK.PADJHECFOCO(pJOIKHJECGH);
					return;
				}
			}
		}
		CS_0024_003C_003E8__locals17.player.COAJIAIFHLN.EDIEEOPCNLN(fixV4, IDPCGPNFNAE.Server);
		CS_0024_003C_003E8__locals17.player.HPMHAMDGPII?.FLFNHADCIIH?.IDLBIJPGCDD<BLFMFCBHAJC>()?.ECJLBFGJFAI();
		CS_0024_003C_003E8__locals17.player.FEFHBDAHJNK?.JCNCCCDAHJF();
		CS_0024_003C_003E8__locals17.player.FEFHBDAHJNK?.OFCHJEBIIKP();
	}

	public void KIENALJFGEE(Vector3 AIKBEILBMJH)
	{
		NDJJHOAGHHO = AIKBEILBMJH;
	}

	public sealed override void CGOLMBEAJIA(NOIBENINIII DKCCIKDMMLJ)
	{
	}

	public LKLNFIHAGDG(Vector3 AIKBEILBMJH)
	{
		NDJJHOAGHHO = AIKBEILBMJH;
	}
}
