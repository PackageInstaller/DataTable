using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BJEBBGNLDJK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct HCMFGJMCELJ
	{
		public KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP MMDABBJGEAC;

		public bool FODBJDFHHJC;

		public uint MJPNDKEPDMP;

		public Dictionary<uint, int> CEBCCELDBMC;

		public Dictionary<uint, int> INDCGKDGAEB;
	}

	public class EDIEBBCPGDG
	{
		public PKEIDBJMCGH DDFILLABJKL;

		public KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP BIJFJAAOHME;

		public KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP KKFDJJMOHFE;

		public List<HCMFGJMCELJ> HBCGEPCLHIH = new List<HCMFGJMCELJ>();

		public EDIEBBCPGDG(KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP LODJMDOCPNP)
		{
			BIJFJAAOHME = LODJMDOCPNP;
			KKFDJJMOHFE = LODJMDOCPNP;
			List<IHPHEHGDGIB> list = LKPKEOCIFAI.NOMDPEKBLPH.GetList();
			List<DDCBKGMAOOF> list2 = LKPKEOCIFAI.CNDIEKNBDJA.GetList();
			uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
			foreach (IHPHEHGDGIB item2 in list)
			{
				HCMFGJMCELJ item = new HCMFGJMCELJ
				{
					MMDABBJGEAC = (KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP)item2.IHCHOJFOAAJ,
					MJPNDKEPDMP = item2.GAAMDLMPNJA,
					CEBCCELDBMC = new Dictionary<uint, int>(),
					INDCGKDGAEB = new Dictionary<uint, int>()
				};
				if (item2.GAAMDLMPNJA <= level)
				{
					item.FODBJDFHHJC = PCDIPCMPDIF(item2.IHCHOJFOAAJ);
				}
				foreach (KeyValuePair<uint, int> item3 in DMAIBPDOCDD.IDLJLMKJJJA.DGNOIAMIIEE<EJJKNHGDALD>().GCJPJIEABIH)
				{
					DDCBKGMAOOF dataById = LKPKEOCIFAI.CNDIEKNBDJA.GetDataById(item3.Key);
					if (dataById != null)
					{
						if (!item.CEBCCELDBMC.ContainsKey(dataById.FLJJLKNIEMC))
						{
							item.CEBCCELDBMC.Add(dataById.FLJJLKNIEMC, 0);
						}
						if (item2.CMKKMLNGLIA.Contains(dataById.KJAMBGNNONE))
						{
							item.CEBCCELDBMC.get_Item(dataById.FLJJLKNIEMC) += item3.Value;
						}
					}
				}
				foreach (DDCBKGMAOOF item4 in list2)
				{
					if (item2.CMKKMLNGLIA.Contains(item4.KJAMBGNNONE))
					{
						if (!item.INDCGKDGAEB.ContainsKey(item4.FLJJLKNIEMC))
						{
							item.INDCGKDGAEB.Add(item4.FLJJLKNIEMC, 0);
						}
						item.INDCGKDGAEB.get_Item(item4.FLJJLKNIEMC) += (int)item4.BNILCAFJPPH;
					}
				}
				HBCGEPCLHIH.Add(item);
			}
		}

		public void LKOLLIOIEBI()
		{
		}

		private bool PCDIPCMPDIF(uint DBIKADGMCDC)
		{
			string key = $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}-{DBIKADGMCDC}-DzDifficulty";
			if (PlayerPrefs.HasKey(key) && PlayerPrefs.GetInt(key, 0) == 1)
			{
				return false;
			}
			PlayerPrefs.SetInt(key, 1);
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class KEEBHEPMAJF
	{
		public bool isUnLock;

		public HCMFGJMCELJ viewModel;

		public GFButton selectBtn;

		public BJEBBGNLDJK _003C_003E4__this;

		public Transform newTrans;

		internal void DNFOOGGLMJI()
		{
			if (!isUnLock)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240408), viewModel.MJPNDKEPDMP));
				return;
			}
			selectBtn.interactable = false;
			_003C_003E4__this.KNPHLKMKNFM.interactable = true;
			_003C_003E4__this.KNPHLKMKNFM = selectBtn;
			_003C_003E4__this.NEEBPPIPBBP.KKFDJJMOHFE = viewModel.MMDABBJGEAC;
			newTrans.gameObject.SetActive(value: false);
			_003C_003E4__this.KGHJPPHODOH();
			_003C_003E4__this.GJMKAIIMBJG();
		}

		public KEEBHEPMAJF()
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

	private GFButton HGIAMGEGJEE;

	private GFButton IBABINFFHBE;

	private GFButton JBOKPHHALLE;

	private Text KIFCIONOIEG;

	private Text KDMJBLJGEHJ;

	private Text JBAPJGGCLKI;

	private Animator BHHFFLALEBJ;

	private ScrollListChild GCKPICKEBLK;

	private EDIEBBCPGDG NEEBPPIPBBP;

	private Button KNPHLKMKNFM;

	private bool KNKLBPBEPGC;

	private static readonly int BFODJOJEBKI = Animator.StringToHash("Switch");

	private static readonly int CLIOBBHAIJD = Animator.StringToHash("Tab_FadeIn");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private void GDHAJFGHILH(LuaBindingNew NMKEGBHPFGC, HCMFGJMCELJ MDCCMIKHBBN)
	{
		NMKEGBHPFGC.GMBACJEEACH<Text>("Difficulty_Text").text = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)MDCCMIKHBBN.MMDABBJGEAC).MOLMKCBPIAH.EFBNCCHMFCE;
	}

	private void BIGCLMAGKBO()
	{
		PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}-{NEEBPPIPBBP.BIJFJAAOHME}-DzDifficulty", 1);
		int num = 0;
		foreach (HCMFGJMCELJ item in NEEBPPIPBBP.HBCGEPCLHIH)
		{
			Transform transform = ((GCKPICKEBLK.transform.childCount < 3) ? GCKPICKEBLK.GHHMGPGKEBD() : GCKPICKEBLK.transform.GetChild(num));
			num++;
			LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
			GDHAJFGHILH(component, item);
			MFGDLOFHKLB(component, item);
			DPBMIFBJKJN(component, item);
			FHMMMKKGDKB(component, item);
			OKDGDDLGOAH(component, item);
		}
	}

	private void JBBGGFNMKOO()
	{
		CBAMBAGDPDF.GBEFGGOFDCF(NEEBPPIPBBP.KKFDJJMOHFE);
	}

	private void MOJMEKBDBOC()
	{
		if (NEEBPPIPBBP.KKFDJJMOHFE != NEEBPPIPBBP.BIJFJAAOHME)
		{
			NEEBPPIPBBP.BIJFJAAOHME = NEEBPPIPBBP.KKFDJJMOHFE;
			KNKLBPBEPGC = true;
		}
		BHHFFLALEBJ.SetTrigger(JFDGPGHLCKL);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void KGHJPPHODOH()
	{
		BHHFFLALEBJ.SetTrigger(CLIOBBHAIJD);
		BHHFFLALEBJ.SetInteger(BFODJOJEBKI, (int)(NEEBPPIPBBP.KKFDJJMOHFE - 1));
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		for (int i = 0; i < NEEBPPIPBBP.HBCGEPCLHIH.Count; i++)
		{
			HCMFGJMCELJ hCMFGJMCELJ = NEEBPPIPBBP.HBCGEPCLHIH.get_Item(i);
			GCKPICKEBLK.transform.GetChild(i).GetComponent<LuaBindingNew>().GMBACJEEACH<GFButton>("Select_Btn")
				.GetComponent<Animator>()
				.SetInteger(BFODJOJEBKI, (int)(hCMFGJMCELJ.MMDABBJGEAC - 1));
		}
		KGHJPPHODOH();
	}

	private void KJJDBMFBHOJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void FHMMMKKGDKB(LuaBindingNew NMKEGBHPFGC, HCMFGJMCELJ MDCCMIKHBBN)
	{
		NMKEGBHPFGC.GMBACJEEACH<Transform>("New_Trans").gameObject.SetActive(MDCCMIKHBBN.FODBJDFHHJC);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		if (KNKLBPBEPGC)
		{
			JBBGGFNMKOO();
			KNKLBPBEPGC = false;
		}
	}

	private void GJMKAIIMBJG()
	{
		foreach (HCMFGJMCELJ item in NEEBPPIPBBP.HBCGEPCLHIH)
		{
			if (item.MMDABBJGEAC == NEEBPPIPBBP.KKFDJJMOHFE)
			{
				item.CEBCCELDBMC.TryGetValue(1u, out var value);
				item.INDCGKDGAEB.TryGetValue(1u, out var value2);
				KIFCIONOIEG.text = $"<color=#2C7C93>{value}</color>/{value2}";
				item.CEBCCELDBMC.TryGetValue(2u, out var value3);
				item.INDCGKDGAEB.TryGetValue(2u, out var value4);
				KDMJBLJGEHJ.text = $"<color=#68599F>{value3}</color>/{value4}";
				item.CEBCCELDBMC.TryGetValue(3u, out var value5);
				item.INDCGKDGAEB.TryGetValue(3u, out var value6);
				JBAPJGGCLKI.text = $"<color=#BF8710>{value5}</color>/{value6}";
			}
		}
	}

	private void GDCNKNLNPAN()
	{
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<GFButton>("Confirm_Btn", out HGIAMGEGJEE);
		component.DEEGNNPPAOH<GFButton>("Close_Btn", out IBABINFFHBE);
		component.DEEGNNPPAOH<GFButton>("RewardBtn", out JBOKPHHALLE);
		component.DEEGNNPPAOH<ScrollListChild>("ChildList", out GCKPICKEBLK);
		component.DEEGNNPPAOH<Text>("RewardNormalText", out KIFCIONOIEG);
		component.DEEGNNPPAOH<Text>("RewardBatterText", out KDMJBLJGEHJ);
		component.DEEGNNPPAOH<Text>("RewardGreatText", out JBAPJGGCLKI);
		component.DEEGNNPPAOH<Animator>("RootAni", out BHHFFLALEBJ);
	}

	private void OKDGDDLGOAH(LuaBindingNew NMKEGBHPFGC, HCMFGJMCELJ MDCCMIKHBBN)
	{
		Transform transform = NMKEGBHPFGC.GMBACJEEACH<Transform>("Lock_Trans");
		Transform transform2 = NMKEGBHPFGC.GMBACJEEACH<Transform>("Lock_Icon");
		uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		transform.gameObject.SetActive(MDCCMIKHBBN.MJPNDKEPDMP > level);
		transform2.gameObject.SetActive(MDCCMIKHBBN.MJPNDKEPDMP > level);
	}

	protected override void FALCDMCOLAO()
	{
		base.MHEEICBDOEE();
		HBOFFMCBFLO(KeyCode.Escape);
	}

	private void MFGDLOFHKLB(LuaBindingNew NMKEGBHPFGC, HCMFGJMCELJ MDCCMIKHBBN)
	{
		KEEBHEPMAJF CS_0024_003C_003E8__locals22 = new KEEBHEPMAJF();
		CS_0024_003C_003E8__locals22.viewModel = MDCCMIKHBBN;
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.selectBtn = NMKEGBHPFGC.GMBACJEEACH<GFButton>("Select_Btn");
		CS_0024_003C_003E8__locals22.newTrans = NMKEGBHPFGC.GMBACJEEACH<Transform>("New_Trans");
		if (NEEBPPIPBBP.BIJFJAAOHME == CS_0024_003C_003E8__locals22.viewModel.MMDABBJGEAC)
		{
			CS_0024_003C_003E8__locals22.selectBtn.interactable = false;
			KNPHLKMKNFM = CS_0024_003C_003E8__locals22.selectBtn;
		}
		else
		{
			CS_0024_003C_003E8__locals22.selectBtn.interactable = true;
		}
		uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		CS_0024_003C_003E8__locals22.isUnLock = CS_0024_003C_003E8__locals22.viewModel.MJPNDKEPDMP <= level;
		CS_0024_003C_003E8__locals22.selectBtn.ABKMCKCGHPF(() =>
		{
			if (!CS_0024_003C_003E8__locals22.isUnLock)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240408), CS_0024_003C_003E8__locals22.viewModel.MJPNDKEPDMP));
			}
			else
			{
				CS_0024_003C_003E8__locals22.selectBtn.interactable = false;
				CS_0024_003C_003E8__locals22._003C_003E4__this.KNPHLKMKNFM.interactable = true;
				CS_0024_003C_003E8__locals22._003C_003E4__this.KNPHLKMKNFM = CS_0024_003C_003E8__locals22.selectBtn;
				CS_0024_003C_003E8__locals22._003C_003E4__this.NEEBPPIPBBP.KKFDJJMOHFE = CS_0024_003C_003E8__locals22.viewModel.MMDABBJGEAC;
				CS_0024_003C_003E8__locals22.newTrans.gameObject.SetActive(value: false);
				CS_0024_003C_003E8__locals22._003C_003E4__this.KGHJPPHODOH();
				CS_0024_003C_003E8__locals22._003C_003E4__this.GJMKAIIMBJG();
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		NEEBPPIPBBP = MMCIMBBDCPD.CEGOMBCLFEM as EDIEBBCPGDG;
		GDCNKNLNPAN();
		IFEEJFOIILD();
		BIGCLMAGKBO();
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, KJJDBMFBHOJ);
	}

	private void DPBMIFBJKJN(LuaBindingNew NMKEGBHPFGC, HCMFGJMCELJ MDCCMIKHBBN)
	{
		Text text = NMKEGBHPFGC.GMBACJEEACH<Text>("NeedLevel_Text");
		string text2 = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(55L).NHIJNFCHPLL.EFBNCCHMFCE;
		text.text = text2 + MDCCMIKHBBN.MJPNDKEPDMP;
	}

	private void LDNHJOFIGAJ()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreQuestRewardDialog, NEEBPPIPBBP.KKFDJJMOHFE);
	}

	public BJEBBGNLDJK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void IFEEJFOIILD()
	{
		GJMKAIIMBJG();
		HGIAMGEGJEE.ABKMCKCGHPF(MOJMEKBDBOC);
		IBABINFFHBE.ABKMCKCGHPF(KJJDBMFBHOJ);
		JBOKPHHALLE.ABKMCKCGHPF(LDNHJOFIGAJ);
	}
}
