using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class GDOMFGIFCAI : PFBMJGNNMAN
{
	public const string BAKBLHCKEPH = "CameraEffectConfig";

	public NKMEGFHDCHN FACDEKEBKPA = new NKMEGFHDCHN();

	private readonly KKDCJCLIKOK FINODHCOPDN = new KKDCJCLIKOK();

	private readonly List<LIEFDMJFIAB> AONMLPHKOAA = new List<LIEFDMJFIAB>();

	private readonly CBOMPLFIGBF GCMLGGPGEGA = new CBOMPLFIGBF();

	private readonly IHNADKMMPPJ PFNFEDABIKE = new IHNADKMMPPJ();

	private Dictionary<uint, string> PKNLEDMGIGH = new Dictionary<uint, string>();

	private LIEFDMJFIAB HHLBELOHDLC;

	public Transform NNJCNLKGHFA;

	private List<DFKBMKJGBHE> NPKOEGBGPKH = new List<DFKBMKJGBHE>();

	[CompilerGenerated]
	private Camera CFPMCFOAHHG__BackingField;

	private readonly int HNBLFBKGPIB;

	public Camera IGKANLBFFGJ
	{
		[CompilerGenerated]
		get
		{
			return CFPMCFOAHHG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CFPMCFOAHHG__BackingField = value;
		}
	}

	private void JHLMNLJKJOF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (HHLBELOHDLC != null)
		{
			PFNFEDABIKE?.BEBHDFJHILB();
		}
	}

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	private void JJDIDIFDOKE(uint AAJLHNBAJEF, uint MDGKPNMCALN = 0u, uint LJJKLCEBEGO = 0u, uint NPGBDCNCPGL = 0u, uint MPNHHMKJMEE = 0u)
	{
		if (HHLBELOHDLC != null)
		{
			DNJBEJGCEKM lCHDHKPOFMB = new DNJBEJGCEKM(AAJLHNBAJEF, MDGKPNMCALN, LJJKLCEBEGO, NPGBDCNCPGL, MPNHHMKJMEE);
			HHLBELOHDLC.DMNAGNHAPLB<EOHGEIDHLGP>(lCHDHKPOFMB);
		}
	}

	public DzCameraMoveControlAsset MGOMMHINKAG(uint AAJLHNBAJEF)
	{
		uint key = 0u;
		DzCameraMoveControlAsset result = null;
		if (PKNLEDMGIGH.TryGetValue(AAJLHNBAJEF, out var value))
		{
			result = CKABOMNFOLJ.EOOJPPCBNLE<DzCameraMoveControlAsset>(value);
		}
		else
		{
			PKNLEDMGIGH.TryGetValue(key, out var value2);
			if (value2 != null)
			{
				result = CKABOMNFOLJ.EOOJPPCBNLE<DzCameraMoveControlAsset>(value2);
				LoggerHelper.Error("没有找到对应的ID 相机运镜资源 用默认的1");
			}
		}
		return result;
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		float aANEOANGHGB = ((HNBLFBKGPIB == Time.frameCount) ? 0f : Time.unscaledDeltaTime);
		foreach (LIEFDMJFIAB item in AONMLPHKOAA)
		{
			item?.Update(Time.deltaTime, aANEOANGHGB);
		}
		PFNFEDABIKE.Update();
	}

	public void FCEGFNAPGHC(AMKFHCNBOGD PAPJDGEPNMB)
	{
		GCMLGGPGEGA.FCEGFNAPGHC(PAPJDGEPNMB);
	}

	public void EGLEBKIEJDO()
	{
		HHLBELOHDLC.DGOJLAOEOJJ.MKDMNANKCAJ();
	}

	public void JDHGFNJAKHA(IKDBLFHJGFF CGEGMEBHEDO)
	{
		NPKOEGBGPKH.POGMEHPDBOA((HJMBKBNJAML element, IKDBLFHJGFF vh) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (ushort)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Unknown opcode: 0xE6*/;
		}, CGEGMEBHEDO);
	}

	private void LPGHBBNLIFA()
	{
		Camera camera = (IGKANLBFFGJ = NKKIJGDCLGA.NKAPEHMHMDB);
		Transform transform = DarkGameRoot.Ins.CameraRoot.transform;
		FACDEKEBKPA.FOKKKJPIAMN(transform);
		FINODHCOPDN.COPPGJFDFPJ(transform, camera);
		if (!camera.TryGetComponent<StreamingController>(out var component))
		{
			component = camera.gameObject.AddComponent<StreamingController>();
		}
		MKCPFBIBDNA dPCPNOJGPBI = new MKCPFBIBDNA();
		DFKBMKJGBHE[] array = new DFKBMKJGBHE[8]
		{
			new EGCIFMNLOLN(),
			new BKLABHAFBJA(),
			new ILCCDLECHLN(),
			new GDEDDGIKKPD(),
			new FGPBJNACJDG(),
			new HONCHOHGCFG(),
			new NGKMGNOODEI(),
			new EOHGEIDHLGP()
		};
		NPKOEGBGPKH = new List<DFKBMKJGBHE>(array);
		GCMLGGPGEGA.MKPPDJJKKME(array);
		GCMLGGPGEGA.PKJCLDKECGG(FINODHCOPDN.BKHJIAKBIBJ);
		LIEFDMJFIAB lIEFDMJFIAB = new LIEFDMJFIAB(NBCHDAPBJLA.Standard, FINODHCOPDN, dPCPNOJGPBI, array);
		AONMLPHKOAA.Add(lIEFDMJFIAB);
		HHLBELOHDLC = lIEFDMJFIAB;
		PFNFEDABIKE.NPDMGKJOMDO();
		BKLNOBHICGJ();
		EOJCLNENBKH();
		DNHIMGDIJNL();
		lIEFDMJFIAB.DMNAGNHAPLB<BKLABHAFBJA>();
	}

	private void KHLJJEIMEFB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (HHLBELOHDLC != null)
		{
			HHLBELOHDLC.DMNAGNHAPLB<NGKMGNOODEI>();
		}
	}

	public override void GHPCAEGMIMN()
	{
		LPGHBBNLIFA();
	}

	public override void FLEEKHBILKG()
	{
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1110017u, DJGPMOPDPNH);
		Singleton<MessageSystemEx>.Instance.AddListener(1110022u, DJGPMOPDPNH);
		Singleton<MessageSystemEx>.Instance.AddListener(1110026u, JHLMNLJKJOF);
		Singleton<MessageSystemEx>.Instance.AddListener(301057u, KHLJJEIMEFB);
		Singleton<MessageSystemEx>.Instance.AddListener(1110028u, JJDIDIFDOKE);
		DOOPHCFGBNN();
	}

	private void NLJDPANDMAJ()
	{
		CinemachineCore.GetBlendOverride = null;
	}

	private void DJGPMOPDPNH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (HHLBELOHDLC != null)
		{
			HHLBELOHDLC.DMNAGNHAPLB<HONCHOHGCFG>(DKMPBDOFJNA);
		}
	}

	public void OMCKJIEOODG(bool OMLFDMBPECE)
	{
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzGameSettle) || (!OMLFDMBPECE && DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzCar))
		{
			return;
		}
		FINODHCOPDN.OIDPMOEIMBI();
		foreach (LIEFDMJFIAB item in AONMLPHKOAA)
		{
			item.DMNAGNHAPLB<EGCIFMNLOLN>();
		}
		PFNFEDABIKE.FNOGPLNEJPO();
		DOOPHCFGBNN();
	}

	private void EOJCLNENBKH()
	{
		string lJOKKHADJFE = "Assets/Config/darkzone_config/CameraControlAsset/CameraControlAsset.bytes";
		TextAsset textAsset = (TextAsset)Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE);
		if (textAsset != null)
		{
			PKNLEDMGIGH = (Dictionary<uint, string>)APCJKEDPNPP(textAsset.bytes);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		}
		else
		{
			PKNLEDMGIGH = new Dictionary<uint, string>();
			LoggerHelper.Error("未读取到对应的CameraControlAsset资源");
		}
	}

	private void DOOPHCFGBNN()
	{
		CinemachineCore.GetBlendOverride = IFBHACFEGPC;
	}

	private void JJDIDIFDOKE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (HHLBELOHDLC != null)
		{
			HHLBELOHDLC.DMNAGNHAPLB<EOHGEIDHLGP>(DKMPBDOFJNA);
		}
	}

	public void EMOMMGJJGHF(AMKFHCNBOGD PAPJDGEPNMB)
	{
		GCMLGGPGEGA.EMOMMGJJGHF(PAPJDGEPNMB);
	}

	private CinemachineBlendDefinition IFBHACFEGPC(ICinemachineCamera OAFBBPFFGKN, ICinemachineCamera LAAFMPBNNEC, CinemachineBlendDefinition FDNCNDOFLEF, MonoBehaviour AGFOOEIJDHF)
	{
		if (GCMLGGPGEGA.CCCHBCIBJEE(OAFBBPFFGKN, LAAFMPBNNEC, out var KLPHOMGDKOJ))
		{
			KLPHOMGDKOJ.FEPIFGODLBC(ref FDNCNDOFLEF);
		}
		return FDNCNDOFLEF;
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110017u, DJGPMOPDPNH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110022u, DJGPMOPDPNH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110026u, JHLMNLJKJOF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301057u, KHLJJEIMEFB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110028u, JJDIDIFDOKE);
		NLJDPANDMAJ();
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		foreach (LIEFDMJFIAB item in AONMLPHKOAA)
		{
			item.DMNAGNHAPLB<EGCIFMNLOLN>(null, MAMDJECMAAF: false);
		}
		PFNFEDABIKE.KBJEEOMGKAI();
		NLJDPANDMAJ();
	}

	public override void NICOKPIEMHN()
	{
		foreach (LIEFDMJFIAB item in AONMLPHKOAA)
		{
			item.KDJGOAOGOLM();
		}
		AONMLPHKOAA.Clear();
		if (NNJCNLKGHFA != null)
		{
			UnityEngine.Object.Destroy(NNJCNLKGHFA.gameObject);
		}
		FACDEKEBKPA.PHMHPHKHHJD();
		FINODHCOPDN.GCOIBHGFMOC();
		PFNFEDABIKE?.FKBEHNIDJED();
		MODICEEOPPK();
	}

	public Vector3 CKNFLGHLLOF()
	{
		if (HHLBELOHDLC != null && HHLBELOHDLC.DGOJLAOEOJJ != null)
		{
			Transform transform = HHLBELOHDLC.DGOJLAOEOJJ.PAHPBBBPIBC;
			if (transform != null)
			{
				return transform.position;
			}
			ICGIBJMKKJL.JDBICMFCDPD("没有找到focus的trans");
		}
		return Vector3.zero;
	}

	private unsafe object APCJKEDPNPP(byte[] OCHPJOOGPJG)
	{
		//Discarded unreachable code: IL_0007, IL_0018
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		int try0000_dispatch = -1;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0000_dispatch)
				{
				case 24:
					/*Error: Could not find block for branch target IL_0018*/;
				default:
					if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
					if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_000f: Stack underflow*// /*Error near IL_000f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0019: Stack underflow*/ >= 5)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001a: Stack underflow*/* /*Error near IL_001a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_001e: Unknown opcode: 0xEE*/;
				}
			}
			catch (Exception ex)
			{
				if (Unsafe.As<Exception, UIntPtr>(ref ex) < Unsafe.As<@null, UIntPtr>(ref null))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0029: Stack underflow*/ == /*Error near IL_0029: Stack underflow*/)
				{
					if (/*Error near IL_002b: Stack underflow*/ >= /*Error near IL_002b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 8;
					/*Error: End of method reached without returning.*/;
				}
				try0000_dispatch = 24;
			}
		}
	}

	private void DNHIMGDIJNL()
	{
		NNJCNLKGHFA = new GameObject("cameraDefault").transform;
		NNJCNLKGHFA.position = BADMHDJFNBB.NJDAHKKCOKB.IPHNMIEDLEA.COAJIAIFHLN.NNIKPDKALCI;
	}
}
