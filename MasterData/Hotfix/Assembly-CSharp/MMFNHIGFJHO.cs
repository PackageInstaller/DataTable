using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF.DarKov;
using UnityEngine;

public class MMFNHIGFJHO : NNMDFGDHBIO
{
	private class IPAJJLONPPL
	{
		public string LPKNPCOLKDJ;

		public Material IEDCOHHHLFK;

		public IPAJJLONPPL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private struct KEFPHGGFJKE
	{
		public AMEMNPCAILJ NFMDBPDBAAG;

		public Material KMJFHKHIHJC;

		public bool ECEOPHMNMBO(KEFPHGGFJKE FAGMGGJEEDO)
		{
			if (NFMDBPDBAAG == FAGMGGJEEDO.NFMDBPDBAAG)
			{
				return KMJFHKHIHJC == FAGMGGJEEDO.KMJFHKHIHJC;
			}
			return false;
		}
	}

	private uint BGPBHLNMGEL;

	private Dictionary<string, Queue<JBFDAJKEGCI>> BIDAOKJLHHC = new Dictionary<string, Queue<JBFDAJKEGCI>>(32);

	private HashSet<JBFDAJKEGCI> MNPBBBNDFCA = new HashSet<JBFDAJKEGCI>();

	private Dictionary<uint, JBFDAJKEGCI> JKPILMFPAPK = new Dictionary<uint, JBFDAJKEGCI>(64);

	private HashSet<JBFDAJKEGCI> BMPEEOGNBIB = new HashSet<JBFDAJKEGCI>();

	private GroundAlignedGridEffectController OCBBFPGPPEP;

	private uint LPLIEFFKPKM;

	private uint JBCCNNIDENK;

	private bool KJBODAKPPFE;

	private bool AAPHFKFJBBH;

	private string ILEKHFBHOOA;

	private LJBLBCCENIP OEOFBKGKEBK;

	private Dictionary<uint, IPAJJLONPPL> AOPKGKOGKAC = new Dictionary<uint, IPAJJLONPPL>(8);

	public long JFMFGGHDKHK => (long)(((ulong)LPLIEFFKPKM << 32) | (uint)((OCBBFPGPPEP != null) ? OCBBFPGPPEP.HPGBHILGCLI : 0));

	public GroundAlignedGridEffectController JPMKHIFGOCP => OCBBFPGPPEP;

	public IPAKMNKCNOA NNEAAIBNMOK
	{
		get
		{
			if (!(OCBBFPGPPEP != null))
			{
				return IPAKMNKCNOA.Uninitialized;
			}
			return OCBBFPGPPEP.FHBMDAOAKLL;
		}
	}

	public bool BCCHCLDFHNE()
	{
		bool result = true;
		foreach (JBFDAJKEGCI item in MNPBBBNDFCA)
		{
			if (!item.OGIBJMPHBCJ && item.FOGGPDJOKBP == OMJJHMKPEPB.Unknown)
			{
				Debug.LogError("[Cutscene] Unclassified effect: " + item.LPKNPCOLKDJ);
				result = false;
			}
			item.BCCHCLDFHNE();
		}
		return result;
	}

	private bool MOPDHCCOOPP(Material OEGKGAFFDKL, Material AELCNKBMPLD, KEFPHGGFJKE PBDLEPADONJ, bool CMKAEFKEFEN)
	{
		if (OCBBFPGPPEP == null)
		{
			return false;
		}
		if (OEGKGAFFDKL == null || AELCNKBMPLD == null || OEGKGAFFDKL == AELCNKBMPLD || (PBDLEPADONJ.NFMDBPDBAAG == AMEMNPCAILJ.Fuse && PBDLEPADONJ.KMJFHKHIHJC == null))
		{
			Debug.LogWarning("[DarKovEffect] Ground rules require distinct loaded Materials and a loaded fusion result.");
			return false;
		}
		List<GroundAlignedGridMaterialBinding> list = ((OCBBFPGPPEP.materialBindings != null) ? new List<GroundAlignedGridMaterialBinding>(OCBBFPGPPEP.materialBindings) : new List<GroundAlignedGridMaterialBinding>());
		Dictionary<int, Material> dictionary = new Dictionary<int, Material>();
		foreach (GroundAlignedGridMaterialBinding item in list)
		{
			if (item != null && !dictionary.ContainsKey(item.materialId))
			{
				dictionary.Add(item.materialId, item.material);
			}
		}
		HashSet<int> hashSet = new HashSet<int>(dictionary.Keys);
		List<GroundAlignedGridInteractionRule> interactionRules = OCBBFPGPPEP.interactionRules;
		if (interactionRules != null)
		{
			foreach (GroundAlignedGridInteractionRule item2 in interactionRules)
			{
				if (item2 != null)
				{
					hashSet.Add(item2.existingMaterialId);
					hashSet.Add(item2.incomingMaterialId);
					if (item2.operation == AMEMNPCAILJ.Fuse)
					{
						hashSet.Add(item2.resultMaterialId);
					}
				}
			}
		}
		if (!GNIKALNPLIE(OEGKGAFFDKL, list, dictionary, hashSet, out var FKIACENIBCI) || !GNIKALNPLIE(AELCNKBMPLD, list, dictionary, hashSet, out var FKIACENIBCI2))
		{
			return false;
		}
		int FKIACENIBCI3 = 0;
		if (PBDLEPADONJ.NFMDBPDBAAG == AMEMNPCAILJ.Fuse && !GNIKALNPLIE(PBDLEPADONJ.KMJFHKHIHJC, list, dictionary, hashSet, out FKIACENIBCI3))
		{
			return false;
		}
		List<GroundAlignedGridInteractionRule> list2 = new List<GroundAlignedGridInteractionRule>();
		if (interactionRules != null)
		{
			foreach (GroundAlignedGridInteractionRule item3 in interactionRules)
			{
				if (item3 == null || !dictionary.TryGetValue(item3.existingMaterialId, out var value) || !dictionary.TryGetValue(item3.incomingMaterialId, out var value2))
				{
					list2.Add(item3);
					continue;
				}
				bool num = value == OEGKGAFFDKL && value2 == AELCNKBMPLD;
				bool flag = value == AELCNKBMPLD && value2 == OEGKGAFFDKL;
				if (!num && !flag)
				{
					list2.Add(item3);
				}
				else if (!CMKAEFKEFEN)
				{
					if (item3.matchBothOrders)
					{
						list2.Add(new GroundAlignedGridInteractionRule
						{
							existingMaterialId = FKIACENIBCI2,
							incomingMaterialId = FKIACENIBCI,
							matchBothOrders = false,
							operation = item3.operation,
							resultMaterialId = item3.resultMaterialId
						});
					}
					else if (flag)
					{
						list2.Add(item3);
					}
				}
			}
		}
		if (list2.Count >= 64)
		{
			Debug.LogWarning("[DarKovEffect] Interaction rules exceed the 64-rule budget.");
			return false;
		}
		list2.Add(new GroundAlignedGridInteractionRule
		{
			existingMaterialId = FKIACENIBCI,
			incomingMaterialId = FKIACENIBCI2,
			matchBothOrders = CMKAEFKEFEN,
			operation = PBDLEPADONJ.NFMDBPDBAAG,
			resultMaterialId = FKIACENIBCI3
		});
		OCBBFPGPPEP.materialBindings = list;
		OCBBFPGPPEP.interactionRules = list2;
		return true;
	}

	private bool KGLLNPADKPJ(Material ACCGGGPIHAM, Material FMDHHEJLPML, KEFPHGGFJKE KJHBGFCCFCE, KEFPHGGFJKE OIFIACEEPBO)
	{
		if (KJHBGFCCFCE.ECEOPHMNMBO(OIFIACEEPBO))
		{
			if (KJHBGFCCFCE.NFMDBPDBAAG == AMEMNPCAILJ.Cancel)
			{
				return JOLHNFBIIEM(ACCGGGPIHAM, FMDHHEJLPML);
			}
			if (KJHBGFCCFCE.NFMDBPDBAAG == AMEMNPCAILJ.Fuse)
			{
				return PGPFEDKJNGL(ACCGGGPIHAM, FMDHHEJLPML, KJHBGFCCFCE.KMJFHKHIHJC);
			}
			return MOPDHCCOOPP(ACCGGGPIHAM, FMDHHEJLPML, KJHBGFCCFCE, CMKAEFKEFEN: true);
		}
		if (KJHBGFCCFCE.NFMDBPDBAAG == AMEMNPCAILJ.ExistingWins && OIFIACEEPBO.NFMDBPDBAAG == AMEMNPCAILJ.IncomingWins)
		{
			return IPNHOMGJMHE(ACCGGGPIHAM, FMDHHEJLPML);
		}
		if (KJHBGFCCFCE.NFMDBPDBAAG == AMEMNPCAILJ.IncomingWins && OIFIACEEPBO.NFMDBPDBAAG == AMEMNPCAILJ.ExistingWins)
		{
			return IPNHOMGJMHE(FMDHHEJLPML, ACCGGGPIHAM);
		}
		if (MOPDHCCOOPP(ACCGGGPIHAM, FMDHHEJLPML, KJHBGFCCFCE, CMKAEFKEFEN: false))
		{
			return MOPDHCCOOPP(FMDHHEJLPML, ACCGGGPIHAM, OIFIACEEPBO, CMKAEFKEFEN: false);
		}
		return false;
	}

	public bool PFMOICJIOCH(int PPDAEEAFCEN, bool CDIIGGJBEFF = true)
	{
		if (OCBBFPGPPEP != null)
		{
			return OCBBFPGPPEP.CMABKJFFPNM(PPDAEEAFCEN, CDIIGGJBEFF);
		}
		return false;
	}

	public bool DBDAFNGCGKE(int PPDAEEAFCEN, Vector3 OPADFCOKLIM, float KKLLNAOJDIL, uint IHADGKONDPK, bool CDIIGGJBEFF = true, bool OKDABHFINID = false)
	{
		if (OCBBFPGPPEP == null)
		{
			Debug.LogWarning("[DarKovEffect] Cannot create a ground Circle before initialization.");
			return false;
		}
		return DBDAFNGCGKE(PPDAEEAFCEN, OPADFCOKLIM, KKLLNAOJDIL, NMAFFHBHEIN(IHADGKONDPK), CDIIGGJBEFF, OKDABHFINID);
	}

	public bool FJMMEHPFKAI(Vector3 ANGOFDGKFAF, float PDALIMMJEJG, float NELLDIAGKLO, out float KLCPEBDGJAM, out Vector3 EDMLKCMJGCP)
	{
		KLCPEBDGJAM = 0f;
		EDMLKCMJGCP = Vector3.up;
		if (OCBBFPGPPEP != null)
		{
			return OCBBFPGPPEP.FJMMEHPFKAI(ANGOFDGKFAF, PDALIMMJEJG, NELLDIAGKLO, out KLCPEBDGJAM, out EDMLKCMJGCP);
		}
		return false;
	}

	private void ABDIJCKEDBA()
	{
		if (OCBBFPGPPEP == null || OCBBFPGPPEP.projectionMode == NNKMACOLLNF.BakedHeightfield)
		{
			return;
		}
		if (KJBODAKPPFE)
		{
			KJBODAKPPFE = false;
			if (OCBBFPGPPEP.LOJBBDHOPDA > 0)
			{
				OCBBFPGPPEP.PMIHLADCFDC();
			}
		}
		uint num = DMAIBPDOCDD.LPBPEDFIDJJ?.OJKLFJCIMBC ?? 0;
		if (JBCCNNIDENK != num)
		{
			JBCCNNIDENK = num;
			KJBODAKPPFE = true;
		}
	}

	public void NALMLFBHNBK(JBFDAJKEGCI OEHBJHOIKDN)
	{
		if (MNPBBBNDFCA.Contains(OEHBJHOIKDN))
		{
			if (OEHBJHOIKDN.EDPOGPNNNLI == null)
			{
				BMPEEOGNBIB.Add(OEHBJHOIKDN);
			}
			else if (!OEHBJHOIKDN.IMLCFJJHCGA())
			{
				BMPEEOGNBIB.Add(OEHBJHOIKDN);
			}
		}
	}

	public bool DBDAFNGCGKE(GroundAlignedGridCircleData LJCDACMECBD, Material GBHHJDCNCLH, bool CDIIGGJBEFF = true)
	{
		if (OCBBFPGPPEP == null)
		{
			Debug.LogWarning("[DarKovEffect] Cannot create a ground Circle before initialization.");
			return false;
		}
		return OCBBFPGPPEP.AOEMLHGABBE(LJCDACMECBD, GBHHJDCNCLH, CDIIGGJBEFF);
	}

	private void LLEGLMCDKLG()
	{
		LPLIEFFKPKM++;
		if (OCBBFPGPPEP != null)
		{
			OCBBFPGPPEP.NIJCKENBIHJ();
			OCBBFPGPPEP.gameObject.SetActive(value: false);
			OCBBFPGPPEP.MBCAJNHFMHM();
			UnityEngine.Object.Destroy(OCBBFPGPPEP.gameObject);
		}
		OCBBFPGPPEP = null;
		JBCCNNIDENK = 0u;
		KJBODAKPPFE = false;
		if (OEOFBKGKEBK != null && !string.IsNullOrEmpty(ILEKHFBHOOA))
		{
			OEOFBKGKEBK.DEAGFOOGAHP(ILEKHFBHOOA);
		}
		OEOFBKGKEBK = null;
		ILEKHFBHOOA = null;
		AAPHFKFJBBH = false;
		foreach (IPAJJLONPPL value in AOPKGKOGKAC.Values)
		{
			DMAIBPDOCDD.OMONKOHHOCG.DEAGFOOGAHP(value.LPKNPCOLKDJ);
		}
		AOPKGKOGKAC.Clear();
	}

	public bool DBDAFNGCGKE(int PPDAEEAFCEN, Vector3 OPADFCOKLIM, float KKLLNAOJDIL, Material GBHHJDCNCLH, bool CDIIGGJBEFF = true, bool OKDABHFINID = false)
	{
		GroundAlignedGridCircleData lJCDACMECBD = new GroundAlignedGridCircleData(PPDAEEAFCEN, new Vector2(OPADFCOKLIM.x, OPADFCOKLIM.z), KKLLNAOJDIL, 0, OKDABHFINID, OPADFCOKLIM.y);
		lJCDACMECBD.hasProjectionHeight = true;
		lJCDACMECBD.projectionWorldY = OPADFCOKLIM.y;
		return DBDAFNGCGKE(lJCDACMECBD, GBHHJDCNCLH, CDIIGGJBEFF);
	}

	private void KDHCIIKGEIK()
	{
		LLEGLMCDKLG();
		DarKovGameRoot ins = DarKovGameRoot.Ins;
		if (ins == null || ins.EffectRoot == null)
		{
			Debug.LogError("[DarKovEffect] Cannot initialize ground effects without the effect root.");
			return;
		}
		GameObject gameObject = new GameObject("DK_GroundEffects");
		gameObject.SetActive(value: false);
		gameObject.transform.SetParent(ins.EffectRoot.transform, worldPositionStays: false);
		OCBBFPGPPEP = gameObject.AddComponent<GroundAlignedGridEffectController>();
		OCBBFPGPPEP.surfaceSubdivisions = 4;
		OCBBFPGPPEP.fieldSamplingMode = OJHODJFKBGC.WorldSpace;
		OCBBFPGPPEP.projectionMode = NNKMACOLLNF.LegacyCollider;
		OCBBFPGPPEP.useNavMesh = true;
		OCBBFPGPPEP.groundMask = LayerMask.GetMask("Ground");
		OCBBFPGPPEP.expectedHeightTolerance = 1.5f;
		if (!OCBBFPGPPEP.NPDMGKJOMDO())
		{
			Debug.LogError("[DarKovEffect] Ground effect initialization failed.");
			LLEGLMCDKLG();
		}
		else if (!GPFBHNGCDMD())
		{
			LLEGLMCDKLG();
		}
		else
		{
			gameObject.SetActive(value: true);
		}
	}

	public override void HFDIIEGCJFF()
	{
		LLEGLMCDKLG();
		OLKCLBBIMOA();
	}

	private Material NMAFFHBHEIN(uint IHADGKONDPK)
	{
		if (AOPKGKOGKAC.TryGetValue(IHADGKONDPK, out var value))
		{
			return value.IEDCOHHHLFK;
		}
		FMDHBBHPNCD dataById = LKPKEOCIFAI.KHLABEMHJGP.GetDataById(IHADGKONDPK);
		if (dataById == null || string.IsNullOrEmpty(dataById.FBIPKLDHDGD))
		{
			return null;
		}
		string text = Singleton<JIHMNDGPNMF>.Instance.HPDMLGGGKNB(dataById.FBIPKLDHDGD);
		Material material = DMAIBPDOCDD.OMONKOHHOCG.EOOJPPCBNLE<Material>(text);
		AOPKGKOGKAC.set_Item(IHADGKONDPK, new IPAJJLONPPL
		{
			LPKNPCOLKDJ = text,
			IEDCOHHHLFK = material
		});
		return material;
	}

	public bool IPNHOMGJMHE(Material EGJOAKNJCJF, Material FAGMGGJEEDO)
	{
		if (OCBBFPGPPEP != null)
		{
			return OCBBFPGPPEP.IPNHOMGJMHE(EGJOAKNJCJF, FAGMGGJEEDO);
		}
		return false;
	}

	public bool PGPFEDKJNGL(Material ACCGGGPIHAM, Material FMDHHEJLPML, Material PLDNADKNAIA)
	{
		return MOPDHCCOOPP(ACCGGGPIHAM, FMDHHEJLPML, new KEFPHGGFJKE
		{
			NFMDBPDBAAG = AMEMNPCAILJ.Fuse,
			KMJFHKHIHJC = PLDNADKNAIA
		}, CMKAEFKEFEN: true);
	}

	private void LOLFBAAGJCI()
	{
		if (AAPHFKFJBBH || OCBBFPGPPEP == null)
		{
			return;
		}
		AAPHFKFJBBH = true;
		GroundAlignedGridEffectController oCBBFPGPPEP = OCBBFPGPPEP;
		JDLIKLIDHNC jDLIKLIDHNC = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as JDLIKLIDHNC;
		string text = null;
		try
		{
			if (jDLIKLIDHNC == null || jDLIKLIDHNC.FCPKPJJDJLD == null)
			{
				throw new InvalidOperationException("Darkov Scene identity is unavailable at LoadingFinish.");
			}
			text = NNGKAHNNNLD.BGLAGFPJCIB(jDLIKLIDHNC.FCPKPJJDJLD.DMMMCJNEBOB);
			oCBBFPGPPEP.OMMBABBBMMM(text);
			LJBLBCCENIP lJBLBCCENIP = DMAIBPDOCDD.OMONKOHHOCG;
			if (lJBLBCCENIP == null)
			{
				throw new InvalidOperationException("Darkov asset owner is unavailable.");
			}
			string text2 = NNGKAHNNNLD.BELCOBHJFPH(text);
			if (!Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(text2))
			{
				oCBBFPGPPEP.ENNKONBDFGI(text);
				return;
			}
			OEOFBKGKEBK = lJBLBCCENIP;
			ILEKHFBHOOA = text2;
			TextAsset textAsset = lJBLBCCENIP.EOOJPPCBNLE<TextAsset>(text2);
			if (textAsset == null)
			{
				throw new InvalidOperationException("Heightfield catalogue entry could not be loaded.");
			}
			if ((object)oCBBFPGPPEP != OCBBFPGPPEP || jDLIKLIDHNC != Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB)
			{
				throw new InvalidOperationException("Darkov Scene changed during heightfield load.");
			}
			oCBBFPGPPEP.MEBHAEJLDOA(textAsset.bytes, text);
		}
		catch (Exception ex)
		{
			if (text != null)
			{
				oCBBFPGPPEP.CHHGLPBJBLB(text, ex.Message);
			}
			else
			{
				oCBBFPGPPEP.LIHKOEBAGJD(ex.Message);
			}
		}
	}

	public void NALMLFBHNBK(HDPNPLCJOLL BKAAJALFCPE)
	{
		if (BKAAJALFCPE.OJBADDCFKGM != null)
		{
			NALMLFBHNBK(BKAAJALFCPE.OJBADDCFKGM);
		}
	}

	private void OLKCLBBIMOA()
	{
		BIDAOKJLHHC.Clear();
		MNPBBBNDFCA.Clear();
		JKPILMFPAPK.Clear();
		BMPEEOGNBIB.Clear();
		BGPBHLNMGEL = 0u;
	}

	public HDPNPLCJOLL PADJHECFOCO(OCPKMAPNEAI EFKLPICPEEE)
	{
		HDPNPLCJOLL result = default;
		if (string.IsNullOrEmpty(EFKLPICPEEE.LJOKKHADJFE))
		{
			return result;
		}
		if (EFKLPICPEEE.BHKAODMKAHP)
		{
			Transform transform = DMAIBPDOCDD.GOCAFCKIFMO?.MEDCNDBNIPD;
			if (transform == null)
			{
				return result;
			}
			EFKLPICPEEE.GFNPAGLLMBF = transform;
			EFKLPICPEEE.MLFEHHBOKDK = null;
			EFKLPICPEEE.OPADFCOKLIM = transform.position;
			EFKLPICPEEE.LLKOLAIIBDB = transform.rotation;
			EFKLPICPEEE.NLEPJEHDPIN = transform.lossyScale;
		}
		JBFDAJKEGCI jBFDAJKEGCI = IDOCLMMMDFD(EFKLPICPEEE.LJOKKHADJFE);
		if (jBFDAJKEGCI == null)
		{
			return result;
		}
		jBFDAJKEGCI.PADJHECFOCO(EFKLPICPEEE);
		result.FEFCMDCNIAL(jBFDAJKEGCI.DECAHODEMEC, EFKLPICPEEE.NDJODELPCEN, jBFDAJKEGCI);
		return result;
	}

	public void OFCHJEBIIKP(uint IHCHOJFOAAJ, bool MMBHNNOPFIP = true)
	{
		if (!JKPILMFPAPK.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return;
		}
		if (MMBHNNOPFIP)
		{
			if (!value.IMLCFJJHCGA())
			{
				BMPEEOGNBIB.Add(value);
			}
		}
		else
		{
			value.OFCHJEBIIKP();
		}
	}

	private static bool GNIKALNPLIE(Material GBHHJDCNCLH, List<GroundAlignedGridMaterialBinding> JFECKPKINIC, Dictionary<int, Material> BHHLLFMBDMB, HashSet<int> CIAKONAGHKJ, out int FKIACENIBCI)
	{
		bool flag = false;
		FKIACENIBCI = 0;
		foreach (KeyValuePair<int, Material> item in BHHLLFMBDMB)
		{
			if (!(item.Value != GBHHJDCNCLH) && (!flag || item.Key < FKIACENIBCI))
			{
				FKIACENIBCI = item.Key;
				flag = true;
			}
		}
		if (flag)
		{
			return true;
		}
		while (CIAKONAGHKJ.Contains(FKIACENIBCI))
		{
			if (FKIACENIBCI == int.MaxValue)
			{
				Debug.LogWarning("[DarKovEffect] No available ground Material ID.");
				return false;
			}
			FKIACENIBCI++;
		}
		CIAKONAGHKJ.Add(FKIACENIBCI);
		BHHLLFMBDMB.Add(FKIACENIBCI, GBHHJDCNCLH);
		JFECKPKINIC.Add(new GroundAlignedGridMaterialBinding
		{
			materialId = FKIACENIBCI,
			material = GBHHJDCNCLH
		});
		return true;
	}

	public override void BIAFEHHDHEF()
	{
		OLKCLBBIMOA();
		KDHCIIKGEIK();
	}

	private bool GPFBHNGCDMD()
	{
		JEHKGONBNID jEHKGONBNID = PMOPOAMOAHO.KKEFBKJAOGA<JEHKGONBNID>();
		if (jEHKGONBNID == null)
		{
			Debug.LogError("[DarKovEffect] Cannot initialize ground rules without the elemental grid system.");
			return false;
		}
		LKPKEOCIFAI.KHLABEMHJGP.ForcePreLoadAll();
		List<FMDHBBHPNCD> list = LKPKEOCIFAI.KHLABEMHJGP.GetList();
		Dictionary<uint, Material> dictionary = new Dictionary<uint, Material>(list.Count);
		List<Material> list2 = new List<Material>();
		Dictionary<Material, Dictionary<Material, KEFPHGGFJKE>> dictionary2 = new Dictionary<Material, Dictionary<Material, KEFPHGGFJKE>>();
		foreach (FMDHBBHPNCD item in list)
		{
			Material material = NMAFFHBHEIN(item.BJHIGAPDGBP);
			if (material == null)
			{
				if (!string.IsNullOrEmpty(item.FBIPKLDHDGD))
				{
					Debug.LogWarning("[DarKovEffect] Ground Material is unavailable for cell ID=" + item.BJHIGAPDGBP + ".");
				}
				continue;
			}
			dictionary.set_Item(item.BJHIGAPDGBP, material);
			if (!dictionary2.ContainsKey(material))
			{
				list2.Add(material);
				dictionary2.Add(material, new Dictionary<Material, KEFPHGGFJKE>());
			}
		}
		foreach (FMDHBBHPNCD item2 in list)
		{
			if (!dictionary.TryGetValue(item2.BJHIGAPDGBP, out var value))
			{
				continue;
			}
			foreach (FMDHBBHPNCD item3 in list)
			{
				if (!dictionary.TryGetValue(item3.BJHIGAPDGBP, out var value2))
				{
					continue;
				}
				if (!ECLHDBEBOGO(jEHKGONBNID, item2.BJHIGAPDGBP, item3.BJHIGAPDGBP, dictionary, out var PBDLEPADONJ))
				{
					return false;
				}
				if (value == value2)
				{
					if (PBDLEPADONJ.NFMDBPDBAAG == AMEMNPCAILJ.Cancel || PBDLEPADONJ.NFMDBPDBAAG == AMEMNPCAILJ.Fuse)
					{
						Debug.LogError("[DarKovEffect] Ground reactions require distinct Materials, cell IDs=" + item2.BJHIGAPDGBP + "," + item3.BJHIGAPDGBP + ".");
						return false;
					}
					continue;
				}
				Dictionary<Material, KEFPHGGFJKE> dictionary3 = dictionary2.get_Item(value);
				if (dictionary3.TryGetValue(value2, out var value3) && !value3.ECEOPHMNMBO(PBDLEPADONJ))
				{
					Debug.LogError("[DarKovEffect] Conflicting ground rules for shared Materials, cell IDs=" + item2.BJHIGAPDGBP + "," + item3.BJHIGAPDGBP + ", Materials=" + value.name + "," + value2.name + ".");
					return false;
				}
				dictionary3.set_Item(value2, PBDLEPADONJ);
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			for (int j = i + 1; j < list2.Count; j++)
			{
				Material material2 = list2.get_Item(i);
				Material material3 = list2.get_Item(j);
				if (!KGLLNPADKPJ(material2, material3, dictionary2.get_Item(material2).get_Item(material3), dictionary2.get_Item(material3).get_Item(material2)))
				{
					Debug.LogError("[DarKovEffect] Failed to register ground rules for Materials=" + material2.name + "," + material3.name + ".");
					return false;
				}
			}
		}
		return true;
	}

	public bool JOLHNFBIIEM(Material ACCGGGPIHAM, Material FMDHHEJLPML)
	{
		if (OCBBFPGPPEP != null)
		{
			return OCBBFPGPPEP.JOLHNFBIIEM(ACCGGGPIHAM, FMDHHEJLPML);
		}
		return false;
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		ABDIJCKEDBA();
		foreach (JBFDAJKEGCI item in MNPBBBNDFCA)
		{
			item.Update(PHLIBECGKMO);
		}
		if (BMPEEOGNBIB.Count <= 0)
		{
			return;
		}
		foreach (JBFDAJKEGCI item2 in BMPEEOGNBIB)
		{
			ABMBEAOGANE(item2);
		}
		BMPEEOGNBIB.Clear();
	}

	private void ABMBEAOGANE(JBFDAJKEGCI OEHBJHOIKDN)
	{
		if (!MNPBBBNDFCA.Remove(OEHBJHOIKDN))
		{
			return;
		}
		JKPILMFPAPK.Remove(OEHBJHOIKDN.DECAHODEMEC);
		bool flag = OEHBJHOIKDN.EDPOGPNNNLI != null;
		OEHBJHOIKDN.GBCNPCHKCBF();
		if (flag)
		{
			if (!BIDAOKJLHHC.TryGetValue(OEHBJHOIKDN.LPKNPCOLKDJ, out var value))
			{
				value = new Queue<JBFDAJKEGCI>(8);
				BIDAOKJLHHC.Add(OEHBJHOIKDN.LPKNPCOLKDJ, value);
			}
			int fIABGPANOFH = NOPECNBKLGJ.IMEHFOJFKKB.FIABGPANOFH;
			if (fIABGPANOFH > 0 && value.Count >= fIABGPANOFH)
			{
				UnityEngine.Object.Destroy(OEHBJHOIKDN.EDPOGPNNNLI);
				return;
			}
			OEHBJHOIKDN.EDPOGPNNNLI.transform.SetParent(DarKovGameRoot.Ins.PoolRoot.transform);
			OEHBJHOIKDN.EDPOGPNNNLI.SetActive(value: false);
			value.Enqueue(OEHBJHOIKDN);
		}
	}

	private static bool ECLHDBEBOGO(JEHKGONBNID HLIPHBIPNJE, uint IAHMCDJIAFA, uint ANFGNFAIFIK, Dictionary<uint, Material> FDOBFDLJKFN, out KEFPHGGFJKE PBDLEPADONJ)
	{
		PBDLEPADONJ = default;
		if (!HLIPHBIPNJE.JIGEFDGGFDD(IAHMCDJIAFA, ANFGNFAIFIK, out var PBDLEPADONJ2))
		{
			Debug.LogError("[DarKovEffect] Cannot resolve ground rule for cell IDs=" + IAHMCDJIAFA + "," + ANFGNFAIFIK + ".");
			return false;
		}
		switch (PBDLEPADONJ2.NLCEOGLCJCH)
		{
		case JEHKGONBNID.KFKAKPKKOKM.ExistingWins:
			PBDLEPADONJ.NFMDBPDBAAG = AMEMNPCAILJ.ExistingWins;
			break;
		case JEHKGONBNID.KFKAKPKKOKM.IncomingWins:
			PBDLEPADONJ.NFMDBPDBAAG = AMEMNPCAILJ.IncomingWins;
			break;
		case JEHKGONBNID.KFKAKPKKOKM.Cancellation:
			PBDLEPADONJ.NFMDBPDBAAG = AMEMNPCAILJ.Cancel;
			break;
		case JEHKGONBNID.KFKAKPKKOKM.Fusion:
			PBDLEPADONJ.NFMDBPDBAAG = AMEMNPCAILJ.Fuse;
			if (!FDOBFDLJKFN.TryGetValue(PBDLEPADONJ2.LJINBKAIEPB, out PBDLEPADONJ.KMJFHKHIHJC))
			{
				Debug.LogError("[DarKovEffect] Missing fusion result Material for cell ID=" + PBDLEPADONJ2.LJINBKAIEPB + ".");
				return false;
			}
			break;
		default:
			return false;
		}
		return true;
	}

	public override void DMACILDKJIL()
	{
		if (OCBBFPGPPEP != null)
		{
			if (OCBBFPGPPEP.projectionMode == NNKMACOLLNF.BakedHeightfield)
			{
				LOLFBAAGJCI();
			}
			else
			{
				OCBBFPGPPEP.PMIHLADCFDC();
			}
		}
	}

	public void PMMMLALIGJK(Vector3 CDDENBGIPKG, Vector3 MAFGBGEHLBJ)
	{
		uint num = 0u;
		PKCNNECNDJB dataById = LKPKEOCIFAI.PKELGAAHMLA.GetDataById(num, ignoreEmpty: true);
		if (dataById != null)
		{
			uint num2 = dataById.LPMJINJEHIA;
			if (num2 != 0)
			{
				OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(num2);
				eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Gameplay;
				eFKLPICPEEE.OPADFCOKLIM = CDDENBGIPKG;
				eFKLPICPEEE.LLKOLAIIBDB = MAFGBGEHLBJ.CCFDLODIKPD();
				DMAIBPDOCDD.DFEEPCCOFGG.PADJHECFOCO(eFKLPICPEEE);
			}
		}
	}

	private uint BLPHMPLFDJN()
	{
		BGPBHLNMGEL++;
		return BGPBHLNMGEL;
	}

	private JBFDAJKEGCI IDOCLMMMDFD(string LJOKKHADJFE)
	{
		try
		{
			if (!BIDAOKJLHHC.TryGetValue(LJOKKHADJFE, out var value))
			{
				value = new Queue<JBFDAJKEGCI>(8);
				BIDAOKJLHHC.Add(LJOKKHADJFE, value);
			}
			JBFDAJKEGCI jBFDAJKEGCI = null;
			while (value.Count > 0)
			{
				JBFDAJKEGCI jBFDAJKEGCI2 = value.Dequeue();
				if (jBFDAJKEGCI2 != null && jBFDAJKEGCI2.EDPOGPNNNLI != null)
				{
					jBFDAJKEGCI = jBFDAJKEGCI2;
					break;
				}
			}
			if (jBFDAJKEGCI == null || jBFDAJKEGCI.EDPOGPNNNLI == null)
			{
				GameObject gameObject = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(LJOKKHADJFE, DarKovGameRoot.Ins.EffectRoot.transform);
				if (gameObject == null)
				{
					return null;
				}
				jBFDAJKEGCI = new JBFDAJKEGCI();
				jBFDAJKEGCI.FEFCMDCNIAL(LJOKKHADJFE, gameObject);
			}
			else
			{
				jBFDAJKEGCI.EDPOGPNNNLI.transform.SetParent(DarKovGameRoot.Ins.EffectRoot.transform);
			}
			jBFDAJKEGCI.EDPOGPNNNLI.SetActive(value: true);
			jBFDAJKEGCI.ENFDHFMONIK(BLPHMPLFDJN());
			MNPBBBNDFCA.Add(jBFDAJKEGCI);
			JKPILMFPAPK.Add(jBFDAJKEGCI.DECAHODEMEC, jBFDAJKEGCI);
			return jBFDAJKEGCI;
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			return null;
		}
	}
}
