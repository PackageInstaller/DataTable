using System;
using System.Collections.Generic;
using Playstation.SDKBridge;
using UnityEngine;

public class HBACIBFBHAJ : COHNDGLKMON
{
	private List<ulong> ADCHFIKJIDB = new List<ulong>();

	public Action EMOKKBAOCPE;

	private float BKAHDCCPEHL;

	private void KPJMJDBIFAE()
	{
		PlaystationSDKBridge.IMEHFOJFKKB.PIBNBIBAALI(ADCHFIKJIDB);
		EMOKKBAOCPE?.Invoke();
	}

	public override HONHLOHHEBI DGFCIHCNDKP()
	{
		if (Time.time - BKAHDCCPEHL > 10f)
		{
			FGGGJKONIEL = HONHLOHHEBI.Success;
			KPJMJDBIFAE();
		}
		return FGGGJKONIEL;
	}

	public static HBACIBFBHAJ PIFPLKNKNLG(Action EMOKKBAOCPE)
	{
		return new HBACIBFBHAJ
		{
			EMOKKBAOCPE = EMOKKBAOCPE
		};
	}

	public override void CDDIIKKOFHM()
	{
		FGGGJKONIEL = HONHLOHHEBI.Working;
		BKAHDCCPEHL = Time.time;
	}
}
