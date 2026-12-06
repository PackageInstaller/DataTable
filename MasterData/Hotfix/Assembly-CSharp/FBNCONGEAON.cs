using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoCsmsg;
using StaticTable;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FBNCONGEAON : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public class CBCOKFEFNJB
	{
		[CompilerGenerated]
		private sealed class FKPIKKEEJKG
		{
			public int index;

			public CBCOKFEFNJB _003C_003E4__this;

			public FKPIKKEEJKG()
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

			internal void LDDGEFNHNGL()
			{
				_003C_003E4__this.LFOBCGNGCPB(index);
			}
		}

		[CompilerGenerated]
		private Transform OJKMAKJJKKP__BackingField;

		private Transform MDNBBIIABJM;

		private RectTransform EBMAKHGLHMI;

		public Transform JLEABIGBFAC;

		public RectTransform ILHIDNHECAC;

		private Transform BEGHPCFHCFJ;

		private Text CPCHOLCOLLK;

		private Transform MCCJKHHNBKG;

		private List<string> AAIHKAGCBCF;

		private Action<int> GACCBOKDFPO;

		public List<GameObject> BDKOBDAHJIP = new List<GameObject>();

		private readonly UIBlockHepler FCFMIALNAJC;

		private GFGamepadAutoActiveMainPage BGAPIGNCCKF;

		public Transform HOODHEPCCMM
		{
			[CompilerGenerated]
			get
			{
				return OJKMAKJJKKP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OJKMAKJJKKP__BackingField = value;
			}
		}

		public void GBBKJBFADGN(int IHCHOJFOAAJ)
		{
			EFAPHFOAHDH(IHCHOJFOAAJ);
			ILHIDNHECAC.SetParent(EBMAKHGLHMI, worldPositionStays: true);
			ILHIDNHECAC.gameObject.SetActive(value: false);
			FAGKELDJOOO(IHCHOJFOAAJ);
		}

		public CBCOKFEFNJB(RectTransform FLFGKJOBHJN, Transform PPJGFEAOAKE, RectTransform MCCJKHHNBKG, string PHIBBLDDHBG = null)
		{
			HOODHEPCCMM = PPJGFEAOAKE;
			this.MCCJKHHNBKG = MCCJKHHNBKG;
			MDNBBIIABJM = PPJGFEAOAKE.Find("GrpState/Trans_GrpSlider");
			MDNBBIIABJM.gameObject.SetActive(value: false);
			CPCHOLCOLLK = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpName/Text_Name");
			EBMAKHGLHMI = PPJGFEAOAKE.Find("GrpState/Trans_Screen").GetComponent<RectTransform>();
			EBMAKHGLHMI.gameObject.SetActive(value: true);
			JLEABIGBFAC = PPJGFEAOAKE.Find("GrpState/Trans_Screen/ComSettingScreenItemV2(Clone)");
			if (!string.IsNullOrEmpty(PHIBBLDDHBG))
			{
				ILHIDNHECAC = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(PHIBBLDDHBG).GetComponent<RectTransform>();
			}
			else
			{
				ILHIDNHECAC = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingDropDownListItemV2.prefab").GetComponent<RectTransform>();
			}
			BGAPIGNCCKF = ILHIDNHECAC.GetComponent<GFGamepadAutoActiveMainPage>();
			if (BGAPIGNCCKF != null)
			{
				BGAPIGNCCKF.IBNJIPPNIJI(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
			ILHIDNHECAC.SetParent(EBMAKHGLHMI, worldPositionStays: false);
			FCFMIALNAJC = MHCKECCEIAH.KHEEFADOJEE(FLFGKJOBHJN, ILHIDNHECAC, () =>
			{
				FCFMIALNAJC?.ANIEKKJCACJ();
				ILHIDNHECAC.SetParent(EBMAKHGLHMI, worldPositionStays: true);
				ILHIDNHECAC.gameObject.SetActive(value: false);
			});
			BEGHPCFHCFJ = ILHIDNHECAC.Find("GrpScreenList/Viewport/Content");
			ILHIDNHECAC.gameObject.SetActive(value: false);
			AAIHKAGCBCF = new List<string>();
		}

		private void EFAPHFOAHDH(int IMBDBDFDNLH)
		{
			for (int i = 0; i < BDKOBDAHJIP.Count; i++)
			{
				GameObject gameObject = BDKOBDAHJIP.get_Item(i);
				TextImgColor component = gameObject.GetComponent<TextImgColor>();
				if (IMBDBDFDNLH != i)
				{
					gameObject.transform.Find("GrpBg/ImgBg").GetComponent<Image>().color = component.ImgAfterSelected;
					gameObject.transform.Find("GrpText/Text_Name").GetComponent<Text>().color = component.BeforeSelected;
					gameObject.transform.Find("GrpSel").gameObject.SetActive(value: false);
				}
				else
				{
					gameObject.transform.Find("GrpBg/ImgBg").GetComponent<Image>().color = component.ImgBeforeSelected;
					gameObject.transform.Find("GrpText/Text_Name").GetComponent<Text>().color = component.AfterSelected;
					gameObject.transform.Find("GrpSel").gameObject.SetActive(value: true);
				}
			}
		}

		public void LFOBCGNGCPB(int IHCHOJFOAAJ)
		{
			EFAPHFOAHDH(IHCHOJFOAAJ);
			ILHIDNHECAC.SetParent(EBMAKHGLHMI, worldPositionStays: true);
			ILHIDNHECAC.gameObject.SetActive(value: false);
			FAGKELDJOOO(IHCHOJFOAAJ);
			GACCBOKDFPO?.Invoke(IHCHOJFOAAJ);
		}

		public void LFIPAPHDPCE(string LOFOELMBDBM, int IMBDBDFDNLH, string JFALLGDLKMB, string OOGLIBGDCDH, string JOKPEFIPPGK, Action<int> NLGHKEIMJDB, bool GJMBJCAGMFL = true)
		{
			AAIHKAGCBCF.Clear();
			AAIHKAGCBCF.Add(JFALLGDLKMB);
			AAIHKAGCBCF.Add(OOGLIBGDCDH);
			AAIHKAGCBCF.Add(JOKPEFIPPGK);
			BPGJPBCEMJL(LOFOELMBDBM, IMBDBDFDNLH, AAIHKAGCBCF, NLGHKEIMJDB, GJMBJCAGMFL);
		}

		public void LFIPAPHDPCE(string LOFOELMBDBM, int IMBDBDFDNLH, List<string> EIABMELICBN, Action<int> NLGHKEIMJDB, bool GJMBJCAGMFL = true)
		{
			AAIHKAGCBCF.Clear();
			BPGJPBCEMJL(LOFOELMBDBM, IMBDBDFDNLH, EIABMELICBN, NLGHKEIMJDB, GJMBJCAGMFL);
		}

		[CompilerGenerated]
		private void OINPIOKKDDM()
		{
			FCFMIALNAJC?.ANIEKKJCACJ();
			ILHIDNHECAC.SetParent(EBMAKHGLHMI, worldPositionStays: true);
			ILHIDNHECAC.gameObject.SetActive(value: false);
		}

		private void BPGJPBCEMJL(string LOFOELMBDBM, int IMBDBDFDNLH, List<string> EIABMELICBN, Action<int> NLGHKEIMJDB, bool GJMBJCAGMFL = true)
		{
			GACCBOKDFPO = NLGHKEIMJDB;
			BJELBPNBMGF.HFDJAMHIMAA<Button>(JLEABIGBFAC, "Btn_Dropdown").onClick.AddListener(PAFMFAIAMGL);
			AAIHKAGCBCF = EIABMELICBN;
			FAGKELDJOOO(IMBDBDFDNLH);
			Vector3 localPosition = ILHIDNHECAC.localPosition;
			int count = EIABMELICBN.Count;
			if (GJMBJCAGMFL)
			{
				ILHIDNHECAC.localPosition = new Vector3(localPosition.x, -140 + (5 - count) * 20, localPosition.z);
			}
			else
			{
				ILHIDNHECAC.localPosition = new Vector3(localPosition.x, 140 - (5 - count) * 20, localPosition.z);
			}
			for (int i = 0; i < AAIHKAGCBCF.Count; i++)
			{
				if (!string.IsNullOrEmpty(AAIHKAGCBCF.get_Item(i)))
				{
					FKPIKKEEJKG CS_0024_003C_003E8__locals4 = new FKPIKKEEJKG();
					CS_0024_003C_003E8__locals4._003C_003E4__this = this;
					GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingDropDownItemV2.prefab");
					gameObject.transform.SetParent(BEGHPCFHCFJ, worldPositionStays: false);
					CS_0024_003C_003E8__locals4.index = i;
					BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "GrpText/Text_Name").text = AAIHKAGCBCF.get_Item(i);
					gameObject.transform.GetComponent<Button>().onClick.AddListener(() =>
					{
						CS_0024_003C_003E8__locals4._003C_003E4__this.LFOBCGNGCPB(CS_0024_003C_003E8__locals4.index);
					});
					BDKOBDAHJIP.Add(gameObject);
				}
			}
			CPCHOLCOLLK.text = LOFOELMBDBM;
			EFAPHFOAHDH(IMBDBDFDNLH);
		}

		private void FAGKELDJOOO(int IHCHOJFOAAJ)
		{
			if (IHCHOJFOAAJ <= AAIHKAGCBCF.Count - 1)
			{
				BJELBPNBMGF.HFDJAMHIMAA<Text>(JLEABIGBFAC.transform, "Btn_Dropdown/Text_Name").text = AAIHKAGCBCF.get_Item(IHCHOJFOAAJ);
			}
		}

		private void PAFMFAIAMGL()
		{
			ILHIDNHECAC.gameObject.SetActive(value: true);
		}
	}

	private class KHBFCDBJDLI
	{
		public readonly GameObject LLJMDMEOLKJ;

		private Transform EFONIPDDAGN;

		private Transform BENAEDIDBAO;

		private Text CPCHOLCOLLK;

		public Text DKCFILGBIPD;

		private Text[] FNGEIJOIEHI = new Text[3];

		private Toggle[] ACFOIHIDCFJ = new Toggle[3];

		private Transform CCKEMABJGAE;

		private Slider EMLLJNFBFBM;

		private Action<int> GACCBOKDFPO;

		private Action<float> LAFEGMFFKGB;

		public void GIDNNCFDGLB(string LOFOELMBDBM, int IMBDBDFDNLH, string JFALLGDLKMB, string OOGLIBGDCDH, Action<int> NLGHKEIMJDB)
		{
			GIDNNCFDGLB(LOFOELMBDBM, IMBDBDFDNLH, JFALLGDLKMB, OOGLIBGDCDH, string.Empty, NLGHKEIMJDB);
			CCKEMABJGAE.gameObject.SetActive(value: false);
		}

		public void GIDNNCFDGLB(string LOFOELMBDBM, int IMBDBDFDNLH, string JFALLGDLKMB, string OOGLIBGDCDH, string JOKPEFIPPGK, Action<int> NLGHKEIMJDB)
		{
			GACCBOKDFPO = NLGHKEIMJDB;
			EFONIPDDAGN.gameObject.SetActive(value: false);
			BENAEDIDBAO.gameObject.SetActive(value: true);
			CCKEMABJGAE.gameObject.SetActive(value: true);
			CPCHOLCOLLK.text = LOFOELMBDBM;
			FNGEIJOIEHI[0].text = JFALLGDLKMB;
			FNGEIJOIEHI[1].text = OOGLIBGDCDH;
			FNGEIJOIEHI[2].text = JOKPEFIPPGK;
			KFNILJLFDAO(IMBDBDFDNLH, JJKNCOLEFOO: false);
		}

		private void KIHFBEBELMJ(float IMBDBDFDNLH)
		{
			LAFEGMFFKGB?.Invoke(IMBDBDFDNLH);
			DKCFILGBIPD.text = ((int)(IMBDBDFDNLH * 100f)).ToString();
		}

		public KHBFCDBJDLI(Transform PPJGFEAOAKE)
		{
			LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
			LLJMDMEOLKJ.SetActive(value: true);
			EFONIPDDAGN = PPJGFEAOAKE.Find("GrpState/Trans_GrpSoundSlider");
			BENAEDIDBAO = PPJGFEAOAKE.Find("GrpState/Trans_GrpSwitch");
			CPCHOLCOLLK = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpName/Text_Name");
			FNGEIJOIEHI[0] = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpState/Trans_GrpSwitch/ComBtn3ItemV2/Root/GrpText/Text_Name");
			FNGEIJOIEHI[1] = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpState/Trans_GrpSwitch/ComBtn3ItemV2 (1)/Root/GrpText/Text_Name");
			FNGEIJOIEHI[2] = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpState/Trans_GrpSwitch/ComBtn3ItemV2 (2)/Root/GrpText/Text_Name");
			CCKEMABJGAE = PPJGFEAOAKE.Find("GrpState/Trans_GrpSwitch/ComBtn3ItemV2 (2)");
			ACFOIHIDCFJ[0] = BJELBPNBMGF.HFDJAMHIMAA<Toggle>(PPJGFEAOAKE, "GrpState/Trans_GrpSwitch/ComBtn3ItemV2");
			ACFOIHIDCFJ[0].onValueChanged.AddListener(OMOOIDIPFNF);
			ACFOIHIDCFJ[1] = BJELBPNBMGF.HFDJAMHIMAA<Toggle>(PPJGFEAOAKE, "GrpState/Trans_GrpSwitch/ComBtn3ItemV2 (1)");
			ACFOIHIDCFJ[1].onValueChanged.AddListener(PCNFCPEFPJB);
			ACFOIHIDCFJ[2] = BJELBPNBMGF.HFDJAMHIMAA<Toggle>(PPJGFEAOAKE, "GrpState/Trans_GrpSwitch/ComBtn3ItemV2 (2)");
			ACFOIHIDCFJ[2].onValueChanged.AddListener(DEDHMBCJIPC);
			EMLLJNFBFBM = BJELBPNBMGF.HFDJAMHIMAA<Slider>(PPJGFEAOAKE, "GrpState/Trans_GrpSoundSlider/GrpSlider");
			EMLLJNFBFBM.onValueChanged.AddListener(KIHFBEBELMJ);
			DKCFILGBIPD = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpState/Trans_GrpSoundSlider/Text_Num");
		}

		public void EICAFGMJFOP(float IMBDBDFDNLH, bool JJKNCOLEFOO = true)
		{
			if (JJKNCOLEFOO)
			{
				EMLLJNFBFBM.value = IMBDBDFDNLH;
			}
			else
			{
				EMLLJNFBFBM.SetValueWithoutNotify(IMBDBDFDNLH);
			}
			DKCFILGBIPD.text = ((int)(IMBDBDFDNLH * 100f)).ToString();
		}

		private void DEEINIMFIDD(int JFDBEBMJNEE)
		{
			for (int i = 0; i < 3; i++)
			{
				ACFOIHIDCFJ[i].interactable = i != JFDBEBMJNEE;
			}
			GACCBOKDFPO?.Invoke(JFDBEBMJNEE);
		}

		private void OMOOIDIPFNF(bool IMBDBDFDNLH)
		{
			if (IMBDBDFDNLH)
			{
				DEEINIMFIDD(0);
			}
		}

		public void ABOHFCGKDEA(string LOFOELMBDBM, float IMBDBDFDNLH, Action<float> NLGHKEIMJDB)
		{
			LAFEGMFFKGB = NLGHKEIMJDB;
			EFONIPDDAGN.gameObject.SetActive(value: true);
			BENAEDIDBAO.gameObject.SetActive(value: false);
			CPCHOLCOLLK.text = LOFOELMBDBM;
			EICAFGMJFOP(IMBDBDFDNLH, JJKNCOLEFOO: false);
		}

		public void KFNILJLFDAO(int IMBDBDFDNLH, bool JJKNCOLEFOO = true)
		{
			for (int i = 0; i < 3; i++)
			{
				if (JJKNCOLEFOO)
				{
					ACFOIHIDCFJ[i].isOn = i == IMBDBDFDNLH;
				}
				else
				{
					ACFOIHIDCFJ[i].SetIsOnWithoutNotify(i == IMBDBDFDNLH);
				}
				ACFOIHIDCFJ[i].interactable = i != IMBDBDFDNLH;
			}
		}

		private void DEDHMBCJIPC(bool IMBDBDFDNLH)
		{
			if (IMBDBDFDNLH)
			{
				DEEINIMFIDD(2);
			}
		}

		private void PCNFCPEFPJB(bool IMBDBDFDNLH)
		{
			if (IMBDBDFDNLH)
			{
				DEEINIMFIDD(1);
			}
		}
	}

	public enum KMBGOFAPDND
	{
		NormalBattle = 1,
		Pvp,
		DarkBattle,
		DarKov
	}

	public enum PLFBHJFEGAA
	{
		LevelInfo = 1,
		BattleView,
		Setting
	}

	public class LPINPOMPNNM
	{
		public readonly GameObject LLJMDMEOLKJ;

		private Transform MDNBBIIABJM;

		private Transform BENAEDIDBAO;

		private Text CPCHOLCOLLK;

		public Text DKCFILGBIPD;

		private Slider EMLLJNFBFBM;

		private Action<float> LAFEGMFFKGB;

		private Func<float, string> FAOOCBFCGMO;

		public LPINPOMPNNM(Transform PPJGFEAOAKE)
		{
			LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
			LLJMDMEOLKJ.SetActive(value: true);
			MDNBBIIABJM = PPJGFEAOAKE.Find("GrpState/Trans_GrpSlider");
			DKCFILGBIPD = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpState/Trans_GrpSlider/Text_Num");
			CPCHOLCOLLK = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpName/Text_Name");
			EMLLJNFBFBM = BJELBPNBMGF.HFDJAMHIMAA<Slider>(PPJGFEAOAKE, "GrpState/Trans_GrpSlider/GrpSlider");
			EMLLJNFBFBM.onValueChanged.AddListener(KIHFBEBELMJ);
		}

		public void EICAFGMJFOP(float IMBDBDFDNLH, bool JJKNCOLEFOO = true)
		{
			if (JJKNCOLEFOO)
			{
				EMLLJNFBFBM.value = IMBDBDFDNLH;
			}
			else
			{
				EMLLJNFBFBM.SetValueWithoutNotify(IMBDBDFDNLH);
			}
			DKCFILGBIPD.text = ((FAOOCBFCGMO != null) ? FAOOCBFCGMO(IMBDBDFDNLH) : ((int)(IMBDBDFDNLH * 100f)).ToString());
		}

		public void ABOHFCGKDEA(string LOFOELMBDBM, float IMBDBDFDNLH, Action<float> NLGHKEIMJDB, Func<float, string> FLFDJIOFHPN = null)
		{
			LAFEGMFFKGB = NLGHKEIMJDB;
			FAOOCBFCGMO = FLFDJIOFHPN;
			CPCHOLCOLLK.text = LOFOELMBDBM;
			EICAFGMJFOP(IMBDBDFDNLH, JJKNCOLEFOO: false);
		}

		private void KIHFBEBELMJ(float IMBDBDFDNLH)
		{
			LAFEGMFFKGB?.Invoke(IMBDBDFDNLH);
			DKCFILGBIPD.text = ((FAOOCBFCGMO != null) ? FAOOCBFCGMO(IMBDBDFDNLH) : ((int)(IMBDBDFDNLH * 100f)).ToString());
		}
	}

	public class DHLNMCLOPHI
	{
		public readonly GameObject LLJMDMEOLKJ;

		private Text ILKHBLLPJIE;

		private Image BKGEGBMAKHK;

		private Transform LGKCMBCEBJA;

		private Text DCLHIBHKHKB;

		public DHLNMCLOPHI(Transform PPJGFEAOAKE)
		{
			LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
			LLJMDMEOLKJ.SetActive(value: true);
			ILKHBLLPJIE = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpState/Trans_KeyPreview/Keyboard/Text");
			BKGEGBMAKHK = BJELBPNBMGF.HFDJAMHIMAA<Image>(PPJGFEAOAKE, "GrpState/Trans_KeyPreview/KeyIcon");
			LGKCMBCEBJA = BJELBPNBMGF.HFDJAMHIMAA<Transform>(PPJGFEAOAKE, "GrpState/Trans_KeyPreview/Keyboard");
			DCLHIBHKHKB = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "GrpName/Text_Name");
		}

		public void BFNKOOJIAPJ(CDJCMGNOEGP GIPFCDBJGJC, string BLINGEMENDI)
		{
			foreach (string item in GIPFCDBJGJC.DNKINNAGKKE)
			{
				if (item.Contains("Mouse"))
				{
					BKGEGBMAKHK.sprite = APCFNMEIDEM.IDCLFCHCJHK("KeyIcon", "Icon_KeyPC_" + item);
					BKGEGBMAKHK.gameObject.SetActive(value: true);
				}
				else
				{
					ILKHBLLPJIE.text = item;
					LGKCMBCEBJA.gameObject.SetActive(value: true);
				}
			}
			DCLHIBHKHKB.text = BLINGEMENDI;
		}
	}

	[CompilerGenerated]
	private sealed class HLFBPLLCDGF
	{
		public AKIONMDGAAB param;

		public ButtonEventTriggerListener.KLCLKGNOJHB _003C_003E9__0;

		public HLFBPLLCDGF()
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

		internal void KHLBNDDMIFD(GameObject o)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteSkillDetailDialog, param, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	[CompilerGenerated]
	private sealed class EKBBNFLGALJ
	{
		public RepeatedField<uint> idList;

		public ButtonEventTriggerListener.KLCLKGNOJHB _003C_003E9__0;

		public EKBBNFLGALJ()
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

		internal void HPADHKKHOBF(GameObject o)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteChrDialog, idList, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Func<uint, int> _003C_003E9__148_0;

		public static Comparison<uint> _003C_003E9__150_0;

		public static Func<KeyValuePair<uint, uint>, int> _003C_003E9__163_0;

		public static Func<KeyValuePair<uint, uint>, int> _003C_003E9__163_1;

		public static Func<KeyValuePair<uint, uint>, uint> _003C_003E9__163_2;

		public static Func<KeyValuePair<uint, uint>, uint> _003C_003E9__163_3;

		public static Func<KeyValuePair<uint, uint>, uint> _003C_003E9__163_4;

		public static Func<KeyValuePair<uint, uint>, int> _003C_003E9__163_5;

		public static Func<KeyValuePair<uint, uint>, int> _003C_003E9__163_6;

		public static Func<KeyValuePair<uint, uint>, uint> _003C_003E9__163_7;

		public static Func<KeyValuePair<uint, uint>, uint> _003C_003E9__163_8;

		public static Func<KeyValuePair<uint, uint>, uint> _003C_003E9__163_9;

		public static Action<object> _003C_003E9__203_1;

		internal int ANGDDGOIEFI(uint a)
		{
			return HOMJKCMHFCE.NDOBIKLDOGM(a)?.EHJGHLOHAAP() ?? int.MinValue;
		}

		internal uint EMIGJMMOCEF(KeyValuePair<uint, uint> p)
		{
			return p.Key;
		}

		internal uint MAHGOLCKDCC(KeyValuePair<uint, uint> o)
		{
			return o.Value;
		}

		internal uint FAGHIINCOLN(KeyValuePair<uint, uint> p)
		{
			return p.Key;
		}

		internal uint PBBKCDCPDJE(KeyValuePair<uint, uint> p)
		{
			return p.Key;
		}

		public _003C_003Ec()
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

		internal unsafe int IDDJBMKGLMH(KeyValuePair<uint, uint> p)
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Stack underflow*/;
			_ = 33;
			/*Error near IL_000b: Unknown opcode: 0xAA*/;
		}

		internal void FLEAOPMKCOJ(PCOILLAMMGA scStageResult)
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			LPODCIIGHID.GGBAEPMBPOH<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, _003C_003E9.FLEAOPMKCOJ);
			DNJBEJGCEKM message = new DNJBEJGCEKM(601u, scStageResult, 0u) { ["FinishReason"] = JPKGADFIJAC.None };
			Singleton<MessageSystemEx>.Instance.SendMessage(message);
			CGBMGEDJEOK.BGDBJAEOCMN(1020197);
		}

		internal int HCLBAHKAJON(uint a, uint b)
		{
			NFJCABGNJFB nFJCABGNJFB = HOMJKCMHFCE.NDOBIKLDOGM(a);
			NFJCABGNJFB nFJCABGNJFB2 = HOMJKCMHFCE.NDOBIKLDOGM(b);
			if (nFJCABGNJFB.EHJGHLOHAAP() > nFJCABGNJFB2.EHJGHLOHAAP())
			{
				return -1;
			}
			return 1;
		}

		internal unsafe int MKNIEEHACII(KeyValuePair<uint, uint> p)
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Stack underflow*/;
			_ = 33;
			/*Error near IL_000b: Unknown opcode: 0xAA*/;
		}

		internal unsafe int EINGDLGJNEE(KeyValuePair<uint, uint> p)
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Stack underflow*/;
			_ = 33;
			/*Error near IL_000b: Unknown opcode: 0xAA*/;
		}

		internal uint MJCIKNHKJJF(KeyValuePair<uint, uint> p)
		{
			return p.Key;
		}

		internal uint AGMMAMCJEDN(KeyValuePair<uint, uint> o)
		{
			return o.Value;
		}

		internal void JHIHPFJKCBA(object o)
		{
			_ = 4;
			_ = 3;
			/*Error near IL_0002: Unknown opcode: 0xEF*/;
		}

		internal unsafe int ONEGHAPAJFD(KeyValuePair<uint, uint> p)
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Stack underflow*/;
			_ = 33;
			/*Error near IL_000b: Unknown opcode: 0xAA*/;
		}
	}

	[CompilerGenerated]
	private sealed class PAHOEABECCM
	{
		public FBNCONGEAON _003C_003E4__this;

		public uint stageEnemyID;

		public NFJCABGNJFB enemyData;

		public uint stageLevel;

		public int modificationID;

		public PAHOEABECCM()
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

		internal void LNPFNOEKNJD()
		{
			_003C_003E4__this.OECLHABLJBK((int)stageEnemyID, enemyData.OHFBDEKFDLE() + (int)stageLevel, modificationID, (int)_003C_003E4__this.GDHDHMKLHMI.PLIAKPIMEOB.BJHIGAPDGBP);
		}
	}

	[CompilerGenerated]
	private sealed class JFOLJPDFMGH
	{
		public FBNCONGEAON _003C_003E4__this;

		public uint stageEnemyID;

		public NFJCABGNJFB enemyDataBase;

		public int enemyLevel;

		public int modificationID;

		internal void LNPFNOEKNJD()
		{
			_003C_003E4__this.OECLHABLJBK((int)stageEnemyID, enemyDataBase.OHFBDEKFDLE() + enemyLevel, modificationID);
		}

		public JFOLJPDFMGH()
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
	private sealed class BGJFEGAAFPB
	{
		public OIJFLKHENML stcData;

		public KeyValuePair<uint, uint> rewardItem;

		public FBNCONGEAON _003C_003E4__this;

		public BGJFEGAAFPB()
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

		internal void PBHJEOKMPCN()
		{
			_003C_003E4__this.MFHKLOCOCCF(stcData, (int)rewardItem.Value);
		}
	}

	[CompilerGenerated]
	private sealed class NHIBELGILON
	{
		public bool finished;

		internal void MPDBHIEGOEK(int code)
		{
			finished = true;
		}

		public NHIBELGILON()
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

		internal void NKDNGKDNLIL()
		{
			if (finished)
			{
				return;
			}
			finished = true;
			try
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
			}
			catch
			{
			}
		}
	}

	private List<FBOCCJNCLND> ANFMMFKNPKI = new List<FBOCCJNCLND>(3);

	private List<PCIJOMHBKIE> KPNMPENKPAE = new List<PCIJOMHBKIE>();

	private List<JAMJMACGPJK> CLCFKFDJPAF = new List<JAMJMACGPJK>();

	private const int OIOHECLJDMG = 3;

	private const string ICCONHNICLM = "UICommonFramework/Btn_ComChrAvatarRankItem.prefab";

	private Button HKJOMOODLKA;

	private Transform BAFGFOOACJD;

	private Transform ADJEAABHJLA;

	private Transform MIJEPBGGMOK;

	private Transform OHNPGGKAKEO;

	private Transform GCEOELNLMFF;

	private Text OEFPFPPICEA;

	private Text DHKHAAKHMIA;

	private GameObject NHNEGIJAJOE;

	private Transform CGKHHFKIMGP;

	private Transform EIAFCNIMGCF;

	private Transform FAJILBGMPFI;

	private Button LNCKJOIKFML;

	private bool JELGEIGMPBA;

	private Button FNOGPLNEJPO;

	private Button GIKGNNJGECP;

	private Button GALCDFDHDAJ;

	private Button EDHHGNJKFLF;

	private Button NJIDEFKJICC;

	private Button MCCKKEMEHHI;

	private Button HEGCJCMIHNM;

	private Button MFMAGKNKKJF;

	private Transform BMJJMAJEEJA;

	private Transform IJFNALHAGDJ;

	private Transform BOOLJBEIHFD;

	private Transform PMJAKMMJKOH;

	private Transform KGBHHPOOMNB;

	private GameObject HPIMLIPKFHK;

	private Transform AEEDEJNLLAA;

	private Transform HPMLJJGMIJI;

	private Transform OJPGKBIOGBN;

	private Transform NEFJCKEIBFK;

	private Transform OPPFLBMBLFE;

	private RectTransform PJDKHNFAIBG;

	private Text PDNONDFAINK;

	private Text GANNLDNCAPF;

	private Transform MABGBIBOAPA;

	private Transform DGJNOPOFOLL;

	private GFButton EGBHIGAGLON;

	private GFButton KNHLODPCEDE;

	private Transform GGIAJCCJGPB;

	private Text IOBIPABDOIL;

	private Image CIEEEMGDKAA;

	private TextFit HFEBJODAICH;

	private TextFit KGPPILENBMA;

	private Text EMIALHGOBLI;

	private Text OPEAKCPBOHH;

	private Text KHHGONGEGNH;

	private Text MGMGJDGAFIH;

	private Transform DEONOKBFIPA;

	private bool FOECGALBCMA = true;

	private Button PMJCMNBFAGL;

	private Button FLGMIKIPAPI;

	private DDGJKDGNNNK GDHDHMKLHMI;

	private HNOIJIAPLAD LKMLFKCBOPF;

	private IPJEBGDPLAL APCAIDKNHLB;

	private PKOEILPGBFO BEPMDKGCCKN;

	private HFDGLKCLBDM OEGOLLNGIJB;

	private uint LDBCLOMMEJC;

	private OJKLJBHFLLF IMBAOKAEAEB;

	private bool IHCAHADMINO;

	private object[] MMDHPEANCCK;

	private string JGOMDIPGHAC = "/UICommonFramework/UICommonItemS.prefab";

	private List<GameObject> AJDEAOJGHBK = new List<GameObject>();

	private List<GameObject> DJIHOGBEGHN = new List<GameObject>();

	public List<GameObject> LCNNKEGKEOK = new List<GameObject>();

	public List<CBCOKFEFNJB> LMIEHIJAOEM = new List<CBCOKFEFNJB>();

	public Transform EFCHNGJGKDO;

	public Transform EGMGMJOGBIJ;

	public LLNMHHHFFGB LLNMHHHFFGB;

	public ScrollListChild CIIFPFHHDNK;

	public ScrollRect CAMBILGFDME;

	public BJMBPMHMJLF BJMBPMHMJLF;

	private Transform JMJJFNFMHJH;

	private Transform OMDJJILIELD;

	private Transform KFHAHOICAOI;

	private Transform MOKPMLFCGIC;

	private Transform KOJHCBMOLJE;

	private Transform HFBNHJEPFNG;

	private Transform ICKABHBMIHN;

	private bool LHCIBKEBMLM;

	private KMBGOFAPDND PCFBPHDJAJH = KMBGOFAPDND.NormalBattle;

	private Transform EGFLKAMCDOE;

	private Transform IBILKJDDIIP;

	private GHIHJLPDCBB DHBFIKPGLLK;

	public HIDInputBindPage BFBGCNDLEMD;

	public GFPSHintContainer IFDLENHGBFK;

	private GameObject GNBBEFFALCI;

	private GameObject LLCBOJIIBJK;

	private GameObject AHADMHKGPAP;

	private LPINPOMPNNM JFIDCFNLNDH;

	private LPINPOMPNNM LBAHCKELPPG;

	private LPINPOMPNNM ABANLAOHBFL;

	private LPINPOMPNNM PEHEAEJNIPF;

	private CBCOKFEFNJB NAKAOEPJOBF;

	private CBCOKFEFNJB EIHCAHFOGDJ;

	private CBCOKFEFNJB EPMEIOBMJCL;

	private CBCOKFEFNJB GENMNKMJCID;

	private CBCOKFEFNJB HDIPNGLAJKP;

	private CBCOKFEFNJB DOKLDFJIACM;

	private CBCOKFEFNJB IIFCEMADJMA;

	private CBCOKFEFNJB LIPPLCELHCE;

	private CBCOKFEFNJB ECPJMMAFNIE;

	private bool MMAFNINKHLF;

	public KMBGOFAPDND LKMCNDPHDBI => PCFBPHDJAJH;

	private void MODICEEOPPK()
	{
		HKJOMOODLKA.onClick.RemoveListener(FHFEILPGCAP);
		LNCKJOIKFML.onClick.RemoveListener(CIKHILHIACA);
		FNOGPLNEJPO.onClick.RemoveListener(HKBEOAOFNCH);
		EDHHGNJKFLF.onClick.RemoveListener(ALLDFLLGEGA);
		MCCKKEMEHHI.onClick.RemoveListener(NLNIFILJKGO);
		NJIDEFKJICC.onClick.RemoveListener(IKFIEPADPJN);
		GIKGNNJGECP.onClick.RemoveListener(FGPKEDMJOAM);
		GALCDFDHDAJ.onClick.RemoveListener(NANNHNHKHGO);
		MFMAGKNKKJF.onClick.RemoveListener(BCABDJIDJOH);
		HEGCJCMIHNM.onClick.RemoveListener(PHHFGBIIAFB);
	}

	private void ALLDFLLGEGA()
	{
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(3300128);
		if (!LHCIBKEBMLM && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
		{
			HPPHKKKPFKF hPPHKKKPFKF = Singleton<JMFPODHBGBC>.Instance.AFEFBLCNOHI(pDGJKNFBLCF.KAHENOIHBPM);
			if (hPPHKKKPFKF != null && hPPHKKKPFKF.KBOKOCEAPNN == 0)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(82044);
			}
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, (object BLBAOLKJKLI) =>
		{
			if (LHCIBKEBMLM)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.GNIMGCPOOOO)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(101203u, null);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(51u, JPKGADFIJAC.UserSetFinish, EDJAKPLCBOF.StageWin);
				}
			}
			else
			{
				Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ(OGCJMAINMNN);
			}
			PPLJDHLCIFP();
		}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void BFPHOFIKHKI(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.ABFFILNACLK = IMBDBDFDNLH;
	}

	private LHKFBABNPMG OCLAPKFCICL(uint JNIMIONKABO, uint JFDBEBMJNEE, uint GMFDGLLPILG)
	{
		bool flag = false;
		flag = (JNIMIONKABO & (uint)Math.Pow(2.0, JFDBEBMJNEE)) != 0;
		LHKFBABNPMG result = LHKFBABNPMG.State_None;
		if (!flag)
		{
			LHKFBABNPMG lHKFBABNPMG = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<FFLOGEICGNF>().NEHEJOKLGAO(GMFDGLLPILG);
			flag = lHKFBABNPMG == LHKFBABNPMG.State_Success;
			if (lHKFBABNPMG == LHKFBABNPMG.State_Failed)
			{
				result = LHKFBABNPMG.State_Failed;
			}
		}
		if (flag)
		{
			result = LHKFBABNPMG.State_Success;
		}
		return result;
	}

	public void ONOGMALGFNN(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.EILABNCCLCN = IMBDBDFDNLH;
	}

	public void FFEOOIFFAMG(int IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH)
		{
		case 0:
			DOIAAKIFOEE.DMBKNJJLPEJ = true;
			break;
		case 1:
			DOIAAKIFOEE.DMBKNJJLPEJ = false;
			break;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.BattleGodCameraLog, null, new NIAMEHBGBFH
		{
			JEKKLONAJKK = DOIAAKIFOEE.DMBKNJJLPEJ
		});
	}

	private void ODHMGMOGPKH()
	{
		foreach (JAMJMACGPJK item2 in CLCFKFDJPAF)
		{
			item2.FPNPPHIPMGF(DLKFPHKHGPI: false);
		}
		KOJHCBMOLJE.gameObject.SetActive(value: false);
		if (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI bOMIGPKFMMI) || Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN == null || !Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(bOMIGPKFMMI.JFHENJJPPGE, out var value) || value == null)
		{
			return;
		}
		uint num = value.FKJBEHMNAPM;
		KOJHCBMOLJE.gameObject.SetActive(num != 0);
		if (num == 0)
		{
			return;
		}
		EKBBNFLGALJ CS_0024_003C_003E8__locals5 = new EKBBNFLGALJ();
		CS_0024_003C_003E8__locals5.idList = LKPKEOCIFAI.FPMLKKGBGNE.GetDataById(num)?.BJHIGAPDGBP;
		if (CS_0024_003C_003E8__locals5.idList == null)
		{
			return;
		}
		for (int i = 0; i < CS_0024_003C_003E8__locals5.idList.Length; i++)
		{
			uint num2 = CS_0024_003C_003E8__locals5.idList[i];
			GPAKKFDFFEB dataById = LKPKEOCIFAI.HOPMHMKGPMH.GetDataById(num2);
			if (dataById != null)
			{
				if (i >= CLCFKFDJPAF.Count)
				{
					JAMJMACGPJK item = new JAMJMACGPJK(UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/Btn_ComChrAvatarRankItem.prefab", MOAEJIFDJCF: false), HFBNHJEPFNG).transform);
					CLCFKFDJPAF.Add(item);
				}
				JAMJMACGPJK jAMJMACGPJK = CLCFKFDJPAF.get_Item(i);
				jAMJMACGPJK.PKBKGFGNFBL(dataById.OMPKIALFHKL);
				MHCKECCEIAH.DCCGIKDBLPO(jAMJMACGPJK.BHMBNPHKLKN).onClick = (GameObject o) =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteChrDialog, CS_0024_003C_003E8__locals5.idList, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				};
			}
		}
	}

	private void EKBJDDNCPOP(uint PAPNJOHELJJ, uint JJDBINEHHEK)
	{
		CHJMLOONCMJ dataById = LKPKEOCIFAI.OAFJBGCDHOD.GetDataById(PAPNJOHELJJ);
		Transform iBILKJDDIIP = IBILKJDDIIP;
		BJELBPNBMGF.HFDJAMHIMAA<Transform>(iBILKJDDIIP.transform, "GrpMythicPicTarget")?.gameObject.SetActive(value: true);
		BJELBPNBMGF.HFDJAMHIMAA<Text>(iBILKJDDIIP.transform, "GrpMythicPicTarget/GrpList/Text_Name").text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOBGCLOEIOB);
		Transform transform = iBILKJDDIIP.transform.Find("GrpMythicPicTarget/GrpState/Trans_ImgCompleted");
		Transform transform2 = iBILKJDDIIP.transform.Find("GrpMythicPicTarget/GrpState/Trans_TextUnCompleted");
		bool flag = false;
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PAPNJOHELJJ);
		if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 1)
		{
			flag = true;
		}
		transform2?.gameObject.SetActive(!flag);
		transform?.gameObject.SetActive(flag);
	}

	private void CIHPEIOOLPF(GameObject GHKCAHCNLMK, uint OFNMMILBBAH, int AGAFLCJALKF)
	{
		PAHOEABECCM CS_0024_003C_003E8__locals24 = new PAHOEABECCM();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.stageEnemyID = OFNMMILBBAH;
		CS_0024_003C_003E8__locals24.modificationID = AGAFLCJALKF;
		CS_0024_003C_003E8__locals24.enemyData = HOMJKCMHFCE.NDOBIKLDOGM(CS_0024_003C_003E8__locals24.stageEnemyID);
		if (CS_0024_003C_003E8__locals24.enemyData == null)
		{
			return;
		}
		BJELBPNBMGF.HFDJAMHIMAA<Image>(GHKCAHCNLMK.transform, "GrpEnemyIcon/ImgBg/Img_EnemyIcon").sprite = APCFNMEIDEM.HNDNEMKGFFC(CS_0024_003C_003E8__locals24.enemyData.CGEOGFPAOOP(), CS_0024_003C_003E8__locals24.enemyData.OMBMBNHHFID());
		APCFNMEIDEM.JGGMBCGFCFH(CS_0024_003C_003E8__locals24.stageEnemyID);
		Transform transform = GHKCAHCNLMK.transform.Find("GrpEnemyRank/Trans_rank1");
		Transform transform2 = GHKCAHCNLMK.transform.Find("GrpEnemyRank/Trans_rank2");
		Transform transform3 = GHKCAHCNLMK.transform.Find("GrpEnemyRank/Trans_rank3");
		CS_0024_003C_003E8__locals24.stageLevel = LKMLFKCBOPF.BDJMJJMOJBK;
		if (LKMLFKCBOPF.PAPJDGEPNMB == 42 || LKMLFKCBOPF.PAPJDGEPNMB == 43)
		{
			CS_0024_003C_003E8__locals24.stageLevel = Singleton<BGOLELMCJCK>.Instance.ACGHGENHBGP;
		}
		StageOther stageOther = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.BPGBGHNBPBI;
		if (stageOther != null && stageOther.OtherCase == StageOther.OtherOneofCase.HeroChapter && stageOther.HeroChapter.BMHJNOCAMED)
		{
			AKDKJKAILNF dataById = LKPKEOCIFAI.AIPELNJKMBO.GetDataById(LKMLFKCBOPF.IHCHOJFOAAJ);
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(stageOther.HeroChapter.HLGOBEKGCCA);
			uint num = 0u;
			if (dataById2 != null)
			{
				HCIOMAKAPCO dataById3 = LKPKEOCIFAI.FAFICHJNOEC.GetDataById(dataById2.LLCFCPHDLLG);
				for (int i = 0; i < dataById3.BJHIGAPDGBP.Count; i++)
				{
					CIIAEPABMND dataById4 = LKPKEOCIFAI.GBEBGDKLMFH.GetDataById(dataById3.BJHIGAPDGBP[i]);
					if (stageOther.HeroChapter.BAOEPAKCDLP == dataById4.GAKNJLEKKNA)
					{
						num = dataById4.HKCNNCKBHPM;
						break;
					}
				}
			}
			CS_0024_003C_003E8__locals24.stageLevel = dataById.HBLNPFHKONK + num;
		}
		else if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE fKMDMJMFIOE)
		{
			OLHHEFFNOKP dataById5 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(fKMDMJMFIOE.PHFCPKNENHD);
			if (dataById5 != null)
			{
				CS_0024_003C_003E8__locals24.stageLevel = LKMLFKCBOPF.BDJMJJMOJBK + dataById5.NDGAFKLMGME;
			}
		}
		BJELBPNBMGF.HFDJAMHIMAA<Text>(GHKCAHCNLMK.transform, "GrpLevel/Text_Level").text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), (CS_0024_003C_003E8__locals24.enemyData.OHFBDEKFDLE() + CS_0024_003C_003E8__locals24.stageLevel).ToString());
		GHKCAHCNLMK.transform.GetComponent<Button>().onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals24._003C_003E4__this.OECLHABLJBK((int)CS_0024_003C_003E8__locals24.stageEnemyID, CS_0024_003C_003E8__locals24.enemyData.OHFBDEKFDLE() + (int)CS_0024_003C_003E8__locals24.stageLevel, CS_0024_003C_003E8__locals24.modificationID, (int)CS_0024_003C_003E8__locals24._003C_003E4__this.GDHDHMKLHMI.PLIAKPIMEOB.BJHIGAPDGBP);
		});
		if (CS_0024_003C_003E8__locals24.enemyData.EHJGHLOHAAP() == 1)
		{
			transform.gameObject.SetActive(value: true);
		}
		else if (CS_0024_003C_003E8__locals24.enemyData.EHJGHLOHAAP() == 2)
		{
			transform2.gameObject.SetActive(value: true);
		}
		else if (CS_0024_003C_003E8__locals24.enemyData.EHJGHLOHAAP() == 3)
		{
			transform3.gameObject.SetActive(value: true);
		}
	}

	public void JBHBFBANJFC(float IMBDBDFDNLH)
	{
		DOIAAKIFOEE.BEKFODABDDP = IMBDBDFDNLH;
	}

	private void NNHKNEBECIB(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			DebugCenter.Instance.KPEIFOJEGOH();
			Singleton<MessageSystemEx>.Instance.SendMessage(695u, null);
			IHNMOEOLPGL.NBALAEIFIEO(IHNMOEOLPGL.BBMMCEIGDCP).IKJDLNGKHLB(1u);
			Singleton<MessageSystemEx>.Instance.AddListener(28007u, ONLMLIEMKMG);
		}
		else
		{
			LoggerHelper.Error("战役退出失败");
		}
	}

	private void CKPLGLGPDLJ(List<uint> JPFCMHEDDEJ, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA, bool GIBEHOLAFHM)
	{
	}

	private bool BPNOGEEJGHH()
	{
		MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(LKMLFKCBOPF.NLCEOGLCJCH, ignoreEmpty: true);
		if (dataById != null && dataById.EPKOKPLGNFI != 0)
		{
			EHCKIANMLHP eHCKIANMLHP = Singleton<EEDEOLNDCFF>.Instance.LHIHDCMGHKL(dataById.EPKOKPLGNFI);
			if (eHCKIANMLHP != null)
			{
				return eHCKIANMLHP.DLNMMODBIIJ > 0;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private void ADKKMCPHHOK(object BPNAMLNEDMJ)
	{
		Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ(NNHKNEBECIB);
	}

	public void LDLHMLJHGLO(int IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH)
		{
		case 0:
			DOIAAKIFOEE.DEDDOLDGEDP = true;
			break;
		case 1:
			DOIAAKIFOEE.DEDDOLDGEDP = false;
			break;
		}
	}

	private void BHKIICLHNAF(GameObject BPNAMLNEDMJ, OIJFLKHENML OEDJAIAEONJ, uint INBEPFFJIJG)
	{
		BJELBPNBMGF.HFDJAMHIMAA<Image>(BPNAMLNEDMJ.transform, "GrpBg/Img_Bg").sprite = APCFNMEIDEM.CGKIGIBEEIB(OEDJAIAEONJ.LLHOLOLDGHL);
		BJELBPNBMGF.HFDJAMHIMAA<Text>(BPNAMLNEDMJ.transform, "Trans_GrpNum/ImgBg/Text_Num").text = INBEPFFJIJG.ToString();
		BJELBPNBMGF.HFDJAMHIMAA<Image>(BPNAMLNEDMJ.transform, "GrpItem/Img_Item").sprite = Singleton<JIHMNDGPNMF>.Instance.OOIALDOLBOF("Icon/Item", OEDJAIAEONJ.HJANMMINPGN);
	}

	private void NLNIFILJKGO()
	{
		Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ(FAOBJANFNEF);
	}

	private void CIHPEIOOLPF(GameObject GHKCAHCNLMK, uint OFNMMILBBAH, int CGHLOLKOIKH, int AGAFLCJALKF = 0)
	{
		JFOLJPDFMGH CS_0024_003C_003E8__locals19 = new JFOLJPDFMGH();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.stageEnemyID = OFNMMILBBAH;
		CS_0024_003C_003E8__locals19.enemyLevel = CGHLOLKOIKH;
		CS_0024_003C_003E8__locals19.modificationID = AGAFLCJALKF;
		CS_0024_003C_003E8__locals19.enemyDataBase = HOMJKCMHFCE.NDOBIKLDOGM(CS_0024_003C_003E8__locals19.stageEnemyID);
		BJELBPNBMGF.HFDJAMHIMAA<Image>(GHKCAHCNLMK.transform, "GrpEnemyIcon/ImgBg/Img_EnemyIcon").sprite = APCFNMEIDEM.HNDNEMKGFFC(CS_0024_003C_003E8__locals19.enemyDataBase.CGEOGFPAOOP(), CS_0024_003C_003E8__locals19.enemyDataBase.OMBMBNHHFID());
		APCFNMEIDEM.JGGMBCGFCFH(CS_0024_003C_003E8__locals19.stageEnemyID);
		Transform transform = GHKCAHCNLMK.transform.Find("GrpEnemyRank/Trans_rank1");
		Transform transform2 = GHKCAHCNLMK.transform.Find("GrpEnemyRank/Trans_rank2");
		Transform transform3 = GHKCAHCNLMK.transform.Find("GrpEnemyRank/Trans_rank3");
		BJELBPNBMGF.HFDJAMHIMAA<Text>(GHKCAHCNLMK.transform, "GrpLevel/Text_Level").text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), (CS_0024_003C_003E8__locals19.enemyDataBase.OHFBDEKFDLE() + CS_0024_003C_003E8__locals19.enemyLevel).ToString());
		GHKCAHCNLMK.transform.GetComponent<Button>().onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals19._003C_003E4__this.OECLHABLJBK((int)CS_0024_003C_003E8__locals19.stageEnemyID, CS_0024_003C_003E8__locals19.enemyDataBase.OHFBDEKFDLE() + CS_0024_003C_003E8__locals19.enemyLevel, CS_0024_003C_003E8__locals19.modificationID);
		});
		if (CS_0024_003C_003E8__locals19.enemyDataBase.EHJGHLOHAAP() == 1)
		{
			transform.gameObject.SetActive(value: true);
		}
		else if (CS_0024_003C_003E8__locals19.enemyDataBase.EHJGHLOHAAP() == 2)
		{
			transform2.gameObject.SetActive(value: true);
		}
		else if (CS_0024_003C_003E8__locals19.enemyDataBase.EHJGHLOHAAP() == 3)
		{
			transform3.gameObject.SetActive(value: true);
		}
	}

	private void BPCKFLOFNFL(GameObject IIIJBEBLPLK, GameObject OCGOJCCNJNJ, uint OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL != 1)
		{
			if (IIIJBEBLPLK.activeSelf)
			{
				IIIJBEBLPLK.SetActive(value: false);
			}
			if (OCGOJCCNJNJ.activeSelf)
			{
				OCGOJCCNJNJ.SetActive(value: false);
			}
		}
	}

	private void CNDBBOIPNFJ(PLFBHJFEGAA DCNCKLOKFJM)
	{
		OHNPGGKAKEO.gameObject.DILJFABMIPI(JLDANEKNAAH: false);
		GCEOELNLMFF.gameObject.DILJFABMIPI(DCNCKLOKFJM == PLFBHJFEGAA.Setting || DCNCKLOKFJM == PLFBHJFEGAA.BattleView);
		MIJEPBGGMOK.gameObject.DILJFABMIPI(DCNCKLOKFJM == PLFBHJFEGAA.LevelInfo);
		GALCDFDHDAJ.transform.parent.gameObject.DILJFABMIPI(DCNCKLOKFJM == PLFBHJFEGAA.Setting || DCNCKLOKFJM == PLFBHJFEGAA.BattleView);
		switch (DCNCKLOKFJM)
		{
		case PLFBHJFEGAA.BattleView:
			DHBFIKPGLLK.FNLKKBMEBJE();
			break;
		case PLFBHJFEGAA.Setting:
			DHBFIKPGLLK.AMDDGCHLPGB();
			break;
		}
		if (PCFBPHDJAJH == KMBGOFAPDND.DarKov)
		{
			FNOGPLNEJPO.transform.parent.gameObject.SetActive(DCNCKLOKFJM == PLFBHJFEGAA.LevelInfo || BEPMDKGCCKN == null);
			EDHHGNJKFLF.transform.parent.gameObject.SetActive(value: false);
			DEONOKBFIPA.gameObject.SetActive(DCNCKLOKFJM == PLFBHJFEGAA.LevelInfo || BEPMDKGCCKN == null);
			LNCKJOIKFML.transform.parent.gameObject.SetActive(value: false);
			NJIDEFKJICC.transform.parent.gameObject.SetActive(value: false);
			MCCKKEMEHHI.transform.parent.gameObject.SetActive(value: false);
			MFMAGKNKKJF.transform.parent.gameObject.SetActive(value: false);
			HEGCJCMIHNM.transform.parent.gameObject.SetActive(value: false);
		}
		else if (PCFBPHDJAJH == KMBGOFAPDND.DarkBattle)
		{
			FNOGPLNEJPO.transform.parent.gameObject.DILJFABMIPI(DCNCKLOKFJM == PLFBHJFEGAA.LevelInfo || BEPMDKGCCKN == null);
			EDHHGNJKFLF.transform.parent.gameObject.DILJFABMIPI(JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(DEONOKBFIPA.gameObject, DCNCKLOKFJM == PLFBHJFEGAA.LevelInfo || BEPMDKGCCKN == null);
			LNCKJOIKFML.transform.parent.gameObject.DILJFABMIPI(JLDANEKNAAH: false);
			NJIDEFKJICC.transform.parent.gameObject.DILJFABMIPI(JLDANEKNAAH: false);
			MCCKKEMEHHI.transform.parent.gameObject.DILJFABMIPI(IHCAHADMINO);
			MFMAGKNKKJF.transform.parent.gameObject.DILJFABMIPI(JLDANEKNAAH: false);
			HEGCJCMIHNM.transform.parent.gameObject.DILJFABMIPI(JLDANEKNAAH: false);
		}
		else
		{
			NJIDEFKJICC.transform.parent.gameObject.DILJFABMIPI(LKMLFKCBOPF.NLCEOGLCJCH == 51);
			EDHHGNJKFLF.transform.parent.gameObject.DILJFABMIPI(LKMLFKCBOPF.NLCEOGLCJCH == 51);
			FNOGPLNEJPO.transform.parent.gameObject.DILJFABMIPI(LKMLFKCBOPF.NLCEOGLCJCH != 51 && LKMLFKCBOPF.NLCEOGLCJCH != 58 && (LKMLFKCBOPF.PAPJDGEPNMB != 12 || (IMBAOKAEAEB != null && IMBAOKAEAEB.IGAHIEELFOG >= 1)));
			HNPDKPBBNJF.EJIOKCJNFOL(DEONOKBFIPA.gameObject, LKMLFKCBOPF.PAPJDGEPNMB != 12 || (IMBAOKAEAEB != null && IMBAOKAEAEB.IGAHIEELFOG >= 1));
			LNCKJOIKFML.transform.parent.gameObject.DILJFABMIPI(MMAFNINKHLF && JELGEIGMPBA);
			MCCKKEMEHHI.transform.parent.gameObject.DILJFABMIPI(JLDANEKNAAH: false);
			MFMAGKNKKJF.transform.parent.gameObject.DILJFABMIPI(LKMLFKCBOPF.NLCEOGLCJCH == 58);
			HEGCJCMIHNM.transform.parent.gameObject.DILJFABMIPI(LKMLFKCBOPF.NLCEOGLCJCH == 58);
		}
		LLCBOJIIBJK.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_Self").interactable = DCNCKLOKFJM != PLFBHJFEGAA.Setting;
		AHADMHKGPAP.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_Self").interactable = DCNCKLOKFJM != PLFBHJFEGAA.BattleView;
		GNBBEFFALCI.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_Self").interactable = DCNCKLOKFJM != PLFBHJFEGAA.LevelInfo;
	}

	private void DFCKMKBPJIJ()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB == 20)
			{
				LLNMHHHFFGB = new LLNMHHHFFGB(EFCHNGJGKDO, Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB);
				EFCHNGJGKDO.gameObject.SetActive(value: true);
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB == 53)
			{
				LLNMHHHFFGB = new LLNMHHHFFGB(EGMGMJOGBIJ, Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB);
				EGMGMJOGBIJ.gameObject.SetActive(value: true);
			}
		}
	}

	private void HOCLJJIKMHA()
	{
		CNDBBOIPNFJ(PLFBHJFEGAA.BattleView);
	}

	private void IKHBLHEBDKA()
	{
		NEFJCKEIBFK.gameObject.SetActive(!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(LKMLFKCBOPF.NBJGJHLOPNJ)));
		OPPFLBMBLFE.gameObject.SetActive(!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(LKMLFKCBOPF.NBJGJHLOPNJ)));
		OEFPFPPICEA.text = JPKBLHJDOAI.MEKONCAOKFG(LKMLFKCBOPF.NBJGJHLOPNJ);
	}

	private void FIGAEPEAOKO(uint DOIGOCDGIPI, uint KKNJLNOCKJM, GameObject AOEKDJEGFPJ, Transform GLBFMEOGCKC, MDGFLBGGDFO.OPJHIDONIBK LMHAKMJOBEO)
	{
		GBAGAGLJNAD.FIGAEPEAOKO(DOIGOCDGIPI, KKNJLNOCKJM, GLBFMEOGCKC, LMHAKMJOBEO, (IPJEBGDPLAL)LKMLFKCBOPF.NLCEOGLCJCH, HFAKLOGEFPC);
	}

	private void FNFJEOINIAD(int IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH)
		{
		case 0:
			DOIAAKIFOEE.AFHCPDKOJLJ = true;
			break;
		case 1:
			DOIAAKIFOEE.AFHCPDKOJLJ = false;
			break;
		}
	}

	private void JMNJBEPPDNE()
	{
		if (LKMLFKCBOPF == null || LKMLFKCBOPF.NLCEOGLCJCH == 0)
		{
			return;
		}
		DCGJDDAFKBI dataById = LKPKEOCIFAI.DLFHLDMHBDD.GetDataById(LKMLFKCBOPF.NLCEOGLCJCH, ignoreEmpty: true);
		if (dataById != null)
		{
			BPCKFLOFNFL(AEEDEJNLLAA.gameObject, CGKHHFKIMGP.gameObject, dataById.KGFOJLHIEBC);
			EMIALHGOBLI.text = dataById.JOEJBMOPFCB.EFBNCCHMFCE;
			BPCKFLOFNFL(HPMLJJGMIJI.gameObject, EIAFCNIMGCF.gameObject, dataById.PGNLLCLPIPJ);
			OPEAKCPBOHH.text = dataById.FCKIJKDPHDK.EFBNCCHMFCE;
			BPCKFLOFNFL(BOOLJBEIHFD.gameObject, PMJAKMMJKOH.gameObject, dataById.JOCEBBCHNMH);
			KHHGONGEGNH.text = dataById.BJMDPOBJALK.EFBNCCHMFCE;
			BPCKFLOFNFL(OJPGKBIOGBN.gameObject, BMJJMAJEEJA.gameObject, dataById.CAEOPINMABG);
			MGMGJDGAFIH.text = dataById.LFPLNOOPDDE.EFBNCCHMFCE;
			BPCKFLOFNFL(NEFJCKEIBFK.gameObject, OPPFLBMBLFE.gameObject, dataById.GJEEKJDPICO);
			MIJEPBGGMOK.gameObject.SetActive(dataById.NBFLLOOIEMA == 1);
			GNBBEFFALCI.SetActive(dataById.NBFLLOOIEMA == 1);
			if (dataById.NBFLLOOIEMA != 1)
			{
				CNDBBOIPNFJ(PLFBHJFEGAA.Setting);
			}
		}
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH { OFCHBADIANN: MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final })
		{
			BPCKFLOFNFL(OJPGKBIOGBN.gameObject, BMJJMAJEEJA.gameObject, 0u);
		}
	}

	private GameObject HJLFADONIJN(uint FMDKHDDMPLB, uint JNIMIONKABO, uint JFDBEBMJNEE)
	{
		DDHFNMNJJGP dDHFNMNJJGP = HOMJKCMHFCE.DMGLMKFNMCJ(FMDKHDDMPLB);
		GameObject gameObject = UnityEngine.Object.Instantiate(NHNEGIJAJOE, CGKHHFKIMGP);
		BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "GrpList/Text_Name").text = JPKBLHJDOAI.MEKONCAOKFG(dDHFNMNJJGP.JNKJGPLPKNN);
		Transform transform = gameObject.transform.Find("GrpState/Trans_ImgCompleted");
		Transform transform2 = gameObject.transform.Find("GrpState/Trans_TextUnCompleted");
		Transform transform3 = gameObject.transform.Find("GrpState/Trans_ImgFail");
		Transform transform4 = gameObject.transform.Find("GrpList/GrpIcon/Trans_ImgCompleted");
		Transform transform5 = gameObject.transform.Find("GrpList/GrpIcon/Trans_ImgUnCompleted");
		Transform transform6 = gameObject.transform.Find("GrpList/GrpIcon/Trans_ImgFail");
		Transform transform7 = gameObject.transform.Find("GrpList/GrpIcon/Trans_ImgCompletedHero");
		Transform transform8 = gameObject.transform.Find("GrpList/GrpIcon/Trans_ImgFailHero");
		bool flag = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.NBBFFJLIFIC ?? false;
		if (dDHFNMNJJGP.AGIAEBKPEIM.Count > 0)
		{
			BGJFEGAAFPB CS_0024_003C_003E8__locals9 = new BGJFEGAAFPB();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			Transform transform9 = gameObject.transform.Find("GrpList/GrpIcon");
			GameObject gameObject2 = UnityEngine.Object.Instantiate(transform9.GetComponent<ScrollListChild>().childItem.gameObject, transform9);
			CS_0024_003C_003E8__locals9.rewardItem = dDHFNMNJJGP.AGIAEBKPEIM.First();
			CS_0024_003C_003E8__locals9.stcData = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals9.rewardItem.Key);
			BHKIICLHNAF(gameObject2, CS_0024_003C_003E8__locals9.stcData, CS_0024_003C_003E8__locals9.rewardItem.Value);
			gameObject2.transform.GetComponent<Button>().onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.MFHKLOCOCCF(CS_0024_003C_003E8__locals9.stcData, (int)CS_0024_003C_003E8__locals9.rewardItem.Value);
			});
		}
		LHKFBABNPMG lHKFBABNPMG = OCLAPKFCICL(JNIMIONKABO, JFDBEBMJNEE, FMDKHDDMPLB);
		transform.gameObject.SetActive(lHKFBABNPMG == LHKFBABNPMG.State_Success);
		transform2.gameObject.SetActive(lHKFBABNPMG == LHKFBABNPMG.State_None);
		transform3.gameObject.SetActive(lHKFBABNPMG == LHKFBABNPMG.State_Failed);
		transform4.gameObject.SetActive(lHKFBABNPMG == LHKFBABNPMG.State_Success && !flag);
		transform5.gameObject.SetActive(lHKFBABNPMG == LHKFBABNPMG.State_None && !flag);
		transform6.gameObject.SetActive(lHKFBABNPMG == LHKFBABNPMG.State_Failed && !flag);
		transform8.gameObject.SetActive((lHKFBABNPMG == LHKFBABNPMG.State_Failed || lHKFBABNPMG == LHKFBABNPMG.State_None) & flag);
		transform7.gameObject.SetActive((lHKFBABNPMG == LHKFBABNPMG.State_Success) & flag);
		return gameObject;
	}

	private void JMIEBBMIPAP()
	{
		foreach (FBOCCJNCLND item5 in ANFMMFKNPKI)
		{
			item5.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		int num = 0;
		Dictionary<int, List<EBCCCDFHLDC>> dictionary = new Dictionary<int, List<EBCCCDFHLDC>>();
		string[] array = GDHDHMKLHMI.GGOAFPJADHM.LHANPFPKDAI.Split('|');
		bool active = false;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(':');
			int.TryParse(array3[0], out var result);
			int val = result - 1;
			num = Math.Max(num, result);
			val = Math.Max(0, val);
			_ = dictionary.Count;
			if (!dictionary.ContainsKey(val))
			{
				dictionary.Add(val, new List<EBCCCDFHLDC>());
			}
			List<EBCCCDFHLDC> list = dictionary.get_Item(val);
			string[] array4;
			if (array3.Length > 2)
			{
				array4 = array3[1].Split(',');
				for (int j = 0; j < array4.Length; j++)
				{
					if (!uint.TryParse(array4[j], out var result2))
					{
						continue;
					}
					KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(result2);
					if (kIGIFPPMDJM != null)
					{
						list.Add(new EBCCCDFHLDC
						{
							MBOJBMMMKMN = result,
							AJKFHCPKDPE = false,
							CBJIPHODKNB = kIGIFPPMDJM
						});
						continue;
					}
					MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(result2);
					if (dataById == null)
					{
						continue;
					}
					list.Add(new EBCCCDFHLDC
					{
						MBOJBMMMKMN = result,
						AJKFHCPKDPE = false,
						FIMFBMBPEOE = dataById
					});
					foreach (uint item6 in dataById.OKIEGDMKKBL)
					{
						HLNADPBABED dataById2 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(item6);
						if (dataById2 != null && dataById2.HCDCPELLODK)
						{
							list.Add(new EBCCCDFHLDC
							{
								MBOJBMMMKMN = result,
								AJKFHCPKDPE = false,
								LHCFDKAOEJJ = dataById2,
								AINPKHLOLNM = (int)result2
							});
						}
					}
				}
			}
			if (array3.Length <= 2)
			{
				continue;
			}
			array4 = array3[2].Split(',');
			for (int j = 0; j < array4.Length; j++)
			{
				if (!uint.TryParse(array4[j], out var result3))
				{
					continue;
				}
				KIGIFPPMDJM kIGIFPPMDJM2 = HOMJKCMHFCE.BCAMEMFLENF(result3);
				if (kIGIFPPMDJM2 != null)
				{
					EBCCCDFHLDC item = new EBCCCDFHLDC
					{
						MBOJBMMMKMN = result,
						AJKFHCPKDPE = true
					};
					active = true;
					item.CBJIPHODKNB = kIGIFPPMDJM2;
					list.Add(item);
					continue;
				}
				MODJOHAABAE dataById3 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(result3);
				if (dataById3 == null)
				{
					continue;
				}
				EBCCCDFHLDC item2 = new EBCCCDFHLDC
				{
					MBOJBMMMKMN = result,
					AJKFHCPKDPE = true
				};
				active = true;
				item2.FIMFBMBPEOE = dataById3;
				list.Add(item2);
				foreach (uint item7 in dataById3.OKIEGDMKKBL)
				{
					HLNADPBABED dataById4 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(item7);
					if (dataById4 != null && dataById4.HCDCPELLODK)
					{
						EBCCCDFHLDC item3 = new EBCCCDFHLDC
						{
							MBOJBMMMKMN = result,
							AJKFHCPKDPE = true
						};
						active = true;
						item3.LHCFDKAOEJJ = dataById4;
						item3.AINPKHLOLNM = (int)result3;
						list.Add(item3);
					}
				}
			}
		}
		JDENBPILABA value = null;
		if (GDHDHMKLHMI is BOMIGPKFMMI bOMIGPKFMMI)
		{
			if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN == null)
			{
				LoggerHelper.Error("扩编站数据错误 检查是否是GM关卡进入");
			}
			else
			{
				Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(bOMIGPKFMMI.JFHENJJPPGE, out value);
			}
		}
		int num2 = 0;
		for (int k = 0; k < num; k++)
		{
			if (dictionary.TryGetValue(k, out var value2) && value2.Count > 0)
			{
				if (num2 >= ANFMMFKNPKI.Count)
				{
					FBOCCJNCLND item4 = new FBOCCJNCLND(UnityEngine.Object.Instantiate(OMDJJILIELD, OMDJJILIELD.parent));
					ANFMMFKNPKI.Add(item4);
				}
				string eFBNCCHMFCE = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310036), k + 1);
				FBOCCJNCLND fBOCCJNCLND = ANFMMFKNPKI.get_Item(num2);
				fBOCCJNCLND.FPNPPHIPMGF(JMIBAFKJDJF: true);
				fBOCCJNCLND.OGGCIBGBFGL(eFBNCCHMFCE);
				fBOCCJNCLND.KALPBHHJHLF((int)LKMLFKCBOPF.BDJMJJMOJBK);
				fBOCCJNCLND.EDHBALAMNEO(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				fBOCCJNCLND.CMOAPHLBAJD(GDHDHMKLHMI.PLIAKPIMEOB);
				fBOCCJNCLND.FJCBEKEDNED(value2);
				num2++;
			}
		}
		ICKABHBMIHN?.gameObject.SetActive(active);
	}

	private void LCPLMCLEMML()
	{
		GameObject gameObject = IJFNALHAGDJ.GetComponent<ScrollListChild>().childItem.gameObject;
		BMJJMAJEEJA.gameObject.SetActive(value: false);
		if (!(gameObject == null))
		{
			Dictionary<uint, uint> KBMPACEJBDG = null;
			Dictionary<uint, uint> FOHBFOODLJC = null;
			Dictionary<uint, uint> LLKADHFPCAD = null;
			if (LKMLFKCBOPF.MCDPOOHIEMG())
			{
				MKKIKLOFOGL(gameObject, out LLKADHFPCAD);
			}
			else
			{
				NMCDMPHPILJ(gameObject, out KBMPACEJBDG, out FOHBFOODLJC, out LLKADHFPCAD);
			}
			BOOLJBEIHFD.gameObject.SetActive((KBMPACEJBDG != null && KBMPACEJBDG.Count != 0) || (FOHBFOODLJC != null && FOHBFOODLJC.Count != 0));
			PMJAKMMJKOH.gameObject.SetActive((KBMPACEJBDG != null && KBMPACEJBDG.Count != 0) || (FOHBFOODLJC != null && FOHBFOODLJC.Count != 0));
			OJPGKBIOGBN.gameObject.SetActive(LLKADHFPCAD != null && LLKADHFPCAD.Count != 0);
			BMJJMAJEEJA.gameObject.SetActive(LLKADHFPCAD != null && LLKADHFPCAD.Count != 0);
		}
	}

	private void BMGGMHLDDPN(GameObject AOEKDJEGFPJ, ref Dictionary<uint, uint> FOHBFOODLJC, ref Dictionary<uint, uint> LLKADHFPCAD)
	{
		if (LKMLFKCBOPF.NLCEOGLCJCH != 20)
		{
			return;
		}
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(LKMLFKCBOPF.IHCHOJFOAAJ);
		if (dataById == null || dataById.JBHBOPPCCAK.Count == 0)
		{
			return;
		}
		uint num = dataById.JBHBOPPCCAK[1];
		for (int num2 = LKPKEOCIFAI.KFOALMADJNO.GetList().Count - 1; num2 >= 0; num2--)
		{
			NGKADABBKCO nGKADABBKCO = LKPKEOCIFAI.KFOALMADJNO.GetList().get_Item(num2);
			if (nGKADABBKCO.BIHLIIBIOGJ == num)
			{
				if ((long)Singleton<KCNFHMGJJHM>.Instance.IFEPABCOBPB(LKMLFKCBOPF.IHCHOJFOAAJ) >= (long)nGKADABBKCO.HBAJGBJBAAD)
				{
					foreach (KeyValuePair<uint, uint> item in nGKADABBKCO.JJHIEBOLPIE)
					{
						if (!LLKADHFPCAD.ContainsKey(item.Key))
						{
							LLKADHFPCAD.Add(item.Key, item.Value);
						}
						FIGAEPEAOKO(item.Key, item.Value, AOEKDJEGFPJ, IJFNALHAGDJ, (MDGFLBGGDFO.OPJHIDONIBK)nGKADABBKCO.HBAJGBJBAAD);
					}
				}
				else
				{
					foreach (KeyValuePair<uint, uint> item2 in nGKADABBKCO.JJHIEBOLPIE)
					{
						if (!FOHBFOODLJC.ContainsKey(item2.Key))
						{
							FOHBFOODLJC.Add(item2.Key, item2.Value);
						}
						FIGAEPEAOKO(item2.Key, item2.Value, AOEKDJEGFPJ, PMJAKMMJKOH, (MDGFLBGGDFO.OPJHIDONIBK)nGKADABBKCO.HBAJGBJBAAD);
					}
				}
			}
		}
	}

	private void EBBCFPPNDJG(List<uint> CFHFDPAOPNH, string PECHCGIGDGI)
	{
		string[] array = PECHCGIGDGI.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array2.Length != 2)
			{
				continue;
			}
			uint.TryParse(array2[0], out var result);
			uint.TryParse(array2[1], out var result2);
			if (result2 != 0)
			{
				int num = CFHFDPAOPNH.IndexOf(result);
				if (num != -1)
				{
					CFHFDPAOPNH.set_Item(num, result2);
				}
			}
		}
	}

	public void PJAMNAKLOOG(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.FPGMLHJBCMP = IMBDBDFDNLH;
	}

	private void DFJPJOLDPMF(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			DebugCenter.Instance.KPEIFOJEGOH();
			Singleton<MessageSystemEx>.Instance.SendMessage(695u, null);
			Singleton<FBMILMFLJFI>.Instance.HJOAFGOEAGP(140);
		}
		else
		{
			LoggerHelper.Error("战役退出失败");
		}
	}

	private void FHFEILPGCAP()
	{
		PPLJDHLCIFP();
	}

	private void MKKIKLOFOGL(GameObject AOEKDJEGFPJ, out Dictionary<uint, uint> LLKADHFPCAD)
	{
		MMJCJHGDHGJ.CFNPGNKOOJG(IJFNALHAGDJ);
		LLKADHFPCAD = new Dictionary<uint, uint>();
		if (LKMLFKCBOPF.NLCEOGLCJCH != 30)
		{
			return;
		}
		IPEDFCLPJCD iPEDFCLPJCD = Singleton<IPEDFCLPJCD>.Instance;
		if (iPEDFCLPJCD == null)
		{
			return;
		}
		JKDALJHGKOK jKDALJHGKOK = iPEDFCLPJCD.DPBGBJIILHH(iPEDFCLPJCD.CHKKFHNDLNA.JJDBINEHHEK);
		if (jKDALJHGKOK != null)
		{
			for (int i = 0; i < jKDALJHGKOK.MEECGCEMKHE.OMLJOLDNBOE.Count; i++)
			{
				if (iPEDFCLPJCD.BAMLPONALDA())
				{
					int count = LKPKEOCIFAI.MPNKBMMMJNL.GetList().Count;
					JJNELFBHIEG dataById = LKPKEOCIFAI.MPNKBMMMJNL.GetDataById(count);
					if (dataById != null && dataById.NBFLLOOIEMA.Contains(jKDALJHGKOK.MEECGCEMKHE.OMLJOLDNBOE[i]))
					{
						continue;
					}
				}
				LLKADHFPCAD.Add(jKDALJHGKOK.MEECGCEMKHE.OMLJOLDNBOE[i], jKDALJHGKOK.MEECGCEMKHE.DNKINNAGKKE[i]);
			}
		}
		foreach (KeyValuePair<uint, uint> item in LLKADHFPCAD)
		{
			FIGAEPEAOKO(item.Key, item.Value, AOEKDJEGFPJ, IJFNALHAGDJ, MDGFLBGGDFO.OPJHIDONIBK.normal);
		}
	}

	private void JPGFNDKFNBG()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIOrderSLGSelectPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void NCHGJAMEAKH()
	{
		JMIEBBMIPAP();
		IHKEONNJLGM();
		ODHMGMOGPKH();
	}

	public FBNCONGEAON(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void JKCEMNCHDNF()
	{
		AEEDEJNLLAA.gameObject.SetActive(value: false);
		IBILKJDDIIP.gameObject.SetActive(value: false);
		if (BEPMDKGCCKN == null && OEGOLLNGIJB == null)
		{
			CNDBBOIPNFJ(PLFBHJFEGAA.Setting);
			return;
		}
		string text = "";
		uint num = 1u;
		string text2 = "";
		LEJOHEONDAO lEJOHEONDAO = null;
		uint num2 = 0u;
		if (BEPMDKGCCKN != null)
		{
			text = BEPMDKGCCKN.LPGGDAGEACI.EFBNCCHMFCE;
			num = BEPMDKGCCKN.NHGJFHDBOKM;
			text2 = BEPMDKGCCKN.MJGFNLNAMIA.EFBNCCHMFCE;
			lEJOHEONDAO = LKPKEOCIFAI.BNCKCHAJAIC.GetDataById(BEPMDKGCCKN.KOHNNDEHHJJ);
			num2 = BEPMDKGCCKN.NAFGBCMLMKL;
		}
		else
		{
			text = OEGOLLNGIJB.LPGGDAGEACI.EFBNCCHMFCE;
			num = 9901u;
			lEJOHEONDAO = LKPKEOCIFAI.BNCKCHAJAIC.GetDataById(num);
			text2 = JPKBLHJDOAI.MEKONCAOKFG(OEGOLLNGIJB.MJGFNLNAMIA);
			num2 = OEGOLLNGIJB.NAFGBCMLMKL;
		}
		DHKHAAKHMIA.text = text;
		PDNONDFAINK.gameObject.SetActive(value: false);
		CGKHHFKIMGP.gameObject.SetActive(value: false);
		HPMLJJGMIJI.gameObject.SetActive(value: false);
		EIAFCNIMGCF.gameObject.SetActive(value: false);
		BMJJMAJEEJA.gameObject.SetActive(value: false);
		OJPGKBIOGBN.gameObject.SetActive(value: false);
		NEFJCKEIBFK.gameObject.SetActive(value: false);
		OPPFLBMBLFE.gameObject.SetActive(value: false);
		GGIAJCCJGPB.gameObject.SetActive(value: true);
		IOBIPABDOIL.text = lEJOHEONDAO.LOFOELMBDBM.EFBNCCHMFCE;
		CIEEEMGDKAA.sprite = APCFNMEIDEM.IJHBKIHEMAO(lEJOHEONDAO.HJANMMINPGN);
		NEFJCKEIBFK.gameObject.SetActive(!string.IsNullOrEmpty(text2));
		OPPFLBMBLFE.gameObject.SetActive(!string.IsNullOrEmpty(text2));
		OEFPFPPICEA.text = text2;
		PICDFLDFDMD dataById = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(num2);
		List<uint> list = new List<uint>();
		Dictionary<uint, Vector2Int> dictionary = new Dictionary<uint, Vector2Int>();
		int count = dataById.OHCAABFLBFJ.Count;
		int count2 = dataById.KMNKDHIKKGL.Count;
		for (int i = 0; i < count; i++)
		{
			string[] array = dataById.OHCAABFLBFJ[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			uint num3 = uint.Parse(array[0]);
			int x = int.Parse(array[1]);
			int y = ((i < count2) ? dataById.KMNKDHIKKGL[i] : 0);
			Vector2Int value = new Vector2Int(x, y);
			list.Add(num3);
			if (!dictionary.ContainsKey(num3))
			{
				dictionary.Add(num3, value);
			}
		}
		KEHCFGPEFIP(list, dictionary);
	}

	public void JCCDLMELAGL(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			DebugCenter.Instance.KPEIFOJEGOH();
			Singleton<MessageSystemEx>.Instance.SendMessage(695u, null);
		}
		else
		{
			LoggerHelper.Error("战役退出失败");
		}
	}

	private void FBALBPFBLCH()
	{
		if (GDHDHMKLHMI == null || LKMLFKCBOPF.MCDPOOHIEMG())
		{
			return;
		}
		GameObject gameObject = FAJILBGMPFI.GetComponent<ScrollListChild>().childItem.gameObject;
		if (GDHDHMKLHMI.GGOAFPJADHM == null)
		{
			return;
		}
		List<uint> list = GDHDHMKLHMI.GGOAFPJADHM.CJMNKOPNMGO.ToList();
		if (GDHDHMKLHMI.PLIAKPIMEOB != null && GDHDHMKLHMI.PLIAKPIMEOB.FEFGJIJLBMB.Count > 0)
		{
			foreach (int item in GDHDHMKLHMI.PLIAKPIMEOB.FEFGJIJLBMB)
			{
				FCJFCGHAPFB dataById = LKPKEOCIFAI.NOOIBMODHPA.GetDataById(item);
				if (dataById == null || dataById.OPHCNFHPCBI == null)
				{
					continue;
				}
				foreach (uint item2 in dataById.OPHCNFHPCBI.CJMNKOPNMGO)
				{
					list.Add(item2);
				}
			}
		}
		if (GDHDHMKLHMI is FHGGJCMAKPP { MNLOBDNHMLN: not null } fHGGJCMAKPP)
		{
			foreach (uint item3 in fHGGJCMAKPP.MNLOBDNHMLN)
			{
				MBDIDLLOBNH dataById2 = LKPKEOCIFAI.JGKICHOOLLD.GetDataById(item3, ignoreEmpty: true);
				if (dataById2 != null && dataById2.PAPJDGEPNMB == 3001)
				{
					EBBCFPPNDJG(list, dataById2.AHPHLIONHMJ);
				}
			}
		}
		if (GDHDHMKLHMI is BOMIGPKFMMI { AJJKCKLJLEN: not null } bOMIGPKFMMI)
		{
			foreach (uint item4 in bOMIGPKFMMI.AJJKCKLJLEN)
			{
				JCCMMKKEOCC dataById3 = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(item4, ignoreEmpty: true);
				if (dataById3 != null && dataById3.PAPJDGEPNMB == 3001)
				{
					EBBCFPPNDJG(list, dataById3.AHPHLIONHMJ);
				}
			}
		}
		list = list.OrderByDescending((uint a) => HOMJKCMHFCE.NDOBIKLDOGM(a)?.EHJGHLOHAAP() ?? int.MinValue).ToList();
		foreach (uint item5 in list)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, FAJILBGMPFI);
			int aGAFLCJALKF = (int)(HOMJKCMHFCE.NNMFPIDBIOA(item5, GDHDHMKLHMI.GGOAFPJADHM)?.AIGHFDINNGE ?? 0);
			CIHPEIOOLPF(gameObject2, item5, aGAFLCJALKF);
			DJIHOGBEGHN.Add(gameObject2);
			MODJOHAABAE dataById4 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(item5, ignoreEmpty: true);
			if (dataById4 == null)
			{
				continue;
			}
			foreach (uint item6 in dataById4.OKIEGDMKKBL)
			{
				HLNADPBABED dataById5 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(item6);
				if (dataById5 != null && dataById5.HCDCPELLODK)
				{
					GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject, FAJILBGMPFI);
					CIHPEIOOLPF(gameObject3, item6, 0);
					DJIHOGBEGHN.Add(gameObject3);
				}
			}
		}
		int count = GDHDHMKLHMI.GGOAFPJADHM.CJMNKOPNMGO.Count;
		HPMLJJGMIJI.gameObject.SetActive(count != 0);
		EIAFCNIMGCF.gameObject.SetActive(count != 0);
	}

	private void FAOBJANFNEF(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(695u, null);
		}
		else
		{
			LoggerHelper.Error("战役退出失败");
		}
	}

	private void HPJDLBOCDEB(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.BFBDHJLNFPM = IMBDBDFDNLH == 1;
	}

	public void OHHNPAFOCBD(int IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH)
		{
		case 0:
			DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Performance;
			break;
		case 1:
			DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Strategy;
			break;
		case 2:
			DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Standard;
			break;
		}
	}

	private void IKFIEPADPJN()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(3300099), null, (object BPNAMLNEDMJ) =>
		{
			Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ(JCCDLMELAGL);
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}

	public void MHELACKEMEE(float IMBDBDFDNLH)
	{
		DOIAAKIFOEE.IJBCNLAHKKD = IMBDBDFDNLH;
	}

	private void NKMKAMAAGBN()
	{
		GNBBEFFALCI = UnityEngine.Object.Instantiate(ADJEAABHJLA.gameObject);
		GNBBEFFALCI.transform.SetParent(BAFGFOOACJD, worldPositionStays: false);
		GNBBEFFALCI.transform.localPosition = Vector3.zero;
		GNBBEFFALCI.transform.localScale = Vector3.one;
		LuaBindingNew component = GNBBEFFALCI.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(80024);
		component.GMBACJEEACH<Button>("mBtn_Self").onClick.AddListener(HOPHNPJOLIN);
		if (PCFBPHDJAJH == KMBGOFAPDND.DarkBattle)
		{
			GNBBEFFALCI.SetActive(BEPMDKGCCKN != null || OEGOLLNGIJB != null);
		}
		AHADMHKGPAP = UnityEngine.Object.Instantiate(ADJEAABHJLA.gameObject);
		AHADMHKGPAP.transform.SetParent(BAFGFOOACJD, worldPositionStays: false);
		AHADMHKGPAP.transform.localPosition = Vector3.zero;
		AHADMHKGPAP.transform.localScale = Vector3.one;
		LuaBindingNew component2 = AHADMHKGPAP.GetComponent<LuaBindingNew>();
		component2.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(80999);
		component2.GMBACJEEACH<Button>("mBtn_Self").onClick.AddListener(HOCLJJIKMHA);
		LLCBOJIIBJK = UnityEngine.Object.Instantiate(ADJEAABHJLA.gameObject);
		LLCBOJIIBJK.transform.SetParent(BAFGFOOACJD, worldPositionStays: false);
		LLCBOJIIBJK.transform.localPosition = Vector3.zero;
		LLCBOJIIBJK.transform.localScale = Vector3.one;
		LuaBindingNew component3 = LLCBOJIIBJK.GetComponent<LuaBindingNew>();
		component3.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(80025);
		component3.GMBACJEEACH<Button>("mBtn_Self").onClick.AddListener(GKBNBCDDIAI);
	}

	public void OLMIMNHKBJF(int IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH)
		{
		case 0:
			DOIAAKIFOEE.LDMAFDHNODL = false;
			break;
		case 1:
			DOIAAKIFOEE.LDMAFDHNODL = true;
			break;
		}
	}

	private void ONLMLIEMKMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(28007u, ONLMLIEMKMG);
		DNNCGBAAKHH iDHNLKIIHLM = (DNNCGBAAKHH)DKMPBDOFJNA.PGLIFEADPLM;
		IHNMOEOLPGL.NBALAEIFIEO().IFIDKJIOOKF(iDHNLKIIHLM);
	}

	[CompilerGenerated]
	private void GOECEEBOMKH(object BPNAMLNEDMJ)
	{
		Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ(JCCDLMELAGL);
	}

	private void JLENNCKCFPF()
	{
		DHKHAAKHMIA.text = JPKBLHJDOAI.MEKONCAOKFG(LKMLFKCBOPF.LOFOELMBDBM);
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(LDBCLOMMEJC, ignoreEmpty: true);
		if (dataById != null)
		{
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(dataById.DDEBGGPJONC);
			if (dataById2.LLCFCPHDLLG == 2)
			{
				if (dataById2.NLCEOGLCJCH == 3 || dataById2.NLCEOGLCJCH == 4)
				{
					DHKHAAKHMIA.text = JPKBLHJDOAI.MEKONCAOKFG(LKMLFKCBOPF.LOFOELMBDBM) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192091), HOMJKCMHFCE.OEFJKLGKDEC(274014));
				}
				else
				{
					DHKHAAKHMIA.text = JPKBLHJDOAI.MEKONCAOKFG(LKMLFKCBOPF.LOFOELMBDBM) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192091), HOMJKCMHFCE.OEFJKLGKDEC(103202));
				}
			}
			else if (dataById2.LLCFCPHDLLG == 3)
			{
				DHKHAAKHMIA.text = JPKBLHJDOAI.MEKONCAOKFG(LKMLFKCBOPF.LOFOELMBDBM) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192091), HOMJKCMHFCE.OEFJKLGKDEC(103203));
			}
		}
		PDNONDFAINK.text = LKMLFKCBOPF.CLPIBAHMDDP;
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE fKMDMJMFIOE)
		{
			OLHHEFFNOKP dataById3 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(fKMDMJMFIOE.PHFCPKNENHD);
			if (dataById3 != null)
			{
				DHKHAAKHMIA.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
				PDNONDFAINK.text = dataById3.CLPIBAHMDDP.EFBNCCHMFCE;
			}
		}
		AEEDEJNLLAA.gameObject.SetActive(value: false);
		CGKHHFKIMGP.gameObject.SetActive(value: false);
		HPMLJJGMIJI.gameObject.SetActive(value: false);
		EIAFCNIMGCF.gameObject.SetActive(value: false);
		BMJJMAJEEJA.gameObject.SetActive(value: false);
		OJPGKBIOGBN.gameObject.SetActive(value: false);
		NEFJCKEIBFK.gameObject.SetActive(value: false);
		OPPFLBMBLFE.gameObject.SetActive(value: false);
		if (PCFBPHDJAJH == KMBGOFAPDND.Pvp)
		{
			GANNLDNCAPF.text = HOMJKCMHFCE.OEFJKLGKDEC(120071);
		}
		IKHBLHEBDKA();
		FBALBPFBLCH();
		LCPLMCLEMML();
		if (LKMLFKCBOPF.NLCEOGLCJCH == 50)
		{
			JMJJFNFMHJH.gameObject.SetActive(value: true);
			KFHAHOICAOI.gameObject.SetActive(value: true);
			HPMLJJGMIJI.gameObject.SetActive(value: false);
			EIAFCNIMGCF.gameObject.SetActive(value: false);
			NCHGJAMEAKH();
		}
		else
		{
			JMJJFNFMHJH.gameObject.SetActive(value: false);
			KFHAHOICAOI.gameObject.SetActive(value: false);
			KOJHCBMOLJE.gameObject.SetActive(value: false);
		}
		EGFLKAMCDOE.KJKHOEOBEPE(GDHDHMKLHMI?.BPGBGHNBPBI?.HeroChapter?.BMHJNOCAMED ?? false);
	}

	public void GBKNFNJDFIK(float IMBDBDFDNLH)
	{
		DOIAAKIFOEE.BFGNNBJIFNA = IMBDBDFDNLH;
	}

	private void CIKHILHIACA()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(3010), null, FALIHBMFEMN, GFFEPGDBKDC, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void PHBNCOHFAPB(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.FNPFFHAGKMJ = IMBDBDFDNLH;
	}

	private void LJGMMCCJCNA()
	{
		DOIAAKIFOEE.PJPPBEMAMON = false;
	}

	private void MFHKLOCOCCF(OIJFLKHENML OEDJAIAEONJ, int KKNJLNOCKJM)
	{
		if (OEDJAIAEONJ.PAPJDGEPNMB == 10)
		{
			Singleton<BAOMMGKLFOI>.Instance.NFGAIENEODE((uint)OEDJAIAEONJ.FJOHFBDLKDH[0], KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else
		{
			NLMJDPDDGON.JLKLAKGIIAK(OEDJAIAEONJ, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 1001uL, null, LEOJMAMPPDH: true);
		}
	}

	public void LIGJMLBBGME(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.BMMABFOLLPO = IMBDBDFDNLH;
	}

	public void FLOHHDCMMJC(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.MEFGNCFIJIH = IMBDBDFDNLH == 0;
	}

	private void HOPHNPJOLIN()
	{
		CNDBBOIPNFJ(PLFBHJFEGAA.LevelInfo);
	}

	private void MFHFDKPBMNL()
	{
		DHBFIKPGLLK = new GHIHJLPDCBB();
		DHBFIKPGLLK.BECGLGNGOJH(GCEOELNLMFF);
		DHBFIKPGLLK.LPGHBBNLIFA(this);
		Transform parent = KMJIHGABOMM.Find("GmRoot");
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("GameCommand/Btn_GMBattleEnter.prefab");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		PMJCMNBFAGL = gameObject.GetComponent<Button>();
		PMJCMNBFAGL.onClick.AddListener(JPGFNDKFNBG);
		GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("GameCommand/Btn_GMDzEnter.prefab");
		gameObject2.transform.SetParent(parent, worldPositionStays: false);
		FLGMIKIPAPI = gameObject2.GetComponent<Button>();
		FLGMIKIPAPI.onClick.AddListener(EJJPMIFOHJF);
	}

	public void OGCJMAINMNN(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			DebugCenter.Instance.KPEIFOJEGOH();
			Singleton<MessageSystemEx>.Instance.SendMessage(660u, null);
			if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH == 50)
			{
				Singleton<KILGDGPEMBF>.Instance.EGAAOGADCGG();
			}
		}
		else
		{
			LoggerHelper.Error("战役退出失败");
		}
	}

	private void OBNFFBFAECP()
	{
		foreach (FBOCCJNCLND item in ANFMMFKNPKI)
		{
			item.MHEEICBDOEE();
		}
		ANFMMFKNPKI.Clear();
		foreach (PCIJOMHBKIE item2 in KPNMPENKPAE)
		{
			item2.MHEEICBDOEE();
		}
		KPNMPENKPAE.Clear();
		foreach (JAMJMACGPJK item3 in CLCFKFDJPAF)
		{
			item3.MHEEICBDOEE();
		}
		CLCFKFDJPAF.Clear();
	}

	protected override void FALCDMCOLAO()
	{
		if (PCFBPHDJAJH == KMBGOFAPDND.DarKov)
		{
			ANONFFFAHIH.GCOIBHGFMOC(CBDAOOCJGCJ.Setting);
		}
		HGNAHHMJPDP hGNAHHMJPDP = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<HGNAHHMJPDP>();
		if (hGNAHHMJPDP != null)
		{
			hGNAHHMJPDP.GABIINNFGKN = false;
		}
		Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK = true;
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PMJCMNBFAGL.gameObject);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FLGMIKIPAPI.gameObject);
		PMJCMNBFAGL = null;
		FLGMIKIPAPI = null;
		foreach (GameObject item in LCNNKEGKEOK)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		LCNNKEGKEOK.Clear();
		foreach (CBCOKFEFNJB item2 in LMIEHIJAOEM)
		{
			foreach (GameObject item3 in item2.BDKOBDAHJIP)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item3);
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2.ILHIDNHECAC.gameObject);
		}
		foreach (GameObject item4 in AJDEAOJGHBK)
		{
			UnityEngine.Object.Destroy(item4);
		}
		foreach (GameObject item5 in DJIHOGBEGHN)
		{
			UnityEngine.Object.Destroy(item5);
		}
		LLNMHHHFFGB?.KCICKABIJBJ();
		CIIFPFHHDNK.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (BJMBPMHMJLF != null)
		{
			BJMBPMHMJLF.GCOIBHGFMOC();
			BJMBPMHMJLF = null;
		}
		LMIEHIJAOEM.Clear();
		MODICEEOPPK();
		UnityEngine.Object.Destroy(GNBBEFFALCI);
		UnityEngine.Object.Destroy(LLCBOJIIBJK);
		UnityEngine.Object.Destroy(AHADMHKGPAP);
		OBNFFBFAECP();
		DHBFIKPGLLK?.GCOIBHGFMOC();
		if (PCFBPHDJAJH == KMBGOFAPDND.NormalBattle || PCFBPHDJAJH == KMBGOFAPDND.Pvp)
		{
			CriWareAudioController.ABADEFIJMAL(AIHNDAKLADB: false);
		}
	}

	private void OECLHABLJBK(int MHNEDBJJAJC, int HIAOAPEBEFG, int AGAFLCJALKF = 0, int PAPNJOHELJJ = 0)
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.GLFBKBMLNJM((uint)MHNEDBJJAJC);
		List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		list.Clear();
		if (gEDOJPFMCMG != null)
		{
			foreach (FPJOLKOMCBK item in gEDOJPFMCMG.DIKIAIPKKEG)
			{
				list.Add(item.MCECGOJNAPA);
			}
		}
		int aINPKHLOLNM = 0;
		if (gEDOJPFMCMG is OAPGPFCGHPA oAPGPFCGHPA)
		{
			aINPKHLOLNM = (int)oAPGPFCGHPA.MJKGBIBNEHC.MCGAGLHLLPG;
		}
		Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO(MHNEDBJJAJC, HIAOAPEBEFG, KOOODOBOGBA.OFPKOLFGBEM.BattleUI, APCAIDKNHLB, AGAFLCJALKF, PAPNJOHELJJ, list, aINPKHLOLNM);
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list);
	}

	private bool NBCCIDFPGJF()
	{
		if (GDHDHMKLHMI.PLIAKPIMEOB.NLCEOGLCJCH == 24 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH)
		{
			return true;
		}
		return false;
	}

	private void BCABDJIDJOH()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(381107), HOMJKCMHFCE.OEFJKLGKDEC(381108), null, (object BPNAMLNEDMJ) =>
		{
			Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ(NNHKNEBECIB);
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}

	public void EGPPBBPPONG(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.HGLFLOIKNKO = IMBDBDFDNLH == 0;
	}

	public void MICLJGDCJJP(int IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH)
		{
		case 0:
			DOIAAKIFOEE.NMCKCGOLLLK = true;
			break;
		case 1:
			DOIAAKIFOEE.NMCKCGOLLLK = false;
			break;
		}
		long? num = Singleton<MFLIDGNAOFD>.Instance.CBJLMLNMMDA?.MKFKIGOPDGB?.Id;
		if (!num.HasValue)
		{
			num = Singleton<MFLIDGNAOFD>.Instance.PCCFJANHIDM?.MKFKIGOPDGB?.Id;
		}
		uint? num2 = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB?.BJHIGAPDGBP;
		OIIOOCMHDAO.EDGILLAOMKA(FHHHHHIMABG: Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB?.PAPJDGEPNMB ?? 0, LNNJAJPDCIK: DOIAAKIFOEE.NMCKCGOLLLK, PAPNJOHELJJ: num2 ?? 0, GOABFOMAKED: num ?? 0);
		Singleton<MessageSystemEx>.Instance.SendMessage(101208u, DOIAAKIFOEE.NMCKCGOLLLK);
	}

	[CompilerGenerated]
	private void PKKMGEKLPOA(object BLBAOLKJKLI)
	{
		if (LHCIBKEBMLM)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.GNIMGCPOOOO)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101203u, null);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(51u, JPKGADFIJAC.UserSetFinish, EDJAKPLCBOF.StageWin);
			}
		}
		else
		{
			Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ(OGCJMAINMNN);
		}
		PPLJDHLCIFP();
	}

	private void AHHPINFKIAA()
	{
		DOIAAKIFOEE.BNDFCFKDLHG = !DOIAAKIFOEE.BNDFCFKDLHG;
	}

	private void PPLJDHLCIFP()
	{
		Singleton<OGNDAJIEOHA>.Instance.DOKMAFJFFFB = true;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(1, HFAKLOGEFPC);
	}

	private void PNKBHENOBMN()
	{
		AEEDEJNLLAA.gameObject.SetActive(value: false);
		CGKHHFKIMGP.gameObject.SetActive(value: false);
		IBILKJDDIIP.gameObject.SetActive(value: true);
		EKBJDDNCPOP(LKMLFKCBOPF.IHCHOJFOAAJ, (GDHDHMKLHMI as JGMDPBACENB).MLEEBIJAMKI);
	}

	private void ELCELMFIAHD()
	{
		RepeatedField<uint> repeatedField = LKMLFKCBOPF.EODFAJBFABI;
		uint jNIMIONKABO = 0u;
		if (IMBAOKAEAEB != null)
		{
			jNIMIONKABO = ((GDHDHMKLHMI == null || !GDHDHMKLHMI.NBBFFJLIFIC) ? IMBAOKAEAEB.ILCLKEOEEBF : IMBAOKAEAEB.PGDHDKJAHLN);
		}
		if (repeatedField.Count > 0)
		{
			uint num = 0u;
			foreach (uint item2 in repeatedField)
			{
				GameObject item = HJLFADONIJN(item2, jNIMIONKABO, num);
				AJDEAOJGHBK.Add(item);
				num++;
			}
		}
		AEEDEJNLLAA.gameObject.SetActive(AJDEAOJGHBK.Count != 0);
		CGKHHFKIMGP.gameObject.SetActive(AJDEAOJGHBK.Count != 0);
		IBILKJDDIIP.gameObject.SetActive(value: false);
	}

	private void PHHFGBIIAFB()
	{
		Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ(DFJPJOLDPMF);
	}

	private void PNKKDHEBPEE(object BLBAOLKJKLI)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101162u, null);
		DKFMJIMEKBK.APBPGCIAAJM();
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.OfflineBattle, null, KLPOLAPCBLG: true, JBHNDMEFFFM: true);
			return;
		}
		if (PCFBPHDJAJH == KMBGOFAPDND.DarKov)
		{
			NHIBELGILON CS_0024_003C_003E8__locals4 = new NHIBELGILON();
			CS_0024_003C_003E8__locals4.finished = false;
			Action action = () =>
			{
				if (CS_0024_003C_003E8__locals4.finished)
				{
					return;
				}
				CS_0024_003C_003E8__locals4.finished = true;
				try
				{
					Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
				}
				catch
				{
				}
			};
			try
			{
				DMAIBPDOCDD.MHLBKMBMMJI?.JJAAEHGJFOB(EDABJLJPCOI.ExitTypeNormal, (int code) =>
				{
					CS_0024_003C_003E8__locals4.finished = true;
				});
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[BattleSettingPanel] ExitDarKovGame exception: {arg}");
				action();
				return;
			}
			PPLJDHLCIFP();
			return;
		}
		if (PCFBPHDJAJH == KMBGOFAPDND.NormalBattle || PCFBPHDJAJH == KMBGOFAPDND.Pvp)
		{
			if (PCFBPHDJAJH == KMBGOFAPDND.Pvp)
			{
				LPODCIIGHID.LAJFHCIHOJL(AFKDMDMGOAJ.MsgScStageResult, (PCOILLAMMGA scStageResult) =>
				{
					// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
					LPODCIIGHID.GGBAEPMBPOH<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, _003C_003Ec._003C_003E9.FLEAOPMKCOJ);
					DNJBEJGCEKM message = new DNJBEJGCEKM(601u, scStageResult, 0u) { ["FinishReason"] = JPKGADFIJAC.None };
					Singleton<MessageSystemEx>.Instance.SendMessage(message);
					CGBMGEDJEOK.BGDBJAEOCMN(1020197);
				});
			}
			else
			{
				if (LKMLFKCBOPF != null && LKMLFKCBOPF.PAPJDGEPNMB == 53)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(51u, JPKGADFIJAC.UserSetFinish, EDJAKPLCBOF.StageWin);
					PPLJDHLCIFP();
					return;
				}
				if (LKMLFKCBOPF == null || LKMLFKCBOPF.NLCEOGLCJCH != 34)
				{
					Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
				}
			}
			Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ(OGCJMAINMNN);
			return;
		}
		if (MMAFNINKHLF)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(221044u, this, true);
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object o) =>
			{
				_ = 4;
				_ = 3;
				/*Error near IL_0002: Unknown opcode: 0xEF*/;
			});
		}
		else
		{
			JCFBEKBMEJI.FHOBGFIKJAG.PAIHKGNHBAG();
		}
		FOECGALBCMA = false;
		PPLJDHLCIFP();
	}

	private void IHKEONNJLGM()
	{
		List<uint> list = new List<uint>();
		foreach (PCIJOMHBKIE item in KPNMPENKPAE)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (GDHDHMKLHMI.GGOAFPJADHM != null)
		{
			foreach (uint item2 in GDHDHMKLHMI.GGOAFPJADHM.PLPJIDFANEB)
			{
				AHPDGDEPHKO dataById = LKPKEOCIFAI.ECOINIOPLML.GetDataById(item2);
				if (dataById == null)
				{
					continue;
				}
				foreach (uint item3 in dataById.EDNMOGOFAGA)
				{
					if (!list.Contains(item3))
					{
						list.Add(item3);
					}
				}
			}
		}
		int count = list.Count;
		bool flag = count > 0;
		KFHAHOICAOI.gameObject.KLCJCELOAKB(flag);
		if (!flag)
		{
			return;
		}
		HLFBPLLCDGF CS_0024_003C_003E8__locals2 = new HLFBPLLCDGF();
		CS_0024_003C_003E8__locals2.param = new AKIONMDGAAB(list);
		for (int i = 0; i < count; i++)
		{
			uint iHCHOJFOAAJ = list.get_Item(i);
			if (i >= KPNMPENKPAE.Count)
			{
				PCIJOMHBKIE pCIJOMHBKIE = new PCIJOMHBKIE(UnityEngine.Object.Instantiate(MOKPMLFCGIC, MOKPMLFCGIC.parent));
				KPNMPENKPAE.Add(pCIJOMHBKIE);
				MHCKECCEIAH.DCCGIKDBLPO(pCIJOMHBKIE.BHMBNPHKLKN).onClick = (GameObject o) =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteSkillDetailDialog, CS_0024_003C_003E8__locals2.param, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				};
			}
			PCIJOMHBKIE pCIJOMHBKIE2 = KPNMPENKPAE.get_Item(i);
			pCIJOMHBKIE2.FPNPPHIPMGF(JMIBAFKJDJF: true);
			pCIJOMHBKIE2.PKBKGFGNFBL(iHCHOJFOAAJ, LKMLFKCBOPF.PAPJDGEPNMB);
		}
	}

	private void EJJPMIFOHJF()
	{
		if (PCFBPHDJAJH == KMBGOFAPDND.DarKov)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarKovCommandGMDialog, null, 0u, HFAKLOGEFPC);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDzCommandGMDIalog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	private void KMDLPKKMIKO()
	{
		if (GDHDHMKLHMI is JGMDPBACENB)
		{
			PNKBHENOBMN();
			return;
		}
		for (int num = AJDEAOJGHBK.Count - 1; num > -1; num--)
		{
			UnityEngine.Object.Destroy(AJDEAOJGHBK.get_Item(num));
			AJDEAOJGHBK.RemoveAt(num);
		}
		ELCELMFIAHD();
	}

	public void NAFHMDIJNKI(int IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH)
		{
		case 0:
			DOIAAKIFOEE.NKHPFEJAKMB = 40f;
			DOIAAKIFOEE.JJCKEGMLLEG = DOIAAKIFOEE.HLGMCCPMDPJ;
			DOIAAKIFOEE.MEADEDBENEP = false;
			break;
		case 1:
			DOIAAKIFOEE.NKHPFEJAKMB = 40f;
			DOIAAKIFOEE.JJCKEGMLLEG = DOIAAKIFOEE.APPKFCMCALF;
			DOIAAKIFOEE.MEADEDBENEP = false;
			break;
		case 2:
			DOIAAKIFOEE.NKHPFEJAKMB = 40f;
			DOIAAKIFOEE.JJCKEGMLLEG = DOIAAKIFOEE.OJGNEOGHMAJ;
			DOIAAKIFOEE.MEADEDBENEP = false;
			break;
		case 3:
			DOIAAKIFOEE.MEADEDBENEP = true;
			break;
		}
	}

	private void HHJJLJIAPOM()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH { OFCHBADIANN: MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final } cEGMFEDDFFH)
		{
			GHKPLONLHHN gHKPLONLHHN = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG()?.EDAPDGLIPPA(cEGMFEDDFFH.AKNBEFCHJDP);
			if (gHKPLONLHHN != null)
			{
				CIIFPFHHDNK.KJKHOEOBEPE(JLDANEKNAAH: true);
				List<IFJCCKIFPHC> kELPFEGAMKM = Singleton<KILGDGPEMBF>.Instance.EDAEPNMJCCI(gHKPLONLHHN.KABBNFMANJB);
				BJMBPMHMJLF = new BJMBPMHMJLF(CIIFPFHHDNK, kELPFEGAMKM, CAMBILGFDME);
				AEEDEJNLLAA.gameObject.SetActive(value: true);
			}
		}
	}

	public void FMLIMFHMJBM(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.PNAIJIOMCBO = IMBDBDFDNLH;
	}

	private void GKBNBCDDIAI()
	{
		CNDBBOIPNFJ(PLFBHJFEGAA.Setting);
	}

	private unsafe void NMCDMPHPILJ(GameObject AOEKDJEGFPJ, out Dictionary<uint, uint> KBMPACEJBDG, out Dictionary<uint, uint> FOHBFOODLJC, out Dictionary<uint, uint> LLKADHFPCAD)
	{
		MMJCJHGDHGJ.CFNPGNKOOJG(PMJAKMMJKOH);
		MMJCJHGDHGJ.CFNPGNKOOJG(IJFNALHAGDJ);
		KBMPACEJBDG = new Dictionary<uint, uint>();
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
		if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG <= 1)
		{
			foreach (KeyValuePair<uint, uint> item in LKMLFKCBOPF.DFIPPKOLGFJ)
			{
				KBMPACEJBDG.Add(item.Key, item.Value);
			}
			if (LKMLFKCBOPF.HKJMPPKDFGE != 0)
			{
				if (KBMPACEJBDG.ContainsKey(200u))
				{
					KBMPACEJBDG.get_Item(200u) += LKMLFKCBOPF.HKJMPPKDFGE;
				}
				else
				{
					KBMPACEJBDG.set_Item(200u, LKMLFKCBOPF.HKJMPPKDFGE);
				}
			}
			if (LKMLFKCBOPF.JFBEIMIBHPP != 0)
			{
				if (KBMPACEJBDG.ContainsKey(231u))
				{
					KBMPACEJBDG.get_Item(231u) += LKMLFKCBOPF.JFBEIMIBHPP;
				}
				else
				{
					KBMPACEJBDG.set_Item(231u, LKMLFKCBOPF.JFBEIMIBHPP);
				}
			}
			if (LKMLFKCBOPF.PAPJDGEPNMB == 25)
			{
				CHJMLOONCMJ dataById = LKPKEOCIFAI.OAFJBGCDHOD.GetDataById(LKMLFKCBOPF.IHCHOJFOAAJ);
				if (dataById != null)
				{
					for (int i = 0; i < dataById.NLDIEBOKMDP.OMLJOLDNBOE.Count; i++)
					{
						if (!KBMPACEJBDG.ContainsKey(dataById.NLDIEBOKMDP.OMLJOLDNBOE[i]))
						{
							KBMPACEJBDG.Add(dataById.NLDIEBOKMDP.OMLJOLDNBOE[i], dataById.NLDIEBOKMDP.DNKINNAGKKE[i]);
						}
						else
						{
							KBMPACEJBDG.get_Item(dataById.NLDIEBOKMDP.OMLJOLDNBOE[i]) += dataById.NLDIEBOKMDP.DNKINNAGKKE[i];
						}
					}
				}
			}
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is JAMGAJBMFHB jAMGAJBMFHB)
			{
				EBOKHIFNPPP dataById2 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(jAMGAJBMFHB.IKFEJIEOGIP + 1);
				if (dataById2 != null)
				{
					uint num = dataById2.DDDLGPNEFMO;
					AJCEGLMBBPF dataById3 = LKPKEOCIFAI.EKGJDEEFFGE.GetDataById(jAMGAJBMFHB.OMPKIALFHKL);
					if (dataById3 != null)
					{
						for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
						{
							CLCBDIAMJNJ dataById4 = LKPKEOCIFAI.JIIBEHMEEEI.GetDataById(dataById3.BJHIGAPDGBP[j]);
							if (dataById4.HFPBPPFINMM != num)
							{
								continue;
							}
							foreach (KeyValuePair<uint, uint> item2 in dataById4.JFGHHJELNNG)
							{
								if (!KBMPACEJBDG.ContainsKey(item2.Key))
								{
									KBMPACEJBDG.Add(item2.Key, item2.Value);
								}
								else
								{
									KBMPACEJBDG.get_Item(item2.Key) += item2.Value;
								}
							}
							break;
						}
					}
				}
			}
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE fKMDMJMFIOE)
			{
				OLHHEFFNOKP dataById5 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(fKMDMJMFIOE.PHFCPKNENHD);
				if (dataById5 != null)
				{
					for (int k = 0; k < dataById5.KKGGKIDOGJK.OMLJOLDNBOE.Count; k++)
					{
						uint key = dataById5.KKGGKIDOGJK.OMLJOLDNBOE[k];
						uint num2 = dataById5.KKGGKIDOGJK.DNKINNAGKKE[k];
						if (!KBMPACEJBDG.ContainsKey(key))
						{
							KBMPACEJBDG.Add(key, num2);
						}
						else
						{
							KBMPACEJBDG.get_Item(key) += num2;
						}
					}
				}
			}
		}
		foreach (KeyValuePair<uint, uint> item3 in ((IEnumerable<KeyValuePair<uint, uint>>)KBMPACEJBDG).OrderBy((Func<KeyValuePair<uint, uint>, int>)((KeyValuePair<uint, uint> p) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Stack underflow*/;
			_ = 33;
			/*Error near IL_000b: Unknown opcode: 0xAA*/;
		})).ThenByDescending((Func<KeyValuePair<uint, uint>, int>)((KeyValuePair<uint, uint> p) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Stack underflow*/;
			_ = 33;
			/*Error near IL_000b: Unknown opcode: 0xAA*/;
		})).ThenByDescending((KeyValuePair<uint, uint> p) => p.Key)
			.ToDictionary((KeyValuePair<uint, uint> p) => p.Key, (KeyValuePair<uint, uint> o) => o.Value))
		{
			FIGAEPEAOKO(item3.Key, item3.Value, AOEKDJEGFPJ, PMJAKMMJKOH, MDGFLBGGDFO.OPJHIDONIBK.firstDrop);
		}
		FOHBFOODLJC = new Dictionary<uint, uint>();
		if (BPNOGEEJGHH())
		{
			foreach (KeyValuePair<uint, uint> item4 in LKMLFKCBOPF.AKMOGJKMKAM)
			{
				FIGAEPEAOKO(item4.Key, item4.Value, AOEKDJEGFPJ, PMJAKMMJKOH, MDGFLBGGDFO.OPJHIDONIBK.extra);
				FOHBFOODLJC.Add(item4.Key, item4.Value);
			}
		}
		LLKADHFPCAD = new Dictionary<uint, uint>();
		if (LKMLFKCBOPF.PAPJDGEPNMB == 24 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH)
		{
			JNEFJMNGPKP dataById6 = LKPKEOCIFAI.FCCCAINBLMC.GetDataById(Singleton<KILGDGPEMBF>.Instance.ALHOEGLGBIO);
			if (dataById6 != null)
			{
				for (int num3 = 0; num3 < dataById6.BJHIGAPDGBP.Count; num3++)
				{
					CAOMBOFJEJO dataById7 = LKPKEOCIFAI.NOIHINLJBAF.GetDataById(dataById6.BJHIGAPDGBP[num3]);
					if (dataById7 == null)
					{
						continue;
					}
					foreach (uint item5 in dataById7.NLDIEBOKMDP.OMLJOLDNBOE)
					{
						if (!LLKADHFPCAD.ContainsKey(item5))
						{
							LLKADHFPCAD.Add(item5, 0u);
						}
					}
				}
			}
		}
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is JAMGAJBMFHB jAMGAJBMFHB2)
		{
			EBOKHIFNPPP dataById8 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(jAMGAJBMFHB2.IKFEJIEOGIP + 1);
			if (dataById8 != null)
			{
				foreach (KeyValuePair<uint, uint> item6 in dataById8.PGHMPHGMIDB)
				{
					if (!LLKADHFPCAD.ContainsKey(item6.Key))
					{
						LLKADHFPCAD.Add(item6.Key, item6.Value);
					}
					else
					{
						LLKADHFPCAD.get_Item(item6.Key) += item6.Value;
					}
				}
			}
		}
		foreach (KeyValuePair<uint, uint> item7 in LKMLFKCBOPF.POADAGNMMJL)
		{
			if (!LLKADHFPCAD.ContainsKey(item7.Key))
			{
				LLKADHFPCAD.Add(item7.Key, item7.Value);
			}
			else
			{
				LLKADHFPCAD.set_Item(item7.Key, LLKADHFPCAD.get_Item(item7.Key) + item7.Value);
			}
		}
		if (!LLKADHFPCAD.ContainsKey(200u) && LKMLFKCBOPF.GOLBJICPKEE != 0)
		{
			LLKADHFPCAD.Add(200u, LKMLFKCBOPF.GOLBJICPKEE);
		}
		if (!LLKADHFPCAD.ContainsKey(231u) && LKMLFKCBOPF.NEBFFEHLCFC != 0)
		{
			LLKADHFPCAD.Add(231u, LKMLFKCBOPF.NEBFFEHLCFC);
		}
		Dictionary<uint, uint> LLKADHFPCAD2 = ((IEnumerable<KeyValuePair<uint, uint>>)LLKADHFPCAD).OrderBy((Func<KeyValuePair<uint, uint>, int>)((KeyValuePair<uint, uint> p) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Stack underflow*/;
			_ = 33;
			/*Error near IL_000b: Unknown opcode: 0xAA*/;
		})).ThenByDescending((Func<KeyValuePair<uint, uint>, int>)((KeyValuePair<uint, uint> p) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Stack underflow*/;
			_ = 33;
			/*Error near IL_000b: Unknown opcode: 0xAA*/;
		})).ThenByDescending((KeyValuePair<uint, uint> p) => p.Key)
			.ToDictionary((KeyValuePair<uint, uint> p) => p.Key, (KeyValuePair<uint, uint> o) => o.Value);
		if (Enumerable.Count(LLKADHFPCAD2) != 0)
		{
			foreach (KeyValuePair<uint, uint> item8 in LLKADHFPCAD2)
			{
				FIGAEPEAOKO(item8.Key, item8.Value, AOEKDJEGFPJ, IJFNALHAGDJ, MDGFLBGGDFO.OPJHIDONIBK.normal);
			}
		}
		BMGGMHLDDPN(AOEKDJEGFPJ, ref FOHBFOODLJC, ref LLKADHFPCAD2);
	}

	private void NANNHNHKHGO()
	{
		DHBFIKPGLLK?.KOEBHNEGABE();
	}

	private void GFMFPKBJIGC(KeyValuePair<string, int> CHAHKBPGMPI, KeyValuePair<string, int> MIJLBKFOIMN)
	{
	}

	private void BPMCABGCAHE(EBCJIPKAPGO.FKLBLEGNADL LMOONMLLJEB)
	{
		EBCJIPKAPGO.CDBMPCFCPOC(LMOONMLLJEB);
	}

	public void OEIKECCGOID(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.GBHNNEPCAEG = IMBDBDFDNLH == 0;
	}

	public void KAHBHPGAEHK(int IMBDBDFDNLH)
	{
		DOIAAKIFOEE.MLFKOCCGEKG = IMBDBDFDNLH == 0;
	}

	protected override void FAGHHFMMNLH()
	{
		if (MDOEPDEILIN != null)
		{
			MMDHPEANCCK = MDOEPDEILIN as object[];
			PCFBPHDJAJH = (KMBGOFAPDND)MMDHPEANCCK[0];
			LHCIBKEBMLM = (bool)MMDHPEANCCK[1];
		}
		if (PCFBPHDJAJH == KMBGOFAPDND.DarKov)
		{
			APCAIDKNHLB = IPJEBGDPLAL.DarkzoneStage;
			LKMLFKCBOPF = null;
		}
		if (PCFBPHDJAJH == KMBGOFAPDND.DarkBattle)
		{
			FOECGALBCMA = true;
			_ = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
			IIOGOAAHIJH iIOGOAAHIJH = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as IIOGOAAHIJH;
			LKMLFKCBOPF = iIOGOAAHIJH.JPAPDACHEFJ;
			APCAIDKNHLB = IPJEBGDPLAL.DarkzoneStage;
			MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "BtnHome").gameObject.SetActive(value: false);
			if (Singleton<MHKKEJFMAOI>.Instance.OCFHIJNPJPC != 0)
			{
				BEPMDKGCCKN = LKPKEOCIFAI.HCAJCEKLMPL.GetDataById(Singleton<MHKKEJFMAOI>.Instance.OCFHIJNPJPC, ignoreEmpty: true);
			}
			GDHDHMKLHMI = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
			IHCAHADMINO = false;
			if (GDHDHMKLHMI is PEDGCHGFPEJ pEDGCHGFPEJ && LHCIBKEBMLM)
			{
				IHCAHADMINO = pEDGCHGFPEJ.KOLEDHCJDPL;
			}
		}
		else if (PCFBPHDJAJH == KMBGOFAPDND.NormalBattle || PCFBPHDJAJH == KMBGOFAPDND.Pvp)
		{
			GDHDHMKLHMI = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
			LKMLFKCBOPF = GDHDHMKLHMI.PLIAKPIMEOB;
			LDBCLOMMEJC = GDHDHMKLHMI.BNFDLPKJGHE;
			Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
			if (GDHDHMKLHMI is NLJMIDDLAFP nLJMIDDLAFP)
			{
				IMBAOKAEAEB = nLJMIDDLAFP.MEFJMGAHFDG;
			}
			else
			{
				IMBAOKAEAEB = null;
			}
		}
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		BFBGCNDLEMD = KMJIHGABOMM.GetComponent<HIDInputBindPage>();
		HKJOMOODLKA = component.GMBACJEEACH<Button>("CancelButton");
		PJDKHNFAIBG = component.JOKJKBCBJAG("TransDropDownList").GetComponent<RectTransform>();
		BAFGFOOACJD = component.JOKJKBCBJAG("TransLeftTabContent").transform;
		ADJEAABHJLA = BAFGFOOACJD.GetComponent<ScrollListChild>().childItem;
		OHNPGGKAKEO = component.JOKJKBCBJAG("TransSetting").transform;
		GCEOELNLMFF = component.JOKJKBCBJAG("TransSettingNew").transform;
		MIJEPBGGMOK = component.JOKJKBCBJAG("TransLevelInfo").transform;
		OEFPFPPICEA = component.GMBACJEEACH<Text>("LevelInforText");
		DHKHAAKHMIA = component.GMBACJEEACH<Text>("StageNameText");
		CGKHHFKIMGP = component.JOKJKBCBJAG("TransTargetList").transform;
		NHNEGIJAJOE = CGKHHFKIMGP.GetComponent<ScrollListChild>().childItem.gameObject;
		EIAFCNIMGCF = component.JOKJKBCBJAG("TransEnemyInfoList").transform;
		FAJILBGMPFI = component.JOKJKBCBJAG("TransEnemyInfoListContent").transform;
		LNCKJOIKFML = component.GMBACJEEACH<Button>("RestartBattle");
		FNOGPLNEJPO = component.GMBACJEEACH<Button>("ExitBattle");
		GIKGNNJGECP = component.GMBACJEEACH<Button>("ContinueBattle");
		DEONOKBFIPA = component.GMBACJEEACH<Transform>("BtnContinueParent");
		EDHHGNJKFLF = component.GMBACJEEACH<Button>("mBtnSettlement");
		NJIDEFKJICC = component.GMBACJEEACH<Button>("mBtnLeave");
		MCCKKEMEHHI = component.GMBACJEEACH<Button>("mBtnRevival");
		MFMAGKNKKJF = component.GMBACJEEACH<Button>("mBtnAbandon");
		HEGCJCMIHNM = component.GMBACJEEACH<Button>("mBtnOutage");
		BMJJMAJEEJA = component.JOKJKBCBJAG("TransItemDropList").transform;
		IJFNALHAGDJ = component.JOKJKBCBJAG("TransItemDropContent").transform;
		BOOLJBEIHFD = component.JOKJKBCBJAG("TransItemFirstDropTxt").transform;
		PMJAKMMJKOH = component.JOKJKBCBJAG("TransItemFirstDropContent").transform;
		AEEDEJNLLAA = component.JOKJKBCBJAG("TransTxtTarget").transform;
		HPMLJJGMIJI = component.JOKJKBCBJAG("TransTxtEnemy").transform;
		OJPGKBIOGBN = component.JOKJKBCBJAG("TransTxtDropItem").transform;
		NEFJCKEIBFK = component.JOKJKBCBJAG("TransTxtDescription").transform;
		OPPFLBMBLFE = component.JOKJKBCBJAG("TransTextDescriptionParent").transform;
		EMIALHGOBLI = component.JOKJKBCBJAG("TxtTargetTitle") as Text;
		OPEAKCPBOHH = component.JOKJKBCBJAG("TxtEnemyInfoTitle") as Text;
		KHHGONGEGNH = component.JOKJKBCBJAG("TxtItemFirstTitle") as Text;
		MGMGJDGAFIH = component.JOKJKBCBJAG("TxtDropItemTitle") as Text;
		MABGBIBOAPA = component.JOKJKBCBJAG("mTrans_GlobalEvents") as Transform;
		DGJNOPOFOLL = component.JOKJKBCBJAG("mTrans_RandomEvents") as Transform;
		EGBHIGAGLON = component.JOKJKBCBJAG("mBtn_GlobalBtnInfo") as GFButton;
		HFEBJODAICH = component.JOKJKBCBJAG("mTextFit_GlobalEventDesc") as TextFit;
		KNHLODPCEDE = component.JOKJKBCBJAG("mBtn_RandomBtnInfo") as GFButton;
		KGPPILENBMA = component.JOKJKBCBJAG("mTextFit_RandomEventDesc") as TextFit;
		GGIAJCCJGPB = component.JOKJKBCBJAG("mTrans_QuestType") as Transform;
		IOBIPABDOIL = component.JOKJKBCBJAG("mText_QuestTypeName") as Text;
		CIEEEMGDKAA = component.JOKJKBCBJAG("mImg_QuestTypeIcon") as Image;
		IBILKJDDIIP = component.JOKJKBCBJAG("mTrans_MythicTargetRoot") as Transform;
		EFCHNGJGKDO = component.JOKJKBCBJAG("m_GoldTargetList") as Transform;
		CIIFPFHHDNK = component.JOKJKBCBJAG("mWeeklyTargetList") as ScrollListChild;
		CAMBILGFDME = component.JOKJKBCBJAG("mEnemyInfoScroll") as ScrollRect;
		EGMGMJOGBIJ = component.JOKJKBCBJAG("m_EventScoreTargetList") as Transform;
		KGBHHPOOMNB = component.JOKJKBCBJAG("TransSettingContent").transform;
		HPIMLIPKFHK = component.JOKJKBCBJAG("ObjSettingItem").gameObject;
		GALCDFDHDAJ = component.GMBACJEEACH<Button>("BtnReset");
		PDNONDFAINK = component.GMBACJEEACH<Text>("TxtStageCode");
		GANNLDNCAPF = component.GMBACJEEACH<Text>("TxtTitleDes");
		JMJJFNFMHJH = component.GMBACJEEACH<Transform>("m_GrpUniteMissionEnemy");
		OMDJJILIELD = component.GMBACJEEACH<Transform>("m_GrpUniteEnemyWave");
		KFHAHOICAOI = component.GMBACJEEACH<Transform>("m_GrpUniteEnemyIncrease");
		MOKPMLFCGIC = component.GMBACJEEACH<Transform>("m_BtnUniteSkill");
		KOJHCBMOLJE = component.GMBACJEEACH<Transform>("m_GrpUniteChrUP");
		HFBNHJEPFNG = component.GMBACJEEACH<Transform>("m_GrpUniteChrList");
		ICKABHBMIHN = component.GMBACJEEACH<Transform>("m_GrpUniteEnemyRandom");
		EGFLKAMCDOE = component.GMBACJEEACH<Transform>("mTransHero");
		HKJOMOODLKA.onClick.AddListener(FHFEILPGCAP);
		LNCKJOIKFML.onClick.AddListener(CIKHILHIACA);
		FNOGPLNEJPO.onClick.AddListener(HKBEOAOFNCH);
		EDHHGNJKFLF.onClick.AddListener(ALLDFLLGEGA);
		MCCKKEMEHHI.onClick.AddListener(NLNIFILJKGO);
		NJIDEFKJICC.onClick.AddListener(IKFIEPADPJN);
		GIKGNNJGECP.onClick.AddListener(FGPKEDMJOAM);
		GALCDFDHDAJ.onClick.AddListener(NANNHNHKHGO);
		MFMAGKNKKJF.onClick.AddListener(BCABDJIDJOH);
		HEGCJCMIHNM.onClick.AddListener(PHHFGBIIAFB);
		NKMKAMAAGBN();
		MFHFDKPBMNL();
		CNDBBOIPNFJ(PLFBHJFEGAA.LevelInfo);
		if (PCFBPHDJAJH == KMBGOFAPDND.NormalBattle || PCFBPHDJAJH == KMBGOFAPDND.Pvp)
		{
			JLENNCKCFPF();
		}
		else if (PCFBPHDJAJH == KMBGOFAPDND.DarkBattle)
		{
			JKCEMNCHDNF();
		}
		LJGMMCCJCNA();
		DFCKMKBPJIJ();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, HKJOMOODLKA);
		HGNAHHMJPDP hGNAHHMJPDP = Singleton<OGNDAJIEOHA>.Instance?.NBIBKCPKFHF<HGNAHHMJPDP>();
		if (hGNAHHMJPDP != null)
		{
			hGNAHHMJPDP.GABIINNFGKN = true;
		}
	}

	private void FALIHBMFEMN(object BLBAOLKJKLI)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101163u, null);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			LKPKEOCIFAI.GCOIBHGFMOC();
			LKPKEOCIFAI.PIHOIOOGINC();
			LanguageDataManager.Instance.GCOIBHGFMOC();
			Singleton<ResUpdateSys>.Instance.LoadStaticTablePB(force: true);
			LanguageDataManager.Instance.GOKENNHLHMN(DMKMMCGGAKC.CN);
			GFLKEGMPCBF pBOFDIFKCJM = (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as ANOOKNFPLCN)?.KDJKBDAFILB;
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NPJHBDMNFLC nPJHBDMNFLC)
			{
				Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(LKMLFKCBOPF, GOLHHIBEAII: true, Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JCKJOJMCEDB, nPJHBDMNFLC.CLMNCJLHFJK, pBOFDIFKCJM);
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(LKMLFKCBOPF, GOLHHIBEAII: true, Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JCKJOJMCEDB, null, pBOFDIFKCJM);
			}
			return;
		}
		Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ((int FKIIPJDABHC) =>
		{
			if (FKIIPJDABHC == -1000001)
			{
				(Singleton<OGNDAJIEOHA>.Instance?.NBIBKCPKFHF<HGNAHHMJPDP>())?.Release();
				if (GDHDHMKLHMI.JJPFELPADHE)
				{
					if (GDHDHMKLHMI is HILDLPDJJJN { BPGBGHNBPBI: not null } hILDLPDJJJN)
					{
						OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
						StageOther aKBBDBGCBGD = new StageOther
						{
							WorldBoss = new ENLEFDLDMPJ
							{
								PHFCPKNENHD = hILDLPDJJJN.PHFCPKNENHD,
								KPHCPDGPJBC = hILDLPDJJJN.KPHCPDGPJBC
							}
						};
						Singleton<FBMILMFLJFI>.Instance.EFBJOCDDKAM(LKMLFKCBOPF, hBPIDIGCCAA, aKBBDBGCBGD, NNGNJHHMKAJ: true);
					}
					else if (GDHDHMKLHMI is ANOOKNFPLCN aNOOKNFPLCN)
					{
						Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(LKMLFKCBOPF, GOLHHIBEAII: true, MELHJAGDAJC: true, null, aNOOKNFPLCN.KDJKBDAFILB);
					}
					else
					{
						Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(LKMLFKCBOPF, GOLHHIBEAII: true);
					}
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 24)
				{
					HOLDFJCGOMP hOLDFJCGOMP = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
					if (hOLDFJCGOMP != null)
					{
						object[] bLBAOLKJKLI = new object[1] { hOLDFJCGOMP.ONOJMFBFPFL.IHCHOJFOAAJ };
						Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI);
					}
				}
				else if (LKMLFKCBOPF.NLCEOGLCJCH == 25)
				{
					if (GDHDHMKLHMI is JGMDPBACENB jGMDPBACENB)
					{
						object[] bLBAOLKJKLI2 = new object[3] { jGMDPBACENB.DONIJOKCEHD, jGMDPBACENB.JJDBINEHHEK, jGMDPBACENB.MLEEBIJAMKI };
						Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI2);
					}
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 50)
				{
					if (GDHDHMKLHMI is BOMIGPKFMMI bOMIGPKFMMI)
					{
						OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
						object[] bLBAOLKJKLI3 = new object[9] { oJKLJBHFLLF, bOMIGPKFMMI.JFHENJJPPGE, bOMIGPKFMMI.MNLOBDNHMLN, bOMIGPKFMMI.INAMGLMBJLK, bOMIGPKFMMI.GKFGNLDMGMD, bOMIGPKFMMI.BLKFJPCJEMJ, bOMIGPKFMMI.JLNIDNOPOLG, bOMIGPKFMMI.BAGKICDNMPD, bOMIGPKFMMI.OFJJPEFOPKH };
						Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI3);
					}
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 64)
				{
					if (GDHDHMKLHMI is FHGGJCMAKPP fHGGJCMAKPP)
					{
						OJKLJBHFLLF oJKLJBHFLLF2 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
						object[] bLBAOLKJKLI4 = new object[3] { oJKLJBHFLLF2, fHGGJCMAKPP.JFHENJJPPGE, fHGGJCMAKPP.MNLOBDNHMLN };
						Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI4);
					}
				}
				else if (LKMLFKCBOPF.NLCEOGLCJCH == 11)
				{
					Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(LKMLFKCBOPF, LDBCLOMMEJC, GOLHHIBEAII: true);
				}
				else if (LKMLFKCBOPF.NLCEOGLCJCH == 34)
				{
					if (GDHDHMKLHMI is LABFHGFDPHC lABFHGFDPHC)
					{
						OJKLJBHFLLF oJKLJBHFLLF3 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
						object[] bLBAOLKJKLI5 = new object[2] { oJKLJBHFLLF3, lABFHGFDPHC.FHIJJKLFAHG };
						Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI5);
					}
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 51)
				{
					if (GDHDHMKLHMI is PDGJKNFBLCF pDGJKNFBLCF)
					{
						OJKLJBHFLLF oJKLJBHFLLF4 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
						StageOther stageOther = new StageOther();
						stageOther.ControlFight = new LCDPPDDNNMK();
						stageOther.ControlFight.NIGNAOPNOIE = pDGJKNFBLCF.KAHENOIHBPM;
						stageOther.ControlFight.AABOHNOOMCM = pDGJKNFBLCF.AABOHNOOMCM;
						object[] bLBAOLKJKLI6 = new object[3] { oJKLJBHFLLF4, pDGJKNFBLCF.AABOHNOOMCM, stageOther };
						Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI6);
					}
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 53)
				{
					if (GDHDHMKLHMI is IOPFGAFMMPO iOPFGAFMMPO)
					{
						OJKLJBHFLLF oJKLJBHFLLF5 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
						StageOther stageOther2 = new StageOther();
						stageOther2.Score = new FIDKAFHNDBM();
						stageOther2.Score.FHIJJKLFAHG = iOPFGAFMMPO.FHIJJKLFAHG;
						stageOther2.Score.NDCNCJIHOED = iOPFGAFMMPO.NNBEKCIJEKK;
						object[] bLBAOLKJKLI7 = new object[2] { oJKLJBHFLLF5, stageOther2 };
						Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI7);
					}
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 54)
				{
					OJKLJBHFLLF oJKLJBHFLLF6 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					IGMFKDGBGND iGMFKDGBGND = GDHDHMKLHMI as IGMFKDGBGND;
					object[] bLBAOLKJKLI8 = new object[2] { oJKLJBHFLLF6, iGMFKDGBGND.JDGHLPHNHGC };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI8);
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 43 || LKMLFKCBOPF.PAPJDGEPNMB == 44)
				{
					if (Singleton<OGNDAJIEOHA>.Instance?.MKFKIGOPDGB?.JMGIPECJDGI ?? false)
					{
						List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
						list.Clear();
						Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.DBGMCFJCLMG(list);
						foreach (HCMEGELGGDA item in list)
						{
							if (item is IMIPKEGHHMP iMIPKEGHHMP && iMIPKEGHHMP.IPNFGGCODCH != 0)
							{
								Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(iMIPKEGHHMP.IPNFGGCODCH, 2);
								break;
							}
						}
						global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobalObject(list);
					}
					OJKLJBHFLLF oJKLJBHFLLF7 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					object[] bLBAOLKJKLI9 = new object[2] { oJKLJBHFLLF7, GDHDHMKLHMI.BPGBGHNBPBI };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI9);
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 55)
				{
					OJKLJBHFLLF oJKLJBHFLLF8 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					object[] bLBAOLKJKLI10 = new object[2] { oJKLJBHFLLF8, GDHDHMKLHMI.BPGBGHNBPBI };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI10);
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 57)
				{
					OJKLJBHFLLF oJKLJBHFLLF9 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					object[] bLBAOLKJKLI11 = new object[2] { oJKLJBHFLLF9, GDHDHMKLHMI.BPGBGHNBPBI };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI11);
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 58)
				{
					OJKLJBHFLLF oJKLJBHFLLF10 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					object[] bLBAOLKJKLI12 = new object[2] { oJKLJBHFLLF10, GDHDHMKLHMI.BPGBGHNBPBI };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI12);
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 66)
				{
					OJKLJBHFLLF oJKLJBHFLLF11 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					object[] bLBAOLKJKLI13 = new object[2] { oJKLJBHFLLF11, GDHDHMKLHMI.BPGBGHNBPBI };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI13);
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 14)
				{
					OJKLJBHFLLF oJKLJBHFLLF12 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					object[] bLBAOLKJKLI14 = new object[2] { oJKLJBHFLLF12, GDHDHMKLHMI.BPGBGHNBPBI };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI14, LDBCLOMMEJC);
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 70)
				{
					if (GDHDHMKLHMI is HILDLPDJJJN hILDLPDJJJN2)
					{
						IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(hILDLPDJJJN2.KPHCPDGPJBC);
						if (dataById == null || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.ONICPOLHFEP)
						{
							Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
						}
						else
						{
							OJKLJBHFLLF oJKLJBHFLLF13 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
							StageOther stageOther3 = new StageOther
							{
								WorldBoss = new ENLEFDLDMPJ
								{
									PHFCPKNENHD = hILDLPDJJJN2.PHFCPKNENHD,
									KPHCPDGPJBC = hILDLPDJJJN2.KPHCPDGPJBC
								}
							};
							object[] bLBAOLKJKLI15 = new object[2] { oJKLJBHFLLF13, stageOther3 };
							Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI15);
						}
					}
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 71 || LKMLFKCBOPF.PAPJDGEPNMB == 72)
				{
					object[] bLBAOLKJKLI16 = new object[2] { null, GDHDHMKLHMI.BPGBGHNBPBI };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI16);
				}
				else if (LKMLFKCBOPF.PAPJDGEPNMB == 73)
				{
					object[] bLBAOLKJKLI17 = new object[2] { null, GDHDHMKLHMI.BPGBGHNBPBI };
					EINNGOPADBF endlessTower = GDHDHMKLHMI.BPGBGHNBPBI.EndlessTower;
					if (endlessTower != null)
					{
						uint dEFOAMHMDLH = 0u;
						if (Singleton<OGNDAJIEOHA>.Instance.APKALADMIMI != null)
						{
							dEFOAMHMDLH = Math.Max(0u, 100 - Singleton<OGNDAJIEOHA>.Instance.APKALADMIMI.JAKEGHNHNKP());
						}
						OIIOOCMHDAO.BHJPHIBLIAB(Singleton<AccountNetCmdHandler>.Instance.GetLevel(), 4u, 1u, dEFOAMHMDLH, endlessTower.PHFCPKNENHD, endlessTower.KPHCPDGPJBC);
					}
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI17);
				}
				else
				{
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, null, LDBCLOMMEJC);
				}
			}
			else
			{
				PPLJDHLCIFP();
			}
		});
	}

	private void GFFEPGDBKDC(object BLBAOLKJKLI)
	{
	}

	public void CBOFLEAHHAH(float IMBDBDFDNLH)
	{
		DOIAAKIFOEE.LFAJGENDKND = IMBDBDFDNLH;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (PCFBPHDJAJH == KMBGOFAPDND.DarKov)
		{
			ANONFFFAHIH.KNENHEMPCIB(CBDAOOCJGCJ.Setting);
		}
		bool flag = (MMAFNINKHLF = (bool)MMDHPEANCCK[1]);
		bool flag2 = false;
		PMJCMNBFAGL.gameObject.SetActive(flag2);
		if (PCFBPHDJAJH == KMBGOFAPDND.NormalBattle || PCFBPHDJAJH == KMBGOFAPDND.Pvp)
		{
			IPJEBGDPLAL iPJEBGDPLAL = (IPJEBGDPLAL)LKMLFKCBOPF.PAPJDGEPNMB;
			KMDLPKKMIKO();
			HHJJLJIAPOM();
			if (iPJEBGDPLAL == IPJEBGDPLAL.CashStage)
			{
				AEEDEJNLLAA.gameObject.SetActive(value: true);
			}
			KMJIHGABOMM.SetAsLastSibling();
			JELGEIGMPBA = flag && iPJEBGDPLAL != IPJEBGDPLAL.NrtpvpStage && iPJEBGDPLAL != IPJEBGDPLAL.NrtpvpAdvanceStage && iPJEBGDPLAL != IPJEBGDPLAL.DarkzoneStage && iPJEBGDPLAL != IPJEBGDPLAL.GuildwarSearchStage;
			if (null != FLGMIKIPAPI)
			{
				FLGMIKIPAPI.gameObject.SetActive(value: false);
			}
			LNCKJOIKFML.transform.parent.gameObject.DILJFABMIPI(JELGEIGMPBA);
			if (PCFBPHDJAJH == KMBGOFAPDND.NormalBattle || PCFBPHDJAJH == KMBGOFAPDND.Pvp)
			{
				JMNJBEPPDNE();
			}
			CriWareAudioController.ABADEFIJMAL(AIHNDAKLADB: true);
		}
		else if (null != FLGMIKIPAPI)
		{
			FLGMIKIPAPI.gameObject.SetActive(flag2 && (Singleton<FBMILMFLJFI>.Instance.PPENOKDBFHC() || PCFBPHDJAJH == KMBGOFAPDND.DarKov));
		}
		Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK = false;
	}

	private void KEHCFGPEFIP(List<uint> CFHFDPAOPNH, Dictionary<uint, Vector2Int> KNFBDIMDJGH)
	{
		GameObject gameObject = FAJILBGMPFI.GetComponent<ScrollListChild>().childItem.gameObject;
		CFHFDPAOPNH.Sort((uint a, uint b) =>
		{
			NFJCABGNJFB nFJCABGNJFB = HOMJKCMHFCE.NDOBIKLDOGM(a);
			NFJCABGNJFB nFJCABGNJFB2 = HOMJKCMHFCE.NDOBIKLDOGM(b);
			return (nFJCABGNJFB.EHJGHLOHAAP() <= nFJCABGNJFB2.EHJGHLOHAAP()) ? 1 : (-1);
		});
		for (int num = 0; num < CFHFDPAOPNH.Count; num++)
		{
			uint num2 = CFHFDPAOPNH.get_Item(num);
			Vector2Int vector2Int = KNFBDIMDJGH.get_Item(num2);
			int x = vector2Int.x;
			int y = vector2Int.y;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, FAJILBGMPFI);
			CIHPEIOOLPF(gameObject2, num2, x, y);
			DJIHOGBEGHN.Add(gameObject2);
		}
		int count = CFHFDPAOPNH.Count;
		HPMLJJGMIJI.gameObject.SetActive(count != 0);
		EIAFCNIMGCF.gameObject.SetActive(count != 0);
	}

	public void GCLOGPBCANL(float IMBDBDFDNLH)
	{
		DOIAAKIFOEE.OHMCGEGGBBE = IMBDBDFDNLH;
	}

	private void HKBEOAOFNCH()
	{
		string fCMKJABEDAA;
		if (PCFBPHDJAJH == KMBGOFAPDND.NormalBattle)
		{
			fCMKJABEDAA = ((LKMLFKCBOPF == null) ? HOMJKCMHFCE.OEFJKLGKDEC(3009) : (((IPJEBGDPLAL)LKMLFKCBOPF.PAPJDGEPNMB) switch
			{
				IPJEBGDPLAL.EventMonopolyStage => (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB == null || Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BFNMHCFDELN != JNPLIJFMHMB.eEmbattle) ? HOMJKCMHFCE.OEFJKLGKDEC(270275) : HOMJKCMHFCE.OEFJKLGKDEC(3009), 
				IPJEBGDPLAL.WorldBossStage => HOMJKCMHFCE.OEFJKLGKDEC(570148), 
				_ => HOMJKCMHFCE.OEFJKLGKDEC(3009), 
			}));
		}
		else if (PCFBPHDJAJH == KMBGOFAPDND.Pvp)
		{
			fCMKJABEDAA = ((LKMLFKCBOPF == null || LKMLFKCBOPF.PAPJDGEPNMB != 35) ? HOMJKCMHFCE.OEFJKLGKDEC(120060) : HOMJKCMHFCE.OEFJKLGKDEC(290802));
		}
		else if (PCFBPHDJAJH == KMBGOFAPDND.DarKov)
		{
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(903058);
		}
		else if (MMAFNINKHLF)
		{
			if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzExplore)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(240128);
			}
			else
			{
				fCMKJABEDAA = ((DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF != NODFEJPDEFA.DzCar) ? HOMJKCMHFCE.OEFJKLGKDEC(903058) : HOMJKCMHFCE.OEFJKLGKDEC(903625));
			}
		}
		else
		{
			fCMKJABEDAA = ((DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF != NODFEJPDEFA.DzExplore) ? HOMJKCMHFCE.OEFJKLGKDEC(903073) : HOMJKCMHFCE.OEFJKLGKDEC(240128));
		}
		KOOODOBOGBA.OFPKOLFGBEM nCIOMIIICEK = ((!Singleton<OGNDAJIEOHA>.Instance.MHJGCKIIDDE) ? KOOODOBOGBA.OFPKOLFGBEM.Default : KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, PNKKDHEBPEE, GFFEPGDBKDC, nCIOMIIICEK);
	}

	private void FGPKEDMJOAM()
	{
		FHFEILPGCAP();
	}

	[CompilerGenerated]
	private void FKGOHMCGJHP(int FKIIPJDABHC)
	{
		if (FKIIPJDABHC == -1000001)
		{
			(Singleton<OGNDAJIEOHA>.Instance?.NBIBKCPKFHF<HGNAHHMJPDP>())?.Release();
			if (GDHDHMKLHMI.JJPFELPADHE)
			{
				if (GDHDHMKLHMI is HILDLPDJJJN { BPGBGHNBPBI: not null } hILDLPDJJJN)
				{
					OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					StageOther aKBBDBGCBGD = new StageOther
					{
						WorldBoss = new ENLEFDLDMPJ
						{
							PHFCPKNENHD = hILDLPDJJJN.PHFCPKNENHD,
							KPHCPDGPJBC = hILDLPDJJJN.KPHCPDGPJBC
						}
					};
					Singleton<FBMILMFLJFI>.Instance.EFBJOCDDKAM(LKMLFKCBOPF, hBPIDIGCCAA, aKBBDBGCBGD, NNGNJHHMKAJ: true);
				}
				else if (GDHDHMKLHMI is ANOOKNFPLCN aNOOKNFPLCN)
				{
					Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(LKMLFKCBOPF, GOLHHIBEAII: true, MELHJAGDAJC: true, null, aNOOKNFPLCN.KDJKBDAFILB);
				}
				else
				{
					Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(LKMLFKCBOPF, GOLHHIBEAII: true);
				}
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 24)
			{
				HOLDFJCGOMP hOLDFJCGOMP = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
				if (hOLDFJCGOMP != null)
				{
					object[] bLBAOLKJKLI = new object[1] { hOLDFJCGOMP.ONOJMFBFPFL.IHCHOJFOAAJ };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI);
				}
			}
			else if (LKMLFKCBOPF.NLCEOGLCJCH == 25)
			{
				if (GDHDHMKLHMI is JGMDPBACENB jGMDPBACENB)
				{
					object[] bLBAOLKJKLI2 = new object[3] { jGMDPBACENB.DONIJOKCEHD, jGMDPBACENB.JJDBINEHHEK, jGMDPBACENB.MLEEBIJAMKI };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI2);
				}
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 50)
			{
				if (GDHDHMKLHMI is BOMIGPKFMMI bOMIGPKFMMI)
				{
					OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					object[] bLBAOLKJKLI3 = new object[9] { oJKLJBHFLLF, bOMIGPKFMMI.JFHENJJPPGE, bOMIGPKFMMI.MNLOBDNHMLN, bOMIGPKFMMI.INAMGLMBJLK, bOMIGPKFMMI.GKFGNLDMGMD, bOMIGPKFMMI.BLKFJPCJEMJ, bOMIGPKFMMI.JLNIDNOPOLG, bOMIGPKFMMI.BAGKICDNMPD, bOMIGPKFMMI.OFJJPEFOPKH };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI3);
				}
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 64)
			{
				if (GDHDHMKLHMI is FHGGJCMAKPP fHGGJCMAKPP)
				{
					OJKLJBHFLLF oJKLJBHFLLF2 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					object[] bLBAOLKJKLI4 = new object[3] { oJKLJBHFLLF2, fHGGJCMAKPP.JFHENJJPPGE, fHGGJCMAKPP.MNLOBDNHMLN };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI4);
				}
			}
			else if (LKMLFKCBOPF.NLCEOGLCJCH == 11)
			{
				Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(LKMLFKCBOPF, LDBCLOMMEJC, GOLHHIBEAII: true);
			}
			else if (LKMLFKCBOPF.NLCEOGLCJCH == 34)
			{
				if (GDHDHMKLHMI is LABFHGFDPHC lABFHGFDPHC)
				{
					OJKLJBHFLLF oJKLJBHFLLF3 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					object[] bLBAOLKJKLI5 = new object[2] { oJKLJBHFLLF3, lABFHGFDPHC.FHIJJKLFAHG };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI5);
				}
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 51)
			{
				if (GDHDHMKLHMI is PDGJKNFBLCF pDGJKNFBLCF)
				{
					OJKLJBHFLLF oJKLJBHFLLF4 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					StageOther stageOther = new StageOther();
					stageOther.ControlFight = new LCDPPDDNNMK();
					stageOther.ControlFight.NIGNAOPNOIE = pDGJKNFBLCF.KAHENOIHBPM;
					stageOther.ControlFight.AABOHNOOMCM = pDGJKNFBLCF.AABOHNOOMCM;
					object[] bLBAOLKJKLI6 = new object[3] { oJKLJBHFLLF4, pDGJKNFBLCF.AABOHNOOMCM, stageOther };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI6);
				}
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 53)
			{
				if (GDHDHMKLHMI is IOPFGAFMMPO iOPFGAFMMPO)
				{
					OJKLJBHFLLF oJKLJBHFLLF5 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					StageOther stageOther2 = new StageOther();
					stageOther2.Score = new FIDKAFHNDBM();
					stageOther2.Score.FHIJJKLFAHG = iOPFGAFMMPO.FHIJJKLFAHG;
					stageOther2.Score.NDCNCJIHOED = iOPFGAFMMPO.NNBEKCIJEKK;
					object[] bLBAOLKJKLI7 = new object[2] { oJKLJBHFLLF5, stageOther2 };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI7);
				}
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 54)
			{
				OJKLJBHFLLF oJKLJBHFLLF6 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
				IGMFKDGBGND iGMFKDGBGND = GDHDHMKLHMI as IGMFKDGBGND;
				object[] bLBAOLKJKLI8 = new object[2] { oJKLJBHFLLF6, iGMFKDGBGND.JDGHLPHNHGC };
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI8);
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 43 || LKMLFKCBOPF.PAPJDGEPNMB == 44)
			{
				if (Singleton<OGNDAJIEOHA>.Instance?.MKFKIGOPDGB?.JMGIPECJDGI ?? false)
				{
					List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
					list.Clear();
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.DBGMCFJCLMG(list);
					foreach (HCMEGELGGDA item in list)
					{
						if (item is IMIPKEGHHMP iMIPKEGHHMP && iMIPKEGHHMP.IPNFGGCODCH != 0)
						{
							Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(iMIPKEGHHMP.IPNFGGCODCH, 2);
							break;
						}
					}
					global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobalObject(list);
				}
				OJKLJBHFLLF oJKLJBHFLLF7 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
				object[] bLBAOLKJKLI9 = new object[2] { oJKLJBHFLLF7, GDHDHMKLHMI.BPGBGHNBPBI };
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI9);
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 55)
			{
				OJKLJBHFLLF oJKLJBHFLLF8 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
				object[] bLBAOLKJKLI10 = new object[2] { oJKLJBHFLLF8, GDHDHMKLHMI.BPGBGHNBPBI };
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI10);
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 57)
			{
				OJKLJBHFLLF oJKLJBHFLLF9 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
				object[] bLBAOLKJKLI11 = new object[2] { oJKLJBHFLLF9, GDHDHMKLHMI.BPGBGHNBPBI };
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI11);
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 58)
			{
				OJKLJBHFLLF oJKLJBHFLLF10 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
				object[] bLBAOLKJKLI12 = new object[2] { oJKLJBHFLLF10, GDHDHMKLHMI.BPGBGHNBPBI };
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI12);
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 66)
			{
				OJKLJBHFLLF oJKLJBHFLLF11 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
				object[] bLBAOLKJKLI13 = new object[2] { oJKLJBHFLLF11, GDHDHMKLHMI.BPGBGHNBPBI };
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI13);
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 14)
			{
				OJKLJBHFLLF oJKLJBHFLLF12 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
				object[] bLBAOLKJKLI14 = new object[2] { oJKLJBHFLLF12, GDHDHMKLHMI.BPGBGHNBPBI };
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI14, LDBCLOMMEJC);
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 70)
			{
				if (GDHDHMKLHMI is HILDLPDJJJN hILDLPDJJJN2)
				{
					IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(hILDLPDJJJN2.KPHCPDGPJBC);
					if (dataById == null || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.ONICPOLHFEP)
					{
						Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
						return;
					}
					OJKLJBHFLLF oJKLJBHFLLF13 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
					StageOther stageOther3 = new StageOther
					{
						WorldBoss = new ENLEFDLDMPJ
						{
							PHFCPKNENHD = hILDLPDJJJN2.PHFCPKNENHD,
							KPHCPDGPJBC = hILDLPDJJJN2.KPHCPDGPJBC
						}
					};
					object[] bLBAOLKJKLI15 = new object[2] { oJKLJBHFLLF13, stageOther3 };
					Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI15);
				}
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 71 || LKMLFKCBOPF.PAPJDGEPNMB == 72)
			{
				object[] bLBAOLKJKLI16 = new object[2] { null, GDHDHMKLHMI.BPGBGHNBPBI };
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI16);
			}
			else if (LKMLFKCBOPF.PAPJDGEPNMB == 73)
			{
				object[] bLBAOLKJKLI17 = new object[2] { null, GDHDHMKLHMI.BPGBGHNBPBI };
				EINNGOPADBF endlessTower = GDHDHMKLHMI.BPGBGHNBPBI.EndlessTower;
				if (endlessTower != null)
				{
					uint dEFOAMHMDLH = 0u;
					if (Singleton<OGNDAJIEOHA>.Instance.APKALADMIMI != null)
					{
						dEFOAMHMDLH = Math.Max(0u, 100 - Singleton<OGNDAJIEOHA>.Instance.APKALADMIMI.JAKEGHNHNKP());
					}
					OIIOOCMHDAO.BHJPHIBLIAB(Singleton<AccountNetCmdHandler>.Instance.GetLevel(), 4u, 1u, dEFOAMHMDLH, endlessTower.PHFCPKNENHD, endlessTower.KPHCPDGPJBC);
				}
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, bLBAOLKJKLI17);
			}
			else
			{
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(LKMLFKCBOPF, null, LDBCLOMMEJC);
			}
		}
		else
		{
			PPLJDHLCIFP();
		}
	}
}
