using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaSpikesBehaviour))]
[RequireComponent(typeof(IWannaSpikesBlackboard))]
public class IWannaSpikesActor : IWannaActorBase
{
	private static Dictionary<string, string> AIBGHFIHHEI = new Dictionary<string, string>
	{
		{ "1", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/spikes_1.png" },
		{ "2", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/spikes_2_1.png" },
		{ "3", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/spikes_2_2.png" },
		{ "4", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/spikes_2_3.png" },
		{ "5", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/savepoint_2_2.png" }
	};

	private IWannaSpikesBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaSpikesBlackboard>();

	private void BHOFKLNLPLO()
	{
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ICIFKLCECDC.HOGNPFPLAKF(stringBuilder);
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		return stringBuilder;
	}

	protected override void COMNJODKHHH()
	{
		base.COMNJODKHHH();
	}

	public override void OBLOOBGBCDO(Dictionary<string, bool> FJOHFBDLKDH)
	{
		base.OBLOOBGBCDO(FJOHFBDLKDH);
		foreach (KeyValuePair<string, string> item in AIBGHFIHHEI)
		{
			if (FJOHFBDLKDH.TryGetValue(item.Key, out var _))
			{
				ICIFKLCECDC.style = item.Key;
				FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, item.Value, KAKPGKPKHFL: true);
			}
		}
	}

	public IWannaSpikesActor()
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
		if (AIBGHFIHHEI.ContainsKey(ICIFKLCECDC.style))
		{
			FNOAEGPOJKD.HLBHOANMMLK(ICIFKLCECDC.renderer, AIBGHFIHHEI.get_Item(ICIFKLCECDC.style), KAKPGKPKHFL);
		}
	}

	public override IReadOnlyDictionary<string, string> AGGLMABDLHD()
	{
		return AIBGHFIHHEI;
	}
}
