using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using MiniGames.Chess;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AEIIOPLHILH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform MAPOBBLEBFN;

	private RectTransform EIGALLJLMNE;

	private GFButton ACCNJHNKCFK;

	private GFButton GDAFPBPJKPG;

	private TextMeshProUGUI AMICIGBBNKH;

	private GFButton AAJAFJDDINK;

	private GFButton OGDNOHMBELD;

	private GFButton IDCMHIMPOLB;

	private GFButton FMCKGJGMOPP;

	private GFButton CNPOGBFPIIK;

	private GFButton KFNHJNCLOJP;

	private GFButton NPIOMGKFNMI;

	private GFButton KJJGDLJCKKO;

	private GFButton OHIPPJCELPN;

	private GFButton PNLCLBFKDDG;

	private GFButton CAGIMCKKBID;

	private GFButton JHBCKDDMJIM;

	private Image IEKBHFMMBFB;

	private Image DOHCIEECNFK;

	private Image FFLCAKDFOJF;

	private Image IAFJMOAGAEM;

	private Image ADMCBHHGPPK;

	private GFButton MNFDPLLGAJJ;

	private InputField HMBBFGPLCBP;

	private GFButton DJEDGJJGMBN;

	private GFButton ACIICMGLOCG;

	private RectTransform JAIKDFLFAJG;

	private GFButton JJMAFFFGNIP;

	private GFButton FNBAFPJKPIA;

	private GFButton HODLMHLKGDL;

	private GFButton HJKAHENAEKJ;

	private LuaBindingNew NAGNIPIJIDH;

	private GFButton LKNLAFLBHOO;

	private GFButton JBLBLKPIPKN;

	private Transform LGINHJMEGCF;

	private Transform EBLMFOAPACE;

	private InputField HCHKDPJGMMP;

	private InputField HJNDPKEKFKH;

	private GFButton NLKICKNDJLJ;

	private InputField CMIABFKMDAL;

	private InputField ILOABHDPBPO;

	private GFButton KBJJDOBHJKM;

	private InputField BJAPAPEMLMP;

	private InputField PDMNEMAOFJM;

	private InputField MIIJCAJCEAA;

	private InputField LGMLHFMOJCB;

	private GFButton GJLHMFFCMJA;

	private GFButton CHIPPMEIHIP;

	private InputField OEBPJJONCFH;

	private InputField JEDAOBCOKNE;

	private InputField HFLEKNLFEHM;

	public void OOOGJHPLPPP()
	{
		PNIIHAJJGGE();
		GCFFHNAEKEF();
		ACJHJIHJDPM();
		JAIKDFLFAJG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void FOANNKHHCPC()
	{
		ChessDebug.DBGPrintAttr = !ChessDebug.DBGPrintAttr;
		IEKBHFMMBFB.KJKHOEOBEPE(ChessDebug.DBGPrintAttr);
	}

	[CompilerGenerated]
	private void PBHOOHPLCGE()
	{
		foreach (PMOKMIMLEBF item in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
		{
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Attack, 9999f);
		}
		HOKAHMNHOCF(DJEDGJJGMBN);
	}

	[CompilerGenerated]
	private void OMNBOONFIPJ()
	{
		StringBuilder stringBuilder = new StringBuilder(4096);
		stringBuilder.AppendLine("正在输出统计数据...");
		Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> eGGNKFOJFPF = Singleton<CCIBFPNNJGO>.Instance.EGGNKFOJFPF;
		stringBuilder.AppendLine($"|--局内统计数据 Count:[{eGGNKFOJFPF.Count}]");
		foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item in eGGNKFOJFPF)
		{
			stringBuilder.AppendLine($"|--|--GunId=[{item.Key}]");
			foreach (KeyValuePair<IDAHHPMGNIM, float> item2 in item.Value)
			{
				stringBuilder.AppendLine($"|--|--|--[{item2.Key}] : {item2.Value}");
			}
		}
		Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> jMKBIEBMPPI = Singleton<CCIBFPNNJGO>.Instance.JMKBIEBMPPI;
		Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> dictionary = DLPLGNHPJKE.EGCLFLMDNHH();
		stringBuilder.AppendLine($"|--累计统计数据 Count:[{eGGNKFOJFPF.Count}] （括号内数值为加上局内数据的和）");
		foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item3 in dictionary)
		{
			stringBuilder.AppendLine($"|--|--GunId=[{item3.Key}]");
			foreach (KeyValuePair<IDAHHPMGNIM, float> item4 in item3.Value)
			{
				stringBuilder.AppendLine($"|--|--|--[{item4.Key}] : {jMKBIEBMPPI.get_Item(item3.Key)?.get_Item(item4.Key) ?? 0f} ({item4.Value})");
			}
		}
		AMICIGBBNKH.text = stringBuilder.ToString();
	}

	private void HOKAHMNHOCF(GFButton IGFOELMFLOP)
	{
		Text componentInChildren = IGFOELMFLOP.GetComponentInChildren<Text>();
		if (null != componentInChildren)
		{
			PDOCNHDPILG.DLPJCGHFIBL(componentInChildren.text);
		}
	}

	[CompilerGenerated]
	private void FLPIMIPMJLB()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 2;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0x24*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MAPOBBLEBFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_AiSwitch_State");
		EIGALLJLMNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_Result_State");
		ACCNJHNKCFK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BattleFieldDetail");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		AMICIGBBNKH = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mBattleTxt");
		AAJAFJDDINK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Victory");
		OGDNOHMBELD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_HighDmg");
		IDCMHIMPOLB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SuperMe");
		FMCKGJGMOPP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SuperEnemy");
		CNPOGBFPIIK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClearHostile");
		KFNHJNCLOJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PrintCurStage");
		NPIOMGKFNMI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PrintStatistic");
		KJJGDLJCKKO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SwitchAttrPrint");
		OHIPPJCELPN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SwitchBuffPrint");
		PNLCLBFKDDG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SwitchResultPrint");
		CAGIMCKKBID = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SwitchBullet");
		JHBCKDDMJIM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SwitchCalculate");
		IEKBHFMMBFB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SwitchAttrPrint");
		DOHCIEECNFK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SwitchBuffPrint");
		FFLCAKDFOJF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SwitchResultPrint");
		IAFJMOAGAEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SwitchBullet");
		ADMCBHHGPPK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SwitchCalculate");
		MNFDPLLGAJJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_EnterStage");
		HMBBFGPLCBP = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_InputField");
		DJEDGJJGMBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_EnemyHighDmg");
		ACIICMGLOCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SkillPanel");
		JAIKDFLFAJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkillPanel");
		JJMAFFFGNIP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hide");
		FNBAFPJKPIA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LockHPMe");
		HODLMHLKGDL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LockHPEnemy");
		HJKAHENAEKJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SkipEnter");
	}

	public AEIIOPLHILH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	[CompilerGenerated]
	private void OFMOICLPEJJ()
	{
		if (uint.TryParse(HMBBFGPLCBP.text, out var result))
		{
			Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(result);
			Singleton<CCIBFPNNJGO>.Instance.HKDNOKPPHLM();
			HOKAHMNHOCF(MNFDPLLGAJJ);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("关卡Id解析失败:[" + HMBBFGPLCBP.text + "]");
		}
	}

	[CompilerGenerated]
	private void CBCMCIFIJKK()
	{
		ChessDebug.DBGPrintCalculate = !ChessDebug.DBGPrintCalculate;
		ADMCBHHGPPK.KJKHOEOBEPE(ChessDebug.DBGPrintCalculate);
	}

	public void PNIIHAJJGGE()
	{
		NAGNIPIJIDH = JAIKDFLFAJG.GetComponent<LuaBindingNew>();
		LKNLAFLBHOO = NAGNIPIJIDH.GMBACJEEACH<GFButton>("mBtn_CheckMark");
		JBLBLKPIPKN = NAGNIPIJIDH.GMBACJEEACH<GFButton>("mBtn_CheckMark_1");
		LGINHJMEGCF = NAGNIPIJIDH.GMBACJEEACH<Transform>("mTrans_Check");
		EBLMFOAPACE = NAGNIPIJIDH.GMBACJEEACH<Transform>("mTrans_Check_1");
		HCHKDPJGMMP = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField");
		HJNDPKEKFKH = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_1");
		NLKICKNDJLJ = NAGNIPIJIDH.GMBACJEEACH<GFButton>("mBtn_DeploySkill");
		CMIABFKMDAL = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_2");
		ILOABHDPBPO = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_3");
		KBJJDOBHJKM = NAGNIPIJIDH.GMBACJEEACH<GFButton>("mBtn_SetSkillType");
		BJAPAPEMLMP = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_4");
		PDMNEMAOFJM = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_5");
		MIIJCAJCEAA = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_6");
		LGMLHFMOJCB = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_7");
		GJLHMFFCMJA = NAGNIPIJIDH.GMBACJEEACH<GFButton>("mBtn_SetFunction");
		CHIPPMEIHIP = NAGNIPIJIDH.GMBACJEEACH<GFButton>("mBtn_InitGun");
		OEBPJJONCFH = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_8");
		JEDAOBCOKNE = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_9");
		HFLEKNLFEHM = NAGNIPIJIDH.GMBACJEEACH<InputField>("mInputField_InputField_10");
	}

	[CompilerGenerated]
	private void BIHPHGDDAOP()
	{
		Singleton<CCIBFPNNJGO>.Instance.OHALDBJOACA = !Singleton<CCIBFPNNJGO>.Instance.OHALDBJOACA;
		ACJHJIHJDPM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		OOOGJHPLPPP();
	}

	[CompilerGenerated]
	private void GJKEKEIAHNP()
	{
		foreach (PMOKMIMLEBF item in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
		{
			int num = (int)(item.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.Immune) ?? 0f);
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Immune, 1 - num);
		}
		HOKAHMNHOCF(FMCKGJGMOPP);
	}

	public void GCFFHNAEKEF()
	{
		HHKCINACDAG(LKNLAFLBHOO, () =>
		{
			Singleton<CCIBFPNNJGO>.Instance.OHALDBJOACA = !Singleton<CCIBFPNNJGO>.Instance.OHALDBJOACA;
			ACJHJIHJDPM();
		});
		HHKCINACDAG(JBLBLKPIPKN, () =>
		{
			Singleton<CCIBFPNNJGO>.Instance.BJKAKCCOLCG = !Singleton<CCIBFPNNJGO>.Instance.BJKAKCCOLCG;
			ACJHJIHJDPM();
		});
		HHKCINACDAG(NLKICKNDJLJ, () =>
		{
			int num = HCHKDPJGMMP.text.BGEHJPHGIKO();
			int num2 = num / 10;
			List<uint> list = new List<uint> { 2997u, 2998u, 2999u };
			if (LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num2, ignoreEmpty: true) == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL($"没有找到技能对应人形, skillId=[{num}], heroId=[{num2}]");
			}
			foreach (EGAEFMHBKFJ item6 in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
			{
				if (item6.IMMJDDPMPDO == num2 || list.Contains(item6.IMMJDDPMPDO))
				{
					item6.HOJOIHKJBIN(num);
					break;
				}
			}
			int num3 = HJNDPKEKFKH.text.BGEHJPHGIKO();
			int num4 = num3 / 10;
			if (LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num3, ignoreEmpty: true) == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL($"没有找到技能对应敌方, eSkillid=[{num3}], enemyId=[{num4}]");
			}
			foreach (PMOKMIMLEBF item7 in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
			{
				if (item7.IMMJDDPMPDO == num4 || list.Contains(item7.IMMJDDPMPDO))
				{
					item7.HOJOIHKJBIN(num3);
				}
			}
			PDOCNHDPILG.DLPJCGHFIBL($"释放技能 id={num}");
		});
		HHKCINACDAG(KBJJDOBHJKM, () =>
		{
			int num = CMIABFKMDAL.text.BGEHJPHGIKO();
			int num2 = ILOABHDPBPO.text.BGEHJPHGIKO();
			if (LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num, ignoreEmpty: true) == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL($"没有找到技能对应英雄数据 heroId=[{num}]");
			}
			else
			{
				foreach (EGAEFMHBKFJ item8 in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
				{
					if (num2 != 1 && num2 != 2)
					{
						PDOCNHDPILG.DLPJCGHFIBL($"错误的技能数值, 只能为1或2 => [{num2}]");
						return;
					}
					if (item8.IMMJDDPMPDO == num)
					{
						item8.HFDJAMHIMAA<KOHBNEOHIPJ>().EFBMDPLJHIO((num2 == 1) ? EEDMAIKFGPE.Skill_1 : EEDMAIKFGPE.Skill_2);
						break;
					}
				}
				PDOCNHDPILG.DLPJCGHFIBL("设置完毕");
			}
		});
		HHKCINACDAG(GJLHMFFCMJA, () =>
		{
			uint num = CMIABFKMDAL.text.KBPCOLMMOPB();
			int num2 = ILOABHDPBPO.text.BGEHJPHGIKO();
			PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL($"没有找到技能对应英雄数据 heroId=[{num}]");
			}
			else
			{
				Singleton<IKLGPGLPCHM>.Instance.BFGKEJIHOAG();
				Singleton<IKLGPGLPCHM>.Instance.DAHCOEKPIMK();
				Singleton<IKLGPGLPCHM>.Instance.CIPNFIHOFFE.TryGetValue(num, out var value);
				value = new AOLFEMLJIDE
				{
					GJJKJBNCPDK = dataById.IHCHOJFOAAJ,
					OBPANELPFPI = ((num2 == 1) ? dataById.JBEBPCALEDD : dataById.GAINDJMAPCO)
				};
				JACLJJCBFKK item = new JACLJJCBFKK(dataById.EABIIIPHOIB, 1u, AENJCKGJCKF.SkillAttack, NHJFIJAMMCJ: true);
				value.EIFBEBIFELO.Add(item);
				JACLJJCBFKK item2 = new JACLJJCBFKK(dataById.JBEBPCALEDD, 1u, AENJCKGJCKF.SkillA, NHJFIJAMMCJ: true);
				value.EIFBEBIFELO.Add(item2);
				JACLJJCBFKK item3 = new JACLJJCBFKK(dataById.GAINDJMAPCO, 1u, AENJCKGJCKF.SkillB, NHJFIJAMMCJ: true);
				value.EIFBEBIFELO.Add(item3);
				foreach (uint item9 in dataById.KNBHFLHNPHF)
				{
					JACLJJCBFKK item4 = new JACLJJCBFKK(item9, 1u, AENJCKGJCKF.PassiveSkill, NHJFIJAMMCJ: true);
					value.EIFBEBIFELO.Add(item4);
				}
				LJBNAAILHEL dataById2 = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(value.OBPANELPFPI);
				for (int i = 0; i < dataById2.DHCGOHLGEHM.Length; i++)
				{
					NBGFAFICHPM item5 = new NBGFAFICHPM(dataById2.DHCGOHLGEHM[i], 0u, (PBLLDDPJBOL)i);
					value.NPADOJPIPLM.Add(item5);
				}
				Singleton<IKLGPGLPCHM>.Instance.FFGDANFFDON.set_Item(value.GJJKJBNCPDK, value);
				Singleton<IKLGPGLPCHM>.Instance.CIPNFIHOFFE.set_Item(value.GJJKJBNCPDK, value);
				foreach (NBGFAFICHPM item10 in value.NPADOJPIPLM)
				{
					switch (item10.GLPNFCLJLKI)
					{
					case PBLLDDPJBOL.FunctionA:
						item10.CLAODKOENFB = BJAPAPEMLMP.text.KBPCOLMMOPB();
						break;
					case PBLLDDPJBOL.FunctionB:
						item10.CLAODKOENFB = PDMNEMAOFJM.text.KBPCOLMMOPB();
						break;
					case PBLLDDPJBOL.ExclusiveFunction:
						item10.CLAODKOENFB = MIIJCAJCEAA.text.KBPCOLMMOPB();
						break;
					case PBLLDDPJBOL.AttributeFunction:
						item10.CLAODKOENFB = LGMLHFMOJCB.text.KBPCOLMMOPB();
						break;
					}
				}
				PDOCNHDPILG.DLPJCGHFIBL("设置完毕");
				Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnFunctionLevelUp, null, null);
			}
		});
		HHKCINACDAG(CHIPPMEIHIP, () =>
		{
			Singleton<IKLGPGLPCHM>.Instance.AENOJAACKOK();
			uint gLMHFKJLMDP = OEBPJJONCFH.text.KBPCOLMMOPB();
			uint gLMHFKJLMDP2 = JEDAOBCOKNE.text.KBPCOLMMOPB();
			uint gLMHFKJLMDP3 = HFLEKNLFEHM.text.KBPCOLMMOPB();
			ACECJPNHGJJ(gLMHFKJLMDP);
			ACECJPNHGJJ(gLMHFKJLMDP2);
			ACECJPNHGJJ(gLMHFKJLMDP3);
			uint num = Singleton<CCIBFPNNJGO>.Instance.PLIAKPIMEOB?.BJHIGAPDGBP ?? 0;
			if (num == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL("current stageId == 0! Failed.");
			}
			else
			{
				Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(num);
				Singleton<CCIBFPNNJGO>.Instance.HKDNOKPPHLM();
				PDOCNHDPILG.DBMKKEFBMDF("设置完毕");
			}
		});
	}

	[CompilerGenerated]
	private void LDGJNJANCAO()
	{
		foreach (PMOKMIMLEBF item in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
		{
			int num = (int)(item.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.LockHp) ?? 0f);
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.LockHp, 1 - num);
		}
		HOKAHMNHOCF(HODLMHLKGDL);
	}

	[CompilerGenerated]
	private void KJNBHOLACDI()
	{
		int num = HCHKDPJGMMP.text.BGEHJPHGIKO();
		int num2 = num / 10;
		List<uint> list = new List<uint> { 2997u, 2998u, 2999u };
		if (LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num2, ignoreEmpty: true) == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL($"没有找到技能对应人形, skillId=[{num}], heroId=[{num2}]");
		}
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			if (item.IMMJDDPMPDO == num2 || list.Contains(item.IMMJDDPMPDO))
			{
				item.HOJOIHKJBIN(num);
				break;
			}
		}
		int num3 = HJNDPKEKFKH.text.BGEHJPHGIKO();
		int num4 = num3 / 10;
		if (LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num3, ignoreEmpty: true) == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL($"没有找到技能对应敌方, eSkillid=[{num3}], enemyId=[{num4}]");
		}
		foreach (PMOKMIMLEBF item2 in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
		{
			if (item2.IMMJDDPMPDO == num4 || list.Contains(item2.IMMJDDPMPDO))
			{
				item2.HOJOIHKJBIN(num3);
			}
		}
		PDOCNHDPILG.DLPJCGHFIBL($"释放技能 id={num}");
	}

	[CompilerGenerated]
	private void CPFJJHMPFFH()
	{
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			int num = (int)(item.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.Immune) ?? 0f);
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Immune, 1 - num);
		}
		HOKAHMNHOCF(IDCMHIMPOLB);
	}

	[CompilerGenerated]
	private void HNGJDDAFMOA()
	{
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Attack, 9999f);
		}
		HOKAHMNHOCF(OGDNOHMBELD);
	}

	[CompilerGenerated]
	private void CKMOMMFJDIA()
	{
		Singleton<CCIBFPNNJGO>.Instance.GGMJLNAIFOE = PCEKHDLEJFP.Finish;
		Singleton<CCIBFPNNJGO>.Instance.DNOIKBMDEFH(FBHGKEFNKJO.OnPauseGame, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnStageFinished, null, GEHGNHLMKCG.Success);
		HOKAHMNHOCF(AAJAFJDDINK);
	}

	[CompilerGenerated]
	private void NBNMGBFHOAB()
	{
		Singleton<IKLGPGLPCHM>.Instance.AENOJAACKOK();
		uint gLMHFKJLMDP = OEBPJJONCFH.text.KBPCOLMMOPB();
		uint gLMHFKJLMDP2 = JEDAOBCOKNE.text.KBPCOLMMOPB();
		uint gLMHFKJLMDP3 = HFLEKNLFEHM.text.KBPCOLMMOPB();
		ACECJPNHGJJ(gLMHFKJLMDP);
		ACECJPNHGJJ(gLMHFKJLMDP2);
		ACECJPNHGJJ(gLMHFKJLMDP3);
		uint num = Singleton<CCIBFPNNJGO>.Instance.PLIAKPIMEOB?.BJHIGAPDGBP ?? 0;
		if (num == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL("current stageId == 0! Failed.");
			return;
		}
		Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(num);
		Singleton<CCIBFPNNJGO>.Instance.HKDNOKPPHLM();
		PDOCNHDPILG.DBMKKEFBMDF("设置完毕");
	}

	protected override void FALCDMCOLAO()
	{
		FMIICAKJFJE();
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void MOCJANFPEJF()
	{
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			int num = (int)(item.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.LockHp) ?? 0f);
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.LockHp, 1 - num);
		}
		HOKAHMNHOCF(FNBAFPJKPIA);
	}

	[CompilerGenerated]
	private void CJBNPICLIIE()
	{
		ChessDebug.DBGPrintResult = !ChessDebug.DBGPrintResult;
		FFLCAKDFOJF.KJKHOEOBEPE(ChessDebug.DBGPrintResult);
	}

	[CompilerGenerated]
	private void HHPPHMELOGP()
	{
		Singleton<CCIBFPNNJGO>.Instance.BJKAKCCOLCG = !Singleton<CCIBFPNNJGO>.Instance.BJKAKCCOLCG;
		ACJHJIHJDPM();
	}

	[CompilerGenerated]
	private void NPCGCAJGKCL()
	{
		ChessDebug.DBGPrintBuff = !ChessDebug.DBGPrintBuff;
		DOHCIEECNFK.KJKHOEOBEPE(ChessDebug.DBGPrintBuff);
	}

	[CompilerGenerated]
	private void HHNLKAOBBMK()
	{
		int num = CMIABFKMDAL.text.BGEHJPHGIKO();
		int num2 = ILOABHDPBPO.text.BGEHJPHGIKO();
		if (LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num, ignoreEmpty: true) == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL($"没有找到技能对应英雄数据 heroId=[{num}]");
			return;
		}
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			if (num2 != 1 && num2 != 2)
			{
				PDOCNHDPILG.DLPJCGHFIBL($"错误的技能数值, 只能为1或2 => [{num2}]");
				return;
			}
			if (item.IMMJDDPMPDO == num)
			{
				item.HFDJAMHIMAA<KOHBNEOHIPJ>().EFBMDPLJHIO((num2 == 1) ? EEDMAIKFGPE.Skill_1 : EEDMAIKFGPE.Skill_2);
				break;
			}
		}
		PDOCNHDPILG.DLPJCGHFIBL("设置完毕");
	}

	[CompilerGenerated]
	private void EJIPNNEJBEH()
	{
		uint num = CMIABFKMDAL.text.KBPCOLMMOPB();
		int num2 = ILOABHDPBPO.text.BGEHJPHGIKO();
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL($"没有找到技能对应英雄数据 heroId=[{num}]");
			return;
		}
		Singleton<IKLGPGLPCHM>.Instance.BFGKEJIHOAG();
		Singleton<IKLGPGLPCHM>.Instance.DAHCOEKPIMK();
		Singleton<IKLGPGLPCHM>.Instance.CIPNFIHOFFE.TryGetValue(num, out var value);
		value = new AOLFEMLJIDE
		{
			GJJKJBNCPDK = dataById.IHCHOJFOAAJ,
			OBPANELPFPI = ((num2 == 1) ? dataById.JBEBPCALEDD : dataById.GAINDJMAPCO)
		};
		JACLJJCBFKK item = new JACLJJCBFKK(dataById.EABIIIPHOIB, 1u, AENJCKGJCKF.SkillAttack, NHJFIJAMMCJ: true);
		value.EIFBEBIFELO.Add(item);
		JACLJJCBFKK item2 = new JACLJJCBFKK(dataById.JBEBPCALEDD, 1u, AENJCKGJCKF.SkillA, NHJFIJAMMCJ: true);
		value.EIFBEBIFELO.Add(item2);
		JACLJJCBFKK item3 = new JACLJJCBFKK(dataById.GAINDJMAPCO, 1u, AENJCKGJCKF.SkillB, NHJFIJAMMCJ: true);
		value.EIFBEBIFELO.Add(item3);
		foreach (uint item6 in dataById.KNBHFLHNPHF)
		{
			JACLJJCBFKK item4 = new JACLJJCBFKK(item6, 1u, AENJCKGJCKF.PassiveSkill, NHJFIJAMMCJ: true);
			value.EIFBEBIFELO.Add(item4);
		}
		LJBNAAILHEL dataById2 = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(value.OBPANELPFPI);
		for (int i = 0; i < dataById2.DHCGOHLGEHM.Length; i++)
		{
			NBGFAFICHPM item5 = new NBGFAFICHPM(dataById2.DHCGOHLGEHM[i], 0u, (PBLLDDPJBOL)i);
			value.NPADOJPIPLM.Add(item5);
		}
		Singleton<IKLGPGLPCHM>.Instance.FFGDANFFDON.set_Item(value.GJJKJBNCPDK, value);
		Singleton<IKLGPGLPCHM>.Instance.CIPNFIHOFFE.set_Item(value.GJJKJBNCPDK, value);
		foreach (NBGFAFICHPM item7 in value.NPADOJPIPLM)
		{
			switch (item7.GLPNFCLJLKI)
			{
			case PBLLDDPJBOL.FunctionA:
				item7.CLAODKOENFB = BJAPAPEMLMP.text.KBPCOLMMOPB();
				break;
			case PBLLDDPJBOL.FunctionB:
				item7.CLAODKOENFB = PDMNEMAOFJM.text.KBPCOLMMOPB();
				break;
			case PBLLDDPJBOL.ExclusiveFunction:
				item7.CLAODKOENFB = MIIJCAJCEAA.text.KBPCOLMMOPB();
				break;
			case PBLLDDPJBOL.AttributeFunction:
				item7.CLAODKOENFB = LGMLHFMOJCB.text.KBPCOLMMOPB();
				break;
			}
		}
		PDOCNHDPILG.DLPJCGHFIBL("设置完毕");
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnFunctionLevelUp, null, null);
	}

	[CompilerGenerated]
	internal static void ACECJPNHGJJ(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP != 0)
		{
			PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
			if (dataById == null)
			{
				LoggerHelper.Error($"没有在 Chess_Player 找到 id=[{GLMHFKJLMDP}] 的人形");
			}
			else
			{
				Singleton<IKLGPGLPCHM>.Instance.EKNCMNOAHPE(dataById);
			}
		}
	}

	public void ACJHJIHJDPM()
	{
		LGINHJMEGCF.KJKHOEOBEPE(!Singleton<CCIBFPNNJGO>.Instance.OHALDBJOACA);
		EBLMFOAPACE.KJKHOEOBEPE(!Singleton<CCIBFPNNJGO>.Instance.BJKAKCCOLCG);
	}

	[CompilerGenerated]
	private void IJKACAHLJGB()
	{
		JAIKDFLFAJG.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void HHKCINACDAG(GFButton ILBHDFODPJI, UnityAction IGPMOLLBNLE)
	{
		ILBHDFODPJI.onClick.RemoveAllListeners();
		ILBHDFODPJI.onClick.AddListener(IGPMOLLBNLE);
	}

	[CompilerGenerated]
	private void NGHFLBEHCFM()
	{
		AMICIGBBNKH.text = Singleton<CCIBFPNNJGO>.Instance.MDOFPOHLKAB();
	}

	private void DLOFEACKEEJ()
	{
		HHKCINACDAG(GDAFPBPJKPG, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 2;
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Unknown opcode: 0x24*/;
		});
		HHKCINACDAG(ACCNJHNKCFK, () =>
		{
			AMICIGBBNKH.text = Singleton<CCIBFPNNJGO>.Instance.MDOFPOHLKAB();
		});
		HHKCINACDAG(MNFDPLLGAJJ, () =>
		{
			if (uint.TryParse(HMBBFGPLCBP.text, out var result))
			{
				Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(result);
				Singleton<CCIBFPNNJGO>.Instance.HKDNOKPPHLM();
				HOKAHMNHOCF(MNFDPLLGAJJ);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL("关卡Id解析失败:[" + HMBBFGPLCBP.text + "]");
			}
		});
		HHKCINACDAG(IDCMHIMPOLB, () =>
		{
			foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
			{
				int num = (int)(item.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.Immune) ?? 0f);
				item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Immune, 1 - num);
			}
			HOKAHMNHOCF(IDCMHIMPOLB);
		});
		HHKCINACDAG(FMCKGJGMOPP, () =>
		{
			foreach (PMOKMIMLEBF item2 in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
			{
				int num = (int)(item2.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.Immune) ?? 0f);
				item2.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Immune, 1 - num);
			}
			HOKAHMNHOCF(FMCKGJGMOPP);
		});
		HHKCINACDAG(FNBAFPJKPIA, () =>
		{
			foreach (EGAEFMHBKFJ item3 in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
			{
				int num = (int)(item3.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.LockHp) ?? 0f);
				item3.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.LockHp, 1 - num);
			}
			HOKAHMNHOCF(FNBAFPJKPIA);
		});
		HHKCINACDAG(HODLMHLKGDL, () =>
		{
			foreach (PMOKMIMLEBF item4 in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
			{
				int num = (int)(item4.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.LockHp) ?? 0f);
				item4.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.LockHp, 1 - num);
			}
			HOKAHMNHOCF(HODLMHLKGDL);
		});
		HHKCINACDAG(AAJAFJDDINK, () =>
		{
			Singleton<CCIBFPNNJGO>.Instance.GGMJLNAIFOE = PCEKHDLEJFP.Finish;
			Singleton<CCIBFPNNJGO>.Instance.DNOIKBMDEFH(FBHGKEFNKJO.OnPauseGame, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnStageFinished, null, GEHGNHLMKCG.Success);
			HOKAHMNHOCF(AAJAFJDDINK);
		});
		HHKCINACDAG(OGDNOHMBELD, () =>
		{
			foreach (EGAEFMHBKFJ item5 in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
			{
				item5.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Attack, 9999f);
			}
			HOKAHMNHOCF(OGDNOHMBELD);
		});
		HHKCINACDAG(DJEDGJJGMBN, () =>
		{
			foreach (PMOKMIMLEBF item6 in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
			{
				item6.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Attack, 9999f);
			}
			HOKAHMNHOCF(DJEDGJJGMBN);
		});
		HHKCINACDAG(CNPOGBFPIIK, () =>
		{
			foreach (MIDCHPOCOAJ item7 in Singleton<LPPNLNMMMBN>.Instance.JJLKFNOKFDD)
			{
				if (item7 is PMOKMIMLEBF pMOKMIMLEBF)
				{
					pMOKMIMLEBF.HFDJAMHIMAA<CEPLGABIMLC>().IEPOHNAOPPK(-9999999f, out var _, out var _);
				}
			}
			HOKAHMNHOCF(CNPOGBFPIIK);
		});
		HHKCINACDAG(KFNHJNCLOJP, () =>
		{
			PDOCNHDPILG.DLPJCGHFIBL($"{Singleton<CCIBFPNNJGO>.Instance.PLIAKPIMEOB?.IHCHOJFOAAJ}");
		});
		HHKCINACDAG(NPIOMGKFNMI, () =>
		{
			StringBuilder stringBuilder = new StringBuilder(4096);
			stringBuilder.AppendLine("正在输出统计数据...");
			Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> eGGNKFOJFPF = Singleton<CCIBFPNNJGO>.Instance.EGGNKFOJFPF;
			stringBuilder.AppendLine($"|--局内统计数据 Count:[{eGGNKFOJFPF.Count}]");
			foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item8 in eGGNKFOJFPF)
			{
				stringBuilder.AppendLine($"|--|--GunId=[{item8.Key}]");
				foreach (KeyValuePair<IDAHHPMGNIM, float> item9 in item8.Value)
				{
					stringBuilder.AppendLine($"|--|--|--[{item9.Key}] : {item9.Value}");
				}
			}
			Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> jMKBIEBMPPI = Singleton<CCIBFPNNJGO>.Instance.JMKBIEBMPPI;
			Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> dictionary = DLPLGNHPJKE.EGCLFLMDNHH();
			stringBuilder.AppendLine($"|--累计统计数据 Count:[{eGGNKFOJFPF.Count}] （括号内数值为加上局内数据的和）");
			foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item10 in dictionary)
			{
				stringBuilder.AppendLine($"|--|--GunId=[{item10.Key}]");
				foreach (KeyValuePair<IDAHHPMGNIM, float> item11 in item10.Value)
				{
					stringBuilder.AppendLine($"|--|--|--[{item11.Key}] : {jMKBIEBMPPI.get_Item(item10.Key)?.get_Item(item11.Key) ?? 0f} ({item11.Value})");
				}
			}
			AMICIGBBNKH.text = stringBuilder.ToString();
		});
		HHKCINACDAG(ACIICMGLOCG, () =>
		{
			JAIKDFLFAJG.KJKHOEOBEPE(JLDANEKNAAH: true);
		});
		HHKCINACDAG(JJMAFFFGNIP, () =>
		{
			JAIKDFLFAJG.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
		HHKCINACDAG(KJJGDLJCKKO, () =>
		{
			ChessDebug.DBGPrintAttr = !ChessDebug.DBGPrintAttr;
			IEKBHFMMBFB.KJKHOEOBEPE(ChessDebug.DBGPrintAttr);
		});
		IEKBHFMMBFB.KJKHOEOBEPE(ChessDebug.DBGPrintAttr);
		HHKCINACDAG(OHIPPJCELPN, () =>
		{
			ChessDebug.DBGPrintBuff = !ChessDebug.DBGPrintBuff;
			DOHCIEECNFK.KJKHOEOBEPE(ChessDebug.DBGPrintBuff);
		});
		DOHCIEECNFK.KJKHOEOBEPE(ChessDebug.DBGPrintBuff);
		HHKCINACDAG(PNLCLBFKDDG, () =>
		{
			ChessDebug.DBGPrintResult = !ChessDebug.DBGPrintResult;
			FFLCAKDFOJF.KJKHOEOBEPE(ChessDebug.DBGPrintResult);
		});
		FFLCAKDFOJF.KJKHOEOBEPE(ChessDebug.DBGPrintResult);
		HHKCINACDAG(CAGIMCKKBID, () =>
		{
			ChessDebug.DBGPrintBullet = !ChessDebug.DBGPrintBullet;
			IAFJMOAGAEM.KJKHOEOBEPE(ChessDebug.DBGPrintBullet);
		});
		IAFJMOAGAEM.KJKHOEOBEPE(ChessDebug.DBGPrintBullet);
		HHKCINACDAG(JHBCKDDMJIM, () =>
		{
			ChessDebug.DBGPrintCalculate = !ChessDebug.DBGPrintCalculate;
			ADMCBHHGPPK.KJKHOEOBEPE(ChessDebug.DBGPrintCalculate);
		});
		ADMCBHHGPPK.KJKHOEOBEPE(ChessDebug.DBGPrintCalculate);
		HHKCINACDAG(HJKAHENAEKJ, () =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	public void FMIICAKJFJE()
	{
		AMICIGBBNKH.text = "Empty";
	}

	[CompilerGenerated]
	private void CJLADMHLJPE()
	{
		ChessDebug.DBGPrintBullet = !ChessDebug.DBGPrintBullet;
		IAFJMOAGAEM.KJKHOEOBEPE(ChessDebug.DBGPrintBullet);
	}

	[CompilerGenerated]
	private void GEIFMOAKNJG()
	{
		foreach (MIDCHPOCOAJ item in Singleton<LPPNLNMMMBN>.Instance.JJLKFNOKFDD)
		{
			if (item is PMOKMIMLEBF pMOKMIMLEBF)
			{
				pMOKMIMLEBF.HFDJAMHIMAA<CEPLGABIMLC>().IEPOHNAOPPK(-9999999f, out var _, out var _);
			}
		}
		HOKAHMNHOCF(CNPOGBFPIIK);
	}

	[CompilerGenerated]
	private void AMLHEEBEKPI()
	{
		JAIKDFLFAJG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void JNICGEALGHG()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}
}
