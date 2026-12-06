using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LNDFCONBBBG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum PFCCAJMCPMD
	{
		AphelionTheme = 10201,
		MeiLingGift,
		FirstHalfSignIn,
		GiftFreeSkin,
		SecondHalfSignIn,
		PreIntenseBattle,
		End
	}

	private enum FLHOPCOHBJN
	{
		None,
		OperateActivity,
		ThemeActivity,
		GaChaActivity,
		StoreActivity,
		End
	}

	[CompilerGenerated]
	private sealed class JJCEEAEGCGP
	{
		public long open_time;

		public long close_time;

		public EDMDMPHADHM data;

		public LNDFCONBBBG _003C_003E4__this;

		public FLHOPCOHBJN relationTableType;

		public PFCCAJMCPMD welfareType;

		public int jumpID;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void KMEGGKCKBPK(int code)
		{
			if (code == -1000001)
			{
				_003C_003E4__this.MJMOPEABMOJ(PFCCAJMCPMD.MeiLingGift);
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, _003C_003E4__this.MKMENIDKPFL);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		}

		public JJCEEAEGCGP()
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

		internal void DICBFFKIACE(GameObject go)
		{
			if (close_time != 0L)
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num < open_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
					return;
				}
				if (num >= close_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
					return;
				}
			}
			if (relationTableType == FLHOPCOHBJN.OperateActivity && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(data.IMBDBDFDNLH))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
				return;
			}
			FIPBALAHCPI((int)welfareType);
			_003C_003E4__this.FOHFMENLIFC(NMBFAHLNFFF: false);
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(jumpID);
		}

		internal void OKPGFDFKAAP(GameObject go)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num < open_time)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
				return;
			}
			if (num >= close_time)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
				return;
			}
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(900009));
				return;
			}
			Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(data.IMBDBDFDNLH, out var _, out var APEJLAGPNBJ);
			if (APEJLAGPNBJ != 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(990006));
			}
			else
			{
				if (CPCHHGOFGPK.NADKMOPHAHO())
				{
					return;
				}
				CPCHHGOFGPK.HLOBHDPCLOL();
				HELKEILIGGJ dKMPBDOFJNA = new HELKEILIGGJ
				{
					EGMMPPMFOHG = data.IMBDBDFDNLH
				};
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int code) =>
				{
					if (code == -1000001)
					{
						_003C_003E4__this.MJMOPEABMOJ(PFCCAJMCPMD.MeiLingGift);
						PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, _003C_003E4__this.MKMENIDKPFL);
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
					}
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class GMABBHBPPBF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LNDFCONBBBG _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GMABBHBPPBF(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			LNDFCONBBBG lNDFCONBBBG = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (lNDFCONBBBG.LAMGCAGFDMN.Count > 0)
				{
					RectTransform content = lNDFCONBBBG.LMENDEHAAFE.content;
					Transform transform = lNDFCONBBBG.LAMGCAGFDMN.get_Item(lNDFCONBBBG.LAMGCAGFDMN.Count - 1).transform;
					Canvas.ForceUpdateCanvases();
					float num2 = lNDFCONBBBG.LMENDEHAAFE.transform.InverseTransformPoint(lNDFCONBBBG.LMENDEHAAFE.content.position).x - lNDFCONBBBG.LMENDEHAAFE.transform.InverseTransformPoint(transform.transform.position).x;
					num2 += lNDFCONBBBG.LMENDEHAAFE.viewport.rect.width * 0.5f;
					content.anchoredPosition = new Vector2(num2, content.anchoredPosition.y);
				}
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (lNDFCONBBBG.LAMGCAGFDMN.Count > 0)
				{
					foreach (Animator item in lNDFCONBBBG.LAMGCAGFDMN)
					{
						item.SetInteger(CCDGLFGLMNC, 1);
					}
					lNDFCONBBBG.LAMGCAGFDMN.Clear();
				}
				lNDFCONBBBG.PNKHGHDDBMC(Vector2.zero);
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static uint OEILEEOHFNO = 102u;

	private Canvas NCJNIAKGDKG;

	private uint LNELHJPOFHG;

	private List<Animator> OALDDLDNFNP = new List<Animator>();

	private List<Animator> LAMGCAGFDMN = new List<Animator>();

	private Action ANJOHJCAHBJ;

	private bool CFEIJLACKAO;

	private static readonly int JGLNGJCHFEK = Animator.StringToHash("Switch_Slide");

	private static readonly int CCDGLFGLMNC = Animator.StringToHash("Switch_Lock");

	private static readonly int AEKKIFDNCHB = Animator.StringToHash("Locked");

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private LuaBindingNew EBPOFLJGDIC;

	private Text CODCJAHHAHH;

	private Text GKNELALDNGH;

	private Text DIGOAJOPIIO;

	private Text EMFBCGFBGCD;

	private Text IPKKMCNEFKN;

	private Text PNDCIAEAIHM;

	private Text ALECGJNLLNK;

	private Text KBADMONMIGD;

	private Text OFOFBIBAKNE;

	private Text AEAEMNGPIFA;

	private Text HJDPFNFAPHA;

	private GFButton GGMOOAPGDEF;

	private GFButton KPJIBIJFAEP;

	private GFButton LONAPAGEDEP;

	private GFButton DDFCKMALEEC;

	private GFButton FGGHGIMHKCE;

	private GFButton MFOACPGPPMN;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HLCPHHNFPDO;

	private RectTransform PPJLLJAAKJN;

	private RectTransform GAFIOMFDJGE;

	private RectTransform MKOKLKBGLMO;

	private RectTransform HCCCMKBBEIF;

	private RectTransform LAJMPDNBNJG;

	private ScrollRect LMENDEHAAFE;

	private RectTransform DBLPGCHHCGH;

	private Animator FCOAKGDNDOA;

	private Animator HGCHLMEHGJC;

	private Camera CHDILGJOOFN
	{
		get
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xE3*/;
		}
	}

	private void MJMOPEABMOJ(PFCCAJMCPMD EMKDGOKGNDN)
	{
		RectTransform rectTransform = null;
		switch (EMKDGOKGNDN)
		{
		case PFCCAJMCPMD.AphelionTheme:
			rectTransform = HCCCMKBBEIF;
			break;
		case PFCCAJMCPMD.MeiLingGift:
			rectTransform = HLCPHHNFPDO;
			break;
		case PFCCAJMCPMD.FirstHalfSignIn:
			rectTransform = PPJLLJAAKJN;
			break;
		case PFCCAJMCPMD.GiftFreeSkin:
			rectTransform = LAJMPDNBNJG;
			break;
		case PFCCAJMCPMD.SecondHalfSignIn:
			rectTransform = MKOKLKBGLMO;
			break;
		case PFCCAJMCPMD.PreIntenseBattle:
			rectTransform = GAFIOMFDJGE;
			break;
		}
		if (!(rectTransform == null))
		{
			rectTransform.parent.gameObject.KLCJCELOAKB(AKLOJKJOFEA((int)EMKDGOKGNDN));
		}
	}

	[IteratorStateMachine(typeof(GMABBHBPPBF))]
	private IEnumerator JBOMKHJOEFD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GMABBHBPPBF(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private static bool AKLOJKJOFEA(int EMKDGOKGNDN)
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(EMKDGOKGNDN);
		if (EMKDGOKGNDN == 10202)
		{
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
			{
				return false;
			}
			Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(dataById.IMBDBDFDNLH, out var _, out var APEJLAGPNBJ);
			return APEJLAGPNBJ == 0;
		}
		switch ((FLHOPCOHBJN)dataById.PAPJDGEPNMB)
		{
		case FLHOPCOHBJN.OperateActivity:
		{
			bool flag = true;
			if (dataById.KNEMMMIOCAB != 0)
			{
				JIPGEIIMFKB dataById4 = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(dataById.KNEMMMIOCAB);
				if (dataById4 != null)
				{
					FAFCPDMBAPK dataById5 = LKPKEOCIFAI.FMAENDIFGLI.GetDataById(dataById4.MEEEPLDGHBJ);
					if (dataById5 != null && dataById5.OBHOMLEBHMD != "UIActivityDialog")
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH))
				{
					return false;
				}
				return !HGLLAODGAOP(EMKDGOKGNDN);
			}
			if (Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
			{
				return false;
			}
			return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
		}
		case FLHOPCOHBJN.ThemeActivity:
			if (Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(dataById.IMBDBDFDNLH, 0u))
			{
				return true;
			}
			break;
		case FLHOPCOHBJN.GaChaActivity:
		{
			PPFOGGEBJNC dataById3 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(dataById.IMBDBDFDNLH);
			uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (dataById3.GINCOJIAGKC > 0 && num2 < dataById3.ACFFDNHHDGH && num2 >= dataById3.GINCOJIAGKC)
			{
				return false;
			}
			return Singleton<HAICIEFCEOB>.Instance.KGJPLIIPIBB(dataById.IMBDBDFDNLH);
		}
		case FLHOPCOHBJN.StoreActivity:
		{
			KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(dataById.IMBDBDFDNLH);
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (dataById2.DPNEGCDHJHI > 0 && num < dataById2.MNHAHNPNCGH && num >= dataById2.DPNEGCDHJHI)
			{
				return false;
			}
			break;
		}
		}
		return !HGLLAODGAOP(EMKDGOKGNDN);
	}

	private void MKMENIDKPFL()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10202L);
		Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(dataById.IMBDBDFDNLH, out var _, out var APEJLAGPNBJ);
		GGMOOAPGDEF.transform.GetComponent<Animator>().SetBool(AEKKIFDNCHB, APEJLAGPNBJ == 0);
	}

	private string OOIIANCJLMP(uint DJBGJECPPLA)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	[CompilerGenerated]
	private void ENBLBJKAODO(GameObject PJIBLJBPEAO)
	{
		FOHFMENLIFC(NMBFAHLNFFF: false);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		ANJOHJCAHBJ?.Invoke();
	}

	[CompilerGenerated]
	private void FDBEIJAINFH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			MJMOPEABMOJ(PFCCAJMCPMD.GiftFreeSkin);
		}
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FOHFMENLIFC(NMBFAHLNFFF: false);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			ANJOHJCAHBJ?.Invoke();
		};
		MKFMPMFFOLA.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
	}

	private void PNKHGHDDBMC(Vector2 BLPHMCDJGKI)
	{
		Transform transform = DBLPGCHHCGH.transform;
		while (NCJNIAKGDKG == null && transform != null)
		{
			NCJNIAKGDKG = transform.GetComponent<Canvas>();
			transform = transform.parent;
		}
		if (NCJNIAKGDKG != null)
		{
			Vector2 vector = CHDILGJOOFN.WorldToScreenPoint(DBLPGCHHCGH.transform.TransformPoint(DBLPGCHHCGH.rect.min));
			Vector2 vector2 = CHDILGJOOFN.WorldToScreenPoint(DBLPGCHHCGH.transform.TransformPoint(DBLPGCHHCGH.rect.max));
			for (int i = 0; i < OALDDLDNFNP.Count; i++)
			{
				Animator animator = OALDDLDNFNP.get_Item(i);
				if (!(animator == null))
				{
					Vector2 vector3 = CHDILGJOOFN.WorldToScreenPoint(animator.transform.position);
					bool flag = vector3.x > vector.x && vector3.x < vector2.x;
					if (flag != animator.GetBool(JGLNGJCHFEK))
					{
						animator.SetBool(JGLNGJCHFEK, flag);
					}
				}
			}
		}
		if (CFEIJLACKAO && Mathf.Abs(BLPHMCDJGKI.x) > 0.001f)
		{
			CFEIJLACKAO = false;
			HGCHLMEHGJC.transform.parent.KJKHOEOBEPE(CFEIJLACKAO);
		}
	}

	private static void PMKMIGDFMAK(int EMKDGOKGNDN)
	{
		int num = EMKDGOKGNDN / 100;
		int num2 = EMKDGOKGNDN % 100;
		string key = $"Welfare_lock_{num}_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}";
		if (!PlayerPrefs.HasKey(key))
		{
			PlayerPrefs.SetInt(key, 1 << num2);
			return;
		}
		int num3 = PlayerPrefs.GetInt(key);
		PlayerPrefs.SetInt(key, num3 | (1 << num2));
	}

	private void PEFEECLIDJG()
	{
		LMENDEHAAFE.onValueChanged.AddListener(PNKHGHDDBMC);
	}

	private void AJADEGGCNOK()
	{
		LMENDEHAAFE.onValueChanged.RemoveListener(PNKHGHDDBMC);
	}

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		OALDDLDNFNP.Clear();
		NCJNIAKGDKG = null;
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LNELHJPOFHG = OEILEEOHFNO;
		EAIELJDFLDI();
		PEFEECLIDJG();
		CIBHKKGJLFC();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MKMENIDKPFL();
		PNKHGHDDBMC(Vector2.zero);
		EBPOFLJGDIC.StartCoroutine(JBOMKHJOEFD());
		MAIFJPCNBGP();
	}

	private void INMKOGAEEAG(PFCCAJMCPMD EMKDGOKGNDN, EDMDMPHADHM DMLAAAJAFLL)
	{
		JJCEEAEGCGP CS_0024_003C_003E8__locals46 = new JJCEEAEGCGP();
		CS_0024_003C_003E8__locals46.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals46._003C_003E4__this = this;
		CS_0024_003C_003E8__locals46.welfareType = EMKDGOKGNDN;
		CS_0024_003C_003E8__locals46.open_time = 0L;
		CS_0024_003C_003E8__locals46.close_time = 0L;
		CS_0024_003C_003E8__locals46.relationTableType = (FLHOPCOHBJN)CS_0024_003C_003E8__locals46.data.PAPJDGEPNMB;
		switch (CS_0024_003C_003E8__locals46.relationTableType)
		{
		case FLHOPCOHBJN.OperateActivity:
		{
			IONLBPFBHCB dataById6 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(CS_0024_003C_003E8__locals46.data.IMBDBDFDNLH);
			CS_0024_003C_003E8__locals46.open_time = dataById6.PJGLDKEOBNI;
			CS_0024_003C_003E8__locals46.close_time = dataById6.DPNEGCDHJHI;
			break;
		}
		case FLHOPCOHBJN.ThemeActivity:
		{
			DALANANJKPD dataById3 = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(CS_0024_003C_003E8__locals46.data.IMBDBDFDNLH);
			KCGABDGICPG dataById4 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById3.DJLAMPPNPGE[0]);
			FIIHKPPPKLA dataById5 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById4.JCBIJCJMMHJ);
			CS_0024_003C_003E8__locals46.open_time = dataById5.PJGLDKEOBNI;
			CS_0024_003C_003E8__locals46.close_time = dataById5.DPNEGCDHJHI;
			break;
		}
		case FLHOPCOHBJN.GaChaActivity:
		{
			PPFOGGEBJNC dataById2 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(CS_0024_003C_003E8__locals46.data.IMBDBDFDNLH);
			CS_0024_003C_003E8__locals46.open_time = dataById2.ACFFDNHHDGH;
			CS_0024_003C_003E8__locals46.close_time = dataById2.GINCOJIAGKC;
			break;
		}
		case FLHOPCOHBJN.StoreActivity:
		{
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(CS_0024_003C_003E8__locals46.data.IMBDBDFDNLH);
			CS_0024_003C_003E8__locals46.open_time = dataById.MNHAHNPNCGH;
			CS_0024_003C_003E8__locals46.close_time = dataById.DPNEGCDHJHI;
			break;
		}
		default:
			UnityEngine.Debug.LogError($"异常，新增了关联表类型或配置错误, type:{CS_0024_003C_003E8__locals46.data.PAPJDGEPNMB}");
			break;
		}
		CS_0024_003C_003E8__locals46.jumpID = (int)CS_0024_003C_003E8__locals46.data.KNEMMMIOCAB;
		GFButton gFButton = null;
		Text text = null;
		switch (CS_0024_003C_003E8__locals46.welfareType)
		{
		case PFCCAJMCPMD.AphelionTheme:
			gFButton = FGGHGIMHKCE;
			text = AEAEMNGPIFA;
			PNDCIAEAIHM.text = NJLJGIPKOMP.DPNHHMCGAOC(CS_0024_003C_003E8__locals46.close_time);
			break;
		case PFCCAJMCPMD.MeiLingGift:
			OALDDLDNFNP.Add(GGMOOAPGDEF.transform.GetComponent<Animator>());
			MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = (GameObject go) =>
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num < CS_0024_003C_003E8__locals46.open_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
				}
				else if (num >= CS_0024_003C_003E8__locals46.close_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
				}
				else if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(900009));
				}
				else
				{
					Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(CS_0024_003C_003E8__locals46.data.IMBDBDFDNLH, out var _, out var APEJLAGPNBJ);
					if (APEJLAGPNBJ != 0)
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(990006));
					}
					else if (!CPCHHGOFGPK.NADKMOPHAHO())
					{
						CPCHHGOFGPK.HLOBHDPCLOL();
						HELKEILIGGJ dKMPBDOFJNA = new HELKEILIGGJ
						{
							EGMMPPMFOHG = CS_0024_003C_003E8__locals46.data.IMBDBDFDNLH
						};
						Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int code) =>
						{
							if (code == -1000001)
							{
								CS_0024_003C_003E8__locals46._003C_003E4__this.MJMOPEABMOJ(PFCCAJMCPMD.MeiLingGift);
								PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, CS_0024_003C_003E8__locals46._003C_003E4__this.MKMENIDKPFL);
								Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
							}
						});
					}
				}
			};
			text = CODCJAHHAHH;
			break;
		case PFCCAJMCPMD.FirstHalfSignIn:
			gFButton = KPJIBIJFAEP;
			text = GKNELALDNGH;
			break;
		case PFCCAJMCPMD.GiftFreeSkin:
			gFButton = MFOACPGPPMN;
			text = HJDPFNFAPHA;
			OALDDLDNFNP.Add(FCOAKGDNDOA);
			break;
		case PFCCAJMCPMD.SecondHalfSignIn:
			gFButton = DDFCKMALEEC;
			text = EMFBCGFBGCD;
			break;
		case PFCCAJMCPMD.PreIntenseBattle:
			gFButton = LONAPAGEDEP;
			text = DIGOAJOPIIO;
			break;
		}
		if (CS_0024_003C_003E8__locals46.close_time != 0L)
		{
			text.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			text.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals46.open_time) + "-" + OOIIANCJLMP((uint)CS_0024_003C_003E8__locals46.close_time);
		}
		else
		{
			text.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		if (!(gFButton != null))
		{
			return;
		}
		Animator component = gFButton.transform.GetComponent<Animator>();
		if (component != null)
		{
			OALDDLDNFNP.Add(component);
			if (component.GOAJKKDBDLI("Switch_Lock"))
			{
				if (CS_0024_003C_003E8__locals46.close_time != 0L)
				{
					if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < CS_0024_003C_003E8__locals46.open_time)
					{
						component.SetInteger(CCDGLFGLMNC, 0);
					}
					else if (!EAHGJMNNBHP((int)CS_0024_003C_003E8__locals46.welfareType))
					{
						component.SetInteger(CCDGLFGLMNC, 0);
						LAMGCAGFDMN.Add(component);
						PMKMIGDFMAK((int)CS_0024_003C_003E8__locals46.welfareType);
					}
					else
					{
						component.SetInteger(CCDGLFGLMNC, 2);
					}
				}
				else
				{
					component.SetInteger(CCDGLFGLMNC, 2);
				}
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(gFButton).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals46.close_time != 0L)
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num < CS_0024_003C_003E8__locals46.open_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
					return;
				}
				if (num >= CS_0024_003C_003E8__locals46.close_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
					return;
				}
			}
			if (CS_0024_003C_003E8__locals46.relationTableType == FLHOPCOHBJN.OperateActivity && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(CS_0024_003C_003E8__locals46.data.IMBDBDFDNLH))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
			}
			else
			{
				FIPBALAHCPI((int)CS_0024_003C_003E8__locals46.welfareType);
				CS_0024_003C_003E8__locals46._003C_003E4__this.FOHFMENLIFC(NMBFAHLNFFF: false);
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(CS_0024_003C_003E8__locals46.jumpID);
			}
		};
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		FOHFMENLIFC(NMBFAHLNFFF: true);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		FOHFMENLIFC(NMBFAHLNFFF: false);
	}

	private void MAIFJPCNBGP()
	{
		for (PFCCAJMCPMD pFCCAJMCPMD = PFCCAJMCPMD.AphelionTheme; pFCCAJMCPMD < PFCCAJMCPMD.End; pFCCAJMCPMD++)
		{
			MJMOPEABMOJ(pFCCAJMCPMD);
		}
	}

	private static void FIPBALAHCPI(int EMKDGOKGNDN)
	{
		int num = EMKDGOKGNDN / 100;
		int num2 = EMKDGOKGNDN % 100;
		string key = $"Welfare_{num}_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}";
		if (!PlayerPrefs.HasKey(key))
		{
			PlayerPrefs.SetInt(key, 1 << num2);
			return;
		}
		int num3 = PlayerPrefs.GetInt(key);
		PlayerPrefs.SetInt(key, num3 | (1 << num2));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CODCJAHHAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_1");
		GKNELALDNGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_2");
		DIGOAJOPIIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_5");
		EMFBCGFBGCD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_4");
		IPKKMCNEFKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeOpen");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		OFOFBIBAKNE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum_1");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		HJDPFNFAPHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_3");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		KPJIBIJFAEP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignIn1");
		LONAPAGEDEP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignIn2");
		DDFCKMALEEC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignIn3");
		FGGHGIMHKCE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Activity");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		PPJLLJAAKJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_2");
		GAFIOMFDJGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_5");
		MKOKLKBGLMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_4");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		LAJMPDNBNJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_3");
		LMENDEHAAFE = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpContetnList");
		DBLPGCHHCGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Area");
		FCOAKGDNDOA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpSkin");
		HGCHLMEHGJC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpHint");
	}

	private static bool EAHGJMNNBHP(int EMKDGOKGNDN)
	{
		int num = EMKDGOKGNDN / 100;
		int num2 = EMKDGOKGNDN % 100;
		string key = $"Welfare_lock_{num}_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}";
		if (!PlayerPrefs.HasKey(key))
		{
			return false;
		}
		return (PlayerPrefs.GetInt(key) & (1 << num2)) != 0;
	}

	private void EMEEDEPALCK()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10204L);
		if (Singleton<MMDKDKCBNDC>.Instance.HADLJHNHFNC == dataById.IMBDBDFDNLH)
		{
			return;
		}
		Singleton<MMDKDKCBNDC>.Instance.GGDHHMDEAAP(dataById.IMBDBDFDNLH, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				MJMOPEABMOJ(PFCCAJMCPMD.GiftFreeSkin);
			}
		});
	}

	private static bool HGLLAODGAOP(int EMKDGOKGNDN)
	{
		int num = EMKDGOKGNDN / 100;
		int num2 = EMKDGOKGNDN % 100;
		string key = $"Welfare_{num}_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}";
		if (!PlayerPrefs.HasKey(key))
		{
			return false;
		}
		return (PlayerPrefs.GetInt(key) & (1 << num2)) != 0;
	}

	public LNDFCONBBBG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is EOICJMJAIJO eOICJMJAIJO)
		{
			ANJOHJCAHBJ = eOICJMJAIJO.JFPNLPHGMGC;
		}
	}

	public static bool HIIEBPJCGFN()
	{
		for (PFCCAJMCPMD pFCCAJMCPMD = PFCCAJMCPMD.AphelionTheme; pFCCAJMCPMD < PFCCAJMCPMD.End; pFCCAJMCPMD++)
		{
			if (AKLOJKJOFEA((int)pFCCAJMCPMD))
			{
				return true;
			}
		}
		return false;
	}

	private void FOHFMENLIFC(bool NMBFAHLNFFF)
	{
		HGCHLMEHGJC.SetBool(EKPALGJNNIE, NMBFAHLNFFF);
		HGCHLMEHGJC.SetBool(JFDGPGHLCKL, !NMBFAHLNFFF);
	}

	private void CIBHKKGJLFC()
	{
		CFEIJLACKAO = true;
		HGCHLMEHGJC.transform.parent.KJKHOEOBEPE(CFEIJLACKAO);
		LMENDEHAAFE.horizontalNormalizedPosition = 0f;
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(LNELHJPOFHG);
		IPKKMCNEFKN.text = OOIIANCJLMP((uint)dataById.ACFFDNHHDGH) + "-" + OOIIANCJLMP((uint)dataById.EIDLLAIHCCC);
		for (PFCCAJMCPMD pFCCAJMCPMD = PFCCAJMCPMD.AphelionTheme; pFCCAJMCPMD < PFCCAJMCPMD.End; pFCCAJMCPMD++)
		{
			try
			{
				EDMDMPHADHM dataById2 = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById((long)pFCCAJMCPMD);
				INMKOGAEEAG(pFCCAJMCPMD, dataById2);
			}
			catch (Exception message)
			{
				UnityEngine.Debug.LogError(message);
			}
		}
		MAIFJPCNBGP();
		EMEEDEPALCK();
	}
}
