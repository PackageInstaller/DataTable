using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class UIWeaponModelParametersController : MonoBehaviour
{
	public enum FDCLJMGBONH
	{
		NONE,
		HG,
		SMG,
		RF,
		AR,
		MG,
		SG,
		BLD
	}

	public static readonly string parametersSavePath = "Assets/_UI/WeaponModelParameters/";

	public float enterReplaceViewDuration = 0.5f;

	public float exitReplaceViewDuration = 0.4f;

	[Range(0f, 1f)]
	public float vignetteIntensity = 0.35f;

	[Range(0f, 1f)]
	public float chromaticberrationIntensity = 0.08f;

	public float depthOfFieldFocalLength = 64f;

	public float depthOfFieldAperture = 4f;

	public float tweenMoveDuration = 0.4f;

	public float tweenRotateDuration = 0.4f;

	public Ease easeMode = Ease.OutQuad;

	[Header("设置区域")]
	public bool overrideAll;

	public FDCLJMGBONH weaponType;

	[Range(1f, 2f)]
	public uint modelsType = 1u;

	public UIWeaponModelParameters parameters;

	public UIWeaponModelParametersData data = new UIWeaponModelParametersData();

	public void KKAFJKKFJMP()
	{
		if (!(parameters == null))
		{
			data = parameters.data;
		}
	}

	public void OnDestroy()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(parameters);
	}

	public void OnValidate()
	{
		if (Application.isPlaying && Singleton<KELJMBAIJAC>.Instance != null)
		{
			Singleton<KELJMBAIJAC>.Instance.LNKJFECAMKJ(ICMIEHAKDDN: false);
		}
	}

	public void GHHKBKJCDAM()
	{
		if (!(parameters == null))
		{
			parameters.data = data;
		}
	}

	public void JECODJCIFEN(FDCLJMGBONH LKJJDDCIOML, uint NADMFKLKAMD)
	{
		weaponType = LKJJDDCIOML;
		string lJOKKHADJFE = parametersSavePath + LKJJDDCIOML.ToString() + "_" + NADMFKLKAMD + ".asset";
		parameters = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<UIWeaponModelParameters>(lJOKKHADJFE);
	}
}
