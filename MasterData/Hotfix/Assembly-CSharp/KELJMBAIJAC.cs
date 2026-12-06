using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class KELJMBAIJAC : Singleton<KELJMBAIJAC>
{
	public enum DLCGLEACMJL
	{
		Overview,
		ReplaceView,
		PreAccessoryView,
		AccessoryView,
		None
	}

	private static string JOOEEOGNLLM = "WeaponTransformRoot";

	private Transform KOHIPLCBLGA;

	private static string CNNKFOADBEK = "lgp_axis";

	private Transform LAHFBDGECOM;

	private Transform OHAPNBMODIN;

	private static string OLLDIFDEGOI = "Effect_sum/Other/BarrackFX_weapon_switch001";

	private GameObject BEKLMNGKCGG;

	private static string HABOOLPDPAK = "Effect_sum/Other/BarrackFX_weaponskin_switch001";

	private GameObject KOENOMDOLKA;

	private Volume NGIIIJKBPKB;

	private Vignette GGHNJGDBBDL;

	private ChromaticAberration DADHDLFPDHF;

	private DepthOfField HDFGGKAIKMA;

	private float INOEGIJMHGM;

	private float KDPODBCNHBN;

	private float MPHNJAAKMFK;

	private float KKIPOLJMEBF;

	private float EAFPJNGEJJP;

	private DLCGLEACMJL BAEKIEMFLAD = DLCGLEACMJL.None;

	private Tweener MKLOAIKDPPN;

	private UIWeaponModelParametersController NOOGFFPKHEL;

	[CompilerGenerated]
	private ulong KBNJEMFKFEG__BackingField;

	[CompilerGenerated]
	private CCLIEPEBJPB MMGHLIFMBFM__BackingField;

	public List<uint> DKDOMIBBDEE;

	public readonly int OJJJOPJGOKG = LayerMask.NameToLayer("Friend");

	public readonly int AJLNBJIPEKB = LayerMask.GetMask("Friend");

	private HIABMGLFBIG DMABPAPKDIN = new HIABMGLFBIG();

	public bool LPLADLCHPNO;

	public AccessoriesOutlineController BMBBGGCDFMI;

	private WeaponAssembler PALODHKKFPN;

	private DitherSetting CLCKNOFMHBK;

	private int MPCAAMAMJHH;

	private int DIPOHLGEJEK = -1;

	private Vector3 DGPEBMKOCBE = Vector3.zero;

	private uint NNEOALFFFNL;

	private bool EJDFHGIMMNM;

	private GameObject JPGPKEFKODL;

	private float PDHMKOBAEOL
	{
		get
		{
			return KDPODBCNHBN;
		}
		set
		{
			KDPODBCNHBN = value;
			GGHNJGDBBDL.intensity.Override(value);
		}
	}

	private float OOEONMFHHML
	{
		get
		{
			return MPHNJAAKMFK;
		}
		set
		{
			MPHNJAAKMFK = value;
			DADHDLFPDHF.intensity.Override(value);
		}
	}

	private float CJLCGLDIEHL
	{
		get
		{
			return KKIPOLJMEBF;
		}
		set
		{
			KKIPOLJMEBF = value;
			HDFGGKAIKMA.focusDistance.Override(value);
		}
	}

	private float BFPCDDDLLCN
	{
		get
		{
			return EAFPJNGEJJP;
		}
		set
		{
			EAFPJNGEJJP = value;
			HDFGGKAIKMA.focalLength.Override(value);
		}
	}

	public DLCGLEACMJL ICHLNAEHNPF => BAEKIEMFLAD;

	private WeaponTouchController GLIHJBJPEEJ => BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.GLIHJBJPEEJ;

	public ulong LMIKFHCFBIK
	{
		[CompilerGenerated]
		get
		{
			return KBNJEMFKFEG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBNJEMFKFEG__BackingField = value;
		}
	}

	public CCLIEPEBJPB OPCNOAGCHAK
	{
		[CompilerGenerated]
		get
		{
			return MMGHLIFMBFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MMGHLIFMBFM__BackingField = value;
		}
	}

	public GameObject CKJBIFNNFPL => DMABPAPKDIN.EFEBPCOPONK;

	private void LIBIMDKIBAJ(Vector3 ANDDEMIPBPJ, Ease IBCPGDGGKBE, float MKLGCENPBKL)
	{
		MKLOAIKDPPN.Kill();
		MKLOAIKDPPN = KOHIPLCBLGA.DOLocalMove(ANDDEMIPBPJ, MKLGCENPBKL).SetEase(IBCPGDGGKBE).Play();
	}

	public void MKHFMGPDJBH(GameObject BPNAMLNEDMJ, HGMCBKNLAEM EGPCDADEGAM)
	{
		if (null == BPNAMLNEDMJ)
		{
			BPNAMLNEDMJ = CKJBIFNNFPL;
		}
		WeaponAssembler component = BPNAMLNEDMJ.GetComponent<WeaponAssembler>();
		if (component == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("武器" + BPNAMLNEDMJ.name + "上没有挂载WeaponAssembler脚本，无法完成武器配件装配！", BPNAMLNEDMJ);
		}
		else
		{
			component.EMLMAJEFOJL(EGPCDADEGAM);
		}
		OCPKOJOMJJE.IBHLNCGFODE(BPNAMLNEDMJ, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		MAHCHBMPLNL();
	}

	[CompilerGenerated]
	private float GHLLOBPKHLP()
	{
		return CJLCGLDIEHL;
	}

	public void BNKCMBMGNDL()
	{
		if (BAEKIEMFLAD == DLCGLEACMJL.AccessoryView)
		{
			PEONCPNEKGN();
		}
		BAEKIEMFLAD = DLCGLEACMJL.None;
	}

	public void ENOHOOMPAOA(Action EKKHGACDHMG)
	{
		GLIHJBJPEEJ.weaponToucherEventEndCallback = EKKHGACDHMG;
	}

	private void JKBHNHMJLOG(Vector3 ANDDEMIPBPJ)
	{
		LAHFBDGECOM.DOLocalMove(ANDDEMIPBPJ, NOOGFFPKHEL.tweenMoveDuration).SetEase(NOOGFFPKHEL.easeMode).Play();
	}

	private void FCLCCAONHEB(Quaternion GOKLEPHMCJB)
	{
		MKLOAIKDPPN = LAHFBDGECOM.DOLocalRotateQuaternion(GOKLEPHMCJB, NOOGFFPKHEL.tweenRotateDuration).SetEase(NOOGFFPKHEL.easeMode).Play();
	}

	[CompilerGenerated]
	private void FEPLBMHMOBD(float MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private float NJDAHMOAMOH()
	{
		return PDHMKOBAEOL;
	}

	private void EPMCDDNDMJF(List<Renderer> JNKJGLEEBOC, bool NMAHIICDMAJ = false)
	{
		BMBBGGCDFMI.EPMCDDNDMJF(JNKJGLEEBOC, NMAHIICDMAJ);
	}

	[CompilerGenerated]
	private void AJBHHACKJNI(float MDLJCPCEJCM)
	{
		PDHMKOBAEOL = MDLJCPCEJCM;
	}

	[CompilerGenerated]
	private void OAOHOLAKIFC(float MDLJCPCEJCM)
	{
		CJLCGLDIEHL = MDLJCPCEJCM;
	}

	public void NOKFANNPJHM(bool JFDDJINLAGK = false)
	{
		GameObject gameObject = (JFDDJINLAGK ? KOENOMDOLKA : BEKLMNGKCGG);
		if (!(null == gameObject))
		{
			gameObject.SetActive(value: false);
			gameObject.SetActive(value: true);
		}
	}

	[CompilerGenerated]
	private float HNADEPDLKBH()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		ushort num = checked((ushort)/*Error near IL_0003: Stack underflow*/);
		if (!float.IsFinite(num))
		{
			throw new ArithmeticException();
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)num)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void EMONIEPJHDF(Vector3 GOEJGEIJILA, int MFKPKHGPOCK = -1, bool ICMIEHAKDDN = true)
	{
		if (!LAHFBDGECOM)
		{
			return;
		}
		DIPOHLGEJEK = MFKPKHGPOCK;
		DGPEBMKOCBE = GOEJGEIJILA;
		if (MFKPKHGPOCK == -1 || MFKPKHGPOCK >= NOOGFFPKHEL.data.accessoryViewTrans.Length)
		{
			return;
		}
		UIWeaponModelParametersData.AccessoryViewTrans accessoryViewTrans = NOOGFFPKHEL.data.accessoryViewTrans[MFKPKHGPOCK];
		bool flag = BAEKIEMFLAD != DLCGLEACMJL.AccessoryView;
		if (flag)
		{
			DADHDLFPDHF.active = true;
			DOTween.To(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}, (float MDLJCPCEJCM) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0004: Read out of bounds.*/;
			}, NOOGFFPKHEL.chromaticberrationIntensity, NOOGFFPKHEL.tweenMoveDuration).SetEase(NOOGFFPKHEL.easeMode).Play();
			HDFGGKAIKMA.active = true;
			HDFGGKAIKMA.mode.Override(DepthOfFieldMode.Bokeh);
			CJLCGLDIEHL = accessoryViewTrans.focusDistance;
			DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				ushort num = checked((ushort)/*Error near IL_0003: Stack underflow*/);
				if (!float.IsFinite(num))
				{
					throw new ArithmeticException();
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)num)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}, (float MDLJCPCEJCM) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0004: Read out of bounds.*/;
			}, NOOGFFPKHEL.depthOfFieldFocalLength, NOOGFFPKHEL.tweenMoveDuration).SetEase(NOOGFFPKHEL.easeMode).Play();
			BAEKIEMFLAD = DLCGLEACMJL.AccessoryView;
		}
		Quaternion quaternion = Quaternion.Euler(accessoryViewTrans.euler);
		Vector3 vector = quaternion * GOEJGEIJILA;
		Vector3 aNDDEMIPBPJ = new Vector3(0f, 0f, accessoryViewTrans.focusDistance) - vector + accessoryViewTrans.position - LAHFBDGECOM.localPosition;
		if (ICMIEHAKDDN)
		{
			LIBIMDKIBAJ(aNDDEMIPBPJ);
			FCLCCAONHEB(quaternion);
			DOTween.To(() => PDHMKOBAEOL, (float MDLJCPCEJCM) =>
			{
				PDHMKOBAEOL = MDLJCPCEJCM;
			}, INOEGIJMHGM, 0.5f * NOOGFFPKHEL.tweenMoveDuration).SetEase(NOOGFFPKHEL.easeMode).Play();
			DOTween.To(() => PDHMKOBAEOL, (float MDLJCPCEJCM) =>
			{
				PDHMKOBAEOL = MDLJCPCEJCM;
			}, NOOGFFPKHEL.vignetteIntensity, 0.5f * NOOGFFPKHEL.tweenMoveDuration).SetEase(NOOGFFPKHEL.easeMode).SetDelay(0.5f * NOOGFFPKHEL.tweenMoveDuration);
			if (!flag)
			{
				DOTween.To(() => CJLCGLDIEHL, (float MDLJCPCEJCM) =>
				{
					CJLCGLDIEHL = MDLJCPCEJCM;
				}, accessoryViewTrans.focusDistance, NOOGFFPKHEL.tweenMoveDuration).SetEase(NOOGFFPKHEL.easeMode).Play();
			}
		}
		else
		{
			HOKCDHPJNMI(aNDDEMIPBPJ);
			LDDBBKJFOHK(quaternion);
			GGHNJGDBBDL.intensity.Override(NOOGFFPKHEL.vignetteIntensity);
			DADHDLFPDHF.intensity.Override(NOOGFFPKHEL.chromaticberrationIntensity);
			CJLCGLDIEHL = accessoryViewTrans.focusDistance;
			HDFGGKAIKMA.aperture.Override(NOOGFFPKHEL.depthOfFieldAperture);
		}
	}

	public void GCOIBHGFMOC()
	{
		NLIDFNEFLLB(DOPNDNCHIAB: false);
		LDKOOJIPNPH();
		DMABPAPKDIN.HEOJINBAGIF.CLKGDNFMIEO();
		LMIKFHCFBIK = 0uL;
		OPCNOAGCHAK = null;
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BEKLMNGKCGG);
		BEKLMNGKCGG = null;
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KOENOMDOLKA);
		KOENOMDOLKA = null;
	}

	private void EGBJFJGCLAB(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		LAHFBDGECOM = CKJBIFNNFPL.transform;
		LAHFBDGECOM.SetParent(KOHIPLCBLGA);
		LAHFBDGECOM.localPosition = Vector3.zero;
		GLIHJBJPEEJ.CKMKPIIDJEI(KOHIPLCBLGA);
		string text = JOOEEOGNLLM + "/" + LAHFBDGECOM.name + "/" + CNNKFOADBEK;
		Transform transform = LAHFBDGECOM.Find(CNNKFOADBEK);
		if (null == transform)
		{
			Debug.LogError("整备室武器上并没有路径为" + text + "的骨骼，使用(0, 0, 0)作为初始位移");
		}
		else
		{
			OHAPNBMODIN = transform;
		}
		if (!NOOGFFPKHEL.overrideAll)
		{
			NOOGFFPKHEL.JECODJCIFEN((UIWeaponModelParametersController.FDCLJMGBONH)GCJKPDLBMCJ.NLCEOGLCJCH, GCJKPDLBMCJ.HGMCBKNLAEM.LIAKJDDNDCD());
		}
		NOOGFFPKHEL.KKAFJKKFJMP();
		GGHNJGDBBDL = EBGIAAALHJD<Vignette>();
		DADHDLFPDHF = EBGIAAALHJD<ChromaticAberration>();
		DADHDLFPDHF.active = false;
		HDFGGKAIKMA = EBGIAAALHJD<DepthOfField>();
		HDFGGKAIKMA.mode.Override(DepthOfFieldMode.Off);
		HDFGGKAIKMA.focalLength.Override(1f);
		HDFGGKAIKMA.aperture.Override(NOOGFFPKHEL.depthOfFieldAperture);
		INOEGIJMHGM = GGHNJGDBBDL.intensity.value;
	}

	public void JIBAFFMGCKA()
	{
		ADBEDPFPPGB(DLCGLEACMJL.Overview, ICMIEHAKDDN: true);
		DIPOHLGEJEK = -1;
		EJDFHGIMMNM = false;
	}

	[CompilerGenerated]
	private void LPADKIJLMJE(float MDLJCPCEJCM)
	{
		PDHMKOBAEOL = MDLJCPCEJCM;
	}

	[CompilerGenerated]
	private float OBBIJBKOAGK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public void LIHEPEOLCDH(Action EKKHGACDHMG)
	{
		GLIHJBJPEEJ.weaponToucherEventBeginCallback = EKKHGACDHMG;
	}

	[CompilerGenerated]
	private void DINDMNBLMNK(float MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Read out of bounds.*/;
	}

	public void ADBEDPFPPGB(DLCGLEACMJL BHPNAHLMIHE, bool ICMIEHAKDDN)
	{
		if (!(null == LAHFBDGECOM))
		{
			switch (BHPNAHLMIHE)
			{
			case DLCGLEACMJL.Overview:
				AMKGGDDKGHF(BAEKIEMFLAD, ICMIEHAKDDN);
				break;
			case DLCGLEACMJL.ReplaceView:
				LBFNCNMDDNH(ICMIEHAKDDN);
				break;
			}
			BAEKIEMFLAD = BHPNAHLMIHE;
		}
	}

	private void HCPOFLNBFOL()
	{
		FADBCIJPLIH(OPCNOAGCHAK == null || OPCNOAGCHAK.JGAACMMONNN);
	}

	public void DLJCFKCDACF()
	{
		GLIHJBJPEEJ.weaponToucherEventBeginCallback = null;
	}

	public void EDICADCEEJJ(uint GOFPPDJKDKJ = 0u, int MFKPKHGPOCK = -1, bool ICMIEHAKDDN = true)
	{
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(GOFPPDJKDKJ);
		if (MFKPKHGPOCK != -1)
		{
			uint num = dataById.CMNJFIHAGBM[MFKPKHGPOCK];
			uint num2 = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(num).PBBPAJAPJJL;
			Vector3 gOEJGEIJILA;
			if (num2 == 0 || num2 >= 6)
			{
				gOEJGEIJILA = Vector3.zero;
			}
			else
			{
				Vector3 position = PALODHKKFPN.IOBOPMDHAPL(num2).position;
				gOEJGEIJILA = LAHFBDGECOM.InverseTransformPoint(position);
			}
			EMONIEPJHDF(gOEJGEIJILA, MFKPKHGPOCK, ICMIEHAKDDN);
		}
	}

	public void DCLGKLNOIBF(float NLEPJEHDPIN = 1f, float MKLGCENPBKL = 0.3f)
	{
		ShortcutExtensions.DOLocalMove(endValue: new Vector3(0f, 0f, NOOGFFPKHEL.data.modelViewRange * NLEPJEHDPIN), target: KOHIPLCBLGA, duration: MKLGCENPBKL).SetEase(Ease.Linear).Play();
	}

	public void KBPEOFBDIHK(CCLIEPEBJPB GCJKPDLBMCJ, bool EALCPMALNGP = false, bool DNAJHFILKBI = false, bool MGJCCLKOJLI = true, bool JFDDJINLAGK = false)
	{
		if (DKDOMIBBDEE == null || DKDOMIBBDEE.Count == 0)
		{
			DKDOMIBBDEE = new List<uint>(GCJKPDLBMCJ.DKDOMIBBDEE);
		}
		JPGPKEFKODL = null;
		WeaponAssembler weaponAssembler = null;
		if (null != CKJBIFNNFPL)
		{
			weaponAssembler = CKJBIFNNFPL.GetComponent<WeaponAssembler>();
		}
		bool flag = null == CKJBIFNNFPL;
		bool flag2 = (LMIKFHCFBIK == GCJKPDLBMCJ.IHCHOJFOAAJ) & EALCPMALNGP;
		bool flag3 = LMIKFHCFBIK != GCJKPDLBMCJ.IHCHOJFOAAJ;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = OPCNOAGCHAK != null && OPCNOAGCHAK.CMJCEJMNODO != GCJKPDLBMCJ.CMJCEJMNODO;
		if (null != weaponAssembler && weaponAssembler.HGMCBKNLAEM != null)
		{
			flag4 = GCJKPDLBMCJ.HGMCBKNLAEM.BJBBGOFLBJE != weaponAssembler.HGMCBKNLAEM.BJBBGOFLBJE;
			flag5 = !GCJKPDLBMCJ.HGMCBKNLAEM.HGKMKCNNNAO.SequenceEqual(weaponAssembler.HGMCBKNLAEM.HGKMKCNNNAO);
			flag6 = !GCJKPDLBMCJ.HGMCBKNLAEM.OLEDCHBCNBE.Equals(weaponAssembler.HGMCBKNLAEM.OLEDCHBCNBE);
		}
		if (flag | flag2 | flag3 | flag4 | flag5 | flag6 | flag7)
		{
			KLJLDMKNCOA(GCJKPDLBMCJ, EHHCAIPCEMO: true, MGJCCLKOJLI, JFDDJINLAGK);
		}
		else
		{
			uint num = 0u;
			uint num2 = 0u;
			for (int i = 0; i < GCJKPDLBMCJ.DKDOMIBBDEE.Count; i++)
			{
				if (GCJKPDLBMCJ.DKDOMIBBDEE.get_Item(i) != DKDOMIBBDEE.get_Item(i))
				{
					num = GCJKPDLBMCJ.DKDOMIBBDEE.get_Item(i);
					if (num == 0)
					{
						num2 = DKDOMIBBDEE.get_Item(i);
					}
					break;
				}
			}
			BKJPKCHIDKA bKJPKCHIDKA = null;
			if (num != 0)
			{
				bKJPKCHIDKA = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(num);
			}
			else if (num2 != 0)
			{
				bKJPKCHIDKA = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(num2);
			}
			if (bKJPKCHIDKA == null)
			{
				return;
			}
			KOJGIONEDJJ dataById = LKPKEOCIFAI.KNBKFEHBNCA.GetDataById(bKJPKCHIDKA.OCKCHDNPAEP);
			if (dataById == null)
			{
				return;
			}
			JNMCHPJEOPN dataById2 = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(dataById.PAPJDGEPNMB);
			if (dataById2.MPOLPMCFDMD == 2)
			{
				return;
			}
			if (WeaponAssembler.ABMKHAKMGHF(dataById2.PBBPAJAPJJL))
			{
				int dIPOHLGEJEK = DIPOHLGEJEK;
				KLJLDMKNCOA(GCJKPDLBMCJ, EHHCAIPCEMO: false, MGJCCLKOJLI, JFDDJINLAGK);
				if (!DNAJHFILKBI)
				{
					HCPOFLNBFOL();
				}
				JPGPKEFKODL = CKJBIFNNFPL;
				DIPOHLGEJEK = dIPOHLGEJEK;
				return;
			}
			HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(GCJKPDLBMCJ.CMJCEJMNODO, GCJKPDLBMCJ.DKDOMIBBDEE, null, HOLJOACHMPG: false, GCJKPDLBMCJ.OBBAMKMGCNE);
			MKHFMGPDJBH(CKJBIFNNFPL, eGPCDADEGAM);
			DKDOMIBBDEE = new List<uint>(GCJKPDLBMCJ.DKDOMIBBDEE);
		}
		if (!DNAJHFILKBI)
		{
			HCPOFLNBFOL();
		}
	}

	public void CBMCAILKABF()
	{
		GLIHJBJPEEJ.enabled = true;
		GLIHJBJPEEJ.LJCEGMNMCOC();
		GLIHJBJPEEJ.IBGPPGMAJCK(new OCJDOCKBMAA());
	}

	public void FEDEDFMBJCN()
	{
		if (OPCNOAGCHAK != null)
		{
			OPCNOAGCHAK = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(OPCNOAGCHAK.IHCHOJFOAAJ);
		}
	}

	public void JFLLFOBKDNC()
	{
		GLIHJBJPEEJ.enabled = false;
		GLIHJBJPEEJ.IFIMHCALEOC();
		GLIHJBJPEEJ.IBGPPGMAJCK(null);
	}

	[CompilerGenerated]
	private float LMGPPHPJFAL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void IEOHAMCGIJL(Vector3 ANDDEMIPBPJ)
	{
		LAHFBDGECOM.localPosition = ANDDEMIPBPJ;
	}

	private void AMKGGDDKGHF(DLCGLEACMJL LIDMMAFKNJD, bool ICMIEHAKDDN)
	{
		Vector3 aNDDEMIPBPJ = new Vector3(0f, 0f, NOOGFFPKHEL.data.modelViewRange);
		Quaternion quaternion = Quaternion.Euler(NOOGFFPKHEL.data.modelEuler);
		Vector3 aNDDEMIPBPJ2 = ((!(OHAPNBMODIN == null)) ? (-(quaternion * OHAPNBMODIN.localPosition) + NOOGFFPKHEL.data.modelPosition) : NOOGFFPKHEL.data.modelPosition);
		if (LIDMMAFKNJD == DLCGLEACMJL.AccessoryView)
		{
			PEONCPNEKGN();
		}
		if (ICMIEHAKDDN)
		{
			if (LIDMMAFKNJD == DLCGLEACMJL.ReplaceView)
			{
				LIBIMDKIBAJ(aNDDEMIPBPJ, Ease.InOutCubic, NOOGFFPKHEL.exitReplaceViewDuration);
			}
			else
			{
				LIBIMDKIBAJ(aNDDEMIPBPJ);
			}
			FCLCCAONHEB(quaternion);
			IEOHAMCGIJL(aNDDEMIPBPJ2);
		}
		else
		{
			HOKCDHPJNMI(aNDDEMIPBPJ);
			LDDBBKJFOHK(quaternion);
			IEOHAMCGIJL(aNDDEMIPBPJ2);
		}
	}

	private void JCJCMKJCFGE()
	{
		if (null == KOHIPLCBLGA)
		{
			GameObject gameObject = GameObject.Find(JOOEEOGNLLM);
			if (null == gameObject)
			{
				gameObject = new GameObject(JOOEEOGNLLM);
			}
			KOHIPLCBLGA = gameObject.transform;
		}
		if (null == BEKLMNGKCGG)
		{
			BEKLMNGKCGG = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(OLLDIFDEGOI);
			BEKLMNGKCGG.transform.SetParent(KOHIPLCBLGA);
			BEKLMNGKCGG.transform.localPosition = new Vector3(0f, 0f, 0.5f);
			BEKLMNGKCGG.SetActive(value: false);
		}
		if (null == KOENOMDOLKA)
		{
			KOENOMDOLKA = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(HABOOLPDPAK);
			KOENOMDOLKA.transform.SetParent(KOHIPLCBLGA);
			KOENOMDOLKA.transform.localPosition = new Vector3(0f, 0f, -1f);
			KOENOMDOLKA.SetActive(value: false);
		}
	}

	public void LNKJFECAMKJ(bool ICMIEHAKDDN = true)
	{
		if ((bool)LAHFBDGECOM)
		{
			switch (BAEKIEMFLAD)
			{
			case DLCGLEACMJL.Overview:
			case DLCGLEACMJL.ReplaceView:
			case DLCGLEACMJL.PreAccessoryView:
				ADBEDPFPPGB(BAEKIEMFLAD, ICMIEHAKDDN);
				break;
			case DLCGLEACMJL.AccessoryView:
				EMONIEPJHDF(DGPEBMKOCBE, DIPOHLGEJEK, ICMIEHAKDDN);
				break;
			}
		}
	}

	public void ELCIPODFKEJ(DitherSetting AEJHHAONNCO, bool HAGLNLAFGNA)
	{
		if (HAGLNLAFGNA)
		{
			AEJHHAONNCO.shouldHolographic = true;
			float num = Mathf.Pow(2f, 1.1411f);
			Color color = new Color(86f / 255f, 169f / 255f, 191f / 255f);
			Color holographicColor = new Color(color.r * num, color.g * num, color.b * num);
			AEJHHAONNCO.holographicColor = holographicColor;
			AEJHHAONNCO.holographicIntensity = 0.25f;
			AEJHHAONNCO.holographicWidth = 350f;
		}
		else
		{
			AEJHHAONNCO.shouldHolographic = false;
			AEJHHAONNCO.holographicIntensity = 0f;
			AEJHHAONNCO.holographicWidth = 200f;
		}
		AEJHHAONNCO.APNGOKOPEDD();
	}

	private void BBBIGMGAPPH(CCLIEPEBJPB GCJKPDLBMCJ, bool MGJCCLKOJLI = true, bool JFDDJINLAGK = false)
	{
		CBMCAILKABF();
		DMABPAPKDIN.HEOJINBAGIF.MODICEEOPPK(LCJPHCHEHGO);
		DMABPAPKDIN.HEOJINBAGIF.BKLNOBHICGJ(LCJPHCHEHGO);
		DMABPAPKDIN.IBCBOAOGLLO(GCJKPDLBMCJ.CMJCEJMNODO, GCJKPDLBMCJ);
		DMABPAPKDIN.AJOCDGNEOAL = false;
		DMABPAPKDIN.ANLGMLCFKPE = true;
		DMABPAPKDIN.IBDCOGICIAG = 0;
		DMABPAPKDIN.FLALDOKDFIN = true;
		DMABPAPKDIN.MJPFBJJGMND();
		KBEBLHEANKM.CKHENGIOEJI(CKJBIFNNFPL.transform, OJJJOPJGOKG);
		BMBBGGCDFMI = CKJBIFNNFPL.AddComponent<AccessoriesOutlineController>();
		PALODHKKFPN = CKJBIFNNFPL.GGIKAPJFCNL<WeaponAssembler>();
		CLCKNOFMHBK = CKJBIFNNFPL.GGIKAPJFCNL<DitherSetting>();
		NOOGFFPKHEL = CKJBIFNNFPL.GGIKAPJFCNL<UIWeaponModelParametersController>();
		JCJCMKJCFGE();
		EGBJFJGCLAB(GCJKPDLBMCJ);
		if (MGJCCLKOJLI)
		{
			NOKFANNPJHM(JFDDJINLAGK);
		}
	}

	public void MFKHGEONMMO()
	{
		BMBBGGCDFMI.MFKHGEONMMO();
	}

	public void MKHFMGPDJBH(GameObject BPNAMLNEDMJ)
	{
		MKHFMGPDJBH(BPNAMLNEDMJ, OPCNOAGCHAK.HGMCBKNLAEM);
	}

	private void EIGHAMFGONK(DLCGLEACMJL LIDMMAFKNJD, bool ICMIEHAKDDN)
	{
		Vector3 aNDDEMIPBPJ = NOOGFFPKHEL.data.accessoryViewPosition + new Vector3(0f, 0f, NOOGFFPKHEL.data.modelViewRange) - LAHFBDGECOM.localPosition;
		Quaternion gOKLEPHMCJB = Quaternion.Euler(NOOGFFPKHEL.data.accessoryViewEuler);
		if (LIDMMAFKNJD == DLCGLEACMJL.AccessoryView)
		{
			PEONCPNEKGN();
		}
		if (ICMIEHAKDDN)
		{
			LIBIMDKIBAJ(aNDDEMIPBPJ);
			FCLCCAONHEB(gOKLEPHMCJB);
		}
		else
		{
			HOKCDHPJNMI(aNDDEMIPBPJ);
			LDDBBKJFOHK(gOKLEPHMCJB);
		}
	}

	public void NHKOIFHOFLB(int MFKPKHGPOCK, CCLIEPEBJPB GCJKPDLBMCJ = null)
	{
		if (GCJKPDLBMCJ == null)
		{
			GCJKPDLBMCJ = OPCNOAGCHAK;
		}
		uint num = 0u;
		if (GCJKPDLBMCJ.HONDMKDLIFG == null || GCJKPDLBMCJ.HONDMKDLIFG.Count <= MFKPKHGPOCK)
		{
			return;
		}
		JNMCHPJEOPN dataById = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(GCJKPDLBMCJ.HONDMKDLIFG[MFKPKHGPOCK]);
		num = dataById.PBBPAJAPJJL;
		if (!WeaponAssembler.ABMKHAKMGHF(num) && dataById.MPOLPMCFDMD != 1)
		{
			return;
		}
		bool flag = WeaponAssembler.ABMKHAKMGHF(num);
		if (num == 0)
		{
			return;
		}
		Transform transform;
		if (null != JPGPKEFKODL)
		{
			transform = JPGPKEFKODL.transform;
		}
		else if (flag)
		{
			JPGPKEFKODL = CKJBIFNNFPL;
			transform = JPGPKEFKODL.transform;
		}
		else
		{
			transform = PALODHKKFPN.IOBOPMDHAPL(num);
		}
		if (null == transform)
		{
			return;
		}
		Renderer[] componentsInChildren = transform.GetComponentsInChildren<Renderer>(includeInactive: false);
		List<Renderer> list = new List<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.gameObject.name.EndsWith("lod" + MPCAAMAMJHH))
			{
				list.Add(renderer);
			}
		}
		EPMCDDNDMJF(list, flag);
	}

	private void LCJPHCHEHGO()
	{
		DMABPAPKDIN.FCHGPGONDMM(JMIBAFKJDJF: true);
	}

	private void LBFNCNMDDNH(bool ICMIEHAKDDN)
	{
		Vector3 aNDDEMIPBPJ = new Vector3(0f, NOOGFFPKHEL.data.modelViewOffsetY, NOOGFFPKHEL.data.modelViewRange);
		Quaternion quaternion = Quaternion.Euler(NOOGFFPKHEL.data.modelEuler);
		Vector3 aNDDEMIPBPJ2 = ((!(OHAPNBMODIN == null)) ? (-(quaternion * OHAPNBMODIN.localPosition) + NOOGFFPKHEL.data.modelPosition) : NOOGFFPKHEL.data.modelPosition);
		if (ICMIEHAKDDN)
		{
			LIBIMDKIBAJ(aNDDEMIPBPJ, Ease.OutCubic, NOOGFFPKHEL.enterReplaceViewDuration);
		}
		else
		{
			HOKCDHPJNMI(aNDDEMIPBPJ);
		}
		LDDBBKJFOHK(quaternion);
		IEOHAMCGIJL(aNDDEMIPBPJ2);
	}

	[CompilerGenerated]
	private void PGOGONMPCBN(float MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Read out of bounds.*/;
	}

	private void LDDBBKJFOHK(Quaternion GOKLEPHMCJB)
	{
		LAHFBDGECOM.localRotation = GOKLEPHMCJB;
	}

	public void CKOEKECGJEC(GameObject BPHHALPPCME)
	{
		if (null == BPHHALPPCME)
		{
			return;
		}
		for (int i = 0; i < BPHHALPPCME.transform.childCount; i++)
		{
			Transform child = BPHHALPPCME.transform.GetChild(i);
			if (child.name.Contains("lod"))
			{
				child.gameObject.SetActive(child.name.EndsWith("lod" + MPCAAMAMJHH));
			}
		}
	}

	public void MAHCHBMPLNL()
	{
		try
		{
			PALODHKKFPN.HGBAHCOFGNH(0);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	public void DHMKLAHFEDD()
	{
		GLIHJBJPEEJ.weaponToucherEventEndCallback?.Invoke();
		GLIHJBJPEEJ.weaponToucherEventEndCallback = null;
	}

	private void KLJLDMKNCOA(CCLIEPEBJPB GCJKPDLBMCJ, bool EHHCAIPCEMO = true, bool MGJCCLKOJLI = true, bool JFDDJINLAGK = false)
	{
		LMIKFHCFBIK = GCJKPDLBMCJ.IHCHOJFOAAJ;
		OPCNOAGCHAK = GCJKPDLBMCJ;
		DKDOMIBBDEE = new List<uint>(OPCNOAGCHAK.DKDOMIBBDEE);
		BBBIGMGAPPH(GCJKPDLBMCJ, MGJCCLKOJLI, JFDDJINLAGK);
		if (EHHCAIPCEMO)
		{
			if (BAEKIEMFLAD == DLCGLEACMJL.ReplaceView)
			{
				ADBEDPFPPGB(DLCGLEACMJL.ReplaceView, ICMIEHAKDDN: false);
			}
			else
			{
				ADBEDPFPPGB(DLCGLEACMJL.Overview, ICMIEHAKDDN: false);
			}
		}
		else
		{
			EMONIEPJHDF(DGPEBMKOCBE, DIPOHLGEJEK, ICMIEHAKDDN: false);
		}
	}

	[CompilerGenerated]
	private void IOEKFOKBIBO(float MDLJCPCEJCM)
	{
		PDHMKOBAEOL = MDLJCPCEJCM;
	}

	private void LIBIMDKIBAJ(Vector3 ANDDEMIPBPJ)
	{
		MKLOAIKDPPN.Kill();
		MKLOAIKDPPN = KOHIPLCBLGA.DOLocalMove(ANDDEMIPBPJ, NOOGFFPKHEL.tweenMoveDuration).SetEase(NOOGFFPKHEL.easeMode).Play();
	}

	public void AFFHLFMDIDP()
	{
		JPGPKEFKODL = null;
		if (null != BMBBGGCDFMI)
		{
			BMBBGGCDFMI.EPMCDDNDMJF(null);
		}
	}

	public void FADBCIJPLIH(bool HAGLNLAFGNA)
	{
		ELCIPODFKEJ(CLCKNOFMHBK, HAGLNLAFGNA);
	}

	public void NBLAFNNFLCN(HGMCBKNLAEM EGPCDADEGAM, bool HOLJOACHMPG)
	{
		if (!(null == CKJBIFNNFPL))
		{
			HGMCBKNLAEM hGMCBKNLAEM = new HGMCBKNLAEM(EGPCDADEGAM);
			hGMCBKNLAEM.OLEDCHBCNBE = HOLJOACHMPG & hGMCBKNLAEM.OLEDCHBCNBE;
			if (!CKJBIFNNFPL.GetComponent<WeaponAssembler>().PENFJFMNHCH(hGMCBKNLAEM))
			{
				CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(new PBFKEBDAPEC(OPCNOAGCHAK.LNFLJEKNLOI));
				cCLIEPEBJPB.OGJKFNOHBJN(hGMCBKNLAEM);
				Singleton<KELJMBAIJAC>.Instance.KBPEOFBDIHK(cCLIEPEBJPB, EALCPMALNGP: false, DNAJHFILKBI: true);
			}
		}
	}

	private void HOKCDHPJNMI(Vector3 ANDDEMIPBPJ)
	{
		KOHIPLCBLGA.localPosition = ANDDEMIPBPJ;
	}

	public void NLIDFNEFLLB(bool DOPNDNCHIAB)
	{
		if (null != CKJBIFNNFPL)
		{
			DMABPAPKDIN.FCHGPGONDMM(DOPNDNCHIAB);
			if (!DOPNDNCHIAB)
			{
				PEONCPNEKGN();
			}
		}
	}

	[CompilerGenerated]
	private void MJGENACMIGP()
	{
		HDFGGKAIKMA.mode.Override(DepthOfFieldMode.Off);
		HDFGGKAIKMA.active = false;
	}

	[CompilerGenerated]
	private float FBKKFMGMBCP()
	{
		return PDHMKOBAEOL;
	}

	[CompilerGenerated]
	private void LCBELNGLEEB()
	{
		DADHDLFPDHF.active = false;
	}

	public T EBGIAAALHJD<T>() where T : VolumeComponent
	{
		if (NGIIIJKBPKB == null)
		{
			NGIIIJKBPKB = UnityEngine.Object.FindObjectOfType<Volume>();
		}
		if (NGIIIJKBPKB != null)
		{
			VolumeProfile profile = NGIIIJKBPKB.profile;
			if (!profile.TryGet<T>(out var component))
			{
				return profile.Add<T>();
			}
			return component;
		}
		return null;
	}

	[CompilerGenerated]
	private float EJLJBNEHAGG()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		ushort num = checked((ushort)/*Error near IL_0003: Stack underflow*/);
		if (!float.IsFinite(num))
		{
			throw new ArithmeticException();
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)num)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void PEONCPNEKGN()
	{
		DOTween.To(() => PDHMKOBAEOL, (float MDLJCPCEJCM) =>
		{
			PDHMKOBAEOL = MDLJCPCEJCM;
		}, INOEGIJMHGM, NOOGFFPKHEL.tweenMoveDuration).SetEase(NOOGFFPKHEL.easeMode).Play();
		DOTween.To(() =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			ushort num = checked((ushort)/*Error near IL_0003: Stack underflow*/);
			if (!float.IsFinite(num))
			{
				throw new ArithmeticException();
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)num)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}, (float MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Read out of bounds.*/;
		}, 1f, NOOGFFPKHEL.tweenMoveDuration).OnComplete(() =>
		{
			HDFGGKAIKMA.mode.Override(DepthOfFieldMode.Off);
			HDFGGKAIKMA.active = false;
		}).SetEase(NOOGFFPKHEL.easeMode)
			.Play();
		DOTween.To(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}, (float MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Read out of bounds.*/;
		}, 0f, NOOGFFPKHEL.tweenMoveDuration).OnComplete(() =>
		{
			DADHDLFPDHF.active = false;
		}).SetEase(NOOGFFPKHEL.easeMode)
			.Play();
	}

	[CompilerGenerated]
	private float JBEMLEOAKKJ()
	{
		return PDHMKOBAEOL;
	}

	public void LDKOOJIPNPH()
	{
		if (!(null == CKJBIFNNFPL))
		{
			JFLLFOBKDNC();
			UITweenManager.MCNJLJJLONN(CKJBIFNNFPL.transform);
			EJDFHGIMMNM = false;
			JPGPKEFKODL = null;
			if (null != PALODHKKFPN)
			{
				PALODHKKFPN.GCOIBHGFMOC();
			}
			BEKLMNGKCGG.KJKHOEOBEPE(JLDANEKNAAH: false);
			KOENOMDOLKA.KJKHOEOBEPE(JLDANEKNAAH: false);
			DMABPAPKDIN.GENJAPLEAPK();
		}
	}

	[CompilerGenerated]
	private void BNAODPJPGIH(float MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Read out of bounds.*/;
	}
}
