using CommonFrameWork;
using MiniGames.Chess.Runtime;
using UnityEngine;

public class HPKFHINNGDB : KNENPGBDCJE
{
	public GameObject FPGEFLMBLHH;

	private bool KAKLDOEMKAD;

	public Animator JODIKCJCEIP;

	public ModelPointHolder BBOIDCPEEGM;

	public void LPPAJJGAGKC(BMGBLAKBGPL DCNCKLOKFJM)
	{
		JODIKCJCEIP?.SetInteger("Int", (int)DCNCKLOKFJM);
	}

	public override void ALFEAOLLACP()
	{
		if (KAKLDOEMKAD)
		{
			KAKLDOEMKAD = false;
			IGGPAILHDAB(ACKOOLJKGCD.OnDragEntityEnd);
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (GFInput.GetMouseButtonDown(0))
		{
			Physics.Raycast(Camera.main.ScreenPointToRay(GFInput.mousePosition), out var hitInfo);
			if (hitInfo.collider?.gameObject == FPGEFLMBLHH)
			{
				IGGPAILHDAB(ACKOOLJKGCD.OnDragEntityBegin);
				KAKLDOEMKAD = true;
			}
		}
		if (GFInput.GetMouseButtonUp(0) && KAKLDOEMKAD)
		{
			KAKLDOEMKAD = false;
			IGGPAILHDAB(ACKOOLJKGCD.OnDragEntityEnd);
		}
		if (KAKLDOEMKAD)
		{
			IGGPAILHDAB(ACKOOLJKGCD.OnDragEntity);
		}
	}

	public override void PPDFDNHBAIB()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FPGEFLMBLHH);
	}

	public override void BMMBONAJGPO(FBHGKEFNKJO ILCDDLDDHCM, MDOOOEFIHNC FEJNILNCPEL, object AAIHONDHEGA)
	{
		if (ILCDDLDDHCM == FBHGKEFNKJO.OnPauseGame && JODIKCJCEIP != null)
		{
			JODIKCJCEIP.speed = 0f;
		}
		if (ILCDDLDDHCM == FBHGKEFNKJO.OnResumeGame && JODIKCJCEIP != null)
		{
			JODIKCJCEIP.speed = 1f;
		}
	}

	public void GLGDGONNDCH(uint IMMJDDPMPDO)
	{
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(IMMJDDPMPDO);
		string lJOKKHADJFE = "Assets/ConfigPrefab/Character/Chess/" + dataById.FPGEFLMBLHH + "Chess/" + dataById.FPGEFLMBLHH + "Chess.prefab";
		FPGEFLMBLHH = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		if (!(FPGEFLMBLHH == null))
		{
			FPGEFLMBLHH.transform.SetParent(AGFOOEIJDHF.IIHMKDNGOAA);
			FPGEFLMBLHH.transform.MDCAEBBOIKK();
			JODIKCJCEIP = FPGEFLMBLHH.GetComponent<Animator>();
			BBOIDCPEEGM = FPGEFLMBLHH.GetComponent<ModelPointHolder>();
		}
	}

	public Transform GNGLOGNENCG(string CPPOFPLHDNJ)
	{
		Transform transform = BBOIDCPEEGM?.JOKJKBCBJAG(CPPOFPLHDNJ);
		if (!(transform != null))
		{
			return IIHMKDNGOAA;
		}
		return transform;
	}

	public override void FAGHHFMMNLH()
	{
	}
}
