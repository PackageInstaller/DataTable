using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace UI._3DModel.FurnitureShowScene;

public class FurnitureShowHelper : MonoSingleton<FurnitureShowHelper>
{
	public enum PKFNINLHNOI
	{
		Display,
		Free
	}

	[SerializeField]
	public FurnitureShowObjManager FurnitureShowObjManager;

	[SerializeField]
	public FurnitureShowCameraManager FurnitureShowCameraManager;

	public PKFNINLHNOI showMode;

	[CompilerGenerated]
	private IBCGBDKBJGM KDOOIEODHEK__BackingField;

	public Action EntersDisplayStarAction;

	public Action EntersDisplayEndAction;

	public Action EntersFreeStarAction;

	public Action EntersFreeEndAction;

	public IBCGBDKBJGM GMOEDEAPDJM
	{
		[CompilerGenerated]
		get
		{
			return KDOOIEODHEK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDOOIEODHEK__BackingField = value;
		}
	}

	public void LJCEGMNMCOC()
	{
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC += FurnitureShowObjManager.NNLHDFNIOBC;
		Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD += FurnitureShowObjManager.MPKFMMPFGBK;
	}

	public void ECALIKIMCFI(GameObject PJIBLJBPEAO)
	{
		switch (showMode)
		{
		case PKFNINLHNOI.Display:
			FurnitureShowCameraManager.JBMMDGNKKJN().Forget();
			break;
		case PKFNINLHNOI.Free:
			FurnitureShowCameraManager.ICCOCDHOFND().Forget();
			break;
		}
	}

	public void CLNAGNNMJEH()
	{
		FurnitureShowCameraManager.ICCOCDHOFND().Forget();
	}

	public void DCLEEJFCIMM(Action LBMGENDDBAI)
	{
		EntersFreeStarAction = LBMGENDDBAI;
	}

	public override void Awake()
	{
		base.Awake();
		showMode = PKFNINLHNOI.Display;
	}

	public void GFLGLGFBKDM(Action LBMGENDDBAI)
	{
		EntersDisplayEndAction = LBMGENDDBAI;
	}

	public void IFIMHCALEOC()
	{
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= FurnitureShowObjManager.NNLHDFNIOBC;
		Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD -= FurnitureShowObjManager.MPKFMMPFGBK;
	}

	public void KHPGGEOAGDI(IBCGBDKBJGM NKLOIHCAJOG)
	{
		GMOEDEAPDJM = NKLOIHCAJOG;
	}

	public void BKAIBGKHOGG()
	{
		EntersDisplayStarAction = null;
		EntersDisplayEndAction = null;
		EntersFreeStarAction = null;
		EntersFreeEndAction = null;
	}

	public void DIIIJDEBIKD(Action LBMGENDDBAI)
	{
		EntersFreeEndAction = LBMGENDDBAI;
	}

	public void KGBKGEOIADB(Action LBMGENDDBAI)
	{
		EntersDisplayStarAction = LBMGENDDBAI;
	}
}
