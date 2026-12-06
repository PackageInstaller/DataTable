using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaGameStartPointBlackboard))]
[RequireComponent(typeof(IWannaGameStartPointBehaviour))]
public class IWannaGameStartPointActor : IWannaActorBase
{
	private const string MFDDGPNDCCH = "2";

	private const string OMAJJDHBOPB = "1";

	private static Dictionary<string, string> AIBGHFIHHEI = new Dictionary<string, string>
	{
		{ "1", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/start_1.png" },
		{ "2", "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/start_2.png" }
	};

	private IWannaGameStartPointBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaGameStartPointBlackboard>();

	public override void BMGOEFGHKCE()
	{
		EMLIFKNOFMP.JNENBJJEHDC("STAGE_GAME_START_CHECKPOINT");
		base.BMGOEFGHKCE();
	}

	protected override void COMNJODKHHH()
	{
		base.COMNJODKHHH();
		EMLIFKNOFMP.JHAGODECEDK("STAGE_GAME_START_CHECKPOINT", this);
	}

	public IWannaGameStartPointActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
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

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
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
		ICIFKLCECDC.FlagRoot.KJKHOEOBEPE(ICIFKLCECDC.style == "2");
		ICIFKLCECDC.SandRoot.KJKHOEOBEPE(ICIFKLCECDC.style == "1");
	}
}
