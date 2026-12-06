using System;
using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using UnityEngine;

namespace IWanna;

public class IWannaEnvBlackboard : IWannaBlackboardBase
{
	[JDIMOFDFJIA]
	public string style;

	public SpriteRenderer renderer;

	public Sequence FadeSeq;

	[NonSerialized]
	public BOPGCPBIKLA FadeStatus = BOPGCPBIKLA.Show;

	public float fadeTime = 0.5f;

	public bool wasInRange;

	public uint FadeTag;

	public bool NeedFadeEnv;

	public float NFDIABMJDEI => renderer.color.a;

	protected override void DOOCCEOCFCO()
	{
		base.DOOCCEOCFCO();
		FadeStatus = BOPGCPBIKLA.Show;
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append("style:" + style + ",");
		MKBCPAMGEJG.Append($"fadeTime:{fadeTime},");
		MKBCPAMGEJG.Append($"FadeTag:{FadeTag},");
		MKBCPAMGEJG.Append($"NeedFadeEnv:{(NeedFadeEnv ? 1 : 0)},");
	}

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
		if (DMLAAAJAFLL.TryGetValue("fadeTime", out value))
		{
			fadeTime = JEMGOGIHDIO(value);
		}
		if (DMLAAAJAFLL.TryGetValue("FadeTag", out value))
		{
			FadeTag = Convert.ToUInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("NeedFadeEnv", out value))
		{
			NeedFadeEnv = CKIFJINKFBM(value);
		}
	}
}
