using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UniRx;
using UnityEngine;

public class WeaponShowRoomObjManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class OBPJDNAEDPN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WeaponShowRoomObjManager _003C_003E4__this;

		public RepeatedField<ulong> controlRoomExhibitions;

		public bool showEffect;

		public bool isLobbyWeaponShow;

		private int _003Cindex_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE1*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE1*/;
			}
		}

		[DebuggerHidden]
		public OBPJDNAEDPN(int _003C_003E1__state)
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
			WeaponShowRoomObjManager weaponShowRoomObjManager = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_00a2;
			}
			_003C_003E1__state = -1;
			weaponShowRoomObjManager.LCGMMCEOHKG();
			_003Cindex_003E5__2 = 0;
			goto IL_00b4;
			IL_00a2:
			_003Cindex_003E5__2++;
			goto IL_00b4;
			IL_00b4:
			if (_003Cindex_003E5__2 < controlRoomExhibitions.Count)
			{
				ulong num2 = controlRoomExhibitions[_003Cindex_003E5__2];
				if (num2 != 0L)
				{
					CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(num2);
					if (cCLIEPEBJPB != null)
					{
						weaponShowRoomObjManager.IIBAJBCPIOH(_003Cindex_003E5__2, cCLIEPEBJPB.HGMCBKNLAEM, cCLIEPEBJPB.ANDKGHBJPCN, cCLIEPEBJPB.IHCHOJFOAAJ, showEffect, isLobbyWeaponShow);
					}
					_003C_003E2__current = new WaitForSeconds(0.1f);
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00a2;
			}
			weaponShowRoomObjManager.JJFEDOMPMLM = null;
			return false;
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
	private sealed class LOCODAIPODA
	{
		public BKHADHNCDGC weaponShowRoomGameObject;

		public WeaponShowRoomObjManager _003C_003E4__this;

		public int index;

		public bool showEffect;

		public bool isReachMaxBreak;

		public HGMCBKNLAEM weaponConfig;

		internal void ADMGJMOODCA()
		{
			weaponShowRoomGameObject.CKJBIFNNFPL.transform.SetParent(_003C_003E4__this.OHJLKLJJAKF.get_Item(index), worldPositionStays: false);
			if (_003C_003E4__this.JLMMPAJPIDP.get_Item(index) != null)
			{
				_003C_003E4__this.JLMMPAJPIDP.get_Item(index).GCOIBHGFMOC();
			}
			_003C_003E4__this.IJHMDPLPOKG(index, JMIBAFKJDJF: false);
			_003C_003E4__this.JLMMPAJPIDP.set_Item(index, weaponShowRoomGameObject);
			_003C_003E4__this.JLMMPAJPIDP.get_Item(index).BODIFNDGEAL(HAGLNLAFGNA: true);
			if (showEffect)
			{
				_003C_003E4__this.IPKENKPOKAF.get_Item(index).AEBPGIHNDFO(HAGLNLAFGNA: true);
			}
			if (isReachMaxBreak)
			{
				EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(weaponConfig.HOHEFNPLCLH);
				_003C_003E4__this.BAJPBLFGOCG.get_Item(index).BGDEGEFKNLC((uint)dataById.LLHOLOLDGHL);
				_003C_003E4__this.BAJPBLFGOCG.get_Item(index).BODIFNDGEAL(JMIBAFKJDJF: true);
			}
			else
			{
				_003C_003E4__this.BAJPBLFGOCG.get_Item(index).BODIFNDGEAL(JMIBAFKJDJF: false);
			}
		}

		public LOCODAIPODA()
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

	public const int WeaponShowRoomMaxWeaponCount = 9;

	private GameObject MKNEBOECPAG;

	private Transform MGCFPAILPAN;

	public Transform WeaponRoot;

	private List<Transform> OHJLKLJJAKF;

	private List<EIHEBPOLKIP> IPKENKPOKAF;

	public Transform MingPaiRoot;

	private List<DMAIBOJKPIN> BAJPBLFGOCG;

	private List<BKHADHNCDGC> JLMMPAJPIDP;

	private IEnumerator JJFEDOMPMLM;

	private string BBFDKBIFACD = "WeaponShow/WeaponSel.prefab";

	private BKHADHNCDGC BHLDBNIKABI;

	private Transform FNKEPHFOAFI;

	private EIHEBPOLKIP KEPDCCKDFLB;

	private RaycastHit[] BLPLCHDGCKA = new RaycastHit[1];

	private float KOHHCBENIFO = -0.4f;

	private Camera KPADMDOFCMJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	[IteratorStateMachine(typeof(OBPJDNAEDPN))]
	private IEnumerator AJAPKMDCBPL(RepeatedField<ulong> FBJNBLHICGC, bool FJLFIANPFOD = false, bool NHGDIHHMLJG = false)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OBPJDNAEDPN(0)
		{
			_003C_003E4__this = this,
			controlRoomExhibitions = FBJNBLHICGC,
			showEffect = FJLFIANPFOD,
			isLobbyWeaponShow = NHGDIHHMLJG
		};
	}

	public void GCOIBHGFMOC()
	{
		LCGMMCEOHKG();
		BHLDBNIKABI?.GCOIBHGFMOC();
		BHLDBNIKABI = null;
	}

	public void JFBMHIMNPIM(int JFDBEBMJNEE, bool AEGBDPPNNHC)
	{
		if (IPKENKPOKAF != null && IPKENKPOKAF.Count > JFDBEBMJNEE)
		{
			IPKENKPOKAF.get_Item(JFDBEBMJNEE).OCJHPGDFPFE(AEGBDPPNNHC);
		}
	}

	public void IIBAJBCPIOH(int JFDBEBMJNEE, HGMCBKNLAEM EGPCDADEGAM, bool DDIHCFHNIDF, ulong EICKOKPLAJM = 0uL, bool FJLFIANPFOD = false, bool NHGDIHHMLJG = false)
	{
		LOCODAIPODA CS_0024_003C_003E8__locals37 = new LOCODAIPODA();
		CS_0024_003C_003E8__locals37._003C_003E4__this = this;
		CS_0024_003C_003E8__locals37.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals37.showEffect = FJLFIANPFOD;
		CS_0024_003C_003E8__locals37.isReachMaxBreak = DDIHCFHNIDF;
		CS_0024_003C_003E8__locals37.weaponConfig = EGPCDADEGAM;
		CS_0024_003C_003E8__locals37.weaponShowRoomGameObject = null;
		bool flag = true;
		if (EICKOKPLAJM != 0L)
		{
			for (int i = 0; i < JLMMPAJPIDP.Count; i++)
			{
				BKHADHNCDGC bKHADHNCDGC = JLMMPAJPIDP.get_Item(i);
				if (bKHADHNCDGC != null && bKHADHNCDGC.HOHEFNPLCLH == EICKOKPLAJM)
				{
					JLMMPAJPIDP.set_Item(i, (BKHADHNCDGC)null);
					BAJPBLFGOCG.get_Item(i).BODIFNDGEAL(JMIBAFKJDJF: false);
					CS_0024_003C_003E8__locals37.weaponShowRoomGameObject = bKHADHNCDGC;
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			CS_0024_003C_003E8__locals37.weaponShowRoomGameObject = new BKHADHNCDGC();
			CS_0024_003C_003E8__locals37.weaponShowRoomGameObject.IMAFKNMGHDK(CS_0024_003C_003E8__locals37.weaponConfig, NHGDIHHMLJG, () =>
			{
				CS_0024_003C_003E8__locals37.weaponShowRoomGameObject.CKJBIFNNFPL.transform.SetParent(CS_0024_003C_003E8__locals37._003C_003E4__this.OHJLKLJJAKF.get_Item(CS_0024_003C_003E8__locals37.index), worldPositionStays: false);
				if (CS_0024_003C_003E8__locals37._003C_003E4__this.JLMMPAJPIDP.get_Item(CS_0024_003C_003E8__locals37.index) != null)
				{
					CS_0024_003C_003E8__locals37._003C_003E4__this.JLMMPAJPIDP.get_Item(CS_0024_003C_003E8__locals37.index).GCOIBHGFMOC();
				}
				CS_0024_003C_003E8__locals37._003C_003E4__this.IJHMDPLPOKG(CS_0024_003C_003E8__locals37.index, JMIBAFKJDJF: false);
				CS_0024_003C_003E8__locals37._003C_003E4__this.JLMMPAJPIDP.set_Item(CS_0024_003C_003E8__locals37.index, CS_0024_003C_003E8__locals37.weaponShowRoomGameObject);
				CS_0024_003C_003E8__locals37._003C_003E4__this.JLMMPAJPIDP.get_Item(CS_0024_003C_003E8__locals37.index).BODIFNDGEAL(HAGLNLAFGNA: true);
				if (CS_0024_003C_003E8__locals37.showEffect)
				{
					CS_0024_003C_003E8__locals37._003C_003E4__this.IPKENKPOKAF.get_Item(CS_0024_003C_003E8__locals37.index).AEBPGIHNDFO(HAGLNLAFGNA: true);
				}
				if (CS_0024_003C_003E8__locals37.isReachMaxBreak)
				{
					EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CS_0024_003C_003E8__locals37.weaponConfig.HOHEFNPLCLH);
					CS_0024_003C_003E8__locals37._003C_003E4__this.BAJPBLFGOCG.get_Item(CS_0024_003C_003E8__locals37.index).BGDEGEFKNLC((uint)dataById.LLHOLOLDGHL);
					CS_0024_003C_003E8__locals37._003C_003E4__this.BAJPBLFGOCG.get_Item(CS_0024_003C_003E8__locals37.index).BODIFNDGEAL(JMIBAFKJDJF: true);
				}
				else
				{
					CS_0024_003C_003E8__locals37._003C_003E4__this.BAJPBLFGOCG.get_Item(CS_0024_003C_003E8__locals37.index).BODIFNDGEAL(JMIBAFKJDJF: false);
				}
			});
			CS_0024_003C_003E8__locals37.weaponShowRoomGameObject.MHOIIHCOJJF(EICKOKPLAJM);
		}
		else
		{
			CS_0024_003C_003E8__locals37.ADMGJMOODCA();
		}
	}

	public void NKAPFFHCDMG(Vector3 GPAMMKPMLML)
	{
		int num = DOHCIBHOFFI(GPAMMKPMLML);
		if (num < 0)
		{
			KEPDCCKDFLB?.JDNEABLJOJE(LFKAGEDLIID: false);
			return;
		}
		EIHEBPOLKIP eIHEBPOLKIP = null;
		if (IPKENKPOKAF != null && IPKENKPOKAF.Count > num)
		{
			eIHEBPOLKIP = IPKENKPOKAF.get_Item(num);
		}
		if (eIHEBPOLKIP != null && !eIHEBPOLKIP.Equals(KEPDCCKDFLB))
		{
			KEPDCCKDFLB?.JDNEABLJOJE(LFKAGEDLIID: false);
			KEPDCCKDFLB = eIHEBPOLKIP;
		}
		KEPDCCKDFLB?.JDNEABLJOJE(LFKAGEDLIID: true);
	}

	public void HAKELLGJHJO(RepeatedField<ulong> FBJNBLHICGC, bool FJLFIANPFOD = false, bool NHGDIHHMLJG = false)
	{
		if (JJFEDOMPMLM != null)
		{
			StopCoroutine(JJFEDOMPMLM);
		}
		JJFEDOMPMLM = AJAPKMDCBPL(FBJNBLHICGC, FJLFIANPFOD, NHGDIHHMLJG);
		MainThreadDispatcher.SendStartCoroutine(JJFEDOMPMLM);
	}

	public void JLKCLNKNGPK(GameObject GCMJDPMOHGA)
	{
		MKNEBOECPAG = GCMJDPMOHGA;
		AAIBBMNPFKM();
	}

	public void Awake()
	{
		OHJLKLJJAKF = new List<Transform>();
		IPKENKPOKAF = new List<EIHEBPOLKIP>();
		BAJPBLFGOCG = new List<DMAIBOJKPIN>();
		JLMMPAJPIDP = new List<BKHADHNCDGC>(new BKHADHNCDGC[9]);
	}

	public void APNFKIFDOAA()
	{
		RepeatedField<ulong> kIJAKJIHCGP = Singleton<JAFOLEPKFME>.Instance.KIJAKJIHCGP;
		LHMGIHOPGHN(kIJAKJIHCGP);
	}

	public BKHADHNCDGC GHCNGNDGFLC(int JFDBEBMJNEE)
	{
		if (JLMMPAJPIDP.Count > JFDBEBMJNEE && JLMMPAJPIDP.get_Item(JFDBEBMJNEE) != null)
		{
			return JLMMPAJPIDP.get_Item(JFDBEBMJNEE);
		}
		return null;
	}

	public void FNGNHNLNPNC(Vector3 OPADFCOKLIM)
	{
		if (BHLDBNIKABI != null)
		{
			BHLDBNIKABI.CKJBIFNNFPL.transform.position = OPADFCOKLIM;
			BHLDBNIKABI.AEDEJKKCFFN();
		}
	}

	private void JMLOCKDMHMD()
	{
		if (null == FNKEPHFOAFI)
		{
			Transform transform = new GameObject("[TmpObj]").transform;
			transform.SetParent(MGCFPAILPAN);
			transform.position = WeaponRoot.position - new Vector3(0f, 5f, 0f);
			Transform transform2 = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.EDOPBEOOPNE.IJNDLEDCBNI(WeaponShowRoomCameraManager.MJANEJMEDFA.Edit);
			transform.localEulerAngles = transform2.localEulerAngles + new Vector3(0f, 180f, 0f);
			FNKEPHFOAFI = transform;
		}
	}

	public void HNBBHDAONJD(RepeatedField<FAKAOGGEFPN.CGIHJFDIONO.BCMCNDKBOEL> APCGDNOKEFM)
	{
		LCGMMCEOHKG();
		for (int i = 0; i < APCGDNOKEFM.Count; i++)
		{
			FAKAOGGEFPN.CGIHJFDIONO.BCMCNDKBOEL bCMCNDKBOEL = APCGDNOKEFM[i];
			if (bCMCNDKBOEL == null || bCMCNDKBOEL.HOHEFNPLCLH == 0)
			{
				continue;
			}
			EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(bCMCNDKBOEL.HOHEFNPLCLH);
			if (dataById == null)
			{
				continue;
			}
			List<uint> list = new List<uint>();
			List<uint> list2 = new List<uint>();
			foreach (FAKAOGGEFPN.CGIHJFDIONO.BHFEGAHLDOK item in bCMCNDKBOEL.JDHPLLHFJOB)
			{
				if (item != null)
				{
					list.Add(item.HFNNJAGIJCD);
					list2.Add(item.PPELAJBDGDG);
				}
				else
				{
					list.Add(0u);
					list2.Add(0u);
				}
			}
			HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(bCMCNDKBOEL.HOHEFNPLCLH, list, list2, HOLJOACHMPG: true, bCMCNDKBOEL.PPELAJBDGDG);
			OJKBDANOAGH(i, eGPCDADEGAM, bCMCNDKBOEL.ABNCCEFKMDP >= dataById.GGCEHIGIJMO, 0uL);
		}
	}

	public void OJKBDANOAGH(int JFDBEBMJNEE, HGMCBKNLAEM EGPCDADEGAM, bool DDIHCFHNIDF, ulong EICKOKPLAJM = 0uL, bool FJLFIANPFOD = false, bool NHGDIHHMLJG = false)
	{
		BKHADHNCDGC bKHADHNCDGC = null;
		bool flag = true;
		if (EICKOKPLAJM != 0L)
		{
			for (int i = 0; i < JLMMPAJPIDP.Count; i++)
			{
				BKHADHNCDGC bKHADHNCDGC2 = JLMMPAJPIDP.get_Item(i);
				if (bKHADHNCDGC2 != null && bKHADHNCDGC2.HOHEFNPLCLH == EICKOKPLAJM)
				{
					JLMMPAJPIDP.set_Item(i, (BKHADHNCDGC)null);
					BAJPBLFGOCG.get_Item(i).BODIFNDGEAL(JMIBAFKJDJF: false);
					bKHADHNCDGC = bKHADHNCDGC2;
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			bKHADHNCDGC = new BKHADHNCDGC();
			bKHADHNCDGC.KFJFBELENCE(EGPCDADEGAM, NHGDIHHMLJG);
			bKHADHNCDGC.MHOIIHCOJJF(EICKOKPLAJM);
		}
		bKHADHNCDGC.CKJBIFNNFPL.transform.SetParent(OHJLKLJJAKF.get_Item(JFDBEBMJNEE), worldPositionStays: false);
		if (JLMMPAJPIDP.get_Item(JFDBEBMJNEE) != null)
		{
			JLMMPAJPIDP.get_Item(JFDBEBMJNEE).GCOIBHGFMOC();
		}
		IJHMDPLPOKG(JFDBEBMJNEE, JMIBAFKJDJF: false);
		JLMMPAJPIDP.set_Item(JFDBEBMJNEE, bKHADHNCDGC);
		JLMMPAJPIDP.get_Item(JFDBEBMJNEE).BODIFNDGEAL(HAGLNLAFGNA: true);
		if (FJLFIANPFOD)
		{
			IPKENKPOKAF.get_Item(JFDBEBMJNEE).AEBPGIHNDFO(HAGLNLAFGNA: true);
		}
		if (DDIHCFHNIDF)
		{
			EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EGPCDADEGAM.HOHEFNPLCLH);
			BAJPBLFGOCG.get_Item(JFDBEBMJNEE).BGDEGEFKNLC((uint)dataById.LLHOLOLDGHL);
			BAJPBLFGOCG.get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF: true);
		}
		else
		{
			BAJPBLFGOCG.get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF: false);
		}
	}

	public int DOHCIBHOFFI(Vector3 GPAMMKPMLML)
	{
		if (Physics.RaycastNonAlloc(KPADMDOFCMJ.ScreenPointToRay(GPAMMKPMLML), BLPLCHDGCKA, 100f, 1 << KBEBLHEANKM.HFBHJCMDEBI) == 0)
		{
			return -1;
		}
		RaycastHit raycastHit = BLPLCHDGCKA[0];
		for (int i = 0; i < OHJLKLJJAKF.Count; i++)
		{
			Transform transform = OHJLKLJJAKF.get_Item(i);
			if (transform.childCount >= 1)
			{
				Transform child = transform.GetChild(0);
				if (!(raycastHit.transform != child))
				{
					return i;
				}
			}
		}
		return -1;
	}

	public void LCGMMCEOHKG()
	{
		if (JLMMPAJPIDP.Count > 0)
		{
			foreach (BKHADHNCDGC item in JLMMPAJPIDP)
			{
				item?.GCOIBHGFMOC();
			}
			foreach (DMAIBOJKPIN item2 in BAJPBLFGOCG)
			{
				item2.BODIFNDGEAL(JMIBAFKJDJF: false);
			}
		}
		JLMMPAJPIDP = new List<BKHADHNCDGC>(new BKHADHNCDGC[9]);
	}

	public void LELBAINCEDC(int JFDBEBMJNEE)
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xFECB*/;
		}
		throw /*Error near IL_0051: Stack underflow*/;
	}

	public BKHADHNCDGC PNCLPLCGAAG(Vector3 GPAMMKPMLML)
	{
		int num = DOHCIBHOFFI(GPAMMKPMLML);
		if (num < 0)
		{
			return null;
		}
		if (JLMMPAJPIDP.Count <= num)
		{
			return null;
		}
		return JLMMPAJPIDP.get_Item(num);
	}

	private void AAIBBMNPFKM()
	{
		MGCFPAILPAN = MKNEBOECPAG.transform.Find("_Environment/Showroom");
		if (null == WeaponRoot)
		{
			WeaponRoot = MKNEBOECPAG.transform.Find("_Environment/Showroom/Weapon");
		}
		if (null != WeaponRoot)
		{
			for (int i = 0; i < WeaponRoot.childCount; i++)
			{
				OHJLKLJJAKF.Add(WeaponRoot.GetChild(i));
			}
			IHEFBGJGFHN();
		}
		if (null == MingPaiRoot)
		{
			MingPaiRoot = MKNEBOECPAG.transform.Find("_Environment/Showroom/MingPai");
		}
		if (null != MingPaiRoot)
		{
			for (int j = 0; j < MingPaiRoot.childCount; j++)
			{
				Transform child = MingPaiRoot.GetChild(j);
				child.localEulerAngles = WeaponRoot.localEulerAngles;
				BAJPBLFGOCG.Add(new DMAIBOJKPIN(child));
			}
		}
	}

	public void IHEFBGJGFHN()
	{
		if (null == WeaponRoot)
		{
			return;
		}
		IPKENKPOKAF = new List<EIHEBPOLKIP>();
		GameObject original = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO(BBFDKBIFACD, MOAEJIFDJCF: false);
		for (int i = 0; i < OHJLKLJJAKF.Count; i++)
		{
			Transform transform = OHJLKLJJAKF.get_Item(i);
			if (transform.childCount == 0)
			{
				EIHEBPOLKIP item = new EIHEBPOLKIP(UnityEngine.Object.Instantiate(original, transform, worldPositionStays: false).transform);
				IPKENKPOKAF.Add(item);
			}
		}
	}

	public void IHEHCKLEJGP(bool HAGLNLAFGNA)
	{
		foreach (EIHEBPOLKIP item in IPKENKPOKAF)
		{
			item.BODIFNDGEAL(HAGLNLAFGNA);
		}
	}

	private void Update()
	{
		if (JLMMPAJPIDP == null)
		{
			return;
		}
		foreach (BKHADHNCDGC item in JLMMPAJPIDP)
		{
			item?.Update();
		}
	}

	public void IJHMDPLPOKG(int JFDBEBMJNEE, bool JMIBAFKJDJF)
	{
		if (JLMMPAJPIDP.Count > JFDBEBMJNEE && JLMMPAJPIDP.get_Item(JFDBEBMJNEE) != null)
		{
			JLMMPAJPIDP.get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF);
		}
		if (BAJPBLFGOCG.get_Item(JFDBEBMJNEE) != null)
		{
			BAJPBLFGOCG.get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF);
		}
	}

	public void NPEBDAGGJGE(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		HGMCBKNLAEM hGMCBKNLAEM = new HGMCBKNLAEM(GCJKPDLBMCJ.HGMCBKNLAEM);
		bool flag = false;
		if (BHLDBNIKABI == null)
		{
			flag = true;
		}
		else if (!BHLDBNIKABI.HGMCBKNLAEM.Equals(hGMCBKNLAEM))
		{
			flag = true;
		}
		if (flag)
		{
			if (BHLDBNIKABI != null)
			{
				BHLDBNIKABI.GCOIBHGFMOC();
			}
			BHLDBNIKABI = new BKHADHNCDGC();
			BHLDBNIKABI.KFJFBELENCE(hGMCBKNLAEM, NHGDIHHMLJG: false);
			if (null == FNKEPHFOAFI)
			{
				JMLOCKDMHMD();
			}
			BHLDBNIKABI.CKJBIFNNFPL.transform.SetParent(FNKEPHFOAFI, worldPositionStays: false);
		}
		else
		{
			MKOMLGCMJCB(HAGLNLAFGNA: true);
		}
		BHLDBNIKABI.BHAFOGOABKI(HAGLNLAFGNA: true);
	}

	public void LHMGIHOPGHN(RepeatedField<ulong> FBJNBLHICGC, bool FJLFIANPFOD = false)
	{
		LCGMMCEOHKG();
		for (int i = 0; i < FBJNBLHICGC.Count; i++)
		{
			ulong num = FBJNBLHICGC[i];
			if (num != 0L)
			{
				CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(num);
				if (cCLIEPEBJPB != null)
				{
					OJKBDANOAGH(i, cCLIEPEBJPB.HGMCBKNLAEM, cCLIEPEBJPB.ANDKGHBJPCN, cCLIEPEBJPB.IHCHOJFOAAJ, FJLFIANPFOD);
				}
			}
		}
	}

	public List<ulong> HJEOJPFJABM()
	{
		List<ulong> list = new List<ulong>();
		foreach (BKHADHNCDGC item in JLMMPAJPIDP)
		{
			if (item != null)
			{
				list.Add(item.HOHEFNPLCLH);
			}
			else
			{
				list.Add(0uL);
			}
		}
		return list;
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	public BKHADHNCDGC JJEMIAOJEJL(ulong EICKOKPLAJM, out int JFDBEBMJNEE)
	{
		JFDBEBMJNEE = -1;
		if (JLMMPAJPIDP.Count <= 0)
		{
			return null;
		}
		for (int i = 0; i < JLMMPAJPIDP.Count; i++)
		{
			BKHADHNCDGC bKHADHNCDGC = JLMMPAJPIDP.get_Item(i);
			if (bKHADHNCDGC != null && bKHADHNCDGC.HOHEFNPLCLH == EICKOKPLAJM)
			{
				JFDBEBMJNEE = i;
				return bKHADHNCDGC;
			}
		}
		return null;
	}

	public void GCOIBHGFMOC(int JFDBEBMJNEE)
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xFECB*/;
		}
		throw /*Error near IL_0051: Stack underflow*/;
	}

	public void MKOMLGCMJCB(bool HAGLNLAFGNA)
	{
		if (BHLDBNIKABI != null)
		{
			BHLDBNIKABI.BODIFNDGEAL(HAGLNLAFGNA);
			if (!HAGLNLAFGNA)
			{
				BHLDBNIKABI.CKJBIFNNFPL.transform.position = new Vector3(1000f, 0f, 0f);
			}
		}
	}
}
