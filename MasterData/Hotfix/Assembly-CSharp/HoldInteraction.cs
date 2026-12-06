using System;
using UnityEngine;

[Serializable]
public class HoldInteraction : NPEMBIDAKGH
{
	public float longPressCheck = 1f;

	public float tapDuration = 0.25f;

	public Action tapCallback;

	public Action clickCallback;

	private bool start;

	private float startTime;

	private int state;

	public void DJDHCBOKDCK(HIDInputActionBinding NFOHEPHCHGM, EACNPMBLDPG FEEDJFNIOJM)
	{
		if (FEEDJFNIOJM == EACNPMBLDPG.Canceled)
		{
			return;
		}
		if (!start)
		{
			startTime = Time.realtimeSinceStartup;
			start = true;
			if (clickCallback != null)
			{
				clickCallback?.Invoke();
			}
			else
			{
				NDLPBGGFIIO.NODDLJGGCOI(NFOHEPHCHGM, KJELEACLFJJ: true);
			}
		}
		switch (state)
		{
		case 0:
			if (Time.realtimeSinceStartup - startTime >= longPressCheck)
			{
				state = 1;
				if (tapCallback != null)
				{
					tapCallback();
				}
				else
				{
					NDLPBGGFIIO.NODDLJGGCOI(NFOHEPHCHGM, KJELEACLFJJ: true);
				}
				startTime = Time.realtimeSinceStartup;
			}
			break;
		case 1:
			if (Time.realtimeSinceStartup - startTime > tapDuration)
			{
				startTime = Time.realtimeSinceStartup;
				if (tapCallback != null)
				{
					tapCallback();
				}
				else
				{
					NDLPBGGFIIO.NODDLJGGCOI(NFOHEPHCHGM, KJELEACLFJJ: true);
				}
			}
			break;
		}
	}

	public void GGMBBFPLMHH()
	{
		start = false;
		state = 0;
		startTime = 0f;
	}
}
