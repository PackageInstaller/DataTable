using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaWalkerLocomotionBehaviour))]
[RequireComponent(typeof(IWannaWalkerBehaviour))]
[RequireComponent(typeof(IWannaWalkerBlackboard))]
public class IWannaWalkerActor : IWannaActorBase
{
	private IWannaWalkerBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaWalkerBlackboard>();

	public IWannaWalkerActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Read out of bounds.*/;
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

	protected override void COMNJODKHHH()
	{
		base.COMNJODKHHH();
		ICIFKLCECDC.AnimationProxy = new WalkerAnimationProxy();
		ICIFKLCECDC.AnimationProxy.Blackboard = ICIFKLCECDC;
		ICIFKLCECDC.AnimationProxy.LPGHBBNLIFA();
		ICIFKLCECDC.spine = GetComponentInChildren<GFSpine>();
		ICIFKLCECDC.spine.gameObject.GetComponent<MeshRenderer>().sortingOrder = 2;
		if (ICIFKLCECDC.VisRoot != null)
		{
			Vector3 localPosition = ICIFKLCECDC.VisRoot.localPosition;
			float num = 0.0001f;
			int num2 = 10000;
			int num3 = (int)(AMOIHKOCEAL() % (ulong)num2);
			localPosition.z += (float)num3 * num;
			ICIFKLCECDC.VisRoot.localPosition = localPosition;
		}
	}
}
