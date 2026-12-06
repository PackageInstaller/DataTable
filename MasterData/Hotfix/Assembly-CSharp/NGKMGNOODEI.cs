using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace;
using LogEngine;
using UnityEngine;

public class NGKMGNOODEI : IHFCEBPEJHG
{
	public static float PFLKPNDHOEN = 2f;

	[CompilerGenerated]
	private GameObject OJIPBCIIKNB__BackingField;

	private PAIEPNICHFD PKHKMOECAKJ;

	private List<int> OMMHGONKNBA = new List<int>();

	private MNHBLAKDCPN OAMEOIEEJOC = new MNHBLAKDCPN(2);

	public override string GDFKCANJPHO => "CMGuideCamera";

	public override JFMFIBLOPCJ NEEEBMNANPD
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public GameObject IAGKIGFCLLM
	{
		[CompilerGenerated]
		get
		{
			return OJIPBCIIKNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OJIPBCIIKNB__BackingField = value;
		}
	}

	protected override void OJJAEOOHCKB()
	{
		base.OJJAEOOHCKB();
		PKHKMOECAKJ?.HEKHPDNAFMB(DMABCFMOFHP: true);
		PKHKMOECAKJ = null;
		if (OMMHGONKNBA.Count > 0)
		{
			foreach (int item in OMMHGONKNBA)
			{
				DMAIBPDOCDD.OAENGIFIFHA.MFGGFIOFNMG((uint)item);
			}
			OMMHGONKNBA.Clear();
		}
		OAMEOIEEJOC.HOBJOPKIAIN(DMABCFMOFHP: true);
		MBLPKENIAKM(null);
	}

	private bool GEMPKGACJMA(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		BNNGFBOANFK(0f);
		return true;
	}

	private bool BENPIOLFCNL(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		OBOONDNMPED<GDEDDGIKKPD>(null, MAMDJECMAAF: false);
		CBKKMGEBFPF("CameraEffectConfig", AKFBPHIKGDJ);
		return true;
	}

	protected override void BACOJANLEIE()
	{
		INEMMMDIKIL.BGEOHDGJPOC(IAGKIGFCLLM);
		NIMAJCCANDJ(1110019u, CDFCDANKHAK);
		NIMAJCCANDJ(1110024u, DHGLDLDBIJD);
		NIMAJCCANDJ(301058u, DPMAMMIAMKN);
		NIMAJCCANDJ(1110003u, BENPIOLFCNL);
		NIMAJCCANDJ(1100021u, GEMPKGACJMA);
	}

	private bool DHGLDLDBIJD(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (KADMGCKFHND is DNJBEJGCEKM dNJBEJGCEKM)
		{
			int num = (int)dNJBEJGCEKM.PGLIFEADPLM;
			if (num > 0)
			{
				LoggerHelper.Info($"[Tutorial] 新手引导. 刷新镜头效果 ID:[{num}]");
				OMMHGONKNBA.Add(num);
				DMAIBPDOCDD.OAENGIFIFHA.GPGEDOKFPDC((uint)num);
			}
			else
			{
				if (num < 0)
				{
					LoggerHelper.Info("[Tutorial] 新手引导. 重置镜头效果. ID:[-1]");
					foreach (int item in OMMHGONKNBA)
					{
						DMAIBPDOCDD.OAENGIFIFHA.MFGGFIOFNMG((uint)item);
					}
					OMMHGONKNBA.Clear();
					return true;
				}
				LoggerHelper.Info("[Tutorial] 新手引导. 无任何镜头效果");
			}
		}
		else
		{
			LoggerHelper.Error("新手引导镜头：TutorialCameraSetChange参数不对");
		}
		return true;
	}

	protected override void ALEAKJBMIJL()
	{
		base.ALEAKJBMIJL();
		BNNGFBOANFK(1f);
	}

	private bool CDFCDANKHAK(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (KADMGCKFHND is DNJBEJGCEKM { PGLIFEADPLM: PAIEPNICHFD pAIEPNICHFD })
		{
			if (pAIEPNICHFD.AFFJPPPMDLD())
			{
				if (PKHKMOECAKJ != null)
				{
					PKHKMOECAKJ.HEKHPDNAFMB(DMABCFMOFHP: true);
				}
				PKHKMOECAKJ = pAIEPNICHFD;
				ELLJDICMPEC();
			}
			else
			{
				pAIEPNICHFD.HEKHPDNAFMB(DMABCFMOFHP: false);
				LoggerHelper.Error($"新手引导镜头：镜头参数不对，类型:{pAIEPNICHFD.GetType()}");
			}
		}
		else
		{
			LoggerHelper.Error("新手引导镜头：镜头参数不对");
		}
		return true;
	}

	private void LFHOLHGGOCA()
	{
		if (PKHKMOECAKJ != null)
		{
			IAGKIGFCLLM.transform.position = PKHKMOECAKJ.DDKKFJABKDI();
			PKHKMOECAKJ.HEKHPDNAFMB(DMABCFMOFHP: true);
		}
		JOLAGOIAAEH();
	}

	protected override void FFCKIDCPOGO()
	{
		IAGKIGFCLLM = INEMMMDIKIL.JOJECJKDEOF(null, "Guide4Follow");
		POKNMPLHGLK(1110019u, CDFCDANKHAK);
		POKNMPLHGLK(1110024u, DHGLDLDBIJD);
		POKNMPLHGLK(301058u, DPMAMMIAMKN);
		POKNMPLHGLK(1110003u, BENPIOLFCNL);
		POKNMPLHGLK(1100021u, GEMPKGACJMA);
	}

	private void ELLJDICMPEC()
	{
		HMCMDGIIIEA();
		IAGKIGFCLLM.transform.position = PKHKMOECAKJ.DDKKFJABKDI();
		DMAIBPDOCDD.OAENGIFIFHA.OPHOAJDFPLO(new DzCameraSettingData
		{
			Follow = IAGKIGFCLLM.transform,
			Distance = JPKCGPJHJFK.CBMMNJHIOLH
		});
		CEICBFHCAME(new HJDNOAMPNDA(PFLKPNDHOEN, LFHOLHGGOCA));
	}

	protected override void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
		base.MADNNPCIJGL();
		OAMEOIEEJOC.DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		IAGKIGFCLLM.transform.position = BJGCNJKPAGC.position;
		MBLPKENIAKM(IAGKIGFCLLM.transform);
		OMMHGONKNBA.Clear();
		JOLAGOIAAEH();
	}

	private bool DPMAMMIAMKN(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		PKHKMOECAKJ = null;
		EBMBDJLLLAK();
		foreach (int item in OMMHGONKNBA)
		{
			DMAIBPDOCDD.OAENGIFIFHA.MFGGFIOFNMG((uint)item);
		}
		OMMHGONKNBA.Clear();
		OBOONDNMPED<BKLABHAFBJA>(null, MAMDJECMAAF: false);
		return true;
	}
}
