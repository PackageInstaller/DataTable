using System;
using System.Runtime.CompilerServices;
using Framework.Model;
using UnityEngine;
using UnityEngine.Playables;

public sealed class EndingIdleTimelineBehaviour : BarrackTrainingTimelineBase
{
	[CompilerGenerated]
	private readonly PNBBIBINLHI LIKOHIPHPHM__BackingField = PNBBIBINLHI.EndingIdle;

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
		GameObject lLJMDMEOLKJ = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.LLJMDMEOLKJ;
		ModelLgpBehaviour component = lLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
		EOICOPLMKAL eOICOPLMKAL = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.EOICOPLMKAL;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(eOICOPLMKAL.BOHJCMEPBHO);
		if (dataById != null)
		{
			NJGKEBFBJGB(lLJMDMEOLKJ, component, dataById, eOICOPLMKAL.AEHJFOBNOHA(), eOICOPLMKAL.GKPPPLJANMI());
		}
		transform.rotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
		GJLMNAGABCP.extrapolationMode = DirectorWrapMode.Loop;
		HNLPNIFPNNG?.Invoke(obj: true);
	}

	protected override void ACMCJCLEPDC()
	{
	}
}
