using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

namespace AVG3DSystem;

public class AVG3DUguiSideOptionSelectionManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class EBAMHPNMIJP
	{
		public AVG3DUguiSideOptionSelectionManager _003C_003E4__this;

		public string logText;

		public GDLAKOLCFKA selectionData;

		public CAANIMCHMAK sData;

		public Action<CAANIMCHMAK> SelectThis;

		internal void DPEKOOEJGEB()
		{
			GDLAKOLCFKA gDLAKOLCFKA = _003C_003E4__this.DKNAPGFFHBI.JKNJHLCKBDN.get_Item(_003C_003E4__this.DKNAPGFFHBI.JKNJHLCKBDN.Count - 1);
			if (gDLAKOLCFKA != selectionData)
			{
				sData = gDLAKOLCFKA as CAANIMCHMAK;
				logText = sData.ODABMLGKIBL;
				if (JGEJNDODHIP.FNGCCMMKDEK(logText))
				{
					logText = selectionData.JEGNINLBILA.ToString();
				}
				if (sData.HFECNFHCGGM != 0)
				{
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(sData.HFECNFHCGGM);
					if (dataById != null)
					{
						logText = string.Format(logText, dataById.LOFOELMBDBM.EFBNCCHMFCE + "×" + sData.NPFEMDDIPOB);
					}
				}
				SelectThis(sData);
			}
			else
			{
				SelectThis(sData);
			}
		}

		public EBAMHPNMIJP()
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

		internal void DAFAOHDGBPN(CAANIMCHMAK data)
		{
			_003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.MetaData.DHCOFDFPMMI(data);
			_003C_003E4__this.AFCNKFAELJK.JNPKJNOJHMP.FPAAPFGMIGH(new JAGEOLPKACM.KPDKNBKNDDK(logText));
			_003C_003E4__this.DKNAPGFFHBI.MLOGMAKDOEA(data);
		}
	}

	[CompilerGenerated]
	private sealed class EGGDLJDODOJ
	{
		public Action<Action> dayNightSwitchAction;

		public EBAMHPNMIJP CS_0024_003C_003E8__locals1;

		internal void OAGLDHIGGOA()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.MetaData.PIMKFHGDCDL = dayNightSwitchAction;
			CS_0024_003C_003E8__locals1.SelectThis(CS_0024_003C_003E8__locals1.sData);
		}

		public EGGDLJDODOJ()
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

	private const AVG3DSelectionManager.LHPPDBPLIOO GHNNIOJALGH = AVG3DSelectionManager.LHPPDBPLIOO.SideOption;

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	protected GameObject inputManager;

	[SerializeField]
	protected List<GameObject> prefabList;

	[SerializeField]
	protected VerticalLayoutGroup listView;

	[SerializeField]
	protected GameObject grpInteractiveList;

	[SerializeField]
	protected CanvasGroup canvasGroup;

	private List<HDBBHMDLJCK> FJCKKPPFOEF = new List<HDBBHMDLJCK>();

	private Transform NDNOIOMJCGA;

	private AJKNCHEJGEA CKKJLOJBDEM;

	private float JPPGPKNMLCP = 0.2f;

	public AVG3DEngine AFCNKFAELJK
	{
		get
		{
			if (!(this != null))
			{
				return null;
			}
			return JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);
		}
	}

	public GameObject BDIHCPNKFOO
	{
		get
		{
			if (!(this != null))
			{
				return null;
			}
			return JGEJNDODHIP.MCJFCCOOKJM(this, ref inputManager);
		}
	}

	protected List<GameObject> AINBKBCEPEG => prefabList;

	public VerticalLayoutGroup CHKAFKFPHIC => listView;

	public GameObject APDLGBBIHME => grpInteractiveList;

	private CanvasGroup ADBIBNOJKBJ => canvasGroup;

	protected AVG3DSelectionManager DKNAPGFFHBI => engine.DKNAPGFFHBI;

	public List<HDBBHMDLJCK> OLDCFFCHHMK => FJCKKPPFOEF;

	protected virtual void Awake()
	{
		NDNOIOMJCGA = grpInteractiveList.transform;
		DKNAPGFFHBI.BOOANDLFHCI.AddListener(BOOANDLFHCI);
		DKNAPGFFHBI.NGJKKOCHMFP.AddListener(NGJKKOCHMFP);
		DKNAPGFFHBI.CKFIHEGDMDL.AddListener(CKFIHEGDMDL);
		KGMHJINBNED();
	}

	public virtual void JFDGPGHLCKL()
	{
		foreach (HDBBHMDLJCK item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = false;
			item.AKPGFBCHOBE();
		}
	}

	public virtual void ENGADFKMDHK()
	{
		gameObject.SetActive(value: false);
		if (NDNOIOMJCGA != null)
		{
			NDNOIOMJCGA.gameObject.SetActive(value: false);
		}
	}

	protected virtual void KGMHJINBNED()
	{
		foreach (HDBBHMDLJCK item in OLDCFFCHHMK)
		{
			item.MHEEICBDOEE();
		}
		OLDCFFCHHMK.Clear();
		NDNOIOMJCGA?.gameObject.SetActive(value: false);
		BDIHCPNKFOO?.SetActive(value: true);
	}

	public virtual void CKFIHEGDMDL(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		if (LHMPEPNHLIH == AVG3DSelectionManager.LHPPDBPLIOO.SideOption)
		{
			ADBIBNOJKBJ.interactable = true;
		}
	}

	[CompilerGenerated]
	private void GBPHNGBLNME(object BPHHALPPCME)
	{
		foreach (HDBBHMDLJCK item in OLDCFFCHHMK)
		{
			item.MHEEICBDOEE();
		}
		OLDCFFCHHMK.Clear();
		if (NDNOIOMJCGA != null)
		{
			NDNOIOMJCGA.gameObject.SetActive(value: false);
		}
		BDIHCPNKFOO?.SetActive(value: true);
	}

	public virtual void NGJKKOCHMFP(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		if (LHMPEPNHLIH == AVG3DSelectionManager.LHPPDBPLIOO.SideOption)
		{
			if (CKKJLOJBDEM != null)
			{
				CKKJLOJBDEM.OFCHJEBIIKP();
				CKKJLOJBDEM = null;
			}
			ADBIBNOJKBJ.interactable = false;
			OKPBBFCEMIP();
			NDNOIOMJCGA?.gameObject.SetActive(value: true);
		}
	}

	public virtual void BOOANDLFHCI(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		foreach (HDBBHMDLJCK item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = false;
			item.AKPGFBCHOBE();
		}
		if (CKKJLOJBDEM != null)
		{
			CKKJLOJBDEM.OFCHJEBIIKP();
			CKKJLOJBDEM = null;
		}
		CKKJLOJBDEM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(JPPGPKNMLCP, (object BPHHALPPCME) =>
		{
			foreach (HDBBHMDLJCK item2 in OLDCFFCHHMK)
			{
				item2.MHEEICBDOEE();
			}
			OLDCFFCHHMK.Clear();
			if (NDNOIOMJCGA != null)
			{
				NDNOIOMJCGA.gameObject.SetActive(value: false);
			}
			BDIHCPNKFOO?.SetActive(value: true);
		});
	}

	protected virtual GameObject MIOBHCLNPNB(GDLAKOLCFKA IHIINJMLHMP)
	{
		if (AINBKBCEPEG.Count <= 0)
		{
			return null;
		}
		return AINBKBCEPEG.get_Item(0);
	}

	public virtual void PGGIPMNNIKI()
	{
		gameObject.SetActive(value: true);
		if (NDNOIOMJCGA != null && OLDCFFCHHMK.Count > 0)
		{
			NDNOIOMJCGA.gameObject.SetActive(value: true);
		}
		foreach (HDBBHMDLJCK item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = true;
		}
	}

	protected virtual void OKPBBFCEMIP()
	{
		KGMHJINBNED();
		List<HDBBHMDLJCK> list = new List<HDBBHMDLJCK>();
		bool jIKFBDKPHJA = false;
		foreach (GDLAKOLCFKA item in DKNAPGFFHBI.JKNJHLCKBDN)
		{
			CAANIMCHMAK cAANIMCHMAK = item as CAANIMCHMAK;
			if (cAANIMCHMAK.HFECNFHCGGM != 0)
			{
				jIKFBDKPHJA = true;
				break;
			}
			if (cAANIMCHMAK.HBCOOJOOJCF != null)
			{
				jIKFBDKPHJA = true;
				break;
			}
		}
		for (int i = 0; i < DKNAPGFFHBI.JKNJHLCKBDN.Count; i++)
		{
			CAANIMCHMAK iHIINJMLHMP = DKNAPGFFHBI.JKNJHLCKBDN.get_Item(i) as CAANIMCHMAK;
			HDBBHMDLJCK hDBBHMDLJCK = new HDBBHMDLJCK(UnityEngine.Object.Instantiate(MIOBHCLNPNB(iHIINJMLHMP), CHKAFKFPHIC.transform).transform);
			hDBBHMDLJCK.FCJOIHGEJFL(i, gameObject, iHIINJMLHMP, EEADMCGNGEA, jIKFBDKPHJA);
			OLDCFFCHHMK.Add(hDBBHMDLJCK);
			list.Add(hDBBHMDLJCK);
		}
	}

	protected virtual void EEADMCGNGEA(GDLAKOLCFKA IHIINJMLHMP)
	{
		EBAMHPNMIJP CS_0024_003C_003E8__locals29 = new EBAMHPNMIJP();
		CS_0024_003C_003E8__locals29._003C_003E4__this = this;
		CS_0024_003C_003E8__locals29.selectionData = IHIINJMLHMP;
		CS_0024_003C_003E8__locals29.sData = CS_0024_003C_003E8__locals29.selectionData as CAANIMCHMAK;
		CS_0024_003C_003E8__locals29.logText = CS_0024_003C_003E8__locals29.sData.ODABMLGKIBL;
		if (JGEJNDODHIP.FNGCCMMKDEK(CS_0024_003C_003E8__locals29.logText))
		{
			CS_0024_003C_003E8__locals29.logText = CS_0024_003C_003E8__locals29.selectionData.JEGNINLBILA.ToString();
		}
		if (CS_0024_003C_003E8__locals29.sData.HFECNFHCGGM != 0)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals29.sData.HFECNFHCGGM);
			if (dataById != null)
			{
				CS_0024_003C_003E8__locals29.logText = string.Format(CS_0024_003C_003E8__locals29.logText, dataById.LOFOELMBDBM.EFBNCCHMFCE + "×" + CS_0024_003C_003E8__locals29.sData.NPFEMDDIPOB);
			}
		}
		CS_0024_003C_003E8__locals29.SelectThis = (CAANIMCHMAK data) =>
		{
			CS_0024_003C_003E8__locals29._003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.MetaData.DHCOFDFPMMI(data);
			CS_0024_003C_003E8__locals29._003C_003E4__this.AFCNKFAELJK.JNPKJNOJHMP.FPAAPFGMIGH(new JAGEOLPKACM.KPDKNBKNDDK(CS_0024_003C_003E8__locals29.logText));
			CS_0024_003C_003E8__locals29._003C_003E4__this.DKNAPGFFHBI.MLOGMAKDOEA(data);
		};
		if (CS_0024_003C_003E8__locals29.sData.FFLNAHPLBCJ)
		{
			bool flag = AFCNKFAELJK.IBLHFEPPAHI.MetaData.KEODIIIOKOE.Contains(CS_0024_003C_003E8__locals29.sData.HFECNFHCGGM);
			if (AFCNKFAELJK.IBLHFEPPAHI.MetaData.FOPAOAMGKIC.StartsWith("FrontAVG") & flag)
			{
				EGGDLJDODOJ CS_0024_003C_003E8__locals51 = new EGGDLJDODOJ();
				CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals29;
				uint iPOPMAMCKGL = uint.Parse(AFCNKFAELJK.IBLHFEPPAHI.MetaData.FOPAOAMGKIC.Split('_')[1]);
				CS_0024_003C_003E8__locals51.dayNightSwitchAction = null;
				CS_0024_003C_003E8__locals51.dayNightSwitchAction = Singleton<ELCLECKEIGP>.Instance.AMIKIKKOGLK(iPOPMAMCKGL, null, () =>
				{
					GDLAKOLCFKA gDLAKOLCFKA = CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1._003C_003E4__this.DKNAPGFFHBI.JKNJHLCKBDN.get_Item(CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1._003C_003E4__this.DKNAPGFFHBI.JKNJHLCKBDN.Count - 1);
					if (gDLAKOLCFKA != CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.selectionData)
					{
						CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.sData = gDLAKOLCFKA as CAANIMCHMAK;
						CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.logText = CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.sData.ODABMLGKIBL;
						if (JGEJNDODHIP.FNGCCMMKDEK(CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.logText))
						{
							CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.logText = CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.selectionData.JEGNINLBILA.ToString();
						}
						if (CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.sData.HFECNFHCGGM != 0)
						{
							OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.sData.HFECNFHCGGM);
							if (dataById2 != null)
							{
								CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.logText = string.Format(CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.logText, dataById2.LOFOELMBDBM.EFBNCCHMFCE + "×" + CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.sData.NPFEMDDIPOB);
							}
						}
						CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.SelectThis(CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.sData);
					}
					else
					{
						CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.SelectThis(CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.sData);
					}
				}, LDFDKFBCNIF: true, () =>
				{
					CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1._003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.MetaData.PIMKFHGDCDL = CS_0024_003C_003E8__locals51.dayNightSwitchAction;
					CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.SelectThis(CS_0024_003C_003E8__locals51.CS_0024_003C_003E8__locals1.sData);
				}, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
			else
			{
				CS_0024_003C_003E8__locals29.SelectThis(CS_0024_003C_003E8__locals29.sData);
			}
		}
		else
		{
			DKNAPGFFHBI.MLOGMAKDOEA(CS_0024_003C_003E8__locals29.sData);
		}
	}
}
