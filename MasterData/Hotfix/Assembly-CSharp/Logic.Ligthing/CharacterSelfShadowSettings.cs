using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Logic.Ligthing;

public class CharacterSelfShadowSettings : MonoBehaviour
{
	private const string HIOCAKHDPJD = "CharShadowCamera";

	private const string IINCCAOFBDD = "CameraPoint";

	private const string EMHFOIPLEDD = "GFLightSetting";

	[CompilerGenerated]
	private GameObject EOAPKFMHEBL__BackingField;

	private Transform PFPKCBIOPPM;

	private CharacterShadowCaster LCCFPIPAODB;

	private int CHCKBHCIBNM;

	private List<Transform> KCHDELOLLAK = new List<Transform>();

	private ShaderLightSetting FHIMEJALNMN;

	private GameObject AHILNPKMOJI;

	public GameObject KMOADEHGHGO
	{
		[CompilerGenerated]
		get
		{
			return EOAPKFMHEBL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EOAPKFMHEBL__BackingField = value;
		}
	}

	public void INDGFLELAAP(GameObject OCNNLKLPEKE)
	{
		if ((bool)OCNNLKLPEKE)
		{
			ShaderLightSetting component = OCNNLKLPEKE.GetComponent<ShaderLightSetting>();
			if (component != null)
			{
				FHIMEJALNMN = component;
				PFPKCBIOPPM = FHIMEJALNMN.shadowCaster.transform;
				LCCFPIPAODB = PFPKCBIOPPM.GetComponent<CharacterShadowCaster>();
				PFPKCBIOPPM.GetComponent<Camera>().cullingMask = LayerMask.GetMask(LayerMask.LayerToName(CHCKBHCIBNM));
				PFPKCBIOPPM.GetComponent<UniversalAdditionalCameraData>().SetRenderer(1);
				FHIMEJALNMN.HNKNEOONLLJ(FHIMEJALNMN.charLight);
			}
		}
	}

	private void MNEJEJOLNHF()
	{
		if (KMOADEHGHGO == null || AHILNPKMOJI == KMOADEHGHGO)
		{
			return;
		}
		Transform component = KMOADEHGHGO.GetComponent<Transform>();
		KCHDELOLLAK.Clear();
		component.GetComponentsInChildren(includeInactive: true, KCHDELOLLAK);
		foreach (Transform item in KCHDELOLLAK)
		{
			item.gameObject.layer = CHCKBHCIBNM;
		}
		KCHDELOLLAK.Clear();
		Transform lookAt = KMOADEHGHGO.transform.Find("CameraPoint");
		if (LCCFPIPAODB != null)
		{
			LCCFPIPAODB.lookAt = lookAt;
		}
		if (PFPKCBIOPPM != null)
		{
			PFPKCBIOPPM.GetComponent<Camera>().orthographicSize = KMOADEHGHGO.transform.localScale.x * 0.75f;
		}
		AHILNPKMOJI = KMOADEHGHGO;
	}

	private void Start()
	{
	}

	public void ENNGJDGAAHL(GameObject IKDGCJIKAHK)
	{
		KMOADEHGHGO = IKDGCJIKAHK;
		AHILNPKMOJI = null;
	}

	private void Update()
	{
		MNEJEJOLNHF();
	}

	private void Awake()
	{
		CHCKBHCIBNM = KBEBLHEANKM.HFBHJCMDEBI;
	}
}
