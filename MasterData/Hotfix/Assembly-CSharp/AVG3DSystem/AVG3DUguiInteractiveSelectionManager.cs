using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DUguiInteractiveSelectionManager : MonoBehaviour
{
	private const AVG3DSelectionManager.LHPPDBPLIOO GHNNIOJALGH = AVG3DSelectionManager.LHPPDBPLIOO.Interactive;

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	protected GameObject inputManager;

	[SerializeField]
	protected ScrollListChild mScrollListChild_GrpList;

	[SerializeField]
	private Transform rootTrans;

	private List<DPFBNAPGBAM> FJCKKPPFOEF = new List<DPFBNAPGBAM>();

	private AJKNCHEJGEA CKKJLOJBDEM;

	private float JPPGPKNMLCP = 1.5f;

	public AVG3DEngine AFCNKFAELJK
	{
		get
		{
			if (this == null)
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
			if (this == null)
			{
				return null;
			}
			return JGEJNDODHIP.MCJFCCOOKJM(this, ref inputManager);
		}
	}

	public ScrollListChild NGLDGIDCFGM => mScrollListChild_GrpList;

	protected Transform PPAMMFCNFMN => rootTrans;

	protected AVG3DSelectionManager DKNAPGFFHBI => engine.DKNAPGFFHBI;

	public List<DPFBNAPGBAM> OLDCFFCHHMK => FJCKKPPFOEF;

	public virtual void PGGIPMNNIKI()
	{
		gameObject.SetActive(value: true);
		foreach (DPFBNAPGBAM item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = true;
			item.FHLEGIMFMEG();
		}
	}

	protected virtual void EEADMCGNGEA(HNKNNPGHGEH OIAPNLFMIFI)
	{
		LLAJBEBEJAP lLAJBEBEJAP = OIAPNLFMIFI.MDOEPDEILIN as LLAJBEBEJAP;
		string text = NHHAILKKDGO.GHANPBPAOJN(lLAJBEBEJAP.KCEEFNIBIKJ, lLAJBEBEJAP.DHGFBMKIALI);
		if (JGEJNDODHIP.FNGCCMMKDEK(text))
		{
			text = OIAPNLFMIFI.MDOEPDEILIN.JEGNINLBILA.ToString();
		}
		AFCNKFAELJK.JNPKJNOJHMP.FPAAPFGMIGH(new JAGEOLPKACM.KPDKNBKNDDK(text));
		DKNAPGFFHBI.MLOGMAKDOEA(OIAPNLFMIFI.MDOEPDEILIN);
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_AVG3D_InteractiveSelection_{engine.IBLHFEPPAHI.MetaData.BPOBEPCMNIC}_{engine.BAECKMHJHKB.HPLPHLEFEFM.JIHMJKMMILL}_{OIAPNLFMIFI.MDOEPDEILIN.JEGNINLBILA}", 1);
	}

	protected virtual void Awake()
	{
		DKNAPGFFHBI.BOOANDLFHCI.AddListener(BOOANDLFHCI);
		DKNAPGFFHBI.APFGDHFLNFE.AddListener(APFGDHFLNFE);
		DKNAPGFFHBI.NGJKKOCHMFP.AddListener(NGJKKOCHMFP);
		DKNAPGFFHBI.CKFIHEGDMDL.AddListener(CKFIHEGDMDL);
		KGMHJINBNED();
	}

	public virtual void CKFIHEGDMDL(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
	}

	public void APFGDHFLNFE(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		KGMHJINBNED();
	}

	[CompilerGenerated]
	private void PLIJGILOGAP(object BPHHALPPCME)
	{
		foreach (DPFBNAPGBAM item in OLDCFFCHHMK)
		{
			item.MHEEICBDOEE();
		}
		OLDCFFCHHMK.Clear();
		if (rootTrans != null && rootTrans.gameObject != null)
		{
			rootTrans.gameObject.SetActive(value: false);
		}
		if (BDIHCPNKFOO != null)
		{
			BDIHCPNKFOO.SetActive(value: true);
		}
	}

	public bool NFIJPACPMAB(LLAJBEBEJAP IHIINJMLHMP)
	{
		if (engine.IBLHFEPPAHI.MetaData.FADLJBHPDKA)
		{
			return false;
		}
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_AVG3D_InteractiveSelection_{engine.IBLHFEPPAHI.MetaData.BPOBEPCMNIC}_{engine.BAECKMHJHKB.HPLPHLEFEFM.JIHMJKMMILL}_{IHIINJMLHMP.JEGNINLBILA}") == 1;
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

	public virtual void BOOANDLFHCI(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		foreach (DPFBNAPGBAM item in OLDCFFCHHMK)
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
			foreach (DPFBNAPGBAM item2 in OLDCFFCHHMK)
			{
				item2.MHEEICBDOEE();
			}
			OLDCFFCHHMK.Clear();
			if (rootTrans != null && rootTrans.gameObject != null)
			{
				rootTrans.gameObject.SetActive(value: false);
			}
			if (BDIHCPNKFOO != null)
			{
				BDIHCPNKFOO.SetActive(value: true);
			}
		});
	}

	public virtual void JFDGPGHLCKL()
	{
		foreach (DPFBNAPGBAM item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = false;
			item.AKPGFBCHOBE();
		}
	}

	public virtual void NGJKKOCHMFP(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		if (LHMPEPNHLIH == AVG3DSelectionManager.LHPPDBPLIOO.Interactive)
		{
			if (CKKJLOJBDEM != null)
			{
				CKKJLOJBDEM.OFCHJEBIIKP();
				CKKJLOJBDEM = null;
			}
			OKPBBFCEMIP();
			rootTrans.gameObject.SetActive(value: true);
		}
	}

	protected virtual void KGMHJINBNED()
	{
		if (CKKJLOJBDEM != null)
		{
			CKKJLOJBDEM.OFCHJEBIIKP();
			CKKJLOJBDEM = null;
		}
		foreach (DPFBNAPGBAM item in OLDCFFCHHMK)
		{
			item.MHEEICBDOEE();
		}
		OLDCFFCHHMK.Clear();
		rootTrans.gameObject.SetActive(value: false);
		BDIHCPNKFOO.SetActive(value: true);
	}

	protected virtual void OKPBBFCEMIP()
	{
		KGMHJINBNED();
		Transform transform = mScrollListChild_GrpList.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		for (int j = 0; j < DKNAPGFFHBI.JKNJHLCKBDN.Count; j++)
		{
			GDLAKOLCFKA gDLAKOLCFKA = DKNAPGFFHBI.JKNJHLCKBDN.get_Item(j);
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? mScrollListChild_GrpList.GHHMGPGKEBD() : transform.GetChild(num));
			DPFBNAPGBAM dPFBNAPGBAM = new DPFBNAPGBAM(transform2);
			LLAJBEBEJAP lLAJBEBEJAP = gDLAKOLCFKA as LLAJBEBEJAP;
			if (dPFBNAPGBAM != null)
			{
				dPFBNAPGBAM.LPGHBBNLIFA(engine, lLAJBEBEJAP, EEADMCGNGEA, NFIJPACPMAB(lLAJBEBEJAP));
				OLDCFFCHHMK.Add(dPFBNAPGBAM);
			}
			num++;
		}
	}
}
