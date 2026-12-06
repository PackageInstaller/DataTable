using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

public class ReplaceableModel : MonoBehaviour
{
	public enum NCAMMDGGFNF
	{
		Default,
		Dorm,
		Fight
	}

	public enum JGNODIPFEKB
	{
		Lounge = 1,
		Barrack,
		Lobby
	}

	public struct LAKPKEMEBFP
	{
		public string IBDCOGICIAG;

		public NCAMMDGGFNF KLFLCLAAAAC;

		public OOEDOMCFFAM HNGFJEBBPGP;

		public Dictionary<uint, uint> ILEPCKBCHFL;

		public bool PKADNNLDGKN;

		public static LAKPKEMEBFP HFEKOMGOEBP(string CLNHKOKMOEG, in DPAAPGDMIKK BLBAOLKJKLI)
		{
			try
			{
				LAKPKEMEBFP result = new LAKPKEMEBFP
				{
					HNGFJEBBPGP = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BLBAOLKJKLI.BOJJGFHKMGJ),
					IBDCOGICIAG = CLNHKOKMOEG,
					KLFLCLAAAAC = BLBAOLKJKLI.PMCMBIMJKOA,
					PKADNNLDGKN = BLBAOLKJKLI.PKADNNLDGKN
				};
				uint num = BLBAOLKJKLI.MJDIKNKFKNB;
				if (num == 0 && !BLBAOLKJKLI.CENOPLPKKLG)
				{
					num = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(result.HNGFJEBBPGP.BJHIGAPDGBP, (uint)result.KLFLCLAAAAC);
				}
				result.ILEPCKBCHFL = result.HNGFJEBBPGP.CLNBDIDKEEM(num);
				return result;
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
			return default;
		}
	}

	[SerializeField]
	public List<GameObject> allReplaceableMeshList = new List<GameObject>();

	[SerializeField]
	public List<string> LodStringList = new List<string>();

	private OECFACAALEF DMIOLPKMBAP;

	private GameObject IMPIDKDIFBD;

	private OOEDOMCFFAM OCECPOGDBJC;

	private Dictionary<int, GameObject> DIAAMPELOFC = new Dictionary<int, GameObject>();

	private Dictionary<string, SkinnedMeshRenderer> OOMNEAHDPOG = new Dictionary<string, SkinnedMeshRenderer>();

	private Dictionary<uint, uint> DKAJKLAENIE = new Dictionary<uint, uint>();

	private AEMIODFJKKJ EKLCGIGADHK;

	private Dictionary<string, GameObject> NPJMJIHPAPM = new Dictionary<string, GameObject>();

	private Dictionary<string, bool> KOBIIAHPHII = new Dictionary<string, bool>();

	private WetEffectSetting GGNEOMFNOFP;

	[JDIMOFDFJIA]
	[SerializeField]
	private string _lodLevel;

	[JDIMOFDFJIA]
	[SerializeField]
	private NCAMMDGGFNF _modelType;

	[JDIMOFDFJIA]
	[SerializeField]
	private uint _PartsTypeId;

	[SerializeField]
	[JDIMOFDFJIA]
	private List<uint> _ResourceIdList = new List<uint>();

	public OECFACAALEF OECFACAALEF => DMIOLPKMBAP;

	public WetEffectSetting AGAKJPBGHGE
	{
		set
		{
			GGNEOMFNOFP = value;
		}
	}

	private void OnDestroy()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((ushort[])/*Error near IL_0004: Stack underflow*/)[(object)this])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void LPEHKMMAPOD()
	{
	}

	private bool JAIEIHPFGKG()
	{
		if (OCECPOGDBJC == null)
		{
			LoggerHelper.Info("ReplaceableModel IsReplaceParts _clothesData == null");
			return false;
		}
		if (OCECPOGDBJC.JAIEIHPFGKG != 1)
		{
			LoggerHelper.Info("ReplaceableModel IsReplaceParts _clothesData.IsReplaceParts != 1");
			return false;
		}
		return true;
	}

	public void BLMNKEKMBMA(AEMIODFJKKJ FPGEFLMBLHH)
	{
		EKLCGIGADHK = FPGEFLMBLHH;
	}

	public void NLLNHLGIEOG()
	{
		if (JAIEIHPFGKG())
		{
			if (transform.TryGetComponent<LODCustomGroup>(out var component))
			{
				component.BCNHPKJELAJ(LBCIJOFEPPB);
			}
			else
			{
				LBCIJOFEPPB();
			}
		}
	}

	private void HKBMEGOIKFM()
	{
		if (!(gameObject == null))
		{
			DitherSetting component = gameObject.GetComponent<DitherSetting>();
			if (component != null)
			{
				component.DAIKNLPJHPG();
			}
			if (GGNEOMFNOFP != null)
			{
				GGNEOMFNOFP.AMBIGLCEAHC(gameObject);
			}
			if (EKLCGIGADHK != null && EKLCGIGADHK is EDAIMMMNBCO eDAIMMMNBCO)
			{
				eDAIMMMNBCO.HMFJFAGJNEL();
			}
		}
	}

	private void HIEEPMPIBJD()
	{
		try
		{
			LBCIJOFEPPB();
			foreach (KeyValuePair<int, GameObject> item in DIAAMPELOFC)
			{
				UnityEngine.Object.DestroyImmediate(item.Value);
			}
			DIAAMPELOFC = new Dictionary<int, GameObject>();
			DKAJKLAENIE = new Dictionary<uint, uint>();
			OOMNEAHDPOG.Clear();
			DMIOLPKMBAP = null;
			IMPIDKDIFBD = null;
			EKLCGIGADHK = null;
			GGNEOMFNOFP = null;
			KOBIIAHPHII.Clear();
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	public void JJOOIEPLCCH(uint GIGHFGPKOEH, uint BHDJGODMLDL)
	{
		DMIOLPKMBAP.PFCMEJCNCJO(DMIOLPKMBAP.LGEEEPBGCFA.IndexOf(GIGHFGPKOEH), DMIOLPKMBAP.NACCBJIGMKD.get_Item(GIGHFGPKOEH).IndexOf(BHDJGODMLDL), _modelType, _lodLevel);
	}

	private void FFPNHDHPKHB(GameObject BHNHDJKABDL)
	{
		for (int i = 0; i < BHNHDJKABDL.transform.childCount; i++)
		{
			Transform child = BHNHDJKABDL.transform.GetChild(i);
			SkinnedMeshRenderer componentInChildren = child.GetComponentInChildren<SkinnedMeshRenderer>();
			SkinnedMeshRenderer skinnedMeshRenderer = null;
			if (OOMNEAHDPOG.ContainsKey(child.name))
			{
				skinnedMeshRenderer = OOMNEAHDPOG.get_Item(child.name);
			}
			if (skinnedMeshRenderer == null)
			{
				LoggerHelper.Error("ShareSkeletonInstanceWith targetBonesInfo == null, GoName: " + child.name);
				break;
			}
			SkinnedMeshRenderer componentInChildren2 = skinnedMeshRenderer.GetComponentInChildren<SkinnedMeshRenderer>();
			componentInChildren.enabled = componentInChildren2.enabled;
			componentInChildren.rootBone = componentInChildren2.rootBone;
			componentInChildren.bones = componentInChildren2.bones;
			componentInChildren.updateWhenOffscreen = componentInChildren2.updateWhenOffscreen;
			componentInChildren.probeAnchor = componentInChildren2.probeAnchor;
			componentInChildren.shadowCastingMode = componentInChildren2.shadowCastingMode;
			componentInChildren.renderingLayerMask = componentInChildren2.renderingLayerMask;
			Material[] materials = componentInChildren.materials;
			foreach (Material material in materials)
			{
				if (material != null)
				{
					string dKHGBAMAFGN = material.name.Split(FOLNGIKNDAM.LBPMBKDOPID).Last().Split(FOLNGIKNDAM.IHMGJIJCMDE)[0];
					FAACJNEEKPB.FBODMJNGBKK(material, dKHGBAMAFGN);
				}
			}
		}
	}

	public void MGPNMGOELHC(bool FEHPGDMPIGL)
	{
		if (JAIEIHPFGKG())
		{
			NCAMMDGGFNF modelType = ((!FEHPGDMPIGL) ? NCAMMDGGFNF.Dorm : NCAMMDGGFNF.Fight);
			_modelType = modelType;
			if (DMIOLPKMBAP != null)
			{
				DMIOLPKMBAP.BNIOFKDKPDG(_modelType);
			}
		}
	}

	private void LBCIJOFEPPB()
	{
		foreach (KeyValuePair<string, GameObject> item in NPJMJIHPAPM)
		{
			GameObject value = item.Value;
			if ((bool)value)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		NPJMJIHPAPM.Clear();
	}

	private void HMBJKOLKENK(GameObject PJIBLJBPEAO, GameObject NMMILDIJDLE)
	{
		PJIBLJBPEAO.transform.parent = NMMILDIJDLE.transform;
		PJIBLJBPEAO.transform.position = Vector3.zero;
		PJIBLJBPEAO.transform.rotation = Quaternion.identity;
		PJIBLJBPEAO.transform.localScale = Vector3.one;
	}

	public void DFNNIDDBGFB()
	{
		if (JAIEIHPFGKG() && DMIOLPKMBAP != null)
		{
			Singleton<KDNAIFILDIH>.Instance.JBFAHIIFDND(OCECPOGDBJC.AFALBEJNOGK, OCECPOGDBJC.BJHIGAPDGBP, DMIOLPKMBAP.EPJIAOLMCKO().HFIOGCOCBPK(OCECPOGDBJC.BJHIGAPDGBP), (uint)_modelType);
		}
	}

	public void MPAKJOFPDHC()
	{
		EKLCGIGADHK = null;
	}

	public void FBLDCGFOKLD(LAKPKEMEBFP LBBODALDDDM)
	{
		OCECPOGDBJC = LBBODALDDDM.HNGFJEBBPGP;
		if (JAIEIHPFGKG())
		{
			OFCMEOCELKH();
			_lodLevel = LBBODALDDDM.IBDCOGICIAG;
			_modelType = LBBODALDDDM.KLFLCLAAAAC;
			DKAJKLAENIE = LBBODALDDDM.ILEPCKBCHFL;
		}
	}

	public void GCOIBHGFMOC()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((ushort[])/*Error near IL_0004: Stack underflow*/)[(object)this])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private bool JPPDDNHDIKI(int JFDBEBMJNEE, GameObject HAIDJDANPNH)
	{
		if (HAIDJDANPNH == null)
		{
			return false;
		}
		GameObject value = null;
		if (!NPJMJIHPAPM.TryGetValue(HAIDJDANPNH.name, out value))
		{
			value = UnityEngine.Object.Instantiate(HAIDJDANPNH);
			OCPKOJOMJJE.IBHLNCGFODE(value, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
			HMBJKOLKENK(value, gameObject);
			value.name = HAIDJDANPNH.name;
			DIAAMPELOFC.set_Item(JFDBEBMJNEE, value);
			FFPNHDHPKHB(value);
			return true;
		}
		DIAAMPELOFC.set_Item(JFDBEBMJNEE, value);
		NPJMJIHPAPM.Remove(HAIDJDANPNH.name);
		return false;
	}

	public void HEKHOHAOAGJ()
	{
		if (!JAIEIHPFGKG() || DMIOLPKMBAP == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(OCECPOGDBJC.BJHIGAPDGBP).LGEEEPBGCFA;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			int kIHJIOIFNNB = 0;
			if (DKAJKLAENIE.ContainsKey(repeatedField[i]))
			{
				kIHJIOIFNNB = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(repeatedField[i]).OFHDNCKBNJE.IndexOf(DKAJKLAENIE.get_Item(repeatedField[i]));
			}
			DMIOLPKMBAP.PFCMEJCNCJO(i, kIHJIOIFNNB, _modelType, _lodLevel);
		}
	}

	public void BDOHFNHGIAF()
	{
		if (JAIEIHPFGKG())
		{
			NKHMDAPCCFE(DMIOLPKMBAP);
			IOAPFGAKLLN();
			if (_modelType != NCAMMDGGFNF.Dorm)
			{
				gameObject.GGIKAPJFCNL<GunEffectSetting>().APLCBLNHICP(DMIOLPKMBAP?.EPJIAOLMCKO());
			}
			else
			{
				gameObject.GGIKAPJFCNL<GunEffectSetting>().APLCBLNHICP(null);
			}
		}
	}

	public void MOCDMEBFEFA(NCAMMDGGFNF IJEDNHCFHNC, JGNODIPFEKB KPMFPNLNHME, uint GLMHFKJLMDP = 0u)
	{
		if (!JAIEIHPFGKG() || DMIOLPKMBAP == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(OCECPOGDBJC.BJHIGAPDGBP).LGEEEPBGCFA;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			int kIHJIOIFNNB = 0;
			uint gMJLBIPHPEE = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(OCECPOGDBJC.BJHIGAPDGBP, (uint)KPMFPNLNHME, GLMHFKJLMDP);
			if (OCECPOGDBJC.CLNBDIDKEEM(gMJLBIPHPEE).ContainsKey(repeatedField[i]))
			{
				kIHJIOIFNNB = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(repeatedField[i]).OFHDNCKBNJE.IndexOf(DKAJKLAENIE.get_Item(repeatedField[i]));
			}
			DMIOLPKMBAP.PFCMEJCNCJO(i, kIHJIOIFNNB, IJEDNHCFHNC, _lodLevel);
		}
		BDOHFNHGIAF();
	}

	private void IOAPFGAKLLN()
	{
		if (!JAIEIHPFGKG() || DIAAMPELOFC.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, GameObject> item in DIAAMPELOFC)
		{
			_ = item.Key;
			foreach (Transform item2 in item.Value.transform)
			{
				item2.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (KOBIIAHPHII.ContainsKey(item2.name))
				{
					item2.KJKHOEOBEPE(KOBIIAHPHII.get_Item(item2.name));
				}
			}
		}
		_PartsTypeId = DMIOLPKMBAP.EPMKAHHNFKJ;
		_ResourceIdList = DMIOLPKMBAP.KICKMLOIBBM.Values.ToList();
		HKBMEGOIKFM();
	}

	private void OFCMEOCELKH()
	{
		try
		{
			HIEEPMPIBJD();
			DMIOLPKMBAP = new OECFACAALEF();
			DMIOLPKMBAP.GGMBBFPLMHH();
			DMIOLPKMBAP.PKBKGFGNFBL(OCECPOGDBJC, allReplaceableMeshList);
			ModelBonesGroup component = gameObject.GetComponent<ModelBonesGroup>();
			if (component != null)
			{
				IMPIDKDIFBD = component.Root.gameObject;
			}
			SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				OOMNEAHDPOG.set_Item(skinnedMeshRenderer.name, skinnedMeshRenderer);
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	public bool BFPEJFIHBEB(string IDCDGIOHPGO)
	{
		if (!JAIEIHPFGKG() || string.IsNullOrEmpty(IDCDGIOHPGO))
		{
			return false;
		}
		foreach (KeyValuePair<int, GameObject> item in DIAAMPELOFC)
		{
			GameObject value = item.Value;
			if (value == null)
			{
				continue;
			}
			foreach (Transform item2 in value.transform)
			{
				if (item2.name == IDCDGIOHPGO)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void BNIOFKDKPDG(bool FEHPGDMPIGL)
	{
		if (JAIEIHPFGKG())
		{
			MGPNMGOELHC(FEHPGDMPIGL);
			BDOHFNHGIAF();
		}
	}

	private void NKHMDAPCCFE(OECFACAALEF CODPIEGEGIM)
	{
		if (CODPIEGEGIM == null)
		{
			return;
		}
		Dictionary<int, GameObject> dictionary = CODPIEGEGIM.GLICOLGHLLM();
		foreach (KeyValuePair<int, GameObject> item in DIAAMPELOFC)
		{
			GameObject value = item.Value;
			if ((bool)value)
			{
				if (NPJMJIHPAPM.TryGetValue(value.name, out var value2) && value2 != value)
				{
					UnityEngine.Object.DestroyImmediate(value);
				}
				else
				{
					NPJMJIHPAPM.set_Item(value.name, value);
				}
			}
		}
		DIAAMPELOFC.Clear();
		bool flag = false;
		foreach (KeyValuePair<int, GameObject> item2 in dictionary)
		{
			int key = item2.Key;
			GameObject value3 = item2.Value;
			flag |= JPPDDNHDIKI(key, value3);
		}
		if (flag)
		{
			NLLNHLGIEOG();
		}
		else if (NPJMJIHPAPM.Count > 0)
		{
			LBCIJOFEPPB();
		}
	}

	public void MJLBMFMNINB(List<string> FJLLJIBKMLF, bool JMIBAFKJDJF)
	{
		if (!JAIEIHPFGKG() || DMIOLPKMBAP == null)
		{
			return;
		}
		KOBIIAHPHII.Clear();
		foreach (string item in FJLLJIBKMLF)
		{
			KOBIIAHPHII.set_Item(item, JMIBAFKJDJF);
		}
		IOAPFGAKLLN();
	}

	public void BPNILKLILMH(string[] NGJBOFNBPLH, string[] BIOHCECEMDF)
	{
		if (JAIEIHPFGKG() && DMIOLPKMBAP != null)
		{
			DMIOLPKMBAP.BPNILKLILMH(NGJBOFNBPLH, BIOHCECEMDF);
		}
	}
}
