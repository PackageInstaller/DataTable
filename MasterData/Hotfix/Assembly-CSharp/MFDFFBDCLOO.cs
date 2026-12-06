using System.Collections.Generic;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.UI;

public class MFDFFBDCLOO : FGICJGNGFLB
{
	private UISwitchElement KFCDAOFLEKC;

	private Dictionary<JNPNBDMGFKB.JEJPLLIPMBJ, Component> ONPIBAMFIBJ = new Dictionary<JNPNBDMGFKB.JEJPLLIPMBJ, Component>();

	public Button ILBHDFODPJI;

	private bool IHJGKHGLAHH = true;

	private GFPSHintContainer MEDBFFEIMGC;

	private Button DANGBOHAGAL;

	public bool KOLBGMEFCMB => IHJGKHGLAHH;

	public Button DNLDJJDBPAF
	{
		get
		{
			return DANGBOHAGAL;
		}
		set
		{
			DANGBOHAGAL = value;
		}
	}

	public bool NLIPJBADMNL(GameObject BPNAMLNEDMJ, JNPNBDMGFKB.JEJPLLIPMBJ PAPJDGEPNMB)
	{
		Component component = DHAHANAGPJP(PAPJDGEPNMB);
		if (BPNAMLNEDMJ.transform.parent != null)
		{
			if (component != null)
			{
				if (!(BPNAMLNEDMJ == component.gameObject))
				{
					return BPNAMLNEDMJ.transform.parent.gameObject == component.gameObject;
				}
				return true;
			}
			return false;
		}
		if (component != null)
		{
			return BPNAMLNEDMJ == component.gameObject;
		}
		return false;
	}

	public EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Read out of bounds.*/;
	}

	public bool FEDNPAPIMFJ()
	{
		return true;
	}

	private void KACGLEALEIJ(JNPNBDMGFKB.JEJPLLIPMBJ FOMFAONJJPG)
	{
		Component component = DHAHANAGPJP(FOMFAONJJPG);
		if (!(component != null))
		{
			return;
		}
		if (ILBHDFODPJI != null && ILBHDFODPJI.gameObject == component.gameObject)
		{
			ILBHDFODPJI = null;
		}
		if (FOMFAONJJPG == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile && MEDBFFEIMGC != null && MEDBFFEIMGC.syncRoot != null)
		{
			MEDBFFEIMGC.syncRoot.HAIKDDGHCAI(MEDBFFEIMGC);
			MEDBFFEIMGC.syncRoot = null;
		}
		if (FOMFAONJJPG == JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation && MEDBFFEIMGC != null)
		{
			MEDBFFEIMGC.BOJHPNFPCHH(null);
			if (MEDBFFEIMGC.syncRoot != null)
			{
				MEDBFFEIMGC.syncRoot.HAIKDDGHCAI(MEDBFFEIMGC);
				MEDBFFEIMGC.syncRoot = null;
			}
			MEDBFFEIMGC = null;
		}
	}

	public Component DHAHANAGPJP(JNPNBDMGFKB.JEJPLLIPMBJ PAPJDGEPNMB)
	{
		if (ONPIBAMFIBJ.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return PAPJDGEPNMB switch
		{
			JNPNBDMGFKB.JEJPLLIPMBJ.Mobile => KFCDAOFLEKC.Mobile, 
			JNPNBDMGFKB.JEJPLLIPMBJ.PC => KFCDAOFLEKC.PC, 
			JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation => KFCDAOFLEKC.PS, 
			_ => null, 
		};
	}

	public bool DPLOAMHFIBC()
	{
		return KOLBGMEFCMB;
	}

	private void BKCNDOBLINO(JNPNBDMGFKB.JEJPLLIPMBJ FOMFAONJJPG, Component IEELGIJIDAL)
	{
		if (!(IEELGIJIDAL != null))
		{
			return;
		}
		if (ILBHDFODPJI == null && (FOMFAONJJPG == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile || FOMFAONJJPG == JNPNBDMGFKB.JEJPLLIPMBJ.PC))
		{
			ILBHDFODPJI = IEELGIJIDAL.gameObject.GetComponent<Button>();
		}
		if (FOMFAONJJPG == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile && MEDBFFEIMGC != null)
		{
			MEDBFFEIMGC.syncRoot = IEELGIJIDAL.transform.parent.GGIKAPJFCNL<GFPSSyncRoot>();
			MEDBFFEIMGC.syncRoot.HCPHGHFKFLG(MEDBFFEIMGC);
		}
		if (FOMFAONJJPG == JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation)
		{
			MEDBFFEIMGC = IEELGIJIDAL.GetComponent<GFPSHintContainer>();
			if (MEDBFFEIMGC != null)
			{
				MEDBFFEIMGC.BOJHPNFPCHH(AAGPHAHNACJ);
				Component component = DHAHANAGPJP(JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
				if (component != null)
				{
					MEDBFFEIMGC.syncRoot = component.transform.parent.GGIKAPJFCNL<GFPSSyncRoot>();
					MEDBFFEIMGC.syncRoot.HCPHGHFKFLG(MEDBFFEIMGC);
				}
			}
		}
		FPNPPHIPMGF(IEELGIJIDAL.gameObject, IHJGKHGLAHH);
	}

	public void HAPEFBNPIIL()
	{
	}

	public void LPGHBBNLIFA(UISwitchElement FEEFMPNHIOM)
	{
		KFCDAOFLEKC = FEEFMPNHIOM;
		GameObject gameObject = null;
		if (FEEFMPNHIOM.Mobile != null)
		{
			IHJGKHGLAHH = FEEFMPNHIOM.Mobile.gameObject.activeSelf;
			gameObject = FEEFMPNHIOM.Mobile.gameObject;
		}
		else if (FEEFMPNHIOM.PC != null)
		{
			IHJGKHGLAHH = FEEFMPNHIOM.PC.gameObject.activeSelf;
			gameObject = FEEFMPNHIOM.PC.gameObject;
		}
		else if (FEEFMPNHIOM.PS != null)
		{
			IHJGKHGLAHH = FEEFMPNHIOM.PS.gameObject.activeSelf;
		}
		if (FEEFMPNHIOM.Mobile == null)
		{
			IHJGKHGLAHH = true;
		}
		if (FEEFMPNHIOM.PS != null)
		{
			MEDBFFEIMGC = FEEFMPNHIOM.PS.GetComponent<GFPSHintContainer>();
			if (MEDBFFEIMGC != null)
			{
				MEDBFFEIMGC.BOJHPNFPCHH(AAGPHAHNACJ);
				if (FEEFMPNHIOM.Mobile == null && FEEFMPNHIOM.PC == null)
				{
					IHJGKHGLAHH = true;
				}
				if (FEEFMPNHIOM.Mobile == null && FEEFMPNHIOM.PC != null)
				{
					IHJGKHGLAHH = true;
				}
				MEDBFFEIMGC.EJCDAKPPOKM((!IHJGKHGLAHH) ? NLANONOBGJO.SwitchElementInner : NLANONOBGJO.None);
				if (FEEFMPNHIOM.Mobile != null)
				{
					MEDBFFEIMGC.syncRoot = FEEFMPNHIOM.Mobile.transform.parent.GGIKAPJFCNL<GFPSSyncRoot>();
					MEDBFFEIMGC.syncRoot.HCPHGHFKFLG(MEDBFFEIMGC);
				}
			}
		}
		if (gameObject != null)
		{
			ILBHDFODPJI = gameObject.GetComponent<Button>();
		}
	}

	public void GBEBFGNPAGK(JNPNBDMGFKB.JEJPLLIPMBJ FOMFAONJJPG, Component IEELGIJIDAL)
	{
		KACGLEALEIJ(FOMFAONJJPG);
		if (ONPIBAMFIBJ.ContainsKey(FOMFAONJJPG))
		{
			ONPIBAMFIBJ.set_Item(FOMFAONJJPG, IEELGIJIDAL);
		}
		else
		{
			ONPIBAMFIBJ.Add(FOMFAONJJPG, IEELGIJIDAL);
		}
		BKCNDOBLINO(FOMFAONJJPG, IEELGIJIDAL);
	}

	public void APAMEJIJPED(JNPNBDMGFKB.JEJPLLIPMBJ FOMFAONJJPG)
	{
		if (ONPIBAMFIBJ.ContainsKey(FOMFAONJJPG))
		{
			KACGLEALEIJ(FOMFAONJJPG);
			ONPIBAMFIBJ.Remove(FOMFAONJJPG);
			BKCNDOBLINO(FOMFAONJJPG, DHAHANAGPJP(FOMFAONJJPG));
		}
	}

	public void GGMBBFPLMHH()
	{
		ILBHDFODPJI = null;
		MEDBFFEIMGC = null;
		IHJGKHGLAHH = true;
		DNLDJJDBPAF = null;
		KFCDAOFLEKC = null;
		ONPIBAMFIBJ.Clear();
	}

	private void AAGPHAHNACJ()
	{
		if (DNLDJJDBPAF != null && DNLDJJDBPAF.enabled && DNLDJJDBPAF.interactable)
		{
			DNLDJJDBPAF.onClick?.Invoke();
			return;
		}
		if (ILBHDFODPJI != null && ILBHDFODPJI.enabled && ILBHDFODPJI.interactable)
		{
			ILBHDFODPJI.onClick?.Invoke();
			return;
		}
		Component component = DHAHANAGPJP(JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		if (component != null)
		{
			Button componentInChildren = component.GetComponentInChildren<Button>();
			if (componentInChildren != null && componentInChildren.enabled && componentInChildren.interactable)
			{
				componentInChildren.onClick?.Invoke();
			}
		}
	}

	public void FPNPPHIPMGF(GameObject BPNAMLNEDMJ, bool ECACABAAFDJ)
	{
		IHJGKHGLAHH = ECACABAAFDJ;
		if (GameRoot.Instance == null || !Application.isPlaying)
		{
			return;
		}
		JNPNBDMGFKB.JEJPLLIPMBJ adapterPlatform = GameRoot.Instance.AdapterPlatform;
		Component component = DHAHANAGPJP(adapterPlatform);
		if (component != null)
		{
			if (component is GFPSHintContainer gFPSHintContainer)
			{
				if (ECACABAAFDJ)
				{
					gFPSHintContainer.FODDKIJLOPH(NLANONOBGJO.SwitchElementInner);
				}
				else
				{
					gFPSHintContainer.EJCDAKPPOKM(NLANONOBGJO.SwitchElementInner);
				}
				gFPSHintContainer.KMKLIDFPBDC();
				gFPSHintContainer.gameObject.JMHGAPHAOEO(gFPSHintContainer.GHBBPPICJHA);
			}
			else
			{
				component.gameObject.JMHGAPHAOEO(IHJGKHGLAHH);
			}
			if (DNLDJJDBPAF != null && BPNAMLNEDMJ == DNLDJJDBPAF.gameObject && adapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation)
			{
				DNLDJJDBPAF.gameObject.JMHGAPHAOEO(IHJGKHGLAHH);
			}
		}
		else
		{
			BPNAMLNEDMJ.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}
}
