using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.MiniGame.Butt;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AOAEHHCELJJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JMACPLIAHLO
	{
		public bool DAEMJHOIEDL;

		public JMACPLIAHLO(bool DAEMJHOIEDL)
		{
			this.DAEMJHOIEDL = DAEMJHOIEDL;
		}
	}

	[CompilerGenerated]
	private sealed class FFKNILHNBHE
	{
		public AOAEHHCELJJ _003C_003E4__this;

		public string spineName;

		internal void ACKLCADGFBP(string path, Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (gameObject == null)
			{
				return;
			}
			_003C_003E4__this.BDADFOGMDCG = gameObject;
			gameObject.transform.SetParent(_003C_003E4__this.LAAFPKIIJNJ, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
			component.PBEDHJLFBHF(spineName);
			component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
			if (_003C_003E4__this.FKIHIKCOBCO.FBEMKFCFKCF == HHNNDCPEMEA.PvE)
			{
				if (_003C_003E4__this.DAEMJHOIEDL)
				{
					component.PADJHECFOCO(1, "cry", EIJJJNEBLLN: true);
				}
				else
				{
					component.PADJHECFOCO(1, "happy", EIJJJNEBLLN: true);
				}
			}
			else if (_003C_003E4__this.DAEMJHOIEDL)
			{
				component.PADJHECFOCO(1, "happy", EIJJJNEBLLN: true);
			}
			else
			{
				component.PADJHECFOCO(1, "cry", EIJJJNEBLLN: true);
			}
		}

		public FFKNILHNBHE()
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

	private bool DAEMJHOIEDL;

	private GameObject BDADFOGMDCG;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text MDPHBEDHNFI;

	private GFButton PKFDNBHHLNA;

	private GFButton AHPKDCHMMLK;

	private Text EGGFMCMCMOK;

	private RectTransform LAAFPKIIJNJ;

	public unsafe DFMLKOMDEMF FKIHIKCOBCO
	{
		get
		{
			if (*(byte*)3 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Invalid branch target*/;
		}
	}

	private void IFOICOFPLGE(uint GLMHFKJLMDP)
	{
		FFKNILHNBHE CS_0024_003C_003E8__locals9 = new FFKNILHNBHE();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CLHFHGJABNF cLHFHGJABNF = HOMJKCMHFCE.PJCFELKGNKN(GLMHFKJLMDP);
		if (cLHFHGJABNF == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.spineName = cLHFHGJABNF.ENLMGGLOEFO;
		Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(CS_0024_003C_003E8__locals9.spineName, (string path, Object o, object u) =>
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.BDADFOGMDCG = gameObject;
				gameObject.transform.SetParent(CS_0024_003C_003E8__locals9._003C_003E4__this.LAAFPKIIJNJ, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				component.PBEDHJLFBHF(CS_0024_003C_003E8__locals9.spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				if (CS_0024_003C_003E8__locals9._003C_003E4__this.FKIHIKCOBCO.FBEMKFCFKCF == HHNNDCPEMEA.PvE)
				{
					if (CS_0024_003C_003E8__locals9._003C_003E4__this.DAEMJHOIEDL)
					{
						component.PADJHECFOCO(1, "cry", EIJJJNEBLLN: true);
					}
					else
					{
						component.PADJHECFOCO(1, "happy", EIJJJNEBLLN: true);
					}
				}
				else if (CS_0024_003C_003E8__locals9._003C_003E4__this.DAEMJHOIEDL)
				{
					component.PADJHECFOCO(1, "happy", EIJJJNEBLLN: true);
				}
				else
				{
					component.PADJHECFOCO(1, "cry", EIJJJNEBLLN: true);
				}
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		ButtonEventTriggerListener.GMBACJEEACH(PKFDNBHHLNA).onClick = FBFDCCKDONP;
		if (FKIHIKCOBCO.FBEMKFCFKCF == HHNNDCPEMEA.PvE)
		{
			MDPHBEDHNFI.text = (DAEMJHOIEDL ? HOMJKCMHFCE.OEFJKLGKDEC(802516) : HOMJKCMHFCE.OEFJKLGKDEC(802517));
			NJLBAIADAGE bFEPKIKLONG = FKIHIKCOBCO.BFEPKIKLONG;
			if (bFEPKIKLONG != null)
			{
				EGGFMCMCMOK.text = JPKBLHJDOAI.MEKONCAOKFG(DAEMJHOIEDL ? bFEPKIKLONG.DNDHGKBEEGF : bFEPKIKLONG.BGMPJOJIIEJ);
			}
			IFOICOFPLGE(FKIHIKCOBCO.GLMHFKJLMDP);
		}
		else
		{
			MDPHBEDHNFI.text = (DAEMJHOIEDL ? HOMJKCMHFCE.OEFJKLGKDEC(802544) : HOMJKCMHFCE.OEFJKLGKDEC(802545));
			Enemy enemy = FKIHIKCOBCO.HHLGILNGOJL();
			NJLBAIADAGE nJLBAIADAGE = (enemy.isLeft ? FKIHIKCOBCO.BFEPKIKLONG : FKIHIKCOBCO.ABKNCGMEBHI);
			EGGFMCMCMOK.text = JPKBLHJDOAI.MEKONCAOKFG(DAEMJHOIEDL ? nJLBAIADAGE.KICKJGOJNLB : nJLBAIADAGE.FAAIDLFGFPG);
			IFOICOFPLGE(enemy.gunId);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		FKIHIKCOBCO.LNDPINBLLDM();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public AOAEHHCELJJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is JMACPLIAHLO jMACPLIAHLO)
		{
			DAEMJHOIEDL = jMACPLIAHLO.DAEMJHOIEDL;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PKFDNBHHLNA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnRestart");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnConfirm");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BDADFOGMDCG);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KNLOEPNJDIK.SetBool("Bool", DAEMJHOIEDL);
	}

	private void FBFDCCKDONP(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		FKIHIKCOBCO.BNBHFBPAMNB();
	}
}
