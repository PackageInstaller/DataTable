using System.Collections.Generic;
using CommonFrameWork;
using GF.DarKov.Cutscene;
using Google.Protobuf.Collections;
using UnityEngine;

internal static class FLHHFFPIGBB
{
	public static FHCOGMKFCOD OHEBPHLJODA(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			return LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		}
		return null;
	}

	public static bool NLIADIIKDHC(DarKovCutsceneCastData CPKFOMPAIPO, int AAJMLJNPOFE, out ILIKLNFHMMN OENDBPCHINK, out string PGJKIKKCAPJ)
	{
		OENDBPCHINK = default;
		PGJKIKKCAPJ = string.Empty;
		if (CPKFOMPAIPO == null || CPKFOMPAIPO.actorSource != 1)
		{
			PGJKIKKCAPJ = "gear move needs character source";
			return false;
		}
		LKMMKJBBGOL lKMMKJBBGOL = BNDDEFBAOGP(CPKFOMPAIPO.sourceId);
		if (lKMMKJBBGOL == null)
		{
			PGJKIKKCAPJ = $"character id={CPKFOMPAIPO.sourceId} not found in darkov_character_config";
			return false;
		}
		KPNIDJECOML pAPJDGEPNMB;
		switch (AAJMLJNPOFE)
		{
		case 1:
			pAPJDGEPNMB = KPNIDJECOML.AimWalkSpeed;
			OENDBPCHINK.FHKAKNIFOIF = "SlowlyWalk";
			break;
		case 2:
			pAPJDGEPNMB = KPNIDJECOML.HipFireMoveSpeed;
			OENDBPCHINK.FHKAKNIFOIF = "HipWalk";
			break;
		default:
			pAPJDGEPNMB = KPNIDJECOML.WalkSpeed;
			OENDBPCHINK.FHKAKNIFOIF = "NormalWalk";
			break;
		}
		long num = CGOIDDGIBBK(lKMMKJBBGOL.BLOAHHIKMME, pAPJDGEPNMB);
		if (FLMECONOJPA.OBPNGLOKAIB(pAPJDGEPNMB, out var JMJPOGNDMID) && FLMECONOJPA.PIMNMKFKLGB(JMJPOGNDMID))
		{
			long num2 = CGOIDDGIBBK(lKMMKJBBGOL.BLOAHHIKMME, JMJPOGNDMID);
			num = num * (1000 + num2) / 1000;
		}
		if (num <= 0)
		{
			num = 400L;
		}
		float num3 = (float)num * 0.01f;
		float num4 = CGOIDDGIBBK(lKMMKJBBGOL.BLOAHHIKMME, KPNIDJECOML.MoveSpeedBoostRatio);
		num3 *= 1f + num4 / 1000f;
		AFNLIALJFKH aFNLIALJFKH = GMGCDGKKCKD((CPKFOMPAIPO.weaponGunId != 0) ? CPKFOMPAIPO.weaponGunId : lKMMKJBBGOL.LAPDNOAAILM);
		if (aFNLIALJFKH != null)
		{
			uint num5 = ((AAJMLJNPOFE == 1) ? aFNLIALJFKH.NOKMNLOJFFN : aFNLIALJFKH.FKOBCAGFJMF);
			if (num5 != 0)
			{
				num3 *= Mathf.Clamp((float)num5 / 1000f, 0f, 3f);
			}
		}
		if (num3 <= 0f)
		{
			PGJKIKKCAPJ = $"character id={CPKFOMPAIPO.sourceId} gear={AAJMLJNPOFE} resolves to zero speed";
			return false;
		}
		OENDBPCHINK.JENMMJFKBCO = num3;
		float num6 = new AKOBGMLIMBP(null).ICFAABJGNBD(pAPJDGEPNMB);
		OENDBPCHINK.BBKECHPMGFP = ((num6 > 0f) ? Mathf.Clamp(num3 / num6, 0f, 3f) : 1f);
		return true;
	}

	public static AFNLIALJFKH GMGCDGKKCKD(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			return LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		}
		return null;
	}

	public static bool LJOPGANNILO(DarKovCutsceneCastData CPKFOMPAIPO, out EAKMPEICOGB PDPDNNHGBML, out string PGJKIKKCAPJ)
	{
		PDPDNNHGBML = default;
		PGJKIKKCAPJ = string.Empty;
		if (CPKFOMPAIPO == null)
		{
			PGJKIKKCAPJ = "cast is null";
			return false;
		}
		switch ((EHMENGELHLJ)CPKFOMPAIPO.actorSource)
		{
		case EHMENGELHLJ.Character:
			return FJJNGJGHBDB(CPKFOMPAIPO.sourceId, CPKFOMPAIPO.weaponGunId, out PDPDNNHGBML, out PGJKIKKCAPJ);
		case EHMENGELHLJ.Enemy:
			return AFLMCMOLAOP(CPKFOMPAIPO.sourceId, CPKFOMPAIPO.weaponGunId, out PDPDNNHGBML, out PGJKIKKCAPJ);
		default:
			PGJKIKKCAPJ = "actor source is asset path, not table";
			return false;
		}
	}

	public static LKMMKJBBGOL BNDDEFBAOGP(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			return LKPKEOCIFAI.GEMJPDLAIME.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		}
		return null;
	}

	private static bool ENHGFLEOFDK(uint GLMHFKJLMDP, bool EABJHHGOCPM, string AGFOOEIJDHF, ref EAKMPEICOGB PDPDNNHGBML, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		PDPDNNHGBML.EILLOMHNBFD = new List<PIMILFHPNJI>();
		if (GLMHFKJLMDP == 0)
		{
			PDPDNNHGBML.HHCCPINIOMA = null;
			return true;
		}
		MBOJDGNMEIC mBOJDGNMEIC = new MBOJDGNMEIC(GLMHFKJLMDP);
		if (mBOJDGNMEIC.HNJFJNPJPDO == null)
		{
			PGJKIKKCAPJ = $"{AGFOOEIJDHF} gun id={GLMHFKJLMDP} not found in darkov_gun_config";
			return false;
		}
		if (EABJHHGOCPM && string.IsNullOrEmpty(mBOJDGNMEIC.HNJFJNPJPDO.JOKHGFMKLHL))
		{
			EJNIMGOPKGL eJNIMGOPKGL = MHJIIPMGNOD.IJPDNGCJAKA(GLMHFKJLMDP, GCKPICGHAPN: true);
			if (eJNIMGOPKGL != null)
			{
				mBOJDGNMEIC.IBCBOAOGLLO(new HGMCBKNLAEM(eJNIMGOPKGL.BJHIGAPDGBP));
			}
		}
		else
		{
			mBOJDGNMEIC.IBCBOAOGLLO(null);
		}
		if (string.IsNullOrEmpty(mBOJDGNMEIC.KDILHCGDOAC()))
		{
			PGJKIKKCAPJ = $"{AGFOOEIJDHF} gun id={GLMHFKJLMDP} resolves to no weapon model (prefab 与 weapon_model_id 都取不到路径)";
			return false;
		}
		RepeatedField<uint> repeatedField = mBOJDGNMEIC.HNJFJNPJPDO.BEEDPDPAGLJ;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				PDPDNNHGBML.EILLOMHNBFD.Add((PIMILFHPNJI)repeatedField[i]);
			}
		}
		if (PDPDNNHGBML.EILLOMHNBFD.Count == 0)
		{
			PDPDNNHGBML.EILLOMHNBFD.Add(PIMILFHPNJI.RightMuzzleNode);
		}
		PDPDNNHGBML.HHCCPINIOMA = mBOJDGNMEIC;
		PDPDNNHGBML.EEOLPEMANPF = PIMJJKHADJB(mBOJDGNMEIC.HNJFJNPJPDO);
		return true;
	}

	private static bool DGLBGFJKAAG(long EFGNEKBGPIA, string AGFOOEIJDHF, ref EAKMPEICOGB PDPDNNHGBML, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (EFGNEKBGPIA == 0L || LKPKEOCIFAI.JFAIMDEOJDG.GetDataById(EFGNEKBGPIA, ignoreEmpty: true) == null)
		{
			PGJKIKKCAPJ = $"{AGFOOEIJDHF} model id={EFGNEKBGPIA} not found in es_model_config";
			return false;
		}
		BJDKAJNLCPA bJDKAJNLCPA = new BJDKAJNLCPA(EFGNEKBGPIA);
		string text = bJDKAJNLCPA.CLGLCIFGEKK(0u);
		if (string.IsNullOrEmpty(text))
		{
			PGJKIKKCAPJ = $"{AGFOOEIJDHF} model id={EFGNEKBGPIA} has no prefab path (type_code={bJDKAJNLCPA.JCKANLNOLGO.HGNEHDNOFMH})";
			return false;
		}
		PDPDNNHGBML.MKOAPFHOOAG = text;
		int num = text.LastIndexOf('/');
		PDPDNNHGBML.CEJGCCNNKCG = ((num >= 0) ? text.Substring(0, num + 1) : string.Empty);
		PDPDNNHGBML.MPFHIJHNEIP = bJDKAJNLCPA.JCKANLNOLGO.FPGEFLMBLHH;
		return true;
	}

	private static bool FJJNGJGHBDB(uint IHCHOJFOAAJ, uint PJGCMOJHNPJ, out EAKMPEICOGB PDPDNNHGBML, out string PGJKIKKCAPJ)
	{
		PDPDNNHGBML = default;
		LKMMKJBBGOL lKMMKJBBGOL = BNDDEFBAOGP(IHCHOJFOAAJ);
		if (lKMMKJBBGOL == null)
		{
			PGJKIKKCAPJ = $"character id={IHCHOJFOAAJ} not found in darkov_character_config";
			return false;
		}
		if (!DGLBGFJKAAG(OGNIEDBHGLA(IHCHOJFOAAJ), $"character id={IHCHOJFOAAJ}", ref PDPDNNHGBML, out PGJKIKKCAPJ))
		{
			return false;
		}
		return ENHGFLEOFDK((PJGCMOJHNPJ != 0) ? PJGCMOJHNPJ : lKMMKJBBGOL.LAPDNOAAILM, EABJHHGOCPM: true, $"character id={IHCHOJFOAAJ}", ref PDPDNNHGBML, out PGJKIKKCAPJ);
	}

	private static uint OGNIEDBHGLA(uint IHCHOJFOAAJ)
	{
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(IHCHOJFOAAJ, GCKPICGHAPN: true);
		if (pCODPEIDJAH == null)
		{
			return 0u;
		}
		return LKPKEOCIFAI.ILDJINFKIDL.GetDataById(pCODPEIDJAH.DGPPOOEPCPP, ignoreEmpty: true)?.DMNKAJIIKHO ?? 0;
	}

	private static long CGOIDDGIBBK(uint CNHIGAEOBOO, KPNIDJECOML PAPJDGEPNMB)
	{
		return KDPKFKLKFJB(LKPKEOCIFAI.PBKDJDIEMAG.GBDFMBLNLGA, PAPJDGEPNMB) + KDPKFKLKFJB(CNHIGAEOBOO, PAPJDGEPNMB);
	}

	private static MDJOKPHOJDC PIMJJKHADJB(AFNLIALJFKH AHIMLLJCLLP)
	{
		MDJOKPHOJDC mDJOKPHOJDC = new MDJOKPHOJDC();
		mDJOKPHOJDC.PEIJBDEMIGC = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(AHIMLLJCLLP.FFFLGGMOJLA);
		if (AHIMLLJCLLP.COFLLOFMEON != null)
		{
			for (int i = 0; i < AHIMLLJCLLP.COFLLOFMEON.Count; i++)
			{
				OCPKMAPNEAI item = new OCPKMAPNEAI(AHIMLLJCLLP.COFLLOFMEON[i]);
				if (!string.IsNullOrEmpty(item.LJOKKHADJFE))
				{
					mDJOKPHOJDC.JNJIJPILDHP.Add(item);
				}
			}
		}
		mDJOKPHOJDC.PINCLEFNGPK = new OCPKMAPNEAI(AHIMLLJCLLP.ONDJDOGDKCK);
		mDJOKPHOJDC.LLJLKKMOJMF = LKPKEOCIFAI.IDPJKFDBFCB.GetDataById(AHIMLLJCLLP.BJHIGAPDGBP, ignoreEmpty: true)?.IIFBBGKOKOG ?? 0;
		return mDJOKPHOJDC;
	}

	private static long KDPKFKLKFJB(uint DONIJOKCEHD, KPNIDJECOML PAPJDGEPNMB)
	{
		if (DONIJOKCEHD == 0)
		{
			return 0L;
		}
		MapField<int, int> mapField = LKPKEOCIFAI.KNCIDPGPNNP.GetDataById(DONIJOKCEHD, ignoreEmpty: true)?.NOMENHIKNNL;
		int value;
		return (mapField != null && mapField.TryGetValue((int)PAPJDGEPNMB, out value)) ? value : 0;
	}

	private static bool AFLMCMOLAOP(uint IHCHOJFOAAJ, uint PJGCMOJHNPJ, out EAKMPEICOGB PDPDNNHGBML, out string PGJKIKKCAPJ)
	{
		PDPDNNHGBML = default;
		FHCOGMKFCOD fHCOGMKFCOD = OHEBPHLJODA(IHCHOJFOAAJ);
		if (fHCOGMKFCOD == null)
		{
			PGJKIKKCAPJ = $"enemy id={IHCHOJFOAAJ} not found in es_enemy_config";
			return false;
		}
		if (!DGLBGFJKAAG(fHCOGMKFCOD.FPGEFLMBLHH, $"enemy id={IHCHOJFOAAJ}", ref PDPDNNHGBML, out PGJKIKKCAPJ))
		{
			return false;
		}
		return ENHGFLEOFDK((PJGCMOJHNPJ != 0) ? PJGCMOJHNPJ : fHCOGMKFCOD.JFAPFGPBLIB, EABJHHGOCPM: false, $"enemy id={IHCHOJFOAAJ}", ref PDPDNNHGBML, out PGJKIKKCAPJ);
	}
}
