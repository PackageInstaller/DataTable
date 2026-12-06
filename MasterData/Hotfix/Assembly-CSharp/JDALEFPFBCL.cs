using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Framework.Model;
using GF2.Message;
using Lobby.World;
using Lobby.World.Cameras;
using Lobby.World.Model;
using LogEngine;
using RootMotion.FinalIK;
using UI._3DModel.FacilityBarrack;
using UnityEngine;
using UnityEngine.Rendering;

public class JDALEFPFBCL : PNIJFNJEHDI
{
	[CompilerGenerated]
	private sealed class NNOMNCCKAED
	{
		public JDALEFPFBCL _003C_003E4__this;

		public bool useLastPlayerPos;

		public bool setPlayerPos;

		public Vector3 playerPos;

		public float playerRotateY;

		public uint defaultRoomId;

		public Action<GameObject> action;

		internal void CCHLPAFGGGL(GameObject go)
		{
			_003C_003E4__this.PLPOHJPFCAG = true;
			_003C_003E4__this.AKLDCCHDFFA = false;
			_003C_003E4__this.IMLPBHGJGIJ = false;
			_003C_003E4__this.AIHFPOGFCEN(go);
			if (useLastPlayerPos)
			{
				_003C_003E4__this.IMIJINHOBBO.transform.position = LobbyHelper.lastPlayerPosition;
				_003C_003E4__this.IMIJINHOBBO.transform.eulerAngles = LobbyHelper.lastPlayerRotate;
			}
			else if (setPlayerPos)
			{
				_003C_003E4__this.IMIJINHOBBO.transform.position = playerPos;
				_003C_003E4__this.IMIJINHOBBO.transform.eulerAngles = new Vector3(0f, playerRotateY, 0f);
			}
			else
			{
				_003C_003E4__this.FFFPIHNNEOK(defaultRoomId);
			}
			_003C_003E4__this.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
			if (_003C_003E4__this.AJJJFKNKCIC != 0 && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				_003C_003E4__this.ALIIMEMECCM(_003C_003E4__this.AJJJFKNKCIC, action);
			}
			else if (_003C_003E4__this.OAJFLHLJLDA != 0 && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				_003C_003E4__this.ALIIMEMECCM(0u, action, NINHIAKHIOK: true, 0u, _003C_003E4__this.OAJFLHLJLDA);
			}
			else
			{
				action?.Invoke(go);
			}
		}

		public NNOMNCCKAED()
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
	private sealed class PMGEBCAFCME
	{
		public LODCustomGroup lodCustomGroup;

		public JDALEFPFBCL _003C_003E4__this;

		public PMGEBCAFCME()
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

		internal void LEJKMNKCCMI()
		{
			lodCustomGroup.FOILKELLMPC(0);
			_003C_003E4__this.CMANGNJBCEG();
		}
	}

	[CompilerGenerated]
	private sealed class COCNLCGPFMA
	{
		public JDALEFPFBCL _003C_003E4__this;

		public bool isVisible;

		public COCNLCGPFMA()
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

		internal void ELNGMAHODGD()
		{
			if (_003C_003E4__this.AKLDCCHDFFA)
			{
				_003C_003E4__this.AEJHHAONNCO.enabled = false;
				_003C_003E4__this.GNMGPDNMHGN.enabled = false;
			}
			if (isVisible)
			{
				_003C_003E4__this.AEJHHAONNCO.NMHFALKNLKK();
			}
		}
	}

	[CompilerGenerated]
	private sealed class JEKBFAKBKKM
	{
		public JDALEFPFBCL _003C_003E4__this;

		public Action<GameObject> action;

		public bool forceRefresh;

		public JEKBFAKBKKM()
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

		internal void FAJIAHGODAL(GameObject go, bool changed)
		{
			if (changed | forceRefresh)
			{
				_003C_003E4__this.AIHFPOGFCEN(go, IBAHDAKHNDP: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.ICGAIJLPNJK();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.DFLGBCCOOJM();
				_003C_003E4__this.GPMBGMNJHEP();
			}
			action?.Invoke(go);
		}

		internal void HJPHENAKBKC(GameObject go)
		{
			_003C_003E4__this.PGDNIEKKAFK(go);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.DFLGBCCOOJM();
			action?.Invoke(go);
		}

		internal void BGFOCNIDPDO(GameObject go)
		{
			_003C_003E4__this.AIHFPOGFCEN(go, IBAHDAKHNDP: false, LKAHMMGPCIF: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.ICGAIJLPNJK();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.DFLGBCCOOJM();
			_003C_003E4__this.GPMBGMNJHEP();
			action?.Invoke(go);
		}
	}

	[CompilerGenerated]
	private sealed class BFCPPOOHFIF
	{
		public JDALEFPFBCL _003C_003E4__this;

		public Action<bool> callback;

		public BFCPPOOHFIF()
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

		internal void GCJFMDCFGIP(GameObject go)
		{
			bool flag = _003C_003E4__this.OPBFALBBDNO || _003C_003E4__this.GGBBBPHOCHO;
			if (flag)
			{
				_003C_003E4__this.KCOOOHNHCHK = go;
				_003C_003E4__this.KCOOOHNHCHK.KJKHOEOBEPE(!flag);
			}
			else
			{
				_003C_003E4__this.AIHFPOGFCEN(go);
				_003C_003E4__this.ALIIMEMECCM(0u);
			}
			callback?.Invoke(flag);
		}
	}

	[CompilerGenerated]
	private sealed class KELDFFDOFNA
	{
		public GameObject itemGameObject;

		internal bool HIEGPFMGACB(char c, int i)
		{
			if (c == 'P' && i + 1 < itemGameObject.name.Length && char.IsDigit(itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0)
			{
				return itemGameObject.name.get_Chars(i - 1) == '_';
			}
			return false;
		}

		public KELDFFDOFNA()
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
	private sealed class NDCIIKLBOCD
	{
		public GameObject commanderRoot;

		public CharacterController controller;

		public JDALEFPFBCL _003C_003E4__this;

		public float speedMultiply;

		internal void EMOFGIDIEPN(float height)
		{
			controller.height = height;
		}

		internal void HJINGKKDAIE(Vector3 scale)
		{
			commanderRoot.transform.localScale = scale;
		}

		public NDCIIKLBOCD()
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

		internal void DLGJDDPKEEG(GameObject model)
		{
			_003C_003E4__this.LFDIPBEFEPP.AJPBMBDFCJP(speedMultiply);
		}

		internal float IAGKMGKAMDN()
		{
			return controller.height;
		}

		internal void GMLPIEAAMFF(Vector3 center)
		{
			controller.center = center;
		}

		internal void NPDJLFELHMN(float radius)
		{
			controller.radius = radius;
		}

		internal Vector3 MLBAKPMOKPO()
		{
			return controller.center;
		}

		internal float ENCBMABIEFA()
		{
			return controller.radius;
		}

		internal Vector3 NEGNDNNEBIP()
		{
			return commanderRoot.transform.localScale;
		}
	}

	private GameObject IMIJINHOBBO;

	private GameObject KCOOOHNHCHK;

	private GameObject MADKJFPCENK;

	private GameObject FJNPBLJCMOA;

	public bool OPBFALBBDNO;

	public bool GGBBBPHOCHO;

	public bool KJDJPHNNPHF;

	private bool CJGJPOOPKNI;

	private DitherSetting AEJHHAONNCO;

	private DynamicBoneCollider MPDMOEFBBOG;

	private Animator MPPNHHAIKJH;

	private CharacterController GNMGPDNMHGN;

	private uint AJJJFKNKCIC;

	private uint OAJFLHLJLDA;

	[CompilerGenerated]
	private uint NMCOGBHHCEJ__BackingField;

	[CompilerGenerated]
	private LobbyCommanderLoader DLOOHNIJIBJ__BackingField;

	[CompilerGenerated]
	private LobbyCharacterController HLGCHEAPMDP__BackingField;

	public AOIIOEGJAAK ABJLEMKNPKB;

	public List<GPDCPOHFKPD> AKLNLMDDOOF = new List<GPDCPOHFKPD>();

	private static string BDGFKPOLIDD = "Effect_sum/Other/EFF_Command_Control_Change";

	private GameObject PCLADELMCLK;

	private static string DONEEFOLBPK = "Effect_sum/Aimo_Lobby/Lobby_interaction/EFF_Command_Clothes_Change_lobby";

	private GameObject MDCMACKMIGO;

	private ModelLgpBehaviour IEACMKBNCLB;

	private LookAtIKFixerLobby FBNFDGIHABG;

	private LookAtIK HOEFAEAPJFN;

	private Transform CCFBFMMMCDG;

	private Tweener EMGHKJGHGNK;

	private List<Tweener> FBPIHFLFDNK = new List<Tweener>();

	private bool PLPOHJPFCAG;

	private bool AKLDCCHDFFA;

	private bool IMLPBHGJGIJ;

	private InteractiveContourOutliner BBGGKJGPBKH;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private uint MEJIIMOPDPH = 100u;

	private uint MBLJCADPPOD = 100u;

	private uint LHEJAMMNELA;

	private uint DDDADEJIDHJ;

	private float OLNPODJJMKJ;

	private AJKNCHEJGEA GAHLFNMBDFB;

	public uint HDPGADLGMHH
	{
		[CompilerGenerated]
		get
		{
			return NMCOGBHHCEJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NMCOGBHHCEJ__BackingField = value;
		}
	}

	public LobbyCommanderLoader BNHJABBLDHJ
	{
		[CompilerGenerated]
		get
		{
			return DLOOHNIJIBJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DLOOHNIJIBJ__BackingField = value;
		}
	}

	public LobbyCharacterController LFDIPBEFEPP
	{
		[CompilerGenerated]
		get
		{
			return HLGCHEAPMDP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HLGCHEAPMDP__BackingField = value;
		}
	}

	public bool NFPCBJLKFBL => PLPOHJPFCAG;

	public void BCLBKFPDCKN(GameObject BPNAMLNEDMJ, uint KHDLPNAEHEJ, bool APPCOPHKGAG, bool HKHIBHNJOBM, Vector3 HGPJDIAPPIH, float KJLBHJLGBHI, Action<GameObject> EKKHGACDHMG = null)
	{
		NNOMNCCKAED CS_0024_003C_003E8__locals31 = new NNOMNCCKAED();
		CS_0024_003C_003E8__locals31._003C_003E4__this = this;
		CS_0024_003C_003E8__locals31.useLastPlayerPos = APPCOPHKGAG;
		CS_0024_003C_003E8__locals31.setPlayerPos = HKHIBHNJOBM;
		CS_0024_003C_003E8__locals31.playerPos = HGPJDIAPPIH;
		CS_0024_003C_003E8__locals31.playerRotateY = KJLBHJLGBHI;
		CS_0024_003C_003E8__locals31.defaultRoomId = KHDLPNAEHEJ;
		CS_0024_003C_003E8__locals31.action = EKKHGACDHMG;
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		IMIJINHOBBO = BPNAMLNEDMJ;
		IMIJINHOBBO.tag = "Player";
		LFDIPBEFEPP = IMIJINHOBBO.GGIKAPJFCNL<LobbyCharacterController>();
		LFDIPBEFEPP.enabled = true;
		GNMGPDNMHGN = IMIJINHOBBO.transform.GetComponent<CharacterController>();
		AEJHHAONNCO = IMIJINHOBBO.GGIKAPJFCNL<DitherSetting>();
		MPDMOEFBBOG = IMIJINHOBBO.GGIKAPJFCNL<DynamicBoneCollider>();
		MPDMOEFBBOG.m_Center = new Vector3(0f, 0.85f, 0f);
		MPDMOEFBBOG.m_Radius = 0.14f;
		MPDMOEFBBOG.m_Height = 1.35f;
		BNHJABBLDHJ = IMIJINHOBBO.GGIKAPJFCNL<LobbyCommanderLoader>();
		BNHJABBLDHJ.EPCJEBIBACP((GameObject go) =>
		{
			CS_0024_003C_003E8__locals31._003C_003E4__this.PLPOHJPFCAG = true;
			CS_0024_003C_003E8__locals31._003C_003E4__this.AKLDCCHDFFA = false;
			CS_0024_003C_003E8__locals31._003C_003E4__this.IMLPBHGJGIJ = false;
			CS_0024_003C_003E8__locals31._003C_003E4__this.AIHFPOGFCEN(go);
			if (CS_0024_003C_003E8__locals31.useLastPlayerPos)
			{
				CS_0024_003C_003E8__locals31._003C_003E4__this.IMIJINHOBBO.transform.position = LobbyHelper.lastPlayerPosition;
				CS_0024_003C_003E8__locals31._003C_003E4__this.IMIJINHOBBO.transform.eulerAngles = LobbyHelper.lastPlayerRotate;
			}
			else if (CS_0024_003C_003E8__locals31.setPlayerPos)
			{
				CS_0024_003C_003E8__locals31._003C_003E4__this.IMIJINHOBBO.transform.position = CS_0024_003C_003E8__locals31.playerPos;
				CS_0024_003C_003E8__locals31._003C_003E4__this.IMIJINHOBBO.transform.eulerAngles = new Vector3(0f, CS_0024_003C_003E8__locals31.playerRotateY, 0f);
			}
			else
			{
				CS_0024_003C_003E8__locals31._003C_003E4__this.FFFPIHNNEOK(CS_0024_003C_003E8__locals31.defaultRoomId);
			}
			CS_0024_003C_003E8__locals31._003C_003E4__this.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
			if (CS_0024_003C_003E8__locals31._003C_003E4__this.AJJJFKNKCIC != 0 && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				CS_0024_003C_003E8__locals31._003C_003E4__this.ALIIMEMECCM(CS_0024_003C_003E8__locals31._003C_003E4__this.AJJJFKNKCIC, CS_0024_003C_003E8__locals31.action);
			}
			else if (CS_0024_003C_003E8__locals31._003C_003E4__this.OAJFLHLJLDA != 0 && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				CS_0024_003C_003E8__locals31._003C_003E4__this.ALIIMEMECCM(0u, CS_0024_003C_003E8__locals31.action, NINHIAKHIOK: true, 0u, CS_0024_003C_003E8__locals31._003C_003E4__this.OAJFLHLJLDA);
			}
			else
			{
				CS_0024_003C_003E8__locals31.action?.Invoke(go);
			}
		});
	}

	public ModelBonesGroup IFOBEEGOJBB()
	{
		Transform transform = MBDKDOPCKAH();
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<ModelBonesGroup>();
	}

	[CompilerGenerated]
	private void MKCEDGAIFEF(float JNMGEKPDOCF)
	{
		CCFBFMMMCDG.transform.position = new Vector3(CCFBFMMMCDG.transform.position.x, JNMGEKPDOCF, CCFBFMMMCDG.transform.position.z);
	}

	public void JBOKJGFCNKG()
	{
		if (!(HOEFAEAPJFN == null))
		{
			HOEFAEAPJFN.solver.target = null;
			HOEFAEAPJFN.solver.IKPositionWeight = 0.01f;
		}
	}

	public void FJOCHNHAOLH(Vector3 OPADFCOKLIM, Vector3 GNGPBFGMHDI)
	{
		if (!(IMIJINHOBBO == null))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ExitInteractState, null, null);
			IDNGBGCMLIL(ICFJNIIILKJ.FreeMove);
			IMIJINHOBBO.transform.position = OPADFCOKLIM;
			IMIJINHOBBO.transform.eulerAngles = GNGPBFGMHDI;
			MonoSingleton<LobbyCameraFreeController>.IMEHFOJFKKB?.IFHHAKAMGGF();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.KMKOEOJNPEB();
		}
	}

	public void PGCDLCCLEJP(bool DJNBBCOAHGC)
	{
		if (HOEFAEAPJFN == null)
		{
			return;
		}
		if (!DJNBBCOAHGC)
		{
			if (FBNFDGIHABG != null)
			{
				FBNFDGIHABG.MEPKDJMPKCO = DJNBBCOAHGC;
			}
			else
			{
				HOEFAEAPJFN.solver.IKPositionWeight = 0.01f;
			}
			return;
		}
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform;
		HOEFAEAPJFN.enabled = true;
		if (null != FBNFDGIHABG)
		{
			FBNFDGIHABG.MEPKDJMPKCO = DJNBBCOAHGC;
		}
		else
		{
			HOEFAEAPJFN.solver.IKPositionWeight = 1f;
		}
		HOEFAEAPJFN.solver.target = transform;
	}

	[CompilerGenerated]
	private void FEADIDLIMBD(object BPHHALPPCME)
	{
		MEJIIMOPDPH = 100u;
		MBLJCADPPOD = 100u;
		LHEJAMMNELA = 0u;
		DDDADEJIDHJ = 0u;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NCNPLLKOMLN(COCGMCBLMKI: false);
		if (GGBBBPHOCHO)
		{
			DDDADEJIDHJ = BNHJABBLDHJ?.LAEENKPCGJE() ?? 0;
		}
		JAHFPKOHNLO();
	}

	public void GPMBGMNJHEP()
	{
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene && PLPOHJPFCAG)
		{
			if (PCLADELMCLK == null)
			{
				PCLADELMCLK = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(BDGFKPOLIDD);
				PCLADELMCLK.transform.SetParent(IMIJINHOBBO.transform, worldPositionStays: false);
			}
			if (PCLADELMCLK != null)
			{
				Vector3 worldPosition = new Vector3(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.position.x, PCLADELMCLK.transform.position.y, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.position.z);
				PCLADELMCLK.transform.LookAt(worldPosition);
				PCLADELMCLK.SetActive(value: false);
				PCLADELMCLK.SetActive(value: true);
			}
		}
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyModelGameObjectCreate, MJCIJGBDMKH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyModelGameObjectDestroy, MKNNKBCHHPB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.ChangeGunLobbySkinOrPart, IMMDBOJLLIA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.ChangeHelenaFlowerPart, HCIEFLKFNIA);
		NFHOIIJEGGK();
		NAAPLBGIPGN();
		if (BNHJABBLDHJ != null)
		{
			KCOOOHNHCHK = null;
			MADKJFPCENK = null;
			BNHJABBLDHJ.GEBBFPOCCLA();
		}
		if (PCLADELMCLK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PCLADELMCLK);
			PCLADELMCLK = null;
		}
		if (MDCMACKMIGO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MDCMACKMIGO);
			MDCMACKMIGO = null;
		}
		if (IMIJINHOBBO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IMIJINHOBBO);
			IMIJINHOBBO = null;
		}
		if (ABJLEMKNPKB != null)
		{
			ABJLEMKNPKB.MHEEICBDOEE();
		}
	}

	public void FGGOBLEBCAP(bool NMBFAHLNFFF)
	{
		if (LFDIPBEFEPP != null)
		{
			LFDIPBEFEPP.AEELGCAMBPL();
			LFDIPBEFEPP.enabled = NMBFAHLNFFF;
		}
		CharacterController component = LFDIPBEFEPP.GetComponent<CharacterController>();
		if (component != null)
		{
			component.enabled = NMBFAHLNFFF;
		}
	}

	public uint KMAMEEAPIGE()
	{
		if (OPBFALBBDNO)
		{
			return BNHJABBLDHJ?.OOIICDELNGD() ?? 0;
		}
		if (GGBBBPHOCHO)
		{
			return BNHJABBLDHJ?.LAEENKPCGJE() ?? 0;
		}
		return 0u;
	}

	public void LJOPMMPDHCO(uint EFGNEKBGPIA = 0u, float LMPKNNDBFFF = 30f)
	{
		LHEJAMMNELA = EFGNEKBGPIA;
		OLNPODJJMKJ = LMPKNNDBFFF;
		MEJIIMOPDPH = 100u;
		MBLJCADPPOD = 100u;
		DDDADEJIDHJ = 0u;
		FILDKBGIMEK();
	}

	private void MJCIJGBDMKH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM is GPDCPOHFKPD item)
		{
			AKLNLMDDOOF.Add(item);
		}
	}

	public void CMANGNJBCEG()
	{
		if (HLFGMILLKNJ() == null)
		{
			return;
		}
		DormHideMeshInfo component = HLFGMILLKNJ().GetComponent<DormHideMeshInfo>();
		if (!(component != null) || !component.LobbyHideEnable)
		{
			return;
		}
		if (component.LobbyHideNodes != null && component.LobbyHideNodes.Count > 0)
		{
			foreach (Transform lobbyHideNode in component.LobbyHideNodes)
			{
				if (lobbyHideNode != null && lobbyHideNode.gameObject != null && !DFKNNHKDNHA(lobbyHideNode.gameObject))
				{
					lobbyHideNode.gameObject.SetActive(value: false);
				}
			}
		}
		if (component.LobbyShowNodes == null || component.LobbyShowNodes.Count <= 0)
		{
			return;
		}
		foreach (Transform lobbyShowNode in component.LobbyShowNodes)
		{
			if (lobbyShowNode != null && lobbyShowNode.gameObject != null && !DFKNNHKDNHA(lobbyShowNode.gameObject))
			{
				lobbyShowNode.gameObject.SetActive(value: true);
			}
		}
	}

	public void BFIHLAJFNAA(uint CLJKOPMDEHI)
	{
		OAJFLHLJLDA = CLJKOPMDEHI;
	}

	public void HGPOOODPEKF(uint GLMELCHINHI, Action<bool> JJKNCOLEFOO = null)
	{
		BFCPPOOHFIF CS_0024_003C_003E8__locals9 = new BFCPPOOHFIF();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.callback = JJKNCOLEFOO;
		BNHJABBLDHJ.EPCJEBIBACP((GameObject go) =>
		{
			bool flag = CS_0024_003C_003E8__locals9._003C_003E4__this.OPBFALBBDNO || CS_0024_003C_003E8__locals9._003C_003E4__this.GGBBBPHOCHO;
			if (flag)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.KCOOOHNHCHK = go;
				CS_0024_003C_003E8__locals9._003C_003E4__this.KCOOOHNHCHK.KJKHOEOBEPE(!flag);
			}
			else
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.AIHFPOGFCEN(go);
				CS_0024_003C_003E8__locals9._003C_003E4__this.ALIIMEMECCM(0u);
			}
			CS_0024_003C_003E8__locals9.callback?.Invoke(flag);
		});
	}

	[CompilerGenerated]
	private void ODOCDOLHEOP(float JNMGEKPDOCF)
	{
		CCFBFMMMCDG.transform.localPosition = new Vector3(0f, JNMGEKPDOCF, 0f);
	}

	private bool DFKNNHKDNHA(GameObject ELHJALOELPM)
	{
		KELDFFDOFNA CS_0024_003C_003E8__locals5 = new KELDFFDOFNA();
		CS_0024_003C_003E8__locals5.itemGameObject = ELHJALOELPM;
		return CS_0024_003C_003E8__locals5.itemGameObject.name.Where((char c, int i) => c == 'P' && i + 1 < CS_0024_003C_003E8__locals5.itemGameObject.name.Length && char.IsDigit(CS_0024_003C_003E8__locals5.itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0 && CS_0024_003C_003E8__locals5.itemGameObject.name.get_Chars(i - 1) == '_').Any();
	}

	[CompilerGenerated]
	private float FPBGNKCLLLP()
	{
		return CCFBFMMMCDG.transform.position.y;
	}

	public void ALDDOODKMKP(bool LHAKAMMMCHM)
	{
		if (!(HLFGMILLKNJ() == null))
		{
			if (MPPNHHAIKJH == null)
			{
				MPPNHHAIKJH = HLFGMILLKNJ().GetComponent<Animator>();
			}
			if (MPPNHHAIKJH != null)
			{
				MPPNHHAIKJH.enabled = LHAKAMMMCHM;
			}
		}
	}

	public void FCHGPGONDMM(bool HAMJCPFIONN, bool NKHALCDMPBM = false, bool JJCDNPHLBPL = false)
	{
		COCNLCGPFMA CS_0024_003C_003E8__locals16 = new COCNLCGPFMA();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.isVisible = HAMJCPFIONN;
		LoggerHelper.Info($"[LobbyModelManager SetVisible]  From:{PLPOHJPFCAG},To:{CS_0024_003C_003E8__locals16.isVisible}, isAutoTrigger={NKHALCDMPBM}");
		if (HLFGMILLKNJ() == null)
		{
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			HLFGMILLKNJ().KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		bool aKLDCCHDFFA = AKLDCCHDFFA;
		if (NKHALCDMPBM)
		{
			IMLPBHGJGIJ = !CS_0024_003C_003E8__locals16.isVisible;
		}
		else
		{
			AKLDCCHDFFA = !CS_0024_003C_003E8__locals16.isVisible;
		}
		CS_0024_003C_003E8__locals16.isVisible = !AKLDCCHDFFA && !IMLPBHGJGIJ;
		if (PLPOHJPFCAG == CS_0024_003C_003E8__locals16.isVisible && aKLDCCHDFFA == AKLDCCHDFFA && !JJCDNPHLBPL)
		{
			return;
		}
		PLPOHJPFCAG = CS_0024_003C_003E8__locals16.isVisible;
		if (!HLFGMILLKNJ().activeSelf)
		{
			HLFGMILLKNJ().KJKHOEOBEPE(JLDANEKNAAH: true);
			LoggerHelper.Info($"LobbyModelManager SetVisible: commanderObj.SafeSetActive={true}");
		}
		OKBAIBDCGHD(CS_0024_003C_003E8__locals16.isVisible);
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.HMFAGAIFKNI<DIHHPLJBMMC>() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.HMFAGAIFKNI<OCNFGIPJLIE>())
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LHCPFPLEDLO(CS_0024_003C_003E8__locals16.isVisible);
		}
		AEJHHAONNCO.enabled = true;
		if (!AKLDCCHDFFA)
		{
			GNMGPDNMHGN.enabled = true;
		}
		AEJHHAONNCO.concealLerp = 0f;
		AEJHHAONNCO.enableHolographicScanline = false;
		AEJHHAONNCO.shouldHolographic = true;
		AEJHHAONNCO.HFAMJKHDJDC(CS_0024_003C_003E8__locals16.isVisible ? 0f : 1f, JJCDNPHLBPL ? 0f : 0.2f, MKHDLMMIPJG: false, () =>
		{
			if (CS_0024_003C_003E8__locals16._003C_003E4__this.AKLDCCHDFFA)
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.AEJHHAONNCO.enabled = false;
				CS_0024_003C_003E8__locals16._003C_003E4__this.GNMGPDNMHGN.enabled = false;
			}
			if (CS_0024_003C_003E8__locals16.isVisible)
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.AEJHHAONNCO.NMHFALKNLKK();
			}
		});
	}

	private void IMMDBOJLLIA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UILobbySkinChangePanel) && OPBFALBBDNO)
		{
			uint num = KMAMEEAPIGE();
			if (num != 0)
			{
				ALIIMEMECCM(num, null, NINHIAKHIOK: false);
			}
		}
	}

	public void LGDHPDCJOEI(GameObject IEELGIJIDAL)
	{
		InteractiveContourOutliner component = IEELGIJIDAL.GetComponent<InteractiveContourOutliner>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	public Vector3 BLHBGEOOKFB()
	{
		if (HLFGMILLKNJ() != null)
		{
			Transform transform = HLFGMILLKNJ().transform.Find("root/Root_M/Spine1_M/Spine2_M/Chest_M");
			if (transform != null)
			{
				return transform.position;
			}
		}
		return Vector3.up * 100000f;
	}

	public Transform MBDKDOPCKAH()
	{
		return HLFGMILLKNJ()?.transform;
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyModelGameObjectCreate, MJCIJGBDMKH);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyModelGameObjectDestroy, MKNNKBCHHPB);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.ChangeGunLobbySkinOrPart, IMMDBOJLLIA);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.ChangeHelenaFlowerPart, HCIEFLKFNIA);
		ABJLEMKNPKB = new AOIIOEGJAAK();
		ABJLEMKNPKB.FAGHHFMMNLH();
	}

	private void MCNJLJJLONN()
	{
		if (EMGHKJGHGNK != null)
		{
			EMGHKJGHGNK.Kill();
		}
	}

	public void IDNGBGCMLIL(ICFJNIIILKJ IEIEKAIKHMB)
	{
		if (!(HLFGMILLKNJ() == null))
		{
			LFDIPBEFEPP.LLIMJAAFKFE(IEIEKAIKHMB);
			if (IEIEKAIKHMB == ICFJNIIILKJ.FreeMove)
			{
				IMMHICLAOND(0u, DJNBBCOAHGC: false);
			}
		}
	}

	public void KNCCBJBFJKC()
	{
		GAHLFNMBDFB?.IJMGCDPDGDA();
	}

	public Transform DKBKEKJPPIJ()
	{
		ModelBonesGroup modelBonesGroup = IFOBEEGOJBB();
		if (modelBonesGroup != null)
		{
			return modelBonesGroup.Head;
		}
		return null;
	}

	[CompilerGenerated]
	private float CJLLJEIOKNN()
	{
		return CCFBFMMMCDG.transform.localPosition.y;
	}

	public Transform LBOBFOJNCCN()
	{
		if (LFDIPBEFEPP == null)
		{
			return null;
		}
		return LFDIPBEFEPP.transform;
	}

	public void FEJJDNKLDPN(bool NMBFAHLNFFF)
	{
		MorphController component = HLFGMILLKNJ().GetComponent<MorphController>();
		if (component != null)
		{
			component.EnableBlink = NMBFAHLNFFF;
		}
	}

	public void HIDHKDILFKE(uint CGCHCFGHIJD = 100u, uint PMDAEMDPKOE = 100u, float LMPKNNDBFFF = 30f)
	{
		MEJIIMOPDPH = CGCHCFGHIJD;
		MBLJCADPPOD = PMDAEMDPKOE;
		OLNPODJJMKJ = LMPKNNDBFFF;
		LHEJAMMNELA = 0u;
		DDDADEJIDHJ = 0u;
		FILDKBGIMEK();
	}

	public void AIHFPOGFCEN(GameObject BPNAMLNEDMJ, bool IBAHDAKHNDP = false, bool LKAHMMGPCIF = false)
	{
		PMGEBCAFCME CS_0024_003C_003E8__locals9 = new PMGEBCAFCME();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		if (KJDJPHNNPHF)
		{
			NFHOIIJEGGK();
		}
		OPBFALBBDNO = IBAHDAKHNDP;
		GGBBBPHOCHO = LKAHMMGPCIF;
		KJDJPHNNPHF = false;
		if (OPBFALBBDNO || GGBBBPHOCHO)
		{
			MADKJFPCENK = BPNAMLNEDMJ;
		}
		else
		{
			KCOOOHNHCHK = BPNAMLNEDMJ;
		}
		MADKJFPCENK.KJKHOEOBEPE((OPBFALBBDNO || GGBBBPHOCHO) && PLPOHJPFCAG);
		KCOOOHNHCHK.KJKHOEOBEPE(!OPBFALBBDNO && !GGBBBPHOCHO && PLPOHJPFCAG);
		if (MADKJFPCENK != null)
		{
			MADKJFPCENK.transform.localScale = Vector3.one;
		}
		KCOOOHNHCHK.transform.localScale = Vector3.one;
		EHBCAEMMEBP();
		CS_0024_003C_003E8__locals9.lodCustomGroup = BPNAMLNEDMJ.GetComponent<LODCustomGroup>();
		if (CS_0024_003C_003E8__locals9.lodCustomGroup != null)
		{
			CS_0024_003C_003E8__locals9.lodCustomGroup.EnableIfUsedforShadow = (int lod) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
			};
			CS_0024_003C_003E8__locals9.lodCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
			CS_0024_003C_003E8__locals9.lodCustomGroup.FMIGCLBEFLP(0, BOGLNCMNGGG: true, EEDDFJCHJJD: false, () =>
			{
				CS_0024_003C_003E8__locals9.lodCustomGroup.FOILKELLMPC(0);
				CS_0024_003C_003E8__locals9._003C_003E4__this.CMANGNJBCEG();
			});
			PDJIJCBFNHM.ILIFIPLCMDL(CS_0024_003C_003E8__locals9.lodCustomGroup);
		}
		foreach (Transform item in BPNAMLNEDMJ.transform.KOBFMKENBEE())
		{
			item.gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
		}
		BPNAMLNEDMJ.GGIKAPJFCNL<ModelAnimEvent>();
		if (OPBFALBBDNO)
		{
			GFAnimationEvent gFAnimationEvent = BPNAMLNEDMJ.GGIKAPJFCNL<GFAnimationEvent>();
			uint num = BNHJABBLDHJ.OOIICDELNGD();
			Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			EBIOPCOGKMC eBIOPCOGKMC = new EBIOPCOGKMC(Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(num).Item1, 0u);
			gFAnimationEvent.SetClothAudioId(eBIOPCOGKMC.FENBAALOJCE);
			gFAnimationEvent.SetFootAudioId(eBIOPCOGKMC.NBEKPNOJLFO);
		}
		IEACMKBNCLB = BPNAMLNEDMJ.transform.GetComponent<ModelLgpBehaviour>();
		FBNFDGIHABG = BPNAMLNEDMJ.transform.GGIKAPJFCNL<LookAtIKFixerLobby>();
		HOEFAEAPJFN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ODANILNFFHD();
		AEJHHAONNCO.DAIKNLPJHPG();
		LFDIPBEFEPP.KMAIMGOLBDB();
		LFDIPBEFEPP.NFGCDCPKKGJ();
		LFDIPBEFEPP.ONJHNNHMFGA();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.LPGHBBNLIFA();
	}

	public void PGDNIEKKAFK(GameObject BPNAMLNEDMJ)
	{
		KJDJPHNNPHF = true;
		FJNPBLJCMOA = BPNAMLNEDMJ;
		FJNPBLJCMOA.KJKHOEOBEPE(KJDJPHNNPHF);
		MADKJFPCENK.KJKHOEOBEPE(!KJDJPHNNPHF);
		KCOOOHNHCHK.KJKHOEOBEPE(!KJDJPHNNPHF);
		if (FJNPBLJCMOA != null)
		{
			FJNPBLJCMOA.transform.localScale = Vector3.one;
		}
		foreach (Transform item in BPNAMLNEDMJ.transform.KOBFMKENBEE())
		{
			item.gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
		}
		AEJHHAONNCO.DAIKNLPJHPG();
		EHBCAEMMEBP();
		LFDIPBEFEPP.EJFOLBHIILE(BNHJABBLDHJ.GDLPLBOOOCG());
	}

	public Transform LMDMPJDHPFP(bool ABGIDPCIHHI = false)
	{
		if ((CCFBFMMMCDG == null) | ABGIDPCIHHI)
		{
			EHBCAEMMEBP(ABGIDPCIHHI);
		}
		return CCFBFMMMCDG;
	}

	public uint MBNJNCHOOPF()
	{
		if (HDPGADLGMHH != 0)
		{
			return HDPGADLGMHH;
		}
		return 1001u;
	}

	public void AMMPNGBHOLB(bool DOPNDNCHIAB)
	{
		if (!(LFDIPBEFEPP == null))
		{
			LFDIPBEFEPP.EFCPNBONHIF(DOPNDNCHIAB);
		}
	}

	public ModelLgpBehaviour HOGOCBOBDEI()
	{
		return IEACMKBNCLB;
	}

	public void ALIIMEMECCM(uint GLMHFKJLMDP, Action<GameObject> EKKHGACDHMG = null, bool NINHIAKHIOK = true, uint EFGNEKBGPIA = 0u, uint CLJKOPMDEHI = 0u)
	{
		JEKBFAKBKKM CS_0024_003C_003E8__locals13 = new JEKBFAKBKKM();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals13.forceRefresh = NINHIAKHIOK;
		JBOKJGFCNKG();
		if (CLJKOPMDEHI != 0)
		{
			LoggerHelper.Info($"切换到Npc形象：npcId={CLJKOPMDEHI}");
			BNHJABBLDHJ.GCIKANAFBMI(CLJKOPMDEHI, (GameObject go) =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.AIHFPOGFCEN(go, IBAHDAKHNDP: false, LKAHMMGPCIF: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.ICGAIJLPNJK();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.DFLGBCCOOJM();
				CS_0024_003C_003E8__locals13._003C_003E4__this.GPMBGMNJHEP();
				CS_0024_003C_003E8__locals13.action?.Invoke(go);
			});
			return;
		}
		if (EFGNEKBGPIA != 0)
		{
			LoggerHelper.Info($"切换到非人形形象：{EFGNEKBGPIA}");
			BNHJABBLDHJ.MLABIMBCMLK(EFGNEKBGPIA, (GameObject go) =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.PGDNIEKKAFK(go);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.DFLGBCCOOJM();
				CS_0024_003C_003E8__locals13.action?.Invoke(go);
			});
			return;
		}
		if (GLMHFKJLMDP == 0)
		{
			LoggerHelper.Info("切换到默认指挥官形象");
			BNHJABBLDHJ.OOOAGKENBGL();
			AIHFPOGFCEN(KCOOOHNHCHK);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.ICGAIJLPNJK();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.DFLGBCCOOJM();
			GPMBGMNJHEP();
			CS_0024_003C_003E8__locals13.action?.Invoke(KCOOOHNHCHK);
			return;
		}
		LoggerHelper.Info($"切换到其他人形操控：{GLMHFKJLMDP}");
		BNHJABBLDHJ.ECEFINGMFHL(GLMHFKJLMDP, (GameObject go, bool changed) =>
		{
			if (changed | CS_0024_003C_003E8__locals13.forceRefresh)
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.AIHFPOGFCEN(go, IBAHDAKHNDP: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.ICGAIJLPNJK();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.DFLGBCCOOJM();
				CS_0024_003C_003E8__locals13._003C_003E4__this.GPMBGMNJHEP();
			}
			CS_0024_003C_003E8__locals13.action?.Invoke(go);
		});
	}

	public Transform KFOFDOFCALK(PIMILFHPNJI LNCJGPEEMGD)
	{
		if (IEACMKBNCLB != null)
		{
			return IEACMKBNCLB.EDMBEPIGOKE(LNCJGPEEMGD);
		}
		return null;
	}

	public void CBAJALFPDOL(uint GHBFIPLHELO, uint LDOKOOMOGGG)
	{
		Singleton<FHBNACNALEO>.Instance.IHFMKAOBLLA(GHBFIPLHELO);
	}

	public Transform PPGEMFFIDEL(string IDCDGIOHPGO)
	{
		Transform transform = MBDKDOPCKAH();
		if (transform == null)
		{
			return null;
		}
		return transform.Find(IDCDGIOHPGO);
	}

	public void FFFPIHNNEOK(uint FGGOFDJBDKM)
	{
		if (IMIJINHOBBO == null)
		{
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ExitInteractState, null, null);
		IDNGBGCMLIL(ICFJNIIILKJ.FreeMove);
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById != null)
		{
			if (dataById.OFGOLHHNPDF.Count >= 3)
			{
				Vector3 position = new Vector3((float)dataById.OFGOLHHNPDF[0], (float)dataById.OFGOLHHNPDF[1], (float)dataById.OFGOLHHNPDF[2]);
				IMIJINHOBBO.transform.position = position;
			}
			if (dataById.JBGIGHGOMDM.Count >= 3)
			{
				Vector3 eulerAngles = new Vector3((float)dataById.JBGIGHGOMDM[0], (float)dataById.JBGIGHGOMDM[1], (float)dataById.JBGIGHGOMDM[2]);
				IMIJINHOBBO.transform.eulerAngles = eulerAngles;
			}
		}
		MonoSingleton<LobbyCameraFreeController>.IMEHFOJFKKB?.IFHHAKAMGGF();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.KMKOEOJNPEB();
	}

	public void AGHPPJKMKIN(bool HAMJCPFIONN)
	{
		LoggerHelper.Info($"[LobbyModelManager SetVisible][Immediately]:  From:{PLPOHJPFCAG},To:{HAMJCPFIONN}");
		if (!(HLFGMILLKNJ() == null))
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				HLFGMILLKNJ().KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			FCHGPGONDMM(HAMJCPFIONN, NKHALCDMPBM: false, JJCDNPHLBPL: true);
			HLFGMILLKNJ().KJKHOEOBEPE(PLPOHJPFCAG);
			LoggerHelper.Info($"LobbyModelManager SetVisibleImmediately: commanderObj.SafeSetActive={PLPOHJPFCAG}");
		}
	}

	public void GEEKAHDOMJH(GameObject IEELGIJIDAL)
	{
		LGDHPDCJOEI();
		InteractiveContourOutliner interactiveContourOutliner = IEELGIJIDAL.GetComponent<InteractiveContourOutliner>();
		if (interactiveContourOutliner == null)
		{
			interactiveContourOutliner = IEELGIJIDAL.gameObject.AddComponent<InteractiveContourOutliner>();
		}
		interactiveContourOutliner.enabled = true;
		BBGGKJGPBKH = interactiveContourOutliner;
		DMAIBPDOCDD.KHNJGALMAJD.NJLOFFMNKMH(GOFMHFCEKDM.LobbyHL);
	}

	public GameObject PKHPMBECICJ()
	{
		return IMIJINHOBBO;
	}

	public float ABAPLKEDCGI()
	{
		if (MEJIIMOPDPH >= 100)
		{
			return 1f;
		}
		return 100f / (float)MEJIIMOPDPH;
	}

	public ICFJNIIILKJ KGICGLGGDDJ()
	{
		return LFDIPBEFEPP.currentMoveState;
	}

	private float HDDPHCJJICD(int NAHKEOOAABM, float MJEELGKMLEH)
	{
		float num = 2f / MJEELGKMLEH;
		return (float)NAHKEOOAABM * num + (1f - Time.time * MJEELGKMLEH % 2f);
	}

	public void OKBAIBDCGHD(bool NMBFAHLNFFF)
	{
		SkinnedMeshRenderer[] array = HLFGMILLKNJ()?.GetComponentsInChildren<SkinnedMeshRenderer>();
		if (array == null || array.Length == 0)
		{
			return;
		}
		SkinnedMeshRenderer[] array2 = array;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array2)
		{
			if (!skinnedMeshRenderer.name.Contains("_trans"))
			{
				skinnedMeshRenderer.shadowCastingMode = (NMBFAHLNFFF ? ShadowCastingMode.On : ShadowCastingMode.Off);
			}
		}
	}

	public void NFHOIIJEGGK()
	{
		GAHLFNMBDFB?.OFCHJEBIIKP();
		GAHLFNMBDFB = null;
		MEJIIMOPDPH = 100u;
		MBLJCADPPOD = 100u;
		LHEJAMMNELA = 0u;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NCNPLLKOMLN(COCGMCBLMKI: false);
	}

	public void DJDALMEOJHN(GameObject IEELGIJIDAL)
	{
		LGDHPDCJOEI();
		InteractiveContourOutliner interactiveContourOutliner = IEELGIJIDAL.GetComponent<InteractiveContourOutliner>();
		if (interactiveContourOutliner == null)
		{
			interactiveContourOutliner = IEELGIJIDAL.gameObject.AddComponent<InteractiveContourOutliner>();
		}
		interactiveContourOutliner.enabled = true;
		BBGGKJGPBKH = interactiveContourOutliner;
		DMAIBPDOCDD.KHNJGALMAJD.NJLOFFMNKMH(GOFMHFCEKDM.LobbySelect);
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(HDDPHCJJICD(3, 1f), (object BPHHALPPCME) =>
		{
			LGDHPDCJOEI();
		});
	}

	public LookAtIK ODANILNFFHD()
	{
		Transform transform = MBDKDOPCKAH();
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<LookAtIK>();
	}

	public void EHBCAEMMEBP(bool IEKENHGJGHD = false)
	{
		MCNJLJJLONN();
		if (LFDIPBEFEPP == null)
		{
			return;
		}
		if (CCFBFMMMCDG == null)
		{
			CCFBFMMMCDG = new GameObject("CameraPoint").transform;
			CCFBFMMMCDG.SetParent(LFDIPBEFEPP.transform);
			float y = PPGEMFFIDEL("lgp_Chest")?.transform.localPosition.y ?? 1.3f;
			CCFBFMMMCDG.transform.localPosition = new Vector3(0f, y, 0f);
			return;
		}
		float num = PPGEMFFIDEL("lgp_Chest")?.transform.localPosition.y ?? 1.3f;
		if (IEKENHGJGHD)
		{
			CCFBFMMMCDG.transform.localPosition = new Vector3(0f, num, 0f);
			return;
		}
		EMGHKJGHGNK = DOTween.To(() => CCFBFMMMCDG.transform.localPosition.y, (float JNMGEKPDOCF) =>
		{
			CCFBFMMMCDG.transform.localPosition = new Vector3(0f, JNMGEKPDOCF, 0f);
		}, num, 1f).SetEase(Ease.InOutSine);
	}

	private void NAAPLBGIPGN()
	{
		foreach (Tweener item in FBPIHFLFDNK)
		{
			item.Kill();
		}
		FBPIHFLFDNK.Clear();
	}

	private void FILDKBGIMEK()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NCNPLLKOMLN(COCGMCBLMKI: true);
		JAHFPKOHNLO();
		GAHLFNMBDFB?.OFCHJEBIIKP();
		GAHLFNMBDFB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(OLNPODJJMKJ, (object BPHHALPPCME) =>
		{
			MEJIIMOPDPH = 100u;
			MBLJCADPPOD = 100u;
			LHEJAMMNELA = 0u;
			DDDADEJIDHJ = 0u;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NCNPLLKOMLN(COCGMCBLMKI: false);
			if (GGBBBPHOCHO)
			{
				DDDADEJIDHJ = BNHJABBLDHJ?.LAEENKPCGJE() ?? 0;
			}
			JAHFPKOHNLO();
		});
	}

	public DynamicBoneColliderBase FPCONPIFEKA()
	{
		return MPDMOEFBBOG;
	}

	public CharacterController HFAMAMNNIKP()
	{
		return LFDIPBEFEPP.GetComponent<CharacterController>();
	}

	public GameObject HLFGMILLKNJ()
	{
		if (KJDJPHNNPHF)
		{
			return FJNPBLJCMOA;
		}
		if (!OPBFALBBDNO && !GGBBBPHOCHO)
		{
			return KCOOOHNHCHK;
		}
		return MADKJFPCENK;
	}

	public void MFOBPJIEJHP(Vector3 OPADFCOKLIM, Vector3 GNGPBFGMHDI)
	{
		if (!(IMIJINHOBBO == null))
		{
			IMIJINHOBBO.transform.position = OPADFCOKLIM;
			IMIJINHOBBO.transform.eulerAngles = GNGPBFGMHDI;
			MonoSingleton<LobbyCameraFreeController>.IMEHFOJFKKB?.IFHHAKAMGGF();
			LFDIPBEFEPP.AEELGCAMBPL();
		}
	}

	public void ONFBKPJJJML()
	{
		if (CCFBFMMMCDG == null)
		{
			EHBCAEMMEBP(IEKENHGJGHD: true);
		}
		MCNJLJJLONN();
		float y = KFOFDOFCALK(PIMILFHPNJI.DzTeamCamera).position.y;
		EMGHKJGHGNK = DOTween.To(() => CCFBFMMMCDG.transform.position.y, (float JNMGEKPDOCF) =>
		{
			CCFBFMMMCDG.transform.position = new Vector3(CCFBFMMMCDG.transform.position.x, JNMGEKPDOCF, CCFBFMMMCDG.transform.position.z);
		}, y, 0.5f).SetEase(Ease.OutSine);
	}

	public void MMPMNJPNLMI(bool PBGNLEHEPMN, Action<GameObject> KPEPBMEJJOO = null)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			return;
		}
		if (!OPBFALBBDNO && !GGBBBPHOCHO && !CJGJPOOPKNI)
		{
			KPEPBMEJJOO?.Invoke(HLFGMILLKNJ());
			return;
		}
		CJGJPOOPKNI = PBGNLEHEPMN;
		if (PBGNLEHEPMN)
		{
			ALIIMEMECCM(0u, KPEPBMEJJOO);
		}
		else
		{
			ALIIMEMECCM(BNHJABBLDHJ?.OOIICDELNGD() ?? 0, KPEPBMEJJOO, NINHIAKHIOK: true, BNHJABBLDHJ?.GDLPLBOOOCG() ?? 0, BNHJABBLDHJ?.LAEENKPCGJE() ?? 0);
		}
	}

	private void MKNNKBCHHPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM is GPDCPOHFKPD item)
		{
			AKLNLMDDOOF.Remove(item);
		}
	}

	public uint HAOCDJKOFDL()
	{
		return AJJJFKNKCIC;
	}

	private void JAHFPKOHNLO()
	{
		NDCIIKLBOCD CS_0024_003C_003E8__locals16 = new NDCIIKLBOCD();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.commanderRoot = PKHPMBECICJ();
		if (CS_0024_003C_003E8__locals16.commanderRoot == null)
		{
			return;
		}
		NAAPLBGIPGN();
		TweenerCore<Vector3, Vector3, VectorOptions> item = DOTween.To(() => CS_0024_003C_003E8__locals16.commanderRoot.transform.localScale, (Vector3 scale) =>
		{
			CS_0024_003C_003E8__locals16.commanderRoot.transform.localScale = scale;
		}, Vector3.one * ((float)MEJIIMOPDPH / 100f), 0.3f).SetEase(Ease.InOutSine);
		FBPIHFLFDNK.Add(item);
		CS_0024_003C_003E8__locals16.controller = HFAMAMNNIKP();
		if (!(CS_0024_003C_003E8__locals16.controller == null))
		{
			float num = ((MEJIIMOPDPH < 100) ? (100f / (float)MEJIIMOPDPH) : 1f);
			TweenerCore<float, float, FloatOptions> item2 = DOTween.To(() => CS_0024_003C_003E8__locals16.controller.radius, (float radius) =>
			{
				CS_0024_003C_003E8__locals16.controller.radius = radius;
			}, 0.35f * num, 0.3f).SetEase(Ease.InOutSine);
			TweenerCore<float, float, FloatOptions> item3 = DOTween.To(() => CS_0024_003C_003E8__locals16.controller.height, (float height) =>
			{
				CS_0024_003C_003E8__locals16.controller.height = height;
			}, 1.8f * num, 0.3f).SetEase(Ease.InOutSine);
			TweenerCore<Vector3, Vector3, VectorOptions> item4 = DOTween.To(() => CS_0024_003C_003E8__locals16.controller.center, (Vector3 center) =>
			{
				CS_0024_003C_003E8__locals16.controller.center = center;
			}, new Vector3(0f, 0.9f * num, 0f), 0.3f).SetEase(Ease.InOutSine);
			FBPIHFLFDNK.Add(item2);
			FBPIHFLFDNK.Add(item3);
			FBPIHFLFDNK.Add(item4);
			CS_0024_003C_003E8__locals16.speedMultiply = (float)MBLJCADPPOD / 100f;
			ALIIMEMECCM(KMAMEEAPIGE(), (GameObject model) =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.LFDIPBEFEPP.AJPBMBDFCJP(CS_0024_003C_003E8__locals16.speedMultiply);
			}, NINHIAKHIOK: true, LHEJAMMNELA, DDDADEJIDHJ);
		}
	}

	public override void HDHBPLBCFEH()
	{
		base.HDHBPLBCFEH();
		IDNGBGCMLIL(ICFJNIIILKJ.FreeMove);
	}

	private void HCIEFLKFNIA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GGBBBPHOCHO)
		{
			BNHJABBLDHJ?.FLPGMMLBGGL();
			AEJHHAONNCO?.DAIKNLPJHPG();
		}
	}

	public void ELKAKJBPDFD(bool NMBFAHLNFFF)
	{
		BNHJABBLDHJ?.DFDFAHNEIDC(NMBFAHLNFFF);
	}

	[CompilerGenerated]
	private void EENAIKHOOJI(object BPHHALPPCME)
	{
		LGDHPDCJOEI();
	}

	public void IMMHICLAOND(uint AJOLKBDEEKI, bool DJNBBCOAHGC = true)
	{
		if (HOEFAEAPJFN == null)
		{
			return;
		}
		if (!DJNBBCOAHGC)
		{
			if (FBNFDGIHABG != null)
			{
				FBNFDGIHABG.MEPKDJMPKCO = DJNBBCOAHGC;
			}
			else
			{
				HOEFAEAPJFN.solver.IKPositionWeight = 0.01f;
			}
			return;
		}
		GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(AJOLKBDEEKI);
		if (gPDCPOHFKPD == null || !(gPDCPOHFKPD.LLJMDMEOLKJ != null))
		{
			return;
		}
		if (gPDCPOHFKPD.EJCKGNGCMLF != null && gPDCPOHFKPD.EJCKGNGCMLF.Head != null)
		{
			Transform head = gPDCPOHFKPD.EJCKGNGCMLF.Head;
			HOEFAEAPJFN.enabled = true;
			if (null != FBNFDGIHABG)
			{
				FBNFDGIHABG.MEPKDJMPKCO = DJNBBCOAHGC;
			}
			else
			{
				HOEFAEAPJFN.solver.IKPositionWeight = 1f;
			}
			HOEFAEAPJFN.solver.target = head;
		}
		else if (gPDCPOHFKPD.FMNOBCJOIOC != null)
		{
			Transform target = gPDCPOHFKPD.FMNOBCJOIOC.EDMBEPIGOKE(PIMILFHPNJI.HeadNode);
			HOEFAEAPJFN.enabled = true;
			if (null != FBNFDGIHABG)
			{
				FBNFDGIHABG.MEPKDJMPKCO = DJNBBCOAHGC;
			}
			else
			{
				HOEFAEAPJFN.solver.IKPositionWeight = 1f;
			}
			HOEFAEAPJFN.solver.target = target;
		}
	}

	public void MBFOGGDKIFN()
	{
		GAHLFNMBDFB?.GGEDAFGGFOG();
	}

	public void BMLELJKJPBE(Transform KIIMLDBHIII)
	{
		if (MDCMACKMIGO == null)
		{
			MDCMACKMIGO = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(DONEEFOLBPK);
		}
		if (!(MDCMACKMIGO == null))
		{
			MDCMACKMIGO.transform.position = KIIMLDBHIII.position;
			MDCMACKMIGO.transform.eulerAngles = KIIMLDBHIII.eulerAngles;
			MDCMACKMIGO.SetActive(value: false);
			MDCMACKMIGO.SetActive(value: true);
		}
	}

	public void NLDFGLOGCIC(uint PKHMDOPHNEA)
	{
		HDPGADLGMHH = PKHMDOPHNEA;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH)
			{
				HDPGADLGMHH = Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ.NAHEPDAHGII.DKLEGBBCFDO;
			}
			else if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF)
			{
				HDPGADLGMHH = Singleton<ELCLECKEIGP>.Instance.FFFKEHBDACI.NAHEPDAHGII.DKLEGBBCFDO;
			}
		}
	}

	public string NAAAOAMPGIP()
	{
		if (GGBBBPHOCHO)
		{
			uint num = BNHJABBLDHJ.LAEENKPCGJE();
			return LKPKEOCIFAI.EDNMADKKMCG.GetDataById(num).KDOFGHLOOCC;
		}
		if (!OPBFALBBDNO)
		{
			return NEHNHAKBBHB.FBJHJELNDKJ;
		}
		uint num2 = BNHJABBLDHJ.OOIICDELNGD();
		(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(num2);
		uint num3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(tuple.Item1)?.AHIMLLJCLLP ?? num2;
		return Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num3).FFHKAFDGNAD.KDOFGHLOOCC;
	}

	public void FIALNDPKNIC(uint ELABOKPGEAJ)
	{
		AJJJFKNKCIC = ELABOKPGEAJ;
	}

	public string BGACJJINPEP()
	{
		if (GGBBBPHOCHO)
		{
			uint num = BNHJABBLDHJ.LAEENKPCGJE();
			return LKPKEOCIFAI.EDNMADKKMCG.GetDataById(num).KDOFGHLOOCC;
		}
		if (!OPBFALBBDNO)
		{
			return NEHNHAKBBHB.FBJHJELNDKJ;
		}
		uint gLMHFKJLMDP = BNHJABBLDHJ.OOIICDELNGD();
		(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(gLMHFKJLMDP);
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(tuple.Item1);
		if (dataById != null)
		{
			return dataById.HACANAMJBIG;
		}
		return "";
	}

	public void LGDHPDCJOEI()
	{
		if (BBGGKJGPBKH != null)
		{
			BBGGKJGPBKH.enabled = false;
			BBGGKJGPBKH = null;
		}
	}

	public void HHJGFJKAKJM(Transform IEELGIJIDAL)
	{
		if (LFDIPBEFEPP == null)
		{
			return;
		}
		try
		{
			LFDIPBEFEPP.NGPKCDJFDFE(IEELGIJIDAL);
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public void LHLHDDLJBCA(float KKLLNAOJDIL)
	{
		if (LFDIPBEFEPP != null)
		{
			CharacterController component = LFDIPBEFEPP.GetComponent<CharacterController>();
			if (component != null)
			{
				component.radius = KKLLNAOJDIL;
			}
		}
	}
}
