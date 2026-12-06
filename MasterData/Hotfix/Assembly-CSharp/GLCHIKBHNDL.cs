using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLCHIKBHNDL : DODPENOBKGN
{
	[CompilerGenerated]
	private sealed class JCFGJADMJBM
	{
		public uint pid;

		public GLCHIKBHNDL _003C_003E4__this;

		internal void HOEFKHLNKJP(GameObject go)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE9*/;
		}

		internal void JEPFEANFKMA(GameObject go)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE9*/;
		}

		public JCFGJADMJBM()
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

	[CompilerGenerated]
	private sealed class HODJCLKMNAL
	{
		public Animator meshAnimator;

		public HODJCLKMNAL()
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

		internal float OJKEGELFGAB()
		{
			return meshAnimator.GetFloat("Blend");
		}

		internal void JLDCHHOODNL(float value)
		{
			meshAnimator.SetFloat("Blend", value);
		}
	}

	public List<DEIMPHBOEJP> AKNHAEAPKHG = new List<DEIMPHBOEJP>();

	public List<IBMHMAJNPLL> AMONFMCPLNL = new List<IBMHMAJNPLL>();

	private List<COJJCPIBCNO> LBBPBINIDIA = new List<COJJCPIBCNO>();

	private List<TweenerCore<float, float, FloatOptions>> EJEACMMFOAA = new List<TweenerCore<float, float, FloatOptions>>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private RectTransform GKINHFJFEHH;

	private Component ALECNAFCFKO;

	private ScrollListChild PIJJIBDHMPP;

	private ScrollListChild BBGJPEIHAMM;

	private Text MDPHBEDHNFI;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Image LMOJAIEHJMC;

	private GFButton CLGCPGOHAND;

	private ScrollListChild OOIPMKOBOMB;

	private Button KBEPECPNDLG;

	private GFButton AKBAHJAGKDM;

	private SmoothMask JIOGBBNINNP;

	private GFButton FMKCHAANHAE;

	private ScrollListChild AHLAACCPENA;

	private RectTransform OMCODGLDEAF;

	public GLCHIKBHNDL(Transform IIHMKDNGOAA, FCBGDDIAMML DHPPGIAJIIB)
		: base(IIHMKDNGOAA, DHPPGIAJIIB)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = (GameObject BPHHALPPCME) =>
		{
			KNLOEPNJDIK.SetBool("AttributeInfo", !KNLOEPNJDIK.GetBool("AttributeInfo"));
		};
		MHCKECCEIAH.DCCGIKDBLPO(KBEPECPNDLG).onClick = DPNLMHHGFCC;
		MHCKECCEIAH.DCCGIKDBLPO(AKBAHJAGKDM).onClick = LHMLJGFBNEI;
		MHCKECCEIAH.DCCGIKDBLPO(FMKCHAANHAE).onClick = MPKDHDGPHMF;
		for (uint num = 1u; num <= 6; num++)
		{
			JCFGJADMJBM CS_0024_003C_003E8__locals7 = new JCFGJADMJBM();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.pid = num;
			GFButton component = GKINHFJFEHH.Find($"GrpMode{CS_0024_003C_003E8__locals7.pid}").GetComponent<GFButton>();
			MHCKECCEIAH.DCCGIKDBLPO(component).onClick = (GameObject go) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE9*/;
			};
			MHCKECCEIAH.DCCGIKDBLPO(component.transform.Find("GrpBtnName/Content").GetComponent<UIContainer>().BAELAHFIHKD()).onClick = (GameObject go) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE9*/;
			};
			AKNHAEAPKHG.Add(new DEIMPHBOEJP(PIJJIBDHMPP.GHHMGPGKEBD()));
			AKNHAEAPKHG.get_Item((int)(CS_0024_003C_003E8__locals7.pid - 1)).FFGCGIOHHCH(CS_0024_003C_003E8__locals7.pid);
			AMONFMCPLNL.Add(new IBMHMAJNPLL(BBGJPEIHAMM.GHHMGPGKEBD()));
			AMONFMCPLNL.get_Item((int)(CS_0024_003C_003E8__locals7.pid - 1)).FFGCGIOHHCH(CS_0024_003C_003E8__locals7.pid, num % 2 == 0);
			GKINHFJFEHH.Find($"GrpMode{num}/Root/ImgIcon").GetComponent<Image>().sprite = APCFNMEIDEM.CEOIKOACMKE(num);
		}
		for (int num2 = 1; num2 <= 3; num2++)
		{
			LBBPBINIDIA.Add(new COJJCPIBCNO(AHLAACCPENA.GHHMGPGKEBD()));
		}
		AHLAACCPENA.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<MessageSystemEx>.Instance.AddListener(29103u, BFHCPLDPELO);
	}

	public override void CADMIGPKNIM()
	{
		KNLOEPNJDIK.SetTrigger("FadeIn_2");
		KDAKOHMOOAC();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GKINHFJFEHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MeshParent");
		ALECNAFCFKO = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_NameParent");
		PIJJIBDHMPP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_AttrSParent");
		BBGJPEIHAMM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_AttrLParent");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		OOIPMKOBOMB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpContent");
		KBEPECPNDLG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnInstall");
		AKBAHJAGKDM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpBtnRemove");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		FMKCHAANHAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnBattlefield");
		AHLAACCPENA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_CoreChip");
		OMCODGLDEAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint_CoreChip");
	}

	public void LGLLJFINONE(uint EFKLPICPEEE)
	{
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: false);
		MCIEBGCODHC.DHMEAPMJOKA = 0f;
		MCIEBGCODHC.NGHOELNANMG = false;
		JAINEELFHOE.LEFPLIPJNJL lEFPLIPJNJL = new JAINEELFHOE.LEFPLIPJNJL();
		if (PPDKKLPAAIC)
		{
			lEFPLIPJNJL.PHKHLAHNGKB = KNAJHLIHOKB;
		}
		else
		{
			lEFPLIPJNJL.JONOLPJOCKG = MCIEBGCODHC.MGCHHDLJIAF;
		}
		lEFPLIPJNJL.KFFADGEBFCD = EFKLPICPEEE;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportChipDetailsPanel, lEFPLIPJNJL, 0u, MCIEBGCODHC.HFAKLOGEFPC);
	}

	private void LHMLJGFBNEI(GameObject PJIBLJBPEAO)
	{
		bool flag = false;
		for (uint num = 1u; num <= 6; num++)
		{
			foreach (uint item in KNAJHLIHOKB.EOGCOOPNJFA[num].MBGFAMDIEBJ)
			{
				if (item != 0)
				{
					flag = true;
				}
			}
		}
		foreach (uint item2 in KNAJHLIHOKB.FIIBMIKDFLK)
		{
			if (item2 != 0)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(823040));
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(821030), null, (object GLMFLEDLPEK) =>
		{
			List<uint> values = new List<uint> { 0u, 0u, 0u, 0u, 0u, 0u, 0u };
			RepeatedField<uint> repeatedField = new RepeatedField<uint> { 0u, 0u, 0u };
			if (PPDKKLPAAIC)
			{
				foreach (KeyValuePair<uint, BJKMPACKABD> item3 in KNAJHLIHOKB.EOGCOOPNJFA)
				{
					item3.Value.MBGFAMDIEBJ.Clear();
					item3.Value.MBGFAMDIEBJ.AddRange(values);
				}
				KNAJHLIHOKB.FIIBMIKDFLK.Clear();
				KNAJHLIHOKB.FIIBMIKDFLK.AddRange(repeatedField);
				KDAKOHMOOAC(LDOKOOMOGGG: true);
			}
			else
			{
				ALFOOBAFOFO aLFOOBAFOFO = KNAJHLIHOKB.Clone();
				foreach (KeyValuePair<uint, BJKMPACKABD> item4 in aLFOOBAFOFO.EOGCOOPNJFA)
				{
					item4.Value.MBGFAMDIEBJ.Clear();
					item4.Value.MBGFAMDIEBJ.AddRange(values);
				}
				Singleton<CHBCOICEBKF>.Instance.EDJIKOADBEB(PJNMDOBGOEN, aLFOOBAFOFO, new List<uint> { 1u, 2u, 3u, 4u, 5u, 6u });
				Singleton<CHBCOICEBKF>.Instance.GCHAJHPCEHO((uint)PJNMDOBGOEN, repeatedField);
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823060));
			}
		}, null, MCIEBGCODHC.HFAKLOGEFPC);
	}

	[CompilerGenerated]
	private void HIJHJFBEOAL(object GLMFLEDLPEK)
	{
		List<uint> values = new List<uint> { 0u, 0u, 0u, 0u, 0u, 0u, 0u };
		RepeatedField<uint> repeatedField = new RepeatedField<uint> { 0u, 0u, 0u };
		if (PPDKKLPAAIC)
		{
			foreach (KeyValuePair<uint, BJKMPACKABD> item in KNAJHLIHOKB.EOGCOOPNJFA)
			{
				item.Value.MBGFAMDIEBJ.Clear();
				item.Value.MBGFAMDIEBJ.AddRange(values);
			}
			KNAJHLIHOKB.FIIBMIKDFLK.Clear();
			KNAJHLIHOKB.FIIBMIKDFLK.AddRange(repeatedField);
			KDAKOHMOOAC(LDOKOOMOGGG: true);
			return;
		}
		ALFOOBAFOFO aLFOOBAFOFO = KNAJHLIHOKB.Clone();
		foreach (KeyValuePair<uint, BJKMPACKABD> item2 in aLFOOBAFOFO.EOGCOOPNJFA)
		{
			item2.Value.MBGFAMDIEBJ.Clear();
			item2.Value.MBGFAMDIEBJ.AddRange(values);
		}
		Singleton<CHBCOICEBKF>.Instance.EDJIKOADBEB(PJNMDOBGOEN, aLFOOBAFOFO, new List<uint> { 1u, 2u, 3u, 4u, 5u, 6u });
		Singleton<CHBCOICEBKF>.Instance.GCHAJHPCEHO((uint)PJNMDOBGOEN, repeatedField);
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823060));
	}

	public override void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject BPHHALPPCME)
	{
		KNLOEPNJDIK.SetBool("AttributeInfo", !KNLOEPNJDIK.GetBool("AttributeInfo"));
	}

	private void DPNLMHHGFCC(GameObject PJIBLJBPEAO)
	{
		ALFOOBAFOFO aLFOOBAFOFO = KNAJHLIHOKB;
		if (!PPDKKLPAAIC)
		{
			aLFOOBAFOFO = KNAJHLIHOKB.Clone();
		}
		bool flag = false;
		uint num = Singleton<CHBCOICEBKF>.Instance.KLLHPLHJGPG();
		HashSet<uint> hashSet = new HashSet<uint>();
		List<int> list = aLFOOBAFOFO.PPFBOPIACKP();
		for (int i = 0; i < 6; i++)
		{
			uint num2 = (uint)list.get_Item(i);
			RepeatedField<uint> repeatedField = aLFOOBAFOFO.EOGCOOPNJFA[num2].MBGFAMDIEBJ;
			for (int j = 0; j < repeatedField.Count; j++)
			{
				repeatedField[j] = 0u;
			}
			for (int k = 1; k <= 7; k++)
			{
				IHLEIOAGHII iHLEIOAGHII = BLGIFLGBOHI.ENJBMFEMLAJ(num2, (uint)k);
				if (iHLEIOAGHII == null || iHLEIOAGHII.DOOMPPCCIDO > Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK || num < iHLEIOAGHII.HJIEKEMOAPE)
				{
					break;
				}
				foreach (CCACJCMPLPE item in Singleton<CDKEAIBCBLG>.Instance.LLALBKHGJFJ(num2, iHLEIOAGHII.HOGLEHGEDLB, list))
				{
					if (!hashSet.Contains(item.BJHIGAPDGBP))
					{
						hashSet.Add(item.BJHIGAPDGBP);
						repeatedField[k - 1] = item.BJHIGAPDGBP;
						num -= iHLEIOAGHII.HJIEKEMOAPE;
						flag = true;
						break;
					}
				}
				if (repeatedField[k - 1] == 0)
				{
					break;
				}
			}
		}
		if (flag && !PPDKKLPAAIC)
		{
			Singleton<CHBCOICEBKF>.Instance.EDJIKOADBEB(PJNMDOBGOEN, aLFOOBAFOFO, new List<uint> { 1u, 2u, 3u, 4u, 5u, 6u });
		}
		hashSet.Clear();
		List<GFPDJEOLCMC> list2 = Singleton<CDKEAIBCBLG>.Instance.PJLKEKFBLOK();
		list2.Sort((GFPDJEOLCMC a, GFPDJEOLCMC b) => (int)((b.INPCDELNIBI().LLHOLOLDGHL != a.INPCDELNIBI().LLHOLOLDGHL) ? (b.INPCDELNIBI().LLHOLOLDGHL - a.INPCDELNIBI().LLHOLOLDGHL) : (b.ABNCCEFKMDP - a.ABNCCEFKMDP)));
		aLFOOBAFOFO.FIIBMIKDFLK.Clear();
		for (uint num3 = 1u; num3 <= 3; num3++)
		{
			aLFOOBAFOFO.FIIBMIKDFLK.Add(0u);
		}
		for (uint num4 = 1u; num4 <= 3; num4++)
		{
			if (LKPKEOCIFAI.BBMLAIOMPGN.GetDataById(num4).DOOMPPCCIDO > Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK || aLFOOBAFOFO.FIIBMIKDFLK[(int)(num4 - 1)] != 0)
			{
				continue;
			}
			foreach (GFPDJEOLCMC item2 in list2)
			{
				if (!hashSet.Contains(item2.INPCDELNIBI().NLNIODAMACF))
				{
					hashSet.Add(item2.INPCDELNIBI().NLNIODAMACF);
					aLFOOBAFOFO.FIIBMIKDFLK[(int)(num4 - 1)] = item2.BJHIGAPDGBP;
					break;
				}
			}
		}
		if (!PPDKKLPAAIC)
		{
			Singleton<CHBCOICEBKF>.Instance.GCHAJHPCEHO((uint)PJNMDOBGOEN, aLFOOBAFOFO.FIIBMIKDFLK);
		}
		if (PPDKKLPAAIC)
		{
			KDAKOHMOOAC(LDOKOOMOGGG: true);
		}
		bool flag2 = false;
		for (uint num5 = 1u; num5 <= 6; num5++)
		{
			foreach (uint item3 in aLFOOBAFOFO.EOGCOOPNJFA[num5].MBGFAMDIEBJ)
			{
				if (item3 != 0)
				{
					flag2 = true;
				}
			}
		}
		foreach (uint item4 in aLFOOBAFOFO.FIIBMIKDFLK)
		{
			if (item4 != 0)
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823038));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(823039));
		}
	}

	public override void NKOFBAOLNLH(bool AMPAPIMMJND = true)
	{
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		if (AMPAPIMMJND)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("FadeOut");
		}
	}

	public override void CPJBEGADIPP()
	{
		KDAKOHMOOAC();
	}

	private void MPKDHDGPHMF(GameObject PJIBLJBPEAO)
	{
		MCIEBGCODHC.NGHOELNANMG = false;
		MCIEBGCODHC.DHMEAPMJOKA = 0f;
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: false);
		PLMLENLHCCD.PKFOFNKKNMC pKFOFNKKNMC = new PLMLENLHCCD.PKFOFNKKNMC();
		if (PPDKKLPAAIC)
		{
			pKFOFNKKNMC.PHKHLAHNGKB = KNAJHLIHOKB;
		}
		else
		{
			pKFOFNKKNMC.JONOLPJOCKG = MCIEBGCODHC.MGCHHDLJIAF;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportChipPartsReplacePanel, pKFOFNKKNMC, 0u, MCIEBGCODHC.HFAKLOGEFPC);
	}

	private void KDAKOHMOOAC(bool LDOKOOMOGGG = false)
	{
		foreach (TweenerCore<float, float, FloatOptions> item2 in EJEACMMFOAA)
		{
			item2.Kill();
		}
		EJEACMMFOAA.Clear();
		uint num = CHBCOICEBKF.LFKFHLPDIHK(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
		uint num2 = KNAJHLIHOKB.AHJJPLPHEJN();
		List<uint> list = CHBCOICEBKF.JOHNBBIBBNC(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
		List<uint> list2 = KNAJHLIHOKB.FHONKOFAJOB();
		List<uint> list3 = KNAJHLIHOKB.CMKPHOGAMBI();
		MDPHBEDHNFI.text = KNAJHLIHOKB.NFOHNMBCPAM();
		PGNJGOFEKHH.text = num2.ToString();
		CACFOENHGOB.text = "/" + num;
		OMCODGLDEAF.KJKHOEOBEPE(KNAJHLIHOKB.KJAKFMDAHOP(PPDKKLPAAIC));
		JIOGBBNINNP.FillAmount = (float)num2 / (float)num;
		for (int i = 1; i <= 6; i++)
		{
			HODJCLKMNAL CS_0024_003C_003E8__locals5 = new HODJCLKMNAL();
			CS_0024_003C_003E8__locals5.meshAnimator = GKINHFJFEHH.Find($"GrpMode{i}").GetComponent<Animator>();
			if (LDOKOOMOGGG)
			{
				TweenerCore<float, float, FloatOptions> item = DOTween.To(() => CS_0024_003C_003E8__locals5.meshAnimator.GetFloat("Blend"), (float value) =>
				{
					CS_0024_003C_003E8__locals5.meshAnimator.SetFloat("Blend", value);
				}, (float)list3.get_Item(i - 1) / (float)num, 0.5f).SetAutoKill();
				EJEACMMFOAA.Add(item);
			}
			else
			{
				CS_0024_003C_003E8__locals5.meshAnimator.SetFloat("Blend", (float)list3.get_Item(i - 1) / (float)num);
			}
			UIContainer component = CS_0024_003C_003E8__locals5.meshAnimator.transform.Find("GrpBtnName/Content").GetComponent<UIContainer>();
			component.BAELAHFIHKD().transform.Find("Root/GrpInfo/GrpNum/Text_Num").GetComponent<Text>().text = list3.get_Item(i - 1).ToString();
			LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(i);
			component.BAELAHFIHKD().transform.Find("Root/GrpName/Text_Name").GetComponent<Text>().text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(821032), dataById.LOFOELMBDBM.EFBNCCHMFCE);
			component.BAELAHFIHKD().transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(KNAJHLIHOKB.OCHOENHGGDA((uint)i));
			uint aPHANDKEJDG = list2.get_Item(i - 1);
			uint iDPNPHKPLCG = list.get_Item(i - 1);
			AKNHAEAPKHG.get_Item(i - 1).HEFNMPNECFI((int)aPHANDKEJDG);
			AMONFMCPLNL.get_Item(i - 1).HEFNMPNECFI((int)aPHANDKEJDG, (int)iDPNPHKPLCG);
		}
		bool flag = false;
		for (int num3 = 1; num3 <= 3; num3++)
		{
			LBBPBINIDIA.get_Item(num3 - 1).PKBKGFGNFBL(num3, KNAJHLIHOKB.FIIBMIKDFLK[num3 - 1]);
			if (KNAJHLIHOKB.FIIBMIKDFLK[num3 - 1] != 0)
			{
				flag = true;
			}
		}
		AKBAHJAGKDM.KJKHOEOBEPE((num2 != 0) | flag);
	}

	public override void MHEEICBDOEE()
	{
		foreach (TweenerCore<float, float, FloatOptions> item in EJEACMMFOAA)
		{
			item.Kill();
		}
		EJEACMMFOAA.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(29103u, BFHCPLDPELO);
	}

	private void BFHCPLDPELO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KDAKOHMOOAC(LDOKOOMOGGG: true);
	}
}
