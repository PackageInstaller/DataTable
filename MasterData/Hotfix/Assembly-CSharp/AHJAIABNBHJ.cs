using System;
using System.Collections.Generic;
using GF.DarKov.Guide;
using UnityEngine;

public sealed class AHJAIABNBHJ : CCFMAICOEKF, FNPEBMDEGJM
{
	private readonly Dictionary<string, DIBNAMHNDIH> KABAAJFPNHH = new Dictionary<string, DIBNAMHNDIH>();

	private readonly HashSet<string> CGJBBOFJEOP = new HashSet<string>();

	private readonly ADHEICPFDLI CCHAHNKCIIK = new ADHEICPFDLI();

	private readonly List<GDNBCLFFKIK> EOCPJOBENBM = new List<GDNBCLFFKIK>();

	private readonly Dictionary<uint, GuideAuthoringRow> JGCOPACGMGC = new Dictionary<uint, GuideAuthoringRow>();

	private readonly Dictionary<uint, GuideAuthoringRow> IMNBFKINFIL = new Dictionary<uint, GuideAuthoringRow>();

	private readonly List<int> FCOELPAIMJK = new List<int>();

	private readonly List<GuideAuthoringRow> LMFNALLAMHF = new List<GuideAuthoringRow>();

	private List<NBPIKMGAOKK> BKHJDDFMOPF;

	private List<OONJNCHKKCN> AFJABKLFEEN;

	private DarKovGuideAuthoringConfig BLFOEJILJML;

	private CFJNEFGKILH EGCCICKHHND;

	public string EEONDHPKNNN => "本地配置";

	public int BFAJILANAPH
	{
		get
		{
			if (!JMPMDLNJKKJ)
			{
				return 0;
			}
			return BLFOEJILJML.FEJNPHPHAOF("tutorial_group");
		}
	}

	public bool JMPMDLNJKKJ
	{
		get
		{
			if (BLFOEJILJML != null && BLFOEJILJML.enabled)
			{
				return BLFOEJILJML.sheets != null;
			}
			return false;
		}
	}

	public void GEHJGFDABCI()
	{
		KABAAJFPNHH.Clear();
		CGJBBOFJEOP.Clear();
		BKHJDDFMOPF = null;
		AFJABKLFEEN = null;
		JGCOPACGMGC.Clear();
		IMNBFKINFIL.Clear();
	}

	public bool OIMGKOACCLO(uint DONIJOKCEHD, out string MOFINOEMDNB)
	{
		MOFINOEMDNB = null;
		if (!JMPMDLNJKKJ || BLFOEJILJML.IIOONFHFAMK((int)DONIJOKCEHD) == null)
		{
			return false;
		}
		MOFINOEMDNB = "local:" + DONIJOKCEHD;
		return true;
	}

	public bool PMGAONBEODA(uint DDDBJCFCICI, out string EFAOABPGIJN, out string BAIMPKFCIGM, out string FCLKOPMCDAO)
	{
		EFAOABPGIJN = null;
		BAIMPKFCIGM = null;
		FCLKOPMCDAO = null;
		if (!JGCOPACGMGC.TryGetValue(DDDBJCFCICI, out var value) || value == null)
		{
			return false;
		}
		EFAOABPGIJN = value.GMBACJEEACH("text");
		BAIMPKFCIGM = value.GMBACJEEACH("text_female");
		FCLKOPMCDAO = value.GMBACJEEACH("name");
		return true;
	}

	public List<NBPIKMGAOKK> EGKHDCBEPNO()
	{
		if (BKHJDDFMOPF != null)
		{
			return BKHJDDFMOPF;
		}
		BKHJDDFMOPF = new List<NBPIKMGAOKK>();
		IMNBFKINFIL.Clear();
		List<GuideAuthoringRow> list = (JMPMDLNJKKJ ? BLFOEJILJML.LBPOADKAFHA("tutorial_ppt", LGAKHOFBHKD: false) : null);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				GuideAuthoringRow guideAuthoringRow = list.get_Item(i);
				if (guideAuthoringRow != null)
				{
					NBPIKMGAOKK nBPIKMGAOKK = new NBPIKMGAOKK
					{
						BJHIGAPDGBP = (uint)guideAuthoringRow.OOCOIBFDPPE("id"),
						HIJKKAEFEIB = (uint)guideAuthoringRow.OOCOIBFDPPE("ppt_group"),
						LEFFCBEKPHF = (uint)guideAuthoringRow.OOCOIBFDPPE("page_index"),
						EDILFLBBNEL = guideAuthoringRow.GMBACJEEACH("image_path")
					};
					BKHJDDFMOPF.Add(nBPIKMGAOKK);
					IMNBFKINFIL.set_Item(nBPIKMGAOKK.BJHIGAPDGBP, guideAuthoringRow);
				}
			}
		}
		return BKHJDDFMOPF;
	}

	private void HJNGNGHPFBE(List<GuideAuthoringRow> CALELGLPLBN)
	{
		EOCPJOBENBM.Clear();
		JGCOPACGMGC.Clear();
		for (int i = 0; i < CALELGLPLBN.Count; i++)
		{
			GuideAuthoringRow guideAuthoringRow = CALELGLPLBN.get_Item(i);
			if (guideAuthoringRow != null)
			{
				EOCPJOBENBM.Add(EIPNBGBHIKK(guideAuthoringRow));
				JGCOPACGMGC.set_Item((uint)guideAuthoringRow.OOCOIBFDPPE("id"), guideAuthoringRow);
			}
		}
		EOCPJOBENBM.Sort(GAOGBOHEIMD);
	}

	private bool JKPCJNMACIC(string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, out DIBNAMHNDIH CKDEHPPKOEB)
	{
		if (KABAAJFPNHH.TryGetValue(MOFINOEMDNB, out CKDEHPPKOEB))
		{
			return true;
		}
		if (HHFNBNJIJJB == null && CGJBBOFJEOP.Contains(MOFINOEMDNB))
		{
			return false;
		}
		string text = MOFINOEMDNB.Substring("local:".Length);
		if (!int.TryParse(text, out var result) || result == 0)
		{
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "flowId", "流程标识里的组 id「" + text + "」不是有效数字。本地流程标识形如 local:1201。");
			return false;
		}
		GuideAuthoringRow guideAuthoringRow = BLFOEJILJML.IIOONFHFAMK(result);
		if (guideAuthoringRow == null)
		{
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "group", "引导组 " + result + " 不在本地配置里。请在引导组编辑器里加上这一组。");
			return false;
		}
		BLFOEJILJML.HGJPBGKCFGC(result, LMFNALLAMHF);
		if (LMFNALLAMHF.Count == 0)
		{
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "group", "引导组 " + result + " 一页都没有。请在引导页编辑器里给该组配至少一行。");
			return false;
		}
		for (int i = 0; i < LMFNALLAMHF.Count; i++)
		{
			GuideAuthoringRow guideAuthoringRow2 = LMFNALLAMHF.get_Item(i);
			if (guideAuthoringRow2 != null && (guideAuthoringRow2.OOCOIBFDPPE("id") < 0 || guideAuthoringRow2.OOCOIBFDPPE("group") < 0))
			{
				HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, i, "id", "第 " + (i + 1) + " 页的 id 或 group 是负数。编号一律填正整数,页 id 的惯例是组 id×1000 加三位序号。");
				return false;
			}
		}
		HJNGNGHPFBE(LMFNALLAMHF);
		ADHEICPFDLI hHFNBNJIJJB = HHFNBNJIJJB ?? CCHAHNKCIIK;
		if (HHFNBNJIJJB == null)
		{
			CCHAHNKCIIK.NIJCKENBIHJ();
		}
		bool flag = FNKIIADNNAA.BAIOGMPCNNN(KKHHMGEOPKM(guideAuthoringRow), EOCPJOBENBM, MOFINOEMDNB, hHFNBNJIJJB, this, out var CKDEHPPKOEB2);
		EOCPJOBENBM.Clear();
		if (!flag)
		{
			return false;
		}
		if (!NCEKBDFFCLG.DPDOMOFBFAB(CKDEHPPKOEB2, EEONDHPKNNN, EGCCICKHHND, hHFNBNJIJJB))
		{
			return false;
		}
		KABAAJFPNHH.set_Item(MOFINOEMDNB, CKDEHPPKOEB2);
		CKDEHPPKOEB = CKDEHPPKOEB2;
		return true;
	}

	public bool HMAJFGKLHGE(uint OPMNEAJPIKH, out string EFAOABPGIJN, out string FGEANDDHBBM)
	{
		EFAOABPGIJN = null;
		FGEANDDHBBM = null;
		if (!IMNBFKINFIL.TryGetValue(OPMNEAJPIKH, out var value) || value == null)
		{
			return false;
		}
		EFAOABPGIJN = value.GMBACJEEACH("text");
		FGEANDDHBBM = value.GMBACJEEACH("title");
		return true;
	}

	private static int GAOGBOHEIMD(GDNBCLFFKIK ACCGGGPIHAM, GDNBCLFFKIK FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCC*/;
	}

	private void ELDBLFAKLKC(List<string> PLDNADKNAIA)
	{
		GFEKCKGBCAB.EJBBKLEIMOJ(out var PAPNJOHELJJ, out var CNIAKPFKFJF);
		bool cNNDFDNKAJM = GFEKCKGBCAB.LKANAIOLNNM();
		List<GuideAuthoringRow> list = BLFOEJILJML.LBPOADKAFHA("tutorial_group", LGAKHOFBHKD: false);
		if (list == null)
		{
			return;
		}
		List<GuideAuthoringRow> list2 = new List<GuideAuthoringRow>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			GuideAuthoringRow guideAuthoringRow = list.get_Item(i);
			if (guideAuthoringRow == null || guideAuthoringRow.OOCOIBFDPPE("timing") != 22 || !GFEKCKGBCAB.POGGKICJPKK((uint)guideAuthoringRow.OOCOIBFDPPE("platform"), cNNDFDNKAJM))
			{
				continue;
			}
			int num = OEIDODEDJFP(guideAuthoringRow);
			if (num == 0 || num == (int)PAPNJOHELJJ)
			{
				int num2 = guideAuthoringRow.OOCOIBFDPPE("difficulty");
				if (num2 == 0 || (CNIAKPFKFJF >= 0 && num2 == CNIAKPFKFJF))
				{
					list2.Add(guideAuthoringRow);
				}
			}
		}
		list2.Sort(NOINDKOBLEB);
		for (int j = 0; j < list2.Count; j++)
		{
			PLDNADKNAIA.Add("local:" + list2.get_Item(j).OOCOIBFDPPE("id"));
		}
	}

	private static DarKovGuideAuthoringConfig FAOOBLBLDPJ()
	{
		return PBBDCHLHEGL.EOOJPPCBNLE<DarKovGuideAuthoringConfig>("Assets/ConfigPrefab/DarKov/Guide/DarKovGuideAuthoring.asset");
	}

	private static int NOINDKOBLEB(GuideAuthoringRow ACCGGGPIHAM, GuideAuthoringRow FMDHHEJLPML)
	{
		int num = ACCGGGPIHAM.OOCOIBFDPPE("priority").CompareTo(FMDHHEJLPML.OOCOIBFDPPE("priority"));
		if (num == 0)
		{
			return ACCGGGPIHAM.OOCOIBFDPPE("id").CompareTo(FMDHHEJLPML.OOCOIBFDPPE("id"));
		}
		return num;
	}

	private static LIGDLENKEBD KKHHMGEOPKM(GuideAuthoringRow MBGNAOPMGKG)
	{
		LIGDLENKEBD lIGDLENKEBD = new LIGDLENKEBD
		{
			BJHIGAPDGBP = (uint)MBGNAOPMGKG.OOCOIBFDPPE("id"),
			GICFPAGICGE = (uint)OEIDODEDJFP(MBGNAOPMGKG),
			MMDABBJGEAC = (uint)MBGNAOPMGKG.OOCOIBFDPPE("difficulty"),
			APCHGALNNDA = (uint)MBGNAOPMGKG.OOCOIBFDPPE("platform"),
			GMMDDKGEFAI = (uint)MBGNAOPMGKG.OOCOIBFDPPE("priority"),
			NBIFPAEECFE = (uint)MBGNAOPMGKG.OOCOIBFDPPE("timing"),
			MEMPOFNAOKJ = (uint)MBGNAOPMGKG.OOCOIBFDPPE("finish_condition"),
			BJOCDONIKOC = (uint)MBGNAOPMGKG.OOCOIBFDPPE("is_pause"),
			LBOILJLNEOO = MBGNAOPMGKG.EMNDFIBKDBE("flow_timeout"),
			DPFECJPLKDN = (uint)MBGNAOPMGKG.OOCOIBFDPPE("abort_on_death"),
			HPJHGCMDJAB = (uint)MBGNAOPMGKG.OOCOIBFDPPE("kind")
		};
		List<int> list = new List<int>(2);
		MBGNAOPMGKG.DCCGHOCEIOF("finish_group", list);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) > 0)
			{
				lIGDLENKEBD.KBOHHHCGPCA.Add((uint)list.get_Item(i));
			}
		}
		return lIGDLENKEBD;
	}

	public List<OONJNCHKKCN> OCANKKCHICK()
	{
		if (AFJABKLFEEN != null)
		{
			return AFJABKLFEEN;
		}
		AFJABKLFEEN = new List<OONJNCHKKCN>();
		List<GuideAuthoringRow> list = (JMPMDLNJKKJ ? BLFOEJILJML.LBPOADKAFHA("tutorial_resource", LGAKHOFBHKD: false) : null);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				GuideAuthoringRow guideAuthoringRow = list.get_Item(i);
				if (guideAuthoringRow != null)
				{
					int num = guideAuthoringRow.OOCOIBFDPPE("group");
					if (num == 0)
					{
						num = guideAuthoringRow.OOCOIBFDPPE("tutorial_resource_group");
					}
					AFJABKLFEEN.Add(new OONJNCHKKCN
					{
						BJHIGAPDGBP = (uint)guideAuthoringRow.OOCOIBFDPPE("id"),
						BJHCINKIEBB = (uint)num,
						LPKNPCOLKDJ = guideAuthoringRow.GMBACJEEACH("path"),
						AEOIJKKLFFG = guideAuthoringRow.GMBACJEEACH("mount"),
						EKPALGJNNIE = (uint)guideAuthoringRow.OOCOIBFDPPE("fade_in"),
						JFDGPGHLCKL = (uint)guideAuthoringRow.OOCOIBFDPPE("fade_out"),
						PILLIJMCNIG = (uint)guideAuthoringRow.OOCOIBFDPPE("hide_hud")
					});
				}
			}
		}
		return AFJABKLFEEN;
	}

	public void DBFIIBDCIDN(EFIHPCHBFAM JGOHFGILPLF)
	{
		List<GuideAuthoringRow> list = (JMPMDLNJKKJ ? BLFOEJILJML.LBPOADKAFHA("tutorial_anchor", LGAKHOFBHKD: false) : null);
		if (JGOHFGILPLF == null || list == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			GuideAuthoringRow guideAuthoringRow = list.get_Item(i);
			if (guideAuthoringRow != null)
			{
				int num2 = guideAuthoringRow.OOCOIBFDPPE("id");
				if (num2 != 0)
				{
					JGOHFGILPLF.HBADCEFODGB(OPADFCOKLIM: new Vector3(guideAuthoringRow.OOCOIBFDPPE("x"), guideAuthoringRow.OOCOIBFDPPE("y"), guideAuthoringRow.OOCOIBFDPPE("z")) / 100f, IHCHOJFOAAJ: num2.ToString());
					num++;
				}
			}
		}
		if (num > 0)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		}
	}

	private static int OEIDODEDJFP(GuideAuthoringRow MBGNAOPMGKG)
	{
		int num = MBGNAOPMGKG.OOCOIBFDPPE("stage_id");
		if (num == 0)
		{
			return MBGNAOPMGKG.OOCOIBFDPPE("condition");
		}
		return num;
	}

	public void OKHHPCNMIAC()
	{
		GEHJGFDABCI();
		if (!Application.isEditor && !Debug.isDebugBuild)
		{
			BLFOEJILJML = null;
			return;
		}
		try
		{
			BLFOEJILJML = FAOOBLBLDPJ();
		}
		catch (Exception arg)
		{
			BLFOEJILJML = null;
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} authoring config load failed err={1}", "[DarKovGuide]", arg));
			return;
		}
		if (BLFOEJILJML == null)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		}
		else
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		}
	}

	public bool ACNBGDGCHPN(string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, out DIBNAMHNDIH CKDEHPPKOEB)
	{
		CKDEHPPKOEB = null;
		if (string.IsNullOrEmpty(MOFINOEMDNB) || !MOFINOEMDNB.StartsWith("local:", StringComparison.Ordinal))
		{
			return false;
		}
		if (!JMPMDLNJKKJ)
		{
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "配置", "本地引导配置没有加载或整份被停用。请在Assets/ConfigPrefab/DarKov/Guide/DarKovGuideAuthoring.asset建好配置资产并勾上 enabled。");
			return false;
		}
		try
		{
			bool flag = JKPCJNMACIC(MOFINOEMDNB, HHFNBNJIJJB, out CKDEHPPKOEB);
			if (flag)
			{
				CGJBBOFJEOP.Remove(MOFINOEMDNB);
			}
			else
			{
				CGJBBOFJEOP.Add(MOFINOEMDNB);
			}
			return flag;
		}
		catch (Exception ex)
		{
			CGJBBOFJEOP.Add(MOFINOEMDNB);
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "装配", "装配过程抛出异常:" + ex.Message + "。请对照日志堆栈检查配置内容。");
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} authoring assemble exception flow={1} err={2}", "[DarKovGuide]", MOFINOEMDNB, ex));
			return false;
		}
	}

	public void BINMAMMDPFN(CFJNEFGKILH OCNLNDDDMFI)
	{
		EGCCICKHHND = OCNLNDDDMFI;
	}

	private GDNBCLFFKIK EIPNBGBHIKK(GuideAuthoringRow MBGNAOPMGKG)
	{
		GDNBCLFFKIK gDNBCLFFKIK = new GDNBCLFFKIK
		{
			BJHIGAPDGBP = (uint)MBGNAOPMGKG.OOCOIBFDPPE("id"),
			BJHCINKIEBB = (uint)MBGNAOPMGKG.OOCOIBFDPPE("group"),
			DGFNHEKFACP = MBGNAOPMGKG.HMJGALHBBFB("can_skip"),
			FJFJHNBDGDA = MBGNAOPMGKG.GMBACJEEACH("avatar"),
			FOBAMNDJMAL = MBGNAOPMGKG.GMBACJEEACH("avatar_female"),
			JINKPGKGOIF = MBGNAOPMGKG.GMBACJEEACH("text_position"),
			OOKEJGOGFFC = (uint)MBGNAOPMGKG.OOCOIBFDPPE("click_type"),
			DLMGKJEOPEP = MBGNAOPMGKG.GMBACJEEACH("click_area_position"),
			LHGMLNPNEJD = MBGNAOPMGKG.GMBACJEEACH("click_area_size"),
			BNCPPBLJPDE = MBGNAOPMGKG.GMBACJEEACH("focus_point"),
			OODCGAFFCGG = MBGNAOPMGKG.GMBACJEEACH("camera_target"),
			PMDKHFALEEJ = (uint)MBGNAOPMGKG.OOCOIBFDPPE("click_mask"),
			BNFCFLKDEGN = (uint)MBGNAOPMGKG.OOCOIBFDPPE("next_button"),
			MHNLELMDLHI = MBGNAOPMGKG.EMNDFIBKDBE("delay"),
			FGDGPFKEDMD = (uint)MBGNAOPMGKG.OOCOIBFDPPE("finish_type"),
			MNKINNONIMG = (uint)MBGNAOPMGKG.OOCOIBFDPPE("finish_par"),
			BBPACOHGMJK = (uint)MBGNAOPMGKG.OOCOIBFDPPE("finish_par2"),
			IMLFCDPHHLJ = MBGNAOPMGKG.GMBACJEEACH("finish_par_str"),
			CBFJLDCOAAM = (uint)MBGNAOPMGKG.OOCOIBFDPPE("hide_ui"),
			BNOMCGGPBKG = (uint)MBGNAOPMGKG.OOCOIBFDPPE("mask_control"),
			PBKAEAIGMIM = (uint)MBGNAOPMGKG.OOCOIBFDPPE("click_area_effect_type"),
			KOHLIFLNGJD = MBGNAOPMGKG.GMBACJEEACH("click_area_effect_res"),
			IEGMBBIOBEE = (uint)MBGNAOPMGKG.OOCOIBFDPPE("click_area_effect_rate"),
			MMGPGFBCAKD = MBGNAOPMGKG.GMBACJEEACH("resource_ids"),
			HIJKKAEFEIB = (uint)MBGNAOPMGKG.OOCOIBFDPPE("ppt_group"),
			KGFHPBMADND = (uint)MBGNAOPMGKG.OOCOIBFDPPE("audio_id"),
			KHMDGDADDAH = MBGNAOPMGKG.GMBACJEEACH("actor_turn"),
			EPDFAEKMDAI = MBGNAOPMGKG.GMBACJEEACH("actor_move"),
			BBMEMCDLKCO = (uint)MBGNAOPMGKG.OOCOIBFDPPE("cutscene_id"),
			DMHCKOJOPNN = (uint)MBGNAOPMGKG.OOCOIBFDPPE("avg_id"),
			ENOKIPILAGG = MBGNAOPMGKG.EMNDFIBKDBE("text_seconds"),
			NKGAPKMELOC = (uint)MBGNAOPMGKG.OOCOIBFDPPE("stage_end"),
			PDIEGLGAGDH = MBGNAOPMGKG.GMBACJEEACH("ui_block"),
			AHHEGJHDLCE = (uint)MBGNAOPMGKG.OOCOIBFDPPE("profile"),
			PPOHPMKOJOO = (uint)MBGNAOPMGKG.OOCOIBFDPPE("hud_stage"),
			EKHGNJMGLED = MBGNAOPMGKG.GMBACJEEACH("hud_show"),
			GEPJEBLPAMB = MBGNAOPMGKG.GMBACJEEACH("hud_hide"),
			DKMNLKNMCJG = MBGNAOPMGKG.EMNDFIBKDBE("step_timeout"),
			EMANEIMOAOK = (uint)MBGNAOPMGKG.OOCOIBFDPPE("timeout_action"),
			PDJMDMHCPIL = MBGNAOPMGKG.GMBACJEEACH("resident_key"),
			IPNCGAECFHJ = MBGNAOPMGKG.GMBACJEEACH("key_allow"),
			NNFLAMACFFM = MBGNAOPMGKG.GMBACJEEACH("key_block"),
			DGGDFKCIBHD = MBGNAOPMGKG.GMBACJEEACH("require_ui"),
			ONFJAIKAFNB = (uint)MBGNAOPMGKG.OOCOIBFDPPE("click_through"),
			DOGGPLPHBBI = MBGNAOPMGKG.GMBACJEEACH("drag_hint")
		};
		MBGNAOPMGKG.DCCGHOCEIOF("block_interact", FCOELPAIMJK);
		for (int i = 0; i < FCOELPAIMJK.Count; i++)
		{
			if (FCOELPAIMJK.get_Item(i) > 0)
			{
				gDNBCLFFKIK.HOMMNCEDPBC.Add((uint)FCOELPAIMJK.get_Item(i));
			}
		}
		return gDNBCLFFKIK;
	}

	public void KLIDMIBDLPB(List<string> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		if (!JMPMDLNJKKJ || !BLFOEJILJML.autoStart)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
			return;
		}
		_ = PLDNADKNAIA.Count;
		try
		{
			ELDBLFAKLKC(PLDNADKNAIA);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} authoring collect flow ids failed err={1}", "[DarKovGuide]", arg));
		}
	}

	public void LEFEMHFPPKA(DarKovGuideAuthoringConfig OHOBGIGFMNL)
	{
		GEHJGFDABCI();
		BLFOEJILJML = OHOBGIGFMNL;
	}
}
