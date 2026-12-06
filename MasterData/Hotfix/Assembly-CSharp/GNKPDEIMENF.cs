using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GNKPDEIMENF
{
	[CompilerGenerated]
	private sealed class ONLKMNFOKAL
	{
		public bool isLimitByCommander;

		public bool isNeedBreak;

		public int nowLevel;

		public GNKPDEIMENF _003C_003E4__this;

		public bool isNormalState;

		internal void GGAHLADGIKI()
		{
			if (isLimitByCommander)
			{
				_003C_003E4__this.NEHEGGCHOIG(JMIBAFKJDJF: false);
				_003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), _003C_003E4__this.DAGPBMADNDP.JJDBINEHHEK);
				_003C_003E4__this.BBJMACDNEFN.gameObject.SetActive(value: true);
			}
			else if (isNeedBreak)
			{
				_003C_003E4__this.NEHEGGCHOIG(JMIBAFKJDJF: false);
				_003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), _003C_003E4__this.DAGPBMADNDP.JJDBINEHHEK);
				_003C_003E4__this.BBJMACDNEFN.gameObject.SetActive(value: true);
			}
		}

		internal void CPDOMIOIFPN(int curTempLv)
		{
			if ((!isLimitByCommander && !isNeedBreak) || curTempLv != nowLevel)
			{
				_003C_003E4__this.FKDCICCNLKE();
			}
			if (isNormalState || curTempLv != nowLevel)
			{
				_003C_003E4__this.FCIPPEFABAB(curTempLv);
			}
		}

		public ONLKMNFOKAL()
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
	private sealed class JPKIPGLBLLH
	{
		public CCLIEPEBJPB weaponData;

		public GNKPDEIMENF _003C_003E4__this;

		public JPKIPGLBLLH()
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

		internal void HHNFNDIALMK(object o)
		{
			NBPPJBOJGFJ();
		}

		internal void NBPPJBOJGFJ()
		{
			if (weaponData.MFFBKACMPJA)
			{
				_003C_003E4__this.FJBLPCGMNEC();
			}
			else
			{
				_003C_003E4__this.IAAMBMIKDFD();
			}
		}
	}

	public GameObject ADEEMNGBBNB;

	private Transform HIOANICBEIA;

	private LuaBindingNew CHGDHFKLIFB;

	private Image LBHEJMDLBEI;

	private Image AKMOFPMJPGL;

	private Image MOADEILKMGP;

	private Image DDJOJFIFGHB;

	private Image PBOGKCIAPMG;

	private Transform IAPELLFHCEL;

	private Transform OBOEPKHJEBJ;

	private Transform LAAFPKIIJNJ;

	private Transform EEANFOEBBDI;

	private Transform OBDEGDJOAMI;

	private Transform KJDEHHPOFHE;

	private ParticleSystem DFMBAMGPMHP;

	private Text KLDJONFHKHM;

	private Text GAPBBEOBNKF;

	private Text EDOMECOKKCM;

	private Transform BBJMACDNEFN;

	private Transform AJDBBKBFHCI;

	private Animator IIELBLPBLKC;

	private Text KKCAKFGEILN;

	private Transform NOMFFLLGECG;

	private Transform JJHIOLJBPFG;

	private UICommonContainer HFANPAHHFIB;

	private Text LDIMAGLOLCN;

	private Transform ALFFJIFGOEK;

	private float EEEBPNHMEHA;

	private EOICOPLMKAL DAGPBMADNDP;

	private HAGAKAADOFL DDOHNMDHHDA;

	private const string DMANPINJCJM = "WeaponLvUp";

	private const string KMLMOMIBFEC = "MaxLv_State";

	private const string EANNNCJCODJ = "Normal_State";

	private bool EGOIMDGDPBC;

	private uint PPNGODFBGID;

	public uint OMPKIALFHKL => PPNGODFBGID;

	private void NEHEGGCHOIG(bool JMIBAFKJDJF)
	{
		PBOGKCIAPMG.gameObject.SetActive(JMIBAFKJDJF);
		DDJOJFIFGHB.gameObject.SetActive(JMIBAFKJDJF);
		DDJOJFIFGHB.transform.parent.gameObject.SetActive(JMIBAFKJDJF);
	}

	private void FCIPPEFABAB(int OJIGHNKMNJK)
	{
		NEHEGGCHOIG(JMIBAFKJDJF: true);
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), OJIGHNKMNJK);
		ColorUtility.TryParseHtmlString("#F0AF14", out var color);
		DDJOJFIFGHB.color = color;
		GAPBBEOBNKF.color = color;
	}

	public void NLKFJLKPOBE(bool BIAPNBAHJKH)
	{
		EGOIMDGDPBC = BIAPNBAHJKH;
	}

	private void JCPDHKCEJDL(CCLIEPEBJPB GCJKPDLBMCJ, LDDEFKMGGMO LJPOCJMOBLF)
	{
		switch (LJPOCJMOBLF)
		{
		case LDDEFKMGGMO.ExpSwithch:
			EDOMECOKKCM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE);
			NOMFFLLGECG.gameObject.SetActive(value: true);
			break;
		case LDDEFKMGGMO.NoPcr:
			EDOMECOKKCM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE);
			break;
		case LDDEFKMGGMO.Pcr:
		{
			float num2 = 0f;
			if (DAGPBMADNDP.GOOJKACKHMK.MJHEPANOMHM != 0)
			{
				num2 = (float)DAGPBMADNDP.GOOJKACKHMK.LDGIGHCJCIM / (float)DAGPBMADNDP.GOOJKACKHMK.MJHEPANOMHM;
			}
			if (num2 == EEEBPNHMEHA)
			{
				EDOMECOKKCM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE) + $"({Mathf.CeilToInt(EEEBPNHMEHA * 100f)}%)";
				break;
			}
			float duration2 = 0.5f;
			DOTween.To((float IMBDBDFDNLH) =>
			{
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between I4 and F4
				if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
				{
					if ((float)(int)checked((ushort)/*Error near IL_0003: Stack underflow*/) <= IMBDBDFDNLH)
					{
						if (/*Error near IL_0044: Stack underflow*/ < /*Error near IL_0044: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0049: Stack underflow*/ <= /*Error near IL_0049: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_004e: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_004f: Stack underflow*/ == /*Error near IL_004f: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 3;
						/*Error: End of method reached without returning.*/;
					}
					_ = 3;
					/*Error near IL_0007: Not a type handle*/;
				}
				_ = /*Error near IL_004b: Stack underflow*/* /*Error near IL_004b: Stack underflow*/;
				/*Error near IL_004b: Unknown opcode: 0xF7*/;
			}, EEEBPNHMEHA, num2, duration2);
			break;
		}
		case LDDEFKMGGMO.RedPcr:
		{
			float num = 0f;
			if (DAGPBMADNDP.GOOJKACKHMK.MJHEPANOMHM != 0)
			{
				num = Mathf.Floor((float)DAGPBMADNDP.GOOJKACKHMK.LDGIGHCJCIM / (float)DAGPBMADNDP.GOOJKACKHMK.MJHEPANOMHM);
			}
			if (num == EEEBPNHMEHA)
			{
				float duration = 0.5f;
				DOTween.To((float IMBDBDFDNLH) =>
				{
					EDOMECOKKCM.text = string.Format(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE) + $"(<color=#C1422F>{Mathf.CeilToInt(IMBDBDFDNLH)}%</color>)");
				}, EEEBPNHMEHA, num, duration);
			}
			else
			{
				EDOMECOKKCM.text = string.Format(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE) + $"(<color=#C1422F>{num}%</color>)");
			}
			break;
		}
		}
	}

	[CompilerGenerated]
	private void CPDPFKFCPML()
	{
		DKNPDEPIMPK();
	}

	private void COGMGLANOMN()
	{
		ONLKMNFOKAL CS_0024_003C_003E8__locals33 = new ONLKMNFOKAL();
		CS_0024_003C_003E8__locals33._003C_003E4__this = this;
		NEHEGGCHOIG(JMIBAFKJDJF: false);
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		CS_0024_003C_003E8__locals33.nowLevel = 0;
		CS_0024_003C_003E8__locals33.isNormalState = false;
		CS_0024_003C_003E8__locals33.isLimitByCommander = false;
		CS_0024_003C_003E8__locals33.isNeedBreak = false;
		bool flag = false;
		uint num4 = DAGPBMADNDP.LDGIGHCJCIM;
		num3 = (int)DAGPBMADNDP.LFHHNPJNCFB;
		CS_0024_003C_003E8__locals33.nowLevel = DAGPBMADNDP.JJDBINEHHEK;
		uint num5 = 0u;
		if (DAGPBMADNDP.FNOGFDGBOBN)
		{
			num5 = DAGPBMADNDP.HHBDKMMJLOC;
			DAGPBMADNDP.FNOGFDGBOBN = false;
		}
		else
		{
			num5 = DAGPBMADNDP.LDGIGHCJCIM;
		}
		if (DAGPBMADNDP.LMGOANJLDEI)
		{
			DAGPBMADNDP.LMGOANJLDEI = false;
		}
		else
		{
			DAGPBMADNDP.LFHHNPJNCFB = DAGPBMADNDP.JJDBINEHHEK;
		}
		uint num6 = 0u;
		num6 = ((DAGPBMADNDP.LFHHNPJNCFB >= LKPKEOCIFAI.HJEOEEHIBHG.ELODJGDGFKM) ? LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(DAGPBMADNDP.LFHHNPJNCFB).LDGIGHCJCIM : LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(DAGPBMADNDP.LFHHNPJNCFB + 1).LDGIGHCJCIM);
		uint num7 = 0u;
		num7 = (DAGPBMADNDP.JDIGKDIDPMG ? num6 : (LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(DAGPBMADNDP.JJDBINEHHEK + 1)?.GOLBJICPKEE ?? 0));
		num = (float)num5 / (float)num6;
		num2 = (float)num4 / (float)num7;
		bool flag2 = num3 != CS_0024_003C_003E8__locals33.nowLevel;
		CS_0024_003C_003E8__locals33.isLimitByCommander = DAGPBMADNDP.EKFOOBMPJBP && num4 == num7 - 1;
		CS_0024_003C_003E8__locals33.isNeedBreak = !DAGPBMADNDP.EKFOOBMPJBP && CS_0024_003C_003E8__locals33.nowLevel == DAGPBMADNDP.LNAPAONAFNB;
		flag = DAGPBMADNDP.JDIGKDIDPMG;
		if (!((CS_0024_003C_003E8__locals33.isLimitByCommander | CS_0024_003C_003E8__locals33.isNeedBreak) & flag2))
		{
			if (CS_0024_003C_003E8__locals33.isLimitByCommander)
			{
				NEHEGGCHOIG(JMIBAFKJDJF: false);
				BBJMACDNEFN.gameObject.SetActive(value: true);
			}
			else if (CS_0024_003C_003E8__locals33.isNeedBreak)
			{
				NEHEGGCHOIG(JMIBAFKJDJF: false);
			}
			else if (flag)
			{
				NEHEGGCHOIG(JMIBAFKJDJF: false);
				ColorUtility.TryParseHtmlString("#F0AF14", out var color);
				GAPBBEOBNKF.color = color;
				AKMOFPMJPGL.color = color;
				num2 = 1f;
				if (flag2)
				{
					num = 1f;
				}
			}
			else
			{
				CS_0024_003C_003E8__locals33.isNormalState = true;
				GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DAGPBMADNDP.LFHHNPJNCFB);
			}
		}
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DAGPBMADNDP.LFHHNPJNCFB);
		if (!flag2 && num != num2)
		{
			if (Mathf.Abs(num2 - num) < 0.02f)
			{
				num2 = num + 0.02f;
			}
			num2 = Mathf.Min(num2, 1f);
		}
		FLDPHCBCHLC.CPLCDGHJACL(AKMOFPMJPGL, MOADEILKMGP, num3, CS_0024_003C_003E8__locals33.nowLevel, num, num2, () =>
		{
			if (CS_0024_003C_003E8__locals33.isLimitByCommander)
			{
				CS_0024_003C_003E8__locals33._003C_003E4__this.NEHEGGCHOIG(JMIBAFKJDJF: false);
				CS_0024_003C_003E8__locals33._003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), CS_0024_003C_003E8__locals33._003C_003E4__this.DAGPBMADNDP.JJDBINEHHEK);
				CS_0024_003C_003E8__locals33._003C_003E4__this.BBJMACDNEFN.gameObject.SetActive(value: true);
			}
			else if (CS_0024_003C_003E8__locals33.isNeedBreak)
			{
				CS_0024_003C_003E8__locals33._003C_003E4__this.NEHEGGCHOIG(JMIBAFKJDJF: false);
				CS_0024_003C_003E8__locals33._003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), CS_0024_003C_003E8__locals33._003C_003E4__this.DAGPBMADNDP.JJDBINEHHEK);
				CS_0024_003C_003E8__locals33._003C_003E4__this.BBJMACDNEFN.gameObject.SetActive(value: true);
			}
		}, (int curTempLv) =>
		{
			if ((!CS_0024_003C_003E8__locals33.isLimitByCommander && !CS_0024_003C_003E8__locals33.isNeedBreak) || curTempLv != CS_0024_003C_003E8__locals33.nowLevel)
			{
				CS_0024_003C_003E8__locals33._003C_003E4__this.FKDCICCNLKE();
			}
			if (CS_0024_003C_003E8__locals33.isNormalState || curTempLv != CS_0024_003C_003E8__locals33.nowLevel)
			{
				CS_0024_003C_003E8__locals33._003C_003E4__this.FCIPPEFABAB(curTempLv);
			}
		}).Play();
	}

	[CompilerGenerated]
	private void JFELICBBNJD(float IMBDBDFDNLH)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between I4 and F4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if (!((float)(int)checked((ushort)/*Error near IL_0003: Stack underflow*/) <= IMBDBDFDNLH))
			{
				_ = 3;
				/*Error near IL_0007: Not a type handle*/;
			}
			if (/*Error near IL_0044: Stack underflow*/ < /*Error near IL_0044: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0049: Stack underflow*/ <= /*Error near IL_0049: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_004e: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004f: Stack underflow*/ == /*Error near IL_004f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error: End of method reached without returning.*/;
		}
		_ = /*Error near IL_004b: Stack underflow*/* /*Error near IL_004b: Stack underflow*/;
		/*Error near IL_004b: Unknown opcode: 0xF7*/;
	}

	private void FJBLPCGMNEC()
	{
		float duration = 0.5f;
		DOTween.To((float IMBDBDFDNLH) =>
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between I4 and F4
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				if ((float)(int)checked((ushort)/*Error near IL_0003: Stack underflow*/) <= IMBDBDFDNLH)
				{
					if (/*Error near IL_0044: Stack underflow*/ < /*Error near IL_0044: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0049: Stack underflow*/ <= /*Error near IL_0049: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_004e: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_004f: Stack underflow*/ == /*Error near IL_004f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 3;
					/*Error: End of method reached without returning.*/;
				}
				_ = 3;
				/*Error near IL_0007: Not a type handle*/;
			}
			_ = /*Error near IL_004b: Stack underflow*/* /*Error near IL_004b: Stack underflow*/;
			/*Error near IL_004b: Unknown opcode: 0xF7*/;
		}, EEEBPNHMEHA, 1f, duration).OnComplete(() =>
		{
			DKNPDEPIMPK();
		});
	}

	[CompilerGenerated]
	private void DKNPDEPIMPK()
	{
		JJHIOLJBPFG.gameObject.SetActive(DAGPBMADNDP.GOOJKACKHMK.MFFBKACMPJA);
		EEEBPNHMEHA = 0f;
		IAAMBMIKDFD();
		if (DAGPBMADNDP.GOOJKACKHMK.MFFBKACMPJA)
		{
			ColorUtility.TryParseHtmlString("#F0AF14", out var color);
			EDOMECOKKCM.color = color;
			MMJCJHGDHGJ.DGGKOILCEBJ(EDOMECOKKCM, 110f / 255f);
			IIELBLPBLKC.SetTrigger("WeaponLvUp");
		}
	}

	private void IAAMBMIKDFD()
	{
		if (DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE >= DAGPBMADNDP.GOOJKACKHMK.BFDIEKBOAAL)
		{
			ColorUtility.TryParseHtmlString("#F0AF14", out var color);
			EDOMECOKKCM.text = HOMJKCMHFCE.OEFJKLGKDEC(102224);
			EDOMECOKKCM.color = color;
			MMJCJHGDHGJ.DGGKOILCEBJ(EDOMECOKKCM, 110f / 255f);
			IIELBLPBLKC.SetTrigger("MaxLv_State");
		}
		else if (DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE == DAGPBMADNDP.GOOJKACKHMK.PCMMOEJPPCC)
		{
			NGEKNCPGGCL();
			IIELBLPBLKC.SetTrigger("Normal_State");
		}
		else
		{
			HNKBBAEICIN();
			IIELBLPBLKC.SetTrigger("Normal_State");
		}
	}

	private void IJHMDPLPOKG()
	{
		JPKIPGLBLLH CS_0024_003C_003E8__locals15 = new JPKIPGLBLLH();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.weaponData = DAGPBMADNDP.GOOJKACKHMK;
		KLDJONFHKHM.text = CS_0024_003C_003E8__locals15.weaponData.MOLMKCBPIAH;
		uint eLABLFABPEK = CS_0024_003C_003E8__locals15.weaponData.ELABLFABPEK;
		uint num = CS_0024_003C_003E8__locals15.weaponData.CBLHHMLLKCE - CS_0024_003C_003E8__locals15.weaponData.OKBKAOBJACM;
		if (num == 1)
		{
			num = 2u;
		}
		uint num2 = CS_0024_003C_003E8__locals15.weaponData.EFFLJHNNILP(num);
		if (CS_0024_003C_003E8__locals15.weaponData.EAAEKNOHFIF == 0)
		{
			IAAMBMIKDFD();
			return;
		}
		if (CS_0024_003C_003E8__locals15.weaponData.OKBKAOBJACM == 0)
		{
			if (CS_0024_003C_003E8__locals15.weaponData.MJHEPANOMHM == 0)
			{
				EEEBPNHMEHA = 0f;
			}
			else
			{
				EEEBPNHMEHA = ((float)CS_0024_003C_003E8__locals15.weaponData.LDGIGHCJCIM - (float)CS_0024_003C_003E8__locals15.weaponData.EAAEKNOHFIF * 1f) / (float)CS_0024_003C_003E8__locals15.weaponData.MJHEPANOMHM;
			}
		}
		else if (num2 == 0)
		{
			EEEBPNHMEHA = 0f;
		}
		else
		{
			EEEBPNHMEHA = (float)eLABLFABPEK / (float)num2;
		}
		EEEBPNHMEHA = Mathf.Max(0f, EEEBPNHMEHA);
		EDOMECOKKCM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), CS_0024_003C_003E8__locals15.weaponData.CBLHHMLLKCE) + $"({Mathf.CeilToInt(EEEBPNHMEHA * 100f)}%)";
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
		{
			CS_0024_003C_003E8__locals15.NBPPJBOJGFJ();
		});
	}

	public void HIELPBIFFON(ulong ANDEEAHCJKO)
	{
		if (ANDEEAHCJKO != 0)
		{
			ALFFJIFGOEK.gameObject.SetActive(value: true);
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(391052);
		}
	}

	private void JLGNPKDGEKC()
	{
		if (DAGPBMADNDP != null)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(DAGPBMADNDP.BOHJCMEPBHO);
			LBHEJMDLBEI.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById.CLPIBAHMDDP);
			KKCAKFGEILN.text = DAGPBMADNDP.GOPBIHCCKAD.MOLMKCBPIAH.EFBNCCHMFCE;
			if (!EGOIMDGDPBC)
			{
				COGMGLANOMN();
			}
			else
			{
				NEHEGGCHOIG(JMIBAFKJDJF: false);
				GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DAGPBMADNDP.LFHHNPJNCFB);
				AKMOFPMJPGL.fillAmount = 1f;
			}
			IJHMDPLPOKG();
		}
	}

	public GNKPDEIMENF(Transform NMMILDIJDLE)
	{
		string text = "Settlement/CombatWinChrShowItemV2.prefab";
		string lJOKKHADJFE = "Assets/_UI/Combat/" + text;
		ADEEMNGBBNB = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE);
		HIOANICBEIA = ADEEMNGBBNB.transform;
		CHGDHFKLIFB = HIOANICBEIA.GetComponent<LuaBindingNew>();
		IAPELLFHCEL = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_RootExp") as Transform;
		OBOEPKHJEBJ = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_None") as Transform;
		LAAFPKIIJNJ = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Chr") as Transform;
		LBHEJMDLBEI = CHGDHFKLIFB.JOKJKBCBJAG("mImg_ChrExp") as Image;
		KKCAKFGEILN = CHGDHFKLIFB.JOKJKBCBJAG("mText_ChrExpName") as Text;
		GAPBBEOBNKF = CHGDHFKLIFB.JOKJKBCBJAG("mText_LvExp") as Text;
		AKMOFPMJPGL = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Now") as Image;
		MOADEILKMGP = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Add") as Image;
		DDJOJFIFGHB = CHGDHFKLIFB.JOKJKBCBJAG("mImg_LevelIcon") as Image;
		PBOGKCIAPMG = CHGDHFKLIFB.JOKJKBCBJAG("mImg_LevelIcon2") as Image;
		EEANFOEBBDI = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_LvUpEffect") as Transform;
		OBDEGDJOAMI = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_EffectRoot") as Transform;
		KLDJONFHKHM = CHGDHFKLIFB.JOKJKBCBJAG("mText_WeaponName") as Text;
		EDOMECOKKCM = CHGDHFKLIFB.JOKJKBCBJAG("mText_Lv1") as Text;
		NOMFFLLGECG = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_WeaponExpSwitch") as Transform;
		JJHIOLJBPFG = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_WeaponLevelUp") as Transform;
		KJDEHHPOFHE = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_WeaponLvUpEffect") as Transform;
		IIELBLPBLKC = CHGDHFKLIFB.JOKJKBCBJAG("mAni_Root") as Animator;
		BBJMACDNEFN = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GunLimit") as Transform;
		AJDBBKBFHCI = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_WeaponLimit") as Transform;
		ALFFJIFGOEK = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpChrEnforce") as Transform;
		ALFFJIFGOEK.gameObject.SetActive(value: false);
		LDIMAGLOLCN = CHGDHFKLIFB.JOKJKBCBJAG("mText_Text") as Text;
		KJDEHHPOFHE.gameObject.SetActive(value: false);
		HFANPAHHFIB = EEANFOEBBDI.GetComponent<UICommonContainer>();
		HFANPAHHFIB.gameObject.SetActive(value: false);
		DFMBAMGPMHP = HFANPAHHFIB.HFMJBAMEBMN().GetComponent<ParticleSystem>();
		DFMBAMGPMHP.gameObject.SetActive(value: false);
		AKMOFPMJPGL.fillAmount = 0f;
		MOADEILKMGP.fillAmount = 0f;
	}

	[CompilerGenerated]
	private void MCMBAPEHKPM(float IMBDBDFDNLH)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between I4 and F4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if (!((float)(int)checked((ushort)/*Error near IL_0003: Stack underflow*/) <= IMBDBDFDNLH))
			{
				_ = 3;
				/*Error near IL_0007: Not a type handle*/;
			}
			if (/*Error near IL_0044: Stack underflow*/ < /*Error near IL_0044: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0049: Stack underflow*/ <= /*Error near IL_0049: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_004e: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004f: Stack underflow*/ == /*Error near IL_004f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error: End of method reached without returning.*/;
		}
		_ = /*Error near IL_004b: Stack underflow*/* /*Error near IL_004b: Stack underflow*/;
		/*Error near IL_004b: Unknown opcode: 0xF7*/;
	}

	public void NOEBKMJFNLL(uint GLMHFKJLMDP, uint JJDBINEHHEK, uint EICKOKPLAJM, uint DNMCDPDMKCM, uint NLCJHAFHLMG)
	{
		if (GLMHFKJLMDP == 0)
		{
			LAAFPKIIJNJ.gameObject.SetActive(value: false);
			OBOEPKHJEBJ.gameObject.SetActive(value: true);
			return;
		}
		PPNGODFBGID = GLMHFKJLMDP;
		LAAFPKIIJNJ.gameObject.SetActive(value: true);
		OBOEPKHJEBJ.gameObject.SetActive(value: false);
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
		uint num = ((NLCJHAFHLMG == 0) ? pCODPEIDJAH.OKKOOLHAJIJ : NLCJHAFHLMG);
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
		LBHEJMDLBEI.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById.CLPIBAHMDDP);
		KKCAKFGEILN.text = pCODPEIDJAH.MOLMKCBPIAH.EFBNCCHMFCE;
		NEHEGGCHOIG(JMIBAFKJDJF: false);
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), JJDBINEHHEK);
		AKMOFPMJPGL.fillAmount = 1f;
		EJNIMGOPKGL dataById2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EICKOKPLAJM);
		if (dataById2 != null)
		{
			KLDJONFHKHM.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.MOLMKCBPIAH);
			EDOMECOKKCM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DNMCDPDMKCM);
		}
		NEHEGGCHOIG(JMIBAFKJDJF: false);
		IIELBLPBLKC.SetTrigger("Normal_State");
	}

	public void EINIOECBBIP()
	{
		OBDEGDJOAMI.gameObject.SetActive(value: false);
	}

	public void PKBKGFGNFBL(EOICOPLMKAL AODHMFGGAJN, HAGAKAADOFL JBBEPGIGPLF, uint EMIKLOFLJFL, bool FGNIEEDGJLO)
	{
		DAGPBMADNDP = AODHMFGGAJN;
		DDOHNMDHHDA = JBBEPGIGPLF;
		if (DAGPBMADNDP == null && DDOHNMDHHDA == null)
		{
			LAAFPKIIJNJ.gameObject.SetActive(value: false);
			OBOEPKHJEBJ.gameObject.SetActive(value: true);
			return;
		}
		LAAFPKIIJNJ.gameObject.SetActive(value: true);
		OBOEPKHJEBJ.gameObject.SetActive(value: false);
		JLGNPKDGEKC();
		IKLFHINLCLH(EMIKLOFLJFL, FGNIEEDGJLO);
		if (EGOIMDGDPBC)
		{
			ALFFJIFGOEK.gameObject.SetActive(value: true);
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(80335);
		}
		if (DAGPBMADNDP != null)
		{
			PPNGODFBGID = DAGPBMADNDP.OMPKIALFHKL;
		}
	}

	private void NGEKNCPGGCL()
	{
		bool flag = DAGPBMADNDP.GOOJKACKHMK.MJHEPANOMHM == DAGPBMADNDP.GOOJKACKHMK.LDGIGHCJCIM + 1;
		if (DAGPBMADNDP.GOOJKACKHMK.EAEJMJIFLOE != 0)
		{
			if (flag)
			{
				JCPDHKCEJDL(DAGPBMADNDP.GOOJKACKHMK, LDDEFKMGGMO.RedPcr);
			}
			else
			{
				JCPDHKCEJDL(DAGPBMADNDP.GOOJKACKHMK, LDDEFKMGGMO.Pcr);
			}
			if (LKPKEOCIFAI.HJEOEEHIBHG.PMBGIKKJALC <= DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE && DAGPBMADNDP.GOOJKACKHMK.EAEJMJIFLOE != 0)
			{
				JCPDHKCEJDL(DAGPBMADNDP.GOOJKACKHMK, LDDEFKMGGMO.ExpSwithch);
			}
		}
		else
		{
			JCPDHKCEJDL(DAGPBMADNDP.GOOJKACKHMK, LDDEFKMGGMO.NoPcr);
		}
	}

	private void FKDCICCNLKE()
	{
		EEANFOEBBDI.gameObject.SetActive(value: true);
		HFANPAHHFIB.gameObject.SetActive(value: true);
		DFMBAMGPMHP.gameObject.SetActive(value: true);
		DFMBAMGPMHP.Play();
	}

	private void HNKBBAEICIN()
	{
		if (DAGPBMADNDP.GOOJKACKHMK.EAEJMJIFLOE != 0)
		{
			if (DAGPBMADNDP.GOOJKACKHMK.AFHLBNHMDCK)
			{
				JCPDHKCEJDL(DAGPBMADNDP.GOOJKACKHMK, LDDEFKMGGMO.ExpSwithch);
			}
			else
			{
				JCPDHKCEJDL(DAGPBMADNDP.GOOJKACKHMK, LDDEFKMGGMO.Pcr);
			}
			if (LKPKEOCIFAI.HJEOEEHIBHG.PMBGIKKJALC <= DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE)
			{
				JCPDHKCEJDL(DAGPBMADNDP.GOOJKACKHMK, LDDEFKMGGMO.ExpSwithch);
			}
		}
		else
		{
			JCPDHKCEJDL(DAGPBMADNDP.GOOJKACKHMK, LDDEFKMGGMO.NoPcr);
		}
		EDOMECOKKCM.color = Color.white;
	}

	private void IKLFHINLCLH(uint JACONMNICNN, bool FGNIEEDGJLO)
	{
		if (DDOHNMDHHDA == null)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
		if (dataById != null)
		{
			LBHEJMDLBEI.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById.CLPIBAHMDDP);
		}
		KKCAKFGEILN.text = DDOHNMDHHDA.MOLMKCBPIAH.EFBNCCHMFCE;
		AKMOFPMJPGL.fillAmount = 1f;
		uint num = DDOHNMDHHDA.JJDBINEHHEK;
		uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		if (FGNIEEDGJLO)
		{
			num = ((num >= level) ? num : level);
		}
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), num);
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.MCCIABBBANE(DDOHNMDHHDA.GNENGMCHKGN);
		if (cCLIEPEBJPB != null)
		{
			uint num2 = DDOHNMDHHDA.DBPAPJMNOAH;
			if (FGNIEEDGJLO)
			{
				num2 = ((num2 >= level) ? num2 : level);
			}
			KLDJONFHKHM.text = cCLIEPEBJPB.MOLMKCBPIAH;
			EDOMECOKKCM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), num2);
		}
		NEHEGGCHOIG(JMIBAFKJDJF: false);
		IIELBLPBLKC.SetTrigger("Normal_State");
	}

	[CompilerGenerated]
	private void KPEDPFDOPML(float IMBDBDFDNLH)
	{
		EDOMECOKKCM.text = string.Format(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DAGPBMADNDP.GOOJKACKHMK.CBLHHMLLKCE) + $"(<color=#C1422F>{Mathf.CeilToInt(IMBDBDFDNLH)}%</color>)");
	}
}
