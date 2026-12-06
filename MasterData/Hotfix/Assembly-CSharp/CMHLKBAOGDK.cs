using CommonFrameWork;
using GF2.Message;

public class CMHLKBAOGDK : IAOGGFAJBDH
{
	protected override string LIGNKAGDCNO()
	{
		return "DarkCarSecretBehavior";
	}

	public override void FAHBAIGEDHJ(PMHLCLKODFC FFFGAJGEOLP, JCHOHHNPDKG PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(2000002u, FFFGAJGEOLP.GIHKAGKCKEL, HMHFEGCAJIL.Secret);
	}

	public override void GDFIIIIBNKO(PMHLCLKODFC FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.SendMessage(2000001u, FFFGAJGEOLP.GIHKAGKCKEL, HMHFEGCAJIL.Secret);
	}
}
