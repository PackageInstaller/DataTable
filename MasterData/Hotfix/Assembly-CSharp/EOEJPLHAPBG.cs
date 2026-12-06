using CommonFrameWork;
using Framework.Model;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Playables;

public class EOEJPLHAPBG : JENFJHDLHHO
{
	private KeyframeEventEmitter IACIHJNKBJE;

	private readonly IEFECCPHBFH JHOCBGIHGMH;

	public const string FEMODDLOBEC = "TimeOver";

	private void LEHAHMOJJLM(PlayableDirector BPNAMLNEDMJ)
	{
		BPPCGADLHGI();
		PKBFCMHNHAO();
		JFBLHAEAFBO.gameObject.SetActive(value: false);
		Singleton<BPKKMBMFOFD>.Instance.NPLJHENCKBG(JFBLHAEAFBO);
		EFNDAKEGJKM.stopped -= LEHAHMOJJLM;
		IACIHJNKBJE.BJMHHKALLOJ -= DLDNJJDLEBA;
		IACIHJNKBJE = null;
		EFNDAKEGJKM = null;
	}

	protected override void LKOLLIOIEBI(float PBJNMIALFIJ, float BBJGKMCLDNF)
	{
	}

	public EOEJPLHAPBG(INNEPKDCCGK LBAGFFMFJLC, NKHLABCOKNA DOHNFJGIJDP, IEFECCPHBFH FGJFDOFOKMC)
		: base(LBAGFFMFJLC, DOHNFJGIJDP)
	{
		JHOCBGIHGMH = FGJFDOFOKMC;
		HAFCFMEDFKB fJOHFBDLKDH = new HAFCFMEDFKB
		{
			NLCJHAFHLMG = HPAFCLOADNP.FHLLOFEAJDN,
			MGOJBDPJPNK = HPAFCLOADNP.JGBICJPANIC,
			KNIHJDIOJLA = HPAFCLOADNP.HJAMBANEMFE
		};
		JFBLHAEAFBO = Singleton<BPKKMBMFOFD>.Instance.FMIIAEFOBBB(fJOHFBDLKDH, FFCKJDNJJJE: true, 0L);
		EFNDAKEGJKM = JFBLHAEAFBO.GetComponentInChildren<PlayableDirector>(includeInactive: true);
		GameObject iOJPEFJHEJM = HPAFCLOADNP.JEMOHMDKCNI.JLJJLHALGAD as GameObject;
		SkillTimelineBehaviour.DPBACHHFKKE(EFNDAKEGJKM.gameObject, iOJPEFJHEJM);
		IACIHJNKBJE = JFBLHAEAFBO.GetComponentInChildren<KeyframeEventEmitter>(includeInactive: true);
		if (IACIHJNKBJE == null)
		{
			Debug.LogError(string.Format("{0} 预设上没有挂{1}脚本,请相关策划检查一下预设资源!", JFBLHAEAFBO.gameObject, "KeyframeEventEmitter"));
		}
		JFBLHAEAFBO.SetActive(value: false);
	}

	public override void DGFCIHCNDKP()
	{
		JHOCBGIHGMH.JMNPPJAJEHI();
		Animator animator = HPAFCLOADNP.JEMOHMDKCNI.HFDJAMHIMAA<Animator>();
		if (animator != null && !FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, animator, "Character_Unique"))
		{
			Debug.LogError("演出Timeline" + EFNDAKEGJKM.gameObject.name + "里没有找到名为Character_Unique的轨道！", EFNDAKEGJKM);
		}
		ModelLgpBehaviour modelLgpBehaviour = HPAFCLOADNP.JEMOHMDKCNI.EDKDAPFBELC<ModelLgpBehaviour>(DEGIKJNDPNE: true);
		if (modelLgpBehaviour != null)
		{
			FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, modelLgpBehaviour);
		}
		FEBFGMODJPK.MBAGHKDEMIK(EFNDAKEGJKM, animator.gameObject);
		Transform transform = JFBLHAEAFBO.transform;
		transform.SetParent(HPAFCLOADNP.JEMOHMDKCNI.IJEFOGPHPEI);
		transform.position = HPAFCLOADNP.JEMOHMDKCNI.BMPKMJAHGJB;
		transform.rotation = HPAFCLOADNP.JEMOHMDKCNI.MBBACMGANGM;
		LCBNCENBMPG = HPAFCLOADNP.JEMOHMDKCNI.BMPKMJAHGJB;
		AGEMJKIIPJH = HPAFCLOADNP.JEMOHMDKCNI.KEDKDBNFCJF;
		JFBLHAEAFBO.gameObject.SetActive(value: true);
		EFNDAKEGJKM.stopped += LEHAHMOJJLM;
		IACIHJNKBJE.BJMHHKALLOJ += DLDNJJDLEBA;
		if (JHOCBGIHGMH.GGEJODHACKI)
		{
			if (JHOCBGIHGMH.IEGDPHANAFN.Count > 0)
			{
				HPAFCLOADNP.JEMOHMDKCNI.ACPDBHOHOEF.FMIFFBLGHPL(JHOCBGIHGMH.IEGDPHANAFN.get_Item(0));
			}
			else
			{
				HPAFCLOADNP.JEMOHMDKCNI.ACPDBHOHOEF.JLDODGDMNFG(1f);
			}
		}
		AOPGEAKBLNI();
		EFNDAKEGJKM.Play();
	}

	private void DLDNJJDLEBA(string IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK == "TimeOver")
		{
			BPPCGADLHGI();
		}
	}

	private void BPPCGADLHGI()
	{
		if (BFNMHCFDELN != GEHILKEDDLP.Completed)
		{
			JHOCBGIHGMH.EKELMLFAEFL();
			MCHDLFOLIFB();
		}
	}
}
