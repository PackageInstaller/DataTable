using System.Collections.Generic;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaPlayerCameraBehaviour))]
[RequireComponent(typeof(IWannaPlayerCameraBlackboard))]
public class IWannaPlayerCameraActor : IWannaActorBase
{
	public static IWannaPlayerCameraActor BHNONALLPHG()
	{
		HashSet<Actor> hashSet = MBBBKJALPHC.IMEHFOJFKKB.HHLOKJNMMKA(JCBJLMJPPFG.IWannaPlayerCamera);
		if (hashSet != null && hashSet.Count > 0)
		{
			using HashSet<Actor>.Enumerator enumerator = hashSet.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current as IWannaPlayerCameraActor;
			}
		}
		return null;
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IWannaPlayerCameraActor()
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
	}
}
