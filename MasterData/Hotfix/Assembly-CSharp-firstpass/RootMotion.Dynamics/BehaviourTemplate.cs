using UnityEngine;

namespace RootMotion.Dynamics;

[AddComponentMenu("Scripts/RootMotion.Dynamics/PuppetMaster/Behaviours/BehaviourTemplate")]
public class BehaviourTemplate : BehaviourBase
{
	private const string IBHODKNHAPH = "BehaviourTemplate";

	public SubBehaviourCOM centerOfMass;

	public LayerMask groundLayers;

	public PuppetEvent onLoseBalance;

	public float loseBalanceAngle = 60f;

	protected override void PNKJEPEFJMJ(JBOBCMHHCCC GGJHPICOAOI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	protected override void HJBGILGCHND()
	{
	}

	protected override void GENKHADAPCB(CJIOMPGICEN HCAMKFEPJJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	protected override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
	}

	protected override void PAEMALJELEO(float PHLIBECGKMO)
	{
		if (centerOfMass.angle > loseBalanceAngle)
		{
			onLoseBalance.BHJJHABHLIL(puppetMaster);
		}
	}

	protected override void DFFODAOPDON()
	{
		centerOfMass.DIJEBFFMCGA(this, groundLayers);
	}

	protected override string KGNDJEHCNCC()
	{
		return "BehaviourTemplate";
	}

	public override void ICECPBCCPFM()
	{
	}

	protected override void EFECIMHADGC()
	{
	}
}
