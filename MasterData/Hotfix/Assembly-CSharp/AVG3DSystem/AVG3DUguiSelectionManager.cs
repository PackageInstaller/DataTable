using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace AVG3DSystem;

public class AVG3DUguiSelectionManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class LPJKMAGCOLN
	{
		public INFPEFNEJMB lobbyPartyMissionData;

		public FPMEMJGMAJF _003C_003E9__2;

		public LPJKMAGCOLN()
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

		internal void PCJDEHHCOHO(GameObject o)
		{
			Singleton<NFEBLKDCHJI>.Instance.JEBEDOJOAEM(lobbyPartyMissionData.MJBLFKOOPJB, (int code) =>
			{
				if (code == -1000001)
				{
					FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(lobbyPartyMissionData.MJBLFKOOPJB, EDBGJOMPJKN: true);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
			});
		}

		internal void ENAAMHAMEHF(int code)
		{
			if (code == -1000001)
			{
				FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(lobbyPartyMissionData.MJBLFKOOPJB, EDBGJOMPJKN: true);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
		}
	}

	private const AVG3DSelectionManager.LHPPDBPLIOO GHNNIOJALGH = AVG3DSelectionManager.LHPPDBPLIOO.KeyChoice;

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	protected GameObject inputManager;

	[SerializeField]
	protected List<GameObject> prefabList;

	[SerializeField]
	private Transform rootTrans;

	private VerticalLayoutGroup DEDMDADKINL;

	private CanvasGroup DOBGCNIGHBB;

	private List<KCMMHFIPHAK> FJCKKPPFOEF = new List<KCMMHFIPHAK>();

	private Button AOJOBCAHPNI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FJMEFBAEIMG;

	private Text GCCECLGBNNO;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild KAJIADBBMCL;

	private RectTransform OGMAMEIPADH;

	private RectTransform PCHNICBJBHH;

	private RectTransform BANMAPIFICH;

	private RectTransform GNPECIAKBHE;

	private RectTransform DMJCCIDEPAN;

	private RectTransform DCNABIDBBEB;

	private RectTransform POIHEFEKKOG;

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);

	public GameObject BDIHCPNKFOO => JGEJNDODHIP.MCJFCCOOKJM(this, ref inputManager);

	protected List<GameObject> AINBKBCEPEG => prefabList;

	protected Transform PPAMMFCNFMN => rootTrans;

	protected AVG3DSelectionManager DKNAPGFFHBI => engine.DKNAPGFFHBI;

	public VerticalLayoutGroup CHKAFKFPHIC => JGEJNDODHIP.FGHENAKNPKN(this, ref DEDMDADKINL);

	private CanvasGroup ADBIBNOJKBJ => JGEJNDODHIP.EDMFCKNEDOJ(gameObject, ref DOBGCNIGHBB);

	public List<KCMMHFIPHAK> OLDCFFCHHMK => FJCKKPPFOEF;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FJMEFBAEIMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Question");
		GCCECLGBNNO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTip");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		PCHNICBJBHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHome");
		BANMAPIFICH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBack");
		GNPECIAKBHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDescription");
		DMJCCIDEPAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTip");
		DCNABIDBBEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTopLeftBtn");
		POIHEFEKKOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Record");
	}

	public virtual void NGJKKOCHMFP(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		if (LHMPEPNHLIH != AVG3DSelectionManager.LHPPDBPLIOO.KeyChoice)
		{
			return;
		}
		OKPBBFCEMIP();
		ADBIBNOJKBJ.interactable = false;
		rootTrans.gameObject.SetActive(value: true);
		AOJOBCAHPNI = MHCKECCEIAH.LAHMENLJLNI(POIHEFEKKOG);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party && !Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF)
		{
			LPJKMAGCOLN CS_0024_003C_003E8__locals5 = new LPJKMAGCOLN();
			CS_0024_003C_003E8__locals5.lobbyPartyMissionData = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ;
			if (CS_0024_003C_003E8__locals5.lobbyPartyMissionData != null && CS_0024_003C_003E8__locals5.lobbyPartyMissionData.FHCNEMIIKKN)
			{
				MHCKECCEIAH.DCCGIKDBLPO(AOJOBCAHPNI).onClick = (GameObject o) =>
				{
					Singleton<NFEBLKDCHJI>.Instance.JEBEDOJOAEM(CS_0024_003C_003E8__locals5.lobbyPartyMissionData.MJBLFKOOPJB, (int code) =>
					{
						if (code == -1000001)
						{
							FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(CS_0024_003C_003E8__locals5.lobbyPartyMissionData.MJBLFKOOPJB, EDBGJOMPJKN: true);
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
						}
					});
				};
				AOJOBCAHPNI.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				AOJOBCAHPNI.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else if (AVG3DMainSystem.IMEHFOJFKKB.DKHLPPHHOFF())
		{
			AOJOBCAHPNI.KJKHOEOBEPE(JLDANEKNAAH: true);
			MHCKECCEIAH.DCCGIKDBLPO(AOJOBCAHPNI).onClick = (GameObject o) =>
			{
				FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(101u, EDBGJOMPJKN: true);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			};
		}
		else
		{
			AOJOBCAHPNI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public unsafe virtual void ENGADFKMDHK()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void Awake()
	{
		CABFAEFNFJI();
		DKNAPGFFHBI.BOOANDLFHCI.AddListener(BOOANDLFHCI);
		DKNAPGFFHBI.NGJKKOCHMFP.AddListener(NGJKKOCHMFP);
		DKNAPGFFHBI.CKFIHEGDMDL.AddListener(CKFIHEGDMDL);
		KGMHJINBNED();
	}

	public virtual void PGGIPMNNIKI()
	{
		gameObject.SetActive(value: true);
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
		DCNABIDBBEB.KJKHOEOBEPE(JLDANEKNAAH: false);
		POIHEFEKKOG.KJKHOEOBEPE(JLDANEKNAAH: true);
		foreach (KCMMHFIPHAK item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = true;
		}
	}

	public virtual void BOOANDLFHCI(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		foreach (KCMMHFIPHAK item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = false;
			item.MHEEICBDOEE();
		}
		OLDCFFCHHMK.Clear();
		rootTrans.gameObject.SetActive(value: false);
		BDIHCPNKFOO.SetActive(value: true);
	}

	protected virtual void KGMHJINBNED()
	{
		foreach (KCMMHFIPHAK item in OLDCFFCHHMK)
		{
			item.MHEEICBDOEE();
		}
		OLDCFFCHHMK.Clear();
		rootTrans.gameObject.SetActive(value: false);
		BDIHCPNKFOO.SetActive(value: true);
	}

	public virtual void CKFIHEGDMDL(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		if (LHMPEPNHLIH == AVG3DSelectionManager.LHPPDBPLIOO.KeyChoice)
		{
			ADBIBNOJKBJ.interactable = true;
		}
	}

	public virtual void JFDGPGHLCKL()
	{
		foreach (KCMMHFIPHAK item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = false;
		}
	}

	protected virtual void EEADMCGNGEA(HNKNNPGHGEH OIAPNLFMIFI)
	{
		string text = (OIAPNLFMIFI.MDOEPDEILIN as JCDIBFCJHKA).ODABMLGKIBL;
		if (JGEJNDODHIP.FNGCCMMKDEK(text))
		{
			text = OIAPNLFMIFI.MDOEPDEILIN.JEGNINLBILA.ToString();
		}
		AFCNKFAELJK.JNPKJNOJHMP.FPAAPFGMIGH(new JAGEOLPKACM.KPDKNBKNDDK(text));
		DKNAPGFFHBI.MLOGMAKDOEA(OIAPNLFMIFI.MDOEPDEILIN);
	}

	protected virtual void OKPBBFCEMIP()
	{
		KGMHJINBNED();
		Transform transform = KAJIADBBMCL.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		bool flag = false;
		foreach (GDLAKOLCFKA item in DKNAPGFFHBI.JKNJHLCKBDN)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? KAJIADBBMCL.GHHMGPGKEBD() : transform.GetChild(num));
			KCMMHFIPHAK kCMMHFIPHAK = new KCMMHFIPHAK(transform2);
			JCDIBFCJHKA jCDIBFCJHKA = item as JCDIBFCJHKA;
			if (kCMMHFIPHAK != null)
			{
				kCMMHFIPHAK.LPGHBBNLIFA(jCDIBFCJHKA, EEADMCGNGEA);
				kCMMHFIPHAK.LIGEKHLIBHL(jCDIBFCJHKA.LNHBGBEAHIP);
				if (jCDIBFCJHKA.LNHBGBEAHIP)
				{
					flag = true;
				}
			}
			OLDCFFCHHMK.Add(kCMMHFIPHAK);
			if (jCDIBFCJHKA.LFMNMMKHFOL != "")
			{
				FJMEFBAEIMG.text = jCDIBFCJHKA.LFMNMMKHFOL;
			}
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
		for (int j = 0; j < OLDCFFCHHMK.Count; j++)
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party && !Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF)
			{
				OLDCFFCHHMK.get_Item(j).LJNCKPGLOIO(!flag);
			}
		}
	}
}
