using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaBulletBlackboard))]
[RequireComponent(typeof(IWannaBulletBehaviour))]
public class IWannaBulletActor : IWannaActorBase
{
	private IWannaBulletBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaBulletBlackboard>();

	public IWannaBulletActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
	}

	public override bool DHCJIBKENDH()
	{
		return ICIFKLCECDC.GONFFBPLNAK.FFIDBACBGBP<IWannaActorBase>("ACTOR_BULLET_SHOOTER").AFGJDJJPBKG();
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void COMNJODKHHH()
	{
		base.COMNJODKHHH();
		if (CEGOMBCLFEM is JBEAJBNGAHC jBEAJBNGAHC)
		{
			ICIFKLCECDC.GONFFBPLNAK.GADGCNEMIBJ("INT_BULLET_SPEED", jBEAJBNGAHC.GMLNMKJCLGK);
			ICIFKLCECDC.GONFFBPLNAK.GADGCNEMIBJ("VECTOR3_BULLET_DIRECTION", jBEAJBNGAHC.ACCPPFCJFKG);
			ICIFKLCECDC.GONFFBPLNAK.GADGCNEMIBJ("INT_BULLET_DAMAGE", jBEAJBNGAHC.LOKMLJIFKIO);
			ICIFKLCECDC.GONFFBPLNAK.JHAGODECEDK("ACTOR_BULLET_SHOOTER", jBEAJBNGAHC.IELGBEFJPII);
			ICIFKLCECDC.StartTime = 0f;
			HPPKLLBMNAK();
		}
	}
}
