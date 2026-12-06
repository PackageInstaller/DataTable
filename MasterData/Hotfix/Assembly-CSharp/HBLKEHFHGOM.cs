using System;
using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using LogEngine;
using UnityEngine;

public class HBLKEHFHGOM : MHBKGGJEDMD
{
	private AVG3DCommand_NPC NENHJOFIECK;

	public string AJBFGKLLGIO;

	public AnimationParam[] CJEDAHBCPJG;

	public DAKFKHMHMGB[] OPLHBDHKIJK;

	public uint CLJKOPMDEHI;

	public HBLKEHFHGOM(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			NENHJOFIECK = KILDIENPFIK as AVG3DCommand_NPC;
			AJBFGKLLGIO = NENHJOFIECK.npcName;
			CJEDAHBCPJG = NENHJOFIECK.animationParams;
			if (CJEDAHBCPJG == null)
			{
				CJEDAHBCPJG = Array.Empty<AnimationParam>();
			}
			if (OPLHBDHKIJK == null)
			{
				OPLHBDHKIJK = Array.Empty<DAKFKHMHMGB>();
			}
			CLJKOPMDEHI = NENHJOFIECK.npcId;
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCommandNPC engine.DataManager.MetaData == null.");
			return;
		}
		GameObject gameObject = KABEFJGNOMD.IBLHFEPPAHI.MetaData.JIPOHBMMHEL(AJBFGKLLGIO);
		List<AnimationParam> list = new List<AnimationParam>();
		if (gameObject != null)
		{
			string kKECMLEGODA = gameObject.name.Replace("(Clone)", "");
			for (int i = 0; i < CJEDAHBCPJG.Length; i++)
			{
				AnimationParam animationParam = new AnimationParam();
				AnimationParam animationParam2 = CJEDAHBCPJG[i];
				animationParam.animationName = animationParam2.animationName;
				animationParam.delay = animationParam2.delay;
				animationParam.isLoop = animationParam2.isLoop;
				animationParam.animationCandidates = animationParam2.animationCandidates;
				list.Add(animationParam);
				animationParam.animationName = BIMHIAPDNGO.ECGLOGBBDMB(this, animationParam2, kKECMLEGODA);
			}
		}
		AVG3DCharacterManager.NMHEAHMIGMN bLBAOLKJKLI = new AVG3DCharacterManager.NMHEAHMIGMN(AJBFGKLLGIO, CLJKOPMDEHI, list, OPLHBDHKIJK, LKAHMMGPCIF: true);
		KABEFJGNOMD.IEMJPCPOJKP.LBCCJPICGHC(bLBAOLKJKLI);
	}
}
