using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaConveyorBeltBlackboard))]
[RequireComponent(typeof(IWannaConveyorBeltBehaviour))]
public class IWannaConveyorBeltActor : IWannaActorBase
{
	private static Dictionary<string, string> AIBGHFIHHEI = new Dictionary<string, string>
	{
		{ "1", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/belt_1.png" },
		{ "2", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/belt_2.png" },
		{ "3", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/belt_3.png" }
	};

	public Dictionary<string, KeyValuePair<string, int>> BindEffect = new Dictionary<string, KeyValuePair<string, int>>
	{
		{
			"1",
			new KeyValuePair<string, int>("Assets/ConfigPrefab/IWanna/Effect/Platform_Belt_Middle.prefab", 1)
		},
		{
			"2",
			new KeyValuePair<string, int>("Assets/ConfigPrefab/IWanna/Effect/Platform_Belt_End.prefab", -1)
		},
		{
			"3",
			new KeyValuePair<string, int>("Assets/ConfigPrefab/IWanna/Effect/Platform_Belt_Strart.prefab", 1)
		}
	};

	protected IWannaConveyorBeltBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaConveyorBeltBlackboard>();

	public override void BMGOEFGHKCE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	private void BHOFKLNLPLO()
	{
	}

	public override void IDFLDEACODM(HFOOOIFCDGM JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		if (AIBGHFIHHEI.ContainsKey(ICIFKLCECDC.style))
		{
			FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, AIBGHFIHHEI.get_Item(ICIFKLCECDC.style), KAKPGKPKHFL);
		}
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		return JCBJLMJPPFG.IWannaConveyorBelt;
	}

	public override IReadOnlyDictionary<string, string> AGGLMABDLHD()
	{
		return AIBGHFIHHEI;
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

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ICIFKLCECDC.HOGNPFPLAKF(stringBuilder);
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		return stringBuilder;
	}
}
