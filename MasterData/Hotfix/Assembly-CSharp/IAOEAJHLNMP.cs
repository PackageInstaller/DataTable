using System.Collections.Generic;
using Animancer;
using GF.DarKov;
using UnityEngine;

internal sealed class IAOEAJHLNMP : KFPDKMLBJBA
{
	private EOLMNLCODGP IMMFPFCGBFF;

	private string FBEIFLHJLEI;

	private string EGFCGPMBDIL;

	private AnimancerState AGJGCDIDOIH;

	private readonly Dictionary<AnimancerState, float> BMHJMEKBKOK = new Dictionary<AnimancerState, float>();

	public bool CJMIODAMPAK => IMMFPFCGBFF != null;

	public bool EOLIJKFOMDE
	{
		get
		{
			if (AGJGCDIDOIH == null || AGJGCDIDOIH.Length <= 0f)
			{
				return false;
			}
			return AGJGCDIDOIH.NormalizedTime >= 1f;
		}
	}

	public bool PADJHECFOCO(string MCIGEDGMPKK, int DBCJOJGIAGB, float JGKPMLJCJDL)
	{
		if (IMMFPFCGBFF == null || string.IsNullOrEmpty(MCIGEDGMPKK))
		{
			return false;
		}
		AnimancerState animancerState = IMMFPFCGBFF.EFLNMFNCJEM(MCIGEDGMPKK, DBCJOJGIAGB);
		if (animancerState == null)
		{
			return false;
		}
		AnimancerState animancerState2 = IMMFPFCGBFF.PADJHECFOCO(animancerState, DBCJOJGIAGB, JGKPMLJCJDL);
		if (animancerState2 == null)
		{
			return false;
		}
		animancerState2.Time = 0f;
		LBBINAIMNHI(animancerState2);
		AGJGCDIDOIH = animancerState2;
		return true;
	}

	public void NNANHFAGKBI(float PHLIBECGKMO)
	{
		if (IMMFPFCGBFF != null)
		{
			IMMFPFCGBFF.ILJANAJFKFK.Playable.PauseGraph();
			IMMFPFCGBFF.NOLOHKKKDAO(PHLIBECGKMO);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (AGJGCDIDOIH != null)
		{
			AGJGCDIDOIH.Stop();
		}
		foreach (KeyValuePair<AnimancerState, float> item in BMHJMEKBKOK)
		{
			if (item.Key != null)
			{
				item.Key.Speed = item.Value;
			}
		}
		BMHJMEKBKOK.Clear();
		AGJGCDIDOIH = null;
		IMMFPFCGBFF = null;
		if (!string.IsNullOrEmpty(FBEIFLHJLEI))
		{
			PBBDCHLHEGL.DEAGFOOGAHP(FBEIFLHJLEI);
			FBEIFLHJLEI = null;
		}
		if (!string.IsNullOrEmpty(EGFCGPMBDIL))
		{
			PBBDCHLHEGL.DEAGFOOGAHP(EGFCGPMBDIL);
			EGFCGPMBDIL = null;
		}
	}

	private void LBBINAIMNHI(AnimancerState DCNCKLOKFJM)
	{
		if (BMHJMEKBKOK.TryGetValue(DCNCKLOKFJM, out var value))
		{
			DCNCKLOKFJM.Speed = value;
			BMHJMEKBKOK.Remove(DCNCKLOKFJM);
		}
	}

	public bool PMEANKAEGJI(string MCIGEDGMPKK, int DBCJOJGIAGB)
	{
		if (IMMFPFCGBFF != null && !string.IsNullOrEmpty(MCIGEDGMPKK) && DBCJOJGIAGB >= 0)
		{
			return IMMFPFCGBFF.EFLNMFNCJEM(MCIGEDGMPKK, DBCJOJGIAGB) != null;
		}
		return false;
	}

	public bool LIJAHEOMMJB(string MCIGEDGMPKK, int DBCJOJGIAGB, float JGKPMLJCJDL, float GMLNMKJCLGK)
	{
		if (IMMFPFCGBFF == null || string.IsNullOrEmpty(MCIGEDGMPKK))
		{
			return false;
		}
		AnimancerState animancerState = IMMFPFCGBFF.EFLNMFNCJEM(MCIGEDGMPKK, DBCJOJGIAGB);
		if (animancerState == null)
		{
			return false;
		}
		if (animancerState != AGJGCDIDOIH || !animancerState.IsPlaying)
		{
			AnimancerState animancerState2 = IMMFPFCGBFF.PADJHECFOCO(animancerState, DBCJOJGIAGB, JGKPMLJCJDL);
			if (animancerState2 == null)
			{
				return false;
			}
			animancerState2.Time = 0f;
			animancerState = animancerState2;
		}
		if (!BMHJMEKBKOK.ContainsKey(animancerState))
		{
			BMHJMEKBKOK.Add(animancerState, animancerState.Speed);
		}
		animancerState.Speed = GMLNMKJCLGK;
		AGJGCDIDOIH = animancerState;
		return true;
	}

	public bool PDOAHGJJJAM(GameObject IIHMKDNGOAA, FIPJHKEBDCN FPGEFLMBLHH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (IIHMKDNGOAA == null)
		{
			PGJKIKKCAPJ = "root is null";
			return false;
		}
		AnimancerComponent componentInChildren = IIHMKDNGOAA.GetComponentInChildren<AnimancerComponent>(includeInactive: true);
		if (componentInChildren == null)
		{
			PGJKIKKCAPJ = "no AnimancerComponent";
			return false;
		}
		FBEIFLHJLEI = FPGEFLMBLHH.NDLMMNMMFNK + "animancer_layer_config.asset";
		StateMachineData stateMachineData = PBBDCHLHEGL.EOOJPPCBNLE<StateMachineData>(FBEIFLHJLEI);
		if (stateMachineData == null)
		{
			PGJKIKKCAPJ = "层配置缺失(" + FPGEFLMBLHH.NDLMMNMMFNK + "animancer_layer_config.asset),拒绝装配以免污染共享动画层";
			return false;
		}
		EGFCGPMBDIL = FPGEFLMBLHH.NDLMMNMMFNK + "animancer_config.asset";
		AnimancerClipsConfig animancerClipsConfig = PBBDCHLHEGL.EOOJPPCBNLE<AnimancerClipsConfig>(EGFCGPMBDIL);
		if (animancerClipsConfig == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[Cutscene] clip config missing dir=" + FPGEFLMBLHH.NDLMMNMMFNK + ", actor anim will not play");
		}
		IMMFPFCGBFF = new EOLMNLCODGP();
		IMMFPFCGBFF.NPDMGKJOMDO(componentInChildren, stateMachineData, animancerClipsConfig);
		return true;
	}

	public void GLKFBGOLJFK()
	{
		if (AGJGCDIDOIH != null && !(AGJGCDIDOIH.Length <= 0f))
		{
			AGJGCDIDOIH.NormalizedTime = 1f;
		}
	}

	public void OHLHFBOOAHB()
	{
		if (IMMFPFCGBFF != null)
		{
			IMMFPFCGBFF.ILJANAJFKFK.Animator.fireEvents = false;
			IMMFPFCGBFF.ILJANAJFKFK.Playable.PauseGraph();
		}
	}

	public void MNHNFENKCPP(Vector2 OHONBAIHFMB)
	{
		if (AGJGCDIDOIH is MixerState<Vector2> mixerState)
		{
			mixerState.Parameter = OHONBAIHFMB;
		}
		else if (AGJGCDIDOIH is MixerState<float> mixerState2)
		{
			mixerState2.Parameter = OHONBAIHFMB.x;
		}
	}
}
