using DarkUnitWorld.DzBehaviorTree;

public abstract class OJABECLFBJP : KPHJAPNJFKP
{
	private DzBehaviorTreeProxy GABDHFBKOBA;

	public override void ALILBCKNEIJ()
	{
		GABDHFBKOBA?.ResetBehaviour();
	}

	protected abstract string LIGNKAGDCNO();

	public override void GDFIIIIBNKO(PMHLCLKODFC FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		if (GABDHFBKOBA == null)
		{
			GABDHFBKOBA = new DzBehaviorTreeProxy(FFFGAJGEOLP.GIHKAGKCKEL);
			GABDHFBKOBA.LoadResource($"{FFFGAJGEOLP.GIHKAGKCKEL.JOHAFKBDFPB.HEDPEIBJEEE}_{FFFGAJGEOLP.GIHKAGKCKEL.JIKEGFMPGMP}", LIGNKAGDCNO());
		}
		GABDHFBKOBA.StartBehavior(FFFGAJGEOLP.GIHKAGKCKEL.NDNFELNOEHO);
	}

	public override void OONPKLNIDAK(PMHLCLKODFC FFFGAJGEOLP)
	{
		base.OONPKLNIDAK(FFFGAJGEOLP);
		GABDHFBKOBA?.Destroy();
		GABDHFBKOBA = null;
	}

	protected OJABECLFBJP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -1;
		/*Error near IL_0003: Unknown opcode: 0xAB*/;
	}

	public override void LKOLLIOIEBI(PMHLCLKODFC FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		GABDHFBKOBA?.UpdateBehaviorTree();
	}

	public override void FAHBAIGEDHJ(PMHLCLKODFC FFFGAJGEOLP, JCHOHHNPDKG PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		GABDHFBKOBA?.StopBehavior();
	}
}
