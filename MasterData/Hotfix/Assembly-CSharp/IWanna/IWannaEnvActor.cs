using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaEnvBlackboard))]
[RequireComponent(typeof(IWannaEnvBehaviour))]
public class IWannaEnvActor : IWannaActorBase
{
	private static Dictionary<string, string> AIBGHFIHHEI = new Dictionary<string, string>
	{
		{ "1", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/deco_1.png" },
		{ "2", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/deco_2.png" },
		{ "3", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/deco_3.png" },
		{ "4", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/deco_4.png" },
		{ "5", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/deco_5.png" }
	};

	protected IWannaEnvBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaEnvBlackboard>();

	public override void OBLOOBGBCDO(Dictionary<string, bool> FJOHFBDLKDH)
	{
		base.OBLOOBGBCDO(FJOHFBDLKDH);
		if (FJOHFBDLKDH == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in AIBGHFIHHEI)
		{
			if (FJOHFBDLKDH.TryGetValue(item.Key, out var _))
			{
				ICIFKLCECDC.style = item.Key;
				FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, item.Value, KAKPGKPKHFL: true);
			}
		}
	}

	private void BHOFKLNLPLO()
	{
	}

	public override void BMGOEFGHKCE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	public override void IDFLDEACODM(HFOOOIFCDGM JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		if (AIBGHFIHHEI.ContainsKey(ICIFKLCECDC.style))
		{
			FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, AIBGHFIHHEI.get_Item(ICIFKLCECDC.style), KAKPGKPKHFL);
		}
	}

	public IWannaEnvActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override IReadOnlyDictionary<string, string> AGGLMABDLHD()
	{
		return AIBGHFIHHEI;
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ICIFKLCECDC.HOGNPFPLAKF(stringBuilder);
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		return stringBuilder;
	}
}
