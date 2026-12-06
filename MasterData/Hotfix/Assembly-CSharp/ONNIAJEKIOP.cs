using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public sealed class ONNIAJEKIOP
{
	private const float MFCPEEGNIEJ = 0.05f;

	private const float FMJBEMNONPB = 1f;

	private const float IMMOJDHLDLB = 1f;

	private const float GGCBMGJNCGP = 3.5f;

	private const float EBOGPKLLEGE = 0.6f;

	private static ONNIAJEKIOP OIOHEMPBFEA;

	private readonly NOIBENINIII DNCPDCJEAIG;

	private readonly CLGJBPHIDFJ POEEIJICKCL;

	private bool CIAKIKCNICB;

	private bool EBNINGNGJOD;

	private bool ICJIPPFMOLC;

	private Vector3 IEDEGDABNKI = Vector3.forward;

	private Vector3 MOAOKAFACHJ;

	private Vector3 GAOPDDANJBN;

	private bool BGEIPMGJGHF;

	private float HNJDINPEKEP;

	private float AANALADKLIJ;

	private float OFPLFKKBPGL;

	private float DLDMGMIOCHL;

	private float GEKOFJOCLAK;

	private IACFAEMGIAP EBFLOFOHBLI = IACFAEMGIAP.Failed;

	private ONLHGOEEJGA KEGJCFLHMGI;

	private EEPFACLAADJ JPEIDKIBCCP;

	private bool GBMIPHOAHLL;

	private readonly List<Vector3> BENNBGKEIPA = new List<Vector3>(8);

	private NavMeshPathStatus HNBBCEMBKBK = NavMeshPathStatus.PathInvalid;

	private bool AKIDPPAMMBK;

	private bool GMDFAACLFFD;

	[CompilerGenerated]
	private string GOCIOFEJJMN__BackingField = string.Empty;

	public bool PKDGPAJBEAC => CIAKIKCNICB;

	public string EHJKLDLPGOC
	{
		[CompilerGenerated]
		get
		{
			return GOCIOFEJJMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GOCIOFEJJMN__BackingField = value;
		}
	}

	internal Vector3 CKODOHIKMIF => MOAOKAFACHJ;

	public bool HLEBLOCCDLM(Vector3 NPGHEPHNCFE, Vector3 JAHKKHCNIIK)
	{
		NPGHEPHNCFE.y = 0f;
		if (NPGHEPHNCFE.sqrMagnitude < 0.0001f)
		{
			EHJKLDLPGOC = "定向方向非法";
			return false;
		}
		return KFIIBCOANPN(JAHKKHCNIIK, DIJBFIDAPDK: true, NPGHEPHNCFE.normalized);
	}

	private void DKIKOPNMBOP()
	{
		if (DNCPDCJEAIG?.HPMHAMDGPII?.JMPFMEIHELG != null)
		{
			DNCPDCJEAIG.JCOLNIOJDID?.LMLJCKHHONP<GEBJIEOECGK>(default);
		}
	}

	public void OFCHJEBIIKP()
	{
		if (CIAKIKCNICB)
		{
			CIAKIKCNICB = false;
			DKIKOPNMBOP();
			if (JPEIDKIBCCP != null)
			{
				JPEIDKIBCCP.MNJMLNNGHEL(EOODBPBMAJJ: true);
				JPEIDKIBCCP.JDAABADJCON();
				JPEIDKIBCCP = null;
				GBMIPHOAHLL = false;
			}
			if (KEGJCFLHMGI != null)
			{
				NPHPDHIIIJA();
				KEGJCFLHMGI.LOKAEJNPPEO.DDFFPKBKAHM(MBKAAMJMAKE.Turn);
				KEGJCFLHMGI = null;
			}
			if (OIOHEMPBFEA == this)
			{
				OIOHEMPBFEA = null;
			}
		}
	}

	public void LAPHJEDABLG()
	{
		if (CIAKIKCNICB && !EBNINGNGJOD)
		{
			EBNINGNGJOD = true;
			BGEIPMGJGHF = false;
			HNJDINPEKEP = 0f;
			DKIKOPNMBOP();
		}
	}

	private bool KFIIBCOANPN(Vector3 JAHKKHCNIIK, bool DIJBFIDAPDK, Vector3 ACCPPFCJFKG)
	{
		if (DNCPDCJEAIG == null || DNCPDCJEAIG.EOOGFICNNAN != GAOIAFMJJNA.UnitCharacter)
		{
			EHJKLDLPGOC = "owner非法(仅支持主控玩家)";
			ICGIBJMKKJL.HCACLDKOOCC("[AutoMove] start rejected: " + EHJKLDLPGOC);
			return false;
		}
		if (OIOHEMPBFEA != null && OIOHEMPBFEA != this && OIOHEMPBFEA.CIAKIKCNICB)
		{
			EHJKLDLPGOC = "令牌被占(已有自动移动在跑)";
			return false;
		}
		OIOHEMPBFEA = this;
		CIAKIKCNICB = true;
		EBNINGNGJOD = false;
		ICJIPPFMOLC = DIJBFIDAPDK;
		IEDEGDABNKI = ACCPPFCJFKG;
		MOAOKAFACHJ = JAHKKHCNIIK;
		BGEIPMGJGHF = false;
		HNJDINPEKEP = 0f;
		AANALADKLIJ = 0f;
		OFPLFKKBPGL = float.MaxValue;
		DLDMGMIOCHL = 0f;
		GEKOFJOCLAK = 0f;
		GMDFAACLFFD = false;
		EHJKLDLPGOC = string.Empty;
		if (KEGJCFLHMGI == null && DNCPDCJEAIG.JOHAFKBDFPB != null && DNCPDCJEAIG.JOHAFKBDFPB.EJFKOLNJNDA<ONLHGOEEJGA>(out var DMLAAAJAFLL) && !DMLAAAJAFLL.FHIFGJBKDJI(MBKAAMJMAKE.Turn))
		{
			DMLAAAJAFLL.LOKAEJNPPEO.HHMAJHLPDKB(MBKAAMJMAKE.Turn);
			KEGJCFLHMGI = DMLAAAJAFLL;
		}
		GBMIPHOAHLL = false;
		if (!DIJBFIDAPDK)
		{
			JPEIDKIBCCP = ((DNCPDCJEAIG.NKGLAKNLJJM != null && DNCPDCJEAIG.NKGLAKNLJJM.DIMLPEDMIBI != null) ? DNCPDCJEAIG.NKGLAKNLJJM.DIMLPEDMIBI.KCIBLBOIOAI : null);
			if (JPEIDKIBCCP != null)
			{
				Vector3 vector = DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI;
				JPEIDKIBCCP.LPCOJDGNNMN();
				if (!JPEIDKIBCCP.GKGMGAFJGBN())
				{
					JPEIDKIBCCP.HCJLOIEOMLM(vector);
				}
				float gMLNMKJCLGK = ((DNCPDCJEAIG.JOHAFKBDFPB != null) ? Mathf.Max(1f, DNCPDCJEAIG.JOHAFKBDFPB.OFBFKJNBMNL()) : 3.5f);
				JPEIDKIBCCP.PCPEDOIFLDN(gMLNMKJCLGK, 0.08f);
				JPEIDKIBCCP.HCHJBPBDNKC(vector);
				GBMIPHOAHLL = JPEIDKIBCCP.PJBCMAGFKML(JAHKKHCNIIK);
				if (!GBMIPHOAHLL)
				{
					ICGIBJMKKJL.JDBICMFCDPD("[AutoMove] nav destination rejected, fallback to straight line");
				}
				else if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move))
				{
					BENNBGKEIPA.Clear();
					int num = JPEIDKIBCCP.IGFENKFIKDN(BENNBGKEIPA);
					if (num > 0)
					{
						BENNBGKEIPA.get_Item(num - 1);
					}
					JPEIDKIBCCP.MDIFHKFIBFH(out var _, out var _, out var _);
				}
			}
		}
		return true;
	}

	private IACFAEMGIAP HJHNNCMCBGH(IACFAEMGIAP PLDNADKNAIA, string MOCNOCHBIGD)
	{
		EHJKLDLPGOC = MOCNOCHBIGD;
		EBFLOFOHBLI = PLDNADKNAIA;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move);
		OFCHJEBIIKP();
		return PLDNADKNAIA;
	}

	public bool Start(Vector3 JAHKKHCNIIK)
	{
		return KFIIBCOANPN(JAHKKHCNIIK, DIJBFIDAPDK: false, Vector3.forward);
	}

	private static Vector3 CHFJPDJNOMC(Vector3 NECKPKCEBJM)
	{
		NECKPKCEBJM.y = 0f;
		return NECKPKCEBJM;
	}

	public IACFAEMGIAP OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (!CIAKIKCNICB)
		{
			return EBFLOFOHBLI;
		}
		if (DNCPDCJEAIG == null || DNCPDCJEAIG.EFNIKCHMADF == null || DNCPDCJEAIG.EFNIKCHMADF.LADOMFNPHAO)
		{
			return HJHNNCMCBGH(IACFAEMGIAP.Failed, "owner失效或已死亡");
		}
		Vector3 vector = DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI;
		if (!IAAJCMKPMCF.NKAHOCPBFMM(DNCPDCJEAIG))
		{
			if (!EBNINGNGJOD)
			{
				EBNINGNGJOD = true;
				ICGIBJMKKJL.JDBICMFCDPD($"[AutoMoveProbe] suspend enter goal={MOAOKAFACHJ}");
				DKIKOPNMBOP();
			}
			GEKOFJOCLAK += PHLIBECGKMO;
			if (POEEIJICKCL.BMCBPMKAMEA > 0f && GEKOFJOCLAK > POEEIJICKCL.BMCBPMKAMEA)
			{
				return HJHNNCMCBGH(IACFAEMGIAP.Failed, $"持续不可动超时({POEEIJICKCL.BMCBPMKAMEA:F0}s)");
			}
			BGEIPMGJGHF = false;
			return IACFAEMGIAP.Suspended;
		}
		if (EBNINGNGJOD)
		{
			EBNINGNGJOD = false;
			ICGIBJMKKJL.JDBICMFCDPD($"[AutoMoveProbe] suspend resume held={GEKOFJOCLAK:F2}s");
			GEKOFJOCLAK = 0f;
		}
		DLDMGMIOCHL += PHLIBECGKMO;
		if (POEEIJICKCL.MKLMLMEMDEG > 0f && DLDMGMIOCHL > POEEIJICKCL.MKLMLMEMDEG)
		{
			return HJHNNCMCBGH(IACFAEMGIAP.Failed, $"总时长超时({POEEIJICKCL.MKLMLMEMDEG:F0}s)");
		}
		if (BGEIPMGJGHF)
		{
			HNJDINPEKEP = Mathf.Min(CHFJPDJNOMC(vector - GAOPDDANJBN).magnitude, 1f);
		}
		GAOPDDANJBN = vector;
		BGEIPMGJGHF = true;
		bool flag = false;
		Vector3 CMFLMCPLOMG = Vector3.zero;
		NavMeshPathStatus PNOBDELEFLA = NavMeshPathStatus.PathInvalid;
		float CALAODAGCKP = 0f;
		if (!ICJIPPFMOLC && GBMIPHOAHLL && JPEIDKIBCCP != null)
		{
			JPEIDKIBCCP.HCHJBPBDNKC(vector);
			flag = JPEIDKIBCCP.MDIFHKFIBFH(out CMFLMCPLOMG, out PNOBDELEFLA, out CALAODAGCKP);
		}
		bool flag2 = flag && PNOBDELEFLA != NavMeshPathStatus.PathInvalid;
		if (flag2 && JPEIDKIBCCP.JNLELNLOGKI(out var JCECOLIPJCB))
		{
			float magnitude = CHFJPDJNOMC(JCECOLIPJCB - MOAOKAFACHJ).magnitude;
			if (!GMDFAACLFFD)
			{
				GMDFAACLFFD = true;
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move);
				float num = Mathf.Max(POEEIJICKCL.JPIHHAFHJIN, 0.05f);
				if (magnitude > num)
				{
					ICGIBJMKKJL.JDBICMFCDPD($"[AutoMove] goal off walkable mesh by {magnitude:F2}m" + $" > reach {num:F2}m, unreachable, goal={MOAOKAFACHJ}");
				}
			}
			if (magnitude > 1f)
			{
				flag2 = false;
			}
		}
		float magnitude2 = CHFJPDJNOMC(vector - MOAOKAFACHJ).magnitude;
		float num2 = magnitude2;
		if (flag2 && CALAODAGCKP > 0f && !float.IsInfinity(CALAODAGCKP))
		{
			num2 = CALAODAGCKP;
		}
		if (!ICJIPPFMOLC)
		{
			float num3 = Mathf.Max(Mathf.Max(POEEIJICKCL.JPIHHAFHJIN, 0.05f), HNJDINPEKEP);
			if (magnitude2 <= num3)
			{
				return HJHNNCMCBGH(IACFAEMGIAP.Reached, string.Empty);
			}
		}
		if (num2 < OFPLFKKBPGL - 0.05f)
		{
			OFPLFKKBPGL = num2;
			AANALADKLIJ = 0f;
		}
		else if (POEEIJICKCL.CMPGDNLAKIB > 0f)
		{
			AANALADKLIJ += PHLIBECGKMO;
			if (AANALADKLIJ >= POEEIJICKCL.CMPGDNLAKIB)
			{
				return HJHNNCMCBGH(IACFAEMGIAP.Failed, $"持续无进展({POEEIJICKCL.CMPGDNLAKIB:F0}s)");
			}
		}
		Vector3 mAFGBGEHLBJ;
		if (ICJIPPFMOLC)
		{
			mAFGBGEHLBJ = IEDEGDABNKI;
		}
		else
		{
			Vector3 vector2 = CHFJPDJNOMC(MOAOKAFACHJ - vector);
			mAFGBGEHLBJ = vector2;
			HNBBCEMBKBK = (flag ? PNOBDELEFLA : NavMeshPathStatus.PathInvalid);
			AKIDPPAMMBK = false;
			if (flag)
			{
				if (PNOBDELEFLA == NavMeshPathStatus.PathInvalid)
				{
					GBMIPHOAHLL = JPEIDKIBCCP.PJBCMAGFKML(MOAOKAFACHJ);
				}
				else if (flag2 && magnitude2 > 0.6f)
				{
					Vector3 vector3 = CHFJPDJNOMC(CMFLMCPLOMG);
					if (vector3.sqrMagnitude > 0.0001f && Vector3.Dot(vector3, vector2) > 0f)
					{
						mAFGBGEHLBJ = vector3;
						AKIDPPAMMBK = true;
					}
				}
			}
		}
		if (mAFGBGEHLBJ.sqrMagnitude < 0.0001f)
		{
			mAFGBGEHLBJ = IEDEGDABNKI;
		}
		mAFGBGEHLBJ.Normalize();
		DNCPDCJEAIG.OONPPDDLLNL?.LAJJFAHLDBI(mAFGBGEHLBJ, BEDJEKGHIAN.MoveHeading);
		DNCPDCJEAIG.JCOLNIOJDID?.LMLJCKHHONP(new IAAJCMKPMCF(new Vector2(mAFGBGEHLBJ.x, mAFGBGEHLBJ.z)));
		return IACFAEMGIAP.Running;
	}

	private void NPHPDHIIIJA()
	{
		NCLDPPBFPJH nCLDPPBFPJH = DNCPDCJEAIG?.OONPPDDLLNL;
		if (nCLDPPBFPJH != null && DNCPDCJEAIG.COAJIAIFHLN != null)
		{
			Vector3 vector = CHFJPDJNOMC(DNCPDCJEAIG.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).KJHBGFCCFCE);
			if (!(vector.sqrMagnitude < 0.0001f))
			{
				nCLDPPBFPJH.LAJJFAHLDBI(vector.normalized, BEDJEKGHIAN.MoveHeading);
			}
		}
	}

	public ONNIAJEKIOP(NOIBENINIII AGFOOEIJDHF, in CLGJBPHIDFJ EGDBNFCGDDA)
	{
		DNCPDCJEAIG = AGFOOEIJDHF;
		POEEIJICKCL = EGDBNFCGDDA;
	}

	internal static void EHFKFFCJLNO()
	{
		OIOHEMPBFEA?.OFCHJEBIIKP();
		OIOHEMPBFEA = null;
	}
}
