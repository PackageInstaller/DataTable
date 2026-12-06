using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Framework.Model;
using LogEngine;
using UI._3DModel.FacilityBarrack;
using Unity.Mathematics;
using UnityEngine;

public class WeaponAssembler : MonoBehaviour
{
	private struct HGDJNAJMNGH
	{
		public Vector3 ANDDEMIPBPJ;

		public quaternion GOKLEPHMCJB;

		public Vector3 LEHHNMHJKJO;

		public void FEFCMDCNIAL(Transform IEELGIJIDAL)
		{
			if (IEELGIJIDAL != null)
			{
				IEELGIJIDAL.localPosition = ANDDEMIPBPJ;
				IEELGIJIDAL.localRotation = GOKLEPHMCJB;
				IEELGIJIDAL.localScale = LEHHNMHJKJO;
			}
		}

		public HGDJNAJMNGH(Transform IMJEPJKHLDA)
		{
			ANDDEMIPBPJ = IMJEPJKHLDA.localPosition;
			LEHHNMHJKJO = IMJEPJKHLDA.localScale;
			GOKLEPHMCJB = IMJEPJKHLDA.localRotation;
		}
	}

	private struct PKNBCCPNDKF
	{
		public Transform FLECDLKDAFF;

		public Transform JBMKCOMDFHC;

		public int NHFFFEONOLO;

		public Vector3 KHIIAHDOGJN;

		public Quaternion CAEKEIIOBAJ;

		public Vector3 MCPKBJGHOOL;
	}

	public enum POIBENOKFPE
	{
		Sight = 1,
		Silencer,
		Light,
		Body,
		Stool,
		Grip
	}

	public struct KKLHIMOMNJE(uint CJJKMPMJOGB, uint HCGEJEPKDIK)
	{
		public uint EKOGLCCPAPK = CJJKMPMJOGB;

		public uint LOPALHINNEF = HCGEJEPKDIK;
	}

	public class ALLNGJKAGDF
	{
		private uint DKHHCHFJLIE;

		private uint GENKLNEEDPB;

		private bool OGPMLNIDAME;

		private WeaponAssembler HNKOLFBBJDN;

		private POIBENOKFPE PNOBDOAOBKP;

		private Queue<GameObject> CJKHBOLIFNF = new Queue<GameObject>();

		private Queue<GameObject> ADIFKAAKFHE = new Queue<GameObject>();

		private string CGPPJGENGDD(uint EICKOKPLAJM, uint CJJKMPMJOGB, uint HCGEJEPKDIK)
		{
			string text = null;
			if (HCGEJEPKDIK != 0)
			{
				text = HGMCBKNLAEM.PCDIBLEBLAF(EICKOKPLAJM, CJJKMPMJOGB, HCGEJEPKDIK);
			}
			if (string.IsNullOrEmpty(text) && CJJKMPMJOGB != 0)
			{
				BKJPKCHIDKA dataById = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(CJJKMPMJOGB);
				if (dataById != null)
				{
					text = DCKPDOMNDNO(EICKOKPLAJM, dataById)?.IPFDFCDNOGE;
				}
			}
			return text;
		}

		private GameObject OCLPJHKIPCC(POIBENOKFPE COEMJGJPAEK, string IHBEJLPJOIK, float MICLJJNHJEA = 1f)
		{
			GameObject gameObject = PMAPJJBEOPC(IHBEJLPJOIK);
			if (null == gameObject)
			{
				return null;
			}
			Transform parent = HNKOLFBBJDN.PJAAFIACCHN(COEMJGJPAEK);
			Transform transform = HNKOLFBBJDN.IDFKJIKLKPC(COEMJGJPAEK);
			if (transform != null)
			{
				transform.gameObject.SetActive(value: false);
			}
			float silencerDis = HNKOLFBBJDN.SilencerDis;
			if (COEMJGJPAEK == POIBENOKFPE.Silencer && silencerDis != 0f)
			{
				GameObject gameObject2 = AFGIMAPGLEJ("SliencerInner");
				gameObject2.transform.SetParent(parent);
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localScale = Vector3.one * MICLJJNHJEA;
				gameObject2.transform.localRotation = Quaternion.identity;
				gameObject.transform.SetParent(gameObject2.transform);
				gameObject.transform.localPosition = silencerDis * Vector3.forward;
				gameObject.transform.localRotation = Quaternion.identity;
				GameObject gameObject3 = PMAPJJBEOPC(IHBEJLPJOIK);
				Renderer[] componentsInChildren = gameObject3.GetComponentsInChildren<Renderer>(includeInactive: false);
				foreach (Renderer renderer in componentsInChildren)
				{
					if (renderer.gameObject.name.EndsWith("lod0"))
					{
						float b = silencerDis * 2f / (renderer.bounds.size.z * MICLJJNHJEA);
						Vector3 localScale = Vector3.one * Mathf.Min(MICLJJNHJEA, b);
						gameObject.transform.localScale = localScale;
						gameObject3.transform.localScale = localScale;
						break;
					}
				}
				gameObject3.transform.SetParent(gameObject2.transform);
				gameObject3.transform.localPosition = silencerDis * Vector3.back;
				gameObject3.transform.localRotation = Quaternion.identity;
				ModelLgpPointModifier component = gameObject.GetComponent<ModelLgpPointModifier>();
				ModelLgpPointModifier component2 = gameObject3.GetComponent<ModelLgpPointModifier>();
				GameObject gameObject4 = AFGIMAPGLEJ("SliencerModify");
				gameObject4.transform.SetParent(parent);
				gameObject4.transform.position = (component.LgpTrans.position + component2.LgpTrans.position) / 2f;
				gameObject4.transform.localScale = Vector3.one * MICLJJNHJEA;
				gameObject4.transform.rotation = component.LgpTrans.rotation;
				ModelLgpPointModifier modelLgpPointModifier = gameObject4.AddComponent<ModelLgpPointModifier>();
				modelLgpPointModifier.LgpType = component.LgpType;
				modelLgpPointModifier.LgpTrans = modelLgpPointModifier.transform;
				return gameObject2;
			}
			gameObject.transform.SetParent(parent);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one * MICLJJNHJEA;
			gameObject.transform.localRotation = Quaternion.identity;
			return gameObject;
		}

		private bool BAANJFKPGFF(uint CJJKMPMJOGB, uint HCGEJEPKDIK)
		{
			if (CJJKMPMJOGB == 0 && HCGEJEPKDIK == 0)
			{
				LoggerHelper.Error($"WeaponAssemblerSlot: 配件ID和皮肤ID都为空，配件类型: {PNOBDOAOBKP}");
				return false;
			}
			if (CJJKMPMJOGB != 0 && LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(CJJKMPMJOGB) == null)
			{
				LoggerHelper.Error($"WeaponAssemblerSlot: 找不到配件ID {CJJKMPMJOGB} 的数据");
				return false;
			}
			if (HCGEJEPKDIK != 0 && LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(HCGEJEPKDIK) == null)
			{
				LoggerHelper.Error($"WeaponAssemblerSlot: 找不到配件皮肤ID {HCGEJEPKDIK} 的数据");
				return false;
			}
			return true;
		}

		private GameObject AFGIMAPGLEJ(string LOFOELMBDBM)
		{
			GameObject gameObject = new GameObject(LOFOELMBDBM);
			ADIFKAAKFHE.Enqueue(gameObject);
			return gameObject;
		}

		private GameObject JJOENHDFHEN(string PPGCGCIKIIF)
		{
			try
			{
				return OCLPJHKIPCC(PNOBDOAOBKP, PPGCGCIKIIF);
			}
			catch (Exception ex)
			{
				LoggerHelper.Error("WeaponAssemblerSlot: 加载配件模型失败 " + PPGCGCIKIIF + ", 错误: " + ex.Message);
				return null;
			}
		}

		public string BOPHENDKMPG()
		{
			if (!OGPMLNIDAME)
			{
				return $"{PNOBDOAOBKP}: 未安装";
			}
			string arg = ((GENKLNEEDPB != 0) ? $" (皮肤: {GENKLNEEDPB})" : "");
			return $"{PNOBDOAOBKP}: ID {DKHHCHFJLIE}{arg}";
		}

		public void IGKIGFHNNIL()
		{
			try
			{
				while (CJKHBOLIFNF.Count > 0)
				{
					GameObject bJNGHCLFJAL = CJKHBOLIFNF.Dequeue();
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL);
				}
				while (ADIFKAAKFHE.Count > 0)
				{
					GameObject gameObject = ADIFKAAKFHE.Dequeue();
					if ((bool)gameObject)
					{
						KBEBLHEANKM.BGEOHDGJPOC(gameObject);
					}
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error("WeaponAssemblerSlot: 清理配件对象时出错: " + ex.Message);
			}
			Transform transform = HNKOLFBBJDN.IDFKJIKLKPC(PNOBDOAOBKP);
			if (transform != null)
			{
				transform.gameObject.SetActive(value: true);
			}
			DKHHCHFJLIE = 0u;
			GENKLNEEDPB = 0u;
			OGPMLNIDAME = false;
			LoggerHelper.Info($"WeaponAssemblerSlot: 已清理配件 {PNOBDOAOBKP}");
		}

		public bool CDNHPANFFFK(KKLHIMOMNJE MMPKPAEKMHG, uint EICKOKPLAJM)
		{
			uint eKOGLCCPAPK = MMPKPAEKMHG.EKOGLCCPAPK;
			uint lOPALHINNEF = MMPKPAEKMHG.LOPALHINNEF;
			if (OGPMLNIDAME && DKHHCHFJLIE == eKOGLCCPAPK && GENKLNEEDPB == lOPALHINNEF)
			{
				LoggerHelper.Info($"WeaponAssemblerSlot: 配件 {PNOBDOAOBKP} 已经安装相同配置 (ID: {DKHHCHFJLIE}, Skin: {GENKLNEEDPB})，跳过重复安装");
				return true;
			}
			if (OGPMLNIDAME)
			{
				LoggerHelper.Info($"WeaponAssemblerSlot: 检测到配件 {PNOBDOAOBKP} 配置变化，清理旧配件 (旧: ID {DKHHCHFJLIE}, Skin {GENKLNEEDPB})");
				IGKIGFHNNIL();
			}
			if (!BAANJFKPGFF(eKOGLCCPAPK, lOPALHINNEF))
			{
				return false;
			}
			string text = CGPPJGENGDD(EICKOKPLAJM, eKOGLCCPAPK, lOPALHINNEF);
			if (string.IsNullOrEmpty(text))
			{
				LoggerHelper.Error($"WeaponAssemblerSlot: 无法获取配件 {eKOGLCCPAPK} 的模型代码");
				return false;
			}
			if (JJOENHDFHEN(text) == null)
			{
				LoggerHelper.Error($"WeaponAssemblerSlot: 无法加载配件 {eKOGLCCPAPK} 的模型");
				return false;
			}
			DKHHCHFJLIE = eKOGLCCPAPK;
			GENKLNEEDPB = lOPALHINNEF;
			OGPMLNIDAME = true;
			LoggerHelper.Info($"WeaponAssemblerSlot: 成功安装配件 {PNOBDOAOBKP} (ID: {eKOGLCCPAPK}, Skin: {lOPALHINNEF})");
			return true;
		}

		public ALLNGJKAGDF(WeaponAssembler FPOFNBPHECM, POIBENOKFPE CGIPCBMGCGC)
		{
			HNKOLFBBJDN = FPOFNBPHECM;
			PNOBDOAOBKP = CGIPCBMGCGC;
			OGPMLNIDAME = false;
		}

		private GameObject PMAPJJBEOPC(string IHBEJLPJOIK)
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.HHIFJBGAEDF(IHBEJLPJOIK);
			if (gameObject != null)
			{
				CJKHBOLIFNF.Enqueue(gameObject);
			}
			return gameObject;
		}
	}

	public Transform LightRoot;

	public Transform SightRoot;

	public Transform SilencerRoot;

	public Transform StoolRoot;

	public Transform GripRoot;

	public Transform EffectRoot;

	public Transform DefaultLight;

	public Transform DefaultSight;

	public Transform DefaultSilencer;

	public Transform DefaultStool;

	public Transform DefaultGrip;

	public float SilencerDis;

	public bool ShowEditorSilencer = true;

	private readonly List<PKNBCCPNDKF> NFKJABNCKNO = new List<PKNBCCPNDKF>();

	private HGDJNAJMNGH PCJHFMGJDDG;

	private HGDJNAJMNGH LHFECPBPNFC;

	private HGDJNAJMNGH LLEBIIKLEBJ;

	private HGDJNAJMNGH NABBPPNLOJI;

	private HGDJNAJMNGH PNCJOMFFCPH;

	private HGDJNAJMNGH JCAADEHCIFF;

	private HGMCBKNLAEM PEHFACLJHNE;

	public string RootName = "Bip001";

	private HashSet<uint> CGIPCBMGCGC = new HashSet<uint>();

	private Dictionary<POIBENOKFPE, ALLNGJKAGDF> KHMFCFFAAKE = new Dictionary<POIBENOKFPE, ALLNGJKAGDF>();

	private ENDBMFFELDC CLNKEKFAJNO;

	private Dictionary<POIBENOKFPE, KKLHIMOMNJE> HNDOEIJFIHF = new Dictionary<POIBENOKFPE, KKLHIMOMNJE>();

	public HGMCBKNLAEM HGMCBKNLAEM => PEHFACLJHNE;

	public ENDBMFFELDC HMBHJLNJCCC
	{
		get
		{
			if (CLNKEKFAJNO == null)
			{
				CLNKEKFAJNO = new ENDBMFFELDC(this);
			}
			return CLNKEKFAJNO;
		}
	}

	private static bool KFCCCLOEBPF(Transform PLBJLNMMDCI)
	{
		if (!PLBJLNMMDCI)
		{
			return false;
		}
		switch (PLBJLNMMDCI.name)
		{
		case "Grip_Node":
		case "Light_Node":
		case "Silencer01_Node":
		case "Sight_Node":
		case "Clip_Node":
		case "Stool_Node":
		case "lgp_muzzle":
		case "Bullet_Node":
		case "muzzle_Bnd":
		case "lgp_axis":
		case "polt01":
		case "trigger":
		case "clip01":
		case "bullet":
			return true;
		default:
			return false;
		}
	}

	public void EMLMAJEFOJL(uint EICKOKPLAJM, IList<uint> EKMJMNDJLJF, IList<uint> HDIIMCLPDEI = null)
	{
		IPIIFCIKBPF();
		Dictionary<POIBENOKFPE, KKLHIMOMNJE> dictionary = KMDMPFEAJOI(EKMJMNDJLJF, HDIIMCLPDEI);
		foreach (KeyValuePair<POIBENOKFPE, ALLNGJKAGDF> item in KHMFCFFAAKE)
		{
			POIBENOKFPE key = item.Key;
			ALLNGJKAGDF value = item.Value;
			if (dictionary.TryGetValue(key, out var value2))
			{
				value.CDNHPANFFFK(value2, EICKOKPLAJM);
			}
			else
			{
				value.IGKIGFHNNIL();
			}
		}
	}

	private void IPIIFCIKBPF()
	{
		if (KHMFCFFAAKE != null && KHMFCFFAAKE.Count > 0)
		{
			return;
		}
		foreach (POIBENOKFPE value in Enum.GetValues(typeof(POIBENOKFPE)))
		{
			if (value != POIBENOKFPE.Body)
			{
				KHMFCFFAAKE.Add(value, new ALLNGJKAGDF(this, value));
			}
		}
	}

	public static EHFANEJCICO DCKPDOMNDNO(uint EICKOKPLAJM, uint BHKDNMIMMFI)
	{
		BKJPKCHIDKA dataById = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(BHKDNMIMMFI);
		if (dataById == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"WeaponMod表找不到id为{BHKDNMIMMFI}的数据！！");
			return null;
		}
		return DCKPDOMNDNO(EICKOKPLAJM, dataById);
	}

	private Transform PJAAFIACCHN(POIBENOKFPE BHKDNMIMMFI)
	{
		switch (BHKDNMIMMFI)
		{
		case POIBENOKFPE.Sight:
			return SightRoot;
		case POIBENOKFPE.Light:
			return LightRoot;
		case POIBENOKFPE.Silencer:
			return SilencerRoot;
		case POIBENOKFPE.Stool:
			return StoolRoot;
		case POIBENOKFPE.Grip:
			return GripRoot;
		default:
			NKPCJIMOOLG.HCACLDKOOCC($"检测到错误的替换模型配件{BHKDNMIMMFI}，无法指定挂载点！！");
			return null;
		}
	}

	private static HGDJNAJMNGH COLDJCAAFOG(Transform IMJEPJKHLDA, Transform IHGGDAAAJIO, ModelLgpBehaviour OGHNAJIKJJH, WeaponAssembler CEDKGFHDMNH, bool PGMMHBAIICJ)
	{
		if (null == IMJEPJKHLDA || null == IHGGDAAAJIO)
		{
			return default;
		}
		IHGGDAAAJIO.localPosition = IMJEPJKHLDA.localPosition;
		IHGGDAAAJIO.localRotation = IMJEPJKHLDA.localRotation;
		IHGGDAAAJIO.localScale = IMJEPJKHLDA.localScale;
		for (int num = IMJEPJKHLDA.childCount - 1; num >= 0; num--)
		{
			Transform child = IMJEPJKHLDA.GetChild(num);
			if (PGMMHBAIICJ || CEDKGFHDMNH.MKODHIKNMIF(child, out var _))
			{
				Vector3 localPosition = child.localPosition;
				Vector3 localScale = child.localScale;
				quaternion quaternion2 = child.localRotation;
				if (PGMMHBAIICJ)
				{
					CEDKGFHDMNH?.OKLAACHBICC(child);
				}
				child.SetParent(IHGGDAAAJIO);
				child.localPosition = localPosition;
				child.localScale = localScale;
				child.localRotation = quaternion2;
				ModelLgpPointModifier component = child.GetComponent<ModelLgpPointModifier>();
				if (component != null && child.gameObject.activeSelf)
				{
					component.FEPIFGODLBC(BLBDDKGNCCP: false, OGHNAJIKJJH);
				}
			}
		}
		return new HGDJNAJMNGH(IMJEPJKHLDA);
	}

	public void JPEOELOLPLM(GameObject DAKLEAABHML)
	{
		Transform transform = DAKLEAABHML.transform.Find(RootName);
		ModelBonesGroup component = DAKLEAABHML.GetComponent<ModelBonesGroup>();
		ModelLgpBehaviour component2 = DAKLEAABHML.GetComponent<ModelLgpBehaviour>();
		if (null == transform && null != component)
		{
			transform = component.Root;
		}
		if (null == transform)
		{
			Debug.LogError("mylog: " + DAKLEAABHML.name + " 的 Root为空");
			return;
		}
		Transform iCBFMABJLME = DAKLEAABHML.transform;
		Transform aLOCJCALECJ = base.transform;
		Transform jBKEGNODELN = base.transform.Find(RootName);
		NNNAPEIDABO(transform, jBKEGNODELN, iCBFMABJLME, aLOCJCALECJ, component2, this, PGMMHBAIICJ: false);
		HHPJIJBGGNC();
	}

	public static bool ABMKHAKMGHF(uint BHKDNMIMMFI)
	{
		return BHKDNMIMMFI == 4;
	}

	private void OKLAACHBICC(Transform IIFNEBFEMAN)
	{
		if (!(IIFNEBFEMAN == null))
		{
			NFKJABNCKNO.Add(new PKNBCCPNDKF
			{
				FLECDLKDAFF = IIFNEBFEMAN,
				JBMKCOMDFHC = IIFNEBFEMAN.parent,
				NHFFFEONOLO = IIFNEBFEMAN.GetSiblingIndex(),
				KHIIAHDOGJN = IIFNEBFEMAN.localPosition,
				CAEKEIIOBAJ = IIFNEBFEMAN.localRotation,
				MCPKBJGHOOL = IIFNEBFEMAN.localScale
			});
		}
	}

	public static bool HLGCBICLPGL(uint BHKDNMIMMFI)
	{
		if (BHKDNMIMMFI != 0)
		{
			return BHKDNMIMMFI <= 6;
		}
		return false;
	}

	public static EHFANEJCICO DCKPDOMNDNO(uint EICKOKPLAJM, BKJPKCHIDKA CHPIBKAOCNO)
	{
		EHFANEJCICO eHFANEJCICO = null;
		KOJGIONEDJJ dataById = LKPKEOCIFAI.KNBKFEHBNCA.GetDataById(CHPIBKAOCNO.OCKCHDNPAEP);
		for (int i = 0; i < dataById.FEPCDKMMEBJ.Count; i++)
		{
			int num = dataById.FEPCDKMMEBJ[i];
			EHFANEJCICO dataById2 = LKPKEOCIFAI.JNOADNCMDJO.GetDataById(num);
			if (dataById2.FGCOHCJPGMF.Contains(EICKOKPLAJM))
			{
				eHFANEJCICO = dataById2;
				break;
			}
			if (dataById2.FGCOHCJPGMF.Count == 0)
			{
				eHFANEJCICO = dataById2;
			}
		}
		if (eHFANEJCICO == null)
		{
			NKPCJIMOOLG.NHADPLDNKPF($"武器配件{CHPIBKAOCNO.IHCHOJFOAAJ}未找到与武器{EICKOKPLAJM}匹配的数据！");
			return null;
		}
		return eHFANEJCICO;
	}

	public void BDPHMOJELMH()
	{
		PCJHFMGJDDG.FEFCMDCNIAL(LightRoot);
		PNCJOMFFCPH.FEFCMDCNIAL(GripRoot);
		LHFECPBPNFC.FEFCMDCNIAL(SightRoot);
		LLEBIIKLEBJ.FEFCMDCNIAL(SilencerRoot);
		NABBPPNLOJI.FEFCMDCNIAL(StoolRoot);
	}

	public void EMLMAJEFOJL(HGMCBKNLAEM EGPCDADEGAM, Dictionary<uint, GameObject> MFEGNJHOFCM = null)
	{
		PEHFACLJHNE = new HGMCBKNLAEM(EGPCDADEGAM);
		List<uint> list = new List<uint>();
		for (int i = 0; i < EGPCDADEGAM.JKBFIAPPDKF.CMNJFIHAGBM.Count; i++)
		{
			uint item = EGPCDADEGAM.CMEJFJACKBJ(i);
			list.Add(item);
		}
		List<uint> list2 = new List<uint>(EGPCDADEGAM.HGKMKCNNNAO);
		EGPCDADEGAM.NAELCPOPKPC(list2);
		uint eICKOKPLAJM = EGPCDADEGAM.HOHEFNPLCLH;
		if (EGPCDADEGAM.BJBBGOFLBJE != 0)
		{
			MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(EGPCDADEGAM.BJBBGOFLBJE);
			if (dataById != null && dataById.CHNGIMPJNKH != 0)
			{
				eICKOKPLAJM = dataById.CHNGIMPJNKH;
			}
		}
		EMLMAJEFOJL(eICKOKPLAJM, list, list2);
	}

	private uint MOEDDNBDGDI(uint CJJKMPMJOGB, uint HCGEJEPKDIK)
	{
		uint num = 0u;
		if (HCGEJEPKDIK != 0)
		{
			IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(HCGEJEPKDIK);
			if (dataById != null)
			{
				JNMCHPJEOPN dataById2 = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(dataById.PAPJDGEPNMB);
				if (dataById2 != null)
				{
					num = dataById2.PBBPAJAPJJL;
				}
			}
		}
		if (num == 0 && CJJKMPMJOGB != 0)
		{
			num = Singleton<IDIKFEAIMIJ>.Instance.IHLLGOMCGOJ(CJJKMPMJOGB);
		}
		return num;
	}

	private static void FPPCKEJBCGB(Transform IMJEPJKHLDA, Transform IHGGDAAAJIO)
	{
		if (null == IMJEPJKHLDA || null == IHGGDAAAJIO)
		{
			return;
		}
		foreach (Transform IMJEPJKHLDum in IMJEPJKHLDA)
		{
			Transform transform2 = IHGGDAAAJIO.Find(IMJEPJKHLDum.name);
			if (!(transform2 == null))
			{
				transform2.localPosition = IMJEPJKHLDum.localPosition;
				transform2.localRotation = IMJEPJKHLDum.localRotation;
				transform2.localScale = IMJEPJKHLDum.localScale;
			}
		}
	}

	private static Transform DAMMOENKCFO(Transform CKDIAPGMONF, Transform BDFBCELEFLO, Transform FAGBGKBDCAN, bool HPACDJGFHPC = false)
	{
		if (FAGBGKBDCAN == BDFBCELEFLO)
		{
			return CKDIAPGMONF;
		}
		Transform transform = DAMMOENKCFO(CKDIAPGMONF, BDFBCELEFLO, FAGBGKBDCAN.parent);
		Transform transform2 = EDGOPIAILLE(transform, FAGBGKBDCAN.name);
		if (!transform2)
		{
			Transform transform3 = MMJCJHGDHGJ.CEIBIMPNLPJ(CKDIAPGMONF, FAGBGKBDCAN.name);
			if ((bool)transform3)
			{
				transform3.SetParent(transform, worldPositionStays: false);
				transform2 = transform3;
			}
			else
			{
				transform2 = new GameObject(FAGBGKBDCAN.name).transform;
				transform2.SetParent(transform, worldPositionStays: false);
				if (HPACDJGFHPC && (bool)CKDIAPGMONF)
				{
					string text = MMJCJHGDHGJ.EAHJEPCJOJJ(BDFBCELEFLO, FAGBGKBDCAN);
					LoggerHelper.Error("在目标节点" + CKDIAPGMONF.BFFGAPIMEGG() + "下没有找到指定路径的节点" + text + " 走程序创建");
				}
			}
		}
		transform2.localPosition = FAGBGKBDCAN.localPosition;
		transform2.localRotation = FAGBGKBDCAN.localRotation;
		transform2.localScale = FAGBGKBDCAN.localScale;
		return transform2;
	}

	public bool PENFJFMNHCH(HGMCBKNLAEM EGPCDADEGAM)
	{
		bool flag = PEHFACLJHNE.HOHEFNPLCLH == EGPCDADEGAM.HOHEFNPLCLH;
		bool flag2 = PEHFACLJHNE.BJBBGOFLBJE == EGPCDADEGAM.BJBBGOFLBJE && PEHFACLJHNE.JKCGCFFHCAE == EGPCDADEGAM.JKCGCFFHCAE;
		bool flag3 = PEHFACLJHNE.IBPBDPBPJGM.SequenceEqual(EGPCDADEGAM.IBPBDPBPJGM);
		bool flag4 = PEHFACLJHNE.HGKMKCNNNAO.SequenceEqual(EGPCDADEGAM.HGKMKCNNNAO);
		bool flag5 = PEHFACLJHNE.OLEDCHBCNBE == EGPCDADEGAM.OLEDCHBCNBE;
		return flag & flag2 & flag3 & flag4 & flag5;
	}

	private static void NNNAPEIDABO(Transform MALCOCEDBGL, Transform JBKEGNODELN, Transform ICBFMABJLME, Transform ALOCJCALECJ, ModelLgpBehaviour OGHNAJIKJJH, WeaponAssembler CEDKGFHDMNH, bool PGMMHBAIICJ)
	{
		if (null == MALCOCEDBGL || null == JBKEGNODELN || null == ICBFMABJLME || null == ALOCJCALECJ || null == OGHNAJIKJJH || null == ICBFMABJLME.gameObject || null == ALOCJCALECJ.gameObject)
		{
			return;
		}
		Transform transform = ICBFMABJLME;
		Transform transform2 = ALOCJCALECJ;
		WeaponAssembler weaponAssembler = ICBFMABJLME.gameObject.GGIKAPJFCNL<WeaponAssembler>();
		WeaponAssembler weaponAssembler2 = ALOCJCALECJ.gameObject.GGIKAPJFCNL<WeaponAssembler>();
		if (!(null == weaponAssembler) && !(null == weaponAssembler2))
		{
			FPPCKEJBCGB(MALCOCEDBGL, JBKEGNODELN);
			transform = MALCOCEDBGL;
			transform2 = JBKEGNODELN;
			weaponAssembler2.LightRoot = DJLAOKAKFJB(transform2, transform, weaponAssembler.LightRoot);
			weaponAssembler2.SightRoot = DJLAOKAKFJB(transform2, transform, weaponAssembler.SightRoot);
			weaponAssembler2.SilencerRoot = DJLAOKAKFJB(transform2, transform, weaponAssembler.SilencerRoot);
			if (weaponAssembler.StoolRoot != null)
			{
				weaponAssembler2.StoolRoot = DJLAOKAKFJB(transform2, transform, weaponAssembler.StoolRoot);
			}
			if (weaponAssembler.GripRoot != null)
			{
				weaponAssembler2.GripRoot = DJLAOKAKFJB(transform2, transform, weaponAssembler.GripRoot);
			}
			if (weaponAssembler.EffectRoot != null)
			{
				weaponAssembler2.EffectRoot = DJLAOKAKFJB(transform2, transform, weaponAssembler.EffectRoot);
			}
			weaponAssembler2.PCJHFMGJDDG = COLDJCAAFOG(weaponAssembler.LightRoot, weaponAssembler2.LightRoot, OGHNAJIKJJH, CEDKGFHDMNH, PGMMHBAIICJ);
			weaponAssembler2.LHFECPBPNFC = COLDJCAAFOG(weaponAssembler.SightRoot, weaponAssembler2.SightRoot, OGHNAJIKJJH, CEDKGFHDMNH, PGMMHBAIICJ);
			weaponAssembler2.LLEBIIKLEBJ = COLDJCAAFOG(weaponAssembler.SilencerRoot, weaponAssembler2.SilencerRoot, OGHNAJIKJJH, CEDKGFHDMNH, PGMMHBAIICJ);
			if (weaponAssembler.StoolRoot != null)
			{
				weaponAssembler2.NABBPPNLOJI = COLDJCAAFOG(weaponAssembler.StoolRoot, weaponAssembler2.StoolRoot, OGHNAJIKJJH, CEDKGFHDMNH, PGMMHBAIICJ);
			}
			if (weaponAssembler.GripRoot != null)
			{
				weaponAssembler2.PNCJOMFFCPH = COLDJCAAFOG(weaponAssembler.GripRoot, weaponAssembler2.GripRoot, OGHNAJIKJJH, CEDKGFHDMNH, PGMMHBAIICJ);
			}
			if (weaponAssembler.EffectRoot != null)
			{
				weaponAssembler2.JCAADEHCIFF = COLDJCAAFOG(weaponAssembler.EffectRoot, weaponAssembler2.EffectRoot, OGHNAJIKJJH, CEDKGFHDMNH, PGMMHBAIICJ);
			}
			weaponAssembler2.DefaultLight = weaponAssembler.DefaultLight;
			weaponAssembler2.DefaultSight = weaponAssembler.DefaultSight;
			weaponAssembler2.DefaultSilencer = weaponAssembler.DefaultSilencer;
			weaponAssembler2.DefaultStool = weaponAssembler.DefaultStool;
			weaponAssembler2.DefaultGrip = weaponAssembler.DefaultGrip;
		}
	}

	public WeaponAssembler COLDJCAAFOG(GameObject DAKLEAABHML)
	{
		WeaponAssembler result = DAKLEAABHML.GGIKAPJFCNL<WeaponAssembler>();
		Transform transform = DAKLEAABHML.transform.Find(RootName);
		ModelBonesGroup component = DAKLEAABHML.GetComponent<ModelBonesGroup>();
		ModelLgpBehaviour component2 = DAKLEAABHML.GetComponent<ModelLgpBehaviour>();
		if (null == transform && null != component)
		{
			transform = component.Root;
		}
		if (null == transform)
		{
			Debug.LogError("mylog: " + DAKLEAABHML.name + " 的 Root为空");
			return result;
		}
		Transform iCBFMABJLME = base.transform;
		Transform aLOCJCALECJ = DAKLEAABHML.transform;
		Transform jBKEGNODELN = transform;
		Transform mALCOCEDBGL = base.transform.Find(RootName);
		NFKJABNCKNO.Clear();
		NNNAPEIDABO(mALCOCEDBGL, jBKEGNODELN, iCBFMABJLME, aLOCJCALECJ, component2, this, PGMMHBAIICJ: true);
		return result;
	}

	private static Transform EDGOPIAILLE(Transform NMMILDIJDLE, string LOFOELMBDBM)
	{
		if (!NMMILDIJDLE)
		{
			return null;
		}
		for (int i = 0; i < NMMILDIJDLE.childCount; i++)
		{
			Transform child = NMMILDIJDLE.GetChild(i);
			if (child.name == LOFOELMBDBM)
			{
				return child;
			}
		}
		return null;
	}

	public static Transform DJLAOKAKFJB(Transform CKDIAPGMONF, Transform BDFBCELEFLO, Transform IIFNEBFEMAN, bool LHKPMLBIDDC = true)
	{
		if (IIFNEBFEMAN == BDFBCELEFLO)
		{
			return CKDIAPGMONF;
		}
		if (null == CKDIAPGMONF || null == BDFBCELEFLO)
		{
			return null;
		}
		if (IIFNEBFEMAN == null)
		{
			return CKDIAPGMONF;
		}
		if (KCJLNFHAPLE(IIFNEBFEMAN, BDFBCELEFLO))
		{
			return DAMMOENKCFO(CKDIAPGMONF, BDFBCELEFLO, IIFNEBFEMAN, HPACDJGFHPC: true);
		}
		if (KCJLNFHAPLE(IIFNEBFEMAN, CKDIAPGMONF))
		{
			return IIFNEBFEMAN;
		}
		Transform transform = MMJCJHGDHGJ.CEIBIMPNLPJ(BDFBCELEFLO, IIFNEBFEMAN.name);
		if (transform != null)
		{
			return DAMMOENKCFO(CKDIAPGMONF, BDFBCELEFLO, transform, HPACDJGFHPC: true);
		}
		Transform transform2 = MMJCJHGDHGJ.CEIBIMPNLPJ(CKDIAPGMONF, IIFNEBFEMAN.name);
		if (transform2 != null)
		{
			return transform2;
		}
		if (LHKPMLBIDDC)
		{
			LoggerHelper.Error("MergerNodeTransform: child '" + IIFNEBFEMAN.name + "' is not under sourceRoot '" + BDFBCELEFLO.name + "' or destRoot '" + CKDIAPGMONF.name + "'");
		}
		return CKDIAPGMONF;
	}

	public void HGBAHCOFGNH(int IMBDBDFDNLH)
	{
		LODCustomGroup lODCustomGroup = gameObject.GGIKAPJFCNL<LODCustomGroup>();
		lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
		lODCustomGroup.FCPBGGKCBJF(IMBDBDFDNLH, EEHMCOEDBDI: true, COCPLDFPOOD: true);
	}

	private static bool KCJLNFHAPLE(Transform NMHIDLMLBHE, Transform IIHMKDNGOAA)
	{
		_ = 8;
		/*Error near IL_0001: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void GCOIBHGFMOC()
	{
		OnDestroy();
	}

	private Dictionary<POIBENOKFPE, KKLHIMOMNJE> KMDMPFEAJOI(IList<uint> EKMJMNDJLJF, IList<uint> HDIIMCLPDEI)
	{
		HNDOEIJFIHF.Clear();
		int num = Math.Max(EKMJMNDJLJF?.Count ?? 0, HDIIMCLPDEI?.Count ?? 0);
		for (int i = 0; i < num; i++)
		{
			uint num2 = ((EKMJMNDJLJF != null && i < EKMJMNDJLJF.Count) ? EKMJMNDJLJF.get_Item(i) : 0u);
			uint num3 = ((HDIIMCLPDEI != null && i < HDIIMCLPDEI.Count) ? HDIIMCLPDEI.get_Item(i) : 0u);
			if (num2 == 0 && num3 == 0)
			{
				continue;
			}
			uint num4 = MOEDDNBDGDI(num2, num3);
			if (num4 != 0 && !ABMKHAKMGHF(num4))
			{
				POIBENOKFPE pOIBENOKFPE = (POIBENOKFPE)num4;
				if (HNDOEIJFIHF.ContainsKey(pOIBENOKFPE))
				{
					LoggerHelper.Error($"重复配件类型 {pOIBENOKFPE}，新ID:{num2}，已存在:{HNDOEIJFIHF.get_Item(pOIBENOKFPE).EKOGLCCPAPK}");
				}
				else
				{
					HNDOEIJFIHF.set_Item(pOIBENOKFPE, new KKLHIMOMNJE(num2, num3));
				}
			}
		}
		return HNDOEIJFIHF;
	}

	public void ODEHKDABMHB(POIBENOKFPE BHKDNMIMMFI, bool JMOIDOIBFCE = true)
	{
		Transform transform = PJAAFIACCHN(BHKDNMIMMFI);
		Transform transform2 = IDFKJIKLKPC(BHKDNMIMMFI);
		if (transform2 != null)
		{
			transform2.gameObject.SetActive(JMOIDOIBFCE);
			if (JMOIDOIBFCE)
			{
				ModelLgpPointModifier component = transform2.GetComponent<ModelLgpPointModifier>();
				if (component != null)
				{
					ModelLgpBehaviour componentInParent = transform.GetComponentInParent<ModelLgpBehaviour>();
					if (componentInParent != null)
					{
						component.FEPIFGODLBC(BLBDDKGNCCP: false, componentInParent);
					}
				}
			}
		}
		if (KHMFCFFAAKE.TryGetValue(BHKDNMIMMFI, out var value))
		{
			value.IGKIGFHNNIL();
		}
	}

	private bool MKODHIKNMIF(Transform IIFNEBFEMAN, out PKNBCCPNDKF HBPIDIGCCAA)
	{
		for (int num = NFKJABNCKNO.Count - 1; num >= 0; num--)
		{
			if (!(NFKJABNCKNO.get_Item(num).FLECDLKDAFF != IIFNEBFEMAN))
			{
				HBPIDIGCCAA = NFKJABNCKNO.get_Item(num);
				NFKJABNCKNO.RemoveAt(num);
				return true;
			}
		}
		HBPIDIGCCAA = default;
		return false;
	}

	public Transform IOBOPMDHAPL(uint MDPLBPEDIDD)
	{
		return PJAAFIACCHN((POIBENOKFPE)MDPLBPEDIDD);
	}

	private void OnDestroy()
	{
		foreach (KeyValuePair<POIBENOKFPE, ALLNGJKAGDF> item in KHMFCFFAAKE)
		{
			item.Value.IGKIGFHNNIL();
		}
	}

	private Transform IDFKJIKLKPC(POIBENOKFPE BHKDNMIMMFI)
	{
		switch (BHKDNMIMMFI)
		{
		case POIBENOKFPE.Sight:
			return DefaultSight;
		case POIBENOKFPE.Light:
			return DefaultLight;
		case POIBENOKFPE.Silencer:
			return DefaultSilencer;
		case POIBENOKFPE.Stool:
			return DefaultStool;
		case POIBENOKFPE.Grip:
			return DefaultGrip;
		default:
			NKPCJIMOOLG.HCACLDKOOCC($"检测到错误的替换模型配件{BHKDNMIMMFI}！！");
			return null;
		}
	}

	public void IGKIGFHNNIL(uint JMJBHMBHDIE)
	{
		POIBENOKFPE bHKDNMIMMFI = (POIBENOKFPE)Singleton<IDIKFEAIMIJ>.Instance.IHLLGOMCGOJ(JMJBHMBHDIE);
		ODEHKDABMHB(bHKDNMIMMFI);
	}

	public void HHPJIJBGGNC()
	{
		for (int num = NFKJABNCKNO.Count - 1; num >= 0; num--)
		{
			PKNBCCPNDKF pKNBCCPNDKF = NFKJABNCKNO.get_Item(num);
			if (!(pKNBCCPNDKF.FLECDLKDAFF == null) && !(pKNBCCPNDKF.JBMKCOMDFHC == null))
			{
				pKNBCCPNDKF.FLECDLKDAFF.SetParent(pKNBCCPNDKF.JBMKCOMDFHC);
				pKNBCCPNDKF.FLECDLKDAFF.SetSiblingIndex(pKNBCCPNDKF.NHFFFEONOLO);
				pKNBCCPNDKF.FLECDLKDAFF.localPosition = pKNBCCPNDKF.KHIIAHDOGJN;
				pKNBCCPNDKF.FLECDLKDAFF.localRotation = pKNBCCPNDKF.CAEKEIIOBAJ;
				pKNBCCPNDKF.FLECDLKDAFF.localScale = pKNBCCPNDKF.MCPKBJGHOOL;
			}
		}
		NFKJABNCKNO.Clear();
	}
}
