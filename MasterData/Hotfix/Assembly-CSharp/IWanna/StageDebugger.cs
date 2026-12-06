using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace IWanna;

[Serializable]
[DisallowMultipleComponent]
public class StageDebugger : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MDEFEMOMJBA
	{
		public int id;

		internal void EOOPDMABELK(Actor actor)
		{
			if (actor is IWannaSavePointActor wannaSavePointActor)
			{
				IWannaSavePointBlackboard wannaSavePointBlackboard = wannaSavePointActor.LIDAOPJEMCN<IWannaSavePointBlackboard>();
				wannaSavePointBlackboard.CheckPointId = id;
				wannaSavePointBlackboard.rebornReset = false;
			}
		}

		public MDEFEMOMJBA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private int savePtId = 1061109567;

	private IWannaStage Stage => AJHAJPBFAOM.IMEHFOJFKKB?.BPMPMKBOPDJ as IWannaStage;

	public void MKPHBOCKMJD()
	{
		MDEFEMOMJBA CS_0024_003C_003E8__locals2 = new MDEFEMOMJBA();
		if (Stage == null)
		{
			return;
		}
		IWannaPlayerActor wannaPlayerActor = IWannaPlayerActor.NAICIBBJFEF();
		if (wannaPlayerActor == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals2.id = savePtId--;
		CEJOAJIBBKA cEJOAJIBBKA = CEJOAJIBBKA.KIOMHMGBHLJ(JCBJLMJPPFG.IWannaSavePoint);
		cEJOAJIBBKA.DMAAFHLMHFM((Actor actor) =>
		{
			if (actor is IWannaSavePointActor wannaSavePointActor)
			{
				IWannaSavePointBlackboard wannaSavePointBlackboard = wannaSavePointActor.LIDAOPJEMCN<IWannaSavePointBlackboard>();
				wannaSavePointBlackboard.CheckPointId = CS_0024_003C_003E8__locals2.id;
				wannaSavePointBlackboard.rebornReset = false;
			}
		});
		cEJOAJIBBKA.NNLHJDLIEEP(Stage.Context.IAGBMBEDEGG, wannaPlayerActor.transform.position, Vector3.one, Quaternion.identity);
		cEJOAJIBBKA.DGFCIHCNDKP();
	}
}
