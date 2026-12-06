using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening;
using Google.Protobuf.Collections;
using LogEngine;
using PlanarReflections3;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BarrackCharacterCameraCtrl : OutGameCameraCtrl
{
	public GameObject Barrack3DCanvas;

	public GameObject BarrackWeaponLight;

	public GameObject light_MB;

	[SerializeField]
	private Camera characterCamera;

	[SerializeField]
	private GameObject reflectionPlane;

	private BarrackCharacterTouchController CELBPONDHCK;

	[CompilerGenerated]
	private WeaponTouchController LFJPJJBKICG__BackingField;

	private GameObject NGMAECLKEJC;

	private BarracksCameraController CFPMIBNFBLE;

	[CompilerGenerated]
	private Light BONDNEJICGH__BackingField;

	[CompilerGenerated]
	private Vector3 GDAGKCAPIJO__BackingField;

	[CompilerGenerated]
	private static Vector3 JHNGAIFAJMJ__BackingField;

	private RotationConstraint IEAEDFJCEJP;

	private Tweener OHIIIKDMPIH;

	public CinemachineVirtualCameraBase AOAIIFHKNMD
	{
		get
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 113)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		}
	}

	public Transform KPKCBICFNPO => MDGBPJMDOID.transform;

	public Camera HCLHKANHJGB => characterCamera;

	public BarracksCameraController AFGJEFNALHK
	{
		get
		{
			if (CFPMIBNFBLE == null)
			{
				CFPMIBNFBLE = PMENNEMGLKH();
			}
			return CFPMIBNFBLE;
		}
	}

	private CinemachineVirtualCameraBase PBCFCDPCACI
	{
		get
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 113)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		}
	}

	private CinemachineVirtualCameraBase PABAJENGMBE => BDDFHKIHCLP(BBBNMHJHDJO.Weapon);

	private CinemachineVirtualCameraBase MDGBPJMDOID => BDDFHKIHCLP(BBBNMHJHDJO.Base);

	private CinemachineVirtualCameraBase FBMMOBHEDOF => BDDFHKIHCLP(BBBNMHJHDJO.Shot);

	private CinemachineVirtualCameraBase MIDMIKNHKCP => BDDFHKIHCLP(BBBNMHJHDJO.CharacterNear);

	public BarrackCharacterTouchController PAMFMLPHAKK => CELBPONDHCK;

	public WeaponTouchController GLIHJBJPEEJ
	{
		[CompilerGenerated]
		get
		{
			return LFJPJJBKICG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LFJPJJBKICG__BackingField = value;
		}
	}

	public Light POICMICFKOE
	{
		[CompilerGenerated]
		get
		{
			return BONDNEJICGH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BONDNEJICGH__BackingField = value;
		}
	}

	public Vector3 CPGJLIEKLAF
	{
		[CompilerGenerated]
		get
		{
			return GDAGKCAPIJO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GDAGKCAPIJO__BackingField = value;
		}
	}

	public static Vector3 FGCKBAEJHIM
	{
		[CompilerGenerated]
		get
		{
			return JHNGAIFAJMJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JHNGAIFAJMJ__BackingField = value;
		}
	}

	public void FMOPOMHKFEK(Transform IEELGIJIDAL)
	{
		if (null == MIDMIKNHKCP)
		{
			LoggerHelper.Error("SetCharacterNearVcamLookAt characterNearVirtualCamera is null");
		}
		else
		{
			MIDMIKNHKCP.LookAt = IEELGIJIDAL;
		}
	}

	public void ENMNOLDJGGF(Action EKKHGACDHMG)
	{
		CELBPONDHCK.ENMNOLDJGGF(EKKHGACDHMG);
	}

	private BarracksCameraController PMENNEMGLKH()
	{
		NGMAECLKEJC = Singleton<JIHMNDGPNMF>.Instance.OGHIPBNEMIK();
		if (NGMAECLKEJC == null)
		{
			return null;
		}
		return NGMAECLKEJC.GetComponentInChildren<BarracksCameraController>();
	}

	public void FPNPPHIPMGF(bool NMBFAHLNFFF)
	{
		gameObject.SetActive(NMBFAHLNFFF);
	}

	public void JGLDCKNIBKH(bool KGLHBNLBMMA)
	{
		if ((bool)reflectionPlane)
		{
			reflectionPlane.SetActive(KGLHBNLBMMA);
		}
	}

	protected override void Start()
	{
		base.Start();
		light_MB.SetActive(value: true);
	}

	public void ADGFMMGKCJJ(Transform IEELGIJIDAL)
	{
		if (null == MDGBPJMDOID)
		{
			LoggerHelper.Error("SetBaseVcamFollow baseVirtualCamera is null");
		}
		else
		{
			MDGBPJMDOID.Follow = IEELGIJIDAL;
		}
	}

	public void LCHLCMBHFBA(bool NMBFAHLNFFF)
	{
		if ((bool)reflectionPlane)
		{
			PlanarReflectionsRenderer component = reflectionPlane.GetComponent<PlanarReflectionsRenderer>();
			if (component != null)
			{
				component.enabled = NMBFAHLNFFF;
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (NGMAECLKEJC != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NGMAECLKEJC);
		}
	}

	public void FEONDOLDJHH(float HKBKMKOIBMD = 1f)
	{
		CELBPONDHCK.FEONDOLDJHH(HKBKMKOIBMD);
	}

	public void EPBNCIMOIOO(Transform IEELGIJIDAL)
	{
		if (null == FBMMOBHEDOF)
		{
			LoggerHelper.Error("SetShotVcamLookAt shotVirtualCamera is null");
		}
		else
		{
			FBMMOBHEDOF.LookAt = IEELGIJIDAL;
		}
	}

	public void GGDELMMMJLN()
	{
		if (null != CELBPONDHCK)
		{
			CELBPONDHCK.GGDELMMMJLN();
		}
	}

	public void CGCJAJOBDBP()
	{
		if (CELBPONDHCK != null)
		{
			CELBPONDHCK.CGCJAJOBDBP();
		}
	}

	public float MOEADILOOKO()
	{
		return CELBPONDHCK.OJBBDANCIKJ();
	}

	public void EBFODONGMPD(Transform IEELGIJIDAL)
	{
		if (null == MDGBPJMDOID)
		{
			LoggerHelper.Error("SetBaseVcamLookAt baseVirtualCamera is null");
		}
		else
		{
			MDGBPJMDOID.LookAt = IEELGIJIDAL;
		}
	}

	public void FBPEIJJDBHN(Action EKKHGACDHMG)
	{
		CELBPONDHCK.FBPEIJJDBHN(EKKHGACDHMG);
	}

	public new void MMHCBBMPCON(Transform IEELGIJIDAL)
	{
		if (null == NKDLELLDLGG)
		{
			LoggerHelper.Error("SetCurVcamLookAt CurVirtualCamera is null");
		}
		else
		{
			NKDLELLDLGG.LookAt = IEELGIJIDAL;
		}
	}

	public void MAGGFIJLKBI(GameObject PJIBLJBPEAO)
	{
		CELBPONDHCK.DPFICIBAILK(PJIBLJBPEAO);
	}

	protected override void GBFKHNLCNMF(CameraBindingInfo CBJNHMPKKCN)
	{
		_ = CBJNHMPKKCN.CameraStand;
		base.GBFKHNLCNMF(CBJNHMPKKCN);
	}

	public void IEHOBBOACNG()
	{
		CELBPONDHCK.OKENIGKMFAC(null);
		CELBPONDHCK.IFIMHCALEOC();
	}

	public void HGNNLDDKKAO()
	{
		if (null == CELBPONDHCK)
		{
			LoggerHelper.Error("LerpInteractiveToLookAt barrackCharacterTouchController is null");
		}
		else
		{
			CELBPONDHCK.GMGEBFFOPMP();
		}
	}

	public override void IEAMDJBAIPA(string CNAGCKKPNEN, bool HPMKKJHLDFO = true)
	{
		switch (CNAGCKKPNEN)
		{
		case "Base":
			DLCDEOABOKF(0.5f, 1.2f, 1.8f, 20f, 45f, 15f, 5f);
			CELBPONDHCK.needAnglesInterpolation = false;
			CELBPONDHCK.enabled = true;
			GLIHJBJPEEJ.enabled = false;
			break;
		case "Shot":
			DLCDEOABOKF(0.5f, 1.2f, 1.8f, 30f, 45f, 15f, 5f);
			CELBPONDHCK.needAnglesInterpolation = false;
			CELBPONDHCK.DGCOFDNPJML(CELBPONDHCK.NearestDistance);
			CELBPONDHCK.enabled = false;
			GLIHJBJPEEJ.enabled = false;
			break;
		case "Weapon":
			DLCDEOABOKF(1f, 2f, 3f, 20f, 30f, 15f, 5f);
			CELBPONDHCK.needAnglesInterpolation = false;
			CELBPONDHCK.DGCOFDNPJML(CELBPONDHCK.NearestDistance);
			CELBPONDHCK.enabled = false;
			GLIHJBJPEEJ.LJCEGMNMCOC();
			break;
		case "WeaponToucher":
			DLCDEOABOKF(1f, 2f, 3f, 20f, 30f, 15f, 5f);
			CELBPONDHCK.needAnglesInterpolation = false;
			CELBPONDHCK.DGCOFDNPJML(CELBPONDHCK.NearestDistance);
			CELBPONDHCK.enabled = false;
			GLIHJBJPEEJ.enabled = true;
			GLIHJBJPEEJ.LJCEGMNMCOC();
			break;
		case "LookAt":
			DLCDEOABOKF(0.5f, 1.2f, 1.8f, 20f, 45f, 15f, 5f);
			CELBPONDHCK.needAnglesInterpolation = true;
			CELBPONDHCK.enabled = true;
			GLIHJBJPEEJ.enabled = false;
			break;
		}
	}

	public void JHPBCEBBOJJ()
	{
		if (CELBPONDHCK != null)
		{
			CELBPONDHCK.JHPBCEBBOJJ();
		}
	}

	public void OMALPNELCPH(Action<float> MEEPBPJJGMN)
	{
		CELBPONDHCK.OMALPNELCPH(MEEPBPJJGMN);
	}

	public void NKJGKHAJDBN(bool IMBDBDFDNLH, BBBNMHJHDJO CNAGCKKPNEN)
	{
		if (NGIIIJKBPKB == null)
		{
			PLDJEJPNAMB pLDJEJPNAMB = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<PLDJEJPNAMB>();
			if (pLDJEJPNAMB != null)
			{
				NGIIIJKBPKB = pLDJEJPNAMB.EHMDIDANIGG;
			}
		}
		if (!(NGIIIJKBPKB != null))
		{
			return;
		}
		VolumeProfile profile = NGIIIJKBPKB.profile;
		if (!profile.TryGet<DepthOfField>(out var component))
		{
			component = profile.Add<DepthOfField>();
		}
		if (HGFJMIICDKA == null)
		{
			HGFJMIICDKA = UnityEngine.Object.Instantiate(component);
		}
		if (IMBDBDFDNLH)
		{
			if (CNAGCKKPNEN == BBBNMHJHDJO.LookAt)
			{
				RepeatedField<double> repeatedField = LKPKEOCIFAI.HJEOEEHIBHG.FHMPKJKCNNG;
				component.mode.Override(DepthOfFieldMode.Bokeh);
				component.focusDistance.Override((float)repeatedField[0]);
				component.aperture.Override((float)repeatedField[2]);
				CELBPONDHCK.maxFocalLength = (float)repeatedField[1];
				CELBPONDHCK.OOOPCHCNONO(CELBPONDHCK.OMFEHFCOJCD);
			}
		}
		else
		{
			HGFJMIICDKA.Override(component, 1f);
		}
		component.active = IMBDBDFDNLH;
	}

	public Vector2 ADJKIOMPAON()
	{
		return CELBPONDHCK.FDHLPFFKFLA();
	}

	public void LBDGCEOOMOI(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) ?? Singleton<JPNCPBHPNLA>.Instance.JDDCMJIBDFD(GLMHFKJLMDP);
		if (eOICOPLMKAL != null)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(eOICOPLMKAL.BOHJCMEPBHO);
			if (dataById != null)
			{
				OJANFKFFDEL(dataById.DHHOFLAJEIH);
			}
		}
	}

	public void DGCELFCAHAH()
	{
		if (CELBPONDHCK != null)
		{
			CELBPONDHCK.DGCELFCAHAH();
		}
	}

	public void GCJHLDDGKDE(Transform IEELGIJIDAL)
	{
		if (null == FBMMOBHEDOF)
		{
			LoggerHelper.Error("SetShotVcamFollow shotVirtualCamera is null");
		}
		else
		{
			FBMMOBHEDOF.Follow = IEELGIJIDAL;
		}
	}

	public void ANIGOFMDJNJ(bool IMBDBDFDNLH)
	{
		if (CELBPONDHCK != null)
		{
			CELBPONDHCK.EBFOMOPHEPI = IMBDBDFDNLH;
		}
	}

	public void JIICNJANDBA(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BKMIBLCAJDA = null, bool AIKFJPOFFHH = true)
	{
		NOKEEPBGACP nOKEEPBGACP = new NOKEEPBGACP();
		nOKEEPBGACP.HKDDEMNHEKJ(BKMIBLCAJDA);
		CELBPONDHCK.OKENIGKMFAC(nOKEEPBGACP, AIKFJPOFFHH);
		CELBPONDHCK.LJCEGMNMCOC();
	}

	public DepthOfField PNFALOFNNMG()
	{
		if (NGIIIJKBPKB == null)
		{
			NGIIIJKBPKB = UnityEngine.Object.FindObjectOfType<Volume>();
		}
		if (NGIIIJKBPKB != null && NGIIIJKBPKB.profile.TryGet<DepthOfField>(out var component))
		{
			return component;
		}
		return null;
	}

	public void JMALAHJDJCK(bool DOPNDNCHIAB)
	{
		Barrack3DCanvas?.SetActive(DOPNDNCHIAB);
		Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<PLDJEJPNAMB>()?.BLEDBPMJELC(!DOPNDNCHIAB);
		if (null != BarrackWeaponLight)
		{
			BarrackWeaponLight.SetActive(DOPNDNCHIAB);
		}
	}

	public void LBFNKLGHBHD()
	{
		if (null == CELBPONDHCK)
		{
			LoggerHelper.Error("LerpLookAtToInteractive barrackCharacterTouchController is null");
		}
		else
		{
			CELBPONDHCK.MLJBIGAFJPA();
		}
	}

	public void PKMCADKMLAF(BBBNMHJHDJO CNAGCKKPNEN, bool HPMKKJHLDFO = true, uint GLMHFKJLMDP = 0u, bool DGDBIPPOGCN = true)
	{
		if (GLMHFKJLMDP != 0)
		{
			LBDGCEOOMOI(GLMHFKJLMDP);
		}
		else if (BarrackHelper.GMOEDEAPDJM.JKABFCMMLNO == PLDJEJPNAMB.KEFDPJLHFCE.Support)
		{
			if (Singleton<KPAPOJAFCEN>.Instance.IHAIMBMHJOG != 0)
			{
				JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(Singleton<KPAPOJAFCEN>.Instance.IHAIMBMHJOG);
				Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.OJANFKFFDEL(dataById.GFKBEMLDKHJ);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.OJANFKFFDEL(201001u);
			}
		}
		else if (BarrackHelper.GMOEDEAPDJM.JKABFCMMLNO == PLDJEJPNAMB.KEFDPJLHFCE.Barrack && Singleton<KPAPOJAFCEN>.Instance.HAFOJLFGHPJ != null)
		{
			LBDGCEOOMOI(Singleton<KPAPOJAFCEN>.Instance.HAFOJLFGHPJ.GHOANJEJADK);
		}
		if (CNAGCKKPNEN != BBBNMHJHDJO.LookAt)
		{
			CELBPONDHCK.EBFOMOPHEPI = false;
		}
		base.PKMCADKMLAF(CNAGCKKPNEN.ToString(), HPMKKJHLDFO, DGDBIPPOGCN);
	}

	public override void NLKKMMILAPI(string KECBLMOMCBD)
	{
		GLIHJBJPEEJ.IFIMHCALEOC();
	}

	public void FIKFNJKJCHM(bool IMBDBDFDNLH)
	{
		if (IEAEDFJCEJP != null)
		{
			IEAEDFJCEJP.constraintActive = IMBDBDFDNLH;
		}
	}

	public bool DPAONIEANNM()
	{
		if (CELBPONDHCK != null)
		{
			if (!(MBFJIJAIOIO != "LookAt"))
			{
				return CELBPONDHCK.EBFOMOPHEPI;
			}
			return true;
		}
		return true;
	}

	public float PIDKMPDBNEH()
	{
		return CELBPONDHCK.ACNALMOOGHF();
	}

	public void HNKPEIIIPOO(Transform IEELGIJIDAL)
	{
		if (null == MIDMIKNHKCP)
		{
			LoggerHelper.Error("SetCharacterNearVcamFollow characterNearVirtualCamera is null");
		}
		else
		{
			MIDMIKNHKCP.Follow = IEELGIJIDAL;
		}
	}

	public void KAAJONAEHLO(Action MKHDLMMIPJG)
	{
		CELBPONDHCK.KAAJONAEHLO(MKHDLMMIPJG);
	}

	public CinemachineVirtualCameraBase BDDFHKIHCLP(BBBNMHJHDJO CNAGCKKPNEN)
	{
		return BDDFHKIHCLP(CNAGCKKPNEN.ToString());
	}

	public void DLCDEOABOKF(float PKAAMOLPEJG, float OHFFBNPLEMI, float NIPAEDPGBGO, float OMDAMFNLCPN, float OLGIBKIKDFG, float DBJGFFINDBL, float PFDCDNAHNFK)
	{
		CELBPONDHCK.Sensity = PKAAMOLPEJG;
		CELBPONDHCK.NearestDistance = OHFFBNPLEMI;
		CELBPONDHCK.FarthestDistance = NIPAEDPGBGO;
		CELBPONDHCK.NearestFOV = OMDAMFNLCPN;
		CELBPONDHCK.FarthestFOV = OLGIBKIKDFG;
		CELBPONDHCK.NearestEulerAngleX = DBJGFFINDBL;
		CELBPONDHCK.FarthestEulerAngleX = PFDCDNAHNFK;
	}

	protected override void Awake()
	{
		CELBPONDHCK = BarrackCharacterTouchController.GMBACJEEACH(characterCamera.gameObject);
		CELBPONDHCK.KENCAHHFCJN = this;
		GLIHJBJPEEJ = WeaponTouchController.GMBACJEEACH(characterCamera.gameObject);
		if (!characterCamera)
		{
			return;
		}
		if (!characterCamera.TryGetComponent<StreamingController>(out var component))
		{
			component = characterCamera.gameObject.AddComponent<StreamingController>();
		}
		base.Awake();
		MBFJIJAIOIO = BBBNMHJHDJO.Base.ToString();
		MDLLNMGGAEP.Add(BBBNMHJHDJO.Base.ToString(), new List<PDIKNMDFPGN>());
		MDLLNMGGAEP.get_Item(BBBNMHJHDJO.Base.ToString()).Add(new PDIKNMDFPGN
		{
			CNAGCKKPNEN = BBBNMHJHDJO.Weapon.ToString(),
			CFOJAGIBLJB = 1020089
		});
		MDLLNMGGAEP.Add(BBBNMHJHDJO.Weapon.ToString(), new List<PDIKNMDFPGN>());
		MDLLNMGGAEP.get_Item(BBBNMHJHDJO.Weapon.ToString()).Add(new PDIKNMDFPGN
		{
			CNAGCKKPNEN = BBBNMHJHDJO.Base.ToString(),
			CFOJAGIBLJB = 1020089
		});
		if (brain != null)
		{
			brain.gameObject.AddComponent<CheckForCameraBlending>();
		}
		UICommonContainer[] componentsInChildren = Barrack3DCanvas.GetComponentsInChildren<UICommonContainer>(includeInactive: true);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			UICommonContainer[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].HFMJBAMEBMN();
			}
		}
	}

	public void OJANFKFFDEL(uint EFGNEKBGPIA)
	{
		LHADPNKPPBN dataById = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(EFGNEKBGPIA);
		if (dataById == null)
		{
			return;
		}
		string[] array = dataById.FMDKDFOCNMK.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		string[] array2 = dataById.NPLKLFPABHC.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		Vector3 vector = Vector3.zero;
		if (array.Length == 3)
		{
			vector = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			if (ENFLEJPIOCM.ContainsKey("Base"))
			{
				ENFLEJPIOCM.set_Item("Base", vector);
			}
		}
		if (array2.Length == 3)
		{
			Vector3 euler = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
			euler.y = Quaternion.LookRotation((Vector3.zero - vector).normalized).eulerAngles.y;
			if (CJIGCEHHNKC.ContainsKey("Base"))
			{
				CJIGCEHHNKC.set_Item("Base", Quaternion.Euler(euler));
			}
			if (POICMICFKOE != null && IEAEDFJCEJP == null)
			{
				IEAEDFJCEJP = POICMICFKOE.gameObject.GGIKAPJFCNL<RotationConstraint>();
				for (int i = 0; i < IEAEDFJCEJP.sourceCount; i++)
				{
					IEAEDFJCEJP.RemoveSource(0);
				}
				IEAEDFJCEJP.rotationOffset = new Vector3(0f, FGCKBAEJHIM.y - euler.y, 0f);
				IEAEDFJCEJP.rotationAxis = Axis.Y;
				IEAEDFJCEJP.AddSource(new ConstraintSource
				{
					sourceTransform = characterCamera.transform,
					weight = 1f
				});
				IEAEDFJCEJP.constraintActive = true;
				CPGJLIEKLAF = new Vector3(0f, FGCKBAEJHIM.y - euler.y, 0f);
			}
		}
		if (CELBPONDHCK != null)
		{
			CELBPONDHCK.DGOIPFDIOOP();
		}
	}

	protected void OnEnable()
	{
		if (brain != null)
		{
			CheckForCameraBlending.BFPLNGANGGJ += GDEHMBODLKI;
		}
	}

	protected override void AFHACOJNLLE(string CNAGCKKPNEN)
	{
		if (NCHKCAAKBGE == null)
		{
			NCHKCAAKBGE = UnityEngine.Object.FindObjectOfType<ShaderLightSetting>();
		}
		if (NCHKCAAKBGE != null)
		{
			switch (CNAGCKKPNEN)
			{
			case "Base":
				NCHKCAAKBGE.charReflectionCubeRotate = 0f;
				break;
			case "Weapon":
				NCHKCAAKBGE.charReflectionCubeRotate = 110f;
				break;
			case "WeaponToucher":
				NCHKCAAKBGE.charReflectionCubeRotate = 310f;
				break;
			}
		}
	}

	public new void MJAMBMGAOEK(Transform IEELGIJIDAL)
	{
		if (null == NKDLELLDLGG)
		{
			LoggerHelper.Error("SetCurVcamFollow CurVirtualCamera is null");
		}
		else
		{
			NKDLELLDLGG.Follow = IEELGIJIDAL;
		}
	}

	public void OMMNFFANBKE()
	{
		if (CELBPONDHCK != null)
		{
			CELBPONDHCK.OMMNFFANBKE();
		}
	}

	public void DJCIINOODCC(bool IMBDBDFDNLH)
	{
		float x = 20.82f;
		if (IMBDBDFDNLH)
		{
			if (POICMICFKOE != null)
			{
				Vector3 eulerAngles = POICMICFKOE.transform.eulerAngles;
				eulerAngles.x = x;
				POICMICFKOE.transform.eulerAngles = eulerAngles;
			}
		}
		else if (POICMICFKOE != null)
		{
			Vector3 eulerAngles2 = POICMICFKOE.transform.eulerAngles;
			eulerAngles2.x = FGCKBAEJHIM.x;
			POICMICFKOE.transform.eulerAngles = eulerAngles2;
		}
	}

	public float GHAHGMNGGDH()
	{
		return CELBPONDHCK.GHAHGMNGGDH();
	}

	public void BEOBMAFHMNH()
	{
		if (CELBPONDHCK != null)
		{
			CELBPONDHCK.BEOBMAFHMNH();
		}
	}

	protected void OnDisable()
	{
		if (brain != null)
		{
			CheckForCameraBlending.BFPLNGANGGJ -= GDEHMBODLKI;
		}
		if (IEAEDFJCEJP != null)
		{
			IEAEDFJCEJP.constraintActive = false;
		}
		IEAEDFJCEJP = null;
	}

	private void GDEHMBODLKI()
	{
		if (brain != null)
		{
			ICinemachineCamera activeVirtualCamera = brain.ActiveVirtualCamera;
			BarrackMixingCamera barrackMixingCamera = BDDFHKIHCLP("LookAt") as BarrackMixingCamera;
			if (activeVirtualCamera != null && barrackMixingCamera != null && activeVirtualCamera.Name == barrackMixingCamera.name)
			{
				CELBPONDHCK.EBFOMOPHEPI = true;
			}
		}
	}
}
