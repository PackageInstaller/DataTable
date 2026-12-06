using System;
using UnityEngine;

namespace UI.MultiPlatform;

[Serializable]
public class UISwitchElement
{
	public string name;

	public PPMBNIEFEDN psHint;

	public bool inActive = true;

	[SerializeField]
	public Component Mobile;

	[SerializeField]
	public Component PC;

	[SerializeField]
	public Component NS;

	[SerializeField]
	public Component PS;

	private void ILDNNEODMOL(Component AAKDAINNPBB, bool NMBFAHLNFFF, JNPNBDMGFKB.JEJPLLIPMBJ BGIDBEKAOGA)
	{
		if (AAKDAINNPBB != null)
		{
			if (!NMBFAHLNFFF)
			{
				AAKDAINNPBB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			else
			{
				UIElementSwitch.LHOJMEIKEBA(AAKDAINNPBB, ECACABAAFDJ: true);
			}
		}
	}

	public void GGKJCGLJEKO(JNPNBDMGFKB.JEJPLLIPMBJ BGIDBEKAOGA)
	{
		if (inActive)
		{
			switch (BGIDBEKAOGA)
			{
			case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
				ILDNNEODMOL(PC, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.PC);
				ILDNNEODMOL(NS, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch);
				ILDNNEODMOL(PS, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
				ILDNNEODMOL(Mobile, NMBFAHLNFFF: true, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
				break;
			case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
				ILDNNEODMOL(Mobile, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
				ILDNNEODMOL(PC, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.PC);
				ILDNNEODMOL(NS, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch);
				ILDNNEODMOL(PS, NMBFAHLNFFF: true, JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
				break;
			case JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch:
				ILDNNEODMOL(Mobile, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
				ILDNNEODMOL(PC, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.PC);
				ILDNNEODMOL(PS, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
				ILDNNEODMOL(NS, NMBFAHLNFFF: true, JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch);
				break;
			case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
				ILDNNEODMOL(Mobile, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
				ILDNNEODMOL(NS, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch);
				ILDNNEODMOL(PS, NMBFAHLNFFF: false, JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
				ILDNNEODMOL(PC, NMBFAHLNFFF: true, JNPNBDMGFKB.JEJPLLIPMBJ.PC);
				break;
			}
		}
	}

	public Component PACKANCIIMI()
	{
		return GameRoot.Instance.AdapterPlatform switch
		{
			JNPNBDMGFKB.JEJPLLIPMBJ.Mobile => Mobile, 
			JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation => PS, 
			JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch => NS, 
			JNPNBDMGFKB.JEJPLLIPMBJ.PC => PC, 
			_ => null, 
		};
	}

	public Component FGHMBFHNLMC()
	{
		switch (GameRoot.Instance.AdapterPlatform)
		{
		case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
			return Mobile;
		case JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch:
		case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
			return PC;
		case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
			return PS;
		default:
			return null;
		}
	}
}
