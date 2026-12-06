using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaPlayerBlackboard))]
[RequireComponent(typeof(IWannaPlayerLocomotionBehaviour))]
[RequireComponent(typeof(IWannaPlayerBehaviour))]
public class IWannaPlayerActor : IWannaActorBase
{
	private IWannaPlayerBlackboard ICIFKLCECDC
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
	}

	protected new DEOIBHBBLMJ EMLIFKNOFMP => AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.StageDB;

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ICIFKLCECDC.HOGNPFPLAKF(stringBuilder);
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	protected override void COMNJODKHHH()
	{
		base.COMNJODKHHH();
		ICIFKLCECDC.AnimationProxy = new PlayerAnimationProxy();
		ICIFKLCECDC.AnimationProxy.Blackboard = ICIFKLCECDC;
		ICIFKLCECDC.AnimationProxy.LPGHBBNLIFA();
		EMLIFKNOFMP.JHAGODECEDK("STAGE_PLAYER_ACTOR", this);
	}

	public IWannaPlayerActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
	}

	public override void BMGOEFGHKCE()
	{
		EMLIFKNOFMP.JNENBJJEHDC("STAGE_PLAYER_ACTOR");
		if (ICIFKLCECDC.SpineSkin != null)
		{
			ICIFKLCECDC.SpineSkin.GCOIBHGFMOC();
			ICIFKLCECDC.SpineSkin = null;
		}
		base.BMGOEFGHKCE();
	}

	public static IWannaPlayerActor NAICIBBJFEF()
	{
		if (MBBBKJALPHC.IMEHFOJFKKB == null)
		{
			return null;
		}
		HashSet<Actor> hashSet = MBBBKJALPHC.IMEHFOJFKKB.HHLOKJNMMKA(JCBJLMJPPFG.IWannaPlayer);
		if (hashSet == null || hashSet.Count <= 0)
		{
			return null;
		}
		foreach (Actor item in hashSet)
		{
			if (item != null)
			{
				return item as IWannaPlayerActor;
			}
		}
		return null;
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Invalid branch target*/;
	}
}
