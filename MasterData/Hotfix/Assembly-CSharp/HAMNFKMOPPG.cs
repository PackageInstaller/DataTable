using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Cutscene;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class HAMNFKMOPPG : Singleton<HAMNFKMOPPG>
{
	public class NHKCFHDBCCO
	{
		public string MOLMKCBPIAH;

		public CutsceneInstance NALIBHNDABD;

		public IBNMKMMAJFP DMLAAAJAFLL;

		public bool BCMGGBMLAEM;

		public bool GFCMLEFHKGG;

		public NHKCFHDBCCO()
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
	private sealed class OPFCEABBJHF
	{
		public HAMNFKMOPPG _003C_003E4__this;

		public string CutSceneName;

		public long triggerRoleId;

		public Action<bool, uint> onCompleted;

		public bool DontHideModel;

		public bool IsSendGodCameraMsg;

		public bool EndWithOutMask;

		public float EndingMaskTime;

		public bool StartWithOutMask;

		public bool OngoingAutoCamera;

		internal void CAAHONBDGLI()
		{
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(_003C_003E4__this.MDAEMGHOEGA(CutSceneName, triggerRoleId, onCompleted, DontHideModel, !_003C_003E4__this.PEGEMNDMKEJ, IsSendGodCameraMsg, EndWithOutMask, EndingMaskTime, StartWithOutMask, OngoingAutoCamera));
		}

		public OPFCEABBJHF()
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
	private sealed class FGPBHPLGECG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HAMNFKMOPPG _003C_003E4__this;

		public bool PlayMask;

		public bool StartWithOutMask;

		public string CutSceneName;

		public long triggerRoleId;

		public bool IsSendGodCameraMsg;

		public float EndingMaskTime;

		public bool EndWithOutMask;

		public bool DontHideModel;

		public bool OngoingAutoCamera;

		public Action<bool, uint> onCompleted;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ <= checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ <= checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FGPBHPLGECG(int _003C_003E1__state)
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
			HAMNFKMOPPG hAMNFKMOPPG = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				hAMNFKMOPPG.JCPGHGEJHJD = Singleton<OGNDAJIEOHA>.Instance.AJMJMLOJEIL;
				Singleton<MessageSystemEx>.Instance.SendMessage(101031u, true, false);
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
				Singleton<MessageSystemEx>.Instance.SendMessage(301060u, CBFJLDCOAAM.AllClose);
				Singleton<BACPBJAAMDE>.Instance.CHOPFINCLFN(ECACABAAFDJ: false);
				Singleton<BACPBJAAMDE>.Instance.NKOJEOLPDAG(ECACABAAFDJ: false);
				Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default | KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				Singleton<GHGCBIIEHFO>.Instance.EKPPLAFCKAO();
				BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
				bACPBJAAMDE.IPKFIHBCGGK();
				bACPBJAAMDE.BDPEEKGNCAP();
				bACPBJAAMDE.KGLBMNBHBCE();
				bACPBJAAMDE.FOCODIFONDK();
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.FAGLKBMDNPK();
				Singleton<MessageSystemEx>.Instance.SendMessage(101208u, false);
				if (PlayMask && !StartWithOutMask)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(101158u, null);
					_003C_003E2__current = new WaitForSeconds(0.1f);
					_003C_003E1__state = 1;
					return true;
				}
				hAMNFKMOPPG.PEGEMNDMKEJ = false;
				goto IL_0139;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_0139;
			case 2:
				{
					_003C_003E1__state = -1;
					if (hAMNFKMOPPG.ONNLPJKFFID.TryGetValue(CutSceneName, out hAMNFKMOPPG.HELNGEHAAAG))
					{
						hAMNFKMOPPG.AIMIGNCIDPM = CutSceneName;
						hAMNFKMOPPG.OIFHJCBGEOI = true;
						hAMNFKMOPPG.CKOAHMGAPFB = hAMNFKMOPPG.HELNGEHAAAG.gameObject;
						hAMNFKMOPPG.CKOAHMGAPFB.SetActive(value: true);
						hAMNFKMOPPG.HELNGEHAAAG.triggerRoleId = triggerRoleId;
						hAMNFKMOPPG.HELNGEHAAAG.IsSendGodCameraMsg = IsSendGodCameraMsg;
						hAMNFKMOPPG.HELNGEHAAAG.EndingMaskTime = EndingMaskTime;
						hAMNFKMOPPG.HELNGEHAAAG.EndWithOutMask = EndWithOutMask;
						hAMNFKMOPPG.HELNGEHAAAG.StartWithOutMask = StartWithOutMask;
						hAMNFKMOPPG.HELNGEHAAAG.CMNEBFLIJIB(triggerRoleId);
						hAMNFKMOPPG.HELNGEHAAAG.IsHideModel = !DontHideModel;
						hAMNFKMOPPG.HELNGEHAAAG.OngoingAutoCamera = OngoingAutoCamera;
						hAMNFKMOPPG.HELNGEHAAAG.PDNJDHNIIGA();
					}
					else
					{
						hAMNFKMOPPG.PJFELOKDHJG = null;
						foreach (NHKCFHDBCCO item in hAMNFKMOPPG.HHLKAGFJHGA)
						{
							if (CutSceneName == item.MOLMKCBPIAH)
							{
								onCompleted(arg1: false, item.DMLAAAJAFLL.IHCHOJFOAAJ);
								break;
							}
						}
					}
					return false;
				}
				IL_0139:
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 2;
				return true;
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

	public const string CCPHLGAKEMD = "SLG演出系统";

	private Dictionary<string, CutsceneInstance> ONNLPJKFFID;

	private Dictionary<int, int> HDIGBJEBLGP = new Dictionary<int, int>();

	internal Dictionary<string, GameObject> EJPAFMFDILC;

	private List<NHKCFHDBCCO> HHLKAGFJHGA;

	private List<GameObject> MPLCJDPKOEO;

	public CutsceneInstance HELNGEHAAAG;

	public GameObject CKOAHMGAPFB;

	public bool OIFHJCBGEOI;

	[CompilerGenerated]
	private bool MLHLJDJPHEM__BackingField;

	[CompilerGenerated]
	private bool IBOLFNJCFCI__BackingField;

	[CompilerGenerated]
	private bool INGKCOMKDKE__BackingField;

	private uint AHOBAKNIHCM;

	private int PNOEHJKMNOM;

	public readonly Dictionary<uint, LDCPJAFFEDC> JJDAJHBKBIB = new Dictionary<uint, LDCPJAFFEDC>();

	private HNOIJIAPLAD PLIAKPIMEOB;

	private HHJMIOFNAOC GGOAFPJADHM;

	private string AIMIGNCIDPM;

	private bool PEGEMNDMKEJ;

	[CompilerGenerated]
	private bool HMEKBOJNDFB__BackingField;

	private Action<bool, uint> PJFELOKDHJG;

	private Action CGENNHLOEEE;

	private DOIAAKIFOEE.JEIFNAKHAIM JCPGHGEJHJD;

	public ICinemachineCamera CAHFFNMEBAL => Singleton<KOOODOBOGBA>.Instance.IDIFDAKBCOE.GetComponent<CinemachineBrain>().ActiveVirtualCamera;

	public bool HAFOCBAPGPP
	{
		[CompilerGenerated]
		get
		{
			return MLHLJDJPHEM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLHLJDJPHEM__BackingField = value;
		}
	}

	public bool IGKOOOOOGKO
	{
		[CompilerGenerated]
		get
		{
			return IBOLFNJCFCI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IBOLFNJCFCI__BackingField = value;
		}
	}

	public bool FHKFOGFLDEF
	{
		[CompilerGenerated]
		get
		{
			return INGKCOMKDKE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			INGKCOMKDKE__BackingField = value;
		}
	}

	public bool DLHFBFMFEAJ
	{
		[CompilerGenerated]
		get
		{
			return HMEKBOJNDFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HMEKBOJNDFB__BackingField = value;
		}
	}

	public void OHNAEMJJBBO()
	{
		JJDAJHBKBIB?.Clear();
	}

	private void HGKDEPBCLHA(HHJMIOFNAOC GGOAFPJADHM, bool LHENFEFLINE)
	{
		int num = 17;
		int num2 = 0;
		int num3 = 35;
		if (GGOAFPJADHM == null || GGOAFPJADHM.LKBKJBOPILJ == null || GGOAFPJADHM.LKBKJBOPILJ.Count == 0)
		{
			return;
		}
		foreach (uint item in GGOAFPJADHM.LKBKJBOPILJ)
		{
			DFMGILOAGGB dataById = LKPKEOCIFAI.BCCJLOJOKFF.GetDataById(item);
			bool flag = false;
			if (dataById.OLGDGFKCDHD == (FDJIFDAOHGP)num)
			{
				IGKOOOOOGKO = true;
				FHKFOGFLDEF = true;
				foreach (uint item2 in dataById.JPNKHDOIHPA)
				{
					IBNMKMMAJFP dataById2 = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(item2);
					if (dataById2.OLGDGFKCDHD == (EDJAKPLCBOF)num3)
					{
						PEGEMNDMKEJ = true;
						AHOBAKNIHCM = dataById2.IHCHOJFOAAJ;
						if (!LHENFEFLINE)
						{
							Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f);
						}
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (dataById.OLGDGFKCDHD != (FDJIFDAOHGP)num2)
			{
				continue;
			}
			foreach (uint item3 in dataById.JPNKHDOIHPA)
			{
				IBNMKMMAJFP dataById3 = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(item3);
				if (dataById3.OLGDGFKCDHD == (EDJAKPLCBOF)num3)
				{
					FHKFOGFLDEF = true;
					PEGEMNDMKEJ = true;
					AHOBAKNIHCM = dataById3.IHCHOJFOAAJ;
					if (!LHENFEFLINE)
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f);
					}
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		foreach (uint item4 in GGOAFPJADHM.JPNKHDOIHPA)
		{
			IBNMKMMAJFP dataById4 = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(item4);
			if (dataById4.OLGDGFKCDHD == (EDJAKPLCBOF)num3)
			{
				HAFOCBAPGPP = true;
				NHKCFHDBCCO nHKCFHDBCCO = new NHKCFHDBCCO();
				string[] array = dataById4.FJOHFBDLKDH.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				nHKCFHDBCCO.MOLMKCBPIAH = array[0];
				nHKCFHDBCCO.BCMGGBMLAEM = bool.Parse(array[1]);
				nHKCFHDBCCO.GFCMLEFHKGG = bool.Parse(array[2]);
				nHKCFHDBCCO.DMLAAAJAFLL = dataById4;
				HHLKAGFJHGA.Add(nHKCFHDBCCO);
			}
		}
	}

	internal void MANJPILIKAE(bool KLEKEKBHFIK)
	{
		PEGEMNDMKEJ = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(101159u, KLEKEKBHFIK);
	}

	private void BIOGEHIOCKL()
	{
		if (PLIAKPIMEOB != null)
		{
			if (EIDNMJOFNFF.FLICFJHGNAP(PLIAKPIMEOB) && PLIAKPIMEOB.LOCIMMIMIMO > 0)
			{
				CGBMGEDJEOK.PEFGABHKBJH(PLIAKPIMEOB.LOCIMMIMIMO);
			}
			else
			{
				CGBMGEDJEOK.PEFGABHKBJH(PLIAKPIMEOB.LNJDKNAAIAJ);
			}
		}
	}

	private void BHEFHIJIBMB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LoggerHelper.Info($"[CutScene] OnClickSkip Frame:{Time.frameCount}");
		HELNGEHAAAG.NKGMJBHOBEK();
	}

	public void MOFOHEMNGDK(Action JJKNCOLEFOO, string MKMJAPILNJF, bool GFCMLEFHKGG)
	{
		CGENNHLOEEE = JJKNCOLEFOO;
		CutsceneInstance value;
		if (!GFCMLEFHKGG)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG >= 1)
			{
				JJKNCOLEFOO();
				CGENNHLOEEE = null;
			}
		}
		else if (ONNLPJKFFID.TryGetValue(MKMJAPILNJF, out value))
		{
			value.ODEFBMDNPBH();
		}
		else
		{
			JJKNCOLEFOO();
			CGENNHLOEEE = null;
		}
	}

	public void DHMBKPNGEHM()
	{
		CGENNHLOEEE?.Invoke();
		CGENNHLOEEE = null;
	}

	[IteratorStateMachine(typeof(FGPBHPLGECG))]
	private IEnumerator MDAEMGHOEGA(string BHMNOHEOKMM, long OBMLOGGKEBB, Action<bool, uint> HNLPNIFPNNG, bool LNKBKEHFAHO, bool POOOFIDLMGJ, bool KHJEINPEGJK, bool IKCIOEFDNEC, float GFHOBGIGHBO, bool HMPLINDPJBO, bool JDIGLONJIOA)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FGPBHPLGECG(0)
		{
			_003C_003E4__this = this,
			CutSceneName = BHMNOHEOKMM,
			triggerRoleId = OBMLOGGKEBB,
			onCompleted = HNLPNIFPNNG,
			DontHideModel = LNKBKEHFAHO,
			PlayMask = POOOFIDLMGJ,
			IsSendGodCameraMsg = KHJEINPEGJK,
			EndWithOutMask = IKCIOEFDNEC,
			EndingMaskTime = GFHOBGIGHBO,
			StartWithOutMask = HMPLINDPJBO,
			OngoingAutoCamera = JDIGLONJIOA
		};
	}

	public void ONOFPFEGHME(int MGHIEECMJPG)
	{
		HDIGBJEBLGP.set_Item(MGHIEECMJPG, Time.frameCount);
	}

	public void EPODNGHPOEF(string LOFOELMBDBM)
	{
	}

	public bool NJNBKJMCIPE(int MGHIEECMJPG)
	{
		if (HDIGBJEBLGP.TryGetValue(MGHIEECMJPG, out var value))
		{
			return value == Time.frameCount;
		}
		return false;
	}

	internal void HDINCKNIEAC()
	{
		foreach (NHKCFHDBCCO item in HHLKAGFJHGA)
		{
			if (AIMIGNCIDPM == item.MOLMKCBPIAH)
			{
				PJFELOKDHJG(arg1: true, item.DMLAAAJAFLL.IHCHOJFOAAJ);
				break;
			}
		}
		AIMIGNCIDPM = "";
		PJFELOKDHJG = null;
		CKOAHMGAPFB.SetActive(value: false);
		OIFHJCBGEOI = false;
		HELNGEHAAAG = null;
		CKOAHMGAPFB = null;
		Transform transform = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BOANEGHBOGO;
		if (transform.gameObject?.transform != null)
		{
			transform.gameObject.transform.position = new Vector3(0f, 0f, 0f);
		}
		Singleton<OGNDAJIEOHA>.Instance.FAGJOOGJMAL = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(101052u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(101031u, true, true);
		Singleton<MessageSystemEx>.Instance.SendMessage(301060u, CBFJLDCOAAM.AllOpen);
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default | KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<MessageSystemEx>.Instance.SendMessage(101208u, DOIAAKIFOEE.NMCKCGOLLLK);
		Singleton<BACPBJAAMDE>.Instance.CHOPFINCLFN(ECACABAAFDJ: true);
		Singleton<BACPBJAAMDE>.Instance.NKOJEOLPDAG(ECACABAAFDJ: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(101193u, JCPGHGEJHJD);
		Singleton<BACPBJAAMDE>.Instance.JFPODIIIECH();
		BIOGEHIOCKL();
	}

	public void FCAAAPAOMJB(LDCPJAFFEDC LJPHGCBEBND)
	{
		if (JJDAJHBKBIB.ContainsKey(LJPHGCBEBND.BMIIGAFHLBN))
		{
			JJDAJHBKBIB.Remove(LJPHGCBEBND.BMIIGAFHLBN);
		}
		JJDAJHBKBIB.Add(LJPHGCBEBND.BMIIGAFHLBN, LJPHGCBEBND);
	}

	internal void AHFMGLIMOEO(bool KLEKEKBHFIK)
	{
		PEGEMNDMKEJ = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(101158u, KLEKEKBHFIK);
	}

	public void IBHIFLPIEPG()
	{
		PNOEHJKMNOM--;
		if (PNOEHJKMNOM <= 0)
		{
			DLHFBFMFEAJ = true;
		}
	}

	public void GCOIBHGFMOC()
	{
		HAFOCBAPGPP = false;
		OIFHJCBGEOI = false;
		IGKOOOOOGKO = false;
		FHKFOGFLDEF = false;
		ONNLPJKFFID?.Clear();
		HHLKAGFJHGA?.Clear();
		PLIAKPIMEOB = null;
		GGOAFPJADHM = null;
		PNOEHJKMNOM = 0;
		PJFELOKDHJG = null;
		CGENNHLOEEE = null;
		JJDAJHBKBIB?.Clear();
		if (MPLCJDPKOEO != null)
		{
			foreach (GameObject item in MPLCJDPKOEO)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		if (PEGEMNDMKEJ)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f);
			PEGEMNDMKEJ = false;
		}
		if (EJPAFMFDILC != null)
		{
			foreach (KeyValuePair<string, GameObject> item2 in EJPAFMFDILC)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2.Value);
			}
		}
		MPLCJDPKOEO?.Clear();
		EJPAFMFDILC?.Clear();
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(43, KOOODOBOGBA.OFPKOLFGBEM.CutScene))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICutScenePanel, KOOODOBOGBA.OFPKOLFGBEM.CutScene, KOIOGLNOFPH: true);
		}
		JCPGHGEJHJD = DOIAAKIFOEE.JEIFNAKHAIM.Normal;
		HDIGBJEBLGP.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(101157u, CEAPMKEBDPI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101161u, BHEFHIJIBMB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101191u, BMHMPPNNJOB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101192u, HJLNCALALMB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101135u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101156u, FHJBAPHIEOA);
	}

	private void BMHMPPNNJOB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HELNGEHAAAG.LDMECGJELCA();
	}

	private void HJLNCALALMB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HELNGEHAAAG.GBEFJFIPPFH();
	}

	internal void JBPKICDMIDM(bool IGFDKGHPMNP)
	{
		if (PLIAKPIMEOB != null)
		{
			FOKCCLPGLAJ fOKCCLPGLAJ = new FOKCCLPGLAJ(PLIAKPIMEOB.IHCHOJFOAAJ, PLIAKPIMEOB.PAPJDGEPNMB, AIMIGNCIDPM, IGFDKGHPMNP, 1u);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageTimelineLog, null, fOKCCLPGLAJ);
		}
	}

	private void FHJBAPHIEOA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JJDAJHBKBIB.Clear();
	}

	public void LPGHBBNLIFA(HNOIJIAPLAD PLIAKPIMEOB, bool LHENFEFLINE)
	{
		this.PLIAKPIMEOB = PLIAKPIMEOB;
		GGOAFPJADHM = HOMJKCMHFCE.JPIBJONFMDH(PLIAKPIMEOB.DABMILPHGHA);
		HHLKAGFJHGA = new List<NHKCFHDBCCO>();
		MPLCJDPKOEO = new List<GameObject>();
		EJPAFMFDILC = new Dictionary<string, GameObject>();
		ONNLPJKFFID = new Dictionary<string, CutsceneInstance>();
		JCPGHGEJHJD = DOIAAKIFOEE.JEIFNAKHAIM.Normal;
		HGKDEPBCLHA(GGOAFPJADHM, LHENFEFLINE);
		Singleton<MessageSystemEx>.Instance.AddListener(101157u, CEAPMKEBDPI);
		Singleton<MessageSystemEx>.Instance.AddListener(101161u, BHEFHIJIBMB);
		Singleton<MessageSystemEx>.Instance.AddListener(101191u, BMHMPPNNJOB);
		Singleton<MessageSystemEx>.Instance.AddListener(101192u, HJLNCALALMB);
		Singleton<MessageSystemEx>.Instance.AddListener(101135u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.AddListener(101156u, FHJBAPHIEOA);
	}

	public bool NPCKGKIPJEJ()
	{
		if (PLIAKPIMEOB == null)
		{
			return false;
		}
		return HHLKAGFJHGA.Count > 0;
	}

	private void CEAPMKEBDPI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		OPFCEABBJHF CS_0024_003C_003E8__locals33 = new OPFCEABBJHF();
		CS_0024_003C_003E8__locals33._003C_003E4__this = this;
		CS_0024_003C_003E8__locals33.CutSceneName = (string)IHIJNGMLPPK.PGLIFEADPLM;
		CS_0024_003C_003E8__locals33.onCompleted = (Action<bool, uint>)IHIJNGMLPPK.NGKDJOAJPGD;
		bool flag = (bool)IHIJNGMLPPK.JOKJKBCBJAG("PlayAfterFinsh");
		CS_0024_003C_003E8__locals33.triggerRoleId = (long)IHIJNGMLPPK.JOKJKBCBJAG("TriggerRoleId");
		CS_0024_003C_003E8__locals33.DontHideModel = (bool)IHIJNGMLPPK.JOKJKBCBJAG("m_DontHideModel");
		CS_0024_003C_003E8__locals33.IsSendGodCameraMsg = (bool)IHIJNGMLPPK.JOKJKBCBJAG("IsSendGodCameraMsg");
		CS_0024_003C_003E8__locals33.EndWithOutMask = (bool)IHIJNGMLPPK.JOKJKBCBJAG("EndWithOutMask");
		CS_0024_003C_003E8__locals33.EndingMaskTime = (float)IHIJNGMLPPK.JOKJKBCBJAG("EndingMaskTime");
		CS_0024_003C_003E8__locals33.StartWithOutMask = (bool)IHIJNGMLPPK.JOKJKBCBJAG("StartWithOutMask");
		CS_0024_003C_003E8__locals33.OngoingAutoCamera = (bool)IHIJNGMLPPK.JOKJKBCBJAG("OngoingAutoCamera");
		PJFELOKDHJG = CS_0024_003C_003E8__locals33.onCompleted;
		if (!flag)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG >= 1)
			{
				PJFELOKDHJG = null;
				if (PEGEMNDMKEJ)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
				}
				if (OIFHJCBGEOI)
				{
					OIFHJCBGEOI = false;
				}
				foreach (NHKCFHDBCCO item in HHLKAGFJHGA)
				{
					if (CS_0024_003C_003E8__locals33.CutSceneName == item.MOLMKCBPIAH)
					{
						CS_0024_003C_003E8__locals33.onCompleted(arg1: true, item.DMLAAAJAFLL.IHCHOJFOAAJ);
						break;
					}
				}
				if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(43, KOOODOBOGBA.OFPKOLFGBEM.CutScene))
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICutScenePanel, KOOODOBOGBA.OFPKOLFGBEM.CutScene, KOIOGLNOFPH: true);
				}
				return;
			}
		}
		Singleton<KOOODOBOGBA>.Instance.GHGKDHJCBGK(NMBFAHLNFFF: true);
		if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(43, KOOODOBOGBA.OFPKOLFGBEM.CutScene))
		{
			Singleton<KOOODOBOGBA>.Instance.DHNPNKKOGKK(LODPNJFOIBN.UICutScenePanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.CutScene, () =>
			{
				Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(CS_0024_003C_003E8__locals33._003C_003E4__this.MDAEMGHOEGA(CS_0024_003C_003E8__locals33.CutSceneName, CS_0024_003C_003E8__locals33.triggerRoleId, CS_0024_003C_003E8__locals33.onCompleted, CS_0024_003C_003E8__locals33.DontHideModel, !CS_0024_003C_003E8__locals33._003C_003E4__this.PEGEMNDMKEJ, CS_0024_003C_003E8__locals33.IsSendGodCameraMsg, CS_0024_003C_003E8__locals33.EndWithOutMask, CS_0024_003C_003E8__locals33.EndingMaskTime, CS_0024_003C_003E8__locals33.StartWithOutMask, CS_0024_003C_003E8__locals33.OngoingAutoCamera));
			});
		}
		else
		{
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(MDAEMGHOEGA(CS_0024_003C_003E8__locals33.CutSceneName, CS_0024_003C_003E8__locals33.triggerRoleId, CS_0024_003C_003E8__locals33.onCompleted, CS_0024_003C_003E8__locals33.DontHideModel, !PEGEMNDMKEJ, CS_0024_003C_003E8__locals33.IsSendGodCameraMsg, CS_0024_003C_003E8__locals33.EndWithOutMask, CS_0024_003C_003E8__locals33.EndingMaskTime, CS_0024_003C_003E8__locals33.StartWithOutMask, CS_0024_003C_003E8__locals33.OngoingAutoCamera));
		}
	}

	public void NJLFAPLAEGL()
	{
		if (!NPCKGKIPJEJ())
		{
			DLHFBFMFEAJ = true;
			return;
		}
		DLHFBFMFEAJ = false;
		foreach (NHKCFHDBCCO item in HHLKAGFJHGA)
		{
			if (EJPAFMFDILC.ContainsKey(item.MOLMKCBPIAH) || ONNLPJKFFID.ContainsKey(item.MOLMKCBPIAH))
			{
				continue;
			}
			if (!item.GFCMLEFHKGG)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
				if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG >= 1)
				{
					continue;
				}
			}
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.PDFJOBIILAE(item.MOLMKCBPIAH);
			if (gameObject == null)
			{
				UnityEngine.Debug.LogError(item.MOLMKCBPIAH + ".prefab 当前资源不存在 ，请检查资源是否为最新");
				continue;
			}
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
			if (gameObject2 != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
			{
				gameObject2.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
			}
			CutsceneInstance component = gameObject2.GetComponent<CutsceneInstance>();
			component.isCanSkip = item.BCMGGBMLAEM;
			component.m_Owner = this;
			component.CutSceneName = item.MOLMKCBPIAH;
			gameObject2.SetActive(value: false);
			PNOEHJKMNOM++;
			EJPAFMFDILC.Add(item.MOLMKCBPIAH, gameObject);
			MPLCJDPKOEO.Add(gameObject2);
			ONNLPJKFFID.Add(item.MOLMKCBPIAH, component);
			if (item.DMLAAAJAFLL.IHCHOJFOAAJ == AHOBAKNIHCM)
			{
				component.LAMIKPIEFEE();
			}
			else
			{
				component.LPGHBBNLIFA();
			}
			component.EBGPJAPNDEC();
		}
		if (PNOEHJKMNOM <= 0)
		{
			DLHFBFMFEAJ = true;
		}
	}

	public LIHKKCJNFNI MHEANADOCDM(int IHCHOJFOAAJ)
	{
		return HELNGEHAAAG?.FHFEHEKBHML(IHCHOJFOAAJ);
	}
}
