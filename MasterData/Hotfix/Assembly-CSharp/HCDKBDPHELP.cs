using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HCDKBDPHELP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum FJIGECJHBBE
	{
		Modify,
		Preview,
		Share,
		Battle,
		Formation
	}

	public struct MNKPJEOGJJE
	{
		public uint OMPKIALFHKL;

		public uint OCIDOHDCKOC;

		public List<uint> DNDNKIGPCDN;

		public int BOFNDDFNGMD;

		public string CKMEDHEBFNJ;

		public IICHMKNFKGC LBPJFICJPJO;

		public Action<bool, uint, IICHMKNFKGC> FEFEIAODBJD;

		public Action<uint, List<uint>, List<uint>> CHFCMMOKHBF;

		public Action DNCCFPAPMGL;

		public FJIGECJHBBE BFPDEPBEOAK;
	}

	private enum KJIABMGPNBJ
	{
		Unavailable = 0,
		Available = 1,
		Repeat = -1
	}

	private class AIJDKMFAMIE
	{
		private Image CKGMOEGALKN;

		private Button GJPKIPBFFGJ;

		private RectTransform ABDALNLHEPI;

		private RectTransform BIGJBOILKPI;

		private Button OGCNHMDABMD;

		private uint FFEKBIMOLKK;

		private ulong PJMEHANKLIK;

		public AIJDKMFAMIE(Transform IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Image>("mImage_Icon", out CKGMOEGALKN);
			component.DEEGNNPPAOH<Button>("mBtn_Action", out GJPKIPBFFGJ);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Empty", out ABDALNLHEPI);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Talent", out BIGJBOILKPI);
			component.DEEGNNPPAOH<Button>("mBtn_Empty", out OGCNHMDABMD);
			MHCKECCEIAH.DCCGIKDBLPO(GJPKIPBFFGJ).onClick = LFOBCGNGCPB;
			MHCKECCEIAH.DCCGIKDBLPO(OGCNHMDABMD).onClick = LFOBCGNGCPB;
		}

		public void FEFCMDCNIAL(uint IHCHOJFOAAJ, ulong FJLPDJOIEAI)
		{
			FFEKBIMOLKK = IHCHOJFOAAJ;
			PJMEHANKLIK = FJLPDJOIEAI;
			if (IHCHOJFOAAJ == 0)
			{
				ABDALNLHEPI.gameObject.SetActive(value: true);
				BIGJBOILKPI.gameObject.SetActive(value: false);
				return;
			}
			ABDALNLHEPI.gameObject.SetActive(value: false);
			BIGJBOILKPI.gameObject.SetActive(value: true);
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FFEKBIMOLKK);
			CKGMOEGALKN.sprite = APCFNMEIDEM.IDCLFCHCJHK(dataById.BOBFHGFNCKJ, dataById.HJANMMINPGN);
		}

		private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
		{
			if (FFEKBIMOLKK == 0)
			{
				PDOCNHDPILG.LMNJKPJOPIG(580043);
			}
			else
			{
				NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FFEKBIMOLKK), -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, PJMEHANKLIK);
			}
		}
	}

	private class NKEAPFFBPPK
	{
		[CompilerGenerated]
		private sealed class HHIODAOJNAK : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public NKEAPFFBPPK _003C_003E4__this;

			unsafe object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: stloc 1 (out-of-bounds)*/;
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			unsafe object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: stloc 1 (out-of-bounds)*/;
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public HHIODAOJNAK(int _003C_003E1__state)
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
				NKEAPFFBPPK nKEAPFFBPPK = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E2__current = new WaitForEndOfFrame();
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					nKEAPFFBPPK.HJNBDDDKODI();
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

		private Text GKDAMMHNMJI;

		private Button OJAAPIFPFOH;

		private Button BMJIEFINFDM;

		private RectTransform IIFDFADJCEF;

		private Button MBGMHOLKPKH;

		private ScrollListChild NCKNDCEIFHN;

		private UIBlockHepler AFIFKHLFEDM;

		private RectTransform JKOHDPMFACP;

		private ContentSizeFitter CAPECHKNGAL;

		private RectTransform KAOAOPJFJPK;

		private EJLEAEDAMNJ NJCPAAGCFIA;

		private EJLEAEDAMNJ.COMLNNHHBFH[] JGAIJEIFEPJ;

		private Action<int> LCFOKDFLPPJ;

		private int GBFDGLCHEBG;

		public bool CHJPLAMJNLK(int IMBDBDFDNLH)
		{
			for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
			{
				if (JGAIJEIFEPJ[i].DNKINNAGKKE == IMBDBDFDNLH)
				{
					MLOGMAKDOEA(i);
					return true;
				}
			}
			MLOGMAKDOEA(0);
			return false;
		}

		public void OOBMAFNFHCM()
		{
			GKDAMMHNMJI.text = NJCPAAGCFIA.PLAJKKHEAJN()?.MOLMKCBPIAH;
		}

		public void NACJGPJCCJF(Action<int> JJKNCOLEFOO)
		{
			LCFOKDFLPPJ = JJKNCOLEFOO;
		}

		public void HJNBDDDKODI()
		{
			Vector2 anchoredPosition = BMJIEFINFDM.transform.localPosition;
			anchoredPosition += Vector2.down * (IIFDFADJCEF.rect.height / 2f + KAOAOPJFJPK.rect.height / 2f);
			KAOAOPJFJPK.anchoredPosition = anchoredPosition;
		}

		public void NLIODEOLIOF(List<int> MHJJIJFELHB, List<string> KBDNCBAAOBL)
		{
			if (MHJJIJFELHB.Count != KBDNCBAAOBL.Count)
			{
				LoggerHelper.Error("values与names长度不对等！");
				return;
			}
			EJLEAEDAMNJ.COMLNNHHBFH[] array = new EJLEAEDAMNJ.COMLNNHHBFH[MHJJIJFELHB.Count];
			for (int i = 0; i < MHJJIJFELHB.Count; i++)
			{
				array[i] = new EJLEAEDAMNJ.COMLNNHHBFH();
				array[i].DNKINNAGKKE = MHJJIJFELHB.get_Item(i);
				array[i].MOLMKCBPIAH = KBDNCBAAOBL.get_Item(i);
			}
			NJCPAAGCFIA.NLIODEOLIOF(array);
		}

		public void GHFBIPNAGJM(bool NGADOECMJMP)
		{
			BMJIEFINFDM.interactable = NGADOECMJMP;
			if (JKOHDPMFACP != null)
			{
				JKOHDPMFACP.gameObject.SetActive(NGADOECMJMP);
			}
		}

		public int HBHEGLCLGOB(int IMBDBDFDNLH)
		{
			if (JGAIJEIFEPJ == null)
			{
				return -1;
			}
			for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
			{
				if (JGAIJEIFEPJ[i].DNKINNAGKKE == IMBDBDFDNLH)
				{
					return i;
				}
			}
			return -1;
		}

		private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
		{
			NCKNDCEIFHN.gameObject.SetActive(value: true);
			NJCPAAGCFIA.DLJBHKHHFLG(IDJOLHPECMD: true);
			GameRoot.Instance.StartCoroutine(KFDFEMMBNAO());
		}

		public void NLIODEOLIOF(List<EJLEAEDAMNJ.COMLNNHHBFH> DMLAAAJAFLL)
		{
			JGAIJEIFEPJ = DMLAAAJAFLL.ToArray();
			NJCPAAGCFIA.NLIODEOLIOF(DMLAAAJAFLL);
		}

		public int MINCOOPPMND()
		{
			return GBFDGLCHEBG;
		}

		public void CMDMJLALOIG(int IMBDBDFDNLH)
		{
			for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
			{
				if (JGAIJEIFEPJ[i].DNKINNAGKKE == IMBDBDFDNLH)
				{
					MLOGMAKDOEA(i);
					break;
				}
			}
		}

		private void OnSelect(int JFDBEBMJNEE, EJLEAEDAMNJ.COMLNNHHBFH DMLAAAJAFLL)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
			OOBMAFNFHCM();
			NCKNDCEIFHN.gameObject.SetActive(value: false);
			NJCPAAGCFIA.DLJBHKHHFLG(IDJOLHPECMD: false);
			LCFOKDFLPPJ?.Invoke(DMLAAAJAFLL.DNKINNAGKKE);
		}

		public void GCOIBHGFMOC()
		{
			NJCPAAGCFIA?.GCOIBHGFMOC();
			NCKNDCEIFHN.GCOIBHGFMOC();
		}

		public void NLIODEOLIOF(EJLEAEDAMNJ.COMLNNHHBFH[] DMLAAAJAFLL)
		{
			JGAIJEIFEPJ = DMLAAAJAFLL;
			NJCPAAGCFIA.NLIODEOLIOF(DMLAAAJAFLL);
		}

		[IteratorStateMachine(typeof(HHIODAOJNAK))]
		private IEnumerator KFDFEMMBNAO()
		{
			//yield-return decompiler failed: Could not find currentField
			return new HHIODAOJNAK(0)
			{
				_003C_003E4__this = this
			};
		}

		public void MLOGMAKDOEA(int JFDBEBMJNEE)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
			NJCPAAGCFIA.MLOGMAKDOEA(GBFDGLCHEBG);
			OOBMAFNFHCM();
		}

		public int CECDBGDAFON()
		{
			if (JGAIJEIFEPJ == null)
			{
				return 0;
			}
			if (GBFDGLCHEBG < 0 || GBFDGLCHEBG >= JGAIJEIFEPJ.Length)
			{
				return 0;
			}
			return JGAIJEIFEPJ[GBFDGLCHEBG].DNKINNAGKKE;
		}

		public bool CDFMHJFPICE(int IMBDBDFDNLH)
		{
			if (JGAIJEIFEPJ == null)
			{
				return false;
			}
			for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
			{
				if (JGAIJEIFEPJ[i].DNKINNAGKKE == IMBDBDFDNLH)
				{
					return true;
				}
			}
			return false;
		}

		public NKEAPFFBPPK(Transform IIHMKDNGOAA, Action<int> JJKNCOLEFOO = null, bool GMLPHOLCFJN = false)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Text>("mText_SuitName", out GKDAMMHNMJI);
			component.DEEGNNPPAOH<Button>("mBtn_TypeScreen", out OJAAPIFPFOH);
			component.DEEGNNPPAOH<Button>("mBtn_Dropdown", out BMJIEFINFDM);
			component.DEEGNNPPAOH<Button>("mBtn_Screen", out MBGMHOLKPKH);
			component.DEEGNNPPAOH<ScrollListChild>("mScrollChildList_Screen", out NCKNDCEIFHN);
			component.DEEGNNPPAOH<UIBlockHepler>("mBlockHelper_Screen", out AFIFKHLFEDM);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Arrow", out JKOHDPMFACP, GFNKLLBLKLK: false);
			IIFDFADJCEF = BMJIEFINFDM.GetComponent<RectTransform>();
			KAOAOPJFJPK = NCKNDCEIFHN.GetComponent<RectTransform>();
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
			CAPECHKNGAL = NCKNDCEIFHN.GetComponent<ContentSizeFitter>();
			AFIFKHLFEDM.MGPCJJANMAI(NCKNDCEIFHN.GetComponent<RectTransform>(), mCCHHLJGDBF.MJNHLHOIFMD);
			OJAAPIFPFOH?.gameObject.SetActive(value: false);
			MBGMHOLKPKH?.gameObject.SetActive(value: false);
			MHCKECCEIAH.DCCGIKDBLPO(BMJIEFINFDM).onClick = LFOBCGNGCPB;
			NJCPAAGCFIA = new EJLEAEDAMNJ(NCKNDCEIFHN.JBJILGPFMHJ());
			NJCPAAGCFIA.MFJCKELOPNA = GMLPHOLCFJN;
			NJCPAAGCFIA.BDKNOKGCHKB = OnSelect;
			LCFOKDFLPPJ = JJKNCOLEFOO;
		}
	}

	private class CPCAINOKCFF
	{
		private class FLAIEMAAMBK : EJLEAEDAMNJ.JHGCJJAJLGO
		{
			private RectTransform FOLDOKCOMHP;

			private Animator EOBHELMIIEL;

			private COODACEKJIM HOGCLDFFLPD;

			private EOICOPLMKAL BHADJBBLBDL;

			public override void PKBKGFGNFBL(EJLEAEDAMNJ.COMLNNHHBFH DMLAAAJAFLL)
			{
				base.PKBKGFGNFBL(DMLAAAJAFLL);
				uint dNKINNAGKKE = (uint)DMLAAAJAFLL.DNKINNAGKKE;
				HOGCLDFFLPD.NMDMDCJBLIN(dNKINNAGKKE);
				GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(dNKINNAGKKE);
				if (dataById == null)
				{
					HGKDCKCBALA.text = "";
				}
				else
				{
					HGKDCKCBALA.text = dataById.OJPNNKDDJNG.EFBNCCHMFCE;
				}
			}

			public void NHICBKADMAO(EOICOPLMKAL HFFBNOLPGEK)
			{
				BHADJBBLBDL = HFFBNOLPGEK;
			}

			public override void OCJHPGDFPFE(bool JGOFOKFGDKI)
			{
				EOBHELMIIEL.SetBool("Bool", JGOFOKFGDKI);
			}

			public FLAIEMAAMBK(Transform IIHMKDNGOAA)
				: base(IIHMKDNGOAA)
			{
				LuaBindingNew component = JKGCGJEILDL.GetComponent<LuaBindingNew>();
				component.DEEGNNPPAOH<RectTransform>("mTrans_Skill", out FOLDOKCOMHP);
				component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
				HOGCLDFFLPD = new COODACEKJIM(FOLDOKCOMHP);
				HOGCLDFFLPD.JMBIMIDECAE(FPIHDDGBKCB);
			}

			private void FPIHDDGBKCB(OEDHFKOHAFO.GKEFFGMGNHM LKALAAJENMF)
			{
				if (BHADJBBLBDL != null)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkillInfoDialog, new CFAIHGELHLH.JKHJANAKHBA
					{
						DDNBHKNHDBN = LKALAAJENMF.MDOEPDEILIN,
						GOIGHHDIENL = BHADJBBLBDL,
						IGOKDMINHEG = false,
						PBAOLKMKCCB = true,
						IBBFCAAOENK = false,
						AKHADBCJLLF = 1u
					});
				}
			}
		}

		public Action<int, EJLEAEDAMNJ.COMLNNHHBFH> BDKNOKGCHKB;

		private ScrollRect CAIECOMPLCA;

		private ScrollListChild NHPICBKHIAB;

		private List<EJLEAEDAMNJ.COMLNNHHBFH> JGAIJEIFEPJ;

		private List<FLAIEMAAMBK> NJCPAAGCFIA = new List<FLAIEMAAMBK>();

		private int FJJIFKAHPJI = -1;

		private OCDJEIINMPC IAOGLLPHLGP;

		public void GCOIBHGFMOC()
		{
			NHPICBKHIAB.GCOIBHGFMOC();
		}

		public void NLIODEOLIOF(List<EJLEAEDAMNJ.COMLNNHHBFH> LNGNHBBKAFI, EOICOPLMKAL HFFBNOLPGEK)
		{
			JGAIJEIFEPJ = LNGNHBBKAFI;
			NHPICBKHIAB.PNIJEOPHBEE();
			NJCPAAGCFIA.Clear();
			for (int i = 0; i < JGAIJEIFEPJ.Count; i++)
			{
				FLAIEMAAMBK fLAIEMAAMBK = new FLAIEMAAMBK(NHPICBKHIAB.JBJILGPFMHJ());
				fLAIEMAAMBK.NHICBKADMAO(HFFBNOLPGEK);
				fLAIEMAAMBK.MPJLIKCKPBC(OnSelect);
				fLAIEMAAMBK.PFCMEJCNCJO(i);
				fLAIEMAAMBK.PKBKGFGNFBL(JGAIJEIFEPJ.get_Item(i));
				fLAIEMAAMBK.BDNPFLNEABM(i < JGAIJEIFEPJ.Count - 1);
				NJCPAAGCFIA.Add(fLAIEMAAMBK);
			}
		}

		private void OnSelect(int JFDBEBMJNEE, EJLEAEDAMNJ.JHGCJJAJLGO OIAPNLFMIFI)
		{
			FJJIFKAHPJI = JFDBEBMJNEE;
			FMLOJIJGJJI();
			IAOGLLPHLGP?.KMHFFMGDLDG(JGAIJEIFEPJ.get_Item(JFDBEBMJNEE).DNKINNAGKKE);
			BDKNOKGCHKB?.Invoke(JFDBEBMJNEE, OIAPNLFMIFI.MDOEPDEILIN);
		}

		public void CNNBAPFIFGD(OCDJEIINMPC OIAPNLFMIFI)
		{
			IAOGLLPHLGP = OIAPNLFMIFI;
		}

		public CPCAINOKCFF(Transform IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<ScrollListChild>("mScrollChildList", out NHPICBKHIAB);
			component.DEEGNNPPAOH<ScrollRect>("mScrollRect", out CAIECOMPLCA);
		}

		private void FMLOJIJGJJI()
		{
			for (int i = 0; i < NJCPAAGCFIA.Count; i++)
			{
				NJCPAAGCFIA.get_Item(i).OCJHPGDFPFE(i == FJJIFKAHPJI);
			}
		}

		public void CMDMJLALOIG(int IMBDBDFDNLH)
		{
			if (JGAIJEIFEPJ == null)
			{
				return;
			}
			for (int i = 0; i < JGAIJEIFEPJ.Count; i++)
			{
				if (JGAIJEIFEPJ.get_Item(i).DNKINNAGKKE == IMBDBDFDNLH)
				{
					MLOGMAKDOEA(i);
					break;
				}
			}
		}

		public void MLOGMAKDOEA(int JFDBEBMJNEE)
		{
			FJJIFKAHPJI = JFDBEBMJNEE;
			FMLOJIJGJJI();
		}
	}

	private class OCDJEIINMPC
	{
		private class LCKCBDBBMHA
		{
			private Text DCLHIBHKHKB;

			private Button OGBMKENCCHN;

			private RectTransform OOOBJGHAEEI;

			private RectTransform JKOHDPMFACP;

			private Action<RectTransform> BGAHBCHOCJD;

			public void GHFBIPNAGJM(bool NGADOECMJMP)
			{
				OGBMKENCCHN.interactable = NGADOECMJMP;
				JKOHDPMFACP.gameObject.SetActive(NGADOECMJMP);
			}

			private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
			{
				BGAHBCHOCJD?.Invoke(OOOBJGHAEEI);
			}

			public LCKCBDBBMHA(Transform IIHMKDNGOAA, Action<RectTransform> MGECHKNIMJO)
			{
				LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
				component.DEEGNNPPAOH<Text>("mText_Name", out DCLHIBHKHKB);
				component.DEEGNNPPAOH<Button>("mBtn_DropDown", out OGBMKENCCHN);
				component.DEEGNNPPAOH<RectTransform>("mTrans_DropList", out OOOBJGHAEEI);
				component.DEEGNNPPAOH<RectTransform>("mTrans_Arrow", out JKOHDPMFACP);
				MHCKECCEIAH.DCCGIKDBLPO(OGBMKENCCHN).onClick = LFOBCGNGCPB;
				BGAHBCHOCJD = MGECHKNIMJO;
			}

			public void FEFCMDCNIAL(string LOFOELMBDBM)
			{
				DCLHIBHKHKB.text = LOFOELMBDBM;
			}
		}

		private const string GGKJCGLJEKO = "Switch";

		[CompilerGenerated]
		private Transform EIJPCJIILFC__BackingField;

		private RectTransform HFDIDHOHCOL;

		[CompilerGenerated]
		private bool DHMLCCMGFAE__BackingField;

		private Animator EOBHELMIIEL;

		private RectTransform HFGHFMJGDEH;

		private Text LNHCHHAPOEN;

		private Button ODBAMPINEPF;

		private Image BFGGBMOKKFA;

		private Text MNIFMBHOEEF;

		private RectTransform EHLOMNOGIGK;

		private RectTransform OAKICPJCLAA;

		private RectTransform PEFNAEJNJNH;

		private RectTransform FHJHBIBLONM;

		private Button GNDFPJKMCKC;

		private Button CCAGPAMPGLD;

		private Button HILCJOFGADC;

		private Button MGFBBOHDJHF;

		private Button BBFLFFAIFLJ;

		private DraggableItem BAHEEPPBDPD;

		private LCKCBDBBMHA KFMKGGBNAFL;

		private LCKCBDBBMHA DPHKIJKNJMH;

		private LCKCBDBBMHA NAIOFBIHNHJ;

		private LCKCBDBBMHA PPJHGJOPHIL;

		private int FAONGBFMNJP = -1;

		private int DEBDIPCKEED = 1;

		private int JBLHBAIMEIP = -1;

		private int DEJLKNNIBGF = -1;

		private int EOPOMGDAPBK = -1;

		private DHNPOBCKALI LBHCDFMGJMD;

		private HCDKBDPHELP PGNNJJGJLAH;

		private int GBFDGLCHEBG;

		private MLMMPABNOGP CPFMCLAGOKB;

		private MLMMPABNOGP PFDBJALBNDP;

		private RectTransform FFBDPBFDJHG;

		public Transform MEEDMDMIPFM
		{
			[CompilerGenerated]
			get
			{
				return EIJPCJIILFC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EIJPCJIILFC__BackingField = value;
			}
		}

		public bool MKBACBHADCP
		{
			get
			{
				if (CPFMCLAGOKB == null)
				{
					return false;
				}
				return !PFDBJALBNDP.Equals(CPFMCLAGOKB);
			}
		}

		public bool MPKMCGKHGPD
		{
			[CompilerGenerated]
			get
			{
				return DHMLCCMGFAE__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				DHMLCCMGFAE__BackingField = value;
			}
		}

		public MLMMPABNOGP CPBCCELOMJJ => PFDBJALBNDP;

		public void IKFEKJOELCN(Vector2 OPADFCOKLIM)
		{
			HFDIDHOHCOL.anchoredPosition = OPADFCOKLIM;
		}

		public void BNKJMKFDEGF(HCDKBDPHELP BKAAJALFCPE)
		{
			PGNNJJGJLAH = BKAAJALFCPE;
		}

		public void DJKJIMBEKJJ(int IMBDBDFDNLH)
		{
			PFDBJALBNDP.DAMFPKKIEJC((uint)IMBDBDFDNLH);
			HEFNMPNECFI(IMBDBDFDNLH);
			HILCJOFGADC.gameObject.SetActive(MKBACBHADCP && MGBILBPFPJF.BOEJKPDMCBH(CPFMCLAGOKB) != 0);
			JEADHBDKPBI();
		}

		public void JIKAEEHNGBL(int FJNMJHHEEME)
		{
			EOPOMGDAPBK = FJNMJHHEEME;
			if (MGBILBPFPJF.PMHDKDJEANK.TryGetValue(FJNMJHHEEME, out var value))
			{
				PPJHGJOPHIL.FEFCMDCNIAL(value);
			}
			else
			{
				PPJHGJOPHIL.FEFCMDCNIAL("");
			}
		}

		public int DPKBJLAFNKN()
		{
			return FAONGBFMNJP;
		}

		private void AEGDGCEBOAF(RectTransform OFMMBJAKPIN)
		{
			PGNNJJGJLAH?.DOACLDNAAAH(FAONGBFMNJP, this, OFMMBJAKPIN);
		}

		private void NFKAAMFDNHM(RectTransform OFMMBJAKPIN)
		{
			PGNNJJGJLAH?.JFKBMGHGPEP(EOPOMGDAPBK, this, OFMMBJAKPIN);
		}

		public void LLOOJPOBLDL(int FJNMJHHEEME)
		{
			PFDBJALBNDP.AEICKLGAAHM((uint)FJNMJHHEEME);
			JIKAEEHNGBL(FJNMJHHEEME);
		}

		public void AMMAPGNPHCK(bool HOIFFIIGKMB)
		{
			if (HOIFFIIGKMB)
			{
				EOBHELMIIEL.SetInteger("Switch", 3);
			}
			else
			{
				JEADHBDKPBI();
			}
		}

		public void GJKPLLHAHEJ(bool IDJOLHPECMD)
		{
			FHJHBIBLONM.gameObject.SetActive(IDJOLHPECMD);
		}

		private void DGOJCKOCGEM(RectTransform OFMMBJAKPIN)
		{
			PGNNJJGJLAH?.ELHGNHLNDCG(JBLHBAIMEIP, DEBDIPCKEED, this, OFMMBJAKPIN);
		}

		public void ABCKOOKCIBN()
		{
			MEEDMDMIPFM.gameObject.SetActive(value: false);
			MPKMCGKHGPD = true;
		}

		public void MKFILCAHEFO(int CMIJCFHPPEM)
		{
			PFDBJALBNDP.KJGEAFMDCND((uint)CMIJCFHPPEM);
			FAONGBFMNJP = CMIJCFHPPEM;
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
			if (dataById != null)
			{
				string lOFOELMBDBM = ((dataById.JJDBINEHHEK != 0) ? $"{dataById.LOFOELMBDBM.EFBNCCHMFCE} Lv.{dataById.JJDBINEHHEK}" : (dataById.LOFOELMBDBM.EFBNCCHMFCE ?? ""));
				KFMKGGBNAFL.FEFCMDCNIAL(lOFOELMBDBM);
				BFGGBMOKKFA.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.HJANMMINPGN);
				DEBDIPCKEED = MGBILBPFPJF.IEIHDHPJCHB(dataById);
			}
		}

		public void KMHFFMGDLDG(int CMIJCFHPPEM)
		{
			PFDBJALBNDP.KJGEAFMDCND((uint)CMIJCFHPPEM);
			MKFILCAHEFO(CMIJCFHPPEM);
			if (LBHCDFMGJMD != null && LBHCDFMGJMD.OHPDLAHCJOC == DEBDIPCKEED)
			{
				HILCJOFGADC.gameObject.SetActive(MKBACBHADCP && MGBILBPFPJF.BOEJKPDMCBH(CPFMCLAGOKB) != 0);
				return;
			}
			MODEMEJNOJF();
			HILCJOFGADC.gameObject.SetActive(MKBACBHADCP && MGBILBPFPJF.BOEJKPDMCBH(CPFMCLAGOKB) != 0);
		}

		private void FJIBCINGEMN(GameObject PJIBLJBPEAO)
		{
			PGNNJJGJLAH?.PJAOMOFEDDP(GBFDGLCHEBG);
		}

		public void JEADHBDKPBI()
		{
			if (CPFMCLAGOKB == null)
			{
				EOBHELMIIEL.SetInteger("Switch", 0);
				return;
			}
			bool flag = (PGNNJJGJLAH?.GGAMNGIOAFH(GBFDGLCHEBG, MGBILBPFPJF.BOEJKPDMCBH(PFDBJALBNDP)) ?? KJIABMGPNBJ.Unavailable) == KJIABMGPNBJ.Available;
			bool flag2 = false;
			if (flag && LBHCDFMGJMD != null)
			{
				flag2 = LBHCDFMGJMD.OHPDLAHCJOC == DEBDIPCKEED;
			}
			PFDBJALBNDP.HKLJHEHMBNB(flag & flag2);
			if (flag & flag2)
			{
				EOBHELMIIEL.SetInteger("Switch", 0);
			}
			else
			{
				EOBHELMIIEL.SetInteger("Switch", 1);
			}
		}

		public void PFCMEJCNCJO(int JFDBEBMJNEE)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
			LNHCHHAPOEN.text = (JFDBEBMJNEE + 1).ToString();
		}

		private void MODEMEJNOJF()
		{
			int pAPJDGEPNMB = PGNNJJGJLAH?.LPHOPLDGEAP(1, DEBDIPCKEED, 0) ?? 1;
			CEJLOKCKGEN(pAPJDGEPNMB);
			int num = PGNNJJGJLAH?.LPHOPLDGEAP(2, DEBDIPCKEED, JBLHBAIMEIP) ?? 0;
			HEFNMPNECFI(num);
			JIKAEEHNGBL(0);
			PFDBJALBNDP.DAMFPKKIEJC((uint)num);
		}

		public void CEJLOKCKGEN(int PAPJDGEPNMB)
		{
			JBLHBAIMEIP = PAPJDGEPNMB;
			JJADICCIFIC dataById = LKPKEOCIFAI.HJKADOIKNMP.GetDataById(PAPJDGEPNMB);
			if (dataById != null)
			{
				DPHKIJKNJMH.FEFCMDCNIAL(dataById.CKDEHPPKOEB.EFBNCCHMFCE);
			}
		}

		public void BDECDKOIEJO(int PAPJDGEPNMB)
		{
			CEJLOKCKGEN(PAPJDGEPNMB);
			HILCJOFGADC.gameObject.SetActive(MKBACBHADCP && MGBILBPFPJF.BOEJKPDMCBH(CPFMCLAGOKB) != 0);
		}

		private void JINGAMMNEPB(GameObject PJIBLJBPEAO)
		{
			PGNNJJGJLAH?.FMDGNLGGOOD();
		}

		public void GHFBIPNAGJM(bool NGADOECMJMP, bool GPKEEOMKLJO = true)
		{
			KFMKGGBNAFL.GHFBIPNAGJM(NGADOECMJMP);
			DPHKIJKNJMH.GHFBIPNAGJM(NGADOECMJMP);
			NAIOFBIHNHJ.GHFBIPNAGJM(NGADOECMJMP);
			PPJHGJOPHIL.GHFBIPNAGJM(NGADOECMJMP);
			CCAGPAMPGLD.interactable = NGADOECMJMP;
			BAHEEPPBDPD.enabled = GPKEEOMKLJO;
		}

		private void MDDBHGPINOH(GameObject PJIBLJBPEAO)
		{
			switch (PGNNJJGJLAH?.GGAMNGIOAFH(GBFDGLCHEBG, MGBILBPFPJF.BOEJKPDMCBH(PFDBJALBNDP)) ?? KJIABMGPNBJ.Unavailable)
			{
			case KJIABMGPNBJ.Unavailable:
				PDOCNHDPILG.LMNJKPJOPIG(580046);
				break;
			case KJIABMGPNBJ.Repeat:
				PDOCNHDPILG.LMNJKPJOPIG(580047);
				break;
			}
		}

		public void EMIPHNEDBMN()
		{
			if (CPFMCLAGOKB != null)
			{
				CPFMCLAGOKB = PFDBJALBNDP.Clone();
			}
		}

		public void HEFNMPNECFI(int IMBDBDFDNLH)
		{
			DEJLKNNIBGF = IMBDBDFDNLH;
			LBHCDFMGJMD = LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(IMBDBDFDNLH);
			if (LBHCDFMGJMD != null)
			{
				NAIOFBIHNHJ.FEFCMDCNIAL(LBHCDFMGJMD.MBCAPBIBGGG.EFBNCCHMFCE);
			}
		}

		private void EFDJGKKOAAA(GameObject PJIBLJBPEAO)
		{
			MEEDMDMIPFM.gameObject.SetActive(value: false);
			MPKMCGKHGPD = true;
			PGNNJJGJLAH?.EMHANAFKFBH(GBFDGLCHEBG);
		}

		private void BIKBOBGENCA(RectTransform OFMMBJAKPIN)
		{
			PGNNJJGJLAH?.FOPNPNLBCIN(DEJLKNNIBGF, DEBDIPCKEED, JBLHBAIMEIP, this, OFMMBJAKPIN);
		}

		public OCDJEIINMPC(Transform IIHMKDNGOAA)
		{
			MEEDMDMIPFM = IIHMKDNGOAA;
			HFDIDHOHCOL = IIHMKDNGOAA.GetComponent<RectTransform>();
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Content", out HFGHFMJGDEH);
			component.DEEGNNPPAOH<Text>("mText_Index", out LNHCHHAPOEN);
			component.DEEGNNPPAOH<Button>("mBtn_Skill", out ODBAMPINEPF);
			component.DEEGNNPPAOH<Image>("mImage_SkillIcon", out BFGGBMOKKFA);
			component.DEEGNNPPAOH<Text>("mText_SkillLevel", out MNIFMBHOEEF);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Drop_Skill", out EHLOMNOGIGK);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Drop_Type", out OAKICPJCLAA);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Drop_Priority", out PEFNAEJNJNH);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Drop_Once", out FHJHBIBLONM);
			component.DEEGNNPPAOH<Button>("mBtn_Delete", out GNDFPJKMCKC);
			component.DEEGNNPPAOH<Button>("mBtn_Drag", out CCAGPAMPGLD);
			component.DEEGNNPPAOH<Button>("mBtn_Reset", out HILCJOFGADC);
			component.DEEGNNPPAOH<Button>("mBtn_Sign", out MGFBBOHDJHF);
			component.DEEGNNPPAOH<Button>("mBtn_Add", out BBFLFFAIFLJ);
			BAHEEPPBDPD = MEEDMDMIPFM.GetComponent<DraggableItem>();
			MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = JINGAMMNEPB;
			MHCKECCEIAH.DCCGIKDBLPO(ODBAMPINEPF).onClick = FJIBCINGEMN;
			MHCKECCEIAH.DCCGIKDBLPO(GNDFPJKMCKC).onClick = EFDJGKKOAAA;
			MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = NABFBPHDIDG;
			MHCKECCEIAH.DCCGIKDBLPO(MGFBBOHDJHF).onClick = MDDBHGPINOH;
			KFMKGGBNAFL = new LCKCBDBBMHA(EHLOMNOGIGK, AEGDGCEBOAF);
			DPHKIJKNJMH = new LCKCBDBBMHA(OAKICPJCLAA, DGOJCKOCGEM);
			NAIOFBIHNHJ = new LCKCBDBBMHA(PEFNAEJNJNH, BIKBOBGENCA);
			PPJHGJOPHIL = new LCKCBDBBMHA(FHJHBIBLONM, NFKAAMFDNHM);
			FFBDPBFDJHG = HILCJOFGADC.GetComponent<RectTransform>();
		}

		public void BACAOAGGCMG(float KLCPEBDGJAM)
		{
			HFDIDHOHCOL.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, KLCPEBDGJAM);
		}

		public void FEFCMDCNIAL(MLMMPABNOGP DMLAAAJAFLL)
		{
			HILCJOFGADC.gameObject.SetActive(value: false);
			BAHEEPPBDPD.IsDraggable = DMLAAAJAFLL != null;
			CPFMCLAGOKB = DMLAAAJAFLL;
			if (CPFMCLAGOKB == null)
			{
				BBFLFFAIFLJ.gameObject.SetActive(value: true);
				HFGHFMJGDEH.gameObject.SetActive(value: false);
				EOBHELMIIEL.SetInteger("Switch", 0);
				return;
			}
			BBFLFFAIFLJ.gameObject.SetActive(value: false);
			HFGHFMJGDEH.gameObject.SetActive(value: true);
			PFDBJALBNDP = CPFMCLAGOKB.Clone();
			if (MGBILBPFPJF.BOEJKPDMCBH(PFDBJALBNDP) != 0)
			{
				MKFILCAHEFO((int)MGBILBPFPJF.BOEJKPDMCBH(PFDBJALBNDP));
			}
			else
			{
				int cMIJCFHPPEM = PGNNJJGJLAH?.LPHOPLDGEAP(0, 0, 0) ?? 0;
				MKFILCAHEFO(cMIJCFHPPEM);
			}
			uint num = PFDBJALBNDP.GBLJBBBJGDH();
			if (num != 0)
			{
				DHNPOBCKALI dataById = LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(num);
				if (dataById == null)
				{
					LoggerHelper.Error($"服务器下发id = {PFDBJALBNDP.HHDMKNODOHB}  31bit(skill_ai_id)+1bit(是否有效) 值为 {num} ");
					return;
				}
				if (dataById.AJPHGLNLHEO == 1)
				{
					uint num2 = MGBILBPFPJF.OABLIEKNCKH(dataById.HHGHHPFJCGJ);
					dataById = LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(num2);
				}
				CEJLOKCKGEN((int)dataById.EPMDHMPOLAN);
				HEFNMPNECFI((int)dataById.IHCHOJFOAAJ);
				JIKAEEHNGBL((int)DMLAAAJAFLL.DJBOAIKMGDC());
				JEADHBDKPBI();
			}
			else
			{
				MODEMEJNOJF();
				JEADHBDKPBI();
			}
		}

		private void NABFBPHDIDG(GameObject PJIBLJBPEAO)
		{
			FEFCMDCNIAL(CPFMCLAGOKB);
			PGNNJJGJLAH.FKHCAEOLGDE();
		}

		public void BEKKEKOJMNE(bool IJGFEIPLPLK)
		{
			if (IJGFEIPLPLK)
			{
				KFMKGGBNAFL.GHFBIPNAGJM(NGADOECMJMP: false);
				DPHKIJKNJMH.GHFBIPNAGJM(NGADOECMJMP: false);
				NAIOFBIHNHJ.GHFBIPNAGJM(NGADOECMJMP: false);
				EOBHELMIIEL.SetInteger("Switch", 2);
				BBFLFFAIFLJ.gameObject.SetActive(value: false);
				HILCJOFGADC.gameObject.SetActive(value: false);
				return;
			}
			KFMKGGBNAFL.GHFBIPNAGJM(NGADOECMJMP: true);
			DPHKIJKNJMH.GHFBIPNAGJM(NGADOECMJMP: true);
			NAIOFBIHNHJ.GHFBIPNAGJM(NGADOECMJMP: true);
			MPKMCGKHGPD = false;
			MEEDMDMIPFM.gameObject.SetActive(value: true);
			if (CPFMCLAGOKB == null)
			{
				BBFLFFAIFLJ.gameObject.SetActive(value: true);
			}
			else
			{
				HILCJOFGADC.gameObject.SetActive(MKBACBHADCP && MGBILBPFPJF.BOEJKPDMCBH(CPFMCLAGOKB) != 0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class CJEGNFEBEMN
	{
		public HCDKBDPHELP _003C_003E4__this;

		public OCDJEIINMPC item;

		public int chooseType;

		public CJEGNFEBEMN()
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

		internal void JKMPJABECFN(int index, EJLEAEDAMNJ.COMLNNHHBFH data)
		{
			_003C_003E4__this.OLKEAEBLMEL.enabled = true;
			_003C_003E4__this.OOOBJGHAEEI.gameObject.SetActive(value: false);
			item.BDECDKOIEJO(data.DNKINNAGKKE);
			if (_003C_003E4__this.HNHHLIJEJPJ.TryGetValue((uint)chooseType, out var value) && value.TryGetValue((uint)data.DNKINNAGKKE, out var value2))
			{
				item.DJKJIMBEKJJ((int)value2.get_Item(0).IHCHOJFOAAJ);
			}
			_003C_003E4__this.FKHCAEOLGDE();
		}
	}

	[CompilerGenerated]
	private sealed class DPMABIDBMOM
	{
		public HCDKBDPHELP _003C_003E4__this;

		public OCDJEIINMPC item;

		public DPMABIDBMOM()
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

		internal void MPPBMAPMLEM(int index, EJLEAEDAMNJ.COMLNNHHBFH data)
		{
			_003C_003E4__this.OLKEAEBLMEL.enabled = true;
			_003C_003E4__this.OOOBJGHAEEI.gameObject.SetActive(value: false);
			item.DJKJIMBEKJJ(data.DNKINNAGKKE);
			_003C_003E4__this.FKHCAEOLGDE();
		}
	}

	[CompilerGenerated]
	private sealed class LEKFJCAIOKE
	{
		public HCDKBDPHELP _003C_003E4__this;

		public OCDJEIINMPC item;

		internal void OONKBMEPGLD(int index, EJLEAEDAMNJ.COMLNNHHBFH data)
		{
			_003C_003E4__this.OLKEAEBLMEL.enabled = true;
			_003C_003E4__this.OOOBJGHAEEI.gameObject.SetActive(value: false);
			item.LLOOJPOBLDL(data.DNKINNAGKKE);
			_003C_003E4__this.FKHCAEOLGDE();
		}

		public LEKFJCAIOKE()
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
	private sealed class IACCDIEAAIH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HCDKBDPHELP _003C_003E4__this;

		public RectTransform targetTrans;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF3*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF3*/;
			}
		}

		[DebuggerHidden]
		public IACCDIEAAIH(int _003C_003E1__state)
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
			HCDKBDPHELP hCDKBDPHELP = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				hCDKBDPHELP.FAHOIILEPHD.transform.position = hCDKBDPHELP.NAODLGLEHOO(targetTrans, hCDKBDPHELP.FAHOIILEPHD);
				hCDKBDPHELP.FAHOIILEPHD.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetTrans.rect.width);
				hCDKBDPHELP.FAHOIILEPHD.GetComponent<UIBlockHepler>().BLOGKOGNDJM();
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

	[CompilerGenerated]
	private sealed class NMLMNNBHJAF
	{
		public Dictionary<int, bool> result;

		public int formationId;

		public NMLMNNBHJAF()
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

		internal void JNIOIOIBODE(int code)
		{
			if (code != -1000001)
			{
				return;
			}
			result.set_Item(formationId, true);
			foreach (bool value in result.Values)
			{
				if (!value)
				{
					return;
				}
			}
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(580039));
		}
	}

	private RectTransform HFDIDHOHCOL;

	private List<AIJDKMFAMIE> MIFJJKLONJH = new List<AIJDKMFAMIE>();

	private NKEAPFFBPPK KOHPAGAOLGN;

	private NKEAPFFBPPK OHOICGOMPIE;

	private GFGridLayoutGroup BHBICJDKKBG;

	private RectTransform GFKLKHGCGLI;

	private List<OCDJEIINMPC> BLOJFOIGHCI = new List<OCDJEIINMPC>();

	private CPCAINOKCFF LPLFDGLCGDG;

	private EJLEAEDAMNJ MMKKDJKFMJL;

	private RectTransform FAHOIILEPHD;

	private KLBCPHEONHC NKICBDHEOKE;

	private int MGKJBAIGJHB;

	private Dictionary<uint, Dictionary<uint, List<DHNPOBCKALI>>> HNHHLIJEJPJ = new Dictionary<uint, Dictionary<uint, List<DHNPOBCKALI>>>();

	private Text FNBBJFNOHND;

	private MNKPJEOGJJE LOCOPFKAMLB;

	private uint MIPEKACMKLM;

	private HashSet<uint> FCAMLEFIAAP = new HashSet<uint>();

	private List<uint> GPLGMPLPJMG = new List<uint>(6);

	private uint AJOLKBDEEKI;

	private uint LEPNAMOCJEL;

	private List<uint> JKBGKGOIKGN = new List<uint>(6);

	private List<uint> OKNBKPDJOFG = new List<uint>(10);

	private int LALPKBAFPDG;

	private IICHMKNFKGC DOMIABMKFMJ;

	private EOICOPLMKAL EOMBDKLICDK;

	private List<PBABGDFGAPJ> AAINOFFMGAM = new List<PBABGDFGAPJ>(6);

	private bool HECAJNOJPKK = true;

	private IICHMKNFKGC IALKPOACAAB;

	private bool PKHNBFJJJFK;

	private bool ABONIFEPLHI;

	private bool HIDBFFKEPPM;

	private bool IBLBJPFJJNB;

	private List<uint> BKKIFLFGNGF = new List<uint>(6);

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Image POCPEMLBGHD;

	private Component JEFNCPAIKOK;

	private Text ABMIGLKKMNK;

	private RectTransform COJMADMIAJD;

	private Text EGCEHEHMGBM;

	private Text NIINBJMADEB;

	private ScrollListChild JNLLLNMNPDL;

	private ScrollListChild INHOIBPJGND;

	private ScrollListChild OKPGECNPJCN;

	private RectTransform ECJJMIACKLD;

	private Text CNEMNLLFAKK;

	private GFButton GNDFPJKMCKC;

	private RectTransform FDEGBJKPLBP;

	private RectTransform DDGBGKIILFB;

	private ScrollListChild ACFOOMJELMJ;

	private RectTransform EKGLKGCCDKG;

	private ScrollListChild OOOBJGHAEEI;

	private RectTransform ABDALNLHEPI;

	private Button HILCJOFGADC;

	private Button GELMJBIIPIG;

	private Button KNGFHHPBIAI;

	private Button FEMLMBNDBHM;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private Animator EOBHELMIIEL;

	private ScrollRect OLKEAEBLMEL;

	private RectTransform GCNHHMAAOCF;

	private GFButton OILFGNLNBNN;

	private ScrollListChild NEHDPHGEGEJ;

	private DraggableList KHPCCBNGJIB;

	private RectTransform IOFEPMGCNLI;

	private RectTransform MHCJHJCFFML;

	private Button MJJFIFEMOPC;

	private Button DEEJPFFHCOL;

	private Button IGFEIKOHBKA;

	private Button FPJMHHCLHBJ;

	private RectTransform ADFNIPLEEIC;

	private Button LAIGNKKEJBG;

	private RectTransform HHHBPBFPKKM;

	private RectTransform EBMABENFDGE;

	private bool DDEJHIAABPM
	{
		get
		{
			if (IBLBJPFJJNB)
			{
				for (int i = 0; i < JKBGKGOIKGN.Count; i++)
				{
					if (JKBGKGOIKGN.get_Item(i) != GPLGMPLPJMG.get_Item(i))
					{
						return true;
					}
				}
			}
			if (BLOJFOIGHCI.Count > 0)
			{
				foreach (OCDJEIINMPC item in BLOJFOIGHCI)
				{
					if (item.MKBACBHADCP)
					{
						return true;
					}
				}
			}
			return MGBILBPFPJF.INDCBEGOEJB(DOMIABMKFMJ, IALKPOACAAB);
		}
	}

	private void KBLOCMDEMPE(GameObject PJIBLJBPEAO)
	{
		IBLBJPFJJNB = !IBLBJPFJJNB;
		HHHBPBFPKKM.gameObject.SetActive(IBLBJPFJJNB);
		DICEJAOJJKN();
	}

	[CompilerGenerated]
	private void PMMKFPNPKHM(object PDHMIFOADMN)
	{
		NHEKPBLPFAF();
		EIKOPMKIJBL();
		BLNADMDHGNK();
	}

	private void EFDJGKKOAAA(GameObject PJIBLJBPEAO)
	{
		PKHNBFJJJFK = !PKHNBFJJJFK;
		foreach (OCDJEIINMPC item in BLOJFOIGHCI)
		{
			item.BEKKEKOJMNE(PKHNBFJJJFK);
		}
		FKHCAEOLGDE();
	}

	private void FOPNPNLBCIN(int JOCLPKEJGPM, int MKADKIIGJDF, int KMOEEMLKOPC, OCDJEIINMPC OIAPNLFMIFI, RectTransform OFMMBJAKPIN)
	{
		DPMABIDBMOM CS_0024_003C_003E8__locals6 = new DPMABIDBMOM();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.item = OIAPNLFMIFI;
		OLKEAEBLMEL.enabled = false;
		FAHOIILEPHD.gameObject.SetActive(value: true);
		MMKKDJKFMJL.NLIODEOLIOF(MGBILBPFPJF.IDFIJFMALNO(MKADKIIGJDF, KMOEEMLKOPC));
		MMKKDJKFMJL.DLJBHKHHFLG(IDJOLHPECMD: true);
		MMKKDJKFMJL.CMDMJLALOIG(JOCLPKEJGPM);
		MMKKDJKFMJL.BDKNOKGCHKB = (int index, EJLEAEDAMNJ.COMLNNHHBFH data) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.OLKEAEBLMEL.enabled = true;
			CS_0024_003C_003E8__locals6._003C_003E4__this.OOOBJGHAEEI.gameObject.SetActive(value: false);
			CS_0024_003C_003E8__locals6.item.DJKJIMBEKJJ(data.DNKINNAGKKE);
			CS_0024_003C_003E8__locals6._003C_003E4__this.FKHCAEOLGDE();
		};
		GameRoot.Instance.StartCoroutine(KFDFEMMBNAO(OFMMBJAKPIN));
	}

	private void HEJFFCHCJHF()
	{
		if (HIDBFFKEPPM)
		{
			ENDIOLNDNDE();
		}
		HIDBFFKEPPM = false;
		if (DOMIABMKFMJ == null)
		{
			IALKPOACAAB = MGBILBPFPJF.JGPMMKLIEBK();
		}
		else
		{
			IALKPOACAAB = DOMIABMKFMJ.Clone();
		}
		if (IBLBJPFJJNB && LOCOPFKAMLB.DNDNKIGPCDN != null)
		{
			JKBGKGOIKGN.Clear();
			foreach (uint item in LOCOPFKAMLB.DNDNKIGPCDN)
			{
				JKBGKGOIKGN.Add(item);
			}
		}
		BLNADMDHGNK();
	}

	private void NLDOADIGHNG()
	{
		OBBAHOMKLNP();
		LOCOPFKAMLB.DNCCFPAPMGL?.Invoke();
	}

	private bool KDGCAICDFDL(Vector3 OPADFCOKLIM, float KLCPEBDGJAM)
	{
		if (OPADFCOKLIM.y - KLCPEBDGJAM < (0f - HFDIDHOHCOL.rect.height) / 2f)
		{
			return true;
		}
		return false;
	}

	private void FKHCAEOLGDE()
	{
		if (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Share || LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Preview)
		{
			KOHPAGAOLGN.GHFBIPNAGJM(HECAJNOJPKK);
			OHOICGOMPIE.GHFBIPNAGJM(HECAJNOJPKK);
		}
		else
		{
			KOHPAGAOLGN.GHFBIPNAGJM(!PKHNBFJJJFK);
			OHOICGOMPIE.GHFBIPNAGJM(!PKHNBFJJJFK);
		}
		GNDFPJKMCKC.gameObject.SetActive(HECAJNOJPKK && !PKHNBFJJJFK);
		GNDFPJKMCKC.interactable = BLOJFOIGHCI.Count > 1;
		IGFEIKOHBKA.transform.parent.gameObject.SetActive(PKHNBFJJJFK && !ABONIFEPLHI);
		HLBCLDBCECP.transform.parent.gameObject.SetActive(PKHNBFJJJFK);
		EKLHLCICAGO.transform.parent.gameObject.SetActive(LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Formation || LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Battle || PKHNBFJJJFK);
		if (!PKHNBFJJJFK && (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Formation || LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Battle))
		{
			EKLHLCICAGO.interactable = DDEJHIAABPM;
		}
		else
		{
			EKLHLCICAGO.interactable = true;
		}
		GELMJBIIPIG.transform.parent.gameObject.SetActive(LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Preview && LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Battle && LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Share && !PKHNBFJJJFK && !HIDBFFKEPPM);
		HILCJOFGADC.transform.parent.gameObject.SetActive(LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Preview && LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Share && !PKHNBFJJJFK && HECAJNOJPKK);
		bool flag = MFFMBNJECKL();
		HILCJOFGADC.gameObject.SetActive(flag);
		EBMABENFDGE.gameObject.SetActive(!flag);
		KNGFHHPBIAI.transform.parent.gameObject.SetActive(LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Preview && LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Battle && LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Share && !PKHNBFJJJFK && !HIDBFFKEPPM && HECAJNOJPKK);
		MJJFIFEMOPC.transform.parent.gameObject.SetActive(LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Share && !PKHNBFJJJFK);
		FNBBJFNOHND.text = (HECAJNOJPKK ? HOMJKCMHFCE.OEFJKLGKDEC(580078) : HOMJKCMHFCE.OEFJKLGKDEC(580057));
		FEMLMBNDBHM.transform.parent.gameObject.SetActive(LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Preview && LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Formation && LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Battle && !PKHNBFJJJFK);
		FEMLMBNDBHM.interactable = LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Share || DDEJHIAABPM;
		DEEJPFFHCOL.transform.parent.gameObject.SetActive((LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Modify || LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Formation) && !PKHNBFJJJFK);
		FPJMHHCLHBJ.transform.parent.gameObject.SetActive(PKHNBFJJJFK && ABONIFEPLHI);
		ADFNIPLEEIC.gameObject.SetActive((LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Share || HIDBFFKEPPM) && !PKHNBFJJJFK);
		HHHBPBFPKKM.gameObject.SetActive(IBLBJPFJJNB);
	}

	private void NHEKPBLPFAF()
	{
		if (OHOICGOMPIE.CECDBGDAFON() == 3 && BLOJFOIGHCI.Count > 1)
		{
			bool flag = false;
			foreach (OCDJEIINMPC item in BLOJFOIGHCI)
			{
				if (item.CPBCCELOMJJ != null && item.CPBCCELOMJJ.DJBOAIKMGDC() == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				PDOCNHDPILG.LMNJKPJOPIG(580079);
				return;
			}
		}
		GJJAEEOOBLN();
		if (IBLBJPFJJNB)
		{
			for (int i = 0; i < JKBGKGOIKGN.Count; i++)
			{
				if (JKBGKGOIKGN.get_Item(i) != 0 && !FCAMLEFIAAP.Contains(JKBGKGOIKGN.get_Item(i)))
				{
					JKBGKGOIKGN.set_Item(i, 0u);
				}
			}
			List<uint> list = new List<uint>(3);
			for (int j = 0; j < 3; j++)
			{
				list.Add(JKBGKGOIKGN.get_Item(j));
			}
			List<uint> list2 = new List<uint>(3);
			uint num = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(AJOLKBDEEKI).NDIEBIFMBNP;
			for (int k = 3; k < 6; k++)
			{
				if (k < JKBGKGOIKGN.Count && list2.Count < num)
				{
					list2.Add(JKBGKGOIKGN.get_Item(k));
				}
			}
			LOCOPFKAMLB.CHFCMMOKHBF?.Invoke(AJOLKBDEEKI, list, list2);
			GPLGMPLPJMG.Clear();
			foreach (uint item2 in JKBGKGOIKGN)
			{
				GPLGMPLPJMG.Add(item2);
			}
		}
		if (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Share || HIDBFFKEPPM)
		{
			MGBILBPFPJF.IOCIJGEPBOH(AJOLKBDEEKI, MIPEKACMKLM, GPLGMPLPJMG, ref IALKPOACAAB);
		}
		else
		{
			MGBILBPFPJF.IOCIJGEPBOH(AJOLKBDEEKI, MIPEKACMKLM, JKBGKGOIKGN, ref IALKPOACAAB);
		}
		LOCOPFKAMLB.FEFEIAODBJD?.Invoke(DDEJHIAABPM, AJOLKBDEEKI, IALKPOACAAB);
		if (HIDBFFKEPPM)
		{
			IBLBJPFJJNB = false;
		}
		HIDBFFKEPPM = false;
		DOMIABMKFMJ = IALKPOACAAB.Clone();
	}

	private List<EJLEAEDAMNJ.COMLNNHHBFH> GOAGGEKDGLB()
	{
		List<EJLEAEDAMNJ.COMLNNHHBFH> list = new List<EJLEAEDAMNJ.COMLNNHHBFH>();
		foreach (uint item2 in OKNBKPDJOFG)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item2);
			string mOLMKCBPIAH = ((dataById.JJDBINEHHEK != 0) ? $"{dataById.LOFOELMBDBM.EFBNCCHMFCE} Lv.{dataById.JJDBINEHHEK}" : (dataById.LOFOELMBDBM.EFBNCCHMFCE ?? ""));
			EJLEAEDAMNJ.COMLNNHHBFH item = new EJLEAEDAMNJ.COMLNNHHBFH
			{
				DNKINNAGKKE = (int)dataById.IHCHOJFOAAJ,
				MOLMKCBPIAH = mOLMKCBPIAH,
				GPCAEFFCAME = APCFNMEIDEM.FJJMIHIFIEA(dataById.HJANMMINPGN)
			};
			list.Add(item);
		}
		return list;
	}

	private void FNDDFANFKME(string CLPIBAHMDDP)
	{
		uint nNPFFDKABPH = ((LALPKBAFPDG == 0) ? 1u : 2u);
		if (!AiPresetShareData.ALMGDCMEHJC(CLPIBAHMDDP))
		{
			PDOCNHDPILG.LMNJKPJOPIG(580065);
			OIIOOCMHDAO.LKHCEMLOPDB(1u, nNPFFDKABPH, AJOLKBDEEKI, 0uL, 2u, 1);
			return;
		}
		AiPresetShareData aiPresetShareData = AiPresetShareData.AHJJMDCPBHD(CLPIBAHMDDP);
		if (aiPresetShareData == null)
		{
			PDOCNHDPILG.LMNJKPJOPIG(580065);
			OIIOOCMHDAO.LKHCEMLOPDB(1u, nNPFFDKABPH, AJOLKBDEEKI, 0uL, 2u, 1);
			return;
		}
		if (aiPresetShareData.LDIAODDCMCN() != LOCOPFKAMLB.OMPKIALFHKL)
		{
			PDOCNHDPILG.LMNJKPJOPIG(580066);
			OIIOOCMHDAO.LKHCEMLOPDB(1u, nNPFFDKABPH, AJOLKBDEEKI, 0uL, 2u, 1);
			return;
		}
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(580073));
		OIIOOCMHDAO.LKHCEMLOPDB(1u, nNPFFDKABPH, AJOLKBDEEKI, 0uL);
		HIDBFFKEPPM = true;
		IBLBJPFJJNB = true;
		BKKIFLFGNGF = aiPresetShareData.FBNJHBCLCKI();
		JKBGKGOIKGN.Clear();
		foreach (uint item in BKKIFLFGNGF)
		{
			JKBGKGOIKGN.Add(item);
		}
		EIKOPMKIJBL();
		IICHMKNFKGC aMPLOFEDBAB = aiPresetShareData.BBNCHMHMMHK();
		uint oNJABLODIBF = aiPresetShareData.FKMMFJLPCFD();
		uint num = aiPresetShareData.GDDIBLBPLFH();
		INBNOJIFGML(IALKPOACAAB, aMPLOFEDBAB, (num == 2) ? 3 : 2);
		IALKPOACAAB.EPMAMHFFCJB(oNJABLODIBF, num);
		BLNADMDHGNK();
	}

	public HCDKBDPHELP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		if (!(BLBAOLKJKLI.CEGOMBCLFEM is MNKPJEOGJJE lOCOPFKAMLB))
		{
			return;
		}
		LOCOPFKAMLB = lOCOPFKAMLB;
		AJOLKBDEEKI = LOCOPFKAMLB.OMPKIALFHKL;
		LEPNAMOCJEL = LOCOPFKAMLB.OCIDOHDCKOC;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AJOLKBDEEKI);
		if (eOICOPLMKAL == null)
		{
			for (int i = 0; i < 6; i++)
			{
				GPLGMPLPJMG.Add(0u);
			}
		}
		else
		{
			MIPEKACMKLM = eOICOPLMKAL.MIGNINMBJFH;
			for (int j = 0; j < 3; j++)
			{
				if (j < eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL.Count)
				{
					GPLGMPLPJMG.Add(eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL[j]);
				}
				else
				{
					GPLGMPLPJMG.Add(0u);
				}
			}
			for (int k = 0; k < 3; k++)
			{
				if (k < eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.Count)
				{
					GPLGMPLPJMG.Add(eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA[k]);
				}
				else
				{
					GPLGMPLPJMG.Add(0u);
				}
			}
			FCAMLEFIAAP = MGBILBPFPJF.BJGKIJJOOGL(AJOLKBDEEKI);
		}
		if (LOCOPFKAMLB.DNDNKIGPCDN != null)
		{
			foreach (uint item in LOCOPFKAMLB.DNDNKIGPCDN)
			{
				JKBGKGOIKGN.Add(item);
			}
		}
		LALPKBAFPDG = LOCOPFKAMLB.BOFNDDFNGMD;
		DOMIABMKFMJ = LOCOPFKAMLB.LBPJFICJPJO;
		if (DOMIABMKFMJ != null)
		{
			IALKPOACAAB = DOMIABMKFMJ.Clone();
		}
		else
		{
			IALKPOACAAB = MGBILBPFPJF.JGPMMKLIEBK();
		}
		if (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Preview)
		{
			NLCEOGLCJCH = DBINMACLOFB.Dialog;
		}
		else
		{
			NLCEOGLCJCH = DBINMACLOFB.Panel;
		}
	}

	private void ELHGNHLNDCG(int JOCLPKEJGPM, int MKADKIIGJDF, OCDJEIINMPC OIAPNLFMIFI, RectTransform OFMMBJAKPIN)
	{
		CJEGNFEBEMN CS_0024_003C_003E8__locals11 = new CJEGNFEBEMN();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals11.chooseType = MKADKIIGJDF;
		OLKEAEBLMEL.enabled = false;
		FAHOIILEPHD.gameObject.SetActive(value: true);
		MMKKDJKFMJL.NLIODEOLIOF(MGBILBPFPJF.PKNGBLGCNKC(CS_0024_003C_003E8__locals11.chooseType));
		MMKKDJKFMJL.DLJBHKHHFLG(IDJOLHPECMD: true);
		MMKKDJKFMJL.CMDMJLALOIG(JOCLPKEJGPM);
		MMKKDJKFMJL.BDKNOKGCHKB = (int index, EJLEAEDAMNJ.COMLNNHHBFH data) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.OLKEAEBLMEL.enabled = true;
			CS_0024_003C_003E8__locals11._003C_003E4__this.OOOBJGHAEEI.gameObject.SetActive(value: false);
			CS_0024_003C_003E8__locals11.item.BDECDKOIEJO(data.DNKINNAGKKE);
			if (CS_0024_003C_003E8__locals11._003C_003E4__this.HNHHLIJEJPJ.TryGetValue((uint)CS_0024_003C_003E8__locals11.chooseType, out var value) && value.TryGetValue((uint)data.DNKINNAGKKE, out var value2))
			{
				CS_0024_003C_003E8__locals11.item.DJKJIMBEKJJ((int)value2.get_Item(0).IHCHOJFOAAJ);
			}
			CS_0024_003C_003E8__locals11._003C_003E4__this.FKHCAEOLGDE();
		};
		GameRoot.Instance.StartCoroutine(KFDFEMMBNAO(OFMMBJAKPIN));
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		if (HECAJNOJPKK && MFFMBNJECKL() && LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Share)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(580037), null, (object PDHMIFOADMN) =>
			{
				NLDOADIGHNG();
			}, (object p) =>
			{
			});
		}
		else
		{
			NLDOADIGHNG();
		}
	}

	private Vector3 NAODLGLEHOO(RectTransform KIIMLDBHIII, RectTransform CDJPIKKGAHC)
	{
		Vector3 vector = EANLGNOHIBE.InverseTransformPoint(KIIMLDBHIII.position);
		Vector3 zero = Vector3.zero;
		zero = ((!KDGCAICDFDL(vector + Vector3.down * KIIMLDBHIII.rect.height / 2f, CDJPIKKGAHC.rect.height)) ? (vector + Vector3.down * (KIIMLDBHIII.rect.height / 2f + CDJPIKKGAHC.rect.height / 2f)) : (vector + Vector3.up * (KIIMLDBHIII.rect.height / 2f + CDJPIKKGAHC.rect.height / 2f)));
		return EANLGNOHIBE.TransformPoint(zero);
	}

	private void BFODPKFPDPJ(int IMBDBDFDNLH)
	{
		int eEIIDNHPNJB = OHOICGOMPIE.CECDBGDAFON();
		IALKPOACAAB.EPMAMHFFCJB((uint)IMBDBDFDNLH, (uint)eEIIDNHPNJB);
		FKHCAEOLGDE();
	}

	private void NABFBPHDIDG(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(580014), null, (object PDHMIFOADMN) =>
		{
			HEJFFCHCJHF();
		}, (object p) =>
		{
		});
	}

	private void JFKBMGHGPEP(int JOCLPKEJGPM, OCDJEIINMPC OIAPNLFMIFI, RectTransform OFMMBJAKPIN)
	{
		LEKFJCAIOKE CS_0024_003C_003E8__locals6 = new LEKFJCAIOKE();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.item = OIAPNLFMIFI;
		OLKEAEBLMEL.enabled = false;
		FAHOIILEPHD.gameObject.SetActive(value: true);
		MMKKDJKFMJL.NLIODEOLIOF(BDDDFFOFOFH());
		MMKKDJKFMJL.DLJBHKHHFLG(IDJOLHPECMD: true);
		MMKKDJKFMJL.CMDMJLALOIG(JOCLPKEJGPM);
		MMKKDJKFMJL.BDKNOKGCHKB = (int index, EJLEAEDAMNJ.COMLNNHHBFH data) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.OLKEAEBLMEL.enabled = true;
			CS_0024_003C_003E8__locals6._003C_003E4__this.OOOBJGHAEEI.gameObject.SetActive(value: false);
			CS_0024_003C_003E8__locals6.item.LLOOJPOBLDL(data.DNKINNAGKKE);
			CS_0024_003C_003E8__locals6._003C_003E4__this.FKHCAEOLGDE();
		};
		GameRoot.Instance.StartCoroutine(KFDFEMMBNAO(OFMMBJAKPIN));
	}

	[IteratorStateMachine(typeof(IACCDIEAAIH))]
	private IEnumerator KFDFEMMBNAO(RectTransform KIIMLDBHIII)
	{
		//yield-return decompiler failed: Could not find currentField
		return new IACCDIEAAIH(0)
		{
			_003C_003E4__this = this,
			targetTrans = KIIMLDBHIII
		};
	}

	private void PDDEBEMFAAI(uint PAPJDGEPNMB)
	{
		ECJJMIACKLD.gameObject.SetActive(PAPJDGEPNMB != 1);
		FDEGBJKPLBP.gameObject.SetActive(PAPJDGEPNMB != 1);
		ABDALNLHEPI.gameObject.SetActive(PAPJDGEPNMB == 1);
		ACFOOMJELMJ.PNIJEOPHBEE();
		BLOJFOIGHCI.Clear();
		if (PAPJDGEPNMB != 1)
		{
			if (!IALKPOACAAB.EOGOGNBFFAG.TryGetValue(PAPJDGEPNMB, out var value))
			{
				value = new KBKDCPKCMCA();
				IALKPOACAAB.EOGOGNBFFAG.Add(PAPJDGEPNMB, value);
			}
			int num = value.PCADMFCELAG.Count;
			if (HECAJNOJPKK)
			{
				num++;
			}
			for (int i = 0; i < num; i++)
			{
				OCDJEIINMPC oCDJEIINMPC = HECIANNKDEB();
				BLOJFOIGHCI.Add(oCDJEIINMPC);
				if (i >= value.PCADMFCELAG.Count)
				{
					oCDJEIINMPC.FEFCMDCNIAL(null);
					continue;
				}
				MLMMPABNOGP dMLAAAJAFLL = value.PCADMFCELAG[i];
				oCDJEIINMPC.FEFCMDCNIAL(dMLAAAJAFLL);
				oCDJEIINMPC.GJKPLLHAHEJ(PAPJDGEPNMB == 3);
			}
		}
		FMDKIDIMFGP();
	}

	private void LNCFLLGNNGE(GameObject PJIBLJBPEAO)
	{
		if (KEFOOCDNAPN())
		{
			PDOCNHDPILG.LMNJKPJOPIG(580040);
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(580038), HOMJKCMHFCE.OEFJKLGKDEC(580017), null, (object PDHMIFOADMN) =>
		{
			PMEHNMMDAAL();
		}, (object p) =>
		{
		});
	}

	private void POHOGDLOEOM()
	{
		ICIIDFLNPJO.PDOKDIDNGMO pDOKDIDNGMO = new ICIIDFLNPJO.PDOKDIDNGMO();
		pDOKDIDNGMO.OMPKIALFHKL = AJOLKBDEEKI;
		pDOKDIDNGMO.EKNGGLBKLLF = ABCBFHEILBC;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAiPresetSaveDialog, pDOKDIDNGMO);
	}

	private void BIIOBNOMNAE(int IMBDBDFDNLH)
	{
		GJJAEEOOBLN();
		int oNJABLODIBF = KOHPAGAOLGN.CECDBGDAFON();
		IALKPOACAAB.EPMAMHFFCJB((uint)oNJABLODIBF, (uint)IMBDBDFDNLH);
		DDGBGKIILFB.gameObject.SetActive(IMBDBDFDNLH == 3);
		PDDEBEMFAAI((uint)IMBDBDFDNLH);
		FKHCAEOLGDE();
	}

	private void BMJAKLPHCOB(GameObject PJIBLJBPEAO)
	{
		if (PKHNBFJJJFK)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(580077), null, (object PDHMIFOADMN) =>
			{
				ACKAIHEOOLB();
			}, (object p) =>
			{
			});
		}
	}

	private void PIHJNKEPKEC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= BLOJFOIGHCI.Count - 1)
		{
			return;
		}
		foreach (OCDJEIINMPC item in BLOJFOIGHCI)
		{
			item.GHFBIPNAGJM(NGADOECMJMP: true);
			item.JEADHBDKPBI();
			item.MEEDMDMIPFM.gameObject.SetActive(value: true);
		}
		BLOJFOIGHCI.get_Item(JFDBEBMJNEE).AMMAPGNPHCK(HOIFFIIGKMB: false);
	}

	private List<EJLEAEDAMNJ.COMLNNHHBFH> BDDDFFOFOFH()
	{
		List<EJLEAEDAMNJ.COMLNNHHBFH> list = new List<EJLEAEDAMNJ.COMLNNHHBFH>();
		foreach (KeyValuePair<int, string> item in MGBILBPFPJF.PMHDKDJEANK)
		{
			list.Add(new EJLEAEDAMNJ.COMLNNHHBFH
			{
				DNKINNAGKKE = item.Key,
				MOLMKCBPIAH = item.Value
			});
		}
		return list;
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
		FNBBJFNOHND = MJJFIFEMOPC.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name");
	}

	private void AEIPOPIBEAC()
	{
		for (int i = 0; i < BLOJFOIGHCI.Count; i++)
		{
			BLOJFOIGHCI.get_Item(i).JEADHBDKPBI();
		}
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (PKHNBFJJJFK)
		{
			uint key = IALKPOACAAB.GDDIBLBPLFH();
			if (!IALKPOACAAB.EOGOGNBFFAG.TryGetValue(key, out var value))
			{
				value = new KBKDCPKCMCA();
				IALKPOACAAB.EOGOGNBFFAG.Add(key, value);
			}
			PKHNBFJJJFK = false;
			if (ABONIFEPLHI)
			{
				value.PCADMFCELAG.Clear();
				ACFOOMJELMJ.PNIJEOPHBEE();
				BLOJFOIGHCI.Clear();
			}
			else
			{
				int count = BLOJFOIGHCI.Count;
				int num = 0;
				for (int i = 0; i < count; i++)
				{
					OCDJEIINMPC oCDJEIINMPC = BLOJFOIGHCI.get_Item(num);
					if (oCDJEIINMPC.MPKMCGKHGPD)
					{
						BLOJFOIGHCI.RemoveAt(num);
						if (value.PCADMFCELAG.Count > num)
						{
							value.PCADMFCELAG.RemoveAt(num);
						}
						ACFOOMJELMJ.HPHCNHJIOMP(oCDJEIINMPC.MEEDMDMIPFM);
					}
					else
					{
						oCDJEIINMPC.BEKKEKOJMNE(PKHNBFJJJFK);
						num++;
					}
				}
			}
			FMDKIDIMFGP();
			FKHCAEOLGDE();
		}
		else if (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Formation || LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Battle)
		{
			NHEKPBLPFAF();
			EIKOPMKIJBL();
			BLNADMDHGNK();
		}
	}

	private int LPHOPLDGEAP(int PAPJDGEPNMB, int AJHOHMNKFJH, int MHKAFCPGLBK)
	{
		switch (PAPJDGEPNMB)
		{
		case 0:
			if (OKNBKPDJOFG.Count > 0)
			{
				return (int)OKNBKPDJOFG.get_Item(0);
			}
			break;
		case 1:
		{
			if (!HNHHLIJEJPJ.TryGetValue((uint)AJHOHMNKFJH, out var value3))
			{
				break;
			}
			uint num = uint.MaxValue;
			foreach (uint key in value3.Keys)
			{
				if (key < num)
				{
					num = key;
				}
			}
			if (num != uint.MaxValue)
			{
				return (int)num;
			}
			break;
		}
		case 2:
		{
			if (HNHHLIJEJPJ.TryGetValue((uint)AJHOHMNKFJH, out var value) && value.TryGetValue((uint)MHKAFCPGLBK, out var value2))
			{
				return (int)value2.get_Item(0).IHCHOJFOAAJ;
			}
			break;
		}
		}
		return 0;
	}

	private void ACKAIHEOOLB()
	{
		ABONIFEPLHI = true;
		IGFEIKOHBKA.transform.parent.gameObject.SetActive(!ABONIFEPLHI);
		FPJMHHCLHBJ.transform.parent.gameObject.SetActive(ABONIFEPLHI);
		foreach (OCDJEIINMPC item in BLOJFOIGHCI)
		{
			if (item.CPBCCELOMJJ != null)
			{
				item.MEEDMDMIPFM.gameObject.SetActive(value: false);
			}
		}
		CNEMNLLFAKK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(580041), 0, MGKJBAIGJHB);
	}

	private void INBNOJIFGML(IICHMKNFKGC GMBCKEGOMHF, IICHMKNFKGC AMPLOFEDBAB, int PAPJDGEPNMB)
	{
		if (AMPLOFEDBAB == null)
		{
			return;
		}
		switch (PAPJDGEPNMB)
		{
		case 2:
		{
			if (AMPLOFEDBAB.EOGOGNBFFAG.TryGetValue(3u, out var value2))
			{
				GMBCKEGOMHF.EOGOGNBFFAG[3u] = value2;
			}
			break;
		}
		case 3:
		{
			if (AMPLOFEDBAB.EOGOGNBFFAG.TryGetValue(2u, out var value))
			{
				GMBCKEGOMHF.EOGOGNBFFAG[2u] = value;
			}
			break;
		}
		}
	}

	private void ENDIOLNDNDE()
	{
		uint nNPFFDKABPH = ((LALPKBAFPDG == 0) ? 1u : 2u);
		OIIOOCMHDAO.LKHCEMLOPDB(1u, nNPFFDKABPH, AJOLKBDEEKI, 0uL, 2u, 2);
	}

	private void DCAHFCLOKBN(int EFGBPJPOMLI, int LLHNCBMLKJM)
	{
		uint key = IALKPOACAAB.GDDIBLBPLFH();
		if (IALKPOACAAB.EOGOGNBFFAG.TryGetValue(key, out var value))
		{
			if (EFGBPJPOMLI < 0 || EFGBPJPOMLI >= value.PCADMFCELAG.Count || LLHNCBMLKJM < 0 || LLHNCBMLKJM >= value.PCADMFCELAG.Count)
			{
				return;
			}
			MLMMPABNOGP item = value.PCADMFCELAG[EFGBPJPOMLI];
			value.PCADMFCELAG.RemoveAt(EFGBPJPOMLI);
			value.PCADMFCELAG.Insert(LLHNCBMLKJM, item);
			OCDJEIINMPC item2 = BLOJFOIGHCI.get_Item(EFGBPJPOMLI);
			BLOJFOIGHCI.RemoveAt(EFGBPJPOMLI);
			BLOJFOIGHCI.Insert(LLHNCBMLKJM, item2);
		}
		for (int i = 0; i < BLOJFOIGHCI.Count; i++)
		{
			BLOJFOIGHCI.get_Item(i).PFCMEJCNCJO(i);
		}
		FKHCAEOLGDE();
	}

	private void PHABCENENME(GameObject PJIBLJBPEAO)
	{
		if (!PKHNBFJJJFK)
		{
			return;
		}
		ABONIFEPLHI = false;
		IGFEIKOHBKA.transform.parent.gameObject.SetActive(!ABONIFEPLHI);
		FPJMHHCLHBJ.transform.parent.gameObject.SetActive(ABONIFEPLHI);
		int num = 0;
		foreach (OCDJEIINMPC item in BLOJFOIGHCI)
		{
			if (item.CPBCCELOMJJ != null)
			{
				item.MEEDMDMIPFM.gameObject.SetActive(!item.MPKMCGKHGPD);
				if (!item.MPKMCGKHGPD)
				{
					item.BEKKEKOJMNE(IJGFEIPLPLK: true);
					num++;
				}
			}
		}
		CNEMNLLFAKK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(580041), num, MGKJBAIGJHB);
	}

	private void FMDKIDIMFGP()
	{
		int key = OHOICGOMPIE.CECDBGDAFON();
		int num = 0;
		if (IALKPOACAAB.EOGOGNBFFAG.TryGetValue((uint)key, out var value))
		{
			num = value.PCADMFCELAG.Count;
		}
		int iPHIGCPAMGO = ((num == 0) ? 580041 : 580004);
		CNEMNLLFAKK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO), num, MGKJBAIGJHB);
		Vector2 vector = new Vector2(0f, -BHBICJDKKBG.padding.top);
		float num2 = BHBICJDKKBG.cellSize.y + BHBICJDKKBG.spacing.y;
		for (int i = 0; i < BLOJFOIGHCI.Count; i++)
		{
			Vector2 oPADFCOKLIM = vector + Vector2.down * num2 * i;
			BLOJFOIGHCI.get_Item(i).PFCMEJCNCJO(i);
			BLOJFOIGHCI.get_Item(i).JEADHBDKPBI();
			BLOJFOIGHCI.get_Item(i).BACAOAGGCMG(BHBICJDKKBG.cellSize.y);
			BLOJFOIGHCI.get_Item(i).IKFEKJOELCN(oPADFCOKLIM);
		}
		GFKLKHGCGLI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)(BHBICJDKKBG.padding.top + BHBICJDKKBG.padding.bottom) + num2 * (float)BLOJFOIGHCI.Count);
		KHPCCBNGJIB.BBAHFHJFANH();
		KHPCCBNGJIB.NFKCGPDCNOM();
	}

	[CompilerGenerated]
	private void HEMHDMNONNO(object PDHMIFOADMN)
	{
		NLDOADIGHNG();
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
	{
		PKHNBFJJJFK = false;
		ABONIFEPLHI = false;
		foreach (OCDJEIINMPC item in BLOJFOIGHCI)
		{
			item.BEKKEKOJMNE(PKHNBFJJJFK);
		}
		FMDKIDIMFGP();
		FKHCAEOLGDE();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		try
		{
			if (LALPKBAFPDG == 0)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AJOLKBDEEKI);
				DOMIABMKFMJ = eOICOPLMKAL.DHANAGEHHOM.HEBPKOOKFJM;
				IALKPOACAAB = DOMIABMKFMJ.Clone();
			}
			else if (LALPKBAFPDG > 0)
			{
				if (!DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(LALPKBAFPDG - 1, out var GBBGJIHLGHK))
				{
					return;
				}
				JABKANNGELA jABKANNGELA = GBBGJIHLGHK.DEHPDKDDMCN(AJOLKBDEEKI);
				DOMIABMKFMJ = jABKANNGELA.GCIOIBPMONH;
				IALKPOACAAB = DOMIABMKFMJ.Clone();
			}
			BLNADMDHGNK();
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	private void BLNADMDHGNK()
	{
		if (AJOLKBDEEKI != 0)
		{
			uint iMBDBDFDNLH = IALKPOACAAB.FKMMFJLPCFD();
			uint num = IALKPOACAAB.GDDIBLBPLFH();
			DDGBGKIILFB.gameObject.SetActive(num == 3);
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AJOLKBDEEKI);
			Sprite sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP);
			POCPEMLBGHD.sprite = sprite;
			string arg;
			if (LALPKBAFPDG < 0)
			{
				ABMIGLKKMNK.gameObject.SetActive(value: false);
				arg = LOCOPFKAMLB.CKMEDHEBFNJ;
			}
			else if (LALPKBAFPDG == 0)
			{
				ABMIGLKKMNK.gameObject.SetActive(value: false);
				arg = HOMJKCMHFCE.OEFJKLGKDEC(900006);
			}
			else
			{
				ABMIGLKKMNK.gameObject.SetActive(value: true);
				ABMIGLKKMNK.text = LALPKBAFPDG.ToString();
				arg = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC(LALPKBAFPDG - 1).NHPNKOLHADO();
			}
			EGCEHEHMGBM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(580033), arg, dataById.LOFOELMBDBM.EFBNCCHMFCE);
			NIINBJMADEB.text = IALKPOACAAB.IJEECDPHEPD();
			KOHPAGAOLGN.CMDMJLALOIG((int)iMBDBDFDNLH);
			OHOICGOMPIE.CMDMJLALOIG((int)num);
			PDDEBEMFAAI(num);
			FKHCAEOLGDE();
		}
	}

	[CompilerGenerated]
	private void DICJCNLFBAN(object PDHMIFOADMN)
	{
		POHOGDLOEOM();
	}

	private void EIKOPMKIJBL()
	{
		EOMBDKLICDK = EOICOPLMKAL.PBCOECDDLNF(AJOLKBDEEKI, LEPNAMOCJEL, JKBGKGOIKGN);
		AAINOFFMGAM.Clear();
		foreach (uint item in JKBGKGOIKGN)
		{
			if (item == 0)
			{
				AAINOFFMGAM.Add(null);
				continue;
			}
			PBABGDFGAPJ pBABGDFGAPJ = new PBABGDFGAPJ(AJOLKBDEEKI, item, 0uL, 0uL);
			if (pBABGDFGAPJ.GBPEAPADEMG.KJIHEGPIOPH != 1 || pBABGDFGAPJ.GBPEAPADEMG.KJIHEGPIOPH != 3)
			{
				AAINOFFMGAM.Add(pBABGDFGAPJ);
			}
		}
		for (int i = 0; i < MIFJJKLONJH.Count; i++)
		{
			if (i >= AAINOFFMGAM.Count || AAINOFFMGAM.get_Item(i) == null)
			{
				MIFJJKLONJH.get_Item(i).FEFCMDCNIAL(0u, 0uL);
			}
			else
			{
				MIFJJKLONJH.get_Item(i).FEFCMDCNIAL(AAINOFFMGAM.get_Item(i).KOKKEMABOMA, AAINOFFMGAM.get_Item(i).HMGLJLNFOOC);
			}
		}
		MGBILBPFPJF.PKJJFFIGDBB(ref OKNBKPDJOFG, AJOLKBDEEKI, LEPNAMOCJEL, JKBGKGOIKGN);
		OKNBKPDJOFG.Sort((uint a, uint b) =>
		{
			GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(a);
			GCBPHKHPKBE dataById2 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(b);
			if (dataById == null || dataById2 == null)
			{
				return 0;
			}
			int num = dataById.OMFMEJFDJAP.CompareTo(dataById2.OMFMEJFDJAP);
			if (num == 0)
			{
				num = a.CompareTo(b);
			}
			return num;
		});
		LPLFDGLCGDG.NLIODEOLIOF(GOAGGEKDGLB(), EOMBDKLICDK);
	}

	[CompilerGenerated]
	private void IFHADHHEAAC(object PDHMIFOADMN)
	{
		HEJFFCHCJHF();
	}

	private void PJAOMOFEDDP(int JFDBEBMJNEE)
	{
		if (BLOJFOIGHCI == null || JFDBEBMJNEE >= BLOJFOIGHCI.Count || JFDBEBMJNEE < 0)
		{
			LoggerHelper.Error($"OnClickSkillItem _presetList = {BLOJFOIGHCI != null} || index = {JFDBEBMJNEE} _presetListCount = {BLOJFOIGHCI?.Count}");
			return;
		}
		if (BLOJFOIGHCI.get_Item(JFDBEBMJNEE) == null)
		{
			LoggerHelper.Error("OnClickSkillItem _presetList[index] is null");
			return;
		}
		int num = BLOJFOIGHCI.get_Item(JFDBEBMJNEE).DPKBJLAFNKN();
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num);
		if (dataById == null)
		{
			LoggerHelper.Error($"OnClickSkillItem click error battleSkillData = {dataById != null}");
			return;
		}
		if (EOMBDKLICDK == null)
		{
			LoggerHelper.Error($"OnClickSkillItem click error GunCmdData = {EOMBDKLICDK != null} ");
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkillInfoDialog, new CFAIHGELHLH.JKHJANAKHBA
		{
			DDNBHKNHDBN = dataById,
			GOIGHHDIENL = EOMBDKLICDK,
			IGOKDMINHEG = false,
			PBAOLKMKCCB = true,
			IBBFCAAOENK = false,
			AKHADBCJLLF = 1u
		});
	}

	private void OBAHLFNGEPA(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AJOLKBDEEKI) == null)
		{
			PDOCNHDPILG.LMNJKPJOPIG(580029);
		}
		else
		{
			if (LOCOPFKAMLB.BFPDEPBEOAK != FJIGECJHBBE.Share)
			{
				return;
			}
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(AJOLKBDEEKI);
			if (eOICOPLMKAL == null)
			{
				PDOCNHDPILG.LMNJKPJOPIG(580029);
				return;
			}
			HECAJNOJPKK = !HECAJNOJPKK;
			FNBBJFNOHND.text = (HECAJNOJPKK ? HOMJKCMHFCE.OEFJKLGKDEC(580078) : HOMJKCMHFCE.OEFJKLGKDEC(580057));
			if (HECAJNOJPKK)
			{
				LEPNAMOCJEL = eOICOPLMKAL.KKEKLOFIBOE;
				LALPKBAFPDG = 0;
				DICEJAOJJKN();
				DOMIABMKFMJ = IALKPOACAAB.Clone();
			}
			else
			{
				LEPNAMOCJEL = LOCOPFKAMLB.OCIDOHDCKOC;
				JKBGKGOIKGN.Clear();
				if (LOCOPFKAMLB.DNDNKIGPCDN != null)
				{
					foreach (uint item in LOCOPFKAMLB.DNDNKIGPCDN)
					{
						if (item == 0 || !FCAMLEFIAAP.Contains(item))
						{
							JKBGKGOIKGN.Add(0u);
						}
						else
						{
							JKBGKGOIKGN.Add(item);
						}
					}
				}
				EIKOPMKIJBL();
				LALPKBAFPDG = LOCOPFKAMLB.BOFNDDFNGMD;
				DOMIABMKFMJ = LOCOPFKAMLB.LBPJFICJPJO;
				IALKPOACAAB = DOMIABMKFMJ.Clone();
			}
			BLNADMDHGNK();
		}
	}

	private void PMEHNMMDAAL()
	{
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(32008);
	}

	private void GJJAEEOOBLN(bool KOIOGLNOFPH = false)
	{
		bool flag = KOIOGLNOFPH;
		for (int i = 0; i < BLOJFOIGHCI.Count; i++)
		{
			if (BLOJFOIGHCI.get_Item(i).MKBACBHADCP)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		uint key = IALKPOACAAB.GDDIBLBPLFH();
		if (!IALKPOACAAB.EOGOGNBFFAG.TryGetValue(key, out var value))
		{
			return;
		}
		value.PCADMFCELAG.Clear();
		foreach (OCDJEIINMPC item in BLOJFOIGHCI)
		{
			if (item.CPBCCELOMJJ != null)
			{
				value.PCADMFCELAG.Add(item.CPBCCELOMJJ);
				item.EMIPHNEDBMN();
			}
		}
	}

	private KJIABMGPNBJ GGAMNGIOAFH(int JFDBEBMJNEE, uint CMIJCFHPPEM)
	{
		if (!OKNBKPDJOFG.Contains(CMIJCFHPPEM))
		{
			return KJIABMGPNBJ.Unavailable;
		}
		if (OHOICGOMPIE.CECDBGDAFON() == 2)
		{
			for (int i = 0; i < BLOJFOIGHCI.Count; i++)
			{
				if (BLOJFOIGHCI.get_Item(i).DPKBJLAFNKN() == CMIJCFHPPEM)
				{
					if (i == JFDBEBMJNEE)
					{
						return KJIABMGPNBJ.Available;
					}
					return KJIABMGPNBJ.Repeat;
				}
			}
		}
		return KJIABMGPNBJ.Available;
	}

	private void BHPBLDNGLLD(GameObject PJIBLJBPEAO)
	{
		if (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Share)
		{
			if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AJOLKBDEEKI) == null)
			{
				PDOCNHDPILG.LMNJKPJOPIG(580029);
			}
			else if (IBLBJPFJJNB)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(580069), null, (object PDHMIFOADMN) =>
				{
					POHOGDLOEOM();
				}, (object p) =>
				{
				});
			}
			else
			{
				POHOGDLOEOM();
			}
		}
		else if (IBLBJPFJJNB)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(580069), null, (object PDHMIFOADMN) =>
			{
				NHEKPBLPFAF();
				EIKOPMKIJBL();
				BLNADMDHGNK();
			}, (object p) =>
			{
			});
		}
		else
		{
			NHEKPBLPFAF();
			EIKOPMKIJBL();
			BLNADMDHGNK();
		}
	}

	private void DICEJAOJJKN()
	{
		JKBGKGOIKGN.Clear();
		if (HIDBFFKEPPM)
		{
			if (IBLBJPFJJNB)
			{
				foreach (uint item in BKKIFLFGNGF)
				{
					JKBGKGOIKGN.Add(item);
				}
			}
			else if (LOCOPFKAMLB.DNDNKIGPCDN != null)
			{
				foreach (uint item2 in LOCOPFKAMLB.DNDNKIGPCDN)
				{
					JKBGKGOIKGN.Add(item2);
				}
			}
		}
		else if (IBLBJPFJJNB)
		{
			if (LOCOPFKAMLB.DNDNKIGPCDN != null)
			{
				foreach (uint item3 in LOCOPFKAMLB.DNDNKIGPCDN)
				{
					if (item3 == 0 || !FCAMLEFIAAP.Contains(item3))
					{
						JKBGKGOIKGN.Add(0u);
					}
					else
					{
						JKBGKGOIKGN.Add(item3);
					}
				}
			}
		}
		else if (LOCOPFKAMLB.DNDNKIGPCDN != null)
		{
			foreach (uint item4 in LOCOPFKAMLB.DNDNKIGPCDN)
			{
				if (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Share && HECAJNOJPKK)
				{
					if (item4 == 0 || !FCAMLEFIAAP.Contains(item4))
					{
						JKBGKGOIKGN.Add(0u);
					}
					else
					{
						JKBGKGOIKGN.Add(item4);
					}
				}
				else
				{
					JKBGKGOIKGN.Add(item4);
				}
			}
		}
		if (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Share && HECAJNOJPKK)
		{
			if (IBLBJPFJJNB)
			{
				LEPNAMOCJEL = MIPEKACMKLM;
			}
			else
			{
				LEPNAMOCJEL = LOCOPFKAMLB.OCIDOHDCKOC;
			}
		}
		EIKOPMKIJBL();
		MGBILBPFPJF.IOCIJGEPBOH(AJOLKBDEEKI, LEPNAMOCJEL, JKBGKGOIKGN, ref IALKPOACAAB, MMDMDCHOPDJ: false, GMHLEHJJKHF: false);
		foreach (OCDJEIINMPC item5 in BLOJFOIGHCI)
		{
			item5.JEADHBDKPBI();
		}
	}

	private void HBLJAGDDLHN(int JONOLPJOCKG, IICHMKNFKGC LHLNGPHLMOB, Dictionary<int, bool> PLDNADKNAIA)
	{
		NMLMNNBHJAF CS_0024_003C_003E8__locals6 = new NMLMNNBHJAF();
		CS_0024_003C_003E8__locals6.result = PLDNADKNAIA;
		CS_0024_003C_003E8__locals6.formationId = JONOLPJOCKG;
		PNBBIMJBKJJ.EDCPJFIFHFJ((uint)CS_0024_003C_003E8__locals6.formationId, AJOLKBDEEKI, LHLNGPHLMOB, (int code) =>
		{
			if (code == -1000001)
			{
				CS_0024_003C_003E8__locals6.result.set_Item(CS_0024_003C_003E8__locals6.formationId, true);
				foreach (bool value in CS_0024_003C_003E8__locals6.result.Values)
				{
					if (!value)
					{
						return;
					}
				}
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(580039));
			}
		});
	}

	private void EMHANAFKFBH(int JFDBEBMJNEE)
	{
		Vector2 vector = new Vector2(0f, -BHBICJDKKBG.padding.top);
		float num = BHBICJDKKBG.cellSize.y + BHBICJDKKBG.spacing.y;
		int num2 = 0;
		for (int i = 0; i < BLOJFOIGHCI.Count; i++)
		{
			Vector2 oPADFCOKLIM = vector + Vector2.down * num * num2;
			BLOJFOIGHCI.get_Item(i).PFCMEJCNCJO(num2);
			BLOJFOIGHCI.get_Item(i).IKFEKJOELCN(oPADFCOKLIM);
			if (!BLOJFOIGHCI.get_Item(i).MPKMCGKHGPD && BLOJFOIGHCI.get_Item(i).CPBCCELOMJJ != null)
			{
				num2++;
			}
		}
		int iPHIGCPAMGO = ((num2 == 0) ? 580041 : 580004);
		CNEMNLLFAKK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO), num2, MGKJBAIGJHB);
	}

	private void GIPOBFPLFOO(GameObject PJIBLJBPEAO)
	{
		JKKBMDDFBFH.LOFCBCMDFHI lOFCBCMDFHI = new JKKBMDDFBFH.LOFCBCMDFHI();
		lOFCBCMDFHI.NJJGBKBEEOJ = FNDDFANFKME;
		lOFCBCMDFHI.EABBEAIOHII = ENDIOLNDNDE;
		lOFCBCMDFHI.AJKFCPJPDHH = 200;
		lOFCBCMDFHI.OHDCDGHMLOG = HOMJKCMHFCE.OEFJKLGKDEC(580052);
		lOFCBCMDFHI.NDABNHDHFDK = HOMJKCMHFCE.OEFJKLGKDEC(580072);
		lOFCBCMDFHI.AMJAGHKLPGE = false;
		lOFCBCMDFHI.NMEPBCDLOLK = true;
		lOFCBCMDFHI.NIGJEEDICLP = true;
		lOFCBCMDFHI.DGJOCNCPMFC = AiPresetShareData.ALMGDCMEHJC;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonSignModifyPanel, lOFCBCMDFHI);
	}

	private void NKFCFKKJCOK()
	{
		UIBlockHepler component = EKGLKGCCDKG.GetComponent<UIBlockHepler>();
		if (null != component)
		{
			component.MGPCJJANMAI(EKGLKGCCDKG, MJNHLHOIFMD, () =>
			{
				EKGLKGCCDKG.gameObject.SetActive(value: false);
				OLKEAEBLMEL.enabled = true;
			});
		}
		UIBlockHepler component2 = OOOBJGHAEEI.GetComponent<UIBlockHepler>();
		if (null != component2)
		{
			component2.MGPCJJANMAI((RectTransform)OOOBJGHAEEI.transform, MJNHLHOIFMD, () =>
			{
				OOOBJGHAEEI.gameObject.SetActive(value: false);
				OLKEAEBLMEL.enabled = true;
			});
		}
	}

	private void LADJJBPMKHH(GameObject PJIBLJBPEAO)
	{
		if (OHOICGOMPIE.CECDBGDAFON() == 1 || BLOJFOIGHCI.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(580045);
			return;
		}
		if (LALPKBAFPDG == 0)
		{
			if (DDEJHIAABPM)
			{
				PDOCNHDPILG.LMNJKPJOPIG(580040);
				return;
			}
		}
		else if (KEFOOCDNAPN())
		{
			PDOCNHDPILG.LMNJKPJOPIG(580050);
			return;
		}
		if (BLOJFOIGHCI.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(580067);
			return;
		}
		JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB eJCMFJPIAMB = new JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB();
		eJCMFJPIAMB.OMPKIALFHKL = AJOLKBDEEKI;
		eJCMFJPIAMB.BOFNDDFNGMD = (uint)LALPKBAFPDG;
		eJCMFJPIAMB.CBLJOGIFAGD = (uint)OHOICGOMPIE.CECDBGDAFON();
		AiPresetShareData aiPresetShareData = new AiPresetShareData(AJOLKBDEEKI, LEPNAMOCJEL, JKBGKGOIKGN, null, IALKPOACAAB);
		DFLOMKNPCPD.OPNKANBOONI(KEOFKJALCNO.EMMGKHPFCFB.AI, eJCMFJPIAMB, aiPresetShareData.JGHJPHAPLFG());
	}

	private bool MFFMBNJECKL()
	{
		if (DDEJHIAABPM && DOMIABMKFMJ == null && IALKPOACAAB.DPLHANJFICF())
		{
			return false;
		}
		return DDEJHIAABPM;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		JNLLLNMNPDL.PNIJEOPHBEE();
		MIFJJKLONJH.Clear();
		AAINOFFMGAM.Clear();
		KOHPAGAOLGN.GCOIBHGFMOC();
		INHOIBPJGND.PNIJEOPHBEE();
		OHOICGOMPIE.GCOIBHGFMOC();
		OKPGECNPJCN.PNIJEOPHBEE();
		LPLFDGLCGDG.GCOIBHGFMOC();
		OLKEAEBLMEL.enabled = true;
		ACFOOMJELMJ.PNIJEOPHBEE();
		EKGLKGCCDKG.gameObject.SetActive(value: false);
		MMKKDJKFMJL.GCOIBHGFMOC();
		OOOBJGHAEEI.PNIJEOPHBEE();
		OOOBJGHAEEI.gameObject.SetActive(value: false);
		NKICBDHEOKE = null;
		NEHDPHGEGEJ.PNIJEOPHBEE();
	}

	[CompilerGenerated]
	private void CFFBKGBKAJK()
	{
		OOOBJGHAEEI.gameObject.SetActive(value: false);
		OLKEAEBLMEL.enabled = true;
	}

	[CompilerGenerated]
	private void CABMCIGLMNK(object PDHMIFOADMN)
	{
		PMEHNMMDAAL();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		HFDIDHOHCOL = EANLGNOHIBE.GetComponent<RectTransform>();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(GNDFPJKMCKC).onClick = EFDJGKKOAAA;
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = NABFBPHDIDG;
		MHCKECCEIAH.DCCGIKDBLPO(GELMJBIIPIG).onClick = LADJJBPMKHH;
		MHCKECCEIAH.DCCGIKDBLPO(KNGFHHPBIAI).onClick = LNCFLLGNNGE;
		MHCKECCEIAH.DCCGIKDBLPO(FEMLMBNDBHM).onClick = BHPBLDNGLLD;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = BELMFFBCGBO;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DHKANLEIBBF;
		MHCKECCEIAH.DCCGIKDBLPO(MJJFIFEMOPC).onClick = OBAHLFNGEPA;
		MHCKECCEIAH.DCCGIKDBLPO(DEEJPFFHCOL).onClick = GIPOBFPLFOO;
		MHCKECCEIAH.DCCGIKDBLPO(IGFEIKOHBKA).onClick = BMJAKLPHCOB;
		MHCKECCEIAH.DCCGIKDBLPO(FPJMHHCLHBJ).onClick = PHABCENENME;
		MHCKECCEIAH.DCCGIKDBLPO(LAIGNKKEJBG).onClick = KBLOCMDEMPE;
		MGKJBAIGJHB = (int)LKPKEOCIFAI.NIJBNPDBNKJ.KEJFCCDBMFF;
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
		JNLLLNMNPDL.PNIJEOPHBEE();
		MIFJJKLONJH.Clear();
		for (int i = 0; i < 4; i++)
		{
			AIJDKMFAMIE item = new AIJDKMFAMIE(JNLLLNMNPDL.JBJILGPFMHJ());
			MIFJJKLONJH.Add(item);
		}
		KOHPAGAOLGN = new NKEAPFFBPPK(INHOIBPJGND.JBJILGPFMHJ(), BFODPKFPDPJ);
		List<KADMGIAPDJK> list = LKPKEOCIFAI.CIICLIOOAGF.GetList();
		list.Sort((KADMGIAPDJK a, KADMGIAPDJK b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		EJLEAEDAMNJ.COMLNNHHBFH[] array = new EJLEAEDAMNJ.COMLNNHHBFH[list.Count];
		for (int num = 0; num < list.Count; num++)
		{
			array[num] = new EJLEAEDAMNJ.COMLNNHHBFH();
			array[num].DNKINNAGKKE = (int)list.get_Item(num).IHCHOJFOAAJ;
			array[num].MOLMKCBPIAH = list.get_Item(num).CKDEHPPKOEB.EFBNCCHMFCE;
		}
		KOHPAGAOLGN.NLIODEOLIOF(array);
		OHOICGOMPIE = new NKEAPFFBPPK(OKPGECNPJCN.JBJILGPFMHJ(), BIIOBNOMNAE);
		List<IPABNGOBNKF> list2 = LKPKEOCIFAI.GDKMMHNOMKM.GetList();
		list2.Sort((IPABNGOBNKF a, IPABNGOBNKF b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		EJLEAEDAMNJ.COMLNNHHBFH[] array2 = new EJLEAEDAMNJ.COMLNNHHBFH[list2.Count];
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			array2[num2] = new EJLEAEDAMNJ.COMLNNHHBFH();
			array2[num2].DNKINNAGKKE = (int)list2.get_Item(num2).IHCHOJFOAAJ;
			array2[num2].MOLMKCBPIAH = list2.get_Item(num2).CKDEHPPKOEB.EFBNCCHMFCE;
		}
		OHOICGOMPIE.NLIODEOLIOF(array2);
		KHPCCBNGJIB.BeginEvent = KIBKHEBIFGA;
		KHPCCBNGJIB.DragEvent = DCAHFCLOKBN;
		KHPCCBNGJIB.EndEvent = PIHJNKEPKEC;
		LKPKEOCIFAI.MDHNJHFBAIP.ForcePreLoadAll();
		foreach (DHNPOBCKALI item2 in LKPKEOCIFAI.MDHNJHFBAIP.GetList())
		{
			if (!HNHHLIJEJPJ.TryGetValue(item2.HHGHHPFJCGJ, out var value))
			{
				value = new Dictionary<uint, List<DHNPOBCKALI>>();
				HNHHLIJEJPJ.Add(item2.HHGHHPFJCGJ, value);
			}
			if (!value.TryGetValue(item2.EPMDHMPOLAN, out var value2))
			{
				value2 = new List<DHNPOBCKALI>();
				value.Add(item2.EPMDHMPOLAN, value2);
			}
			value2.Add(item2);
			value2.Sort((DHNPOBCKALI a, DHNPOBCKALI b) =>
			{
				//IL_0004: Expected Obj, but got I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((Array)checked((int)/*Error near IL_0003: Stack underflow*/)).LongLength;
				/*Error near IL_0004: Invalid branch target*/;
			});
		}
		GFKLKHGCGLI = ACFOOMJELMJ.GetComponent<RectTransform>();
		GFKLKHGCGLI.anchoredPosition = Vector2.zero;
		BHBICJDKKBG = ACFOOMJELMJ.GetComponent<GFGridLayoutGroup>();
		if (BHBICJDKKBG != null)
		{
			BHBICJDKKBG.enabled = false;
		}
		LPLFDGLCGDG = new CPCAINOKCFF(EKGLKGCCDKG);
		LPLFDGLCGDG.BDKNOKGCHKB = (int JFDBEBMJNEE, EJLEAEDAMNJ.COMLNNHHBFH DMLAAAJAFLL) =>
		{
			EKGLKGCCDKG.gameObject.SetActive(value: false);
			AEIPOPIBEAC();
			FKHCAEOLGDE();
			OLKEAEBLMEL.enabled = true;
		};
		MMKKDJKFMJL = new EJLEAEDAMNJ(OOOBJGHAEEI.JBJILGPFMHJ());
		FAHOIILEPHD = OOOBJGHAEEI.GetComponent<RectTransform>();
		NKFCFKKJCOK();
		EIKOPMKIJBL();
		if (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Share)
		{
			HECAJNOJPKK = false;
			IBLBJPFJJNB = false;
		}
		else if (LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Preview)
		{
			HECAJNOJPKK = false;
		}
		else if ((LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Modify || LOCOPFKAMLB.BFPDEPBEOAK == FJIGECJHBBE.Formation) && MGBILBPFPJF.ALEKEKJPOOO(AJOLKBDEEKI) && DOMIABMKFMJ != null)
		{
			MGBILBPFPJF.IOCIJGEPBOH(EOMBDKLICDK, ref IALKPOACAAB);
			if (!DOMIABMKFMJ.Equals(IALKPOACAAB))
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(580051));
			}
		}
		BLNADMDHGNK();
	}

	private void KIBKHEBIFGA(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= BLOJFOIGHCI.Count - 1)
		{
			return;
		}
		foreach (OCDJEIINMPC item in BLOJFOIGHCI)
		{
			item.GHFBIPNAGJM(NGADOECMJMP: false);
		}
		BLOJFOIGHCI.get_Item(JFDBEBMJNEE).AMMAPGNPHCK(HOIFFIIGKMB: true);
		if (BLOJFOIGHCI.get_Item(BLOJFOIGHCI.Count - 1).CPBCCELOMJJ == null)
		{
			BLOJFOIGHCI.get_Item(BLOJFOIGHCI.Count - 1).MEEDMDMIPFM.gameObject.SetActive(value: false);
		}
	}

	private bool KEFOOCDNAPN()
	{
		if (LALPKBAFPDG > 0)
		{
			if (DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(LALPKBAFPDG - 1, out var GBBGJIHLGHK))
			{
				JABKANNGELA jABKANNGELA = GBBGJIHLGHK.DEHPDKDDMCN(AJOLKBDEEKI);
				if (jABKANNGELA == null)
				{
					return true;
				}
				if (jABKANNGELA.GCIOIBPMONH == null)
				{
					if (IALKPOACAAB.DPLHANJFICF())
					{
						return false;
					}
					return true;
				}
				return !jABKANNGELA.GCIOIBPMONH.Equals(IALKPOACAAB);
			}
			return true;
		}
		return DDEJHIAABPM;
	}

	[CompilerGenerated]
	private void KFJEGCBCHFI(object PDHMIFOADMN)
	{
		ACKAIHEOOLB();
	}

	private OCDJEIINMPC HECIANNKDEB()
	{
		Transform transform = ACFOOMJELMJ.JBJILGPFMHJ();
		transform.SetParent(ACFOOMJELMJ.transform.parent);
		transform.SetParent(ACFOOMJELMJ.transform);
		OCDJEIINMPC oCDJEIINMPC = new OCDJEIINMPC(transform);
		oCDJEIINMPC.BNKJMKFDEGF(this);
		oCDJEIINMPC.GHFBIPNAGJM(HECAJNOJPKK, HECAJNOJPKK);
		return oCDJEIINMPC;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		POCPEMLBGHD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Avatar");
		JEFNCPAIKOK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Grade");
		ABMIGLKKMNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TeamNum");
		COJMADMIAJD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Head");
		EGCEHEHMGBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Team_Gun");
		NIINBJMADEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AiName");
		JNLLLNMNPDL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Talent");
		INHOIBPJGND = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_MoveSetting");
		OKPGECNPJCN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_StrategySetting");
		ECJJMIACKLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Title");
		CNEMNLLFAKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Total");
		GNDFPJKMCKC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Delete");
		FDEGBJKPLBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Column");
		DDGBGKIILFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextOnce");
		ACFOOMJELMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Preset");
		EKGLKGCCDKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DropListSkill");
		OOOBJGHAEEI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_DropList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reset");
		GELMJBIIPIG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Share");
		KNGFHHPBIAI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Try");
		FEMLMBNDBHM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Save");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		OLKEAEBLMEL = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Preset");
		GCNHHMAAOCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Share");
		OILFGNLNBNN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CloseShare");
		NEHDPHGEGEJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Share");
		KHPCCBNGJIB = EBPOFLJGDIC.GMBACJEEACH<DraggableList>("mDragList");
		IOFEPMGCNLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ShareLayout");
		MHCJHJCFFML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ShareButton");
		MJJFIFEMOPC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Edit");
		DEEJPFFHCOL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Import");
		IGFEIKOHBKA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Clear");
		FPJMHHCLHBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Revert");
		ADFNIPLEEIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sync");
		LAIGNKKEJBG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sync");
		HHHBPBFPKKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SyncMark");
		EBMABENFDGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ResetDisable");
	}

	private void ABCBFHEILBC(List<int> IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null || IEELGIJIDAL.Count == 0)
		{
			return;
		}
		NHEKPBLPFAF();
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (int item in IEELGIJIDAL)
		{
			dictionary.Add(item, value: false);
		}
		uint num = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(AJOLKBDEEKI).NDIEBIFMBNP;
		for (int i = 0; i < IEELGIJIDAL.Count; i++)
		{
			int num2 = IEELGIJIDAL.get_Item(i);
			if (num2 == 0)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AJOLKBDEEKI);
				IICHMKNFKGC LHLNGPHLMOB = IALKPOACAAB.Clone();
				int pAPJDGEPNMB = OHOICGOMPIE.CECDBGDAFON();
				INBNOJIFGML(LHLNGPHLMOB, eOICOPLMKAL.DHANAGEHHOM.HEBPKOOKFJM, pAPJDGEPNMB);
				if (IBLBJPFJJNB)
				{
					List<uint> list = new List<uint>(3);
					for (int j = 0; j < 3; j++)
					{
						if (!FCAMLEFIAAP.Contains(JKBGKGOIKGN.get_Item(j)))
						{
							list.Add(0u);
						}
						else
						{
							list.Add(JKBGKGOIKGN.get_Item(j));
						}
					}
					List<uint> list2 = new List<uint>(3);
					for (int k = 3; k < 6; k++)
					{
						if (k < JKBGKGOIKGN.Count && list2.Count < num)
						{
							if (!FCAMLEFIAAP.Contains(JKBGKGOIKGN.get_Item(k)))
							{
								list2.Add(0u);
							}
							else
							{
								list2.Add(JKBGKGOIKGN.get_Item(k));
							}
						}
					}
					MGBILBPFPJF.NJLLILHGBCI(AJOLKBDEEKI, list, list2);
					MGBILBPFPJF.IOCIJGEPBOH(AJOLKBDEEKI, MIPEKACMKLM, list, list2, ref LHLNGPHLMOB);
				}
				else
				{
					MGBILBPFPJF.IOCIJGEPBOH(eOICOPLMKAL, ref LHLNGPHLMOB);
				}
				HBLJAGDDLHN(num2, LHLNGPHLMOB, dictionary);
			}
			else
			{
				if (!DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(num2 - 1, out var GBBGJIHLGHK))
				{
					continue;
				}
				JABKANNGELA jABKANNGELA = GBBGJIHLGHK.DEHPDKDDMCN(AJOLKBDEEKI);
				IICHMKNFKGC LHLNGPHLMOB2 = IALKPOACAAB.Clone();
				int pAPJDGEPNMB2 = OHOICGOMPIE.CECDBGDAFON();
				INBNOJIFGML(LHLNGPHLMOB2, jABKANNGELA.GCIOIBPMONH, pAPJDGEPNMB2);
				if (IBLBJPFJJNB)
				{
					List<uint> list3 = new List<uint>(3);
					for (int l = 0; l < 3; l++)
					{
						if (!FCAMLEFIAAP.Contains(JKBGKGOIKGN.get_Item(l)))
						{
							list3.Add(0u);
						}
						else
						{
							list3.Add(JKBGKGOIKGN.get_Item(l));
						}
					}
					List<uint> list4 = new List<uint>(3);
					for (int m = 3; m < 6; m++)
					{
						if (m < JKBGKGOIKGN.Count && list4.Count < num)
						{
							if (!FCAMLEFIAAP.Contains(JKBGKGOIKGN.get_Item(m)))
							{
								list4.Add(0u);
							}
							else
							{
								list4.Add(JKBGKGOIKGN.get_Item(m));
							}
						}
					}
					DMAIBPDOCDD.PLFEPCEOJHB.OADIIBEAHME((uint)num2, AJOLKBDEEKI, list3, list4, LHLNGPHLMOB2, (int code) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							((int[])/*Error near IL_0014: Stack underflow*/)[/*Error near IL_0014: Stack underflow*/] = (int)/*Error near IL_0014: Stack underflow*/;
							if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							_ = 2;
							/*Error: End of method reached without returning.*/;
						}
						/*Error near IL_0002: Not a type handle*/;
					});
				}
				else
				{
					MGBILBPFPJF.IOCIJGEPBOH(jABKANNGELA, MIPEKACMKLM, ref LHLNGPHLMOB2);
					HBLJAGDDLHN(num2, LHLNGPHLMOB2, dictionary);
				}
			}
		}
	}

	[CompilerGenerated]
	private void PPGPOALJOMN(int JFDBEBMJNEE, EJLEAEDAMNJ.COMLNNHHBFH DMLAAAJAFLL)
	{
		EKGLKGCCDKG.gameObject.SetActive(value: false);
		AEIPOPIBEAC();
		FKHCAEOLGDE();
		OLKEAEBLMEL.enabled = true;
	}

	private void FMDGNLGGOOD()
	{
		uint num = IALKPOACAAB.GDDIBLBPLFH();
		if (!IALKPOACAAB.EOGOGNBFFAG.TryGetValue(num, out var value))
		{
			value = new KBKDCPKCMCA();
			IALKPOACAAB.EOGOGNBFFAG.Add(num, value);
		}
		if (value.PCADMFCELAG.Count >= MGKJBAIGJHB)
		{
			return;
		}
		uint num2 = 0u;
		if (num == 2)
		{
			foreach (uint item in OKNBKPDJOFG)
			{
				bool flag = false;
				foreach (OCDJEIINMPC item2 in BLOJFOIGHCI)
				{
					if (item2.CPBCCELOMJJ != null && MGBILBPFPJF.BOEJKPDMCBH(item2.CPBCCELOMJJ) == item)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					num2 = item;
					break;
				}
			}
			if (num2 == 0)
			{
				PDOCNHDPILG.LMNJKPJOPIG(580076);
				return;
			}
		}
		MLMMPABNOGP mLMMPABNOGP = new MLMMPABNOGP();
		mLMMPABNOGP.KJGEAFMDCND(num2);
		value.PCADMFCELAG.Add(mLMMPABNOGP);
		if (value.PCADMFCELAG.Count == MGKJBAIGJHB)
		{
			int index = value.PCADMFCELAG.Count - 1;
			BLOJFOIGHCI.get_Item(index).FEFCMDCNIAL(mLMMPABNOGP);
			BLOJFOIGHCI.get_Item(index).GJKPLLHAHEJ(num == 3);
		}
		else
		{
			int index2 = value.PCADMFCELAG.Count - 1;
			OCDJEIINMPC oCDJEIINMPC = HECIANNKDEB();
			oCDJEIINMPC.FEFCMDCNIAL(mLMMPABNOGP);
			BLOJFOIGHCI.Insert(index2, oCDJEIINMPC);
			BLOJFOIGHCI.get_Item(index2).GJKPLLHAHEJ(num == 3);
		}
		int count = value.PCADMFCELAG.Count;
		CNEMNLLFAKK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(580004), count, MGKJBAIGJHB);
		FMDKIDIMFGP();
		if (OLKEAEBLMEL.content.rect.height > OLKEAEBLMEL.viewport.rect.height)
		{
			OLKEAEBLMEL.JICNEMENKGI(BLOJFOIGHCI.Count - 1);
		}
		FKHCAEOLGDE();
	}

	[CompilerGenerated]
	private void DLBOKBPGDIK()
	{
		EKGLKGCCDKG.gameObject.SetActive(value: false);
		OLKEAEBLMEL.enabled = true;
	}

	private void DOACLDNAAAH(int JOCLPKEJGPM, OCDJEIINMPC OIAPNLFMIFI, RectTransform OFMMBJAKPIN)
	{
		OLKEAEBLMEL.enabled = false;
		EKGLKGCCDKG.gameObject.SetActive(value: true);
		EKGLKGCCDKG.transform.position = NAODLGLEHOO(OFMMBJAKPIN, EKGLKGCCDKG);
		EKGLKGCCDKG.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, OFMMBJAKPIN.rect.width);
		EKGLKGCCDKG.GetComponent<UIBlockHepler>().BLOGKOGNDJM();
		LPLFDGLCGDG.CNNBAPFIFGD(OIAPNLFMIFI);
		LPLFDGLCGDG.CMDMJLALOIG(JOCLPKEJGPM);
	}
}
