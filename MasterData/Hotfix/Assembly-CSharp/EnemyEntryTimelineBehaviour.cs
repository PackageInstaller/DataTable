using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class EnemyEntryTimelineBehaviour : BarrackTrainingTimelineBase
{
	[CompilerGenerated]
	private readonly PNBBIBINLHI LIKOHIPHPHM__BackingField = PNBBIBINLHI.EnemyEntry;

	private Canvas JAOOCHFJHGJ;

	public override PNBBIBINLHI APDEAGJFCDI
	{
		[CompilerGenerated]
		get
		{
			return LIKOHIPHPHM__BackingField;
		}
	}

	public void FDLJEHIMFAD(Action<bool> HNLPNIFPNNG)
	{
		JAOOCHFJHGJ = gameObject.GetComponentInChildren<Canvas>(includeInactive: true);
		HNLPNIFPNNG?.Invoke(obj: true);
	}

	protected override void ACMCJCLEPDC()
	{
		if ((bool)JAOOCHFJHGJ)
		{
			JAOOCHFJHGJ.gameObject.SetActive(value: false);
		}
		base.ACMCJCLEPDC();
	}
}
