using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;

public class NPMAPFKGINB : LFLLPMBIKGI
{
	private NKHLABCOKNA MODDFOIKNPA;

	private GameObject GCKCOCPDMDH;

	private PlayableDirector EGDAIDPAHEE;

	private void NAGGDOEDDDD()
	{
		if (EGDAIDPAHEE != null)
		{
			EGDAIDPAHEE.stopped -= LEHAHMOJJLM;
			EGDAIDPAHEE = null;
		}
		IMACBEIAMOK iMACBEIAMOK = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (iMACBEIAMOK != null)
		{
			PIHCAOCMHFB pIHCAOCMHFB = iMACBEIAMOK.PIHCAOCMHFB;
			if (pIHCAOCMHFB != null)
			{
				pIHCAOCMHFB.LLJMDMEOLKJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public override void DGFCIHCNDKP()
	{
		IMACBEIAMOK iMACBEIAMOK = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		string text = string.Empty;
		HDNNIADDKFP hDNNIADDKFP = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(MODDFOIKNPA.OLGAMPAGFCE) as HDNNIADDKFP;
		if (hDNNIADDKFP != null)
		{
			HDNNIADDKFP.BJNMEKJOMEP bJNMEKJOMEP = hDNNIADDKFP.BKAELFLJJGK(MODDFOIKNPA.HNOBDDMAMNP.BJHIGAPDGBP);
			if (bJNMEKJOMEP?.JJAHBJMFAGF != null)
			{
				text = bJNMEKJOMEP.JJAHBJMFAGF.PFAJOFHNCAM;
				iMACBEIAMOK.PIHCAOCMHFB.BPDLGNHLNJK.text = bJNMEKJOMEP.NPPAMLKFKNA.OHJJNCNJCCN.MOLMKCBPIAH.EFBNCCHMFCE;
				iMACBEIAMOK.PIHCAOCMHFB.CJPNIKIIHBO.text = bJNMEKJOMEP.JJAHBJMFAGF.DJALINLLLHN.EFBNCCHMFCE;
				iMACBEIAMOK.PIHCAOCMHFB.GEDELJBMPCN.text = bJNMEKJOMEP.JJAHBJMFAGF.ONDDLKOHAGJ.EFBNCCHMFCE;
			}
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"无法找到支援单位演出配置{MODDFOIKNPA.OLGAMPAGFCE}");
			MCHDLFOLIFB();
			return;
		}
		iMACBEIAMOK.PIHCAOCMHFB.LLJMDMEOLKJ.SetActive(value: true);
		RenderTexture targetTexture = iMACBEIAMOK.PIHCAOCMHFB.DJOEBGPEPCA;
		string empty = string.Empty;
		empty = ((!IFONOONFFFM.DHJHGPKPPKI()) ? ("Assets/Cutscene/3D/Common/Timeline/SupportTeamTimeline/" + text + ".prefab") : ("Assets/Cutscene/3D/Common/Timeline/SupportTeamTimeline/" + text + "_Low.prefab"));
		GCKCOCPDMDH = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(empty);
		if (GCKCOCPDMDH == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("无法加载支援单位演出资源" + empty);
			MCHDLFOLIFB();
			return;
		}
		GCKCOCPDMDH.transform.rotation = Singleton<OGNDAJIEOHA>.Instance.HJAEABIOCNA;
		Camera componentInChildren = GCKCOCPDMDH.GetComponentInChildren<Camera>();
		componentInChildren.targetTexture = targetTexture;
		componentInChildren.farClipPlane = 400f;
		EGDAIDPAHEE = GCKCOCPDMDH.GetComponent<PlayableDirector>();
		Singleton<GHGCBIIEHFO>.Instance.EKPPLAFCKAO();
		Singleton<GHGCBIIEHFO>.Instance.FGDNGPEOOEC(NMBFAHLNFFF: true);
		GCKCOCPDMDH.SetActive(value: true);
		GCKCOCPDMDH.transform.position = new Vector3(0f, 500f, 0f);
		if (hDNNIADDKFP != null)
		{
			HDNNIADDKFP.BJNMEKJOMEP bJNMEKJOMEP2 = hDNNIADDKFP.BKAELFLJJGK(MODDFOIKNPA.HNOBDDMAMNP.BJHIGAPDGBP);
			if (bJNMEKJOMEP2?.JJAHBJMFAGF != null)
			{
				DOIAAKIFOEE.HCPEEIPKOAN(bJNMEKJOMEP2.JJAHBJMFAGF.BJHIGAPDGBP);
			}
		}
		EGDAIDPAHEE.stopped += LEHAHMOJJLM;
	}

	private void LEHAHMOJJLM(PlayableDirector BPNAMLNEDMJ)
	{
		Singleton<GHGCBIIEHFO>.Instance.FGDNGPEOOEC(NMBFAHLNFFF: false);
		GCKCOCPDMDH.SetActive(value: false);
		NAGGDOEDDDD();
		MCHDLFOLIFB();
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		NAGGDOEDDDD();
		if (GCKCOCPDMDH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GCKCOCPDMDH);
			GCKCOCPDMDH = null;
		}
		MODDFOIKNPA = null;
	}

	public NPMAPFKGINB(NKHLABCOKNA MBAFEMAKGLC)
	{
		MODDFOIKNPA = MBAFEMAKGLC;
	}

	protected override void LKOLLIOIEBI(float PBJNMIALFIJ, float BBJGKMCLDNF)
	{
	}
}
