using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGCGBACLKOD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private string DNFAGNLOCCM;

	private string MFEKOJMODLJ;

	private string HBKPFMFGKNI;

	private string IDIEMJBPCGC;

	private string FGPINJFOICC;

	private string NNGPJFJGGLA;

	private string DMGFOHDJIDI;

	private string MINOIKKMGEN;

	private string HBNCBGMACDH;

	private bool NGEHDFGMLBJ;

	private uint LCHBIFICKIB = 901u;

	private const string GDGKCPHFIKL = "GMRichManAddBuff@{0}@{1}";

	private const string HENACKMLPFF = "GMRichManAddCard@{0}@{1}";

	private const string PBONPPEKMHN = "GMRichManAddDice@{0}@{1}@{2}";

	private const string EPNGCKBKDBH = "GMRichManAddScore@{0}@{1}@{2}";

	private const string HDFHMOJGHBI = "GMRichManSetScore@{0}@{1}@{2}";

	private const string CLMEJCIBKBE = "GMRichManRemoveBuff@{0}@{1}@{2}";

	private const string OBJAHPBJOHC = "GMRichManRemoveAllBuff@{0}";

	private const string OABKIMEMOEG = "GMRichManModifyBuilding@{0}@{1}@{2}";

	private const string EIKBLFKADFA = "GMRichManRemoveBuilding@{0}@{1}";

	private const string AAHFOPFGIMH = "GMRichManRemoveStageFeature@{0}";

	private const string MLNPEJKBFCF = "GMRichManLuckyOnOff@{0}@{1}";

	private const string CKHMKHKMJMF = "GMRichManRemoveAutoCard@{0}";

	private const string JKBBILCEJLL = "GMRichManAddRound@{0}@{1}";

	private const string CMAPGAFGJLD = "GMRichManSetAIRoll@{0}@{1}";

	private const string KDNMAELFANN = "GMRichManHideProb@{0}@{1}";

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private InputField OEMPKJLGCJA;

	private Button FLHFINMPOBD;

	private InputField GDCBKGONPJN;

	private Button MBILOLOLHOC;

	private InputField MJBMNJLIMCM;

	private Button NAFNHJDPKEK;

	private Button ILFJPCABJBA;

	private InputField BGFOPJBDLIB;

	private Button FKKMLBEGBMA;

	private InputField MEOFFGDAONL;

	private Button JIPEIILIEAH;

	private InputField KHGHLIKMBEP;

	private Button NNHJFIBNIMA;

	private InputField FGFHICHJEMB;

	private Button AFCDNMGNLEL;

	private InputField CFHJANHMIGO;

	private Button PPGOLJHHEBL;

	private Button KELGCOCEGCM;

	private Image FBFHCKKBBME;

	private Button CKDKKPLEKAI;

	private Button DILMOPKAKLE;

	private InputField MLNHBJNAAPA;

	private Button AEKNONEEHAP;

	private Button MNJHACMIAMK;

	private void GAGMKOCBIKJ(GameObject PJIBLJBPEAO)
	{
		string[] array = DNFAGNLOCCM.Split('@');
		int result;
		int result2;
		if (array.Length != 2)
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
		else if (int.TryParse(array[0], out result) && int.TryParse(array[1], out result2))
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
			{
				BJCJGFONDCH = $"GMRichManAddDice@{LCHBIFICKIB}@{result}@{result2}"
			}, COGIFCPCMAD));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
	}

	private void EDHMLAGGNLI()
	{
		OEMPKJLGCJA.onValueChanged.AddListener(LFGKLCJKCBH);
		GDCBKGONPJN.onValueChanged.AddListener(GPAHMIAHJPC);
		MJBMNJLIMCM.onValueChanged.AddListener(CIPFLPPCMDO);
		MJBMNJLIMCM.placeholder.GetComponent<Text>().text = KNEIEALBCIK.AKCLENMNPLF.ToString();
		FGFHICHJEMB.onValueChanged.AddListener(NNHPLHOILKG);
		CFHJANHMIGO.onValueChanged.AddListener(FONKEBAAODI);
		KHGHLIKMBEP.onValueChanged.AddListener(JPFDEINGNDL);
		MEOFFGDAONL.onValueChanged.AddListener(HHDDAAAPKJA);
		MLNHBJNAAPA.onValueChanged.AddListener(CMOALMLBBDK);
	}

	private void MDBKMMNJGGN(GameObject PJIBLJBPEAO)
	{
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = $"GMRichManRemoveStageFeature@{LCHBIFICKIB}"
		}, COGIFCPCMAD));
	}

	private void LFGKLCJKCBH(string IMBDBDFDNLH)
	{
		DNFAGNLOCCM = IMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LCHBIFICKIB = Singleton<HNODGCDADKL>.Instance.CALMBONCKAC;
		EDHMLAGGNLI();
		JOPOBCPDHCB();
	}

	private void FCBMFGEBMFL(GameObject PJIBLJBPEAO)
	{
		if (int.TryParse(FGPINJFOICC, out var result))
		{
			uint num = 0u;
			if (result - 1 >= 0 && result - 1 < Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.Count)
			{
				num = Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(result - 1).HCCEKGHIDPL;
			}
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
			{
				BJCJGFONDCH = $"GMRichManRemoveBuilding@{LCHBIFICKIB}@{num}"
			}, COGIFCPCMAD));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
	}

	private void ENHJFEGJDML(GameObject PJIBLJBPEAO)
	{
		if (int.TryParse(IDIEMJBPCGC, out var result))
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
			{
				BJCJGFONDCH = $"GMRichManRemoveBuff@{LCHBIFICKIB}@{0}@{result}"
			}, COGIFCPCMAD));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
	}

	private void NNHPLHOILKG(string IMBDBDFDNLH)
	{
		DMGFOHDJIDI = IMBDBDFDNLH;
	}

	private void JOPOBCPDHCB()
	{
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRichManCommandDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		});
		FLHFINMPOBD.HNHNMLLJGOI(GAGMKOCBIKJ);
		MBILOLOLHOC.HNHNMLLJGOI(JDBAIPODDFG);
		NAFNHJDPKEK.HNHNMLLJGOI(HFAJJKNPEBF);
		AFCDNMGNLEL.HNHNMLLJGOI(CFBOMLAGHII);
		ILFJPCABJBA.HNHNMLLJGOI(OGMMFALKICC);
		FBFHCKKBBME.color = (KNEIEALBCIK.OLCIJPFAPJI ? Color.green : Color.white);
		KELGCOCEGCM.HNHNMLLJGOI(BDCPDAHEBPN);
		PPGOLJHHEBL.HNHNMLLJGOI(FCBMFGEBMFL);
		CKDKKPLEKAI.HNHNMLLJGOI(MDBKMMNJGGN);
		DILMOPKAKLE.HNHNMLLJGOI(EILCCHKGCHN);
		NNHJFIBNIMA.HNHNMLLJGOI(HGMFHEKKBFJ);
		JIPEIILIEAH.HNHNMLLJGOI(GCLHENELLMK);
		AEKNONEEHAP.HNHNMLLJGOI(NGLAJBJPEFE);
		MNJHACMIAMK.HNHNMLLJGOI(HOHGCGCMNEO);
	}

	public AGCGBACLKOD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void PJBAMLPBEEP(string IMBDBDFDNLH)
	{
		IDIEMJBPCGC = IMBDBDFDNLH;
	}

	private void FONKEBAAODI(string IMBDBDFDNLH)
	{
		FGPINJFOICC = IMBDBDFDNLH;
	}

	private void HFAJJKNPEBF(GameObject PJIBLJBPEAO)
	{
		if (float.TryParse(HBKPFMFGKNI, out var result))
		{
			KNEIEALBCIK.AKCLENMNPLF = result;
			PDOCNHDPILG.DLPJCGHFIBL($"设置Spine移动速度为{result}");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
	}

	private void CMOALMLBBDK(string IMBDBDFDNLH)
	{
		HBNCBGMACDH = IMBDBDFDNLH;
	}

	private void COGIFCPCMAD(int IKNIIJBFJOC)
	{
		OGBKIJHEBNO(IKNIIJBFJOC);
	}

	private void GPAHMIAHJPC(string IMBDBDFDNLH)
	{
		MFEKOJMODLJ = IMBDBDFDNLH;
	}

	private void CFBOMLAGHII(GameObject PJIBLJBPEAO)
	{
		string[] array = DMGFOHDJIDI.Split('|');
		int result;
		if (array.Length != 2)
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
		else if (int.TryParse(array[0], out result))
		{
			uint num = 0u;
			if (result - 1 >= 0 && result - 1 < Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.Count)
			{
				num = Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.get_Item(result - 1).HCCEKGHIDPL;
			}
			if (int.TryParse(array[1], out var result2))
			{
				ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
				{
					BJCJGFONDCH = $"GMRichManAddScore@{LCHBIFICKIB}@{result2}@{num}"
				}, COGIFCPCMAD));
			}
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
	}

	private void OGBKIJHEBNO(int IKNIIJBFJOC)
	{
		if (IKNIIJBFJOC != -1000001)
		{
			PDOCNHDPILG.DLPJCGHFIBL("执行GM命令失败！");
		}
	}

	private void EILCCHKGCHN(GameObject PJIBLJBPEAO)
	{
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = $"GMRichManRemoveAutoCard@{LCHBIFICKIB}"
		}, COGIFCPCMAD));
	}

	private void CIPFLPPCMDO(string IMBDBDFDNLH)
	{
		HBKPFMFGKNI = IMBDBDFDNLH;
	}

	private void JPFDEINGNDL(string IMBDBDFDNLH)
	{
		NNGPJFJGGLA = IMBDBDFDNLH;
	}

	private void BDCPDAHEBPN(GameObject PJIBLJBPEAO)
	{
		bool flag = !KNEIEALBCIK.OLCIJPFAPJI;
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = $"GMRichManLuckyOnOff@{LCHBIFICKIB}@{(flag ? 1 : 0)}"
		}, COGIFCPCMAD));
		KNEIEALBCIK.OLCIJPFAPJI = flag;
		FBFHCKKBBME.color = (KNEIEALBCIK.OLCIJPFAPJI ? Color.green : Color.white);
	}

	private void JDBAIPODDFG(GameObject PJIBLJBPEAO)
	{
		if (!int.TryParse(MFEKOJMODLJ, out var result))
		{
			return;
		}
		if (result > 100)
		{
			PDOCNHDPILG.DLPJCGHFIBL("超过单次最大步数上限");
			return;
		}
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = $"GMRichManAddDice@{LCHBIFICKIB}@{1}@{1}"
		}, COGIFCPCMAD));
		Singleton<CKLDCNIBFAG>.Instance.EGDOIPPLKJI = true;
		Singleton<HNODGCDADKL>.Instance.ECAEMDOPPCJ(JBMCOJOIJKO.FNFAPNNDOMG.MEICBKILDEM.Control, result, (int code) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnUseDiceFinished, null, null);
		});
	}

	private void HGMFHEKKBFJ(GameObject PJIBLJBPEAO)
	{
		if (int.TryParse(NNGPJFJGGLA, out var result))
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
			{
				BJCJGFONDCH = $"GMRichManAddCard@{LCHBIFICKIB}@{result}"
			}, COGIFCPCMAD));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
	}

	private void HHDDAAAPKJA(string IMBDBDFDNLH)
	{
		MINOIKKMGEN = IMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OEMPKJLGCJA.onValueChanged.RemoveListener(LFGKLCJKCBH);
		GDCBKGONPJN.onValueChanged.RemoveListener(GPAHMIAHJPC);
		MJBMNJLIMCM.onValueChanged.RemoveListener(CIPFLPPCMDO);
		FGFHICHJEMB.onValueChanged.RemoveListener(NNHPLHOILKG);
		CFHJANHMIGO.onValueChanged.RemoveListener(FONKEBAAODI);
		KHGHLIKMBEP.onValueChanged.RemoveListener(JPFDEINGNDL);
		MEOFFGDAONL.onValueChanged.RemoveListener(HHDDAAAPKJA);
		GDAFPBPJKPG.HNHNMLLJGOI(null);
		FLHFINMPOBD.HNHNMLLJGOI(null);
		MBILOLOLHOC.HNHNMLLJGOI(null);
		NAFNHJDPKEK.HNHNMLLJGOI(null);
		AFCDNMGNLEL.HNHNMLLJGOI(null);
		ILFJPCABJBA.HNHNMLLJGOI(null);
		KELGCOCEGCM.HNHNMLLJGOI(null);
		PPGOLJHHEBL.HNHNMLLJGOI(null);
		CKDKKPLEKAI.HNHNMLLJGOI(null);
		DILMOPKAKLE.HNHNMLLJGOI(null);
		NNHJFIBNIMA.HNHNMLLJGOI(null);
		JIPEIILIEAH.HNHNMLLJGOI(null);
	}

	private void HOHGCGCMNEO(GameObject PJIBLJBPEAO)
	{
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = $"GMRichManHideProb@{LCHBIFICKIB}@{100}"
		}, COGIFCPCMAD));
	}

	private void NGLAJBJPEFE(GameObject PJIBLJBPEAO)
	{
		if (int.TryParse(HBNCBGMACDH, out var result))
		{
			if (result > 100)
			{
				PDOCNHDPILG.DLPJCGHFIBL("超过单次最大步数上限");
				return;
			}
			if (result < 0)
			{
				result = 0;
			}
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
			{
				BJCJGFONDCH = $"GMRichManSetAIRoll@{LCHBIFICKIB}@{result}"
			}, COGIFCPCMAD));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
	}

	private void OGMMFALKICC(GameObject PJIBLJBPEAO)
	{
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = $"GMRichManRemoveAllBuff@{LCHBIFICKIB}"
		}, COGIFCPCMAD));
	}

	private void GCLHENELLMK(GameObject PJIBLJBPEAO)
	{
		if (int.TryParse(MINOIKKMGEN, out var result))
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
			{
				BJCJGFONDCH = $"GMRichManAddRound@{LCHBIFICKIB}@{result}"
			}, COGIFCPCMAD));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("GM指令格式错误！");
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OEMPKJLGCJA = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_Dice");
		FLHFINMPOBD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SetDiceNum");
		GDCBKGONPJN = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_MoveStep");
		MBILOLOLHOC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SetMove");
		MJBMNJLIMCM = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_Speed");
		NAFNHJDPKEK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SetSpeed");
		ILFJPCABJBA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RemoveAllBuff");
		BGFOPJBDLIB = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_RemoveBuff");
		FKKMLBEGBMA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RemoveBuff");
		MEOFFGDAONL = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_AddRound");
		JIPEIILIEAH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AddRound");
		KHGHLIKMBEP = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_AddCard");
		NNHJFIBNIMA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AddCard");
		FGFHICHJEMB = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_AddScore");
		AFCDNMGNLEL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AddScore");
		CFHJANHMIGO = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_RemoveBuilding");
		PPGOLJHHEBL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RemoveBuilding");
		KELGCOCEGCM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_LuckyOnOff");
		FBFHCKKBBME = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LuckyOnOff");
		CKDKKPLEKAI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RemoveStageFeature");
		DILMOPKAKLE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RemoveAutoCard");
		MLNHBJNAAPA = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_AIMove");
		AEKNONEEHAP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SetAIMove");
		MNJHACMIAMK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SwitchHideMap");
	}
}
