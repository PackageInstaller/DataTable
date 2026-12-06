using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using MiniGames.Motorcycle;
using MiniGames.TpsShoot;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FBMILMFLJFI : global::MMAJNENNFBA<FBMILMFLJFI>
{
	public enum MMEKPANJAHC
	{
		Loading,
		Loaded,
		NoLoad,
		WaitDelayDestroy
	}

	public struct DNEMEEEFBHE(OPAIOHOAACK IHDOLLGDFEG)
	{
		public struct CIGJBHLKEHP(int NEJIDECLNML, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF JKDLNFGCMHA, OPAIOHOAACK IHDOLLGDFEG = OPAIOHOAACK.None)
		{
			public KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF MMCIMBBDCPD = JKDLNFGCMHA;

			public readonly int NHKPCEKHMKG = NEJIDECLNML;

			public OPAIOHOAACK ILCBHCICCNI = IHDOLLGDFEG;
		}

		public OPAIOHOAACK ILCBHCICCNI = IHDOLLGDFEG;

		public List<CIGJBHLKEHP> KEFIJBLEDOJ = new List<CIGJBHLKEHP>();
	}

	public class ICBDFCLCDCG
	{
		internal OEOEHHODOMN OEOEHHODOMN;

		internal OPAIOHOAACK ILCBHCICCNI;

		internal BMPEMEFFIAJ BMPEMEFFIAJ;

		internal bool OEEDFOBOGMG;

		internal bool GABLNDIDOPE;

		internal LODPNJFOIBN PMKFIMBHFJF;

		internal LoadSceneMode KGFGNHMJGBP;

		internal IMHOCDOPHBO KKOJCGCFJPP;

		internal GDKGLKCMGFB HNFCHONMALO;

		internal FAFCPDMBAPK IJDIFIPOIJO;

		internal Action<IMHOCDOPHBO> CJCCDIDCMCC;

		internal bool FMPEMFIFJCK;

		[CompilerGenerated]
		private int AMLBLJAPDLI__BackingField;

		public int DICDBJOJIIK
		{
			[CompilerGenerated]
			get
			{
				return AMLBLJAPDLI__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				AMLBLJAPDLI__BackingField = value;
			}
		}

		public ICBDFCLCDCG(OEOEHHODOMN JOODEOIFMLG, OPAIOHOAACK IHDOLLGDFEG, BMPEMEFFIAJ DDFKNOLIGPK, bool KLPOLAPCBLG, bool KIJHMLFLGIF, LODPNJFOIBN JJFGONGCLPA, LoadSceneMode AFEGDGALILF, bool JMJGIJNECIN = true)
		{
			OEOEHHODOMN = JOODEOIFMLG;
			ILCBHCICCNI = IHDOLLGDFEG;
			BMPEMEFFIAJ = DDFKNOLIGPK;
			OEEDFOBOGMG = KLPOLAPCBLG;
			GABLNDIDOPE = KIJHMLFLGIF;
			PMKFIMBHFJF = JJFGONGCLPA;
			KGFGNHMJGBP = AFEGDGALILF;
			KKOJCGCFJPP = null;
			HNFCHONMALO = null;
			FMPEMFIFJCK = JMJGIJNECIN;
			DICDBJOJIIK = 0;
		}

		public void MNHHDFDHCHM(int NEJIDECLNML)
		{
			DICDBJOJIIK = NEJIDECLNML;
		}
	}

	[CompilerGenerated]
	private sealed class HEGONEFDBIJ
	{
		public Action<GameObject> onComplete;

		internal void NIHPKLOKNNH(IMHOCDOPHBO baseScene)
		{
			onComplete((baseScene as ONEHDAKBKHM)?.HIKBJIPOPDG);
		}

		public HEGONEFDBIJ()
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
	private sealed class ADBIJHANKAM
	{
		public uint furnitureId;

		public KLDJMLMACHB interactionType;

		public uint roomId;

		internal void OLABJMIDFPI(DNJBEJGCEKM message)
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, OLABJMIDFPI);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(furnitureId).MALGHODLJGG(interactionType);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object o) =>
			{
				_ = 6;
				/*Error near IL_0001: Unknown opcode: 0xE5*/;
			});
		}

		internal void EKHDALEOGKI()
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
			Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, (DNJBEJGCEKM message) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, OLABJMIDFPI);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(furnitureId).MALGHODLJGG(interactionType);
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object o) =>
				{
					_ = 6;
					/*Error near IL_0001: Unknown opcode: 0xE5*/;
				});
			});
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(roomId);
		}

		public ADBIJHANKAM()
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

		internal void AMBCLACMEPJ()
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(furnitureId).MALGHODLJGG(interactionType);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object o) =>
			{
				_ = 6;
				/*Error near IL_0001: Unknown opcode: 0xE5*/;
			});
		}
	}

	[CompilerGenerated]
	private sealed class KJDLDAPHLID
	{
		public uint spRoomId;

		public BIMHIAPDNGO avg3DMetaData;

		public Action _003C_003E9__2;

		internal void BEFCDPFCDAG()
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAmoWishLiushihPanel);
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData);
		}

		internal void BEMMNFCPPPH()
		{
			if (spRoomId == MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAmoWishLiushihPanel);
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData);
				return;
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(spRoomId, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAmoWishLiushihPanel);
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData);
			});
		}

		public KJDLDAPHLID()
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
	private sealed class FNGMGMCKGJJ
	{
		public LODPNJFOIBN uIPanel;

		public object _param;

		public uint roomId;

		public FNGMGMCKGJJ()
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

		internal void MPOFMJJJFPN()
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(uIPanel, _param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				_ = 6;
				/*Error near IL_0001: Unknown opcode: 0xE5*/;
			});
		}

		internal void GJGNLJCLJNM()
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
			Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, (DNJBEJGCEKM message) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (roomId == (uint)message.NGKDJOAJPGD)
				{
					Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, MECKGAKGIJO);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(uIPanel, _param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
					{
						_ = 6;
						/*Error near IL_0001: Unknown opcode: 0xE5*/;
					});
				}
			});
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(roomId);
		}

		internal void MECKGAKGIJO(DNJBEJGCEKM message)
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (roomId == (uint)message.NGKDJOAJPGD)
			{
				Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, MECKGAKGIJO);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(uIPanel, _param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					_ = 6;
					/*Error near IL_0001: Unknown opcode: 0xE5*/;
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class NMKMLGLDDKI
	{
		public FBMILMFLJFI _003C_003E4__this;

		public Action callback;

		internal void NIOEJINLBOO(JMONJFCHFJH task, object userData)
		{
			_003C_003E4__this.KPPAKACNEPP = null;
			callback?.Invoke();
		}

		public NMKMLGLDDKI()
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
	private sealed class HLKKHNKAOHB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FBMILMFLJFI _003C_003E4__this;

		private int _003CwaitFrame_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public HLKKHNKAOHB(int _003C_003E1__state)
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
			FBMILMFLJFI fBMILMFLJFI = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				Screen.autorotateToLandscapeLeft = true;
				Screen.autorotateToLandscapeRight = true;
				Screen.autorotateToPortrait = false;
				Screen.autorotateToPortraitUpsideDown = false;
				if (Screen.orientation != ScreenOrientation.LandscapeLeft && Screen.orientation != ScreenOrientation.LandscapeRight)
				{
					if (Input.deviceOrientation == DeviceOrientation.LandscapeLeft)
					{
						Screen.orientation = ScreenOrientation.LandscapeLeft;
					}
					else if (Input.deviceOrientation == DeviceOrientation.LandscapeRight)
					{
						Screen.orientation = ScreenOrientation.LandscapeRight;
					}
					else
					{
						Screen.orientation = ScreenOrientation.LandscapeLeft;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				_003CwaitFrame_003E5__2 = 0;
				goto IL_00c4;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_00c4;
				}
				IL_00c4:
				if (_003CwaitFrame_003E5__2 <= 60 && Input.deviceOrientation != DeviceOrientation.LandscapeLeft && Input.deviceOrientation != DeviceOrientation.LandscapeRight)
				{
					_003CwaitFrame_003E5__2++;
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			Screen.autorotateToLandscapeLeft = true;
			Screen.autorotateToLandscapeRight = true;
			Screen.autorotateToPortrait = false;
			Screen.autorotateToPortraitUpsideDown = false;
			Screen.orientation = ScreenOrientation.AutoRotation;
			fBMILMFLJFI.PIPJHJOCBFB = null;
			LoggerHelper.Info($"ResetScreenOrientationCoroutine() Screen.orientation:{Screen.orientation}, Input.deviceOrientation:{Input.deviceOrientation}, " + $"Screen.SafeArea:{Screen.safeArea}");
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
	private sealed class AIAPPALKPCB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FBMILMFLJFI _003C_003E4__this;

		private int _003CwaitFrame_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public AIAPPALKPCB(int _003C_003E1__state)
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
			FBMILMFLJFI fBMILMFLJFI = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CwaitFrame_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003CwaitFrame_003E5__2 < 3 && Screen.orientation != ScreenOrientation.LandscapeLeft && Screen.orientation != ScreenOrientation.LandscapeRight)
			{
				int num2 = _003CwaitFrame_003E5__2 + 1;
				_003CwaitFrame_003E5__2 = num2;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			ScreenOrientation orientation = Screen.orientation;
			if ((orientation == ScreenOrientation.LandscapeLeft || orientation == ScreenOrientation.LandscapeRight) && Singleton<MBHDLHCPHHN>.Instance.HJAKFJPFEEL)
			{
				Singleton<MBHDLHCPHHN>.Instance.CBHMJFEEFEI();
			}
			fBMILMFLJFI.KKHAEPPALAM = null;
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

	private Dictionary<OPAIOHOAACK, BMPEMEFFIAJ> NEIMAKABDLE = new Dictionary<OPAIOHOAACK, BMPEMEFFIAJ>();

	public IMHOCDOPHBO LOADBBADNNB;

	public OPAIOHOAACK FLABHNDAHPG;

	public OPAIOHOAACK OIFHJLCBDCL;

	public OPAIOHOAACK JDGKGFPHOFJ;

	private Coroutine PIPJHJOCBFB;

	private Coroutine KKHAEPPALAM;

	private Vector2Int FMIIBCJKHHP = Vector2Int.zero;

	private NJAHFIIIBEB.BFPBGKGEHGH KPPAKACNEPP;

	private Dictionary<int, OPAIOHOAACK> PMKIMNGMIIJ = new Dictionary<int, OPAIOHOAACK>();

	private readonly Dictionary<OPAIOHOAACK, List<OPAIOHOAACK>> FJHOODGGJFO = new Dictionary<OPAIOHOAACK, List<OPAIOHOAACK>>();

	private readonly Dictionary<OPAIOHOAACK, DNEMEEEFBHE> JFAPAPKDNFE = new Dictionary<OPAIOHOAACK, DNEMEEEFBHE>();

	public bool KJOAHIMOBKN => Singleton<DAKEBNIBNDP>.Instance.PIEJBGJKCNG;

	public OPAIOHOAACK FMHJDJFDLAA => Singleton<DAKEBNIBNDP>.Instance.FMHJDJFDLAA;

	public bool KNBPDFINHAD
	{
		get
		{
			if (!(LOADBBADNNB is OFFJEHPJNCP) && !(LOADBBADNNB is PBBPLEPHPJH) && !(LOADBBADNNB is IIOGOAAHIJH) && FMHJDJFDLAA != OPAIOHOAACK.Battle && FMHJDJFDLAA != OPAIOHOAACK.OfflineBattle)
			{
				return FMHJDJFDLAA == OPAIOHOAACK.DarkSpace;
			}
			return true;
		}
	}

	public OPAIOHOAACK KDPEOLDOFIM
	{
		get
		{
			if (LOADBBADNNB == null)
			{
				return OPAIOHOAACK.Loading;
			}
			return LOADBBADNNB.OPAIOHOAACK;
		}
	}

	public void GEIOABBAJIF(uint FGGOFDJBDKM, bool KLPOLAPCBLG = true, bool HKHIBHNJOBM = false, Vector3 HGPJDIAPPIH = default(Vector3), float KJLBHJLGBHI = 0f, LODPNJFOIBN JJFGONGCLPA = LODPNJFOIBN.UILobbyLoadingPanel)
	{
		LobbyHelper.MFLOMKLHODD();
		OEOEHHODOMN iAFDJEGAPCB = MOGKHLNBHJG(FGGOFDJBDKM, JHLKLMPEMBJ: false, FIAPOFKOEND: false, HKHIBHNJOBM, HGPJDIAPPIH, KJLBHJLGBHI);
		CGPFHCFLGKE(OPAIOHOAACK.Lobby, iAFDJEGAPCB, KLPOLAPCBLG, KLPOLAPCBLG, JJFGONGCLPA);
		HFKAEGCLGKO.GMMDHBMHBLH();
	}

	public void CJAKDJPOAKB(Action<IMHOCDOPHBO> NBMEINEPCOJ)
	{
		HOJGBMLLGMN(OPAIOHOAACK.Lounge, NBMEINEPCOJ);
	}

	public void LPIJPIACNIL(bool KLPOLAPCBLG = true, LODPNJFOIBN JJFGONGCLPA = LODPNJFOIBN.UILobbyLoadingPanel)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(44018u))
		{
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
			return;
		}
		LobbyHelper.MFLOMKLHODD();
		BHCPPIICEPK.MBIGNIIIGFK mBIGNIIIGFK = new BHCPPIICEPK.MBIGNIIIGFK
		{
			LKCKBFBHGHE = true
		};
		mBIGNIIIGFK.LPBMFIFIBLN = true;
		if (Singleton<ELCLECKEIGP>.Instance.KBIMHCOBFIF() == OAPCJLJDEDA.None)
		{
			mBIGNIIIGFK.MGGCFIJCJAC = LODPNJFOIBN.UILobbyFlowerPlantingPanel;
		}
		else
		{
			mBIGNIIIGFK.MGGCFIJCJAC = LODPNJFOIBN.UILobbyFlowerPlantingManagePanel;
		}
		OEOEHHODOMN iAFDJEGAPCB = MOGKHLNBHJG(mBIGNIIIGFK);
		CGPFHCFLGKE(OPAIOHOAACK.Lobby, iAFDJEGAPCB, KLPOLAPCBLG, KLPOLAPCBLG, JJFGONGCLPA);
		HFKAEGCLGKO.GMMDHBMHBLH();
	}

	public bool ADGHFMIOMHC(OPAIOHOAACK IHDOLLGDFEG)
	{
		if (IHDOLLGDFEG == OPAIOHOAACK.Battle || IHDOLLGDFEG == OPAIOHOAACK.DarkSpace || IHDOLLGDFEG == OPAIOHOAACK.AVG || IHDOLLGDFEG == OPAIOHOAACK.Gacha)
		{
			return false;
		}
		return true;
	}

	public HEPFKLCBIDB HPGFOLDMPGP()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<HEPFKLCBIDB>();
	}

	public void BBJCHPLADFN()
	{
		CGPFHCFLGKE(OPAIOHOAACK.MiniGameDoodle);
	}

	public void MMBFMCLGCHF()
	{
		CGPFHCFLGKE(OPAIOHOAACK.SetName, null, KLPOLAPCBLG: true, JBHNDMEFFFM: true);
	}

	public void OFCBFEEBLGJ(Action<IMHOCDOPHBO> NBMEINEPCOJ)
	{
		HOJGBMLLGMN(OPAIOHOAACK.Lobby_Dual_Scene_LevaSSR02, NBMEINEPCOJ);
	}

	public void HAGJCHHPDOI(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, bool GOLHHIBEAII = false, StageOther FAGMGGJEEDO = null)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ulong)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Not a type handle*/;
		}
	}

	public void GKBGPPINPGA(HNOIJIAPLAD DMLAAAJAFLL, bool GOLHHIBEAII = false, bool MELHJAGDAJC = true, OJKLJBHFLLF HBPIDIGCCAA = null)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		if (HBPIDIGCCAA != null)
		{
			oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		}
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("TestMode", (object)false);
		oEOEHHODOMN.HPBNKJPDKIC("Restart", (object)GOLHHIBEAII);
		oEOEHHODOMN.HPBNKJPDKIC("LoadConfigData", (object)MELHJAGDAJC);
		if (DMLAAAJAFLL.NLCEOGLCJCH == 25 || DMLAAAJAFLL.NLCEOGLCJCH == 24)
		{
			DMLAAAJAFLL.NLCEOGLCJCH = 0;
		}
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public JMONJFCHFJH JAAAAOADMHP(LODPNJFOIBN JJFGONGCLPA, bool KLPOLAPCBLG = true, bool KFAEDMADGKO = false)
	{
		if (LOADBBADNNB is CLGELBDAINI)
		{
			return null;
		}
		if (LobbyHelper.PGNKHAHKBGE)
		{
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(KLPOLAPCBLG: false, CBNCMFIAABF: true);
			return null;
		}
		if (LOADBBADNNB is BHCPPIICEPK)
		{
			return MCADJIIJLLM(JJFGONGCLPA, KLPOLAPCBLG, KFAEDMADGKO);
		}
		return CPJMIPAOJBJ(JJFGONGCLPA, KLPOLAPCBLG, KFAEDMADGKO);
	}

	public void BJAHNHPMBOO()
	{
	}

	public FIDEKIAFMFJ PBEGCNEAAEB()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<FIDEKIAFMFJ>();
	}

	public EFBEJOEMLPE PMGKAGLNBOP()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<EFBEJOEMLPE>();
	}

	public void OHAFFBCFBHA(uint JBNLGMDCFFI, bool CDCIGEKOOIN = false)
	{
		FFGBAIDEPBA fFGBAIDEPBA = new FFGBAIDEPBA("Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/ActivityPlatform.unity", CDCIGEKOOIN);
		fFGBAIDEPBA.PAPNJOHELJJ = JBNLGMDCFFI;
		CGPFHCFLGKE(OPAIOHOAACK.IWannaGame, fFGBAIDEPBA, KLPOLAPCBLG: true, JBHNDMEFFFM: false, LODPNJFOIBN.UIPlatformLoadingPanel);
	}

	public JMONJFCHFJH EMCKNBHCAHB()
	{
		return CGPFHCFLGKE(OPAIOHOAACK.MiniShootGameNew);
	}

	public void NBFAIKJNPML()
	{
		PMKIMNGMIIJ.Clear();
	}

	public bool FANDBEMGLCM(IMHOCDOPHBO IMHOCDOPHBO, Action<AsyncOperation> MGHDIDGGBOH = null)
	{
		FANDBEMGLCM(IMHOCDOPHBO.OPAIOHOAACK, MGHDIDGGBOH);
		return true;
	}

	public void HFBNLAGNEDB(int LPGHEPDPNJK, bool IGKLHLEOLDB = false)
	{
		MIKFKHPDJIH nCKJEFLCKJB;
		try
		{
			nCKJEFLCKJB = (MIKFKHPDJIH)LPGHEPDPNJK;
		}
		catch
		{
			nCKJEFLCKJB = MIKFKHPDJIH.normal;
		}
		FCEJBCNIDFE<BLOBNPIIHGI>()?.BFGLGPOPCIE(nCKJEFLCKJB, IGKLHLEOLDB);
	}

	public void APFLLCOLBPC(HNOIJIAPLAD DMLAAAJAFLL, AIFHJFOPFIN MFFBEOEHFMA, Action NBMEINEPCOJ = null)
	{
		if (!KJOAHIMOBKN)
		{
			OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
			oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
			oEOEHHODOMN.HPBNKJPDKIC("PvpStageParam", (object)MFFBEOEHFMA);
			oEOEHHODOMN.HPBNKJPDKIC("OnComplete", (object)NBMEINEPCOJ);
			CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
		}
	}

	public void CEJLNJCICIJ()
	{
		MPDANKKLJFC(OPAIOHOAACK.Lobby_Dual_Scene_LevaSSR02);
	}

	public JMONJFCHFJH BOLADDIJCOF()
	{
		return CGPFHCFLGKE(OPAIOHOAACK.LobbyCompoundAnim);
	}

	public JMONJFCHFJH EJMBEIFCONF()
	{
		return CGPFHCFLGKE(OPAIOHOAACK.CharacterTimelineTest, null, KLPOLAPCBLG: false);
	}

	public OPAIOHOAACK CKONDLIHOKA(OPAIOHOAACK APBMHNGGEEC)
	{
		if (!FJHOODGGJFO.TryGetValue(APBMHNGGEEC, out var value))
		{
			UnityEngine.Debug.LogError("SceneTypeStack does not exist while PopFromSceneTypeStack()!");
			return OPAIOHOAACK.None;
		}
		if (value.Count <= 0)
		{
			UnityEngine.Debug.LogError("SceneTypeStack is Empty while PopFromSceneTypeStack()!");
			return OPAIOHOAACK.None;
		}
		return value.OEAKDHDOBMI();
	}

	public IMHOCDOPHBO DDPMPLIMHKC(OPAIOHOAACK IHDOLLGDFEG)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0x24*/;
	}

	public void NDECJIJCGEB(uint KDABBICNPDJ, uint NAJIIMOICOE, uint DLCAAJHOCGI, uint GLMHFKJLMDP, uint BBHAPEJAOMN)
	{
		TpsShootGameManager.FKMANEOGAOF(KDABBICNPDJ, NAJIIMOICOE, DLCAAJHOCGI, GLMHFKJLMDP, BBHAPEJAOMN);
		CGPFHCFLGKE(OPAIOHOAACK.MiniGameTpsShoot);
	}

	public void LADOIIBGMKF()
	{
		LOMMDGKGONB(OPAIOHOAACK.Barrack);
	}

	public void CGGBLBKINCC()
	{
		Singleton<JPNCPBHPNLA>.Instance.IICOPMIKIGI(Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK());
		EFBEJOEMLPE eFBEJOEMLPE = FCEJBCNIDFE<EFBEJOEMLPE>();
		if (eFBEJOEMLPE != null)
		{
			LOMMDGKGONB(eFBEJOEMLPE);
		}
	}

	public void DCHIIPGDCFH(string KBHLJDGLNMJ)
	{
		string eHPLDGOLFJJ = "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/" + KBHLJDGLNMJ + "/" + KBHLJDGLNMJ + ".unity";
		Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<OCGMHJNOILF>(OPAIOHOAACK.LobbyASMR, eHPLDGOLFJJ, OHFDBPPNDNM: true);
		HOJGBMLLGMN(OPAIOHOAACK.LobbyASMR);
	}

	public unsafe void LIKKNABGLED(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, uint BNFDLPKJGHE, bool GOLHHIBEAII = false, StageOther FAGMGGJEEDO = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ < (int)(*(short*)(nint)/*Error near IL_000d: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0014: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ < /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001b: Stack underflow*/ > /*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0020: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0025: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0027: Stack underflow*/ >= /*Error near IL_0027: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0027: Unknown opcode: 0xEA*/;
		}
		if ((int)/*Error near IL_0046: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0048: Stack underflow*/ != /*Error near IL_0048: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004a: Stack underflow*/ <= /*Error near IL_004a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004b: Stack underflow*/ - /*Error near IL_004b: Stack underflow*/!= 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0052: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0052: Unknown opcode: 0x24*/;
	}

	[IteratorStateMachine(typeof(HLKKHNKAOHB))]
	private IEnumerator MLLMFJFKMAO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HLKKHNKAOHB(0)
		{
			_003C_003E4__this = this
		};
	}

	public void EGGFLAJIGLM(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, bool GOLHHIBEAII = false, StageOther FAGMGGJEEDO = null)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)FAGMGGJEEDO);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN, KLPOLAPCBLG: true, JBHNDMEFFFM: false, LODPNJFOIBN.UIGuildWarCombatLoadingPanel);
	}

	public void HPMMMIJOOGF(NAOGBCEJCKK HGLGMKFJAKM)
	{
		string text = HGLGMKFJAKM.DGKHOLGDEGE;
		OEOEHHODOMN oEOEHHODOMN = new DFPPPHEOEMK(text);
		oEOEHHODOMN.HPBNKJPDKIC("darKovSceneName", (object)text);
		oEOEHHODOMN.HPBNKJPDKIC("darKovScenePlayer", (object)HGLGMKFJAKM.CPKBPLNJJAK);
		oEOEHHODOMN.HPBNKJPDKIC("darKovParam", (object)new BPEAMOHJAAJ
		{
			OBABGIKACIM = HGLGMKFJAKM.HJIANIHGBOK,
			OKGPKENFCEK = HGLGMKFJAKM.OKGPKENFCEK,
			DMMMCJNEBOB = text,
			KAAJGHLDADN = HGLGMKFJAKM.KAAJGHLDADN,
			KCLNHFELMPA = HGLGMKFJAKM.KCLNHFELMPA
		});
		HGLGMKFJAKM.MLHOCLGCGDI();
		NEIMAKABDLE.Remove(OPAIOHOAACK.DarKov);
		ONBBJIBPJKK<JDLIKLIDHNC>(OPAIOHOAACK.DarKov, "Assets/Scene/DarKov.unity");
		LODPNJFOIBN jJFGONGCLPA = (HGLGMKFJAKM.HGBBGCEMIAB ? LODPNJFOIBN.UIESMapLoadingPanel : LODPNJFOIBN.UIESExploreLoadingPanel);
		CGPFHCFLGKE(OPAIOHOAACK.DarKov, oEOEHHODOMN, KLPOLAPCBLG: true, JBHNDMEFFFM: false, jJFGONGCLPA);
	}

	public void DKONPHBLKKB(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, StageOther FAGMGGJEEDO)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)FAGMGGJEEDO);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public void ACFIKLPHPKE(uint GKEMCLDFLAF, HNOIJIAPLAD DMLAAAJAFLL, KIKCLDAPMJK AGOPLHHHEIE, uint AKNBEFCHJDP)
	{
		ACFIKLPHPKE(GKEMCLDFLAF, DMLAAAJAFLL, (AGOPLHHHEIE == KIKCLDAPMJK.Normal) ? MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB : MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final, AKNBEFCHJDP);
	}

	private void CJEDJGPCBEG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.NGKDJOAJPGD is KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO))
		{
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(gMLPMNKCHCO.NHKPCEKHMKG);
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.NLCEOGLCJCH == KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB.Panel && !(mCCHHLJGDBF is GDKGLKCMGFB) && mCCHHLJGDBF.JOPIGIHHEAL)
		{
			OPAIOHOAACK oPAIOHOAACK = gMLPMNKCHCO.NPFPMHCCFCH;
			if (oPAIOHOAACK == OPAIOHOAACK.None)
			{
				oPAIOHOAACK = OIFHJLCBDCL;
			}
			PMKIMNGMIIJ.set_Item(gMLPMNKCHCO.NHKPCEKHMKG, oPAIOHOAACK);
		}
	}

	[IteratorStateMachine(typeof(AIAPPALKPCB))]
	private IEnumerator HHJBGCANDNM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AIAPPALKPCB(0)
		{
			_003C_003E4__this = this
		};
	}

	public ONEHDAKBKHM JJAHGOLEEGG()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<ONEHDAKBKHM>();
	}

	public void ACFIKLPHPKE(uint GKEMCLDFLAF, HNOIJIAPLAD DMLAAAJAFLL, MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB PKLHLHFFCLD, uint AKNBEFCHJDP = 0u)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("SceneParams", (object)new uint[4]
		{
			(uint)PKLHLHFFCLD,
			GKEMCLDFLAF,
			DMLAAAJAFLL.IHCHOJFOAAJ,
			AKNBEFCHJDP
		});
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public void FBLGDFNOGLH(uint IACBOPKHPAB)
	{
		PEJOMCFBPFO pEJOMCFBPFO = OIHGIAIPHKI();
		if (pEJOMCFBPFO != null)
		{
			if (pEJOMCFBPFO.IACBOPKHPAB == IACBOPKHPAB)
			{
				PCBBDGAIFOF(OPAIOHOAACK.LobbyGachaGunShow);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyGachaGunShowSceneLoaded, this, true);
				return;
			}
			MPDANKKLJFC(pEJOMCFBPFO);
		}
		PEJOMCFBPFO.CNKJIAKFACG(IACBOPKHPAB);
		OPAIOHOAACK key = OPAIOHOAACK.LobbyGachaGunShow;
		OEOEHHODOMN oEOEHHODOMN = new OEOEHHODOMN(NEIMAKABDLE.get_Item(key).JFALKJFCCDE);
		PEJOMCFBPFO.BEJLNGNPAII bEJLNGNPAII = new PEJOMCFBPFO.BEJLNGNPAII();
		oEOEHHODOMN.HPBNKJPDKIC(PEJOMCFBPFO.BEJLNGNPAII.JJHIEGJDPCP, (object)bEJLNGNPAII);
		bEJLNGNPAII.IACBOPKHPAB = IACBOPKHPAB;
		HOJGBMLLGMN(OPAIOHOAACK.LobbyGachaGunShow, oEOEHHODOMN, out var _);
	}

	public JMONJFCHFJH JAAAAOADMHP(bool KLPOLAPCBLG = true, bool KFAEDMADGKO = false)
	{
		if (LOADBBADNNB is CLGELBDAINI)
		{
			return null;
		}
		if (LobbyHelper.PGNKHAHKBGE)
		{
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(KLPOLAPCBLG: false, CBNCMFIAABF: true);
			return null;
		}
		if (LOADBBADNNB is BHCPPIICEPK)
		{
			return MCADJIIJLLM(KLPOLAPCBLG, KFAEDMADGKO);
		}
		if (LOADBBADNNB is JDLIKLIDHNC)
		{
			return MNOABFLJNDA(KLPOLAPCBLG, KFAEDMADGKO);
		}
		return CPJMIPAOJBJ(KLPOLAPCBLG, KFAEDMADGKO);
	}

	public JMONJFCHFJH CEMCBGGMMJK(Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		return HOJGBMLLGMN(OPAIOHOAACK.Barrack, NBMEINEPCOJ, JMJGIJNECIN: false);
	}

	public T FCEJBCNIDFE<T>() where T : IMHOCDOPHBO
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<T>();
	}

	public void NONNBCKBHCK(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, uint KFIAGMMNHNG)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		oEOEHHODOMN.HPBNKJPDKIC("MonopolyThemID", (object)KFIAGMMNHNG);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public void OMJAILGMJGD(HNOIJIAPLAD DMLAAAJAFLL, AIFHJFOPFIN MFFBEOEHFMA, Action NBMEINEPCOJ, LODPNJFOIBN JJFGONGCLPA)
	{
		if (!KJOAHIMOBKN)
		{
			OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
			oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
			oEOEHHODOMN.HPBNKJPDKIC("PvpStageParam", (object)MFFBEOEHFMA);
			oEOEHHODOMN.HPBNKJPDKIC("OnComplete", (object)NBMEINEPCOJ);
			CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN, KLPOLAPCBLG: true, JBHNDMEFFFM: false, JJFGONGCLPA);
		}
	}

	public void EHJJNAKOAOB(LODPNJFOIBN MGGCFIJCJAC, object LOCOPFKAMLB, uint FGGOFDJBDKM, bool KLPOLAPCBLG = true)
	{
		FNGMGMCKGJJ CS_0024_003C_003E8__locals14 = new FNGMGMCKGJJ();
		CS_0024_003C_003E8__locals14.uIPanel = MGGCFIJCJAC;
		CS_0024_003C_003E8__locals14._param = LOCOPFKAMLB;
		CS_0024_003C_003E8__locals14.roomId = FGGOFDJBDKM;
		if (LOADBBADNNB is BHCPPIICEPK)
		{
			if (CS_0024_003C_003E8__locals14.roomId == MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.4f, () =>
				{
					Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(CS_0024_003C_003E8__locals14.uIPanel, CS_0024_003C_003E8__locals14._param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
					{
						_ = 6;
						/*Error near IL_0001: Unknown opcode: 0xE5*/;
					});
				});
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.4f, () =>
			{
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
				Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, (DNJBEJGCEKM message) =>
				{
					// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
					if (CS_0024_003C_003E8__locals14.roomId == (uint)message.NGKDJOAJPGD)
					{
						Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, CS_0024_003C_003E8__locals14.MECKGAKGIJO);
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(CS_0024_003C_003E8__locals14.uIPanel, CS_0024_003C_003E8__locals14._param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
						{
							_ = 6;
							/*Error near IL_0001: Unknown opcode: 0xE5*/;
						});
					}
				});
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals14.roomId);
			});
		}
		else
		{
			LobbyHelper.MFLOMKLHODD();
			OEOEHHODOMN oEOEHHODOMN = MOGKHLNBHJG(CS_0024_003C_003E8__locals14.roomId);
			BHCPPIICEPK.MBIGNIIIGFK obj = oEOEHHODOMN.JOKJKBCBJAG(BHCPPIICEPK.MBIGNIIIGFK.JJHIEGJDPCP) as BHCPPIICEPK.MBIGNIIIGFK;
			obj.LPBMFIFIBLN = true;
			obj.MGGCFIJCJAC = CS_0024_003C_003E8__locals14.uIPanel;
			obj.BLBAOLKJKLI = CS_0024_003C_003E8__locals14._param;
			CGPFHCFLGKE(OPAIOHOAACK.Lobby, oEOEHHODOMN, KLPOLAPCBLG, KLPOLAPCBLG, LODPNJFOIBN.UILobbyLoadingPanel);
			HFKAEGCLGKO.GMMDHBMHBLH();
		}
	}

	public void NPEPHGOAELP()
	{
		CGPFHCFLGKE(OPAIOHOAACK.Garage);
	}

	public void MPDANKKLJFC(IMHOCDOPHBO IMHOCDOPHBO)
	{
		if (IMHOCDOPHBO != null)
		{
			LOMMDGKGONB(IMHOCDOPHBO);
		}
	}

	public JMONJFCHFJH CPJMIPAOJBJ(LODPNJFOIBN JJFGONGCLPA, bool KLPOLAPCBLG = true, bool KFAEDMADGKO = false, bool MELKPIBOHNJ = false)
	{
		if (JJFGONGCLPA == LODPNJFOIBN.None)
		{
			return CPJMIPAOJBJ(KLPOLAPCBLG, KFAEDMADGKO, MELKPIBOHNJ);
		}
		return CGPFHCFLGKE(OPAIOHOAACK.HallScene, null, KLPOLAPCBLG, JBHNDMEFFFM: true, JJFGONGCLPA, KFAEDMADGKO);
	}

	public NNHPJALHDNM ADBKNJLDDFI()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<NNHPJALHDNM>();
	}

	public JMONJFCHFJH MEJFEEKJLKC(Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		return HOJGBMLLGMN(OPAIOHOAACK.DormEntrance, NBMEINEPCOJ, JMJGIJNECIN: false);
	}

	public void CDAOGGMAJBL(int NEJIDECLNML, OPAIOHOAACK IHDOLLGDFEG)
	{
		PMKIMNGMIIJ.set_Item(NEJIDECLNML, IHDOLLGDFEG);
	}

	private NJAHFIIIBEB.BFPBGKGEHGH CGPFHCFLGKE(OPAIOHOAACK IHDOLLGDFEG, ICBDFCLCDCG JOODEOIFMLG, bool KFAEDMADGKO = false, Action JJKNCOLEFOO = null)
	{
		NMKMLGLDDKI CS_0024_003C_003E8__locals6 = new NMKMLGLDDKI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		if (!KFAEDMADGKO && IHDOLLGDFEG != OPAIOHOAACK.Login && KJOAHIMOBKN)
		{
			CS_0024_003C_003E8__locals6.callback?.Invoke();
			return null;
		}
		FLABHNDAHPG = KDPEOLDOFIM;
		if (KPPAKACNEPP != null && !KPPAKACNEPP.CHBHOPHEGHL())
		{
			KPPAKACNEPP.HHJFKIFEALP();
			KPPAKACNEPP = null;
		}
		KPPAKACNEPP = Singleton<DAKEBNIBNDP>.Instance.KKOJCGCFJPP(JOODEOIFMLG);
		if (KPPAKACNEPP == null)
		{
			CS_0024_003C_003E8__locals6.callback?.Invoke();
			return null;
		}
		Singleton<NJAHFIIIBEB>.Instance.KDOJKMKHMGB(KPPAKACNEPP);
		OIFHJLCBDCL = IHDOLLGDFEG;
		NJAHFIIIBEB.CEEEABDKJKP kPPAKACNEPP;
		if ((kPPAKACNEPP = KPPAKACNEPP) != null)
		{
			kPPAKACNEPP.LANABCFKEAD((JMONJFCHFJH task, object userData) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.KPPAKACNEPP = null;
				CS_0024_003C_003E8__locals6.callback?.Invoke();
			});
		}
		PDOCNHDPILG.NPFPMHCCFCH(IHDOLLGDFEG);
		return KPPAKACNEPP;
	}

	public unsafe void EDCNLJBFKBJ()
	{
		if (LobbyHelper.CPNLJKGNMAK() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			KJDLDAPHLID CS_0024_003C_003E8__locals10 = new KJDLDAPHLID();
			MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL);
			CS_0024_003C_003E8__locals10.spRoomId = dataById.EICPEEJJDGN;
			CS_0024_003C_003E8__locals10.avg3DMetaData = new BIMHIAPDNGO(dataById.PNBBJCIAHIB);
			CS_0024_003C_003E8__locals10.avg3DMetaData.JAGIHOMJNHF(() =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				//IL_0008: Invalid comparison between Unknown and I
				//IL_0011: Expected native int or pointer, but got F4
				//IL_0018: Invalid comparison between Unknown and I
				if ((int)/*Error near IL_0005: Stack underflow*/ <= *(byte*)(nint)/*Error near IL_0001: Stack underflow*/ >>> (int)/*Error near IL_0001: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0005: stloc 27 (out-of-bounds)*/;
				if ((nint)/*Error near IL_000d: Stack underflow*/ <= (nint)/*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/] = (short)/*Error near IL_000e: Stack underflow*/;
				if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (Unsafe.Read<object>((void*)(nint)(*(float*)(nint)/*Error near IL_0011: Stack underflow*/)) == null)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_001a: Stack underflow*/ >= (nint)8)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001f: Stack underflow*/ == /*Error near IL_001f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0021: Stack underflow*/ != /*Error near IL_0021: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0021: Unknown opcode: 0x24*/;
			});
			if (CS_0024_003C_003E8__locals10.spRoomId == 0)
			{
				LoggerHelper.Info($"[Amo3D] Id[{Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL}]'s sp-avg room is 0");
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAmoWishLiushihPanel);
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals10.avg3DMetaData);
				return;
			}
			CS_0024_003C_003E8__locals10.avg3DMetaData.KEJBAKJOBOF();
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f, () =>
			{
				if (CS_0024_003C_003E8__locals10.spRoomId == MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAmoWishLiushihPanel);
					AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals10.avg3DMetaData);
				}
				else
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals10.spRoomId, () =>
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAmoWishLiushihPanel);
						AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals10.avg3DMetaData);
					});
				}
			}, Ease.Linear, EECHJBEKAJE: false);
		}
		else
		{
			LobbyHelper.MFLOMKLHODD();
			OEOEHHODOMN oEOEHHODOMN = MOGKHLNBHJG();
			(oEOEHHODOMN.JOKJKBCBJAG(BHCPPIICEPK.MBIGNIIIGFK.JJHIEGJDPCP) as BHCPPIICEPK.MBIGNIIIGFK).HCMHGEJAGAN = true;
			CGPFHCFLGKE(OPAIOHOAACK.Lobby, oEOEHHODOMN, KLPOLAPCBLG: true, JBHNDMEFFFM: false, LODPNJFOIBN.UILobbyLoadingPanel);
			HFKAEGCLGKO.GMMDHBMHBLH();
		}
	}

	public void NPNCCCOFBHG(OPAIOHOAACK IHDOLLGDFEG, int BKEBFFEMFKP)
	{
		if (BKEBFFEMFKP == 0)
		{
			return;
		}
		List<DNEMEEEFBHE.CIGJBHLKEHP> kEFIJBLEDOJ = KPKIGHFCJMA(IHDOLLGDFEG).KEFIJBLEDOJ;
		int count = kEFIJBLEDOJ.Count;
		for (int i = 0; i < count; i++)
		{
			if (kEFIJBLEDOJ.get_Item(i).NHKPCEKHMKG == BKEBFFEMFKP)
			{
				int num = count - i - 1;
				if (num > 0)
				{
					kEFIJBLEDOJ.RemoveRange(i + 1, num);
				}
				break;
			}
		}
	}

	public JMONJFCHFJH MCADJIIJLLM(LODPNJFOIBN JJFGONGCLPA, bool KLPOLAPCBLG = true, bool KFAEDMADGKO = false)
	{
		if (JJFGONGCLPA == LODPNJFOIBN.None)
		{
			return MCADJIIJLLM(KLPOLAPCBLG, KFAEDMADGKO);
		}
		if (LOADBBADNNB is CLGELBDAINI)
		{
			return null;
		}
		return CGPFHCFLGKE(OPAIOHOAACK.HallScene, null, KLPOLAPCBLG, JBHNDMEFFFM: true, JJFGONGCLPA, KFAEDMADGKO);
	}

	public void PIOAAPKHDMI(int LBOHEPAFEBM = 1)
	{
		HocoldGameManager.HCPJMFNDCPO(LBOHEPAFEBM);
		CGPFHCFLGKE(OPAIOHOAACK.MiniGameHocold);
	}

	public JMONJFCHFJH EPKKHFODJKA(Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		return HOJGBMLLGMN(OPAIOHOAACK.ActivitySim, NBMEINEPCOJ);
	}

	public JMONJFCHFJH HOJGBMLLGMN(OPAIOHOAACK IHDOLLGDFEG, OEOEHHODOMN IAFDJEGAPCB, out MMEKPANJAHC PLDNADKNAIA, Action<IMHOCDOPHBO> NBMEINEPCOJ = null, bool JMJGIJNECIN = true)
	{
		ICBDFCLCDCG iAFDJEGAPCB = GDNCKFJNCEJ(IHDOLLGDFEG, IAFDJEGAPCB, KLPOLAPCBLG: false, KIJHMLFLGIF: false, LODPNJFOIBN.None, LoadSceneMode.Additive, JMJGIJNECIN);
		return HOJGBMLLGMN(IHDOLLGDFEG, iAFDJEGAPCB, out PLDNADKNAIA, NBMEINEPCOJ);
	}

	public bool PAEJLGHJDOM()
	{
		NNHPJALHDNM nNHPJALHDNM = Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<NNHPJALHDNM>();
		if (nNHPJALHDNM != null)
		{
			nNHPJALHDNM.DJBBBANGIAB();
			return nNHPJALHDNM.IFNJIDLDIND();
		}
		HOJGBMLLGMN(OPAIOHOAACK.Gacha, null, JMJGIJNECIN: false);
		return false;
	}

	public JMONJFCHFJH MKPBNFCJKJA(Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		OEOEHHODOMN oEOEHHODOMN = new OEOEHHODOMN(NEIMAKABDLE.get_Item(OPAIOHOAACK.T0BG).JFALKJFCCDE);
		oEOEHHODOMN.HPBNKJPDKIC(HLGPCIGKCPK.DEFEJMKNLCM, (object)true);
		MMEKPANJAHC PLDNADKNAIA;
		return HOJGBMLLGMN(OPAIOHOAACK.T0BG, oEOEHHODOMN, out PLDNADKNAIA, NBMEINEPCOJ);
	}

	public void HILKGNPMFIE(uint DMFEFNAJIPD, uint PMGFDGHFHLB, bool KLPOLAPCBLG = true)
	{
		if (LobbyHelper.CPNLJKGNMAK() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAmoWishLiushihPanel);
			Singleton<BNCAOIBMLMO>.Instance.BDJMGINDLPF(DMFEFNAJIPD, PMGFDGHFHLB);
			return;
		}
		LobbyHelper.GBAEBIFGJDN(DMFEFNAJIPD, PMGFDGHFHLB);
		OEOEHHODOMN oEOEHHODOMN = MOGKHLNBHJG();
		BHCPPIICEPK.MBIGNIIIGFK obj = oEOEHHODOMN.JOKJKBCBJAG(BHCPPIICEPK.MBIGNIIIGFK.JJHIEGJDPCP) as BHCPPIICEPK.MBIGNIIIGFK;
		obj.DMFEFNAJIPD = DMFEFNAJIPD;
		obj.PMGFDGHFHLB = PMGFDGHFHLB;
		CGPFHCFLGKE(OPAIOHOAACK.Lobby, oEOEHHODOMN, KLPOLAPCBLG, KLPOLAPCBLG, LODPNJFOIBN.UILobbyLoadingPanel);
		HFKAEGCLGKO.GMMDHBMHBLH();
	}

	public override void HDEEKGGDAHK()
	{
		base.HDEEKGGDAHK();
		AMNHCOFGHKD();
	}

	public OEOEHHODOMN MOGKHLNBHJG(uint FGGOFDJBDKM = 0u, bool JHLKLMPEMBJ = false, bool FIAPOFKOEND = false, bool HKHIBHNJOBM = false, Vector3 HGPJDIAPPIH = default(Vector3), float KJLBHJLGBHI = 0f)
	{
		OPAIOHOAACK key = OPAIOHOAACK.Lobby;
		OEOEHHODOMN oEOEHHODOMN = new OEOEHHODOMN(NEIMAKABDLE.get_Item(key).JFALKJFCCDE);
		BHCPPIICEPK.MBIGNIIIGFK mBIGNIIIGFK = new BHCPPIICEPK.MBIGNIIIGFK();
		oEOEHHODOMN.HPBNKJPDKIC(BHCPPIICEPK.MBIGNIIIGFK.JJHIEGJDPCP, (object)mBIGNIIIGFK);
		if (FGGOFDJBDKM == 0)
		{
			FGGOFDJBDKM = LobbyHelper.PFFKOHAEOAM(GHAPCJECKGP: false, out var _);
		}
		mBIGNIIIGFK.CPODAAABELI = FGGOFDJBDKM;
		mBIGNIIIGFK.APPCOPHKGAG = false;
		mBIGNIIIGFK.PMLGCEHGLPJ = HKHIBHNJOBM;
		mBIGNIIIGFK.HGPJDIAPPIH = HGPJDIAPPIH;
		mBIGNIIIGFK.KJLBHJLGBHI = KJLBHJLGBHI;
		mBIGNIIIGFK.JHLKLMPEMBJ = JHLKLMPEMBJ;
		mBIGNIIIGFK.FIAPOFKOEND = FIAPOFKOEND;
		return oEOEHHODOMN;
	}

	public void NOONPAHGPPP(OPAIOHOAACK IHDOLLGDFEG)
	{
		if (OIFHJLCBDCL != IHDOLLGDFEG)
		{
			PCBBDGAIFOF(IHDOLLGDFEG);
		}
	}

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int key = DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(0);
		if (PMKIMNGMIIJ.TryGetValue(key, out var value))
		{
			PMKIMNGMIIJ.Remove(key);
			LGOGICDHDOA(value);
		}
	}

	private void LGOGICDHDOA(OPAIOHOAACK PNLEBMAMMPF)
	{
		if (PNLEBMAMMPF == OPAIOHOAACK.None || KJOAHIMOBKN || !NEIMAKABDLE.TryGetValue(PNLEBMAMMPF, out var value) || !value.DOGAHDFLLFJ)
		{
			return;
		}
		foreach (KeyValuePair<int, OPAIOHOAACK> item in PMKIMNGMIIJ)
		{
			if (item.Value == PNLEBMAMMPF)
			{
				return;
			}
		}
		Singleton<DAKEBNIBNDP>.Instance.HKJAHPDECFG(PNLEBMAMMPF);
	}

	public void DGDOAFKKHHD(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, StageOther FAGMGGJEEDO, bool GOLHHIBEAII = false)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		oEOEHHODOMN.HPBNKJPDKIC("Restart", (object)GOLHHIBEAII);
		oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)FAGMGGJEEDO);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public void OBIMHHLLOJB()
	{
		FANDBEMGLCM(OPAIOHOAACK.LobbyWedding);
	}

	public PLDJEJPNAMB MLNJEAJPHAM()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<PLDJEJPNAMB>();
	}

	public void ACFIKLPHPKE(HNOIJIAPLAD DMLAAAJAFLL, uint MAGJCNEGFCG)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("SimCombatWeeklyID", (object)MAGJCNEGFCG);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public JMONJFCHFJH HJOAFGOEAGP(int CLICNDIBBJG, Action JJKNCOLEFOO = null)
	{
		if (LOADBBADNNB is CLGELBDAINI)
		{
			JJKNCOLEFOO?.Invoke();
			return null;
		}
		bool kLPOLAPCBLG = false;
		bool kFAEDMADGKO = false;
		bool kIJHMLFLGIF = true;
		bool jMJGIJNECIN = true;
		OPAIOHOAACK oPAIOHOAACK = OPAIOHOAACK.HallScene;
		ICBDFCLCDCG iCBDFCLCDCG = new ICBDFCLCDCG(new OEOEHHODOMN(NEIMAKABDLE.get_Item(oPAIOHOAACK).JFALKJFCCDE), oPAIOHOAACK, NEIMAKABDLE.get_Item(oPAIOHOAACK), kLPOLAPCBLG, kIJHMLFLGIF, LODPNJFOIBN.ChangeSceneLoadingPanel, LoadSceneMode.Single, jMJGIJNECIN);
		iCBDFCLCDCG.MNHHDFDHCHM(CLICNDIBBJG);
		return CGPFHCFLGKE(OPAIOHOAACK.HallScene, iCBDFCLCDCG, kFAEDMADGKO, JJKNCOLEFOO);
	}

	public void AHGFALNNMAI()
	{
		CGPFHCFLGKE(OPAIOHOAACK.MiniGameBicycle, null, KLPOLAPCBLG: true, JBHNDMEFFFM: false, LODPNJFOIBN.LoadingLobbyMNGameBicycleLoadingPanel);
	}

	public OPAIOHOAACK OCADIBCAEMA(KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG)
	{
		if (BCKBCLNABKG == null)
		{
			return OPAIOHOAACK.None;
		}
		if (PMKIMNGMIIJ.TryGetValue(BCKBCLNABKG.NHKPCEKHMKG, out var value))
		{
			return value;
		}
		return BCKBCLNABKG.NPFPMHCCFCH;
	}

	public void EFILPNDHIDP(uint EMOAEIIAJCD, uint DHIALHLNLFH = 0u, bool EOCNBIFFJHL = false)
	{
		IIPNIKLEMEM dataById = LKPKEOCIFAI.JLMCEBIPGDF.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			LoggerHelper.Error($"没有找到指定关卡:{EMOAEIIAJCD}的配置");
		}
		else if (dataById.PAPJDGEPNMB == 2 && DHIALHLNLFH != 0)
		{
			ICNPPCEGEMN dataById2 = LKPKEOCIFAI.DJCOEEFKPFE.GetDataById(DHIALHLNLFH);
			KDFOCPPHMCG iAFDJEGAPCB = new KDFOCPPHMCG(EMOAEIIAJCD, dataById2, EOCNBIFFJHL);
			CGPFHCFLGKE(OPAIOHOAACK.RichMan, iAFDJEGAPCB);
		}
		else
		{
			ICNPPCEGEMN dataById3 = LKPKEOCIFAI.DJCOEEFKPFE.GetDataById(dataById.OBABGIKACIM[0]);
			KDFOCPPHMCG iAFDJEGAPCB2 = new KDFOCPPHMCG(EMOAEIIAJCD, dataById3, EOCNBIFFJHL);
			CGPFHCFLGKE(OPAIOHOAACK.RichMan, iAFDJEGAPCB2);
		}
	}

	public override void ClearSysData()
	{
		base.ClearSysData();
		JFAPAPKDNFE.Clear();
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		Singleton<MessageSystemEx>.Instance.RemoveListener(4014u, OJKFNFLHLFO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1424u, CJEDJGPCBEG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
	}

	public void LCEPIDMNNDK(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, StageOther FAGMGGJEEDO)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)FAGMGGJEEDO);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public void FGPPFMINMIB()
	{
		if (LOADBBADNNB is CLGELBDAINI)
		{
			PLDJEJPNAMB pLDJEJPNAMB = FCEJBCNIDFE<PLDJEJPNAMB>();
			if (pLDJEJPNAMB != null && pLDJEJPNAMB.LDHEOCEAGAL() != null)
			{
				pLDJEJPNAMB.LDHEOCEAGAL().SetActive(value: false);
			}
		}
	}

	public void NEAMCKNMDPA()
	{
		FKOFOGILLFP fKOFOGILLFP = new FKOFOGILLFP();
		fKOFOGILLFP.JOPFGAABBKP();
		LOADBBADNNB = fKOFOGILLFP;
		FLABHNDAHPG = OIFHJLCBDCL;
		OIFHJLCBDCL = OPAIOHOAACK.Login;
	}

	public bool LOMMDGKGONB(OPAIOHOAACK IHDOLLGDFEG)
	{
		Singleton<DAKEBNIBNDP>.Instance.AFJJDKBNKKI(IHDOLLGDFEG);
		return true;
	}

	public void FFLLHAADMHD(OPAIOHOAACK IHDOLLGDFEG)
	{
		KPKIGHFCJMA(IHDOLLGDFEG).KEFIJBLEDOJ.Clear();
	}

	private JMONJFCHFJH BJKFHFJDLJA()
	{
		return CGPFHCFLGKE(OPAIOHOAACK.Login);
	}

	public void NDIDHPIEHDH(uint DONIJOKCEHD, uint CBLHHMLLKCE, uint MLEEBIJAMKI, uint PAPNJOHELJJ)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(dataById);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)dataById);
		oEOEHHODOMN.HPBNKJPDKIC("SceneParams", (object)new uint[3] { DONIJOKCEHD, CBLHHMLLKCE, MLEEBIJAMKI });
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public bool HOJGBMLLGMN(OPAIOHOAACK IHDOLLGDFEG, out JMONJFCHFJH CALAGKJPPDG, Action<IMHOCDOPHBO> NBMEINEPCOJ = null, bool JMJGIJNECIN = true)
	{
		CALAGKJPPDG = null;
		OEOEHHODOMN iAFDJEGAPCB = new OEOEHHODOMN(NEIMAKABDLE.get_Item(IHDOLLGDFEG).JFALKJFCCDE);
		CALAGKJPPDG = HOJGBMLLGMN(IHDOLLGDFEG, iAFDJEGAPCB, out var PLDNADKNAIA, NBMEINEPCOJ, JMJGIJNECIN);
		if (PLDNADKNAIA == MMEKPANJAHC.Loaded)
		{
			return true;
		}
		return CALAGKJPPDG != null;
	}

	public DIBMBKPGCBG GOLPCFFIGGL()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<DIBMBKPGCBG>();
	}

	public void APNKHONCMLM(HNOIJIAPLAD DMLAAAJAFLL, StageOther FAGMGGJEEDO, uint BNFDLPKJGHE = 0u, bool GOLHHIBEAII = false)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (ushort)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid field token*/;
			}
			if (/*Error near IL_004e: Stack underflow*/ <= /*Error near IL_004e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0053: Stack underflow*/ == /*Error near IL_0053: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0058: Stack underflow*/ < /*Error near IL_0058: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_005a: Stack underflow*/ <= /*Error near IL_005a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_005e: Stack underflow*/ <= /*Error near IL_005c: Stack underflow*/+ (byte)/*Error near IL_005b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0060: Stack underflow*/ != /*Error near IL_0060: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0065: Stack underflow*/ >= /*Error near IL_0065: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5.8003747E-16f;
		}
	}

	public bool IILJAEKLDOK()
	{
		IMHOCDOPHBO lOADBBADNNB = LOADBBADNNB;
		if (lOADBBADNNB != null && lOADBBADNNB.OCBKAFDGGAJ() == OPAIOHOAACK.Battle)
		{
			return true;
		}
		return false;
	}

	public void DLECBGDOEBD(OPAIOHOAACK APBMHNGGEEC, OPAIOHOAACK JBJOOICBJNP)
	{
		if (!FJHOODGGJFO.TryGetValue(APBMHNGGEEC, out var value))
		{
			value = new List<OPAIOHOAACK>();
			FJHOODGGJFO.Add(APBMHNGGEEC, value);
		}
		value.Add(JBJOOICBJNP);
	}

	public unsafe void ONCKNGPJIOG(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, uint BNFDLPKJGHE, bool GOLHHIBEAII = false, StageOther FAGMGGJEEDO = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ < (int)(*(short*)(nint)/*Error near IL_000d: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0014: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ < /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001b: Stack underflow*/ > /*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0020: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0025: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0027: Stack underflow*/ >= /*Error near IL_0027: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0027: Unknown opcode: 0xEA*/;
		}
		if ((int)/*Error near IL_0046: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0048: Stack underflow*/ != /*Error near IL_0048: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004a: Stack underflow*/ <= /*Error near IL_004a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004b: Stack underflow*/ - /*Error near IL_004b: Stack underflow*/!= 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0052: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0052: Unknown opcode: 0x24*/;
	}

	private void OJKFNFLHLFO(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	public void GKBHDLHJEHI(HNOIJIAPLAD DMLAAAJAFLL, bool GOLHHIBEAII = false, bool MELHJAGDAJC = true)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("TestMode", (object)false);
		oEOEHHODOMN.HPBNKJPDKIC("Restart", (object)GOLHHIBEAII);
		oEOEHHODOMN.HPBNKJPDKIC("LoadConfigData", (object)MELHJAGDAJC);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public JMONJFCHFJH EIIIIHJNPMA()
	{
		return CGPFHCFLGKE(OPAIOHOAACK.MiniShootGame);
	}

	public JMONJFCHFJH CPJMIPAOJBJ(bool KLPOLAPCBLG = true, bool KFAEDMADGKO = false, bool MELKPIBOHNJ = false)
	{
		LODPNJFOIBN jJFGONGCLPA = LODPNJFOIBN.ChangeSceneLoadingPanel;
		if (MELKPIBOHNJ)
		{
			jJFGONGCLPA = LODPNJFOIBN.UILobbyLoadingPanel;
		}
		return CGPFHCFLGKE(OPAIOHOAACK.HallScene, null, KLPOLAPCBLG, JBHNDMEFFFM: true, jJFGONGCLPA, KFAEDMADGKO);
	}

	public JMONJFCHFJH DCJOIPMFIJI()
	{
		if (KDPEOLDOFIM != OPAIOHOAACK.Empty)
		{
			return null;
		}
		return JAAAAOADMHP();
	}

	public void JAOEOCEBALL()
	{
		FANDBEMGLCM(OPAIOHOAACK.LobbyMiniGameDoodle);
	}

	public void BPKBLFJDEFA()
	{
		HOJGBMLLGMN(OPAIOHOAACK.LobbyGacha);
	}

	public void JOCHKCCKGML(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, StageOther FAGMGGJEEDO)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)FAGMGGJEEDO);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public bool BINFDJMIGOI()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB(OPAIOHOAACK.AVG) != null;
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		ONBBJIBPJKK<FKOFOGILLFP>(OPAIOHOAACK.Login, "Assets/Scene/Login.unity");
		ONBBJIBPJKK<OFFJEHPJNCP>(OPAIOHOAACK.Battle, "Assets/Scene/Battle.unity");
		ONBBJIBPJKK<IONHDDLBOPP>(OPAIOHOAACK.AVG, "Assets/Scene/Adv.unity");
		ONBBJIBPJKK<NNHPJALHDNM>(OPAIOHOAACK.Gacha, "Assets/ArtsResource/Scene/Aimo/03Aimo_Character_Gacha/03Aimo_Character_Gacha.unity");
		ONBBJIBPJKK<JPNOPJHMLHB>(OPAIOHOAACK.CommandCenter, "Assets/ArtsResource/Scene/Aimo/02Aimo_Command_Room/02Aimo_Command_Room.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<CLGELBDAINI>(OPAIOHOAACK.HallScene, "Assets/Scene/mainScene.unity");
		ONBBJIBPJKK<IIOGOAAHIJH>(OPAIOHOAACK.DarkSpace, "Assets/Scene/DarSpace.unity");
		ONBBJIBPJKK<ONEHDAKBKHM>(OPAIOHOAACK.GunGetShowSSR, "Assets/ArtsResource/Scene/Aimo/03Aimo_Gun_SSR_Gacha/03Aimo_Gun_SSR_Gacha.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<PLDJEJPNAMB>(OPAIOHOAACK.Barrack, "Assets/ArtsResource/Scene/Aimo/04Aimo_Training_Platform/04Aimo_Training_Platform.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<PCLOOPLMLLF>(OPAIOHOAACK.DarkZoneTeam, "", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<JOIBOEAEHCM>(OPAIOHOAACK.AudioChecker, "Assets/Scene/scene_audio_checker.unity");
		ONBBJIBPJKK<PBBPLEPHPJH>(OPAIOHOAACK.OfflineBattle, "Assets/Scene/OfflineBattle.unity");
		ONBBJIBPJKK<FLEDIFPILMP>(OPAIOHOAACK.SetName, "Assets/ArtsResource/Scene/Aimo/04Aimo_SelectPlayer/04Aimo_SelectPlayer.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<GGJBMFCIMLP>(OPAIOHOAACK.RichMan, "Assets/Scene/Monopoly.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<BLOBNPIIHGI>(OPAIOHOAACK.DarkZoneMachinery, "Assets/ArtsResource/Scene/ThemeActivity/ActivitySimCafe/ActivityMachinery.unity", OHFDBPPNDNM: true, HDHBIKMLEON: true);
		ONBBJIBPJKK<BLOBNPIIHGI>(OPAIOHOAACK.DarkZoneMachineryRepository, "Assets/ArtsResource/Scene/ThemeActivity/ActivitySimCafe/ActivityMachinery.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<IMHLGEGFGFM>(OPAIOHOAACK.MiniShootGame, "Assets/ArtsResource/MNgame/MNgame_shootspace/MNgame_shootspace01.unity");
		ONBBJIBPJKK<BIJNACHLGGF>(OPAIOHOAACK.MiniShootGameNew, "Assets/ArtsResource/MNgame/MNgame_shootspace/MNgame_shootspace_new.unity");
		ONBBJIBPJKK<EJBPNGBGCGG>(OPAIOHOAACK.CandyCatch, "Assets/ArtsResource/MNgame/MNgame_candycatch/MNgame_candycatch.unity");
		ONBBJIBPJKK<OBDEKFFEHOH>(OPAIOHOAACK.MiniGameHocold, "Assets/ArtsResource/MNgame/MNgame_hocold/HocoldPackedRes/Scenes_Hocold/Level1.unity");
		ONBBJIBPJKK<AANPAAAFMKB>(OPAIOHOAACK.MiniGameDoodle, "Assets/ArtsResource/MNgame/MNgame_doodlejump/MNGame_doodlejump.unity");
		ONBBJIBPJKK<PMANMKFDKID>(OPAIOHOAACK.LobbyMiniGameDoodle, "Assets/ArtsResource/LobbyMNgame/LobbyMNgame_doodlejump/LobbyMNGame_doodlejump.unity");
		ONBBJIBPJKK<FIDEKIAFMFJ>(OPAIOHOAACK.MiniGameTpsShootShow, "Assets/ArtsResource/MNgame/MNgame_tpsshoot/Scene/Tpsshoot_Game_Start.unity");
		ONBBJIBPJKK<KCDGACIAOHC>(OPAIOHOAACK.MiniGameTpsShoot, "Assets/ArtsResource/MNgame/MNgame_3dshoot/Scene/Scene_100.unity");
		ONBBJIBPJKK<BJGHBBBGPND>(OPAIOHOAACK.MiniGameMotorcycleShow, "Assets/ArtsResource/MNgame/MNgame_Motorcycle/Scene/MNgame_motorcycle01/Scene_Motor_Room/Scene_Motor_Room.unity");
		ONBBJIBPJKK<NKFEKKLMNEE>(OPAIOHOAACK.MiniGameMotorcycle, "Assets/ArtsResource/MNgame/MNgame_Motorcycle/Scene/Scene_100.unity");
		ONBBJIBPJKK<MAHLGAFLEGC>(OPAIOHOAACK.MiniGameBicycle, "Assets/ArtsResource/MNgame/MNgame_Bicycle/MNgame_Bicycle01/Scene_bicycle_01.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<BFPMPAFLFOP>(OPAIOHOAACK.Chess, "Assets/ArtsResource/Scene/ThemeActivity/Chess_battle/Activity_chess_battle_hard.unity");
		ONBBJIBPJKK<PADMCBPDBFE>(OPAIOHOAACK.IWannaGame, "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/ActivityPlatform.unity");
		ONBBJIBPJKK<EFBEJOEMLPE>(OPAIOHOAACK.Lounge, "Assets/ArtsResource/Scene/Aimo/06Aimo_Dorm/06Aimo_Dorm.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<DIBMBKPGCBG>(OPAIOHOAACK.DormEntrance, "Assets/ArtsResource/Scene/Aimo/09Aimo_Recreation_Deck/09Aimo_Recreation_Deck.unity");
		ONBBJIBPJKK<HEPFKLCBIDB>(OPAIOHOAACK.LoveVow, "Assets/ArtsResource/Scene/Aimo/09Aimo_Love_Vow/09Aimo_Love_Vow.unity", OHFDBPPNDNM: true, HDHBIKMLEON: true);
		ONBBJIBPJKK<KDEJACJBLMM>(OPAIOHOAACK.WeaponShowRoom, "Assets/ArtsResource/Scene/Aimo/09Aimo_Weapon_Showroom/09Aimo_Weapon_Showroom.unity", OHFDBPPNDNM: true, HDHBIKMLEON: true);
		ONBBJIBPJKK<HLGPCIGKCPK>(OPAIOHOAACK.T0BG, "Assets/ArtsResource/Scene/Aimo/02Aimo_Command_BG/T0BG_villa01/T0BG_villa01.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<OOGILLBKFDC>(OPAIOHOAACK.ActivityKittyCafe, "Assets/ArtsResource/Scene/ThemeActivity/ActivityKittyCafe/Activity_KittyCafe2.unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<DGCLALMJPMC>(OPAIOHOAACK.Handmade, "Assets/ArtsResource/Scene/Aimo/09Aimo_Handmade_Item_Showroom/09Aimo_Handmade_Item_Showroom.unity", OHFDBPPNDNM: true, HDHBIKMLEON: true);
		ONBBJIBPJKK<JMBHGGADBFM>(OPAIOHOAACK.RemouldPattern, "Assets/ArtsResource/Scene/Aimo/08Aimo_Remoulding_Pattern/08Aimo_Remoulding_Pattern.unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<BHCPPIICEPK>(OPAIOHOAACK.Lobby, "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby/01Aimo_Combination/01Aimo_Lobby_Running.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<PEJOMCFBPFO>(OPAIOHOAACK.LobbyGachaGunShow, "Assets/ArtsResource/Scene/Aimo/02Aimo_Command_BG/T0BG_villa01/T0BG_villa01.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<MNPNAOBCNKD>(OPAIOHOAACK.LobbyGacha, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/clothes_gacha/Lobby_clothes_gacha.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<OCGMHJNOILF>(OPAIOHOAACK.LobbyASMR, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/Lobby_ASMR_Safehouse07B/Lobby_ASMR_Safehouse07B.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<CMHIGDPFADD>(OPAIOHOAACK.LobbyCompoundAnim, "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby/01Aimo_Combination/01Aimo_Lobby_Running.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<IBCGBDKBJGM>(OPAIOHOAACK.FurnitureShow, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/FurnitureStore/Lobby_FurnitureStore.unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<EPHKMPCABKJ>(OPAIOHOAACK.LobbyWeaponDetail, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/illustrated_handbook/Lobby_handbook_weapon.unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<NOAPMHABIBF>(OPAIOHOAACK.LobbyHandmadeDetail, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/illustrated_handbook/Lobby_handbook_handmade.unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<NOAPMHABIBF>(OPAIOHOAACK.LobbyHandmadeDetail, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/illustrated_handbook/Lobby_handbook_handmade.unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<JALPLGNPMME>(OPAIOHOAACK.LobbyCafeLevelUp, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/Lobby_Cafe_Buff_LevelUp/Lobby_Cafe_Buff_LevelUp.unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<PKBPHFLMMIO>(OPAIOHOAACK.LobbyCookLevelUp, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/Lobby_Cook_Buff_LevelUp/Lobby_Cook_Buff_LevelUp.unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<MNLGMLLGCCK>(OPAIOHOAACK.GameNewbie, "Assets/ArtsResource/Scene/Newbie/GameNewbie.unity");
		ONBBJIBPJKK<JLEIEIHGFHH>(OPAIOHOAACK.GuildWarFactionSupport, "Assets/ArtsResource/Scene/Aimo/04Aimo_Training_Platform/04Aimo_Training_Platform.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<HEPEOCAANDF>(OPAIOHOAACK.Lobby_Dual_Scene_LevaSSR02, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/Lobby_Dual_Scene_LevaSSR02/Lobby_Dual_Scene_LevaSSR02.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<HEPEOCAANDF>(OPAIOHOAACK.Lobby_Dual_Scene_SpringfieldSSR03, "Assets/ArtsResource/Scene/Aimo/05Aimo_MiniInteract/Lobby_Dual_Scene_SpringfieldSSR03/Lobby_Dual_Scene_SpringfieldSSR03.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<AMMNOFAGAJP>(OPAIOHOAACK.LobbyWedding, "Assets/ArtsResource/Scene/LobbyWedding/LobbyWedding.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<BDJAJIFPHMF>(OPAIOHOAACK.Regress, "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby/01Aimo_Public_Lobby/01Aimo_Public_Lobby_GFMB.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<JDLIKLIDHNC>(OPAIOHOAACK.DarKov, "Assets/Scene/DarKov.unity");
		ONBBJIBPJKK<EHGLIJGLNNO>(OPAIOHOAACK.DarKovAdditive, "Assets/Scene/DarKov.unity");
		ONBBJIBPJKK<HFGECEDBIFI>(OPAIOHOAACK.DarKovTeamShow, "Assets/ArtsResource/Scene/ES_Login/ES_System_Squad/ES_System_Squad.unity", OHFDBPPNDNM: false, HDHBIKMLEON: true);
		ONBBJIBPJKK<BIKHJNADLGI>(OPAIOHOAACK.DarKovMainShow, "Assets/ArtsResource/Scene/ES_Login/ES_MainIn/ES_MainIn.unity", OHFDBPPNDNM: true, HDHBIKMLEON: true);
		ONBBJIBPJKK<DNMJJIELKON>(OPAIOHOAACK.CharacterTimelineTest, "Assets/ArtsResource/Scene/Aimo/04Aimo_Training_Platform/04Aimo_Training_Platform.unity", OHFDBPPNDNM: true);
		ONBBJIBPJKK<KBLBHGJFCBP>(OPAIOHOAACK.Empty, "Assets/Scene/Empty.unity");
		BJAHNHPMBOO();
		Singleton<MessageSystemEx>.Instance.AddListener(4014u, OJKFNFLHLFO);
		Singleton<MessageSystemEx>.Instance.AddListener(1424u, CJEDJGPCBEG);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
	}

	public void NBFMCEFFAPD(Action<GameObject> NBMEINEPCOJ)
	{
		HEGONEFDBIJ CS_0024_003C_003E8__locals2 = new HEGONEFDBIJ();
		CS_0024_003C_003E8__locals2.onComplete = NBMEINEPCOJ;
		HOJGBMLLGMN(OPAIOHOAACK.GunGetShowSSR, (IMHOCDOPHBO baseScene) =>
		{
			CS_0024_003C_003E8__locals2.onComplete((baseScene as ONEHDAKBKHM)?.HIKBJIPOPDG);
		}, JMJGIJNECIN: false);
	}

	public JMONJFCHFJH MNOABFLJNDA(bool KLPOLAPCBLG = true, bool KFAEDMADGKO = false)
	{
		if (LOADBBADNNB is CLGELBDAINI)
		{
			return null;
		}
		OEOEHHODOMN oEOEHHODOMN = new OEOEHHODOMN(NEIMAKABDLE.get_Item(OPAIOHOAACK.HallScene).JFALKJFCCDE);
		int num = 10;
		int num2 = 0;
		if (DMAIBPDOCDD.NLLDHFAACJG != null)
		{
			num = DMAIBPDOCDD.NLLDHFAACJG.AIIEFCPAAPD;
			num2 = DMAIBPDOCDD.NLLDHFAACJG.KMMKCHBBEIL;
		}
		oEOEHHODOMN.HPBNKJPDKIC("darKovParam", (object)new BPEAMOHJAAJ
		{
			OBABGIKACIM = 999999u,
			KAAJGHLDADN = (uint)((num * 60 + num2) * 60),
			KCLNHFELMPA = 0u
		});
		return CGPFHCFLGKE(OPAIOHOAACK.HallScene, oEOEHHODOMN, KLPOLAPCBLG, JBHNDMEFFFM: true, LODPNJFOIBN.UIESExploreLoadingPanel, KFAEDMADGKO);
	}

	public NJAHFIIIBEB.BFPBGKGEHGH GHAHPKLCJBD(FAFCPDMBAPK HJDGGGCNJIA, object JDFPLHBOOLC, bool KLPOLAPCBLG = true, bool JBHNDMEFFFM = false, LoadSceneMode AFEGDGALILF = LoadSceneMode.Single, JMONJFCHFJH PBOKJDDBOJO = null)
	{
		if (!Enum.TryParse<OPAIOHOAACK>(HJDGGGCNJIA.NKKCCBDHBKB, ignoreCase: true, out var result))
		{
			result = LOADBBADNNB.OPAIOHOAACK;
		}
		OEOEHHODOMN oEOEHHODOMN = new OEOEHHODOMN(NEIMAKABDLE.get_Item(result).JFALKJFCCDE);
		if (JDFPLHBOOLC != null)
		{
			oEOEHHODOMN.HPBNKJPDKIC("SceneParams", JDFPLHBOOLC);
		}
		ICBDFCLCDCG iCBDFCLCDCG = GDNCKFJNCEJ(result, oEOEHHODOMN, KLPOLAPCBLG, JBHNDMEFFFM, LODPNJFOIBN.ChangeSceneLoadingPanel, AFEGDGALILF);
		iCBDFCLCDCG.IJDIFIPOIJO = HJDGGGCNJIA;
		if (AFEGDGALILF == LoadSceneMode.Additive)
		{
			NJAHFIIIBEB.BFPBGKGEHGH result2 = HOJGBMLLGMN(result, iCBDFCLCDCG, out var PLDNADKNAIA);
			if (PLDNADKNAIA == MMEKPANJAHC.Loaded)
			{
				Singleton<KOOODOBOGBA>.Instance.JBDMIPAMLKH(HJDGGGCNJIA.OBHOMLEBHMD, JDFPLHBOOLC);
			}
			return result2;
		}
		if (Singleton<FBMILMFLJFI>.Instance.KDPEOLDOFIM == result)
		{
			Singleton<KOOODOBOGBA>.Instance.JBDMIPAMLKH(HJDGGGCNJIA.OBHOMLEBHMD, JDFPLHBOOLC);
			return null;
		}
		return CGPFHCFLGKE(result, iCBDFCLCDCG);
	}

	public void CLFPPLOHJMP(uint AGKADOCAFLD)
	{
		FANDBEMGLCM(OPAIOHOAACK.LobbyASMR);
	}

	public JMONJFCHFJH ANOGCMLCEMN(HNOIJIAPLAD DMLAAAJAFLL, bool GOLHHIBEAII = false, bool MELHJAGDAJC = true, Dictionary<uint, HFMDMMDOOMO> EJMHKMLMGBC = null, GFLKEGMPCBF PBOFDIFKCJM = null, bool BFGOONLLBCE = false)
	{
		if (BFGOONLLBCE)
		{
			LoggerHelper.Error("[BattlePerformance] Battle performance mode requires DEBUG_MODEL and must not run with PERF_DEBUG.");
			MessageBox.ShowMidBtn("无法进入性能测试模式", "空场性能测试模式仅支持 DEBUG_MODEL 且未启用 PERF_DEBUG 的调试包。");
			return null;
		}
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("TestMode", (object)true);
		oEOEHHODOMN.HPBNKJPDKIC("Restart", (object)GOLHHIBEAII);
		oEOEHHODOMN.HPBNKJPDKIC("LoadConfigData", (object)MELHJAGDAJC);
		oEOEHHODOMN.HPBNKJPDKIC("OfflineEnemyData", (object)EJMHKMLMGBC);
		oEOEHHODOMN.HPBNKJPDKIC("CoverageConfig", (object)PBOFDIFKCJM);
		return CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public void DKKLMFIKDFC()
	{
		ONEHDAKBKHM oNEHDAKBKHM = FCEJBCNIDFE<ONEHDAKBKHM>();
		if (oNEHDAKBKHM != null)
		{
			LOMMDGKGONB(oNEHDAKBKHM);
		}
	}

	public bool LOMMDGKGONB(IMHOCDOPHBO IMHOCDOPHBO)
	{
		LOMMDGKGONB(IMHOCDOPHBO.OPAIOHOAACK);
		return true;
	}

	public JMONJFCHFJH AGLLKLJOKMM(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, uint EMOAEIIAJCD, RepeatedField<uint> ECIEEIFPAII, RepeatedField<uint> LGOOCBGEKBM, bool EOCNBIFFJHL = false)
	{
		if (!EOCNBIFFJHL)
		{
			return null;
		}
		StageOther stageOther = new StageOther();
		ENPIKKCGFPP eNPIKKCGFPP = new ENPIKKCGFPP();
		eNPIKKCGFPP.MFLABPHCKND = EMOAEIIAJCD;
		stageOther.Guild = eNPIKKCGFPP;
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)stageOther);
		oEOEHHODOMN.HPBNKJPDKIC("TestMode", (object)true);
		oEOEHHODOMN.HPBNKJPDKIC("GuildBattleGMBuffList", (object)ECIEEIFPAII);
		oEOEHHODOMN.HPBNKJPDKIC("ExpandMissionGodSkillIds", (object)LGOOCBGEKBM);
		oEOEHHODOMN.HPBNKJPDKIC("GuildBattleGMMode", (object)true);
		return CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public void BMKOEBPEOPK(Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		HOJGBMLLGMN(OPAIOHOAACK.MiniGameTpsShootShow, NBMEINEPCOJ, JMJGIJNECIN: false);
	}

	protected void GPMAIGALJFJ(OPAIOHOAACK JGBOAKPBELI)
	{
		NEIMAKABDLE.Remove(JGBOAKPBELI);
	}

	public void OCKONGHABKM()
	{
		FANDBEMGLCM(OPAIOHOAACK.LobbyGachaGunShow);
	}

	public void APNKHONCMLM(HNOIJIAPLAD DMLAAAJAFLL, FKFKDJLOKDK FAGMGGJEEDO, uint BNFDLPKJGHE = 0u, bool GOLHHIBEAII = false)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (ushort)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid field token*/;
			}
			if (/*Error near IL_004e: Stack underflow*/ <= /*Error near IL_004e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0053: Stack underflow*/ == /*Error near IL_0053: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0058: Stack underflow*/ < /*Error near IL_0058: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_005a: Stack underflow*/ <= /*Error near IL_005a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_005e: Stack underflow*/ <= /*Error near IL_005c: Stack underflow*/+ (byte)/*Error near IL_005b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0060: Stack underflow*/ != /*Error near IL_0060: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0065: Stack underflow*/ >= /*Error near IL_0065: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5.8003747E-16f;
		}
	}

	public void ODCADDIBDKM(Action<IMHOCDOPHBO> NBMEINEPCOJ)
	{
		HOJGBMLLGMN(OPAIOHOAACK.LoveVow, NBMEINEPCOJ);
	}

	public void MPDANKKLJFC(OPAIOHOAACK IHDOLLGDFEG)
	{
		IMHOCDOPHBO iMHOCDOPHBO = DDPMPLIMHKC(IHDOLLGDFEG);
		if (iMHOCDOPHBO != null)
		{
			MPDANKKLJFC(iMHOCDOPHBO);
		}
	}

	public BLOBNPIIHGI JNLMBECAKGB()
	{
		return FCEJBCNIDFE(OPAIOHOAACK.DarkZoneMachinery) as BLOBNPIIHGI;
	}

	public void PCBBDGAIFOF(OPAIOHOAACK IHDOLLGDFEG)
	{
		if (IHDOLLGDFEG == OPAIOHOAACK.None)
		{
			return;
		}
		Singleton<DAKEBNIBNDP>.Instance.GDHIPADGMGF(IHDOLLGDFEG);
		JDGKGFPHOFJ = OIFHJLCBDCL;
		OIFHJLCBDCL = IHDOLLGDFEG;
		LoggerHelper.Info("SceneSystem SwitchVisible:" + IHDOLLGDFEG);
		IMHOCDOPHBO iMHOCDOPHBO = null;
		foreach (IMHOCDOPHBO item in Singleton<DAKEBNIBNDP>.Instance.EEDOHLAAKJD)
		{
			if (item.OPAIOHOAACK == IHDOLLGDFEG)
			{
				iMHOCDOPHBO = item;
			}
			else
			{
				item.FCHGPGONDMM(KGLHBNLBMMA: false);
			}
		}
		if (iMHOCDOPHBO != null)
		{
			iMHOCDOPHBO.FCHGPGONDMM(KGLHBNLBMMA: true);
			iMHOCDOPHBO.KNHCFMMCAAJ();
		}
	}

	public void LADJEOPPLMH(bool KLPOLAPCBLG = true, bool CBNCMFIAABF = false, Action JJKNCOLEFOO = null)
	{
		LobbyHelper.isSceneDayNightSwitching = true;
		if (LobbyHelper.CPNLJKGNMAK() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AFPJBABPMGM();
		}
		LobbyHelper.MFLOMKLHODD();
		OEOEHHODOMN iAFDJEGAPCB = (CBNCMFIAABF ? PEHOPHCOFIE() : MOGKHLNBHJG());
		CGPFHCFLGKE(OPAIOHOAACK.Lobby, iAFDJEGAPCB, KLPOLAPCBLG, JBHNDMEFFFM: false, LODPNJFOIBN.UILobbyTransitionLoadingPanel, KFAEDMADGKO: false, JJKNCOLEFOO);
		HFKAEGCLGKO.GMMDHBMHBLH();
	}

	public void AKHBLDNGFKB(BHCPPIICEPK.MBIGNIIIGFK BLBAOLKJKLI, bool KLPOLAPCBLG = true, LODPNJFOIBN JJFGONGCLPA = LODPNJFOIBN.UILobbyLoadingPanel)
	{
		LobbyHelper.MFLOMKLHODD();
		OEOEHHODOMN iAFDJEGAPCB = MOGKHLNBHJG(BLBAOLKJKLI);
		CGPFHCFLGKE(OPAIOHOAACK.Lobby, iAFDJEGAPCB, KLPOLAPCBLG, KLPOLAPCBLG, JJFGONGCLPA);
		HFKAEGCLGKO.GMMDHBMHBLH();
	}

	public NJAHFIIIBEB.BFPBGKGEHGH HOJGBMLLGMN(OPAIOHOAACK IHDOLLGDFEG, ICBDFCLCDCG IAFDJEGAPCB, out MMEKPANJAHC PLDNADKNAIA, Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		IMHOCDOPHBO iMHOCDOPHBO = FCEJBCNIDFE(IHDOLLGDFEG);
		if (OIFHJLCBDCL == IHDOLLGDFEG && iMHOCDOPHBO != null)
		{
			PLDNADKNAIA = MMEKPANJAHC.Loaded;
			NBMEINEPCOJ.OIGDDKFNLFK(iMHOCDOPHBO);
			return null;
		}
		PLDNADKNAIA = Singleton<DAKEBNIBNDP>.Instance.JGPPBJDNMEE(IHDOLLGDFEG);
		return Singleton<DAKEBNIBNDP>.Instance.KKOJCGCFJPP(IAFDJEGAPCB, NBMEINEPCOJ);
	}

	public void GJEJAFBDBEP<T>(OPAIOHOAACK JGBOAKPBELI, string EHPLDGOLFJJ, bool OHFDBPPNDNM = false, bool HDHBIKMLEON = false) where T : IMHOCDOPHBO, new()
	{
		if (!NEIMAKABDLE.ContainsKey(JGBOAKPBELI))
		{
			ONBBJIBPJKK<T>(JGBOAKPBELI, EHPLDGOLFJJ, OHFDBPPNDNM, HDHBIKMLEON);
		}
		else
		{
			NEIMAKABDLE.set_Item(JGBOAKPBELI, new BMPEMEFFIAJ(EHPLDGOLFJJ, typeof(T), OHFDBPPNDNM, HDHBIKMLEON));
		}
	}

	private void ONBBJIBPJKK<T>(OPAIOHOAACK JGBOAKPBELI, string EHPLDGOLFJJ, bool OHFDBPPNDNM = false, bool HDHBIKMLEON = false) where T : IMHOCDOPHBO, new()
	{
		if (!NEIMAKABDLE.ContainsKey(JGBOAKPBELI))
		{
			BMPEMEFFIAJ value = new BMPEMEFFIAJ(EHPLDGOLFJJ, typeof(T), OHFDBPPNDNM, HDHBIKMLEON);
			NEIMAKABDLE.Add(JGBOAKPBELI, value);
		}
	}

	public void GEIOABBAJIF(bool KLPOLAPCBLG = true, bool CBNCMFIAABF = false, LODPNJFOIBN JJFGONGCLPA = LODPNJFOIBN.UILobbyLoadingPanel, bool JEOLLHJBFCF = false, Action AIPADEINGEH = null, bool FPKDIKNHGGK = false, int GHGFIPMOBGN = 0)
	{
		LobbyHelper.MFLOMKLHODD();
		OEOEHHODOMN oEOEHHODOMN = (CBNCMFIAABF ? PEHOPHCOFIE() : MOGKHLNBHJG());
		BHCPPIICEPK.MBIGNIIIGFK obj = oEOEHHODOMN.JOKJKBCBJAG(BHCPPIICEPK.MBIGNIIIGFK.JJHIEGJDPCP) as BHCPPIICEPK.MBIGNIIIGFK;
		obj.JEOLLHJBFCF = JEOLLHJBFCF;
		obj.AIPADEINGEH = AIPADEINGEH;
		obj.FPKDIKNHGGK = FPKDIKNHGGK;
		obj.GHGFIPMOBGN = GHGFIPMOBGN;
		CGPFHCFLGKE(OPAIOHOAACK.Lobby, oEOEHHODOMN, KLPOLAPCBLG, JBHNDMEFFFM: false, JJFGONGCLPA);
		HFKAEGCLGKO.GMMDHBMHBLH();
	}

	public PEJOMCFBPFO OIHGIAIPHKI()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<PEJOMCFBPFO>();
	}

	public JMONJFCHFJH HHPBMINKLMM(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, uint EMOAEIIAJCD, RepeatedField<uint> ECIEEIFPAII, bool KENDHBLOKBB = false, bool FGLMOKPIEGA = false, int KHHLIBCGHOO = 0, List<int> FOHICGJKBGK = null, List<List<uint>> EKHEOGNONEG = null, RepeatedField<uint> OAEKKHHOCNO = null, RepeatedField<uint> HNLBIGJCNJM = null, List<uint> JHHFOACJHAO = null)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		oEOEHHODOMN.HPBNKJPDKIC("ExpandMissionID", (object)EMOAEIIAJCD);
		oEOEHHODOMN.HPBNKJPDKIC("ExpandMissionBuffIDs", (object)ECIEEIFPAII);
		oEOEHHODOMN.HPBNKJPDKIC("TestMode", (object)KENDHBLOKBB);
		oEOEHHODOMN.HPBNKJPDKIC("TestModeWithNormalStage", (object)FGLMOKPIEGA);
		oEOEHHODOMN.HPBNKJPDKIC("ExpandUniteChapterItemIndex", (object)KHHLIBCGHOO);
		oEOEHHODOMN.HPBNKJPDKIC("ExpandUniteSupportFormationIds", (object)FOHICGJKBGK);
		oEOEHHODOMN.HPBNKJPDKIC("ExpandUniteLineUpGunIds", (object)EKHEOGNONEG);
		oEOEHHODOMN.HPBNKJPDKIC("ExpandUniteTwoBuffIds", (object)OAEKKHHOCNO);
		oEOEHHODOMN.HPBNKJPDKIC("ExpandUniteOneBuffIds", (object)HNLBIGJCNJM);
		oEOEHHODOMN.HPBNKJPDKIC("ExpandUniteFormationIds", (object)JHHFOACJHAO);
		return CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public void PDFOFJLAOKE(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, bool GOLHHIBEAII = false, StageOther FAGMGGJEEDO = null)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ulong)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Not a type handle*/;
		}
	}

	private ICBDFCLCDCG GDNCKFJNCEJ(OPAIOHOAACK IHDOLLGDFEG, OEOEHHODOMN IAFDJEGAPCB, bool KLPOLAPCBLG, bool KIJHMLFLGIF, LODPNJFOIBN JJFGONGCLPA, LoadSceneMode AFEGDGALILF, bool JMJGIJNECIN = true)
	{
		return new ICBDFCLCDCG(IAFDJEGAPCB ?? new OEOEHHODOMN(NEIMAKABDLE.get_Item(IHDOLLGDFEG).JFALKJFCCDE), IHDOLLGDFEG, NEIMAKABDLE.get_Item(IHDOLLGDFEG), KLPOLAPCBLG, KIJHMLFLGIF, JJFGONGCLPA, AFEGDGALILF, JMJGIJNECIN);
	}

	public bool GJFPFPPEKKF()
	{
		IMHOCDOPHBO lOADBBADNNB = LOADBBADNNB;
		if (lOADBBADNNB != null && lOADBBADNNB.OCBKAFDGGAJ() == OPAIOHOAACK.Login)
		{
			return true;
		}
		return false;
	}

	public CLGELBDAINI PKNMDDKMCLH()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<CLGELBDAINI>();
	}

	public DNEMEEEFBHE KPKIGHFCJMA(OPAIOHOAACK APBMHNGGEEC)
	{
		if (!JFAPAPKDNFE.TryGetValue(APBMHNGGEEC, out var value))
		{
			value = new DNEMEEEFBHE(APBMHNGGEEC);
			JFAPAPKDNFE.Add(APBMHNGGEEC, value);
		}
		return value;
	}

	public JMONJFCHFJH OPDJJJAIAIL()
	{
		if (KDPEOLDOFIM == OPAIOHOAACK.Empty)
		{
			return null;
		}
		return CGPFHCFLGKE(OPAIOHOAACK.Empty);
	}

	public JMONJFCHFJH CGPFHCFLGKE(OPAIOHOAACK IHDOLLGDFEG, OEOEHHODOMN IAFDJEGAPCB = null, bool KLPOLAPCBLG = true, bool JBHNDMEFFFM = false, LODPNJFOIBN JJFGONGCLPA = LODPNJFOIBN.ChangeSceneLoadingPanel, bool KFAEDMADGKO = false, Action JJKNCOLEFOO = null)
	{
		if (IHDOLLGDFEG == OPAIOHOAACK.Battle && IAFDJEGAPCB.JOKJKBCBJAG("StageData") is HNOIJIAPLAD hNOIJIAPLAD && !ResUtils.JEIECDHIJAK(hNOIJIAPLAD))
		{
			Singleton<GLPNLDJOLPF>.Instance.LMCFOKBMDBB(hNOIJIAPLAD.IHCHOJFOAAJ);
			return null;
		}
		ICBDFCLCDCG jOODEOIFMLG = GDNCKFJNCEJ(IHDOLLGDFEG, IAFDJEGAPCB, KLPOLAPCBLG, JBHNDMEFFFM, JJFGONGCLPA, LoadSceneMode.Single);
		return CGPFHCFLGKE(IHDOLLGDFEG, jOODEOIFMLG, KFAEDMADGKO, JJKNCOLEFOO);
	}

	public void JMKPLJPJOLJ(uint JBNLGMDCFFI, bool CDCIGEKOOIN = false)
	{
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);
		if (dataById != null)
		{
			BILLOKFHGNK iAFDJEGAPCB = new BILLOKFHGNK(dataById, CDCIGEKOOIN);
			CGPFHCFLGKE(OPAIOHOAACK.Chess, iAFDJEGAPCB);
		}
	}

	public void EFBJOCDDKAM(HNOIJIAPLAD DMLAAAJAFLL, OJKLJBHFLLF HBPIDIGCCAA, StageOther AKBBDBGCBGD, bool NNGNJHHMKAJ = false)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)HBPIDIGCCAA);
		oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)AKBBDBGCBGD);
		oEOEHHODOMN.HPBNKJPDKIC("TestMode", (object)NNGNJHHMKAJ);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public JMONJFCHFJH JEGIBILCEJL()
	{
		return HOJGBMLLGMN(OPAIOHOAACK.GuildWarFactionSupport, null, JMJGIJNECIN: false);
	}

	public void JIMHHEIHPMN()
	{
		PCBBDGAIFOF(KDPEOLDOFIM);
	}

	public JMONJFCHFJH MCADJIIJLLM(bool KLPOLAPCBLG = true, bool KFAEDMADGKO = false)
	{
		if (LOADBBADNNB is CLGELBDAINI)
		{
			return null;
		}
		return CGPFHCFLGKE(OPAIOHOAACK.HallScene, null, KLPOLAPCBLG, JBHNDMEFFFM: true, LODPNJFOIBN.UILobbyLoadingPanel, KFAEDMADGKO);
	}

	public void NEKNNKFCHEE(HNOIJIAPLAD DMLAAAJAFLL, uint BNFDLPKJGHE = 0u, bool GOLHHIBEAII = false, StageOther FAGMGGJEEDO = null)
	{
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(DMLAAAJAFLL);
		oEOEHHODOMN.HPBNKJPDKIC("StageData", (object)DMLAAAJAFLL);
		OJKLJBHFLLF iMBDBDFDNLH = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(DMLAAAJAFLL.IHCHOJFOAAJ);
		oEOEHHODOMN.HPBNKJPDKIC("StageRecord", (object)iMBDBDFDNLH);
		if (BNFDLPKJGHE != 0)
		{
			oEOEHHODOMN.HPBNKJPDKIC("StageAssociatedId", (object)BNFDLPKJGHE);
		}
		oEOEHHODOMN.HPBNKJPDKIC("Restart", (object)GOLHHIBEAII);
		oEOEHHODOMN.HPBNKJPDKIC("StageOther", (object)FAGMGGJEEDO);
		CGPFHCFLGKE(OPAIOHOAACK.Battle, oEOEHHODOMN);
	}

	public bool PPENOKDBFHC()
	{
		IMHOCDOPHBO lOADBBADNNB = LOADBBADNNB;
		if (lOADBBADNNB != null && lOADBBADNNB.OCBKAFDGGAJ() == OPAIOHOAACK.DarkSpace)
		{
			return true;
		}
		return false;
	}

	public bool FANDBEMGLCM(OPAIOHOAACK IHDOLLGDFEG, Action<AsyncOperation> MGHDIDGGBOH = null)
	{
		Singleton<DAKEBNIBNDP>.Instance.AFJJDKBNKKI(IHDOLLGDFEG, MGHDIDGGBOH);
		return true;
	}

	public void NADHFNAAKFP(Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			GJEJAFBDBEP<BJGHBBBGPND>(OPAIOHOAACK.MiniGameMotorcycleShow, "Assets/ArtsResource/MNgame/MNgame_Motorcycle/Scene/MNgame_motorcycle01/Scene_Motor_Room/Scene_Motor_Room_GFMB.unity");
		}
		else
		{
			GJEJAFBDBEP<BJGHBBBGPND>(OPAIOHOAACK.MiniGameMotorcycleShow, "Assets/ArtsResource/MNgame/MNgame_Motorcycle/Scene/MNgame_motorcycle01/Scene_Motor_Room/Scene_Motor_Room_GFPC.unity");
		}
		HOJGBMLLGMN(OPAIOHOAACK.MiniGameMotorcycleShow, NBMEINEPCOJ, JMJGIJNECIN: false);
	}

	public OEOEHHODOMN PEHOPHCOFIE()
	{
		OPAIOHOAACK key = OPAIOHOAACK.Lobby;
		OEOEHHODOMN oEOEHHODOMN = new OEOEHHODOMN(NEIMAKABDLE.get_Item(key).JFALKJFCCDE);
		BHCPPIICEPK.MBIGNIIIGFK mBIGNIIIGFK = new BHCPPIICEPK.MBIGNIIIGFK();
		oEOEHHODOMN.HPBNKJPDKIC(BHCPPIICEPK.MBIGNIIIGFK.JJHIEGJDPCP, (object)mBIGNIIIGFK);
		uint cPODAAABELI = LobbyHelper.PFFKOHAEOAM(GHAPCJECKGP: true, out var APPCOPHKGAG);
		mBIGNIIIGFK.CPODAAABELI = cPODAAABELI;
		mBIGNIIIGFK.APPCOPHKGAG = APPCOPHKGAG;
		return oEOEHHODOMN;
	}

	public void COPJEHPHKFD()
	{
		CGPFHCFLGKE(OPAIOHOAACK.LobbyMiniGameDoodle);
	}

	public void GIFCFIJJBJH()
	{
		CGPFHCFLGKE(OPAIOHOAACK.AudioChecker);
	}

	public BJGHBBBGPND HDMEPDOKBDP()
	{
		return Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<BJGHBBBGPND>();
	}

	public void NPIHNNMKMJO()
	{
		HOJGBMLLGMN(OPAIOHOAACK.LobbyWedding);
	}

	public OEOEHHODOMN MOGKHLNBHJG(BHCPPIICEPK.MBIGNIIIGFK ALHLHCLJJML)
	{
		OPAIOHOAACK key = OPAIOHOAACK.Lobby;
		OEOEHHODOMN result = new OEOEHHODOMN(NEIMAKABDLE.get_Item(key).JFALKJFCCDE) { [BHCPPIICEPK.MBIGNIIIGFK.JJHIEGJDPCP] = ALHLHCLJJML };
		if (ALHLHCLJJML.CPODAAABELI == 0)
		{
			ALHLHCLJJML.CPODAAABELI = LobbyHelper.PFFKOHAEOAM(GHAPCJECKGP: false, out var _);
		}
		return result;
	}

	public JMONJFCHFJH HOJGBMLLGMN(OPAIOHOAACK IHDOLLGDFEG, Action<IMHOCDOPHBO> NBMEINEPCOJ = null, bool JMJGIJNECIN = true)
	{
		HOJGBMLLGMN(IHDOLLGDFEG, out var CALAGKJPPDG, NBMEINEPCOJ, JMJGIJNECIN);
		return CALAGKJPPDG;
	}

	public void OOGPONGIJDP(NAOGBCEJCKK HGLGMKFJAKM)
	{
		string text = HGLGMKFJAKM.DGKHOLGDEGE;
		OEOEHHODOMN oEOEHHODOMN = new DFPPPHEOEMK(text, NLHLGOCIKCJ._EDIT);
		oEOEHHODOMN.HPBNKJPDKIC("darKovSceneName", (object)text);
		oEOEHHODOMN.HPBNKJPDKIC("darKovScenePlayer", (object)HGLGMKFJAKM.CPKBPLNJJAK);
		oEOEHHODOMN.HPBNKJPDKIC("darKovParam", (object)new BPEAMOHJAAJ
		{
			OBABGIKACIM = HGLGMKFJAKM.HJIANIHGBOK,
			OKGPKENFCEK = HGLGMKFJAKM.OKGPKENFCEK,
			DMMMCJNEBOB = text
		});
		HGLGMKFJAKM.MLHOCLGCGDI();
		LODPNJFOIBN jJFGONGCLPA = (HGLGMKFJAKM.HGBBGCEMIAB ? LODPNJFOIBN.UIESMapLoadingPanel : LODPNJFOIBN.UIESExploreLoadingPanel);
		CGPFHCFLGKE(OPAIOHOAACK.DarKov, oEOEHHODOMN, KLPOLAPCBLG: true, JBHNDMEFFFM: false, jJFGONGCLPA);
	}

	public void FPDOHJJKDJK(Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		HOJGBMLLGMN(OPAIOHOAACK.WeaponShowRoom, NBMEINEPCOJ);
	}

	public void FGHOGDJMLMJ(OPAIOHOAACK FHDLBDNJBBA)
	{
		switch (FHDLBDNJBBA)
		{
		case OPAIOHOAACK.Lobby:
		{
			BHCPPIICEPK bHCPPIICEPK = Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<BHCPPIICEPK>();
			bHCPPIICEPK?.KFLIDJDIOIC(JLDANEKNAAH: true);
			Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<IBCGBDKBJGM>()?.KFLIDJDIOIC(JLDANEKNAAH: false);
			if (bHCPPIICEPK != null)
			{
				SceneManager.SetActiveScene(SceneManager.GetSceneByName(bHCPPIICEPK.DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault()));
			}
			break;
		}
		case OPAIOHOAACK.FurnitureShow:
		{
			Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<BHCPPIICEPK>()?.KFLIDJDIOIC(JLDANEKNAAH: false);
			IBCGBDKBJGM iBCGBDKBJGM = Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB<IBCGBDKBJGM>();
			iBCGBDKBJGM?.KFLIDJDIOIC(JLDANEKNAAH: true);
			if (iBCGBDKBJGM != null)
			{
				SceneManager.SetActiveScene(SceneManager.GetSceneByName(iBCGBDKBJGM.DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault()));
			}
			break;
		}
		}
	}

	public JMONJFCHFJH GAIIMOCPJBH()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(33008u, null);
		Singleton<DMAIBPDOCDD>.Instance.LMMLHJJCAIA();
		FontUtils.CHCHKCKFPON();
		if (GJFPFPPEKKF())
		{
			return null;
		}
		return BJKFHFJDLJA();
	}

	public void ICBOHJPBEPC(uint FGGOFDJBDKM, uint FCPGFIFHLFO, KLDJMLMACHB KKLDDNLAGHN, bool KLPOLAPCBLG = true)
	{
		ADBIJHANKAM CS_0024_003C_003E8__locals13 = new ADBIJHANKAM();
		CS_0024_003C_003E8__locals13.furnitureId = FCPGFIFHLFO;
		CS_0024_003C_003E8__locals13.interactionType = KKLDDNLAGHN;
		CS_0024_003C_003E8__locals13.roomId = FGGOFDJBDKM;
		if (LOADBBADNNB is BHCPPIICEPK)
		{
			if (CS_0024_003C_003E8__locals13.roomId == MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.4f, () =>
				{
					Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(CS_0024_003C_003E8__locals13.furnitureId).MALGHODLJGG(CS_0024_003C_003E8__locals13.interactionType);
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object o) =>
					{
						_ = 6;
						/*Error near IL_0001: Unknown opcode: 0xE5*/;
					});
				});
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.4f, () =>
			{
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
				Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, (DNJBEJGCEKM message) =>
				{
					// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
					Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, CS_0024_003C_003E8__locals13.OLABJMIDFPI);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(CS_0024_003C_003E8__locals13.furnitureId).MALGHODLJGG(CS_0024_003C_003E8__locals13.interactionType);
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object o) =>
					{
						_ = 6;
						/*Error near IL_0001: Unknown opcode: 0xE5*/;
					});
				});
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals13.roomId);
			});
		}
		else
		{
			LobbyHelper.MFLOMKLHODD();
			OEOEHHODOMN oEOEHHODOMN = MOGKHLNBHJG(CS_0024_003C_003E8__locals13.roomId);
			BHCPPIICEPK.MBIGNIIIGFK obj = oEOEHHODOMN.JOKJKBCBJAG(BHCPPIICEPK.MBIGNIIIGFK.JJHIEGJDPCP) as BHCPPIICEPK.MBIGNIIIGFK;
			obj.JEGOBGHDOMA = CS_0024_003C_003E8__locals13.furnitureId;
			obj.KKLDDNLAGHN = CS_0024_003C_003E8__locals13.interactionType;
			CGPFHCFLGKE(OPAIOHOAACK.Lobby, oEOEHHODOMN, KLPOLAPCBLG, KLPOLAPCBLG, LODPNJFOIBN.UILobbyLoadingPanel);
		}
	}

	public void AMNHCOFGHKD()
	{
	}

	public void KNIMLPHPINM(uint NAJIIMOICOE = 1001u)
	{
		BPFLPDBCAJM.IMEHFOJFKKB.BADFOAMAPOA(NAJIIMOICOE);
		CGPFHCFLGKE(OPAIOHOAACK.CandyCatch);
	}

	public JMONJFCHFJH AGONDLCKNOI(LLPHMABKIKL BHOGADKFOCF, POAGNKEACJG PAPJDGEPNMB, Action<Action, bool, bool> NBMEINEPCOJ, bool CELMLDNPNDJ = false, bool FJHIADICLKM = false, bool MIJOBIEIBDJ = true, Action<IONHDDLBOPP.KIDMALPAHNE> NOAAAOPBEDD = null, Dictionary<string, uint> GGNEIDIDMEI = null, bool GLJODAEEPPA = false)
	{
		OEOEHHODOMN oEOEHHODOMN = new OEOEHHODOMN(NEIMAKABDLE.get_Item(OPAIOHOAACK.AVG).JFALKJFCCDE);
		oEOEHHODOMN.HPBNKJPDKIC("PlotId", (object)BHOGADKFOCF);
		oEOEHHODOMN.HPBNKJPDKIC("OnComplete", (object)NBMEINEPCOJ);
		oEOEHHODOMN.HPBNKJPDKIC("AVGBattleState", (object)PAPJDGEPNMB);
		oEOEHHODOMN.HPBNKJPDKIC("SceneParams", (object)CELMLDNPNDJ);
		oEOEHHODOMN.HPBNKJPDKIC("AutoCloseAvg", (object)FJHIADICLKM);
		oEOEHHODOMN.HPBNKJPDKIC("ReadAvgConfig", (object)MIJOBIEIBDJ);
		oEOEHHODOMN.HPBNKJPDKIC("AvgEndInfoCB", (object)NOAAAOPBEDD);
		oEOEHHODOMN.HPBNKJPDKIC("AvgParams", (object)GGNEIDIDMEI);
		oEOEHHODOMN.HPBNKJPDKIC("AvgCameraBackgroundClear", (object)GLJODAEEPPA);
		MMEKPANJAHC PLDNADKNAIA;
		return HOJGBMLLGMN(OPAIOHOAACK.AVG, oEOEHHODOMN, out PLDNADKNAIA, null, JMJGIJNECIN: false);
	}

	public void DNIHNGMNDIA(KDEAIPGBPNA HGLGMKFJAKM, NODFEJPDEFA JFBHGJJLGGF, uint JIIPEPEMJPO, uint DONIJOKCEHD, bool NNJJLHHLMCB, bool ACGKHACLKNN, bool GJANIHFOANF)
	{
		uint num = HGLGMKFJAKM.ELOAFFGENEI.OKGPKENFCEK;
		uint num2 = HGLGMKFJAKM.ELOAFFGENEI.BJHIGAPDGBP;
		GBDDENNDLIH iMBDBDFDNLH = HGLGMKFJAKM.KNMAACENFBP;
		string iMBDBDFDNLH2 = HGLGMKFJAKM.ELOAFFGENEI.LOFOELMBDBM.EFBNCCHMFCE;
		List<IJPCGKFCJDE> iMBDBDFDNLH3 = HGLGMKFJAKM.BDFOCHGIHLA.CGCMCJJEKCB();
		HGLGMKFJAKM.IKMPMFIAAHJ();
		PICDFLDFDMD dataById = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(num2);
		GCFGAIMOOPD dataById2 = LKPKEOCIFAI.HNHIICDIFNN.GetDataById(num);
		bool flag = dataById.KIDJJJFGLJE != 0;
		bool iMBDBDFDNLH4 = false;
		if (JFBHGJJLGGF == NODFEJPDEFA.DzCar)
		{
			NOGLOCMNNPG dataById3 = LKPKEOCIFAI.HNGKHKHEJIF.GetDataById(DONIJOKCEHD, ignoreEmpty: true);
			GBLPPLNNJKP obj = ((dataById3 != null) ? LKPKEOCIFAI.ADOMOOMLOKK.GetDataById(dataById3.MNBFCJFELOK, ignoreEmpty: true) : null);
			iMBDBDFDNLH4 = obj != null && obj.GNBMKGIBEHP == 1;
		}
		if (flag)
		{
		}
		OEOEHHODOMN oEOEHHODOMN = new IPLBBEFEDIP(dataById2.NKLOIHCAJOG);
		oEOEHHODOMN.HPBNKJPDKIC("darkSceneName", (object)iMBDBDFDNLH2);
		oEOEHHODOMN.HPBNKJPDKIC("darkSceneShowMap", (object)GJANIHFOANF);
		oEOEHHODOMN.HPBNKJPDKIC("darkScenePlayer", (object)iMBDBDFDNLH);
		oEOEHHODOMN.HPBNKJPDKIC("preloadMonsterPoint", (object)iMBDBDFDNLH3);
		oEOEHHODOMN.HPBNKJPDKIC("dzParam", (object)new PKEIDBJMCGH
		{
			OBABGIKACIM = num2,
			OKGPKENFCEK = num,
			HGBBGCEMIAB = NNJJLHHLMCB,
			NBENPAHOFLF = ACGKHACLKNN,
			OJAABOLCFIE = JFBHGJJLGGF,
			BJJDGJBHGNC = JIIPEPEMJPO,
			NIGNAOPNOIE = DONIJOKCEHD,
			NGDIOGHPBAM = flag,
			MBFMKFLMONM = iMBDBDFDNLH4
		});
		CGPFHCFLGKE(OPAIOHOAACK.DarkSpace, oEOEHHODOMN, KLPOLAPCBLG: true, JBHNDMEFFFM: false, LODPNJFOIBN.ChangeDarkSceneLoadingPanel);
	}

	public void FGNEMFCCPED(uint KDABBICNPDJ, uint PONAPKNNOBP, uint GLMHFKJLMDP)
	{
		MotorcycleGameManager.FKMANEOGAOF(KDABBICNPDJ, PONAPKNNOBP, GLMHFKJLMDP);
		CGPFHCFLGKE(OPAIOHOAACK.MiniGameMotorcycle);
	}

	public IMHOCDOPHBO FCEJBCNIDFE(OPAIOHOAACK PAPJDGEPNMB)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0x24*/;
	}
}
