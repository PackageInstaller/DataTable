using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

public class MLAFDGOEEII : MHBKGGJEDMD
{
	private AVG3DCommand_Timeline EPLELIEGEHG;

	public string LOFOELMBDBM;

	public string DHMDGHJLEGJ;

	public string JANFKIIFBHG;

	public bool EIJJJNEBLLN;

	public bool DHBGLLGMPDB;

	private bool BPLFNKGICEE;

	private GameObject EENPMKDECKK;

	private PlayableDirector KNPGBEBCLGF;

	private JJMBFFJGNJO FOAEPCIKGHN;

	private const float MJCGDILBIFH = 0.5f;

	public JJMBFFJGNJO IPAIBEKMKBJ => FOAEPCIKGHN;

	public override bool PIPFPHLHFGG()
	{
		return !DHBGLLGMPDB;
	}

	[CompilerGenerated]
	private void KALJAKIAEMO(GameObject CMGBGHBDKHN, PlayableDirector ACFBODIHAAH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB1*/;
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
		BPLFNKGICEE = true;
		if (FOAEPCIKGHN == null && EENPMKDECKK != null)
		{
			Object.Destroy(EENPMKDECKK);
		}
		FOAEPCIKGHN = null;
		EENPMKDECKK = null;
		KNPGBEBCLGF = null;
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (EPLELIEGEHG.IsMergeCommand && KABEFJGNOMD.MIAELJHKMCK.AFPHECIBJDD(LOFOELMBDBM))
		{
			LoggerHelper.Info("AVG3D AVG3DCommandTimeline " + LOFOELMBDBM + " avg3DCommand_Timeline.IsMergeCommand and IsPlayingSelectionTimeline");
			return;
		}
		if (EENPMKDECKK == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCommandTimeline " + LOFOELMBDBM + " _timelineGO ERROR");
			return;
		}
		if (KNPGBEBCLGF == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCommandTimeline " + LOFOELMBDBM + " _timelinePlayable ERROR");
			return;
		}
		if (KNPGBEBCLGF.extrapolationMode == DirectorWrapMode.Loop && !EIJJJNEBLLN)
		{
			LoggerHelper.Error("AVG3D AVG3DCommandTimeline " + LOFOELMBDBM + " loop setting error");
			return;
		}
		EENPMKDECKK.KJKHOEOBEPE(JLDANEKNAAH: true);
		bool flag = KABEFJGNOMD.IBLHFEPPAHI.EnableCharacterRootMotion;
		PlayableDirector playableDirector = null;
		bool flag2 = false;
		if (flag)
		{
			playableDirector = KABEFJGNOMD.IEMJPCPOJKP.CMCLHAEMEFI(DHMDGHJLEGJ);
			if (playableDirector != null)
			{
				flag2 = playableDirector.gameObject.activeSelf;
			}
			else
			{
				flag = false;
			}
		}
		GameObject gameObject = KABEFJGNOMD.IEMJPCPOJKP.JIPOHBMMHEL(DHMDGHJLEGJ);
		GPDCPOHFKPD gAHAKGEJNBO = KABEFJGNOMD.IEMJPCPOJKP.ENCCNKJMGJM(DHMDGHJLEGJ);
		KABEFJGNOMD.MIAELJHKMCK.KBGHJLHNIGN(gameObject, EENPMKDECKK, KNPGBEBCLGF);
		KABEFJGNOMD.MIAELJHKMCK.HGLPLFPBHAA(gameObject, EENPMKDECKK, KNPGBEBCLGF);
		KABEFJGNOMD.MIAELJHKMCK.CFGKOGAFLFM(EENPMKDECKK);
		KABEFJGNOMD.MIAELJHKMCK.ILJOMDDPJKI(gameObject, EENPMKDECKK, KNPGBEBCLGF);
		if (flag)
		{
			if (flag2 && !playableDirector.gameObject.activeSelf)
			{
				playableDirector.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		else
		{
			GameObject gameObject2 = KABEFJGNOMD.IEMJPCPOJKP.HILGKGABAMI(DHMDGHJLEGJ);
			if (gameObject2 != null)
			{
				gameObject2.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		FOAEPCIKGHN = KABEFJGNOMD.MIAELJHKMCK.AOLFMNDPBKE(new JJMBFFJGNJO.EPCHOPLBEOB(gameObject, KNPGBEBCLGF, EENPMKDECKK, EIJJJNEBLLN, gAHAKGEJNBO));
		if (flag && playableDirector != null)
		{
			KABEFJGNOMD.MIAELJHKMCK.ACALHNJHAAI.BDFHPABDAFO();
			KABEFJGNOMD.MIAELJHKMCK.ANAKJGIMPON.BDFHPABDAFO();
			string text = ((gameObject != null) ? gameObject.name.Replace("(Clone)", "") : DHMDGHJLEGJ);
			Dictionary<string, string> kAEMJKEILPB = new Dictionary<string, string> { { text, text } };
			KABEFJGNOMD.MIAELJHKMCK.ACALHNJHAAI.CMKGOACFIJG(playableDirector, KNPGBEBCLGF, 0.5f, kAEMJKEILPB);
			playableDirector.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (EPLELIEGEHG.IsMergeCommand && KABEFJGNOMD.MIAELJHKMCK.AFPHECIBJDD(LOFOELMBDBM))
		{
			KABEFJGNOMD.MIAELJHKMCK.IJKDIPFBFPP();
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		if (base.KOKDAPHLDLA(KABEFJGNOMD))
		{
			return true;
		}
		if (!PIPFPHLHFGG())
		{
			return true;
		}
		if (FOAEPCIKGHN == null || KNPGBEBCLGF == null)
		{
			return false;
		}
		if (EIJJJNEBLLN)
		{
			return false;
		}
		if (FOAEPCIKGHN.GABIINNFGKN)
		{
			return true;
		}
		if (!FOAEPCIKGHN.ILMPFJPCEPL)
		{
			return true;
		}
		return FOAEPCIKGHN.GCKEKIHDCJN;
	}

	[CompilerGenerated]
	private void HMNIEIJJGFG(GameObject CMGBGHBDKHN, PlayableDirector ACFBODIHAAH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB1*/;
	}

	public override void FANBMNGPLKC(AVG3DEngine KABEFJGNOMD)
	{
		base.FANBMNGPLKC(KABEFJGNOMD);
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.PPFCNGPDPBE(this);
	}

	public override void HCNACLAIJAB(AVG3DEngine KABEFJGNOMD)
	{
		if (!KABEFJGNOMD.AKFBPHIKGDJ.MLICKOMEAPI())
		{
			KABEFJGNOMD.AKFBPHIKGDJ.CDMFIAJFILN = false;
		}
		if (!KABEFJGNOMD.AKFBPHIKGDJ.CFNIPCAJDJF())
		{
			KABEFJGNOMD.AKFBPHIKGDJ.NBKJEBIIDAL = false;
		}
		DHBGLLGMPDB = false;
		if (EPLELIEGEHG.IsMergeCommand)
		{
			if (KABEFJGNOMD.MIAELJHKMCK.AFPHECIBJDD(LOFOELMBDBM))
			{
				KABEFJGNOMD.MIAELJHKMCK.IJKDIPFBFPP();
				return;
			}
			DHBGLLGMPDB = true;
			BPLFNKGICEE = false;
			KABEFJGNOMD.MIAELJHKMCK.JMACEELEMPE(LOFOELMBDBM, DHMDGHJLEGJ, (GameObject CMGBGHBDKHN, PlayableDirector ACFBODIHAAH) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xB1*/;
			});
			return;
		}
		DHBGLLGMPDB = true;
		BPLFNKGICEE = false;
		KABEFJGNOMD.MIAELJHKMCK.JMACEELEMPE(LOFOELMBDBM, DHMDGHJLEGJ, (GameObject CMGBGHBDKHN, PlayableDirector ACFBODIHAAH) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB1*/;
		});
	}

	public override void EKELMLFAEFL(AVG3DEngine KABEFJGNOMD)
	{
		base.EKELMLFAEFL(KABEFJGNOMD);
	}

	public bool IJNCFLMAJLB()
	{
		return EIJJJNEBLLN;
	}

	public MLAFDGOEEII(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			EPLELIEGEHG = KILDIENPFIK as AVG3DCommand_Timeline;
			LOFOELMBDBM = EPLELIEGEHG.name;
			DHMDGHJLEGJ = EPLELIEGEHG.modelName;
			JANFKIIFBHG = EPLELIEGEHG.trackName;
			EIJJJNEBLLN = EPLELIEGEHG.loop;
		}
	}
}
