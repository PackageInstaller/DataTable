using System.Text;
using UnityEngine;

namespace IWanna;

[RequireComponent(typeof(IWannaGoldBehaviour))]
[RequireComponent(typeof(IWannaGoldBlackboard))]
public class IWannaGoldActor : IWannaActorBase
{
	private IWannaGoldBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaGoldBlackboard>();

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ICIFKLCECDC.HOGNPFPLAKF(stringBuilder);
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override JCBJLMJPPFG DNHJLDIDFHK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IWannaGoldActor()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA9*/;
	}

	protected override void COMNJODKHHH()
	{
		base.COMNJODKHHH();
		IWannaGameSave.Instance.CurrentStageSave.NHLLGNICDAD(EEIHHPDOLBF);
	}
}
