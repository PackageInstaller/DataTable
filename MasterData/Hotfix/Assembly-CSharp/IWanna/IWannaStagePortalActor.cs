using System.Collections.Generic;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaStagePortalBlackboard))]
[RequireComponent(typeof(IWannaStagePortalBehaviour))]
public class IWannaStagePortalActor : IWannaActorBase
{
	private static Dictionary<string, string> PIEJCMLCBBL = new Dictionary<string, string>
	{
		{ "1", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e1.png" },
		{ "2", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e2.png" },
		{ "3", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e3.png" },
		{ "4", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e4.png" },
		{ "5", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/portal_e5.png" }
	};

	private IWannaStagePortalBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaStagePortalBlackboard>();

	private void BHOFKLNLPLO()
	{
	}

	public override void OBLOOBGBCDO(Dictionary<string, bool> FJOHFBDLKDH)
	{
		base.OBLOOBGBCDO(FJOHFBDLKDH);
		foreach (KeyValuePair<string, string> item in PIEJCMLCBBL)
		{
			if (FJOHFBDLKDH.TryGetValue(item.Key, out var _))
			{
				ICIFKLCECDC.style = item.Key;
				FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, item.Value, KAKPGKPKHFL: true);
			}
		}
	}

	public IWannaStagePortalActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
	}

	public override void IDFLDEACODM(HFOOOIFCDGM JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		if (PIEJCMLCBBL.ContainsKey(ICIFKLCECDC.style))
		{
			FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, PIEJCMLCBBL.get_Item(ICIFKLCECDC.style), KAKPGKPKHFL);
		}
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void BMGOEFGHKCE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}
}
