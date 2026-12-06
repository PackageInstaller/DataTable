using Cinemachine;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;
using UnityEngine.Animations;

public class FKAFHNHBGPF : KMBHCBGEHHO
{
	private const string EMGHHINFNBP = "TPSPerform/TPSEnemy";

	private const string FBLMOLPCKGC = "TPSPerform/TPSAttackLowToHigh";

	private const string EDJKGEJGCLG = "TPSPerform/TPSAttackHighToLow";

	private const float NAJPJENKCAN = 1.2f;

	private const float JPDJMFIHPOP = 2f;

	private bool JOGIEDNPPHA;

	private void LGIFONBLNEC(GEDOJPFMCMG NDAJIJLLPDN, GEDOJPFMCMG IEELGIJIDAL)
	{
		HPAFCLOADNP = NDAJIJLLPDN;
		CBIJMMCFJHF = IEELGIJIDAL;
		OFFAKJBBJKM = CBIJMMCFJHF.GPNEDNDNELJ;
		MPMAPCFLIBO = HPAFCLOADNP.AEMIODFJKKJ as BOJFGPGNBNC;
		HBLOAPNMMHD iEELGIJIDAL = new HBLOAPNMMHD(CBIJMMCFJHF);
		DJBLFJKCJLB = iEELGIJIDAL.BLHBGEOOKFB();
	}

	private bool CEIDMJLPJIJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		bool flag = (bool)KLEKEKBHFIK;
		HPNEGFGKGCA.SetActive(DOOKJHKEONF.ECACABAAFDJ & flag);
		if (flag)
		{
			Vector3 vector = MPMAPCFLIBO.BMPKMJAHGJB - DJBLFJKCJLB;
			vector.y = 0f;
			if (vector.sqrMagnitude < 0.25f)
			{
				SkillVirtualCameraAgent componentInChildren = HPNEGFGKGCA.GetComponentInChildren<SkillVirtualCameraAgent>();
				if (componentInChildren != null)
				{
					Vector3 hIBJHKBGELE = DJBLFJKCJLB + MPMAPCFLIBO.KEDKDBNFCJF * 40f;
					GNLNKDHEIOH(componentInChildren, hIBJHKBGELE, MPMAPCFLIBO.KEDKDBNFCJF);
				}
			}
		}
		return true;
	}

	private bool GDNJGLOACNB(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.OPMAEOECDFP != null)
		{
			Singleton<OGNDAJIEOHA>.Instance.OPMAEOECDFP = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(549u, this);
		}
		FNNNLPCCLJI();
		return true;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		DNJBEJGCEKM dNJBEJGCEKM = (DNJBEJGCEKM)LCHDHKPOFMB;
		MPCNKJNKGOL(dNJBEJGCEKM);
		bool flag = HPAFCLOADNP.HPMLIOLJFFH != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB && EEHCHIFFHAA.KFMCGMKEKBO == 1;
		string oJPFNBLGEGG = (string)dNJBEJGCEKM.JOKJKBCBJAG("CustomAutoCamera");
		if (FEIGEFKHBMM.OOGGGLJHJKG(HPAFCLOADNP.HPMLIOLJFFH, Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB))
		{
			if (CBIJMMCFJHF != null)
			{
				if (CBIJMMCFJHF.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
				{
					LGIFONBLNEC(CBIJMMCFJHF, HPAFCLOADNP);
				}
				else if (OFFAKJBBJKM == HPAFCLOADNP.GPNEDNDNELJ)
				{
					oJPFNBLGEGG = "TPSPerform/TPSEnemy";
				}
				else if (Singleton<OGNDAJIEOHA>.Instance.JHJDBECCFKK != null)
				{
					LGIFONBLNEC(Singleton<OGNDAJIEOHA>.Instance.JHJDBECCFKK, HPAFCLOADNP);
				}
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.JHJDBECCFKK != null)
			{
				LGIFONBLNEC(Singleton<OGNDAJIEOHA>.Instance.JHJDBECCFKK, HPAFCLOADNP);
			}
		}
		JOGIEDNPPHA = false;
		if (OFFAKJBBJKM == HPAFCLOADNP.GPNEDNDNELJ || OEOECJDKKGM.OOMJHFMKNCA(fix64.MEKONCAOKFG(DJBLFJKCJLB.x), fix64.MEKONCAOKFG(DJBLFJKCJLB.z)) == HPAFCLOADNP.BHHDFGNPJGE.GPNEDNDNELJ)
		{
			if (flag && Singleton<OGNDAJIEOHA>.Instance.JHJDBECCFKK != null && !(Singleton<OGNDAJIEOHA>.Instance.JHJDBECCFKK is HDNNIADDKFP) && Singleton<OGNDAJIEOHA>.Instance.JHJDBECCFKK.GPNEDNDNELJ != HPAFCLOADNP.GPNEDNDNELJ)
			{
				LGIFONBLNEC(Singleton<OGNDAJIEOHA>.Instance.JHJDBECCFKK, HPAFCLOADNP);
				oJPFNBLGEGG = (string)dNJBEJGCEKM.JOKJKBCBJAG("CustomAutoCamera");
			}
			else
			{
				DJBLFJKCJLB += HPAFCLOADNP.AEMIODFJKKJ.KEDKDBNFCJF * 40f;
				JOGIEDNPPHA = true;
			}
		}
		if (!JOGIEDNPPHA && MPMAPCFLIBO != null && HPAFCLOADNP.NLCEOGLCJCH != FEEBKCEFLHH.eGod && HPAFCLOADNP.NLCEOGLCJCH != FEEBKCEFLHH.eSupport)
		{
			Vector3 vector = MPMAPCFLIBO.MPJKALMKEDE(PIMILFHPNJI.RoleHeadTagNode).OPADFCOKLIM;
			float num = ((CBIJMMCFJHF == null) ? (DJBLFJKCJLB.y + 1.2f) : DJBLFJKCJLB.y) - vector.y + 0.5f;
			if (num > 2f)
			{
				CustomAutoCameraCfg customAutoCameraCfg = MPMAPCFLIBO.EDKDAPFBELC<CustomAutoCameraCfg>();
				if (!(customAutoCameraCfg != null) || !customAutoCameraCfg.EAAJJGEMLMA(GPHDGKJFFKG.AttackLowToHigh, out var KJLDMPIDMEC))
				{
					oJPFNBLGEGG = "TPSPerform/TPSAttackLowToHigh";
				}
				else
				{
					oJPFNBLGEGG = ((!CustomAutoCameraCfg.JDFNFBCAGKJ(KJLDMPIDMEC, HPAFCLOADNP)) ? "TPSPerform/TPSAttackLowToHigh" : KJLDMPIDMEC.path);
				}
			}
			else if (num < -2f)
			{
				CustomAutoCameraCfg customAutoCameraCfg2 = MPMAPCFLIBO.EDKDAPFBELC<CustomAutoCameraCfg>();
				if (!(customAutoCameraCfg2 != null) || !customAutoCameraCfg2.EAAJJGEMLMA(GPHDGKJFFKG.AttackHighToLow, out var KJLDMPIDMEC2))
				{
					oJPFNBLGEGG = "TPSPerform/TPSAttackHighToLow";
				}
				else
				{
					oJPFNBLGEGG = ((!CustomAutoCameraCfg.JDFNFBCAGKJ(KJLDMPIDMEC2, HPAFCLOADNP)) ? "TPSPerform/TPSAttackHighToLow" : KJLDMPIDMEC2.path);
				}
			}
		}
		if (DOOKJHKEONF.ECACABAAFDJ)
		{
			Singleton<OGNDAJIEOHA>.Instance.OPMAEOECDFP = HPAFCLOADNP;
			Singleton<MessageSystemEx>.Instance.SendMessage(548u, this);
		}
		object obj = dNJBEJGCEKM.JOKJKBCBJAG("CustomAutoCameraTopPriority");
		if (obj != null && (bool)obj)
		{
			oJPFNBLGEGG = (string)dNJBEJGCEKM.JOKJKBCBJAG("CustomAutoCamera");
		}
		CFKGNJFCCFB(MKJAGHBNNEC(MICHINNMLPB(MPMAPCFLIBO, oJPFNBLGEGG), 0));
		SkillVirtualCameraAgent componentInChildren = HPNEGFGKGCA.GetComponentInChildren<SkillVirtualCameraAgent>();
		if (componentInChildren != null)
		{
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				PositionConstraint component = MPMAPCFLIBO.MPJKALMKEDE(PIMILFHPNJI.ChestNode).EEICGDNBCHC.GetComponent<PositionConstraint>();
				if (component != null && component.sourceCount > 0)
				{
					ConstraintSource source = component.GetSource(0);
					component.transform.position = source.sourceTransform.position + component.translationOffset;
				}
			}
			FHCBHIKEEMO(componentInChildren);
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				for (int i = 0; i < 5; i++)
				{
					AIMBMNHBDAE.InternalUpdateCameraState(Vector3.up, 10f);
				}
			}
		}
		CinemachineImpulseListener component2 = AIMBMNHBDAE.GetComponent<CinemachineImpulseListener>();
		if (component2 != null)
		{
			component2.m_Gain = (float)dNJBEJGCEKM.JOKJKBCBJAG("AutoModeImpulseGain");
		}
		if (DOOKJHKEONF.ECACABAAFDJ)
		{
			HNGGOIIHFAG(NMBFAHLNFFF: true, HPAFCLOADNP as HCMEGELGGDA);
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	private bool PAHMAMFIBBL(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if ((long)KLEKEKBHFIK == HPAFCLOADNP.GPNEDNDNELJ)
		{
			((KADMGCKFHND as DNJBEJGCEKM).NGKDJOAJPGD as BIFHDKAAFEB).ABDJHMBFMBN(NMBFAHLNFFF: false);
		}
		return true;
	}

	private unsafe bool BLGBBLFMBMI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == *(short*)6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override void GBFEFEANGBB(bool ECACABAAFDJ)
	{
		HNGGOIIHFAG(NMBFAHLNFFF: false, HPAFCLOADNP as HCMEGELGGDA);
		base.GBFEFEANGBB(ECACABAAFDJ);
	}

	private static bool NKDDLMHCJIF(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		_ = 38;
		/*Error near IL_0009: Read out of bounds.*/;
	}

	public override void BMPPMCJCGEL()
	{
		if (DOOKJHKEONF.ECACABAAFDJ)
		{
			PNKNHPBGGFG pNKNHPBGGFG = null;
			PNKNHPBGGFG pNKNHPBGGFG2 = null;
			if (HPAFCLOADNP != null && HPAFCLOADNP.AEMIODFJKKJ != null && HPAFCLOADNP.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
			{
				pNKNHPBGGFG = bOJFGPGNBNC.MPJKALMKEDE(PIMILFHPNJI.ChestNode);
			}
			if (CBIJMMCFJHF != null && CBIJMMCFJHF.AEMIODFJKKJ != null && CBIJMMCFJHF.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC2)
			{
				pNKNHPBGGFG2 = bOJFGPGNBNC2.MPJKALMKEDE(PIMILFHPNJI.NameplateNode);
			}
			if (pNKNHPBGGFG2 != null)
			{
				IMHBIDPMKNF(true, false, new FDJALNLHPJL(AIMBMNHBDAE.transform.position, pNKNHPBGGFG2.OPADFCOKLIM, KBEBLHEANKM.GKFGONPJJND()));
			}
			else if (!JOGIEDNPPHA)
			{
				IMHBIDPMKNF(true, false, new FDJALNLHPJL(AIMBMNHBDAE.transform.position, DJBLFJKCJLB, KBEBLHEANKM.GKFGONPJJND()));
			}
			if (pNKNHPBGGFG != null)
			{
				IMHBIDPMKNF(true, false, new FDJALNLHPJL(AIMBMNHBDAE.transform.position, pNKNHPBGGFG.OPADFCOKLIM, KBEBLHEANKM.KEJONMBAMFM()));
			}
		}
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(221025u, CIFIBFPGDAI);
		POKNMPLHGLK(221059u, CIFIBFPGDAI);
		POKNMPLHGLK(221060u, PMBMADEJKMP);
		POKNMPLHGLK(9u, LJDDEGNEPLC);
		POKNMPLHGLK(41u, NIFOIDENHAG);
		POKNMPLHGLK(221058u, CEIDMJLPJIJ);
		POKNMPLHGLK(501u, PAHMAMFIBBL);
		POKNMPLHGLK(15002u, GDNJGLOACNB);
		POKNMPLHGLK(221064u, HCBENPBDEIM);
		POKNMPLHGLK(658u, BLGBBLFMBMI);
		POKNMPLHGLK(504u, NKDDLMHCJIF);
	}

	private bool NIFOIDENHAG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (!DOOKJHKEONF.ECACABAAFDJ)
		{
			OBOONDNMPED<GJMNOPEPGDJ>();
			return true;
		}
		return false;
	}

	private bool PMBMADEJKMP(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		OBOONDNMPED<LJLPBLOEPDE>(KADMGCKFHND);
		return true;
	}

	private bool LJDDEGNEPLC(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xF3*/;
	}

	protected override void KKKPJAHDADK()
	{
		//IL_0010: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: starg 212 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000b: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0012: Stack underflow*/ != (nint)19)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0017: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ <= /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001e: Stack underflow*/ == /*Error near IL_001e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001e: Unknown opcode: 0x77*/;
		}
		_ = 5;
		/*Error near IL_0022: starg 214 (out-of-bounds)*/;
		if (/*Error near IL_0026: Stack underflow*/ >= /*Error near IL_0026: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, global::LKIEDBJHDOG<HGIFCJABNKJ> PPDCFMMNJGJ)
	{
		if (DOOKJHKEONF.ECACABAAFDJ)
		{
			HNGGOIIHFAG(NMBFAHLNFFF: false, HPAFCLOADNP as HCMEGELGGDA);
		}
		if (Singleton<OGNDAJIEOHA>.Instance.OPMAEOECDFP != null)
		{
			Singleton<OGNDAJIEOHA>.Instance.OPMAEOECDFP = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(549u, this);
		}
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		foreach (string item in LKPKEOCIFAI.CAHFMCNKGKL.MMMLHMOLGHP)
		{
			IAGHNCKEIFD.GEMNPCKGAIA(item, 1);
		}
		IAGHNCKEIFD.GEMNPCKGAIA("TPSPerform/TPSEnemy", 1);
	}

	private string MICHINNMLPB(BOJFGPGNBNC FPGEFLMBLHH, string OJPFNBLGEGG)
	{
		if (!string.IsNullOrEmpty(OJPFNBLGEGG))
		{
			return OJPFNBLGEGG;
		}
		CustomAutoCameraCfg customAutoCameraCfg = FPGEFLMBLHH.EDKDAPFBELC<CustomAutoCameraCfg>();
		if (customAutoCameraCfg != null && customAutoCameraCfg.EAAJJGEMLMA(GPHDGKJFFKG.Skill, out var KJLDMPIDMEC) && CustomAutoCameraCfg.JDFNFBCAGKJ(KJLDMPIDMEC, HPAFCLOADNP))
		{
			return KJLDMPIDMEC.path;
		}
		if (LKPKEOCIFAI.CAHFMCNKGKL.MMMLHMOLGHP.Length == 0)
		{
			Debug.LogError("全局表GlobalPerform.TpsSkillCamera 配置异常！！");
			return "TPSPerform/TPSAttackA";
		}
		int num = FPGEFLMBLHH.CIENNEBFEHB.EAGIMKMJEDN;
		if (num == 0 || num > LKPKEOCIFAI.CAHFMCNKGKL.MMMLHMOLGHP.Length)
		{
			Debug.LogWarning($"预期外的体型配置{num} 全局表GlobalPerform.TpsSkillCamera{LKPKEOCIFAI.CAHFMCNKGKL.MMMLHMOLGHP.Length}");
			num = 1;
		}
		return LKPKEOCIFAI.CAHFMCNKGKL.MMMLHMOLGHP[num - 1];
	}

	private bool HCBENPBDEIM(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (((KADMGCKFHND as DNJBEJGCEKM).PGLIFEADPLM as HCMEGELGGDA).GPNEDNDNELJ != HPAFCLOADNP.GPNEDNDNELJ)
		{
			OBOONDNMPED<HLFBDJHPPAD>(KADMGCKFHND);
			return true;
		}
		return false;
	}

	private bool CIFIBFPGDAI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xFE3B*/;
	}

	public FKAFHNHBGPF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		KGCOGMDECMJ(KOIOGLNOFPH: true, AIMBMNHBDAE.transform.position, 1.5f, KBEBLHEANKM.KAELPOHMDKC());
	}
}
