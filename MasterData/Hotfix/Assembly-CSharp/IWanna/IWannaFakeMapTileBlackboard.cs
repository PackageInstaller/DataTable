using System;
using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using UnityEngine;

namespace IWanna;

public class IWannaFakeMapTileBlackboard : IWannaBlackboardBase
{
	public SpriteRenderer renderer;

	public Sequence FadeSeq;

	[NonSerialized]
	public BOPGCPBIKLA FadeStatus = BOPGCPBIKLA.Show;

	public float fadeTime = 0.5f;

	[JDIMOFDFJIA]
	public string style;

	public bool wasInRange;

	public uint FadeTag;

	public float NFDIABMJDEI => renderer.color.a;

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("fadeTime", out value))
		{
			fadeTime = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("FadeTag", out value))
		{
			FadeTag = Convert.ToUInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
	}

	protected override void DOOCCEOCFCO()
	{
		base.DOOCCEOCFCO();
		FadeStatus = BOPGCPBIKLA.Show;
	}

	public override void FKBEHNIDJED()
	{
		base.FKBEHNIDJED();
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"fadeTime:{fadeTime},");
		MKBCPAMGEJG.Append($"FadeTag:{FadeTag},");
		MKBCPAMGEJG.Append("style:" + style + ",");
	}
}
