using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaPortalBehaviour))]
[RequireComponent(typeof(IWannaPortalBlackboard))]
public class IWannaPortalActor : IWannaActorBase
{
	private static Dictionary<string, string> PIEJCMLCBBL = new Dictionary<string, string>
	{
		{ "1", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e1.png" },
		{ "2", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e2.png" },
		{ "3", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e3.png" },
		{ "4", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e4.png" },
		{ "5", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e5.png" }
	};

	private static Dictionary<string, string> GCDPFPAPGKE = new Dictionary<string, string>
	{
		{ "1", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_o1.png" },
		{ "2", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_o2.png" },
		{ "3", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_o3.png" },
		{ "4", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_o4.png" },
		{ "5", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_o5.png" }
	};

	private IWannaPortalBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaPortalBlackboard>();

	protected unsafe Dictionary<int, CEIEPIKOOPF> DLGMNJPKGNJ
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			*(ushort*)(nint)/*Error near IL_0003: Stack underflow*/ = checked((ushort)(*unchecked((uint*)(nint)/*Error near IL_0001: Stack underflow*/)));
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch (((ushort[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0006: Stack underflow*/ - /*Error near IL_0006: Stack underflow*/])
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			}
		}
	}

	public override void OBLOOBGBCDO(Dictionary<string, bool> FJOHFBDLKDH)
	{
		base.OBLOOBGBCDO(FJOHFBDLKDH);
		if (FJOHFBDLKDH == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in PIEJCMLCBBL)
		{
			if (FJOHFBDLKDH.TryGetValue(item.Key, out var _))
			{
				ICIFKLCECDC.style = item.Key;
				FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, item.Value, KAKPGKPKHFL: true);
			}
		}
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		return JCBJLMJPPFG.IWannaPortal;
	}

	private void BHOFKLNLPLO()
	{
	}

	private void DGCFIIFFLOG()
	{
		if (ICIFKLCECDC.portalID != -1)
		{
			if (!DLGMNJPKGNJ.TryGetValue(ICIFKLCECDC.portalID, out var value))
			{
				value = new CEIEPIKOOPF();
				DLGMNJPKGNJ.Add(ICIFKLCECDC.portalID, value);
			}
			if (ICIFKLCECDC.portalType == OCELDMPGJOK.PortalIn)
			{
				DLGMNJPKGNJ.get_Item(ICIFKLCECDC.portalID).BLAKAMDOOPG = this;
			}
			else
			{
				DLGMNJPKGNJ.get_Item(ICIFKLCECDC.portalID).HEOOJPLCFJB = this;
			}
		}
	}

	protected override void COMNJODKHHH()
	{
		base.COMNJODKHHH();
		if (CEGOMBCLFEM is OFPAIGOFAAE oFPAIGOFAAE)
		{
			ICIFKLCECDC.portalID = oFPAIGOFAAE.LBKDFGJBJCF;
			ICIFKLCECDC.portalType = oFPAIGOFAAE.FPBOMKNAHOB;
			DGCFIIFFLOG();
		}
	}

	public override void IDFLDEACODM(HFOOOIFCDGM JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		if (PIEJCMLCBBL.ContainsKey(ICIFKLCECDC.style))
		{
			if (ICIFKLCECDC.portalType == OCELDMPGJOK.PortalIn)
			{
				FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, PIEJCMLCBBL.get_Item(ICIFKLCECDC.style), KAKPGKPKHFL);
			}
			else
			{
				FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, GCDPFPAPGKE.get_Item(ICIFKLCECDC.style), KAKPGKPKHFL);
			}
		}
		if (!KAKPGKPKHFL)
		{
			DGCFIIFFLOG();
		}
	}

	public override void BMGOEFGHKCE()
	{
		if (ICIFKLCECDC.portalID == -1)
		{
			return;
		}
		if (DLGMNJPKGNJ.TryGetValue(ICIFKLCECDC.portalID, out var _))
		{
			if (ICIFKLCECDC.portalType == OCELDMPGJOK.PortalIn)
			{
				DLGMNJPKGNJ.get_Item(ICIFKLCECDC.portalID).BLAKAMDOOPG = null;
			}
			else
			{
				DLGMNJPKGNJ.get_Item(ICIFKLCECDC.portalID).HEOOJPLCFJB = null;
			}
		}
		base.BMGOEFGHKCE();
	}

	public IWannaPortalActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ICIFKLCECDC.HOGNPFPLAKF(stringBuilder);
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}
}
