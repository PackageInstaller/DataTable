using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaMapTileBlackboard))]
[RequireComponent(typeof(IWannaMapTileBehaviour))]
public class IWannaMapTileActor : IWannaActorBase
{
	private static Dictionary<string, string> AIBGHFIHHEI = new Dictionary<string, string>
	{
		{ "1", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_1.png" },
		{ "2", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2.png" },
		{ "3", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_3.png" },
		{ "4", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_4.png" },
		{ "5", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_5.png" },
		{ "6", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_6.png" },
		{ "7", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_7.png" },
		{ "8", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_8.png" },
		{ "9", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_9.png" },
		{ "10", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_10.png" },
		{ "11", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_11.png" },
		{ "12", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_12.png" },
		{ "201", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_1.png" },
		{ "202", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_2.png" },
		{ "203", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_3.png" },
		{ "204", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_4.png" },
		{ "205", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_5.png" },
		{ "206", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_6.png" },
		{ "207", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_7.png" },
		{ "208", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_8.png" },
		{ "209", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_9.png" },
		{ "210", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_10.png" },
		{ "211", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_11.png" },
		{ "212", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_12.png" },
		{ "213", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_13.png" },
		{ "214", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_14.png" },
		{ "215", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_15.png" },
		{ "216", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_16.png" },
		{ "217", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_17.png" },
		{ "218", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ground_2_18.png" }
	};

	private IWannaMapTileBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaMapTileBlackboard>();

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ICIFKLCECDC.HOGNPFPLAKF(stringBuilder);
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		return stringBuilder;
	}

	public IWannaMapTileActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
	}

	public override IReadOnlyDictionary<string, string> AGGLMABDLHD()
	{
		return AIBGHFIHHEI;
	}

	public override void BMGOEFGHKCE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Read out of bounds.*/;
	}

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

	public override void IDFLDEACODM(HFOOOIFCDGM JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		if (AIBGHFIHHEI.ContainsKey(ICIFKLCECDC.style))
		{
			FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, AIBGHFIHHEI.get_Item(ICIFKLCECDC.style), KAKPGKPKHFL);
		}
	}

	private void BHOFKLNLPLO()
	{
	}
}
