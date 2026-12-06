using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Battle.BattleDebug;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHFAKGOKKJE : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	private class GEDCHPFNDJL
	{
		private Toggle BNPBMFCMPDL;

		private Text BFMLOLHOLPC;

		public GameObject LLJMDMEOLKJ;

		public Toggle.ToggleEvent MMCHBFKHKHF => BNPBMFCMPDL.onValueChanged;

		public void BGEOHDGJPOC()
		{
			UnityEngine.Object.Destroy(LLJMDMEOLKJ);
		}

		public void DCPKOOEEGKP(string CBJNHMPKKCN)
		{
			BFMLOLHOLPC.text = CBJNHMPKKCN;
		}

		public GEDCHPFNDJL(GameObject IIHMKDNGOAA)
		{
			LLJMDMEOLKJ = IIHMKDNGOAA;
			BNPBMFCMPDL = IIHMKDNGOAA.transform.GetComponent<Toggle>();
			BFMLOLHOLPC = IIHMKDNGOAA.transform.Find("Text").GetComponent<Text>();
		}

		public void GGKJCGLJEKO(bool JNFINIOCLBP)
		{
			BNPBMFCMPDL.isOn = JNFINIOCLBP;
		}
	}

	private class NFFDONNPGDH
	{
		public long IEBJBCIMBDM;

		public long MCGAGLHLLPG;

		public string HEAKDELLBPK;

		public GameObject LLJMDMEOLKJ;

		public Button IGFOELMFLOP;

		public Text EFAOABPGIJN;

		public NFFDONNPGDH()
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

	private class FAILIBACMGL
	{
		public uint LCGJGHODNLB;

		public string HEAKDELLBPK;

		public GameObject LLJMDMEOLKJ;

		public Button IGFOELMFLOP;

		public Text EFAOABPGIJN;

		public FAILIBACMGL()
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
	private sealed class GOGBMGGKFEB
	{
		public IHFAKGOKKJE _003C_003E4__this;

		public Transform pptPanel;

		internal void CGAPBANLOCM()
		{
			pptPanel.gameObject.SetActive(value: true);
		}

		internal Button PAOJOIPNJKM(string elementPath, UnityAction action)
		{
			Button button = BJELBPNBMGF.HFDJAMHIMAA<Button>(_003C_003E4__this.KMJIHGABOMM, elementPath);
			button.onClick.AddListener(action);
			_003C_003E4__this.NFGFPBEAOAE.Add(button.onClick);
			return button;
		}

		public GOGBMGGKFEB()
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
	private sealed class ILHLJNBLGNL
	{
		public Transform pptPanel;

		internal void NFFNHIALPMK()
		{
			pptPanel.gameObject.SetActive(value: false);
		}

		internal void GKACCJGNFIO()
		{
			if (!uint.TryParse(BJELBPNBMGF.HFDJAMHIMAA<InputField>(pptPanel, "InputField").text, out var result))
			{
				PDOCNHDPILG.DLPJCGHFIBL("输入是一个不合法数字");
				return;
			}
			uint num = 0u;
			foreach (KeyValuePair<long, GEDOJPFMCMG> item in Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OLIDDNBAMOL)
			{
				if (item.Value.MCGAGLHLLPG == result)
				{
					num = item.Value.BHHDFGNPJGE.GPNEDNDNELJ;
					break;
				}
			}
			if (num == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL("未在战场上找到对应单位");
				return;
			}
			CEALONIEDHP.EEKJKILBNNE eEKJKILBNNE = new CEALONIEDHP.EEKJKILBNNE
			{
				MHNLDBNECHC = result,
				HBHJPAJAFIH = num
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UINewEnemyShowPanel, eEKJKILBNNE, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}

		public ILHLJNBLGNL()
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
	private sealed class CJOJBBKKEHM
	{
		public long capturedRoleId;

		public NFFDONNPGDH capturedItem;

		public IHFAKGOKKJE _003C_003E4__this;

		internal void GJEKAIEJIBP()
		{
			_003C_003E4__this.NGCKLLEBIOF = capturedRoleId;
			if (_003C_003E4__this.NEPJGAHINGD != null)
			{
				_003C_003E4__this.NEPJGAHINGD.text = "已选:" + capturedItem.HEAKDELLBPK;
			}
			foreach (NFFDONNPGDH item in _003C_003E4__this.KOKKBOOGMAK)
			{
				item.EFAOABPGIJN.color = Color.white;
			}
			capturedItem.EFAOABPGIJN.color = Color.green;
			_003C_003E4__this.IINNCIEKELB(capturedRoleId);
		}

		public CJOJBBKKEHM()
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
	private sealed class HOMCIHJKGLE
	{
		public uint capturedClothesId;

		public FAILIBACMGL capturedItem;

		public IHFAKGOKKJE _003C_003E4__this;

		public HOMCIHJKGLE()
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

		internal void JKCPBCCKKFP()
		{
			_003C_003E4__this.JLDPIPFEJNK = capturedClothesId;
			if (_003C_003E4__this.KJPHKKGAMEF != null)
			{
				_003C_003E4__this.KJPHKKGAMEF.text = "已选:" + capturedItem.HEAKDELLBPK;
			}
			foreach (FAILIBACMGL item in _003C_003E4__this.FMDKGDCAHDH)
			{
				item.EFAOABPGIJN.color = Color.white;
			}
			capturedItem.EFAOABPGIJN.color = Color.green;
		}
	}

	private Color AEGBDPPNNHC = Color.gray;

	private Color FNCMKBMAKIG = Color.white;

	private bool KEHGKJBCPAJ = true;

	private bool GHEMPMFMMEK = true;

	private bool PLGIAKBCLBG = true;

	private bool BIFFBEPKDDC = true;

	private bool HBJIIKBFKIE = true;

	private bool HPFGMPEDPMK = true;

	private bool EGCICBMJAOO;

	private bool JILOAEFBFFD = true;

	private Button CBOHGLKACJM;

	private Button GCMILFIEOHI;

	private Button CIEIABFLCMJ;

	private Button EHLIFKLIKNC;

	private Button BFOPMCIOFJF;

	private Button HOGPJIEKCKK;

	private Button DEHGFDJKFOF;

	private Transform FMAKDFMFJKC;

	private Transform JEEBPGMPEKB;

	private readonly List<GEDCHPFNDJL> KGICKKOGBPL = new List<GEDCHPFNDJL>();

	private Transform HPEEIENABCJ;

	private readonly List<UnityEvent> NFGFPBEAOAE = new List<UnityEvent>();

	private Text IMNAIJOGEDB;

	private Toggle FKOFIMNHEGE;

	private BCMKGLHLGKM DDPGPAKIGBP;

	private InputField GNEHNPBNNHM;

	private readonly List<GameObject> CJFBPENDNOP = new List<GameObject>();

	private BBADBMDNGAC DLEGCANEHCB;

	private GameObject KEFOKMKKOGF;

	private Transform NECMEMFFNDF;

	private Transform GAKOHLDCEIM;

	private long NGCKLLEBIOF;

	private uint JLDPIPFEJNK;

	private readonly List<NFFDONNPGDH> KOKKBOOGMAK = new List<NFFDONNPGDH>();

	private readonly List<FAILIBACMGL> FMDKGDCAHDH = new List<FAILIBACMGL>();

	private Text NEPJGAHINGD;

	private Text KJPHKKGAMEF;

	private Button NIOBIJPAMHK;

	private const uint KOEODIBIEKE = 204000093u;

	private void JLBEHMFIKCM()
	{
		CABDKIHGEDP.PBLDDKKHKEJ = !CABDKIHGEDP.PBLDDKKHKEJ;
		Singleton<MessageSystemEx>.Instance.SendMessage(230008u, CABDKIHGEDP.PBLDDKKHKEJ);
		if (CABDKIHGEDP.PBLDDKKHKEJ)
		{
			PDOCNHDPILG.DLPJCGHFIBL("开启 敌方不动");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("关闭 敌方不动");
		}
		OHDIONDGIDA();
	}

	private void OMJFOHGNPCG()
	{
		if (KEHGKJBCPAJ)
		{
			KEHGKJBCPAJ = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(230001u, this);
			PDOCNHDPILG.DLPJCGHFIBL("执行消灭所有敌方人形命令！");
			BCDGHLAAEMO();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("无效的重复点击！");
		}
	}

	private void NKBDAIPFEHA()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(230007u, 90000026L, 0);
		PDOCNHDPILG.DLPJCGHFIBL("已加100刀魂技能量");
	}

	public IHFAKGOKKJE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void JPHLLLGHJCF()
	{
		if (HBJIIKBFKIE)
		{
			HBJIIKBFKIE = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(230004u, this);
			PDOCNHDPILG.DLPJCGHFIBL("执行游戏直接失败命令！");
			BCDGHLAAEMO();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("无效的重复点击！");
		}
	}

	private void CLKGDNFMIEO()
	{
		foreach (UnityEvent item in NFGFPBEAOAE)
		{
			item.RemoveAllListeners();
		}
		NFGFPBEAOAE.Clear();
	}

	private void LFMJOCABIBK()
	{
		//IL_003a: Invalid comparison between Unknown and I
		_ = 4;
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error near IL_0005: Unknown opcode: 0x24*/;
		}
		if ((nint)/*Error near IL_003f: Stack underflow*/ > (nint)checked((nuint)(short)/*Error near IL_0039: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_003f: Unknown opcode: 0xB2*/;
	}

	private void IFENGPGJNOG()
	{
		CIEIABFLCMJ.transform.Find("On").KJKHOEOBEPE(EGCICBMJAOO);
	}

	private void IIHLBLHOALE()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(230016u);
		PDOCNHDPILG.DLPJCGHFIBL("重置随机种子到0");
	}

	private void DEAFHFDMLCF()
	{
		foreach (NFFDONNPGDH item in KOKKBOOGMAK)
		{
			UnityEngine.Object.Destroy(item.LLJMDMEOLKJ);
		}
		KOKKBOOGMAK.Clear();
		NECMEMFFNDF.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 0f);
		if (Singleton<OGNDAJIEOHA>.Instance == null || Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI == null)
		{
			return;
		}
		IReadOnlyDictionary<long, GEDOJPFMCMG> readOnlyDictionary = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OLIDDNBAMOL;
		float num = 50f;
		int num2 = 0;
		foreach (KeyValuePair<long, GEDOJPFMCMG> item2 in readOnlyDictionary)
		{
			if (!(item2.Value is IMIPKEGHHMP { LADOMFNPHAO: false } iMIPKEGHHMP) || iMIPKEGHHMP.HPMLIOLJFFH != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
			{
				continue;
			}
			CJOJBBKKEHM CS_0024_003C_003E8__locals12 = new CJOJBBKKEHM();
			CS_0024_003C_003E8__locals12._003C_003E4__this = this;
			NFFDONNPGDH nFFDONNPGDH = new NFFDONNPGDH();
			nFFDONNPGDH.IEBJBCIMBDM = iMIPKEGHHMP.GPNEDNDNELJ;
			nFFDONNPGDH.MCGAGLHLLPG = iMIPKEGHHMP.MCGAGLHLLPG;
			nFFDONNPGDH.HEAKDELLBPK = $"{iMIPKEGHHMP.BOJNNPENBGF.HEAKDELLBPK}({iMIPKEGHHMP.MCGAGLHLLPG})";
			nFFDONNPGDH.LLJMDMEOLKJ = UnityEngine.Object.Instantiate(EHLIFKLIKNC.gameObject, NECMEMFFNDF);
			nFFDONNPGDH.LLJMDMEOLKJ.name = "RoleItem_" + num2;
			nFFDONNPGDH.LLJMDMEOLKJ.transform.Find("Text").GetComponent<Text>().text = nFFDONNPGDH.HEAKDELLBPK;
			nFFDONNPGDH.IGFOELMFLOP = nFFDONNPGDH.LLJMDMEOLKJ.GetComponent<Button>();
			nFFDONNPGDH.EFAOABPGIJN = nFFDONNPGDH.LLJMDMEOLKJ.transform.Find("Text").GetComponent<Text>();
			CS_0024_003C_003E8__locals12.capturedRoleId = iMIPKEGHHMP.GPNEDNDNELJ;
			CS_0024_003C_003E8__locals12.capturedItem = nFFDONNPGDH;
			nFFDONNPGDH.IGFOELMFLOP.onClick.RemoveAllListeners();
			nFFDONNPGDH.IGFOELMFLOP.onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.NGCKLLEBIOF = CS_0024_003C_003E8__locals12.capturedRoleId;
				if (CS_0024_003C_003E8__locals12._003C_003E4__this.NEPJGAHINGD != null)
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.NEPJGAHINGD.text = "已选:" + CS_0024_003C_003E8__locals12.capturedItem.HEAKDELLBPK;
				}
				foreach (NFFDONNPGDH item3 in CS_0024_003C_003E8__locals12._003C_003E4__this.KOKKBOOGMAK)
				{
					item3.EFAOABPGIJN.color = Color.white;
				}
				CS_0024_003C_003E8__locals12.capturedItem.EFAOABPGIJN.color = Color.green;
				CS_0024_003C_003E8__locals12._003C_003E4__this.IINNCIEKELB(CS_0024_003C_003E8__locals12.capturedRoleId);
			});
			NFGFPBEAOAE.Add(nFFDONNPGDH.IGFOELMFLOP.onClick);
			RectTransform component = nFFDONNPGDH.LLJMDMEOLKJ.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 1f);
			component.anchorMax = new Vector2(1f, 1f);
			component.pivot = new Vector2(0.5f, 1f);
			component.sizeDelta = new Vector2(-10f, num - 4f);
			component.anchoredPosition = new Vector2(0f, (float)(-num2) * num - 2f);
			KOKKBOOGMAK.Add(nFFDONNPGDH);
			num2++;
		}
		float y = (float)num2 * num;
		NECMEMFFNDF.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, y);
		if (num2 == 0 && NEPJGAHINGD != null)
		{
			NEPJGAHINGD.text = "未找到可用的我方人形";
		}
	}

	private void GAMMBCCNIAG(Transform BOANHPFBMAK)
	{
		ILHLJNBLGNL CS_0024_003C_003E8__locals5 = new ILHLJNBLGNL();
		CS_0024_003C_003E8__locals5.pptPanel = BOANHPFBMAK;
		Button button = BJELBPNBMGF.HFDJAMHIMAA<Button>(CS_0024_003C_003E8__locals5.pptPanel, "CloseBtn");
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals5.pptPanel.gameObject.SetActive(value: false);
		});
		Button button2 = BJELBPNBMGF.HFDJAMHIMAA<Button>(CS_0024_003C_003E8__locals5.pptPanel, "ResponseBtn");
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(() =>
		{
			if (!uint.TryParse(BJELBPNBMGF.HFDJAMHIMAA<InputField>(CS_0024_003C_003E8__locals5.pptPanel, "InputField").text, out var result))
			{
				PDOCNHDPILG.DLPJCGHFIBL("输入是一个不合法数字");
			}
			else
			{
				uint num = 0u;
				foreach (KeyValuePair<long, GEDOJPFMCMG> item in Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OLIDDNBAMOL)
				{
					if (item.Value.MCGAGLHLLPG == result)
					{
						num = item.Value.BHHDFGNPJGE.GPNEDNDNELJ;
						break;
					}
				}
				if (num == 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL("未在战场上找到对应单位");
				}
				else
				{
					CEALONIEDHP.EEKJKILBNNE eEKJKILBNNE = new CEALONIEDHP.EEKJKILBNNE
					{
						MHNLDBNECHC = result,
						HBHJPAJAFIH = num
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UINewEnemyShowPanel, eEKJKILBNNE, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
			}
		});
	}

	private void EOHFFBBMBAI()
	{
		if (DLEGCANEHCB != null && DLEGCANEHCB.CPFDFBDLDFF)
		{
			DLEGCANEHCB.ENGADFKMDHK();
			return;
		}
		if (DLEGCANEHCB == null)
		{
			DLEGCANEHCB = new BBADBMDNGAC(KMJIHGABOMM);
		}
		DLEGCANEHCB.PGGIPMNNIKI();
	}

	protected override void FAGHHFMMNLH()
	{
		GOGBMGGKFEB CS_0024_003C_003E8__locals23 = new GOGBMGGKFEB();
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		HPEEIENABCJ = KMJIHGABOMM.Find("UI_Obj_GM");
		CLKGDNFMIEO();
		CBOHGLKACJM = CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_OrderIgnoreEnemyTurn", JLBEHMFIKCM);
		OHDIONDGIDA();
		GNEHNPBNNHM = BJELBPNBMGF.HFDJAMHIMAA<InputField>(KMJIHGABOMM, "UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Support/InputField");
		CIEIABFLCMJ = CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_CameraDebugMode", DJBNBAEHDKO);
		IFENGPGJNOG();
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/UI_Btn_Close", MIJLHLPJHGP);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_OrderClearEnemy", OMJFOHGNPCG);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_ReturnBack", IFBBFGLBFJC);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_OrderClearAlly", JDJNJIAJMAN);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_OrderDirectWin", ENKLJKBEONL);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_OrderDirectLose", JPHLLLGHJCF);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_OrderDirectOver", AOBDODFMOIE);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_OrderReturnMain", ENBFGDMEFMJ);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/UI_Btn_AddPresetRole/Button", EOPBLDNBGCF);
		GCMILFIEOHI = CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_OrderEnemyCommand", LFMJOCABIBK);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_DebugStageInfo", DABLFMJBODN);
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_CombatReporter", () =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(9000001u, null);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(3, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		});
		BFOPMCIOFJF = CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Level", JLHJKOLKOPB);
		EHLIFKLIKNC = CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", HDBPNFNHLEG);
		HOGPJIEKCKK = CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_AudioDebug", () =>
		{
			DebugCenter.Instance.AudioDebugger = !DebugCenter.Instance.AudioDebugger;
		});
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", CILLHEDJEDN, "GM皮肤更换");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", KNMNMJJFJMI, "跳过支援演出");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", LCGCACCPIAB, "开启副战场单位卸载");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", IIHLBLHOALE, "重置随机种子");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", DGFMAKNHHGA, "加满支援小队能量");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", NKBDAIPFEHA, "加100刀魂技能量");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", ADDLEDMGGIJ, "清除支援技能CD");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", JPNFPPHGLPO, "支援小队无限攻击-开");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", LOKBDBJODEI, "支援小队无限攻击-关");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", CGMKLGHKCLM, "食物Buff GM面板");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", EOHFFBBMBAI, "预部署设置支援小队");
		PMJAJIPCCCO("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Neutral", NEOBPDNMGOE, "GM击杀-我方选中");
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_Support", GJOCMDPOENB);
		DDPGPAKIGBP = new BCMKGLHLGKM();
		DDPGPAKIGBP.FAGHHFMMNLH(KMJIHGABOMM.Find("UIAddBuff").gameObject);
		CS_0024_003C_003E8__locals23.pptPanel = KMJIHGABOMM.Find("ExtraShowPanel/ShowPPtPanel");
		CS_0024_003C_003E8__locals23.PAOJOIPNJKM("UI_Obj_GM/FixedGM/Viewport/Content/UI_Btn_ShowPPT", () =>
		{
			CS_0024_003C_003E8__locals23.pptPanel.gameObject.SetActive(value: true);
		});
		GAMMBCCNIAG(CS_0024_003C_003E8__locals23.pptPanel);
		FMAKDFMFJKC = KMJIHGABOMM.Find("UI_Obj_GM/UI_GunSkill/Viewport/Content");
		JEEBPGMPEKB = FMAKDFMFJKC.Find("Item");
		GFGFPGJDPBP();
		IMNAIJOGEDB = BJELBPNBMGF.HFDJAMHIMAA<Text>(KMJIHGABOMM, "UI_Obj_GM/UI_Btn_AddPresetRole/Text");
		FKOFIMNHEGE = BJELBPNBMGF.HFDJAMHIMAA<Toggle>(KMJIHGABOMM, "UI_Obj_GM/UI_Btn_AddPresetRole/Toggle");
		FKOFIMNHEGE?.onValueChanged.RemoveAllListeners();
		FKOFIMNHEGE?.onValueChanged.AddListener(AIEOCKJLGIE);
		Singleton<MessageSystemEx>.Instance.SendMessage(230013u, FKOFIMNHEGE?.isOn);
	}

	private void JDJNJIAJMAN()
	{
		if (PLGIAKBCLBG)
		{
			PLGIAKBCLBG = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(230002u, this);
			PDOCNHDPILG.DLPJCGHFIBL("执行消灭所有我方人形命令！");
			BCDGHLAAEMO();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("无效的重复点击！");
		}
	}

	private unsafe void ENBFGDMEFMJ()
	{
		//IL_0002: Invalid comparison between Unknown and I8
		if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void NEOBPDNMGOE()
	{
		if (!(Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI is HCMEGELGGDA hCMEGELGGDA))
		{
			PDOCNHDPILG.DLPJCGHFIBL("没有选中的我方角色，先点击场上单位！");
			return;
		}
		if (hCMEGELGGDA.LADOMFNPHAO)
		{
			PDOCNHDPILG.DLPJCGHFIBL($"角色{hCMEGELGGDA.HCDICJNFFIK}({hCMEGELGGDA.GPNEDNDNELJ})已阵亡！");
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(230011u, hCMEGELGGDA.GPNEDNDNELJ, new Tuple<uint, List<long>>(204000093u, new List<long> { hCMEGELGGDA.GPNEDNDNELJ }));
		PDOCNHDPILG.DLPJCGHFIBL($"GM击杀我方角色：{hCMEGELGGDA.HCDICJNFFIK}({hCMEGELGGDA.GPNEDNDNELJ})");
		BCDGHLAAEMO();
	}

	private void ADDLEDMGGIJ()
	{
		if (Singleton<OGNDAJIEOHA>.Instance?.APKALADMIMI is DKEDLAFMGNI dKEDLAFMGNI)
		{
			dKEDLAFMGNI.BHNKOJCMPJJ();
			PDOCNHDPILG.DLPJCGHFIBL("已清除支援技能CD");
		}
	}

	private void KHJBFBCPMOL(GameObject OIAPNLFMIFI)
	{
		int paramIndex = OIAPNLFMIFI.GetComponent<EventTriggerListener>().paramIndex;
		CABDKIHGEDP.GNJFNOOHDEH.get_Item(paramIndex).GGKJCGLJEKO();
		if (CABDKIHGEDP.GNJFNOOHDEH.get_Item(paramIndex).CMIJCFHPPEM != 0L)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BFNMHCFDELN != JNPLIJFMHMB.eEmbattle)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(230007u, CABDKIHGEDP.GNJFNOOHDEH.get_Item(paramIndex).CMIJCFHPPEM, CABDKIHGEDP.GNJFNOOHDEH.get_Item(paramIndex).JHFANBOIACB);
			}
			PDOCNHDPILG.DLPJCGHFIBL("[GMSKILL] :" + (CABDKIHGEDP.GNJFNOOHDEH.get_Item(paramIndex).JNFINIOCLBP ? "开启：" : " 关闭：") + CABDKIHGEDP.GNJFNOOHDEH.get_Item(paramIndex).BFMLOLHOLPC);
			KGICKKOGBPL.get_Item(paramIndex).GGKJCGLJEKO(CABDKIHGEDP.GNJFNOOHDEH.get_Item(paramIndex).JNFINIOCLBP);
		}
	}

	private void ENKLJKBEONL()
	{
		if (BIFFBEPKDDC)
		{
			BIFFBEPKDDC = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(230003u, this);
			PDOCNHDPILG.DLPJCGHFIBL("执行游戏直接胜利命令！");
			BCDGHLAAEMO();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("无效的重复点击！");
		}
	}

	private void MIJLHLPJHGP()
	{
		//IL_001c: Invalid comparison between Unknown and I
		//IL_002e: Invalid comparison between Unknown and Obj
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] == null)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/] = (int)/*Error near IL_000e: Stack underflow*/;
		if ((int)/*Error near IL_0013: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001a: Stack underflow*/ <= /*Error near IL_001a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0021: Stack underflow*/ == (nint)((IntPtr[])/*Error near IL_001c: Stack underflow*/)[checked((byte)/*Error near IL_001b: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0023: Stack underflow*/ >= /*Error near IL_0023: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0028: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002d: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		object obj = ((object[])/*Error near IL_002e: Stack underflow*/)[/*Error near IL_002e: Stack underflow*/];
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0030: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0031: Read out of bounds.*/;
	}

	private void GFGFPGJDPBP()
	{
		if (CABDKIHGEDP.GNJFNOOHDEH.Count == 0)
		{
			string[] array = LKPKEOCIFAI.CJBBBNEDPJE.KAPFIDEEDFF.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			string[] array2 = LKPKEOCIFAI.CJBBBNEDPJE.ILMGFMHPPFI.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			string[] array3 = LKPKEOCIFAI.CJBBBNEDPJE.KNLNGHINICO.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array4 = array[i].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				string[] array5 = array2[i].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				JJMENIANCBO jJMENIANCBO = new JJMENIANCBO
				{
					ICDKPHGHIJH = long.Parse(array4[0]),
					AAPCKKMEMEM = (string.IsNullOrEmpty(array5[0]) ? 0 : long.Parse(array5[0])),
					CEJIDMDMABG = ((array4.Length > 1) ? int.Parse(array4[1]) : 0),
					LMEEIEBPKJE = ((array5.Length > 1) ? int.Parse(array5[1]) : 0),
					BFMLOLHOLPC = array3[i]
				};
				OGIJOBHFNHI(jJMENIANCBO, i);
				CABDKIHGEDP.GNJFNOOHDEH.Add(jJMENIANCBO);
			}
		}
		else
		{
			for (int j = 0; j < CABDKIHGEDP.GNJFNOOHDEH.Count; j++)
			{
				OGIJOBHFNHI(CABDKIHGEDP.GNJFNOOHDEH.get_Item(j), j);
			}
		}
	}

	private void KNMNMJJFJMI()
	{
		CABDKIHGEDP.JKECDBAFNPA = !CABDKIHGEDP.JKECDBAFNPA;
		if (CABDKIHGEDP.JKECDBAFNPA)
		{
			PDOCNHDPILG.DLPJCGHFIBL("关闭支援单位演出");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("开启支援单位演出");
		}
	}

	private void JCCKAKFKBLC()
	{
		if (NGCKLLEBIOF == 0L)
		{
			PDOCNHDPILG.DLPJCGHFIBL("请先选择要换肤的人形");
		}
		else if (JLDPIPFEJNK == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL("请先选择要应用的皮肤");
		}
		else
		{
			NPBPKHFJBGI(NGCKLLEBIOF, JLDPIPFEJNK);
		}
	}

	private void HDBPNFNHLEG()
	{
		CABDKIHGEDP.AINKDHJGCON = !CABDKIHGEDP.AINKDHJGCON;
		Singleton<OGNDAJIEOHA>.Instance.JEPIDOGOOKG(StageSide.Player3, !CABDKIHGEDP.AINKDHJGCON);
		Singleton<OGNDAJIEOHA>.Instance.JEPIDOGOOKG(StageSide.Player4, !CABDKIHGEDP.AINKDHJGCON);
		Singleton<MessageSystemEx>.Instance.SendMessage(230010u, StageSide.Player3, !CABDKIHGEDP.AINKDHJGCON);
		Singleton<MessageSystemEx>.Instance.SendMessage(230010u, StageSide.Player4, !CABDKIHGEDP.AINKDHJGCON);
		if (CABDKIHGEDP.AINKDHJGCON)
		{
			PDOCNHDPILG.DLPJCGHFIBL("开启控制中立单位");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("关闭控制中立单位");
		}
		EHLIFKLIKNC.targetGraphic.color = (CABDKIHGEDP.AINKDHJGCON ? AEGBDPPNNHC : FNCMKBMAKIG);
	}

	private void EOPBLDNBGCF()
	{
		if (!(IMNAIJOGEDB != null))
		{
			return;
		}
		if (int.TryParse(IMNAIJOGEDB.text, out var result))
		{
			if (LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(result, ignoreEmpty: true) == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL("找不到预设人形id:" + result);
				return;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(230012u, result);
			PDOCNHDPILG.DLPJCGHFIBL("战前添加预设人形成功");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("id输入错误！");
		}
	}

	private void CILLHEDJEDN()
	{
		if (KEFOKMKKOGF != null && KEFOKMKKOGF.activeSelf)
		{
			FKILHNIEHKA();
		}
		else
		{
			JBAPLFGNKFB();
		}
	}

	private void DABLFMJBODN()
	{
		IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
		LoggerHelper.Error(string.Concat(string.Concat(string.Concat("stage信息:\n" + $"id      :{lOADBBADNNB.JPAPDACHEFJ.BJHIGAPDGBP}\n", $"chapter :{lOADBBADNNB.JPAPDACHEFJ.DDEBGGPJONC}\n"), "name    :", lOADBBADNNB.JPAPDACHEFJ.LOFOELMBDBM.EFBNCCHMFCE, "\n"), $"type    :{lOADBBADNNB.JPAPDACHEFJ.PAPJDGEPNMB}\n"));
		MethodInfo method = typeof(OGNDAJIEOHA).GetMethod("GetLogicService", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (method == null)
		{
			Debug.LogError("Could not find GetLogicService method");
			return;
		}
		Type type = null;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			type = assemblies[i].GetType("LevelTriggerSystem", throwOnError: false, ignoreCase: true);
			if (type != null)
			{
				break;
			}
		}
		if (type == null)
		{
			Debug.LogError("Could not find LevelTriggerSystem type");
			return;
		}
		object obj = method.MakeGenericMethod(type).Invoke(Singleton<OGNDAJIEOHA>.Instance, null);
		obj.GetType().GetMethod("LogEnemySpawnInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.Invoke(obj, null);
	}

	private void LCGCACCPIAB()
	{
		CABDKIHGEDP.HEFNOEADMCG = !CABDKIHGEDP.HEFNOEADMCG;
		if (CABDKIHGEDP.HEFNOEADMCG)
		{
			PDOCNHDPILG.DLPJCGHFIBL("开启副战场切主战场单位卸载");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("关闭副战场切主战场单位卸载");
		}
	}

	private void IFBBFGLBFJC()
	{
		Singleton<OGNDAJIEOHA>.Instance.HFJHMFAIAAE(99);
		Singleton<MessageSystemEx>.Instance.SendMessage(101195u, null);
		PDOCNHDPILG.DLPJCGHFIBL("加99次悔棋");
	}

	private void NPBPKHFJBGI(long MGCHOMNCHKJ, uint JACONMNICNN)
	{
		if (!(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI is OIALCHEEDKB oIALCHEEDKB))
		{
			PDOCNHDPILG.DLPJCGHFIBL("获取SceneObjManager失败");
			return;
		}
		if (!(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(MGCHOMNCHKJ) is IMIPKEGHHMP iMIPKEGHHMP))
		{
			PDOCNHDPILG.DLPJCGHFIBL("未找到对应人形");
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN, ignoreEmpty: true);
		if (dataById == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL("皮肤数据不存在:" + JACONMNICNN);
			return;
		}
		iMIPKEGHHMP.PIJKJHIFNKA(JACONMNICNN);
		IMIPKEGHHMP.MMLANJCHILJ.set_Item(MGCHOMNCHKJ, JACONMNICNN);
		iMIPKEGHHMP.GENJAPLEAPK();
		DPAAPGDMIKK jADDBLEJOEA = iMIPKEGHHMP.EBIOPCOGKMC.KANONCMHDLH();
		StageSide stageSide = Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB;
		int mOOIAKONNFG = ((iMIPKEGHHMP.HPMLIOLJFFH == stageSide) ? KBEBLHEANKM.HFBHJCMDEBI : KBEBLHEANKM.EKCHDEJJGGA);
		EDAIMMMNBCO eDAIMMMNBCO = oIALCHEEDKB.ALNNMLLBAKD(NGCFMHOJJAH: new LOFAFFKBFAG(OIKBOGPMPMI: true, DEDMOHPPFOD: false, BINGCINBMBG: false), IOJPEFJHEJM: iMIPKEGHHMP, LDFJDCILJAC: iMIPKEGHHMP.MPFHIJHNEIP, MFEDIPDEJIO: iMIPKEGHHMP.GEHDGIPELJC, BIHKLBCJIJH: iMIPKEGHHMP.GOOJKACKHMK, PAPJDGEPNMB: KLFLCLAAAAC.eGun, MOOIAKONNFG: mOOIAKONNFG, NMMILDIJDLE: oIALCHEEDKB.BOANEGHBOGO, NGBDPOEPMGK: false, JADDBLEJOEA: jADDBLEJOEA);
		if (eDAIMMMNBCO == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL("创建模型失败");
			return;
		}
		oIALCHEEDKB.NJHIKBONBEH(iMIPKEGHHMP, eDAIMMMNBCO);
		iMIPKEGHHMP.KGOMPKAFNJO();
		PDOCNHDPILG.DLPJCGHFIBL("人形[" + iMIPKEGHHMP.HCDICJNFFIK + "] 已更换皮肤: " + (dataById.LOFOELMBDBM?.EFBNCCHMFCE ?? JACONMNICNN.ToString()));
	}

	private void AIEOCKJLGIE(bool GMGDHOMHMAE)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(230013u, GMGDHOMHMAE);
	}

	private void JPNFPPHGLPO()
	{
		if (Singleton<OGNDAJIEOHA>.Instance?.APKALADMIMI is DKEDLAFMGNI dKEDLAFMGNI)
		{
			dKEDLAFMGNI.FDFMENEOEJK(IJGFEIPLPLK: true);
			PDOCNHDPILG.DLPJCGHFIBL("支援小队开启无限攻击");
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KEHGKJBCPAJ = true;
		PLGIAKBCLBG = true;
		BIFFBEPKDDC = true;
		HBJIIKBFKIE = true;
		HPFGMPEDPMK = true;
	}

	private void GJOCMDPOENB()
	{
		List<int> list = GNEHNPBNNHM.text.Split(',').Select(int.Parse).ToList();
		Singleton<MessageSystemEx>.Instance.SendMessage(230015u, list);
		string text = string.Empty;
		if (list.Count > 0)
		{
			text = text + "主动技能:" + list.get_Item(0) + "   ";
		}
		for (int i = 1; i < 3 && i < list.Count; i++)
		{
			text = text + "被动技能:" + list.get_Item(i) + "   ";
		}
		for (int j = 3; j < 6 && j < list.Count; j++)
		{
			text = text + "弹药:" + list.get_Item(j) + "   ";
		}
		for (int k = 6; k < list.Count; k++)
		{
			text = text + "芯片:" + list.get_Item(k) + "   ";
		}
		PDOCNHDPILG.DLPJCGHFIBL("设置小队技能主动:" + text);
	}

	private void CGMKLGHKCLM()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleFoodGMPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void IINNCIEKELB(long MGCHOMNCHKJ)
	{
		foreach (FAILIBACMGL item in FMDKGDCAHDH)
		{
			UnityEngine.Object.Destroy(item.LLJMDMEOLKJ);
		}
		FMDKGDCAHDH.Clear();
		GAKOHLDCEIM.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 0f);
		if (!(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(MGCHOMNCHKJ) is IMIPKEGHHMP iMIPKEGHHMP))
		{
			return;
		}
		uint gLMHFKJLMDP = (uint)iMIPKEGHHMP.MCGAGLHLLPG;
		List<uint> list = new List<uint>();
		Singleton<CPEBOKAGMIK>.Instance.EJICDILLFFL(gLMHFKJLMDP, list);
		float num = 50f;
		int num2 = 0;
		foreach (uint item2 in list)
		{
			HOMCIHJKGLE CS_0024_003C_003E8__locals10 = new HOMCIHJKGLE();
			CS_0024_003C_003E8__locals10._003C_003E4__this = this;
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item2, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			FAILIBACMGL fAILIBACMGL = new FAILIBACMGL();
			fAILIBACMGL.LCGJGHODNLB = item2;
			fAILIBACMGL.HEAKDELLBPK = string.Format("{0}(ID:{1})", dataById.LOFOELMBDBM?.EFBNCCHMFCE ?? "未知", item2);
			fAILIBACMGL.LLJMDMEOLKJ = UnityEngine.Object.Instantiate(EHLIFKLIKNC.gameObject, GAKOHLDCEIM);
			fAILIBACMGL.LLJMDMEOLKJ.name = "SkinItem_" + num2;
			fAILIBACMGL.LLJMDMEOLKJ.transform.Find("Text").GetComponent<Text>().text = fAILIBACMGL.HEAKDELLBPK;
			fAILIBACMGL.IGFOELMFLOP = fAILIBACMGL.LLJMDMEOLKJ.GetComponent<Button>();
			fAILIBACMGL.EFAOABPGIJN = fAILIBACMGL.LLJMDMEOLKJ.transform.Find("Text").GetComponent<Text>();
			CS_0024_003C_003E8__locals10.capturedClothesId = item2;
			CS_0024_003C_003E8__locals10.capturedItem = fAILIBACMGL;
			fAILIBACMGL.IGFOELMFLOP.onClick.RemoveAllListeners();
			fAILIBACMGL.IGFOELMFLOP.onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.JLDPIPFEJNK = CS_0024_003C_003E8__locals10.capturedClothesId;
				if (CS_0024_003C_003E8__locals10._003C_003E4__this.KJPHKKGAMEF != null)
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.KJPHKKGAMEF.text = "已选:" + CS_0024_003C_003E8__locals10.capturedItem.HEAKDELLBPK;
				}
				foreach (FAILIBACMGL item3 in CS_0024_003C_003E8__locals10._003C_003E4__this.FMDKGDCAHDH)
				{
					item3.EFAOABPGIJN.color = Color.white;
				}
				CS_0024_003C_003E8__locals10.capturedItem.EFAOABPGIJN.color = Color.green;
			});
			NFGFPBEAOAE.Add(fAILIBACMGL.IGFOELMFLOP.onClick);
			RectTransform component = fAILIBACMGL.LLJMDMEOLKJ.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 1f);
			component.anchorMax = new Vector2(1f, 1f);
			component.pivot = new Vector2(0.5f, 1f);
			component.sizeDelta = new Vector2(-10f, num - 4f);
			component.anchoredPosition = new Vector2(0f, (float)(-num2) * num - 2f);
			FMDKGDCAHDH.Add(fAILIBACMGL);
			num2++;
		}
		if (num2 > 0)
		{
			FAILIBACMGL fAILIBACMGL2 = null;
			uint num3 = iMIPKEGHHMP.FHLLOFEAJDN;
			foreach (FAILIBACMGL item4 in FMDKGDCAHDH)
			{
				if (item4.LCGJGHODNLB == num3)
				{
					fAILIBACMGL2 = item4;
					break;
				}
			}
			if (fAILIBACMGL2 == null)
			{
				fAILIBACMGL2 = FMDKGDCAHDH.get_Item(0);
			}
			JLDPIPFEJNK = fAILIBACMGL2.LCGJGHODNLB;
			if (KJPHKKGAMEF != null)
			{
				KJPHKKGAMEF.text = "已选:" + fAILIBACMGL2.HEAKDELLBPK;
			}
			fAILIBACMGL2.EFAOABPGIJN.color = Color.green;
		}
		float y = (float)num2 * num + 60f;
		GAKOHLDCEIM.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, y);
		if (NIOBIJPAMHK == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(EHLIFKLIKNC.gameObject, KEFOKMKKOGF.transform);
			gameObject.name = "SkinApplyBtn";
			gameObject.transform.Find("Text").GetComponent<Text>().text = "应用皮肤";
			RectTransform component2 = gameObject.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(0.5f, 0f);
			component2.anchorMax = new Vector2(0.5f, 0f);
			component2.sizeDelta = new Vector2(160f, 45f);
			component2.anchoredPosition = new Vector2(0f, 55f);
			NIOBIJPAMHK = gameObject.GetComponent<Button>();
			NIOBIJPAMHK.onClick.RemoveAllListeners();
			NIOBIJPAMHK.onClick.AddListener(JCCKAKFKBLC);
			NFGFPBEAOAE.Add(NIOBIJPAMHK.onClick);
		}
		NIOBIJPAMHK.gameObject.SetActive(value: true);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FKILHNIEHKA();
		DebugCenter.Instance.BMJMBCBLHOD();
		foreach (GEDCHPFNDJL item in KGICKKOGBPL)
		{
			item.BGEOHDGJPOC();
		}
		KGICKKOGBPL.Clear();
		DDPGPAKIGBP.FALCDMCOLAO();
		CLKGDNFMIEO();
		foreach (GameObject item2 in CJFBPENDNOP)
		{
			UnityEngine.Object.Destroy(item2);
		}
		CJFBPENDNOP.Clear();
	}

	private void FKILHNIEHKA()
	{
		if (KEFOKMKKOGF != null)
		{
			UnityEngine.Object.Destroy(KEFOKMKKOGF);
			KEFOKMKKOGF = null;
		}
		NECMEMFFNDF = null;
		GAKOHLDCEIM = null;
		NEPJGAHINGD = null;
		KJPHKKGAMEF = null;
		NIOBIJPAMHK = null;
		NGCKLLEBIOF = 0L;
		JLDPIPFEJNK = 0u;
		KOKKBOOGMAK.Clear();
		FMDKGDCAHDH.Clear();
	}

	private void BCDGHLAAEMO()
	{
		//IL_001c: Invalid comparison between Unknown and I
		//IL_002e: Invalid comparison between Unknown and Obj
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] == null)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/] = (int)/*Error near IL_000e: Stack underflow*/;
		if ((int)/*Error near IL_0013: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001a: Stack underflow*/ <= /*Error near IL_001a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0021: Stack underflow*/ == (nint)((IntPtr[])/*Error near IL_001c: Stack underflow*/)[checked((byte)/*Error near IL_001b: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0023: Stack underflow*/ >= /*Error near IL_0023: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0028: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002d: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		object obj = ((object[])/*Error near IL_002e: Stack underflow*/)[/*Error near IL_002e: Stack underflow*/];
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0030: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0031: Read out of bounds.*/;
	}

	private void PMJAJIPCCCO(string CJGPLEGDANG, UnityAction EKKHGACDHMG, string EFCGPKMLKCM)
	{
		Button button = BJELBPNBMGF.HFDJAMHIMAA<Button>(KMJIHGABOMM, CJGPLEGDANG);
		GameObject gameObject = UnityEngine.Object.Instantiate(button.gameObject);
		gameObject.name = button.name + "_Clone";
		CJFBPENDNOP.Add(gameObject);
		gameObject.transform.SetParent(button.transform.parent, worldPositionStays: false);
		gameObject.transform.SetSiblingIndex(button.transform.GetSiblingIndex() + 1);
		gameObject.GetComponent<Button>().onClick.AddListener(EKKHGACDHMG);
		gameObject.transform.Find("Text").GetComponent<Text>().text = EFCGPKMLKCM;
		NFGFPBEAOAE.Add(button.onClick);
	}

	private void DGFMAKNHHGA()
	{
		if (Singleton<OGNDAJIEOHA>.Instance?.APKALADMIMI is DKEDLAFMGNI dKEDLAFMGNI)
		{
			dKEDLAFMGNI.ONILMCOAJCH();
			PDOCNHDPILG.DLPJCGHFIBL("已加满支援小队能量");
		}
	}

	private void JBAPLFGNKFB()
	{
		if (KEFOKMKKOGF != null)
		{
			KEFOKMKKOGF.SetActive(value: true);
			DEAFHFDMLCF();
			return;
		}
		KEFOKMKKOGF = new GameObject("SkinPanelRoot", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
		KEFOKMKKOGF.transform.SetParent(KMJIHGABOMM, worldPositionStays: false);
		RectTransform component = KEFOKMKKOGF.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0.5f, 0.5f);
		component.anchorMax = new Vector2(0.5f, 0.5f);
		component.sizeDelta = new Vector2(800f, 560f);
		component.anchoredPosition = Vector2.zero;
		KEFOKMKKOGF.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);
		GameObject gameObject = new GameObject("Title", typeof(RectTransform), typeof(Text));
		gameObject.transform.SetParent(KEFOKMKKOGF.transform, worldPositionStays: false);
		RectTransform component2 = gameObject.GetComponent<RectTransform>();
		component2.anchorMin = new Vector2(0f, 1f);
		component2.anchorMax = new Vector2(0f, 1f);
		component2.sizeDelta = new Vector2(200f, 40f);
		component2.anchoredPosition = new Vector2(400f, -20f);
		Text component3 = gameObject.GetComponent<Text>();
		component3.text = "GM皮肤更换";
		component3.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		component3.fontSize = 22;
		component3.alignment = TextAnchor.MiddleCenter;
		component3.color = Color.white;
		GameObject gameObject2 = UnityEngine.Object.Instantiate(EHLIFKLIKNC.gameObject, KEFOKMKKOGF.transform);
		gameObject2.name = "SkinCloseBtn";
		gameObject2.transform.Find("Text").GetComponent<Text>().text = "关闭";
		RectTransform component4 = gameObject2.GetComponent<RectTransform>();
		component4.anchorMin = new Vector2(1f, 1f);
		component4.anchorMax = new Vector2(1f, 1f);
		component4.sizeDelta = new Vector2(100f, 40f);
		component4.anchoredPosition = new Vector2(-50f, -20f);
		Button component5 = gameObject2.GetComponent<Button>();
		component5.onClick.RemoveAllListeners();
		component5.onClick.AddListener(() =>
		{
			FKILHNIEHKA();
		});
		NFGFPBEAOAE.Add(component5.onClick);
		GameObject gameObject3 = new GameObject("RoleLabel", typeof(RectTransform), typeof(Text));
		gameObject3.transform.SetParent(KEFOKMKKOGF.transform, worldPositionStays: false);
		RectTransform component6 = gameObject3.GetComponent<RectTransform>();
		component6.anchorMin = new Vector2(0f, 1f);
		component6.anchorMax = new Vector2(0f, 1f);
		component6.sizeDelta = new Vector2(300f, 30f);
		component6.anchoredPosition = new Vector2(165f, -55f);
		Text component7 = gameObject3.GetComponent<Text>();
		component7.text = "我方人形列表(点击选中)";
		component7.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		component7.fontSize = 16;
		component7.alignment = TextAnchor.MiddleCenter;
		component7.color = Color.yellow;
		GameObject gameObject4 = new GameObject("RoleScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
		gameObject4.transform.SetParent(KEFOKMKKOGF.transform, worldPositionStays: false);
		RectTransform component8 = gameObject4.GetComponent<RectTransform>();
		component8.anchorMin = new Vector2(0f, 0f);
		component8.anchorMax = new Vector2(0.5f, 1f);
		component8.offsetMin = new Vector2(20f, 60f);
		component8.offsetMax = new Vector2(-10f, -90f);
		gameObject4.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 0.8f);
		GameObject gameObject5 = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
		gameObject5.transform.SetParent(gameObject4.transform, worldPositionStays: false);
		RectTransform component9 = gameObject5.GetComponent<RectTransform>();
		component9.anchorMin = Vector2.zero;
		component9.anchorMax = Vector2.one;
		component9.offsetMin = Vector2.zero;
		component9.offsetMax = Vector2.zero;
		NECMEMFFNDF = new GameObject("Content", typeof(RectTransform)).transform;
		NECMEMFFNDF.SetParent(gameObject5.transform, worldPositionStays: false);
		RectTransform component10 = NECMEMFFNDF.GetComponent<RectTransform>();
		component10.anchorMin = new Vector2(0f, 1f);
		component10.anchorMax = new Vector2(1f, 1f);
		component10.sizeDelta = new Vector2(0f, 0f);
		component10.pivot = new Vector2(0.5f, 1f);
		component10.anchoredPosition = Vector2.zero;
		ScrollRect component11 = gameObject4.GetComponent<ScrollRect>();
		component11.viewport = gameObject5.GetComponent<RectTransform>();
		component11.content = NECMEMFFNDF.GetComponent<RectTransform>();
		component11.horizontal = false;
		component11.vertical = true;
		GameObject gameObject6 = new GameObject("RoleSelectedHint", typeof(RectTransform), typeof(Text));
		gameObject6.transform.SetParent(KEFOKMKKOGF.transform, worldPositionStays: false);
		RectTransform component12 = gameObject6.GetComponent<RectTransform>();
		component12.anchorMin = new Vector2(0f, 0f);
		component12.anchorMax = new Vector2(0.5f, 0f);
		component12.sizeDelta = new Vector2(0f, 30f);
		component12.offsetMin = new Vector2(20f, 25f);
		component12.offsetMax = new Vector2(-10f, 0f);
		NEPJGAHINGD = gameObject6.GetComponent<Text>();
		NEPJGAHINGD.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		NEPJGAHINGD.fontSize = 14;
		NEPJGAHINGD.color = Color.green;
		NEPJGAHINGD.text = "未选中角色";
		GameObject gameObject7 = new GameObject("SkinLabel", typeof(RectTransform), typeof(Text));
		gameObject7.transform.SetParent(KEFOKMKKOGF.transform, worldPositionStays: false);
		RectTransform component13 = gameObject7.GetComponent<RectTransform>();
		component13.anchorMin = new Vector2(0.5f, 1f);
		component13.anchorMax = new Vector2(0.5f, 1f);
		component13.sizeDelta = new Vector2(300f, 30f);
		component13.anchoredPosition = new Vector2(165f, -55f);
		Text component14 = gameObject7.GetComponent<Text>();
		component14.text = "可用皮肤列表(点击应用)";
		component14.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		component14.fontSize = 16;
		component14.alignment = TextAnchor.MiddleCenter;
		component14.color = Color.yellow;
		GameObject gameObject8 = new GameObject("SkinScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
		gameObject8.transform.SetParent(KEFOKMKKOGF.transform, worldPositionStays: false);
		RectTransform component15 = gameObject8.GetComponent<RectTransform>();
		component15.anchorMin = new Vector2(0.5f, 0f);
		component15.anchorMax = new Vector2(1f, 1f);
		component15.offsetMin = new Vector2(10f, 60f);
		component15.offsetMax = new Vector2(-20f, -90f);
		gameObject8.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 0.8f);
		GameObject gameObject9 = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
		gameObject9.transform.SetParent(gameObject8.transform, worldPositionStays: false);
		RectTransform component16 = gameObject9.GetComponent<RectTransform>();
		component16.anchorMin = Vector2.zero;
		component16.anchorMax = Vector2.one;
		component16.offsetMin = Vector2.zero;
		component16.offsetMax = Vector2.zero;
		GAKOHLDCEIM = new GameObject("Content", typeof(RectTransform)).transform;
		GAKOHLDCEIM.SetParent(gameObject9.transform, worldPositionStays: false);
		RectTransform component17 = GAKOHLDCEIM.GetComponent<RectTransform>();
		component17.anchorMin = new Vector2(0f, 1f);
		component17.anchorMax = new Vector2(1f, 1f);
		component17.sizeDelta = new Vector2(0f, 0f);
		component17.pivot = new Vector2(0.5f, 1f);
		component17.anchoredPosition = Vector2.zero;
		ScrollRect component18 = gameObject8.GetComponent<ScrollRect>();
		component18.viewport = gameObject9.GetComponent<RectTransform>();
		component18.content = GAKOHLDCEIM.GetComponent<RectTransform>();
		component18.horizontal = false;
		component18.vertical = true;
		GameObject gameObject10 = new GameObject("SkinSelectedHint", typeof(RectTransform), typeof(Text));
		gameObject10.transform.SetParent(KEFOKMKKOGF.transform, worldPositionStays: false);
		RectTransform component19 = gameObject10.GetComponent<RectTransform>();
		component19.anchorMin = new Vector2(0.5f, 0f);
		component19.anchorMax = new Vector2(1f, 0f);
		component19.sizeDelta = new Vector2(0f, 30f);
		component19.offsetMin = new Vector2(10f, 25f);
		component19.offsetMax = new Vector2(-20f, 0f);
		KJPHKKGAMEF = gameObject10.GetComponent<Text>();
		KJPHKKGAMEF.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		KJPHKKGAMEF.fontSize = 14;
		KJPHKKGAMEF.color = Color.green;
		KJPHKKGAMEF.text = "请先选择角色";
		DEAFHFDMLCF();
	}

	private void BAKFLGONKEA()
	{
		//IL_003a: Invalid comparison between Unknown and I
		_ = 4;
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error near IL_0005: Unknown opcode: 0x24*/;
		}
		if ((nint)/*Error near IL_003f: Stack underflow*/ > (nint)checked((nuint)(short)/*Error near IL_0039: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_003f: Unknown opcode: 0xB2*/;
	}

	private void JLHJKOLKOPB()
	{
		CABDKIHGEDP.HLDKELPIEML = !CABDKIHGEDP.HLDKELPIEML;
		if (CABDKIHGEDP.HLDKELPIEML)
		{
			PDOCNHDPILG.DLPJCGHFIBL("开启Trigger显示");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("关闭Trigger显示");
		}
		if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.BOANEGHBOGO != null)
		{
			if (CABDKIHGEDP.HLDKELPIEML)
			{
				JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
				if (jPIBEPHOMCD != null)
				{
					jPIBEPHOMCD.BOANEGHBOGO.gameObject.GGIKAPJFCNL<LevelTriggerGM>();
				}
			}
			else
			{
				JPIBEPHOMCD jPIBEPHOMCD2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
				if (jPIBEPHOMCD2 != null)
				{
					LHNGKALMHLN.BBLFBNKGGFJ<LevelTriggerGM>(jPIBEPHOMCD2.BOANEGHBOGO.gameObject);
				}
			}
		}
		BFOPMCIOFJF.targetGraphic.color = (CABDKIHGEDP.HLDKELPIEML ? AEGBDPPNNHC : FNCMKBMAKIG);
	}

	private void OGIJOBHFNHI(JJMENIANCBO PAICNDDONKG, int JFDBEBMJNEE)
	{
		GEDCHPFNDJL gEDCHPFNDJL = new GEDCHPFNDJL(UnityEngine.Object.Instantiate(JEEBPGMPEKB.gameObject, FMAKDFMFJKC));
		gEDCHPFNDJL.DCPKOOEEGKP(PAICNDDONKG.BFMLOLHOLPC);
		gEDCHPFNDJL.GGKJCGLJEKO(PAICNDDONKG.JNFINIOCLBP);
		EventTriggerListener eventTriggerListener = EventTriggerListener.GMBACJEEACH(gEDCHPFNDJL.LLJMDMEOLKJ);
		gEDCHPFNDJL.LLJMDMEOLKJ.SetActive(value: true);
		eventTriggerListener.paramIndex = JFDBEBMJNEE;
		eventTriggerListener.onClick = KHJBFBCPMOL;
		KGICKKOGBPL.Add(gEDCHPFNDJL);
	}

	private void AOBDODFMOIE()
	{
		if (HPFGMPEDPMK)
		{
			HPFGMPEDPMK = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(230005u, this);
			PDOCNHDPILG.DLPJCGHFIBL("执行游戏直接结束命令！");
			BCDGHLAAEMO();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("无效的重复点击！");
		}
	}

	private void OHDIONDGIDA()
	{
		CBOHGLKACJM.targetGraphic.color = (CABDKIHGEDP.PBLDDKKHKEJ ? AEGBDPPNNHC : FNCMKBMAKIG);
	}

	[CompilerGenerated]
	private void NMLILAPIGFO()
	{
		FKILHNIEHKA();
	}

	private void LOKBDBJODEI()
	{
		if (Singleton<OGNDAJIEOHA>.Instance?.APKALADMIMI is DKEDLAFMGNI dKEDLAFMGNI)
		{
			dKEDLAFMGNI.FDFMENEOEJK(IJGFEIPLPLK: false);
			PDOCNHDPILG.DLPJCGHFIBL("支援小队关闭无限攻击");
		}
	}

	private void DJBNBAEHDKO()
	{
		EGCICBMJAOO = !EGCICBMJAOO;
		Singleton<MessageSystemEx>.Instance.SendMessage(230014u, EGCICBMJAOO);
		IFENGPGJNOG();
		if (EGCICBMJAOO)
		{
			PDOCNHDPILG.DLPJCGHFIBL("打开全越界视角Debug窗口");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("关闭全越界视角Debug窗口");
		}
	}
}
