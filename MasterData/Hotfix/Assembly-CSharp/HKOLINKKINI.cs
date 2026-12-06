using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class HKOLINKKINI
{
	public class BKJICKJCNKP
	{
		public uint DMIOBCMDCGG;

		public RectTransform LLEGIIIFCBI;

		public GFButton CMKFLNLEABM;

		public GameObject AMGEEMKONGM;

		public Animator HOBEMOAPPDO;

		public BKJICKJCNKP()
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

		public virtual void MHEEICBDOEE()
		{
		}
	}

	public class EFAPKBFODAB : BKJICKJCNKP
	{
		private string PPLJJKBFGDO;

		private Image LEHPHKPPNHI;

		public void LPGHBBNLIFA(GameObject PJIBLJBPEAO, uint BIHGBDDFFIH, string PPLJJKBFGDO)
		{
			DMIOBCMDCGG = BIHGBDDFFIH;
			this.PPLJJKBFGDO = PPLJJKBFGDO;
			CMKFLNLEABM = PJIBLJBPEAO.GetComponent<GFButton>();
			LLEGIIIFCBI = PJIBLJBPEAO.transform.Find("Trans_RedPoint") as RectTransform;
			LEHPHKPPNHI = PJIBLJBPEAO.transform.Find("Img_Icon").GetComponent<Image>();
			FFCPKNEIDJI();
		}

		public void FFCPKNEIDJI()
		{
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DMIOBCMDCGG))
			{
				LEHPHKPPNHI.sprite = APCFNMEIDEM.EJMNAMPLIBC("Icon_CommandCenter_" + PPLJJKBFGDO);
			}
			else
			{
				LEHPHKPPNHI.sprite = APCFNMEIDEM.EJMNAMPLIBC("Icon_CommandCenter_" + PPLJJKBFGDO + "_Lock");
			}
		}
	}

	public class BIIIKKLHMCG : BKJICKJCNKP
	{
		[CompilerGenerated]
		private sealed class EMCLBEAOJNN
		{
			public Text txtName;

			public BIIIKKLHMCG _003C_003E4__this;

			internal void PDBCHIGAAGO(object o)
			{
				LayoutElement component = txtName.transform.GetComponent<LayoutElement>();
				if (component != null)
				{
					component.minWidth = Mathf.Ceil(HNPDKPBBNJF.LMCJEDNDHFI(txtName.gameObject).x) + 4f;
				}
				_003C_003E4__this.INAFIINNHDI = null;
			}

			public EMCLBEAOJNN()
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

		private ELFHGMIKNKC INAFIINNHDI;

		private Transform KALLBCONHCH;

		public override void MHEEICBDOEE()
		{
			if (INAFIINNHDI != null)
			{
				INAFIINNHDI.OFCHJEBIIKP();
				INAFIINNHDI = null;
			}
			UnityEngine.Object.Destroy(AMGEEMKONGM);
		}

		public void HEDIGFCNGPL()
		{
			if (DMIOBCMDCGG == 13000 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DMIOBCMDCGG))
			{
				KALLBCONHCH?.gameObject.KLCJCELOAKB(Singleton<HAICIEFCEOB>.Instance.KGJPLIIPIBB());
			}
		}

		public void LPGHBBNLIFA(ScrollListChild NMMILDIJDLE, uint BIHGBDDFFIH, JABCCHKOALH DMLAAAJAFLL)
		{
			EMCLBEAOJNN CS_0024_003C_003E8__locals6 = new EMCLBEAOJNN();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			Transform transform = NMMILDIJDLE.GHHMGPGKEBD();
			AMGEEMKONGM = transform.gameObject;
			DMIOBCMDCGG = BIHGBDDFFIH;
			CMKFLNLEABM = transform.GetComponent<GFButton>();
			LLEGIIIFCBI = transform.Find("Root/GrpText/Trans_RedPoint") as RectTransform;
			KALLBCONHCH = transform.Find("Root/GrpText/Trans_Up");
			HOBEMOAPPDO = transform.GetComponent<Animator>();
			CS_0024_003C_003E8__locals6.txtName = transform.Find("Root/GrpText/Text_Title").GetComponent<Text>();
			Text component = transform.Find("Root/Text_Random").GetComponent<Text>();
			Transform transform2 = transform.Find("Root/GrpText/Trans_Locked");
			Transform transform3 = transform.Find("Root/Trans_Unlock");
			bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DMIOBCMDCGG);
			transform2.gameObject.KLCJCELOAKB(!flag);
			transform3.gameObject.KLCJCELOAKB(flag);
			HOBEMOAPPDO?.SetBool("Unlock", flag);
			CS_0024_003C_003E8__locals6.txtName.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
			component.text = $"//.{UnityEngine.Random.Range(10, 99)}.{UnityEngine.Random.Range(1000, 9999)}.{UnityEngine.Random.Range(10, 99)}";
			INAFIINNHDI = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
			{
				LayoutElement component2 = CS_0024_003C_003E8__locals6.txtName.transform.GetComponent<LayoutElement>();
				if (component2 != null)
				{
					component2.minWidth = Mathf.Ceil(HNPDKPBBNJF.LMCJEDNDHFI(CS_0024_003C_003E8__locals6.txtName.gameObject).x) + 4f;
				}
				CS_0024_003C_003E8__locals6._003C_003E4__this.INAFIINNHDI = null;
			});
		}
	}

	public class GGAFHHBNOFM : BKJICKJCNKP
	{
		[CompilerGenerated]
		private sealed class POFNFAOGBFD
		{
			public Image icon;

			public string iconName;

			internal void PDBCHIGAAGO(string s, UnityEngine.Object o, object arg)
			{
				if (o != null)
				{
					icon.sprite = o as Sprite;
				}
				else
				{
					icon.sprite = APCFNMEIDEM.EJMNAMPLIBC("Icon_CommandCenter_" + iconName);
				}
			}

			public POFNFAOGBFD()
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

		public void LPGHBBNLIFA(ScrollListChild NMMILDIJDLE, uint BIHGBDDFFIH, string PPLJJKBFGDO)
		{
			POFNFAOGBFD CS_0024_003C_003E8__locals6 = new POFNFAOGBFD();
			CS_0024_003C_003E8__locals6.iconName = PPLJJKBFGDO;
			Transform transform = NMMILDIJDLE.GHHMGPGKEBD();
			AMGEEMKONGM = transform.gameObject;
			DMIOBCMDCGG = BIHGBDDFFIH;
			CMKFLNLEABM = transform.GetComponent<GFButton>();
			LLEGIIIFCBI = transform.Find("Trans_RedPoint") as RectTransform;
			CS_0024_003C_003E8__locals6.icon = transform.Find("Img_Icon").GetComponent<Image>();
			APCFNMEIDEM.NAPOIKEJFPP("CommandCenter/Icon_CommandCenter_" + CS_0024_003C_003E8__locals6.iconName, (string s, UnityEngine.Object o, object arg) =>
			{
				if (o != null)
				{
					CS_0024_003C_003E8__locals6.icon.sprite = o as Sprite;
				}
				else
				{
					CS_0024_003C_003E8__locals6.icon.sprite = APCFNMEIDEM.EJMNAMPLIBC("Icon_CommandCenter_" + CS_0024_003C_003E8__locals6.iconName);
				}
			});
			bool jMIBAFKJDJF = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DMIOBCMDCGG);
			AMGEEMKONGM.KLCJCELOAKB(jMIBAFKJDJF);
		}

		public override void MHEEICBDOEE()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xCE*/;
			}
		}
	}

	public class IDDFGHFCDFM : BKJICKJCNKP
	{
		public void LPGHBBNLIFA(ScrollListChild NMMILDIJDLE, uint BIHGBDDFFIH, string LOFOELMBDBM, Transform PPJGFEAOAKE = null)
		{
			Transform transform = ((!(null == PPJGFEAOAKE)) ? PPJGFEAOAKE : NMMILDIJDLE.GHHMGPGKEBD());
			AMGEEMKONGM = transform.gameObject;
			AMGEEMKONGM.KJKHOEOBEPE(JLDANEKNAAH: true);
			DMIOBCMDCGG = BIHGBDDFFIH;
			CMKFLNLEABM = transform.Find("Root").GetComponent<GFButton>();
			transform.Find("Root/GrpText/Text_Name").GetComponent<Text>().text = LOFOELMBDBM;
			LLEGIIIFCBI = transform.Find("Root/Trans_RedPoint") as RectTransform;
			transform.Find("Root/GrpText/GrpRandom/Text_Random").GetComponent<Text>().text = EAJBNNCIIHM();
			HOBEMOAPPDO = transform.Find("Root").GetComponent<Animator>();
			Transform transform2 = transform.Find("Root/GrpBg/Trans_RightArrow");
			if (null != transform2)
			{
				transform2.gameObject.KLCJCELOAKB(BIHGBDDFFIH != 10999);
			}
		}

		private string EAJBNNCIIHM()
		{
			int num = UnityEngine.Random.Range(1, 9999);
			if (num < 10)
			{
				return $"000{num}";
			}
			if (num < 100)
			{
				return $"00{num}";
			}
			if (num < 1000)
			{
				return $"0{num}";
			}
			return num.ToString();
		}

		public override void MHEEICBDOEE()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xCE*/;
			}
		}
	}

	public class FFGMAKCCLJH : BKJICKJCNKP
	{
		private RectTransform AKJFLNJEBCF;

		private AJKNCHEJGEA KLPAFMMGGMG;

		private AJKNCHEJGEA CFDMICBHIJG;

		private void CNOJEBGJKCK()
		{
			if (DMIOBCMDCGG == 0)
			{
				return;
			}
			bool flag = !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DMIOBCMDCGG);
			if ((ulong)DMIOBCMDCGG == 16000)
			{
				flag &= Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(50000) != 1;
			}
			if (DMIOBCMDCGG != 16000 && DMIOBCMDCGG != 17000 && Singleton<AccountNetCmdHandler>.Instance.GCLMANJJMGL(DMIOBCMDCGG) && !PlayerPrefs.HasKey($"{Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString()}_Unlock_{DMIOBCMDCGG.ToString()}"))
			{
				CMKFLNLEABM.interactable = false;
				LLEGIIIFCBI.localScale = Vector3.zero;
				RectTransform aKJFLNJEBCF = AKJFLNJEBCF;
				if ((object)aKJFLNJEBCF != null)
				{
					aKJFLNJEBCF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				}
				PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString()}_Unlock_{DMIOBCMDCGG.ToString()}", 1);
				KLPAFMMGGMG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
				{
					HOBEMOAPPDO?.SetTrigger("UnlockAni");
				});
				CFDMICBHIJG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.5f, (object BPHHALPPCME) =>
				{
					LLEGIIIFCBI.localScale = Vector3.one;
					CMKFLNLEABM.interactable = true;
				});
			}
			else
			{
				RectTransform aKJFLNJEBCF2 = AKJFLNJEBCF;
				if ((object)aKJFLNJEBCF2 != null)
				{
					aKJFLNJEBCF2.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				}
				CMKFLNLEABM.interactable = !flag;
			}
		}

		public void LPGHBBNLIFA(GameObject BPNAMLNEDMJ, uint BIHGBDDFFIH = 0u)
		{
			CMKFLNLEABM = BPNAMLNEDMJ.GetComponent<GFButton>();
			HOBEMOAPPDO = BPNAMLNEDMJ.GetComponent<Animator>();
			LLEGIIIFCBI = BPNAMLNEDMJ.transform.Find("Root/GrpText/GrpText/Trans_RedPoint") as RectTransform;
			AKJFLNJEBCF = BPNAMLNEDMJ.transform.Find("Root/Unlock") as RectTransform;
			DMIOBCMDCGG = BIHGBDDFFIH;
			CNOJEBGJKCK();
		}

		[CompilerGenerated]
		private void LLADPMBNHDE(object BPHHALPPCME)
		{
			LLEGIIIFCBI.localScale = Vector3.one;
			CMKFLNLEABM.interactable = true;
		}

		[CompilerGenerated]
		private void KIMPLHDCALM(object BPHHALPPCME)
		{
			HOBEMOAPPDO?.SetTrigger("UnlockAni");
		}

		public override void MHEEICBDOEE()
		{
			if (KLPAFMMGGMG != null)
			{
				KLPAFMMGGMG.OFCHJEBIIKP();
				KLPAFMMGGMG = null;
			}
			if (CFDMICBHIJG != null)
			{
				CFDMICBHIJG.OFCHJEBIIKP();
				CFDMICBHIJG = null;
			}
		}
	}

	[CompilerGenerated]
	private sealed class BBIFBDFDGFC
	{
		public Action action;

		public BBIFBDFDGFC()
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
	private sealed class DICEFIHHDBI
	{
		public CanvasGroup canvasGroup;

		public BBIFBDFDGFC CS_0024_003C_003E8__locals1;

		public DICEFIHHDBI()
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

		internal void KJKKMPGPAGP(object o)
		{
			if (canvasGroup != null)
			{
				canvasGroup.blocksRaycasts = true;
			}
			if (CS_0024_003C_003E8__locals1.action != null)
			{
				CS_0024_003C_003E8__locals1.action();
			}
		}
	}

	public HKOLINKKINI()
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

	public static void FGCNFDHGHBN(Transform OHFHGEIBEFP, Action EKKHGACDHMG)
	{
		BBIFBDFDGFC bBIFBDFDGFC = new BBIFBDFDGFC();
		bBIFBDFDGFC.action = EKKHGACDHMG;
		Transform transform = OHFHGEIBEFP.Find("Root");
		if (transform != null)
		{
			DICEFIHHDBI CS_0024_003C_003E8__locals10 = new DICEFIHHDBI();
			CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = bBIFBDFDGFC;
			CS_0024_003C_003E8__locals10.canvasGroup = transform.gameObject.GetComponent<CanvasGroup>();
			AniTime component = transform.gameObject.GetComponent<AniTime>();
			Animator component2 = transform.gameObject.GetComponent<Animator>();
			if (CS_0024_003C_003E8__locals10.canvasGroup != null && component != null && component2 != null)
			{
				CS_0024_003C_003E8__locals10.canvasGroup.blocksRaycasts = false;
				component2.SetTrigger("FadeOut");
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(component.m_FadeOutTime, (object o) =>
				{
					if (CS_0024_003C_003E8__locals10.canvasGroup != null)
					{
						CS_0024_003C_003E8__locals10.canvasGroup.blocksRaycasts = true;
					}
					if (CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.action != null)
					{
						CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.action();
					}
				});
			}
			else if (CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.action != null)
			{
				CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.action();
			}
		}
		else if (bBIFBDFDGFC.action != null)
		{
			bBIFBDFDGFC.action();
		}
	}
}
