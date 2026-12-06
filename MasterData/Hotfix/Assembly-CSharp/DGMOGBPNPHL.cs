using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class DGMOGBPNPHL : JMNMNJJIMJF, GBGKODMIKAO
{
	protected global::HAEDMBAKLOB<OHMJJOBIMHE> JLANBCAPJNP = new global::HAEDMBAKLOB<OHMJJOBIMHE>(IJGCLMAMKNJ.Move2Zero);

	protected Dictionary<GameObject, CMHOPOPCEID> KAABMGCLLBE = new Dictionary<GameObject, CMHOPOPCEID>();

	[CompilerGenerated]
	private void FFPLAJNMCLL(OHMJJOBIMHE FEPHEOFFOOC, GameObject BPNAMLNEDMJ)
	{
		GENJAPLEAPK(FEPHEOFFOOC, BPNAMLNEDMJ, default);
	}

	public virtual void HOODHODJBCO(HGMCBKNLAEM BIHKLBCJIJH, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		Singleton<JIHMNDGPNMF>.Instance.CIALDILCLKN(BIHKLBCJIJH.ADKHNIMFJMC(), JJKNCOLEFOO);
	}

	public virtual void MHKGEBCFAKA(HGMCBKNLAEM OHOBGIGFMNL, CMHOPOPCEID GIJKGHICFIC)
	{
		KAABMGCLLBE.Remove(GIJKGHICFIC.AEMIODFJKKJ);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GIJKGHICFIC.HHCCPINIOMA);
	}

	public DGMOGBPNPHL()
	{
		Singleton<GIFAMAJJIJH>.Instance.BHNFJHLGADE(JLANBCAPJNP);
	}

	public void BJBKLDNLMLL(CMHOPOPCEID AGDOOHABAIF)
	{
		if (AGDOOHABAIF.AEMIODFJKKJ == null)
		{
			UnityEngine.Debug.LogError($"试图注销一个还未合并的武器模型{AGDOOHABAIF.HHCCPINIOMA}！！");
		}
		else
		{
			KAABMGCLLBE.Remove(AGDOOHABAIF.AEMIODFJKKJ);
		}
	}

	public virtual GameObject LBKJEONKPPA(HGDAPNHKOBM FMMAKAFCODO, HGMCBKNLAEM BIHKLBCJIJH, GameObject KKOOJIPIFGJ)
	{
		if (FMMAKAFCODO.DACFKFIJNDG == CODGBPCDCNP.Merge && BIHKLBCJIJH != null && BIHKLBCJIJH.HOHEFNPLCLH != 0)
		{
			GameObject gameObject = OPICOFPMEHC(BIHKLBCJIJH);
			if (gameObject != null)
			{
				CMHOPOPCEID cMHOPOPCEID = new CMHOPOPCEID(gameObject);
				cMHOPOPCEID.ENLBOFHCEDO(KKOOJIPIFGJ);
				KAABMGCLLBE.Add(KKOOJIPIFGJ, cMHOPOPCEID);
				gameObject.SetActive(value: false);
			}
			return gameObject;
		}
		return null;
	}

	public bool NLMNDOAKOCN(GameObject IOJPEFJHEJM, out CMHOPOPCEID JFAPFGPBLIB)
	{
		return KAABMGCLLBE.TryGetValue(IOJPEFJHEJM, out JFAPFGPBLIB);
	}

	[Conditional("UNITY_EDITOR")]
	protected void FHHCFKKGLNE(Func<object> DPEHMBGOPBC)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	public virtual GameObject FEGNBBPCILH(LPFKNBIDLKJ LFGIJDHNNPM)
	{
		GameObject gameObject = null;
		if (LFGIJDHNNPM != null && LFGIJDHNNPM.DMNKAJIIKHO != 0)
		{
			HBNAENDIDKG hBNAENDIDKG = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(LFGIJDHNNPM.DMNKAJIIKHO).HBEGGIDJPLC;
			if (hBNAENDIDKG != null)
			{
				gameObject = Singleton<JIHMNDGPNMF>.Instance.HFBLFLGPANF(hBNAENDIDKG.FPGEFLMBLHH);
			}
		}
		if (gameObject != null)
		{
			gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.BOANEGHBOGO);
			LODCustomGroup lODCustomGroup = gameObject.GGIKAPJFCNL<LODCustomGroup>();
			lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
			lODCustomGroup.FMIGCLBEFLP(1, BOGLNCMNGGG: false);
			lODCustomGroup.FOILKELLMPC(1, EEHMCOEDBDI: true);
		}
		return gameObject;
	}

	public virtual GameObject MGHBIHNFAHG(OHMJJOBIMHE KJLDMPIDMEC, bool MAIMINDFNBD = true)
	{
		if (KJLDMPIDMEC.CIENNEBFEHB == null)
		{
			return null;
		}
		if (MNIKLKDLHDN(KJLDMPIDMEC, out var BPNAMLNEDMJ))
		{
			return BPNAMLNEDMJ;
		}
		if (KJLDMPIDMEC.DILOAJEMLCP)
		{
			BPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.FGEBCNHFIHI(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.GEHDGIPELJC);
			if (BPNAMLNEDMJ != null)
			{
				BPNAMLNEDMJ.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BOANEGHBOGO);
			}
			return BPNAMLNEDMJ;
		}
		BPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.LLLONIEJFCK(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.GEHDGIPELJC);
		if (BPNAMLNEDMJ == null)
		{
			UnityEngine.Debug.LogError("不存在 " + KJLDMPIDMEC.OIHEGFCFBPG + " 的模型！");
			return null;
		}
		BPNAMLNEDMJ.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BOANEGHBOGO);
		BPNAMLNEDMJ.name = KJLDMPIDMEC.OIHEGFCFBPG;
		LBKJEONKPPA(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.KAALBFPOOKC, BPNAMLNEDMJ);
		return BPNAMLNEDMJ;
	}

	public virtual void GENJAPLEAPK(OHMJJOBIMHE KJLDMPIDMEC, GameObject IOJPEFJHEJM, DPAAPGDMIKK DPCBLCEADPL)
	{
		if (KJLDMPIDMEC.CIENNEBFEHB != null)
		{
			if (KJLDMPIDMEC.CIENNEBFEHB.DACFKFIJNDG != CODGBPCDCNP.eNone)
			{
				Animator component = IOJPEFJHEJM.GetComponent<Animator>();
				if (null != component)
				{
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(component.runtimeAnimatorController);
				}
			}
			if (KAABMGCLLBE.TryGetValue(IOJPEFJHEJM, out var value))
			{
				MHKGEBCFAKA(KJLDMPIDMEC.KAALBFPOOKC, value);
			}
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IOJPEFJHEJM);
	}

	public virtual GameObject CBCEPDNKIHG(HGDAPNHKOBM FMMAKAFCODO, bool MAIMINDFNBD = true)
	{
		if (FMMAKAFCODO == null)
		{
			return null;
		}
		if (MNIKLKDLHDN(new OHMJJOBIMHE(FMMAKAFCODO, 0u, null), out var BPNAMLNEDMJ))
		{
			return BPNAMLNEDMJ;
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EOOODOPGDDP(FMMAKAFCODO.OIHEGFCFBPG);
		if (gameObject == null)
		{
			UnityEngine.Debug.LogError("不存在 " + FMMAKAFCODO.OIHEGFCFBPG + " 的模型！");
			return null;
		}
		gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.BOANEGHBOGO);
		gameObject.name = FMMAKAFCODO.OIHEGFCFBPG;
		return gameObject;
	}

	public virtual void ILPCJPLBPJG(GameObject IPLGFODDGBJ, HGMCBKNLAEM BIHKLBCJIJH)
	{
		if (BIHKLBCJIJH != null && BIHKLBCJIJH.HOHEFNPLCLH != 0)
		{
			WeaponAssembler component = IPLGFODDGBJ.GetComponent<WeaponAssembler>();
			if (component == null)
			{
				LoggerHelper.Error("武器" + IPLGFODDGBJ.name + "上没有挂载WeaponAssembler脚本，无法完成武器配件装配！");
			}
			else
			{
				component.EMLMAJEFOJL(BIHKLBCJIJH);
			}
		}
	}

	public virtual void Release()
	{
		if (JLANBCAPJNP != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.MCLFPJPOMPC(JLANBCAPJNP);
		}
		JLANBCAPJNP?.GDIGCLFMLID((OHMJJOBIMHE FEPHEOFFOOC, GameObject BPNAMLNEDMJ) =>
		{
			GENJAPLEAPK(FEPHEOFFOOC, BPNAMLNEDMJ, default);
		});
		if (KAABMGCLLBE.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CMHOPOPCEID> item in KAABMGCLLBE)
		{
			UnityEngine.Debug.LogError($"未释放的武器{item.Value.AEMIODFJKKJ}->{item.Value.HHCCPINIOMA}", item.Value.HHCCPINIOMA);
		}
	}

	public void JEHIAAIGBFP(CMHOPOPCEID AGDOOHABAIF)
	{
		if (AGDOOHABAIF.AEMIODFJKKJ == null)
		{
			UnityEngine.Debug.LogError($"试图注册一个还未合并的武器模型{AGDOOHABAIF.HHCCPINIOMA}！！");
		}
		else
		{
			KAABMGCLLBE.Add(AGDOOHABAIF.AEMIODFJKKJ, AGDOOHABAIF);
		}
	}

	public virtual GameObject OPICOFPMEHC(HGMCBKNLAEM BIHKLBCJIJH, bool KKEDOCFPANC = false)
	{
		return GOGOFPIIMGG(BIHKLBCJIJH, KKEDOCFPANC);
	}

	public virtual void NHJHOMPELBK(string LDGDMACPCJJ, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, uint JGLEKKFBOPO)
	{
		Singleton<JIHMNDGPNMF>.Instance.JGFCGAHOGKM(LDGDMACPCJJ, JJKNCOLEFOO, JGLEKKFBOPO);
	}

	public virtual GameObject GOGOFPIIMGG(HGMCBKNLAEM BIHKLBCJIJH, bool KKEDOCFPANC)
	{
		GameObject gameObject = null;
		if (BIHKLBCJIJH != null && BIHKLBCJIJH.HOHEFNPLCLH != 0)
		{
			if (BIHKLBCJIJH.FLIBLCGJDEE != 0)
			{
				EHFANEJCICO eHFANEJCICO = WeaponAssembler.DCKPDOMNDNO(BIHKLBCJIJH.HOHEFNPLCLH, BIHKLBCJIJH.FLIBLCGJDEE);
				gameObject = Singleton<JIHMNDGPNMF>.Instance.HHIFJBGAEDF(eHFANEJCICO.IPFDFCDNOGE);
			}
			else
			{
				gameObject = Singleton<JIHMNDGPNMF>.Instance.GMPKOEHJFDB(BIHKLBCJIJH.ADKHNIMFJMC());
			}
			gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.BOANEGHBOGO);
			WeaponAssembler component = gameObject.GetComponent<WeaponAssembler>();
			if (component == null)
			{
				LoggerHelper.Error("武器" + gameObject.name + "上没有挂载WeaponAssembler脚本，无法完成武器配件装配！");
			}
			else
			{
				component.EMLMAJEFOJL(BIHKLBCJIJH);
			}
		}
		return gameObject;
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
	}

	public virtual void DPIPIJINEBF(HGDAPNHKOBM FMMAKAFCODO, GameObject FPGEFLMBLHH, int NGCGOAEMBAC = 0)
	{
		JLANBCAPJNP.EDLJJHODPGI(new OHMJJOBIMHE(FMMAKAFCODO, 0u, null), FPGEFLMBLHH, NGCGOAEMBAC);
	}

	public virtual bool MNIKLKDLHDN(OHMJJOBIMHE KJLDMPIDMEC, out GameObject BPNAMLNEDMJ)
	{
		if (KJLDMPIDMEC.CIENNEBFEHB == null)
		{
			BPNAMLNEDMJ = null;
			return false;
		}
		GameObject gameObject = JLANBCAPJNP.EEHDNOKMDPB(KJLDMPIDMEC);
		if (gameObject != null)
		{
			BPNAMLNEDMJ = gameObject;
			return true;
		}
		BPNAMLNEDMJ = null;
		return false;
	}

	public virtual void ILNCDBKKCJG(OHMJJOBIMHE KJLDMPIDMEC, GameObject FPGEFLMBLHH, int NGCGOAEMBAC = 0)
	{
		JLANBCAPJNP.EDLJJHODPGI(KJLDMPIDMEC, FPGEFLMBLHH, NGCGOAEMBAC);
	}
}
