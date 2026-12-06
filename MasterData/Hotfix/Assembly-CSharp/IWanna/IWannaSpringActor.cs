using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaSpringBlackboard))]
[RequireComponent(typeof(IWannaSpringBehaviour))]
public class IWannaSpringActor : IWannaActorBase
{
	private static Dictionary<string, string> FEIMNEMOMKF = new Dictionary<string, string>
	{
		{ "1", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/spring_1.png" },
		{ "2", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/spring_2.png" },
		{ "3", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/spring_3.png" }
	};

	private IWannaSpringBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaSpringBlackboard>();

	private void BHOFKLNLPLO()
	{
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

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void OBLOOBGBCDO(Dictionary<string, bool> FJOHFBDLKDH)
	{
		base.OBLOOBGBCDO(FJOHFBDLKDH);
		foreach (KeyValuePair<string, string> item in FEIMNEMOMKF)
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
		if (FEIMNEMOMKF.ContainsKey(ICIFKLCECDC.style))
		{
			FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, FEIMNEMOMKF.get_Item(ICIFKLCECDC.style), KAKPGKPKHFL);
		}
	}

	public IWannaSpringActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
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
