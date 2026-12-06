using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HOIEBIFBNAK
{
	private enum IFHDLHNNDFB
	{
		Chr,
		SkillEffect
	}

	private const string AABCNHCKBMK = "ESHandbookKillEffectOwnedOnly";

	private DEJEGMMKHHG ONEHLKHCIML;

	private DEJEGMMKHHG AANAIHDMPKB;

	private IFHDLHNNDFB KALELNHKEBM;

	private readonly List<uint> NOHDBKHPABD = new List<uint>();

	private readonly List<uint> BNLANFNBBBB = new List<uint>();

	private readonly List<uint> DNKGLIDEGGH = new List<uint>();

	private readonly List<uint> HMCKGIABEOB = new List<uint>();

	private ComScreenItemV2ESKillEffect BLHKGHIELEL;

	private ComScreenItemV2ESWeaponSkinChr IJJELHLJMPD;

	private bool KLILIADCKOI;

	private uint GDHFPJKHHMF;

	private AJKNCHEJGEA GFOCCBGJCAC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button DLOOICJMMMD;

	private Button AJEICNJJHLC;

	private RectTransform LAAFPKIIJNJ;

	private RectTransform ODCKMPACLPK;

	private SuperGridScrollerController PLPBJGOMMGH;

	private Text PIEBMALNKGH;

	private Text LBKBDEEJHHB;

	private SuperGridScrollerController LMCGEGLALJA;

	private ScrollListChild EIOLKJPFNDD;

	private RectTransform MLGCCFJBABL;

	private RectTransform JJCGIKMOGBP;

	private RectTransform OOMFNDCEKIO;

	private GFButton COGODCCAHMB;

	private Animator IPIKCNCHHGC;

	private Text OAIBHHIJGOF;

	private Image DHDDDHLGPLD;

	private Image PINAPNAOBJG;

	private Text DIDAPCBGMIC;

	private Button IKEPEGMNMKD;

	private RectTransform LMFJPLHHFPE;

	private Text BKBIONAALBB;

	private RectTransform BKIDOOJCIDP;

	private RectTransform OPLCGJHKKOF;

	private RectTransform DPNHKBFFPDN;

	private GFButton PFGAJCDENDG;

	private Image EJGADNNLLCD;

	private ScrollListChild NPACAGLIKFL;

	private static void GDBKMDEGHLD(ComScreenItemV2 CKGHCEKCCJG)
	{
		if (!(CKGHCEKCCJG == null))
		{
			CKGHCEKCCJG.IsReverse = false;
			CKGHCEKCCJG.SortId = 2013052;
			CKGHCEKCCJG.KAPHEOOPLNA(CKGHCEKCCJG.SortId);
			CKGHCEKCCJG.AKHPANHMLIF();
		}
	}

	private void IGFFADOCADG()
	{
		BOICFDLECGE();
		LMCGEGLALJA?.OOBMAFNFHCM();
	}

	private void EHBFICGNFFB(AOIHLBOAJCK OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && OIAPNLFMIFI.FPFOLIDNJCA != 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1020027);
			(Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.DarKovTeamShow) as HFGECEDBIFI)?.LDKOOJIPNPH();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponSkinMainPanel, new HBDBKHIDHKK.LJBFHJDBMON
			{
				GLMHFKJLMDP = OIAPNLFMIFI.FPFOLIDNJCA
			});
		}
	}

	private void OHLDDIEAHLK()
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("Switch");
			KNLOEPNJDIK.SetTrigger("Switch");
		}
	}

	private void GHIJHNBBEBK()
	{
		if (BLHKGHIELEL == null && EIOLKJPFNDD != null)
		{
			BLHKGHIELEL = Singleton<NNHAJKKJGGJ>.Instance.FMBHMDBFFIB(EIOLKJPFNDD.gameObject, DNKGLIDEGGH, PCCDJODHHBP, (IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null);
		}
		if (IJJELHLJMPD == null && NPACAGLIKFL != null)
		{
			IJJELHLJMPD = Singleton<NNHAJKKJGGJ>.Instance.JANLJCMLHAL(NPACAGLIKFL.gameObject, NOHDBKHPABD, ELIFCILNKAM, (IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null);
		}
	}

	[CompilerGenerated]
	private void OCAJFGMGIBK(object BPHHALPPCME)
	{
		GFOCCBGJCAC = null;
		if (IPIKCNCHHGC != null)
		{
			IPIKCNCHHGC.SetBool("Bool", value: true);
		}
	}

	private static void PFHFBOMOJBA(out int DCOALNEHDLD, out int CKOJMDAONBB)
	{
		DCOALNEHDLD = 0;
		CKOJMDAONBB = 0;
		List<uint> list = new List<uint>();
		MHJIIPMGNOD.KOIDBCIOKCD(list);
		for (int i = 0; i < list.Count; i++)
		{
			AOIHLBOAJCK.MJFIFKDFKAK(list.get_Item(i), out var DCOALNEHDLD2, out var CKOJMDAONBB2);
			DCOALNEHDLD += DCOALNEHDLD2;
			CKOJMDAONBB += CKOJMDAONBB2;
		}
	}

	private void OIPAOIIMKII(LoopGridViewItem FJBGLHBOJJI)
	{
		FJBGLHBOJJI.DMLAAAJAFLL = new AOIHLBOAJCK(FJBGLHBOJJI.HEBBAPGFALO);
	}

	private void FCPENHOKIHG(DEJEGMMKHHG OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			AAEBONIGLBC((IFHDLHNNDFB)OIAPNLFMIFI.IHGDNGKAEBP);
		}
	}

	private void GGDIOGELLHC()
	{
		MHJIIPMGNOD.KOIDBCIOKCD(NOHDBKHPABD);
		if (IJJELHLJMPD != null)
		{
			IJJELHLJMPD.ELJBEGGFCNM(NOHDBKHPABD);
		}
		MKMEFPHGEIN();
	}

	public void MHEEICBDOEE()
	{
		MDOOAFMLMFD();
		ONEHLKHCIML?.MHEEICBDOEE();
		AANAIHDMPKB?.MHEEICBDOEE();
		BLHKGHIELEL?.MHEEICBDOEE();
		BLHKGHIELEL = null;
		IJJELHLJMPD?.MHEEICBDOEE();
		IJJELHLJMPD = null;
	}

	private void JAKEIMCAINI()
	{
		MHJIIPMGNOD.MHGKKOPCKBL(DNKGLIDEGGH);
		if (KLILIADCKOI)
		{
			for (int num = DNKGLIDEGGH.Count - 1; num >= 0; num--)
			{
				if (!MHJIIPMGNOD.BMEDDPJLDFH(LKPKEOCIFAI.MNPEKGHPONG.GetDataById(DNKGLIDEGGH.get_Item(num), ignoreEmpty: true)))
				{
					DNKGLIDEGGH.RemoveAt(num);
				}
			}
		}
		if (BLHKGHIELEL != null)
		{
			BLHKGHIELEL.ELJBEGGFCNM(DNKGLIDEGGH);
		}
		NNOMBGPAKCF();
	}

	private void MKMEFPHGEIN()
	{
		BNLANFNBBBB.Clear();
		List<uint> list = ((IJJELHLJMPD != null) ? (IJJELHLJMPD.FNOOFEDENDP() as List<uint>) : null);
		if (list != null)
		{
			BNLANFNBBBB.AddRange(list);
		}
		else
		{
			BNLANFNBBBB.AddRange(NOHDBKHPABD);
		}
		int num = CKKOJJNHMAD();
		while (BNLANFNBBBB.Count < num)
		{
			BNLANFNBBBB.Add(0u);
		}
		if (!(PLPBJGOMMGH == null))
		{
			PLPBJGOMMGH.NDHGHLJMJKB = BNLANFNBBBB.Count;
			PLPBJGOMMGH.OOBMAFNFHCM();
		}
	}

	private void AJILLDHLCNJ()
	{
		KLILIADCKOI = false;
		PGCDLFJOLEL.JLMFMPLFJFL("ESHandbookKillEffectOwnedOnly", 0);
		MDOOAFMLMFD();
		if (IPIKCNCHHGC != null)
		{
			IPIKCNCHHGC.SetBool("Bool", value: false);
		}
	}

	public HOIEBIFBNAK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IEHMBOJDDEJ();
		DFEHDOIHKHN();
		GHIJHNBBEBK();
		KLILIADCKOI = PGCDLFJOLEL.OOCOIBFDPPE("ESHandbookKillEffectOwnedOnly") == 1;
		if (COGODCCAHMB != null)
		{
			COGODCCAHMB.HNHNMLLJGOI(CEHEEIHPJFG);
		}
		if (IKEPEGMNMKD != null)
		{
			IKEPEGMNMKD.HNHNMLLJGOI(BFEBKHCDNNO);
		}
		if (PFGAJCDENDG != null)
		{
			PFGAJCDENDG.HNHNMLLJGOI(BPBOECELGNO);
		}
		ONEHLKHCIML = PGNMJGNMBOG(DLOOICJMMMD, IFHDLHNNDFB.Chr);
		AANAIHDMPKB = PGNMJGNMBOG(AJEICNJJHLC, IFHDLHNNDFB.SkillEffect);
		AAEBONIGLBC(IFHDLHNNDFB.Chr);
		BHJMNKALEFH();
	}

	private void BOICFDLECGE()
	{
		KMFHNLHHFJK dataById = LKPKEOCIFAI.MNPEKGHPONG.GetDataById(GDHFPJKHHMF, ignoreEmpty: true);
		bool flag = MHJIIPMGNOD.BMEDDPJLDFH(dataById);
		bool flag2 = GDHFPJKHHMF == MHJIIPMGNOD.EIHLHHBPEFB();
		DPNHKBFFPDN.KJKHOEOBEPE(flag & flag2);
		BKIDOOJCIDP.KJKHOEOBEPE(flag && !flag2);
		LMFJPLHHFPE.KJKHOEOBEPE(!flag);
		if (BKBIONAALBB != null)
		{
			BKBIONAALBB.text = ((!flag && dataById != null && dataById.GIJJAKIBKHF != null) ? dataById.GIJJAKIBKHF.EFBNCCHMFCE : string.Empty);
		}
	}

	private void IFMBIMAPCIH(DMNBHOFODFL OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.LHAJBFDBCGB == 0)
		{
			return;
		}
		bool flag = DMNBHOFODFL.AIHKKFOMJFH(OIAPNLFMIFI.LHAJBFDBCGB);
		if (flag)
		{
			BHJMNKALEFH();
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("ESHandbookInternalRedRoot/ESHandbook_Skin_Root");
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("ESMainPanelRedRoot/ESMainPanel_Formation");
		}
		if (OIAPNLFMIFI.LHAJBFDBCGB == GDHFPJKHHMF)
		{
			if (flag)
			{
				LMCGEGLALJA?.OOBMAFNFHCM();
			}
		}
		else
		{
			GDHFPJKHHMF = OIAPNLFMIFI.LHAJBFDBCGB;
			EMHPHJJHFFN();
			LMCGEGLALJA?.OOBMAFNFHCM();
			OHLDDIEAHLK();
		}
	}

	private void PCCDJODHHBP()
	{
		NNOMBGPAKCF();
	}

	private void MDOOAFMLMFD()
	{
		if (GFOCCBGJCAC != null)
		{
			GFOCCBGJCAC?.OFCHJEBIIKP();
			GFOCCBGJCAC = null;
		}
	}

	private void ELIFCILNKAM()
	{
		MKMEFPHGEIN();
	}

	private void IEHMBOJDDEJ()
	{
		if (!(PLPBJGOMMGH == null))
		{
			PLPBJGOMMGH.FNDPOPNPFMI = OIPAOIIMKII;
			PLPBJGOMMGH.PLPAJEHLGFB = AJCOOMFPMBK;
		}
	}

	public void PCBDLJPKMLO()
	{
		KALELNHKEBM = IFHDLHNNDFB.Chr;
		LAAFPKIIJNJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		ODCKMPACLPK.KJKHOEOBEPE(JLDANEKNAAH: false);
		ONEHLKHCIML?.NKKEJDKGIKJ(GFDABLKFBKG: true);
		AANAIHDMPKB?.NKKEJDKGIKJ(GFDABLKFBKG: false);
		GDBKMDEGHLD(IJJELHLJMPD);
		GDBKMDEGHLD(BLHKGHIELEL);
		AJILLDHLCNJ();
	}

	private void EBLFMDPLGKL()
	{
		if (PIEBMALNKGH != null)
		{
			PFHFBOMOJBA(out var DCOALNEHDLD, out var _);
			PIEBMALNKGH.text = $"{DCOALNEHDLD}";
		}
		if (LBKBDEEJHHB != null)
		{
			LBKBDEEJHHB.text = $"{MHJIIPMGNOD.JCMKJCILGKJ()}";
		}
	}

	private void BFEBKHCDNNO(GameObject PJIBLJBPEAO)
	{
		if (GDHFPJKHHMF == 0 || !MHJIIPMGNOD.BMEDDPJLDFH(LKPKEOCIFAI.MNPEKGHPONG.GetDataById(GDHFPJKHHMF, ignoreEmpty: true)) || GDHFPJKHHMF == MHJIIPMGNOD.EIHLHHBPEFB())
		{
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.AILFBLLJDFL(GDHFPJKHHMF, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				IGFFADOCADG();
				PDOCNHDPILG.MEHAAEBGLAJ(2027011);
			}
		});
	}

	private void NNOMBGPAKCF()
	{
		HMCKGIABEOB.Clear();
		List<uint> list = ((BLHKGHIELEL != null) ? (BLHKGHIELEL.FNOOFEDENDP() as List<uint>) : null);
		if (list != null)
		{
			HMCKGIABEOB.AddRange(list);
		}
		else
		{
			HMCKGIABEOB.AddRange(DNKGLIDEGGH);
		}
		bool flag = HMCKGIABEOB.Count > 0;
		MLGCCFJBABL.KJKHOEOBEPE(!flag);
		JJCGIKMOGBP.KJKHOEOBEPE(flag);
		OOMFNDCEKIO.KJKHOEOBEPE(flag);
		if (flag)
		{
			EBFBFGEPFGP();
		}
		else
		{
			MDOOAFMLMFD();
		}
		CKEEIPFIDOO();
		EMHPHJJHFFN();
		if (!(LMCGEGLALJA == null))
		{
			LMCGEGLALJA.NDHGHLJMJKB = HMCKGIABEOB.Count;
			LMCGEGLALJA.OOBMAFNFHCM();
		}
	}

	private void CEHEEIHPJFG(GameObject PJIBLJBPEAO)
	{
		KLILIADCKOI = !KLILIADCKOI;
		PGCDLFJOLEL.JLMFMPLFJFL("ESHandbookKillEffectOwnedOnly", KLILIADCKOI ? 1 : 0);
		JAKEIMCAINI();
	}

	private DEJEGMMKHHG PGNMJGNMBOG(Button ILBHDFODPJI, IFHDLHNNDFB IEILGMKCPBD)
	{
		if (ILBHDFODPJI == null)
		{
			return null;
		}
		DEJEGMMKHHG dEJEGMMKHHG = new DEJEGMMKHHG(ILBHDFODPJI.transform);
		dEJEGMMKHHG.PKBKGFGNFBL((int)IEILGMKCPBD, FCPENHOKIHG);
		return dEJEGMMKHHG;
	}

	private void AAEBONIGLBC(IFHDLHNNDFB IEILGMKCPBD)
	{
		KALELNHKEBM = IEILGMKCPBD;
		bool flag = IEILGMKCPBD == IFHDLHNNDFB.Chr;
		LAAFPKIIJNJ.KJKHOEOBEPE(flag);
		ODCKMPACLPK.KJKHOEOBEPE(!flag);
		ONEHLKHCIML?.NKKEJDKGIKJ(flag);
		AANAIHDMPKB?.NKKEJDKGIKJ(!flag);
		if (flag)
		{
			GGDIOGELLHC();
		}
		else
		{
			JAKEIMCAINI();
		}
	}

	private void AJCOOMFPMBK(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is AOIHLBOAJCK aOIHLBOAJCK && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < BNLANFNBBBB.Count)
		{
			aOIHLBOAJCK.PKBKGFGNFBL(BNLANFNBBBB.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, EHBFICGNFFB);
		}
	}

	private void EMHPHJJHFFN()
	{
		bool flag = GDHFPJKHHMF != 0;
		OPLCGJHKKOF.KJKHOEOBEPE(!flag);
		if (OPLCGJHKKOF != null && OPLCGJHKKOF.parent != null)
		{
			Transform parent = OPLCGJHKKOF.parent;
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (child != OPLCGJHKKOF)
				{
					child.KJKHOEOBEPE(flag);
				}
			}
		}
		if (flag)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(GDHFPJKHHMF, ignoreEmpty: true);
			if (OAIBHHIJGOF != null)
			{
				OAIBHHIJGOF.text = ((dataById != null && dataById.LOFOELMBDBM != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
			}
			if (DIDAPCBGMIC != null)
			{
				DIDAPCBGMIC.text = ((dataById != null && dataById.HPIFBBHAPHL != null) ? dataById.HPIFBBHAPHL.EFBNCCHMFCE : string.Empty);
			}
			int lLHOLOLDGHL = dataById?.LLHOLOLDGHL ?? 1;
			if (PINAPNAOBJG != null)
			{
				PINAPNAOBJG.color = HOMJKCMHFCE.BNKHNBLJLLJ(lLHOLOLDGHL, PINAPNAOBJG.color.a);
			}
			if (DHDDDHLGPLD != null)
			{
				DHDDDHLGPLD.color = HOMJKCMHFCE.BNKHNBLJLLJ(lLHOLOLDGHL, DHDDDHLGPLD.color.a);
			}
			KMFHNLHHFJK dataById2 = LKPKEOCIFAI.MNPEKGHPONG.GetDataById(GDHFPJKHHMF, ignoreEmpty: true);
			if (EJGADNNLLCD != null)
			{
				string text = dataById2?.PMGNHJPHHKA;
				EJGADNNLLCD.NOKAKOLECDM((!string.IsNullOrEmpty(text)) ? APCFNMEIDEM.CBCCOEEJCOB(text) : null);
			}
			BOICFDLECGE();
		}
	}

	private void BPBOECELGNO(GameObject PJIBLJBPEAO)
	{
		if (GDHFPJKHHMF != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookKillEffectVideoDialog, new CAMJOBJEOLF.BGPIPNMKCNC
			{
				NDJODELPCEN = GDHFPJKHHMF
			});
		}
	}

	private void JGPAIIJKFKC(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is DMNBHOFODFL dMNBHOFODFL && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < HMCKGIABEOB.Count)
		{
			uint num = HMCKGIABEOB.get_Item(JFDBEBMJNEE);
			KMFHNLHHFJK dataById = LKPKEOCIFAI.MNPEKGHPONG.GetDataById(num, ignoreEmpty: true);
			dMNBHOFODFL.BCEPAPCNENG(num, JFDBEBMJNEE, MHJIIPMGNOD.BMEDDPJLDFH(dataById), num == GDHFPJKHHMF, num == MHJIIPMGNOD.EIHLHHBPEFB(), IFMBIMAPCIH);
		}
	}

	private void EBFBFGEPFGP()
	{
		MDOOAFMLMFD();
		if (IPIKCNCHHGC == null)
		{
			return;
		}
		if (!KLILIADCKOI)
		{
			IPIKCNCHHGC.SetBool("Bool", value: false);
			return;
		}
		GFOCCBGJCAC?.OFCHJEBIIKP();
		GFOCCBGJCAC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			GFOCCBGJCAC = null;
			if (IPIKCNCHHGC != null)
			{
				IPIKCNCHHGC.SetBool("Bool", value: true);
			}
		});
	}

	public void OOBMAFNFHCM()
	{
		EBLFMDPLGKL();
		BHJMNKALEFH();
		if (KALELNHKEBM == IFHDLHNNDFB.Chr)
		{
			GGDIOGELLHC();
		}
		else
		{
			JAKEIMCAINI();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void HPJMLHEGAOD(LoopGridViewItem FJBGLHBOJJI)
	{
		FJBGLHBOJJI.DMLAAAJAFLL = new DMNBHOFODFL(FJBGLHBOJJI.HEBBAPGFALO);
	}

	private int CKKOJJNHMAD()
	{
		if (PLPBJGOMMGH == null)
		{
			return 1;
		}
		LoopGridView loopGridView = PLPBJGOMMGH.KEDAMGPDDGJ();
		if (loopGridView == null)
		{
			return 1;
		}
		float x = loopGridView.NNMEHCHAHPN.x;
		float x2 = loopGridView.EOOHFOPAMBG.x;
		float num = ((loopGridView.HHNFJCNFFPH != null) ? ((float)loopGridView.HHNFJCNFFPH.left) : 0f);
		float num2 = ((loopGridView.HHNFJCNFFPH != null) ? ((float)loopGridView.HHNFJCNFFPH.right) : 0f);
		if (x <= 0f)
		{
			RectTransform rectTransform = ((loopGridView.JCDPLPCPPDA != null) ? loopGridView.JCDPLPCPPDA.content : null);
			GridLayoutGroup gridLayoutGroup = ((rectTransform != null) ? rectTransform.GetComponent<GridLayoutGroup>() : null);
			if (gridLayoutGroup == null)
			{
				return 1;
			}
			x = gridLayoutGroup.cellSize.x;
			x2 = gridLayoutGroup.spacing.x;
			num = gridLayoutGroup.padding.left;
			num2 = gridLayoutGroup.padding.right;
		}
		if (x <= 0f)
		{
			return 1;
		}
		float num3 = loopGridView.OOLJNABNOPN;
		if (num3 <= 0f && loopGridView.JCDPLPCPPDA != null && loopGridView.JCDPLPCPPDA.viewport != null)
		{
			Canvas.ForceUpdateCanvases();
			num3 = loopGridView.OOLJNABNOPN;
			if (num3 <= 0f)
			{
				num3 = loopGridView.JCDPLPCPPDA.viewport.rect.width;
			}
		}
		if (num3 <= 0f)
		{
			return 1;
		}
		int b = Mathf.FloorToInt((num3 - num - num2 + x2) / (x + x2));
		return Mathf.Max(1, b);
	}

	private void BHJMNKALEFH()
	{
		ONEHLKHCIML?.LIECKMJFODD(MHJIIPMGNOD.LOLOGPEIPDN());
		AANAIHDMPKB?.LIECKMJFODD(MHJIIPMGNOD.NMPJCDFNHNJ());
	}

	[CompilerGenerated]
	private void OHCHGODGHHP(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			IGFFADOCADG();
			PDOCNHDPILG.MEHAAEBGLAJ(2027011);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DLOOICJMMMD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnChr");
		AJEICNJJHLC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSkillEffect");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		ODCKMPACLPK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_KillEffect");
		PLPBJGOMMGH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpGunList");
		PIEBMALNKGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GetNum");
		LBKBDEEJHHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_KillEffectNum");
		LMCGEGLALJA = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpEffectList");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		MLGCCFJBABL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmptyList");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		COGODCCAHMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Switch");
		IPIKCNCHHGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Switch");
		OAIBHHIJGOF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EffectName");
		DHDDDHLGPLD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EffectQualityColor2");
		PINAPNAOBJG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EffectQualityColor1");
		DIDAPCBGMIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EffectDes");
		IKEPEGMNMKD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Use");
		LMFJPLHHFPE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BottomLock");
		BKBIONAALBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BottomLockText");
		BKIDOOJCIDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Use");
		OPLCGJHKKOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightEmpty");
		DPNHKBFFPDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ing");
		PFGAJCDENDG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Video");
		EJGADNNLLCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Video");
		NPACAGLIKFL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen_1");
	}

	private void CKEEIPFIDOO()
	{
		if (!HMCKGIABEOB.Contains(GDHFPJKHHMF) || GDHFPJKHHMF == 0)
		{
			uint num = MHJIIPMGNOD.EIHLHHBPEFB();
			GDHFPJKHHMF = (HMCKGIABEOB.Contains(num) ? num : ((HMCKGIABEOB.Count > 0) ? HMCKGIABEOB.get_Item(0) : 0u));
		}
	}

	private void DFEHDOIHKHN()
	{
		if (!(LMCGEGLALJA == null))
		{
			LMCGEGLALJA.FNDPOPNPFMI = HPJMLHEGAOD;
			LMCGEGLALJA.PLPAJEHLGFB = JGPAIIJKFKC;
		}
	}
}
