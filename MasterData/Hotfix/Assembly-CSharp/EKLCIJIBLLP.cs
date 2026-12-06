using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

public class EKLCIJIBLLP : IALDMMBIMPE
{
	private CinemachineBrain GHGEOHOLHEA;

	private bool HAMFFMGEFMI;

	private GameObject GCKCOCPDMDH;

	private GameObject NPPPANECOIF;

	protected override bool GGCMJEPFFIN => true;

	private void CCCELHGDGHL(PlayableDirector DGHDEHALJAN)
	{
		Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/SkipCanvas.prefab").GetComponent<SkipShowCtrl>().onSkip = INABELFAFKF;
		DGHDEHALJAN.stopped += (PlayableDirector GLMFLEDLPEK) =>
		{
			INABELFAFKF();
		};
	}

	private void INABELFAFKF()
	{
		if (HAMFFMGEFMI)
		{
			HAMFFMGEFMI = false;
			Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: true);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GCKCOCPDMDH);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NPPPANECOIF);
			ONCPBFMFFII(KFHDJIHKEHP: true);
			LoggerHelper.Info("[DZ_Camera] 展示迷雾效果结束");
		}
	}

	private string AGNLCPMJJAG()
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.HOEMHPKCMBO()}DzScene{DMAIBPDOCDD.BNNAOFANOEO.GMDNMDHMKPM}";
	}

	protected override void PPDFDNHBAIB()
	{
		INEMMMDIKIL.BGEOHDGJPOC(GCKCOCPDMDH);
		INEMMMDIKIL.BGEOHDGJPOC(NPPPANECOIF);
	}

	protected override void DOOCCEOCFCO()
	{
		GHGEOHOLHEA = NKKIJGDCLGA.NKAPEHMHMDB.GetComponent<CinemachineBrain>();
	}

	private bool PMBFNNAECOG()
	{
		if (DMAIBPDOCDD.BNNAOFANOEO.GMDNMDHMKPM == -1)
		{
			return false;
		}
		if (ONCPBFMFFII(KFHDJIHKEHP: false) == 0)
		{
			return false;
		}
		return true;
	}

	protected override void KMOJODPFGFL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110016u, LAHHHHIIJHD);
		INABELFAFKF();
	}

	protected override void KEINKKPOJNL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1110016u, LAHHHHIIJHD);
	}

	public EKLCIJIBLLP(GameObject GHOGAOMOFMP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 53;
		/*Error near IL_0004: Unknown opcode: 0xFC*/;
	}

	private int ONCPBFMFFII(bool KFHDJIHKEHP)
	{
		int num = (KFHDJIHKEHP ? 1 : 0);
		if (!KFHDJIHKEHP)
		{
			return PlayerPrefs.GetInt(AGNLCPMJJAG(), num);
		}
		PlayerPrefs.SetInt(AGNLCPMJJAG(), num);
		return num;
	}

	[CompilerGenerated]
	private void HIJIKEINNJH(PlayableDirector GLMFLEDLPEK)
	{
		INABELFAFKF();
	}

	private void LAHHHHIIJHD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		string oICLNGFHCKK = "l_main_yellow_port_04_TL_01";
		if (!PMBFNNAECOG())
		{
			return;
		}
		HAMFFMGEFMI = true;
		Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: false);
		GCKCOCPDMDH = Singleton<JIHMNDGPNMF>.Instance.CGPCEHKGGOI(oICLNGFHCKK);
		PlayableDirector componentInChildren = GCKCOCPDMDH.GetComponentInChildren<PlayableDirector>();
		Type typeFromHandle = typeof(CinemachineBrain);
		foreach (PlayableBinding output in componentInChildren.playableAsset.outputs)
		{
			if (!(output.outputTargetType != typeFromHandle))
			{
				componentInChildren.SetGenericBinding(output.sourceObject, GHGEOHOLHEA);
			}
		}
		CCCELHGDGHL(componentInChildren);
	}
}
