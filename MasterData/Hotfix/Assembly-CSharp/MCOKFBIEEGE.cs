using System;
using System.Collections.Generic;
using Playstation.SDKBridge;
using UnityEngine;

public class MCOKFBIEEGE : COHNDGLKMON
{
	private List<ulong> ADCHFIKJIDB = new List<ulong>();

	private List<ulong> AKDNKBAOPEK;

	private float BKAHDCCPEHL;

	public Action EMOKKBAOCPE;

	public override HONHLOHHEBI DGFCIHCNDKP()
	{
		if (Time.time - BKAHDCCPEHL > 5f)
		{
			FGGGJKONIEL = HONHLOHHEBI.Success;
			KPJMJDBIFAE();
		}
		return FGGGJKONIEL;
	}

	private void KPJMJDBIFAE()
	{
		PlaystationSDKBridge.IMEHFOJFKKB.CLKKPNODEHC(ADCHFIKJIDB, AKDNKBAOPEK);
		EMOKKBAOCPE?.Invoke();
	}

	public override void CDDIIKKOFHM()
	{
		ADCHFIKJIDB = new List<ulong>();
		BKAHDCCPEHL = Time.time;
		FGGGJKONIEL = HONHLOHHEBI.Working;
	}

	public static MCOKFBIEEGE PIFPLKNKNLG(List<ulong> FMMAPFLDJAD, Action EMOKKBAOCPE)
	{
		return new MCOKFBIEEGE
		{
			AKDNKBAOPEK = FMMAPFLDJAD,
			EMOKKBAOCPE = EMOKKBAOCPE
		};
	}
}
