using System;
using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

public class GMEMOILEAHI : MHBKGGJEDMD
{
	private AVG3DCommand_Character JIPIECBHEEM;

	public string EEOJANDGDGI;

	public AnimationParam[] CJEDAHBCPJG;

	public DAKFKHMHMGB[] OPLHBDHKIJK;

	public string GNMFNBOGNPM;

	public uint DOEFMCBILJM;

	public uint GLMHFKJLMDP;

	private const float MJCGDILBIFH = 0.5f;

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

	public GMEMOILEAHI(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			JIPIECBHEEM = KILDIENPFIK as AVG3DCommand_Character;
			EEOJANDGDGI = JIPIECBHEEM.characterName;
			CJEDAHBCPJG = JIPIECBHEEM.animationParams;
			if (CJEDAHBCPJG == null)
			{
				CJEDAHBCPJG = Array.Empty<AnimationParam>();
			}
			OPLHBDHKIJK = JIPIECBHEEM.expressionParams;
			if (OPLHBDHKIJK == null)
			{
				OPLHBDHKIJK = Array.Empty<DAKFKHMHMGB>();
			}
			GNMFNBOGNPM = JIPIECBHEEM.movePathNodeName;
			DOEFMCBILJM = JIPIECBHEEM.trackSpeed;
			GLMHFKJLMDP = JIPIECBHEEM.gunId;
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCommandCharacter engine.DataManager.MetaData == null.");
			return;
		}
		bool flag = KABEFJGNOMD.IBLHFEPPAHI.EnableCharacterRootMotion && KABEFJGNOMD.MIAELJHKMCK.BJOAGADFGJA.Count > 0 && KABEFJGNOMD.MIAELJHKMCK.CHMEIDJCPML(KABEFJGNOMD.MIAELJHKMCK.BJOAGADFGJA.get_Item(0).HJKDOLPNPHK, EEOJANDGDGI);
		if (!flag)
		{
			KABEFJGNOMD.MIAELJHKMCK.CBDBOHBGBKP(EEOJANDGDGI);
		}
		List<AnimationParam> list = new List<AnimationParam>();
		if (EEOJANDGDGI == "Commander")
		{
			string kKECMLEGODA = "CommanderMale";
			if (Singleton<AccountNetCmdHandler>.Instance != null)
			{
				kKECMLEGODA = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "CommanderMale" : "CommanderFemale");
			}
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
		else
		{
			GameObject gameObject = KABEFJGNOMD.IBLHFEPPAHI.MetaData.JIPOHBMMHEL(EEOJANDGDGI);
			if (gameObject != null)
			{
				string kKECMLEGODA2 = gameObject.name.Replace("(Clone)", "");
				for (int j = 0; j < CJEDAHBCPJG.Length; j++)
				{
					AnimationParam animationParam3 = new AnimationParam();
					AnimationParam animationParam4 = CJEDAHBCPJG[j];
					animationParam3.animationName = animationParam4.animationName;
					animationParam3.delay = animationParam4.delay;
					animationParam3.isLoop = animationParam4.isLoop;
					animationParam3.animationCandidates = animationParam4.animationCandidates;
					list.Add(animationParam3);
					animationParam3.animationName = BIMHIAPDNGO.ECGLOGBBDMB(this, animationParam4, kKECMLEGODA2);
				}
			}
		}
		AVG3DCharacterManager.NMHEAHMIGMN nMHEAHMIGMN = new AVG3DCharacterManager.NMHEAHMIGMN(EEOJANDGDGI, GLMHFKJLMDP, list, OPLHBDHKIJK, LKAHMMGPCIF: false, KABEFJGNOMD.MIAELJHKMCK.BJOAGADFGJA.Count != 0);
		if (flag)
		{
			KABEFJGNOMD.IEMJPCPOJKP.LBCCJPICGHC(nMHEAHMIGMN, BNOPMGHLOHL: false, IINHHHNKGOE: true);
			PlayableDirector playableDirector = KABEFJGNOMD.MIAELJHKMCK.BJOAGADFGJA.get_Item(0).HJKDOLPNPHK;
			PlayableDirector playableDirector2 = KABEFJGNOMD.IEMJPCPOJKP.CMCLHAEMEFI(EEOJANDGDGI);
			if (playableDirector != null && playableDirector2 != null)
			{
				KABEFJGNOMD.MIAELJHKMCK.ACALHNJHAAI.BDFHPABDAFO();
				KABEFJGNOMD.MIAELJHKMCK.ANAKJGIMPON.BDFHPABDAFO();
				GameObject gameObject2 = KABEFJGNOMD.IEMJPCPOJKP.JIPOHBMMHEL(EEOJANDGDGI);
				string text = ((gameObject2 != null) ? gameObject2.name.Replace("(Clone)", "") : EEOJANDGDGI);
				Dictionary<string, string> kAEMJKEILPB = new Dictionary<string, string> { { text, text } };
				KABEFJGNOMD.MIAELJHKMCK.ACALHNJHAAI.CMKGOACFIJG(playableDirector, playableDirector2, 0.5f, kAEMJKEILPB);
				KABEFJGNOMD.MIAELJHKMCK.CBDBOHBGBKP(EEOJANDGDGI);
			}
			else if (playableDirector2 != null)
			{
				playableDirector2.Play();
			}
		}
		else
		{
			foreach (JJMBFFJGNJO item in KABEFJGNOMD.MIAELJHKMCK.BJOAGADFGJA)
			{
				item.ECPBEKACDEL = true;
			}
			KABEFJGNOMD.IEMJPCPOJKP.LBCCJPICGHC(nMHEAHMIGMN, BNOPMGHLOHL: true, IINHHHNKGOE: true);
		}
		if (!string.IsNullOrEmpty(EEOJANDGDGI))
		{
			KABEFJGNOMD.IBLHFEPPAHI.MetaData.HMNOGEMOGHA.set_Item(EEOJANDGDGI, nMHEAHMIGMN);
		}
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.EJMHFMKKJJH(this);
	}
}
