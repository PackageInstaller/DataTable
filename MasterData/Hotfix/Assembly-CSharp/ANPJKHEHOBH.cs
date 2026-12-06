using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ANPJKHEHOBH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum NJHFPGFPAGK
	{
		None,
		Save,
		SaveAndBuy,
		OnlyBuy
	}

	public class PNOFIBBOFJM
	{
		public EOICOPLMKAL EOICOPLMKAL;

		public OOEDOMCFFAM JIHOPHMLMEB;

		public PAKFDMOIIFN CCPAAIOJCBA;

		public ReplaceableModel.NCAMMDGGFNF KLFLCLAAAAC;

		public ReplaceableModel.JGNODIPFEKB EIHOCEJEELD;

		public bool BHFMBDJADCM;

		public bool CDEJOMMPKLC;

		public GDIGKKFAEJP AIMJJMHHILE;

		public Dictionary<uint, uint> PHCJDPJJIKB;

		public bool IEAEBIJHOHE = true;

		public bool JEEHGBJMBAP;

		public PNOFIBBOFJM(EOICOPLMKAL HFFBNOLPGEK, OOEDOMCFFAM JKKGCLPPBLH, PAKFDMOIIFN FLBLNKGKFKE, ReplaceableModel.NCAMMDGGFNF IHPGBEIMPGG, ReplaceableModel.JGNODIPFEKB KPMFPNLNHME, GDIGKKFAEJP DJFHINLIMCI = GDIGKKFAEJP.BarrackHelper)
		{
			EOICOPLMKAL = HFFBNOLPGEK;
			JIHOPHMLMEB = JKKGCLPPBLH;
			CCPAAIOJCBA = FLBLNKGKFKE;
			KLFLCLAAAAC = IHPGBEIMPGG;
			EIHOCEJEELD = KPMFPNLNHME;
			AIMJJMHHILE = DJFHINLIMCI;
		}
	}

	[CompilerGenerated]
	private sealed class DKJHHLDMKPO
	{
		public ANPJKHEHOBH _003C_003E4__this;

		public uint clothID;

		public Action _003C_003E9__7;

		public Action<PAKFDMOIIFN> _003C_003E9__6;

		public FPMEMJGMAJF _003C_003E9__4;

		public Action<object> _003C_003E9__5;

		public Action _003C_003E9__2;

		public Action<object> _003C_003E9__3;

		internal void DLBCEAJKBMG(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
			_003C_003E4__this.BHADJBBLBDL.OLHGCOAIJDH(clothID);
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(_003C_003E4__this.BHADJBBLBDL.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
			{
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
				LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
				{
					_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
				});
			});
		}

		public DKJHHLDMKPO()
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

		internal void JKGHDCLCPHE(object a)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				Singleton<CBKFICBBIIB>.Instance.PGGGNINONCD((uint)_003C_003E4__this.BHADJBBLBDL.IHCHOJFOAAJ, clothID, (int ret) =>
				{
					if (ret == -1000001)
					{
						Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
						_003C_003E4__this.BHADJBBLBDL.OLHGCOAIJDH(clothID);
						Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(_003C_003E4__this.BHADJBBLBDL.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
						{
							Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
							LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
							{
								_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
								LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
							});
						});
					}
				});
				_003C_003E4__this.NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
					{
					}, Ease.InOutSine);
					_003C_003E4__this.KEFGOKLANDL(2);
				}));
			}, Ease.InOutSine);
			_003C_003E4__this.NAOBNCFFJJN.set_Item(3, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object x) =>
			{
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
				_003C_003E4__this.JOCFANOEAMP.interactable = true;
				_003C_003E4__this.MKFMPMFFOLA.interactable = true;
				_003C_003E4__this.NLHEFBAELJH.interactable = true;
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(_003C_003E4__this);
				_003C_003E4__this.KEFGOKLANDL(3);
			}));
			_003C_003E4__this.KEFGOKLANDL(1);
		}

		internal void DBKLOHGMPKE(object x)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
			{
			}, Ease.InOutSine);
			_003C_003E4__this.KEFGOKLANDL(2);
		}

		internal void GDLLGKJPAPI(PAKFDMOIIFN c)
		{
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
			LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
			{
				_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
				LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
			});
		}

		internal void COMHGHBKEGO()
		{
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
		}

		internal void NPADANODIIM()
		{
			Singleton<CBKFICBBIIB>.Instance.PGGGNINONCD((uint)_003C_003E4__this.BHADJBBLBDL.IHCHOJFOAAJ, clothID, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
					_003C_003E4__this.BHADJBBLBDL.OLHGCOAIJDH(clothID);
					Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(_003C_003E4__this.BHADJBBLBDL.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
					{
						Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
						LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
						{
							_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
							LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
						});
					});
				}
			});
			_003C_003E4__this.NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
				{
				}, Ease.InOutSine);
				_003C_003E4__this.KEFGOKLANDL(2);
			}));
		}

		internal void IOOKMODPDMK(object x)
		{
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
			_003C_003E4__this.JOCFANOEAMP.interactable = true;
			_003C_003E4__this.MKFMPMFFOLA.interactable = true;
			_003C_003E4__this.NLHEFBAELJH.interactable = true;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(_003C_003E4__this);
			_003C_003E4__this.KEFGOKLANDL(3);
		}
	}

	[CompilerGenerated]
	private sealed class IBPDCBPCCCM
	{
		public bool needRevertAfterSave;

		public ANPJKHEHOBH _003C_003E4__this;

		public uint costumeCode;

		internal void INMGDMFFNJG(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			if (needRevertAfterSave)
			{
				_003C_003E4__this.ODIDKEHKLLP();
			}
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
			{
				GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(_003C_003E4__this.BHADJBBLBDL.OMPKIALFHKL);
				if (gPDCPOHFKPD != null && gPDCPOHFKPD.LCGJGHODNLB == _003C_003E4__this.LLJHKLCNPBL.BJHIGAPDGBP)
				{
					gPDCPOHFKPD.GACCJPBCPPL(costumeCode);
				}
			}
		}

		public IBPDCBPCCCM()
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

		internal void NDCPMHGHJBH(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.PGGDDEJMINN = false;
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802808));
			}
		}

		internal void PMAFJCAPFOH(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.PGGDDEJMINN = false;
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802804));
			}
		}
	}

	[CompilerGenerated]
	private sealed class OCPDNMKNAOI
	{
		public ANPJKHEHOBH _003C_003E4__this;

		public bool backToMain;

		internal void PLIFEFKGGBJ(object data)
		{
			if (_003C_003E4__this.HFCOKKOADIJ != null)
			{
				LoggerHelper.Info("UIStoreAppearancePartChangePanel RevertDisplayCostumeParts");
				_003C_003E4__this.ODIDKEHKLLP();
				_003C_003E4__this.POBNAFCILMB();
				if (Singleton<CBKFICBBIIB>.Instance.OAMNPJGAKCG && Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO != _003C_003E4__this.LLJHKLCNPBL.BJHIGAPDGBP)
				{
					if (backToMain)
					{
						_003C_003E4__this.HAKHMKADMOO = 0f;
						Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
						Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
						Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
					}
					else
					{
						_003C_003E4__this.FEFJMOMBBJF(Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO);
					}
				}
				else if (backToMain)
				{
					_003C_003E4__this.HAKHMKADMOO = 0f;
					Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
					Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
					Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(_003C_003E4__this);
				}
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
			}
		}

		public OCPDNMKNAOI()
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

	private NJHFPGFPAGK AKCJJJONIII;

	private PNOFIBBOFJM LOCOPFKAMLB;

	private EOICOPLMKAL BHADJBBLBDL;

	private OOEDOMCFFAM LLJHKLCNPBL;

	private PAKFDMOIIFN HFCOKKOADIJ;

	private bool BHFMBDJADCM;

	private ReplaceableModel.NCAMMDGGFNF FCLPMEDGOKP;

	private ReplaceableModel.JGNODIPFEKB CCIIGMJOGJB;

	private List<DKEPKGECFJH> PDNEBBJGLFG = new List<DKEPKGECFJH>();

	private Dictionary<uint, uint> MJDKIGLPFCL;

	private Dictionary<uint, uint> PBJHPCDLICA;

	private Button JOCFANOEAMP;

	private float HAKHMKADMOO = 0.01f;

	private bool ANPKMJGONPJ = true;

	private bool PGGDDEJMINN;

	private FNHNMNFDBKA APMAENFCPAM;

	private List<AEBDAGHBAGO> MJCDNKLENED = new List<AEBDAGHBAGO>();

	private List<KNMELKHLFEA> OKEDOONGAHA = new List<KNMELKHLFEA>();

	private Dictionary<int, AJKNCHEJGEA> NAOBNCFFJJN = new Dictionary<int, AJKNCHEJGEA>();

	private static string EIOAHADNJLP = "Effect_sum/Other/EFF_Command_Clothes_Parts_Change";

	private GameObject JOMIHBFNFNL;

	private bool KLPKCHIJIEK;

	private bool PNKJILOMPJI;

	private bool ENDEOFFDPLC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Button GGPMFIEAIDD;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform OHKMBHIGNEL;

	private CanvasGroup CBAFIBOBHBH;

	private Animator KNLOEPNJDIK;

	private RectTransform GEGAHBBMOIE;

	private RectTransform FBPPKEACGKM;

	private RectTransform BAAOGGDMGEA;

	private RectTransform MIFFBPIFCIB;

	private Button BLIDOLIAKDA;

	private Button LFABMFGHCCP;

	private Button GCFAHEKOLPA;

	private Button FBNGMNDNMDL;

	private Animator FENKPCEIIPP;

	private RectTransform OGMAMEIPADH;

	private CanvasGroup KANJPLOIINH;

	private ScrollListChild HELHANHEBCD;

	private RectTransform CKMMDAIJIPP;

	private RectTransform AGGIALNPPJD;

	private RectTransform OMMJFHENFNM;

	private RectTransform NIGHPPDDKBD;

	private ScrollListChild HHLAOJBEMGB;

	private ScrollListChild OJGOFNGKIMF;

	private Button LAIGNKKEJBG;

	private Button DBHBFJCBPNJ;

	private RectTransform HCLKAEMHKOC;

	[CompilerGenerated]
	private void JJPBDEDBIIP()
	{
		DMFKCELLHFO(null);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<PLDJEJPNAMB>() != null)
		{
			KOHOOBALENF.LDKOOJIPNPH();
			Singleton<KPAPOJAFCEN>.Instance.OEEGIHNKBGK(ECACABAAFDJ: true);
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1136u, JBGFNIKMEJL);
		Singleton<MessageSystemEx>.Instance.AddListener(1173u, JBGFNIKMEJL);
	}

	[CompilerGenerated]
	private void EHKBFIHAILA(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked((long)/*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void ODIDKEHKLLP()
	{
		if (LLJHKLCNPBL == null || BHADJBBLBDL == null)
		{
			return;
		}
		if (HFCOKKOADIJ is KIBBHKACAFD kIBBHKACAFD)
		{
			kIBBHKACAFD.JHNNNIIGNCE(LLJHKLCNPBL.IHCHOJFOAAJ, FCLPMEDGOKP, CCIIGMJOGJB, BHADJBBLBDL.OMPKIALFHKL);
		}
		else if (HFCOKKOADIJ is DKNDONLGHBH dKNDONLGHBH)
		{
			dKNDONLGHBH.JHNNNIIGNCE(LLJHKLCNPBL.IHCHOJFOAAJ, FCLPMEDGOKP, CCIIGMJOGJB, BHADJBBLBDL.OMPKIALFHKL);
		}
		else if (HFCOKKOADIJ != null && HFCOKKOADIJ.LLJMDMEOLKJ != null)
		{
			ReplaceableModel component = HFCOKKOADIJ.LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
			if (component != null)
			{
				component.MOCDMEBFEFA(FCLPMEDGOKP, CCIIGMJOGJB, BHADJBBLBDL.OMPKIALFHKL);
			}
		}
	}

	private void LPFMJMHJHCO(bool FOAMMAEEPHD)
	{
		OCPDNMKNAOI CS_0024_003C_003E8__locals12 = new OCPDNMKNAOI();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.backToMain = FOAMMAEEPHD;
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(520034), HOMJKCMHFCE.OEFJKLGKDEC(520035), (object data) =>
		{
			if (CS_0024_003C_003E8__locals12._003C_003E4__this.HFCOKKOADIJ != null)
			{
				LoggerHelper.Info("UIStoreAppearancePartChangePanel RevertDisplayCostumeParts");
				CS_0024_003C_003E8__locals12._003C_003E4__this.ODIDKEHKLLP();
				CS_0024_003C_003E8__locals12._003C_003E4__this.POBNAFCILMB();
				if (Singleton<CBKFICBBIIB>.Instance.OAMNPJGAKCG && Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO != CS_0024_003C_003E8__locals12._003C_003E4__this.LLJHKLCNPBL.BJHIGAPDGBP)
				{
					if (CS_0024_003C_003E8__locals12.backToMain)
					{
						CS_0024_003C_003E8__locals12._003C_003E4__this.HAKHMKADMOO = 0f;
						Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
						Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
						Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
					}
					else
					{
						CS_0024_003C_003E8__locals12._003C_003E4__this.FEFJMOMBBJF(Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO);
					}
				}
				else if (CS_0024_003C_003E8__locals12.backToMain)
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.HAKHMKADMOO = 0f;
					Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
					Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
					Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(CS_0024_003C_003E8__locals12._003C_003E4__this);
				}
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
			}
		}, (object data) =>
		{
		}, (object data) =>
		{
		}, HOMJKCMHFCE.OEFJKLGKDEC(520037), HOMJKCMHFCE.OEFJKLGKDEC(520036));
	}

	[CompilerGenerated]
	private void JBKCENNNBID(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked((long)/*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void LKHACBGNPEJ(Dictionary<uint, uint> KLJMJBGMFHN)
	{
		MJDKIGLPFCL = new Dictionary<uint, uint>(KLJMJBGMFHN);
		FOOKPONNEOM();
		FKHCAEOLGDE();
	}

	[CompilerGenerated]
	private void ILGPCGPIBAG()
	{
		DNPHECICBGF(DMLPNNNJLNL: true);
		PBJHPCDLICA = new Dictionary<uint, uint>(MJDKIGLPFCL);
		APELJKBLLED();
		FKHCAEOLGDE();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PLFNEDHPDIJ()
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (KeyValuePair<uint, uint> item in PBJHPCDLICA)
		{
			if (Singleton<KDNAIFILDIH>.Instance.HNIHCHKJOIN(LLJHKLCNPBL.BJHIGAPDGBP, item.Value))
			{
				dictionary.set_Item(item.Key, item.Value);
			}
		}
		if (dictionary.Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(520038));
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearancePartBuyDialog, new EJIIAHGEFFA.DBBHCABHBCO(dictionary, GJGOMNMNGCM(), LLJHKLCNPBL, () =>
		{
			DNPHECICBGF(DMLPNNNJLNL: true);
			PBJHPCDLICA = new Dictionary<uint, uint>(MJDKIGLPFCL);
			APELJKBLLED();
			FKHCAEOLGDE();
		}, EDHMHIMEOGE));
	}

	[CompilerGenerated]
	private void NJGIPFFCIHM(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			LAIGNKKEJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802802));
		}
	}

	[CompilerGenerated]
	private void MBEOLKNCFAD(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked((long)/*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void JBGFNIKMEJL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF9*/;
	}

	public bool GJGOMNMNGCM()
	{
		if (Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(LLJHKLCNPBL.IHCHOJFOAAJ))
		{
			return !Singleton<JPNCPBHPNLA>.Instance.OCPCPAPOHFG(BHADJBBLBDL);
		}
		return false;
	}

	private void HIKOGFHNLCJ()
	{
		NIGHPPDDKBD.KJKHOEOBEPE(BHFMBDJADCM);
		if (!BHFMBDJADCM)
		{
			return;
		}
		if (JOOFBDNBCEG(LLJHKLCNPBL.ICEADEAOIJM, out var BAEIAAKFLBN))
		{
			if (APMAENFCPAM == null)
			{
				APMAENFCPAM = new FNHNMNFDBKA(HELHANHEBCD.JBJILGPFMHJ());
			}
			LDLDDKKCPLH aEMNBFLDPLA = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(BAEIAAKFLBN.EEONJILHNMF);
			APMAENFCPAM.EHHDIGMOFAA(aEMNBFLDPLA);
			APMAENFCPAM.HACMGHNIMIE(APCFNMEIDEM.JJGIPFFFDLA(BAEIAAKFLBN.JLIOINNMGFA));
			HELHANHEBCD.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			HELHANHEBCD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		KMFBFIEFJHC();
		List<IINIOMANNOH> list = DCDJCCPBKBP.APHPOELCJHK(LLJHKLCNPBL.ICEADEAOIJM, 2u);
		for (int i = 0; i < list.Count; i++)
		{
			IINIOMANNOH iINIOMANNOH = list.get_Item(i);
			switch (iINIOMANNOH.ALMFHFHDLOH)
			{
			case 2u:
				LKACHNKIIOB(iINIOMANNOH);
				break;
			case 3u:
				ADFPHGCEOIA(iINIOMANNOH);
				break;
			}
		}
		HHLAOJBEMGB.KJKHOEOBEPE(MJCDNKLENED.Count > 0);
		OJGOFNGKIMF.KJKHOEOBEPE(OKEDOONGAHA.Count > 0);
	}

	public bool FHAAEFJOGKF()
	{
		if (Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(LLJHKLCNPBL.AFALBEJNOGK) != null)
		{
			return Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(BHADJBBLBDL.OMPKIALFHKL).Item1 == LLJHKLCNPBL.IHCHOJFOAAJ;
		}
		return false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HAKHMKADMOO = 0.01f;
		if (LOCOPFKAMLB != null && LOCOPFKAMLB.CDEJOMMPKLC)
		{
			HAKHMKADMOO = 0f;
		}
		KLPKCHIJIEK = false;
		PNKJILOMPJI = false;
		ENDEOFFDPLC = false;
		PGGDDEJMINN = false;
		BAAOGGDMGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
		MIFFBPIFCIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		FBPPKEACGKM.KJKHOEOBEPE(JLDANEKNAAH: false);
		OGMAMEIPADH.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		LAIGNKKEJBG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		DBHBFJCBPNJ.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		KANJPLOIINH.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		KANJPLOIINH.interactable = true;
		if (LOCOPFKAMLB.AIMJJMHHILE == GDIGKKFAEJP.Display && LOCOPFKAMLB.PHCJDPJJIKB != null)
		{
			MJDKIGLPFCL = new Dictionary<uint, uint>(LOCOPFKAMLB.PHCJDPJJIKB);
			PBJHPCDLICA = new Dictionary<uint, uint>(MJDKIGLPFCL);
		}
		else
		{
			uint gMJLBIPHPEE = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(LLJHKLCNPBL.BJHIGAPDGBP, (uint)CCIIGMJOGJB, BHADJBBLBDL.OMPKIALFHKL);
			MJDKIGLPFCL = new Dictionary<uint, uint>(LLJHKLCNPBL.CLNBDIDKEEM(gMJLBIPHPEE));
			PBJHPCDLICA = new Dictionary<uint, uint>(MJDKIGLPFCL);
		}
		if (LLJHKLCNPBL == null)
		{
			LoggerHelper.Error("UIStoreAppearancePartChangePanel OnShowStart _clothData == null");
			return;
		}
		if (GJGOMNMNGCM())
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(520009);
		}
		else
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(520008);
		}
		JOCFANOEAMP = GEGAHBBMOIE.GetComponent<UIContainer>().BAELAHFIHKD();
		GEGAHBBMOIE.KJKHOEOBEPE(LOCOPFKAMLB.AIMJJMHHILE != GDIGKKFAEJP.Display);
		MHCKECCEIAH.DCCGIKDBLPO(JOCFANOEAMP).onClick = BAKJLBOOAIM;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (MKFMPMFFOLA.interactable)
			{
				if (GJGOMNMNGCM() && AKCJJJONIII != NJHFPGFPAGK.None && LOCOPFKAMLB.IEAEBIJHOHE)
				{
					LPFMJMHJHCO(FOAMMAEEPHD: true);
				}
				else if (Singleton<CBKFICBBIIB>.Instance.OAMNPJGAKCG)
				{
					HAKHMKADMOO = 0f;
					Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
					Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
					Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
				}
				else
				{
					HAKHMKADMOO = 0f;
					Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
					Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
					Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
				}
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (NLHEFBAELJH.interactable)
			{
				if (KLPKCHIJIEK || ENDEOFFDPLC)
				{
					GFOLIGHAOFH();
				}
				else if (GJGOMNMNGCM() && AKCJJJONIII != NJHFPGFPAGK.None && LOCOPFKAMLB.IEAEBIJHOHE)
				{
					LPFMJMHJHCO(FOAMMAEEPHD: false);
				}
				else if (Singleton<CBKFICBBIIB>.Instance.OAMNPJGAKCG && Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO != LLJHKLCNPBL.BJHIGAPDGBP)
				{
					FEFJMOMBBJF(Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				}
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(FBNGMNDNMDL).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked((long)/*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(LFABMFGHCCP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked((long)/*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(BLIDOLIAKDA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked((long)/*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(GCFAHEKOLPA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked((long)/*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(LAIGNKKEJBG).onClick = KBLOCMDEMPE;
		MHCKECCEIAH.DCCGIKDBLPO(DBHBFJCBPNJ).onClick = BPPKENDANFL;
		HDABJBHJGEN(CCIIGMJOGJB != ReplaceableModel.JGNODIPFEKB.Barrack);
		if (LOCOPFKAMLB.AIMJJMHHILE == GDIGKKFAEJP.BarrackHelper)
		{
			EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, CKMMDAIJIPP, () =>
			{
				DMFKCELLHFO(null);
			});
		}
		HDELGMBNCLE();
		HIKOGFHNLCJ();
		APELJKBLLED();
		FKHCAEOLGDE();
		ALAMPIHLEEI();
	}

	protected override float GOHGCLHMAKJ()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HDELGMBNCLE()
	{
	}

	private void BPPKENDANFL(GameObject PJIBLJBPEAO)
	{
		HDABJBHJGEN(!ANPKMJGONPJ);
	}

	protected override float JOAAKFCOFED()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KMFBFIEFJHC()
	{
		for (int i = 0; i < MJCDNKLENED.Count; i++)
		{
			MJCDNKLENED.get_Item(i).MHEEICBDOEE();
		}
		MJCDNKLENED.Clear();
		HHLAOJBEMGB.PNIJEOPHBEE();
		for (int j = 0; j < OKEDOONGAHA.Count; j++)
		{
			OKEDOONGAHA.get_Item(j).MHEEICBDOEE();
		}
		OKEDOONGAHA.Clear();
		OJGOFNGKIMF.PNIJEOPHBEE();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		if (LoungeHelper.OKCIGDAPKMO != null && LoungeHelper.OKCIGDAPKMO.CameraPreObj != null)
		{
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.CGCJAJOBDBP();
		}
	}

	public void FEFJMOMBBJF(uint DEEBIOFIEOO)
	{
		DKJHHLDMKPO CS_0024_003C_003E8__locals17 = new DKJHHLDMKPO();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.clothID = DEEBIOFIEOO;
		DLODMMBEMDK(NGADOECMJMP: false);
		JOCFANOEAMP.interactable = false;
		MKFMPMFFOLA.interactable = false;
		NLHEFBAELJH.interactable = false;
		KNLOEPNJDIK.SetTrigger("FadeOut");
		Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(1);
		LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Before", () =>
		{
		});
		KEFGOKLANDL(1);
		KEFGOKLANDL(2);
		KEFGOKLANDL(3);
		NAOBNCFFJJN.set_Item(1, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.6f, (object a) =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				Singleton<CBKFICBBIIB>.Instance.PGGGNINONCD((uint)CS_0024_003C_003E8__locals17._003C_003E4__this.BHADJBBLBDL.IHCHOJFOAAJ, CS_0024_003C_003E8__locals17.clothID, (int ret) =>
				{
					if (ret == -1000001)
					{
						Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
						CS_0024_003C_003E8__locals17._003C_003E4__this.BHADJBBLBDL.OLHGCOAIJDH(CS_0024_003C_003E8__locals17.clothID);
						Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(CS_0024_003C_003E8__locals17._003C_003E4__this.BHADJBBLBDL.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
						{
							Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
							LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
							{
								CS_0024_003C_003E8__locals17._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
								LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
							});
						});
					}
				});
				CS_0024_003C_003E8__locals17._003C_003E4__this.NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
					{
					}, Ease.InOutSine);
					CS_0024_003C_003E8__locals17._003C_003E4__this.KEFGOKLANDL(2);
				}));
			}, Ease.InOutSine);
			CS_0024_003C_003E8__locals17._003C_003E4__this.NAOBNCFFJJN.set_Item(3, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object x) =>
			{
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
				CS_0024_003C_003E8__locals17._003C_003E4__this.JOCFANOEAMP.interactable = true;
				CS_0024_003C_003E8__locals17._003C_003E4__this.MKFMPMFFOLA.interactable = true;
				CS_0024_003C_003E8__locals17._003C_003E4__this.NLHEFBAELJH.interactable = true;
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(CS_0024_003C_003E8__locals17._003C_003E4__this);
				CS_0024_003C_003E8__locals17._003C_003E4__this.KEFGOKLANDL(3);
			}));
			CS_0024_003C_003E8__locals17._003C_003E4__this.KEFGOKLANDL(1);
		}));
	}

	[CompilerGenerated]
	private void BOHLDGLIKBA(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((short[])/*Error near IL_0004: Stack underflow*/)[checked((long)/*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BNLCJMMINOH()
	{
		if (LLJHKLCNPBL != null && PBJHPCDLICA != null)
		{
			NKNPPDLCFIP(PBJHPCDLICA);
		}
	}

	[CompilerGenerated]
	private void CALINMBJFGF(PAKFDMOIIFN EPCMFJADIGC)
	{
		Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
		HFCOKKOADIJ = Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM;
		BNLCJMMINOH();
	}

	protected override void HEKGDJBHLCE()
	{
	}

	[CompilerGenerated]
	private void EAMPMEKCMHM(GameObject PJIBLJBPEAO)
	{
		if (NLHEFBAELJH.interactable)
		{
			if (KLPKCHIJIEK || ENDEOFFDPLC)
			{
				GFOLIGHAOFH();
			}
			else if (GJGOMNMNGCM() && AKCJJJONIII != NJHFPGFPAGK.None && LOCOPFKAMLB.IEAEBIJHOHE)
			{
				LPFMJMHJHCO(FOAMMAEEPHD: false);
			}
			else if (Singleton<CBKFICBBIIB>.Instance.OAMNPJGAKCG && Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO != LLJHKLCNPBL.BJHIGAPDGBP)
			{
				FEFJMOMBBJF(Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		}
	}

	private void POBNAFCILMB()
	{
		if (JOMIHBFNFNL == null)
		{
			JOMIHBFNFNL = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(EIOAHADNJLP);
		}
		if (JOMIHBFNFNL != null)
		{
			JOMIHBFNFNL.transform.SetParent(HFCOKKOADIJ.PPJGFEAOAKE);
			JOMIHBFNFNL.transform.localPosition = Vector3.zero;
			JOMIHBFNFNL.transform.localRotation = Quaternion.identity;
			JOMIHBFNFNL.SetActive(value: false);
			JOMIHBFNFNL.SetActive(value: true);
		}
	}

	private void KBLOCMDEMPE(GameObject PJIBLJBPEAO)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(LLJHKLCNPBL.IHCHOJFOAAJ);
		if (!Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById))
		{
			return;
		}
		if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lobby)
		{
			uint jFFCBKFJCGF = PBJHPCDLICA.HFIOGCOCBPK(LLJHKLCNPBL.IHCHOJFOAAJ);
			Singleton<KDNAIFILDIH>.Instance.JBFAHIIFDND(BHADJBBLBDL.OMPKIALFHKL, LLJHKLCNPBL.IHCHOJFOAAJ, jFFCBKFJCGF, 1u, (int JDDALMNFPKL) =>
			{
				if (JDDALMNFPKL == -1000001)
				{
					LAIGNKKEJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802802));
				}
			});
		}
		else
		{
			if (CCIIGMJOGJB != ReplaceableModel.JGNODIPFEKB.Lounge)
			{
				return;
			}
			uint jFFCBKFJCGF2 = PBJHPCDLICA.HFIOGCOCBPK(LLJHKLCNPBL.IHCHOJFOAAJ);
			Singleton<KDNAIFILDIH>.Instance.JBFAHIIFDND(BHADJBBLBDL.OMPKIALFHKL, LLJHKLCNPBL.BJHIGAPDGBP, jFFCBKFJCGF2, 3u, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					LAIGNKKEJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802806));
				}
			});
		}
	}

	private void DNPHECICBGF(bool DMLPNNNJLNL = false)
	{
		IBPDCBPCCCM CS_0024_003C_003E8__locals14 = new IBPDCBPCCCM();
		CS_0024_003C_003E8__locals14.needRevertAfterSave = DMLPNNNJLNL;
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		bool flag = false;
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (KeyValuePair<uint, uint> item in MJDKIGLPFCL)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (PBJHPCDLICA.ContainsKey(key))
			{
				HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(PBJHPCDLICA.get_Item(key));
				if (dataById.HPIFEMHEEMJ == 1)
				{
					if (PBJHPCDLICA.get_Item(key) != value)
					{
						flag = true;
					}
					dictionary.set_Item(key, PBJHPCDLICA.get_Item(key));
					continue;
				}
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
				if (dataById2 == null)
				{
					dictionary.set_Item(key, value);
					continue;
				}
				if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) != 0 && PBJHPCDLICA.get_Item(key) != value)
				{
					flag = true;
				}
				if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) != 0)
				{
					dictionary.set_Item(key, PBJHPCDLICA.get_Item(key));
				}
				else
				{
					dictionary.set_Item(key, value);
				}
			}
			else
			{
				dictionary.set_Item(key, value);
			}
		}
		CS_0024_003C_003E8__locals14.costumeCode = dictionary.HFIOGCOCBPK(LLJHKLCNPBL.BJHIGAPDGBP);
		uint num = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(LLJHKLCNPBL.BJHIGAPDGBP, (uint)CCIIGMJOGJB, BHADJBBLBDL.OMPKIALFHKL);
		if (CS_0024_003C_003E8__locals14.costumeCode != num)
		{
			Singleton<KDNAIFILDIH>.Instance.JBFAHIIFDND(LLJHKLCNPBL.AFALBEJNOGK, LLJHKLCNPBL.BJHIGAPDGBP, CS_0024_003C_003E8__locals14.costumeCode, (uint)CCIIGMJOGJB, (int ret) =>
			{
				if (ret == -1000001)
				{
					if (CS_0024_003C_003E8__locals14.needRevertAfterSave)
					{
						CS_0024_003C_003E8__locals14._003C_003E4__this.ODIDKEHKLLP();
					}
					if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
					{
						GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(CS_0024_003C_003E8__locals14._003C_003E4__this.BHADJBBLBDL.OMPKIALFHKL);
						if (gPDCPOHFKPD != null && gPDCPOHFKPD.LCGJGHODNLB == CS_0024_003C_003E8__locals14._003C_003E4__this.LLJHKLCNPBL.BJHIGAPDGBP)
						{
							gPDCPOHFKPD.GACCJPBCPPL(CS_0024_003C_003E8__locals14.costumeCode);
						}
					}
				}
			});
		}
		if (flag)
		{
			if (ANPKMJGONPJ)
			{
				PGGDDEJMINN = ANPKMJGONPJ;
				if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lobby)
				{
					Singleton<KDNAIFILDIH>.Instance.JBFAHIIFDND(LLJHKLCNPBL.AFALBEJNOGK, LLJHKLCNPBL.BJHIGAPDGBP, CS_0024_003C_003E8__locals14.costumeCode, 1u, (int ret) =>
					{
						if (ret == -1000001)
						{
							CS_0024_003C_003E8__locals14._003C_003E4__this.PGGDDEJMINN = false;
							PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802804));
						}
					});
				}
				else if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lounge)
				{
					if (Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(LLJHKLCNPBL.AFALBEJNOGK) != null)
					{
						Singleton<KDNAIFILDIH>.Instance.JBFAHIIFDND(LLJHKLCNPBL.AFALBEJNOGK, LLJHKLCNPBL.BJHIGAPDGBP, CS_0024_003C_003E8__locals14.costumeCode, 3u, (int ret) =>
						{
							if (ret == -1000001)
							{
								CS_0024_003C_003E8__locals14._003C_003E4__this.PGGDDEJMINN = false;
								PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802808));
							}
						});
					}
					else
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(520033));
					}
				}
			}
			else
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(520033));
			}
		}
		LKHACBGNPEJ(dictionary);
	}

	private void EDHMHIMEOGE()
	{
		FOOKPONNEOM();
		FKHCAEOLGDE();
	}

	private void HLHKHCOJAIO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		FBNGMNDNMDL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		LFABMFGHCCP.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		BLIDOLIAKDA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		GCFAHEKOLPA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		BAAOGGDMGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
		MIFFBPIFCIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (num)
		{
		case 0:
			FBNGMNDNMDL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			BAAOGGDMGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case -1:
			BLIDOLIAKDA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case 1:
			LFABMFGHCCP.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case 2:
			GCFAHEKOLPA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			MIFFBPIFCIB.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		}
	}

	private void CNLCECPDPBF()
	{
		ENDEOFFDPLC = false;
		CBAFIBOBHBH.blocksRaycasts = true;
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.IEHOBBOACNG();
		Singleton<KOOODOBOGBA>.Instance.BANBOOHPDGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		BarrackHelper.JPDJAOLLJPE.AAKMHEKKGKH(DOPNDNCHIAB: false);
		PJOKPBJCEIJ.INMBDPJFNHM(NMBFAHLNFFF: true);
	}

	private void GFOLIGHAOFH()
	{
		if (BarrackHelper.JPDJAOLLJPE.GCKEKIHDCJN() || !Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.DPAONIEANNM())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(102274));
			return;
		}
		BarrackHelper.JPDJAOLLJPE.JGILMGLBKIK(HBEMDBMDAOB: false);
		Singleton<KOOODOBOGBA>.Instance.BANBOOHPDGP.PointerDownHandler = null;
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.BEOBMAFHMNH();
		KLPKCHIJIEK = false;
		IEHOAIKNFKC();
	}

	private void HIKFNKLCDCO()
	{
		ENDEOFFDPLC = true;
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.JIICNJANDBA(this);
		Singleton<KOOODOBOGBA>.Instance.BANBOOHPDGP.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GGPMFIEAIDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuy");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		CBAFIBOBHBH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpRight");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GEGAHBBMOIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBuy");
		FBPPKEACGKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpVisual");
		BAAOGGDMGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextTips_Top");
		MIFFBPIFCIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextTips_Bottom");
		BLIDOLIAKDA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ExitVisual_BL");
		LFABMFGHCCP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ExitVisual_TR");
		GCFAHEKOLPA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ExitVisual_BR");
		FBNGMNDNMDL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ExitVisual_TL");
		FENKPCEIIPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ViewingMode");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		KANJPLOIINH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpTop");
		HELHANHEBCD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_RecommendGoods");
		CKMMDAIJIPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsVisual");
		AGGIALNPPJD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsRoot");
		OMMJFHENFNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsBuy");
		NIGHPPDDKBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RecommendRoot");
		HHLAOJBEMGB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_RecommendGacha");
		OJGOFNGKIMF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_RecommendStore");
		LAIGNKKEJBG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sync");
		DBHBFJCBPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Dressed");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
	}

	private void FKHCAEOLGDE()
	{
		GEGAHBBMOIE.GetComponent<UIContainer>().MHLFEFBFICI(520013u);
		JOCFANOEAMP.interactable = false;
		LAIGNKKEJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
		DBHBFJCBPNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		EBPOFLJGDIC.PDAHHMNDOGJ(OMMJFHENFNM);
		AKCJJJONIII = NJHFPGFPAGK.None;
		if (GJGOMNMNGCM())
		{
			foreach (KeyValuePair<uint, uint> item in MJDKIGLPFCL)
			{
				uint key = item.Key;
				uint value = item.Value;
				if (PBJHPCDLICA.get_Item(key) == value)
				{
					continue;
				}
				HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(PBJHPCDLICA.get_Item(key));
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
				if (dataById2 != null)
				{
					if (PBJHPCDLICA.get_Item(key) == value || Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) == 0)
					{
						AKCJJJONIII = NJHFPGFPAGK.SaveAndBuy;
						GEGAHBBMOIE.GetComponent<UIContainer>().MHLFEFBFICI(520017u);
						EBPOFLJGDIC.NPKPGKBHBGG(OMMJFHENFNM);
						EBPOFLJGDIC.MCLAGDIJIDN(OMMJFHENFNM, 520017);
						JOCFANOEAMP.interactable = true;
						break;
					}
					AKCJJJONIII = NJHFPGFPAGK.Save;
					GEGAHBBMOIE.GetComponent<UIContainer>().MHLFEFBFICI(520016u);
					EBPOFLJGDIC.NPKPGKBHBGG(OMMJFHENFNM);
					EBPOFLJGDIC.MCLAGDIJIDN(OMMJFHENFNM, 520016);
					JOCFANOEAMP.interactable = true;
				}
			}
		}
		else
		{
			foreach (KeyValuePair<uint, uint> item2 in MJDKIGLPFCL)
			{
				uint key2 = item2.Key;
				uint value2 = item2.Value;
				if (PBJHPCDLICA.get_Item(key2) == value2)
				{
					continue;
				}
				HPFJCIFGOAF dataById3 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(PBJHPCDLICA.get_Item(key2));
				OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById3.HFECNFHCGGM);
				if (dataById4 != null)
				{
					if (PBJHPCDLICA.get_Item(key2) == value2 || Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById4.PAPJDGEPNMB, dataById3.HFECNFHCGGM) == 0)
					{
						AKCJJJONIII = NJHFPGFPAGK.OnlyBuy;
						GEGAHBBMOIE.GetComponent<UIContainer>().MHLFEFBFICI(520015u);
						EBPOFLJGDIC.NPKPGKBHBGG(OMMJFHENFNM);
						EBPOFLJGDIC.MCLAGDIJIDN(OMMJFHENFNM, 520015);
						JOCFANOEAMP.interactable = true;
						break;
					}
					GEGAHBBMOIE.GetComponent<UIContainer>().MHLFEFBFICI(520014u);
					EBPOFLJGDIC.PDAHHMNDOGJ(OMMJFHENFNM);
					EBPOFLJGDIC.MCLAGDIJIDN(OMMJFHENFNM, 520014);
					JOCFANOEAMP.interactable = false;
				}
			}
		}
		if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lounge && !FHAAEFJOGKF())
		{
			ANPKMJGONPJ = false;
		}
		else if (AKCJJJONIII == NJHFPGFPAGK.None && GJGOMNMNGCM())
		{
			if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lobby)
			{
				uint num = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(LLJHKLCNPBL.IHCHOJFOAAJ, 1u);
				uint num2 = PBJHPCDLICA.HFIOGCOCBPK(LLJHKLCNPBL.IHCHOJFOAAJ);
				if (!PGGDDEJMINN)
				{
					LAIGNKKEJBG.GetComponent<UITemplate>().Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(802801);
					LAIGNKKEJBG.KJKHOEOBEPE(num != num2);
				}
			}
			else if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lounge && Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(LLJHKLCNPBL.AFALBEJNOGK) != null)
			{
				(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(BHADJBBLBDL.OMPKIALFHKL);
				uint num3 = PBJHPCDLICA.HFIOGCOCBPK(LLJHKLCNPBL.IHCHOJFOAAJ);
				if (!PGGDDEJMINN)
				{
					LAIGNKKEJBG.GetComponent<UITemplate>().Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(802805);
					LAIGNKKEJBG.KJKHOEOBEPE(tuple.Item2 != num3);
				}
			}
		}
		else if (AKCJJJONIII == NJHFPGFPAGK.Save || AKCJJJONIII == NJHFPGFPAGK.SaveAndBuy)
		{
			if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lobby)
			{
				uint num4 = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(LLJHKLCNPBL.IHCHOJFOAAJ, 1u);
				uint num5 = PBJHPCDLICA.HFIOGCOCBPK(LLJHKLCNPBL.IHCHOJFOAAJ);
				DBHBFJCBPNJ.KJKHOEOBEPE(num4 != num5);
			}
			else if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lounge && Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(LLJHKLCNPBL.AFALBEJNOGK) != null)
			{
				(uint, uint) tuple2 = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(BHADJBBLBDL.OMPKIALFHKL);
				uint num6 = PBJHPCDLICA.HFIOGCOCBPK(LLJHKLCNPBL.IHCHOJFOAAJ);
				DBHBFJCBPNJ.KJKHOEOBEPE(tuple2.Item2 != num6);
			}
		}
	}

	[CompilerGenerated]
	private void JHCIKHGLGII(bool JEOBKKJDPFE)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I
		if ((int)/*Error near IL_0005: Stack underflow*/ <= 252)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)(/*Error near IL_0006: Stack underflow*/ / /*Error near IL_0006: Stack underflow*/) < (nint)5)
		{
			/*Error: Invalid branch target*/;
		}
		if (-7558115264339544225L == 0L)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0018: Unknown opcode: 0xFC*/;
	}

	private void ALAMPIHLEEI()
	{
		if (!PNKJILOMPJI)
		{
			PNKJILOMPJI = true;
			Singleton<MessageSystemEx>.Instance.AddListener(31003u, HLHKHCOJAIO);
			IFJBMKHLLPG();
		}
	}

	public ANPJKHEHOBH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			LOCOPFKAMLB = (PNOFIBBOFJM)MMCIMBBDCPD.CEGOMBCLFEM;
			BHADJBBLBDL = LOCOPFKAMLB.EOICOPLMKAL;
			LLJHKLCNPBL = LOCOPFKAMLB.JIHOPHMLMEB;
			HFCOKKOADIJ = LOCOPFKAMLB.CCPAAIOJCBA;
			FCLPMEDGOKP = LOCOPFKAMLB.KLFLCLAAAAC;
			CCIIGMJOGJB = LOCOPFKAMLB.EIHOCEJEELD;
			BHFMBDJADCM = LOCOPFKAMLB.BHFMBDJADCM;
		}
		if (HFCOKKOADIJ == null)
		{
			switch (LOCOPFKAMLB.AIMJJMHHILE)
			{
			case GDIGKKFAEJP.BarrackHelper:
				HFCOKKOADIJ = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ;
				break;
			case GDIGKKFAEJP.LoungeModelManager:
				HFCOKKOADIJ = Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM;
				break;
			}
		}
	}

	private void LKACHNKIIOB(IINIOMANNOH BAEIAAKFLBN)
	{
		AEBDAGHBAGO aEBDAGHBAGO = new AEBDAGHBAGO(HHLAOJBEMGB.JBJILGPFMHJ());
		aEBDAGHBAGO.PKBKGFGNFBL(BAEIAAKFLBN);
		MJCDNKLENED.Add(aEBDAGHBAGO);
	}

	private void NKNPPDLCFIP(Dictionary<uint, uint> EKMJMNDJLJF)
	{
		if (LLJHKLCNPBL == null)
		{
			return;
		}
		if (HFCOKKOADIJ is KIBBHKACAFD kIBBHKACAFD)
		{
			kIBBHKACAFD.AJGFBFODGPL(LLJHKLCNPBL.IHCHOJFOAAJ, EKMJMNDJLJF);
		}
		else if (HFCOKKOADIJ is DKNDONLGHBH dKNDONLGHBH)
		{
			dKNDONLGHBH.AJGFBFODGPL(LLJHKLCNPBL.IHCHOJFOAAJ, EKMJMNDJLJF);
		}
		else
		{
			if (HFCOKKOADIJ == null || !(HFCOKKOADIJ.LLJMDMEOLKJ != null))
			{
				return;
			}
			ReplaceableModel component = HFCOKKOADIJ.LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
			if (component != null)
			{
				foreach (KeyValuePair<uint, uint> item in EKMJMNDJLJF)
				{
					component.JJOOIEPLCCH(item.Key, item.Value);
				}
				component.BDOHFNHGIAF();
			}
			else
			{
				LoggerHelper.Error("UIStoreAppearancePartChangeItem OnClickItem ReplaceableModel == null.");
			}
		}
	}

	private void CFHIPHDPNFF(DKEPKGECFJH OIAPNLFMIFI)
	{
		PBJHPCDLICA.set_Item(OIAPNLFMIFI.KEMMIJMOFMM, OIAPNLFMIFI.KICKMLOIBBM);
		NKNPPDLCFIP(PBJHPCDLICA);
		FKHCAEOLGDE();
		POBNAFCILMB();
	}

	public void IFJBMKHLLPG()
	{
		if (LOCOPFKAMLB == null)
		{
			return;
		}
		switch (LOCOPFKAMLB.AIMJJMHHILE)
		{
		case GDIGKKFAEJP.BarrackHelper:
			Singleton<KPAPOJAFCEN>.Instance.EMDBMPGBOJC(BHADJBBLBDL, LLJHKLCNPBL.IHCHOJFOAAJ, (bool JEOBKKJDPFE) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Invalid comparison between Unknown and I
				if ((int)/*Error near IL_0005: Stack underflow*/ <= 252)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)(/*Error near IL_0006: Stack underflow*/ / /*Error near IL_0006: Stack underflow*/) < (nint)5)
				{
					/*Error: Invalid branch target*/;
				}
				if (-7558115264339544225L == 0L)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0018: Unknown opcode: 0xFC*/;
			});
			break;
		case GDIGKKFAEJP.LoungeModelManager:
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(BHADJBBLBDL.IHCHOJFOAAJ, (PAKFDMOIIFN EPCMFJADIGC) =>
			{
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
				HFCOKKOADIJ = Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM;
				BNLCJMMINOH();
			});
			break;
		case GDIGKKFAEJP.Display:
			Singleton<KPAPOJAFCEN>.Instance.EMDBMPGBOJC(BHADJBBLBDL, LLJHKLCNPBL.IHCHOJFOAAJ, (bool JEOBKKJDPFE) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Invalid comparison between Unknown and I
				if ((int)/*Error near IL_0005: Stack underflow*/ <= 252)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)(/*Error near IL_0006: Stack underflow*/ / /*Error near IL_0006: Stack underflow*/) < (nint)5)
				{
					/*Error: Invalid branch target*/;
				}
				if (-7558115264339544225L == 0L)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0018: Unknown opcode: 0xFC*/;
			});
			break;
		case GDIGKKFAEJP.Lobby:
			break;
		}
	}

	private void BAKJLBOOAIM(GameObject BPHHALPPCME)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (JOCFANOEAMP.interactable)
		{
			if (AKCJJJONIII == NJHFPGFPAGK.Save)
			{
				DNPHECICBGF();
			}
			else if (AKCJJJONIII == NJHFPGFPAGK.SaveAndBuy)
			{
				DNPHECICBGF();
				PLFNEDHPDIJ();
			}
			else if (AKCJJJONIII == NJHFPGFPAGK.OnlyBuy)
			{
				PLFNEDHPDIJ();
			}
		}
	}

	private void HDABJBHJGEN(bool GHKBODMCNCP)
	{
		ANPKMJGONPJ = GHKBODMCNCP;
		LuaBindingNew componentInChildren = DBHBFJCBPNJ.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		RectTransform aAKDAINNPBB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ImgSelet");
		Text text = componentInChildren.GMBACJEEACH<Text>("mText_TextName");
		aAKDAINNPBB.KJKHOEOBEPE(ANPKMJGONPJ);
		if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lobby)
		{
			text.text = HOMJKCMHFCE.OEFJKLGKDEC(802801);
		}
		else if (CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lounge)
		{
			text.text = HOMJKCMHFCE.OEFJKLGKDEC(802805);
		}
	}

	private void IEHOAIKNFKC()
	{
		FBPPKEACGKM.transform.KJKHOEOBEPE(KLPKCHIJIEK);
		KANJPLOIINH.interactable = !KLPKCHIJIEK;
		FENKPCEIIPP.transform.KJKHOEOBEPE(KLPKCHIJIEK);
		BAAOGGDMGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (KLPKCHIJIEK)
		{
			CBAFIBOBHBH.blocksRaycasts = false;
			KNLOEPNJDIK.SetTrigger("FadeOut");
			FENKPCEIIPP.SetTrigger("FadeIn");
			AGGIALNPPJD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
			FENKPCEIIPP.SetTrigger("FadeOut");
			AGGIALNPPJD.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	[CompilerGenerated]
	private void CBFLECOLHIM(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			LAIGNKKEJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802806));
		}
	}

	private void LMEEJILCIEE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF9*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1136u, JBGFNIKMEJL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1173u, JBGFNIKMEJL);
		BarrackHelper.JPDJAOLLJPE.MODICEEOPPK();
		KLPKCHIJIEK = false;
		PNKJILOMPJI = false;
		ENDEOFFDPLC = false;
		if ((bool)JOMIHBFNFNL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JOMIHBFNFNL);
		}
		if (Singleton<CBKFICBBIIB>.Instance.OAMNPJGAKCG && Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO != LLJHKLCNPBL.BJHIGAPDGBP)
		{
			BHADJBBLBDL.OLHGCOAIJDH(Singleton<CBKFICBBIIB>.Instance.DIDHCFCCOKO);
			Singleton<CBKFICBBIIB>.Instance.PANCDFPLDCL(DFGFJDHNCMG: false, null, 0u);
		}
		Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
		if (HFCOKKOADIJ != null && LOCOPFKAMLB.AIMJJMHHILE != GDIGKKFAEJP.Display)
		{
			LoggerHelper.Info("UIStoreAppearancePartChangePanel OnClose RevertDisplayCostumeParts");
			ODIDKEHKLLP();
		}
		else if (HFCOKKOADIJ != null && LOCOPFKAMLB.JEEHGBJMBAP)
		{
			LoggerHelper.Info("UIStoreAppearancePartChangePanel OnClose fromDialog");
			ODIDKEHKLLP();
			if (Singleton<KOOODOBOGBA>.Instance.NLHBNKALNLI(927) == null)
			{
				BarrackHelper.JNODPEICECO.PAAKLOJHMLO((uint)BHADJBBLBDL.IHCHOJFOAAJ);
			}
		}
		else if (HFCOKKOADIJ == null)
		{
			LoggerHelper.Error("UIStoreAppearancePartChangePanel OnClose RevertDisplayCostumeParts _gunModel == null.");
		}
		for (int i = 0; i < PDNEBBJGLFG.Count; i++)
		{
			PDNEBBJGLFG.get_Item(i).MHEEICBDOEE();
		}
		if (APMAENFCPAM != null)
		{
			APMAENFCPAM.MHEEICBDOEE();
			HELHANHEBCD.PNIJEOPHBEE();
		}
		KMFBFIEFJHC();
		Singleton<MessageSystemEx>.Instance.RemoveListener(31003u, HLHKHCOJAIO);
		BHADJBBLBDL.PIJGCJOHBDF(0u);
	}

	[CompilerGenerated]
	private void EDLBCPGBKLF(GameObject PJIBLJBPEAO)
	{
		if (MKFMPMFFOLA.interactable)
		{
			if (GJGOMNMNGCM() && AKCJJJONIII != NJHFPGFPAGK.None && LOCOPFKAMLB.IEAEBIJHOHE)
			{
				LPFMJMHJHCO(FOAMMAEEPHD: true);
			}
			else if (Singleton<CBKFICBBIIB>.Instance.OAMNPJGAKCG)
			{
				HAKHMKADMOO = 0f;
				Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
				Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
			}
			else
			{
				HAKHMKADMOO = 0f;
				Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
				Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
			}
		}
	}

	private void DMFKCELLHFO(GameObject ILBHDFODPJI)
	{
		EPDLGCKFPKD();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		PJOKPBJCEIJ.COJICCMNOAF(null);
		PJOKPBJCEIJ.INMBDPJFNHM(NMBFAHLNFFF: false);
	}

	private void EPDLGCKFPKD()
	{
		if (!KLPKCHIJIEK)
		{
			KLPKCHIJIEK = true;
			BarrackHelper.JPDJAOLLJPE.JGILMGLBKIK(HBEMDBMDAOB: true);
			Singleton<KOOODOBOGBA>.Instance.BANBOOHPDGP.PointerDownHandler = (PointerEventData d) =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xE6*/;
			};
			PJOKPBJCEIJ.INMBDPJFNHM(NMBFAHLNFFF: false);
			Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.CGCJAJOBDBP();
			BarrackHelper.JPDJAOLLJPE.AAKMHEKKGKH(DOPNDNCHIAB: true);
			IEHOAIKNFKC();
		}
	}

	private void ADFPHGCEOIA(IINIOMANNOH BAEIAAKFLBN)
	{
		KNMELKHLFEA kNMELKHLFEA = new KNMELKHLFEA(OJGOFNGKIMF.JBJILGPFMHJ());
		kNMELKHLFEA.PKBKGFGNFBL(BAEIAAKFLBN);
		OKEDOONGAHA.Add(kNMELKHLFEA);
	}

	private void APELJKBLLED()
	{
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(LLJHKLCNPBL.BJHIGAPDGBP);
		if (dataById == null)
		{
			LoggerHelper.Error($"UIStoreAppearancePartChangePanel partsTypeListData == null clothId: {LLJHKLCNPBL.BJHIGAPDGBP}");
			return;
		}
		List<uint> list = dataById.LGEEEPBGCFA.ToList();
		foreach (uint item in list)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(num));
			DKEPKGECFJH dKEPKGECFJH = null;
			if (num < PDNEBBJGLFG.Count)
			{
				dKEPKGECFJH = PDNEBBJGLFG.get_Item(num);
			}
			else
			{
				dKEPKGECFJH = new DKEPKGECFJH(transform2);
				PDNEBBJGLFG.Add(dKEPKGECFJH);
			}
			dKEPKGECFJH.PKBKGFGNFBL(new DKEPKGECFJH.EMBNGMEBMNF(item, null, GJGOMNMNGCM(), FCLPMEDGOKP, CCIIGMJOGJB, MJDKIGLPFCL.get_Item(item), LLJHKLCNPBL), LOCOPFKAMLB.AIMJJMHHILE == GDIGKKFAEJP.Display);
			dKEPKGECFJH.BIAOPJMJOEO(CFHIPHDPNFF);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
		bool flag = false;
		foreach (uint item2 in list)
		{
			foreach (uint item3 in LKPKEOCIFAI.DCCJMOKCKND.GetDataById(item2).IHGOFJFEELA)
			{
				if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item3).HPCJHAGGGNI == 1)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		HCLKAEMHKOC.KJKHOEOBEPE(flag && CCIIGMJOGJB == ReplaceableModel.JGNODIPFEKB.Lounge);
	}

	[CompilerGenerated]
	private void LDDHCCFNIDL(bool JEOBKKJDPFE)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I
		if ((int)/*Error near IL_0005: Stack underflow*/ <= 252)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)(/*Error near IL_0006: Stack underflow*/ / /*Error near IL_0006: Stack underflow*/) < (nint)5)
		{
			/*Error: Invalid branch target*/;
		}
		if (-7558115264339544225L == 0L)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0018: Unknown opcode: 0xFC*/;
	}

	public void KEFGOKLANDL(int JFDBEBMJNEE)
	{
		if (NAOBNCFFJJN.ContainsKey(JFDBEBMJNEE))
		{
			NAOBNCFFJJN.get_Item(JFDBEBMJNEE).OFCHJEBIIKP();
			NAOBNCFFJJN.Remove(JFDBEBMJNEE);
		}
	}

	private void FOOKPONNEOM()
	{
		foreach (DKEPKGECFJH item in PDNEBBJGLFG)
		{
			if (item.IIOABMACGMK.gameObject.activeSelf)
			{
				item.LPLBCCPPDCB(MJDKIGLPFCL);
				item.NBHDKLKGGIJ();
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.ENMNOLDJGGF(HIKFNKLCDCO);
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.FBPEIJJDBHN(CNLCECPDPBF);
		BarrackHelper.JPDJAOLLJPE.BKLNOBHICGJ();
		PJOKPBJCEIJ.COJICCMNOAF(DMFKCELLHFO);
		IFJBMKHLLPG();
	}

	private bool JOOFBDNBCEG(uint LBDGPDDJFGL, out PCMAAENBGJJ BAEIAAKFLBN)
	{
		BAEIAAKFLBN = null;
		JNAOBLNEBGH dataById = LKPKEOCIFAI.ANEIHENDENE.GetDataById(LBDGPDDJFGL, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (BAEIAAKFLBN != null && BAEIAAKFLBN.IHCHOJFOAAJ < dataById.BJHIGAPDGBP[i])
			{
				continue;
			}
			PCMAAENBGJJ dataById2 = LKPKEOCIFAI.KNNCKCBECIO.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.MACDBCOMCLN <= num && dataById2.LKHOJFPFBAF >= num)
			{
				KHLHEMECDPM lIBJHDKCLGM = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(dataById2.EEONJILHNMF).NDNLKANMBJF();
				if (Singleton<OILGONAIODM>.Instance.KLIOFJIOKHK(lIBJHDKCLGM))
				{
					BAEIAAKFLBN = dataById2;
				}
			}
		}
		return BAEIAAKFLBN != null;
	}
}
