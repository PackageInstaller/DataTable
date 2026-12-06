using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class KBAAOFFKDDI
{
	private class PBLBKNMJLKO
	{
		public PMGFNCDEIDC DOOKDDOEPED;

		public float JENINBJEJBA;

		public PBLBKNMJLKO()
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

	[CompilerGenerated]
	private sealed class FHBCFKFNKAD<T> where T : PMGFNCDEIDC, new()
	{
		public T panel;

		public FHBCFKFNKAD()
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

		internal void LLGCNELIEGP(GameObject go)
		{
			panel.GDCNKNLNPAN(go);
		}
	}

	private const int CDJNMDKENLK = 3;

	private const float GKEDGKFOMJD = 10f;

	private const int BNDNFDKBFFK = 6;

	private const float LALBJLDCBML = 3f;

	private Transform[] KKOMPLKMGML;

	private Stack<BDFKKLCPFGI> KNCFGJMPHEP = new Stack<BDFKKLCPFGI>(4);

	private Dictionary<int, PMGFNCDEIDC> BIAHANEFDPN = new Dictionary<int, PMGFNCDEIDC>(4);

	private Dictionary<int, GameObject> FMJNMALIFHA = new Dictionary<int, GameObject>(4);

	private Dictionary<int, UnityEngine.Object> GHHNELELKPB = new Dictionary<int, UnityEngine.Object>();

	private Dictionary<int, int> GKCHJFHFBMH = new Dictionary<int, int>(4);

	private Dictionary<int, float> NOGAMGPBGKL = new Dictionary<int, float>(2);

	private Dictionary<int, PBLBKNMJLKO> GNNHNEFKHPI = new Dictionary<int, PBLBKNMJLKO>(2);

	private readonly List<int> KFBNNPMAJDK = new List<int>(2);

	private readonly List<int> BFHHJPCCAIH = new List<int>(2);

	private List<PMGFNCDEIDC> PFDBJALBNDP = new List<PMGFNCDEIDC>(8);

	private Dictionary<int, IEGBLOGADNI> IJLJHCLBMBE = new Dictionary<int, IEGBLOGADNI>(2);

	private Transform DINDAOHBCBO
	{
		get
		{
			Transform[] kKOMPLKMGML = KKOMPLKMGML;
			if (kKOMPLKMGML == null)
			{
				return null;
			}
			return kKOMPLKMGML[0];
		}
	}

	private Transform EIPPLDEACFH
	{
		get
		{
			Transform[] kKOMPLKMGML = KKOMPLKMGML;
			if (kKOMPLKMGML == null)
			{
				return null;
			}
			return kKOMPLKMGML[1];
		}
	}

	private Transform JOFDHBDFLND
	{
		get
		{
			Transform[] kKOMPLKMGML = KKOMPLKMGML;
			if (kKOMPLKMGML == null)
			{
				return null;
			}
			return kKOMPLKMGML[2];
		}
	}

	private void PJGMKAFCLOO(int ONMOPBIIKHF, PMGFNCDEIDC DOOKDDOEPED)
	{
		if (DOOKDDOEPED.MFAEDABLJDB != null && DINDAOHBCBO != null)
		{
			DOOKDDOEPED.MFAEDABLJDB.transform.SetParent(DINDAOHBCBO);
		}
		DOOKDDOEPED.BGEOHDGJPOC();
		IHPEOMLHLPD(ONMOPBIIKHF);
	}

	private void DILFIIJMAIM()
	{
		foreach (IEGBLOGADNI value in IJLJHCLBMBE.Values)
		{
			value.JFMPBAPKJHD(DINDAOHBCBO, JOFDHBDFLND);
		}
	}

	public List<PMGFNCDEIDC> PLIJPGBLGFH()
	{
		PFDBJALBNDP.Clear();
		foreach (BDFKKLCPFGI item2 in KNCFGJMPHEP)
		{
			PMGFNCDEIDC item = BIAHANEFDPN.get_Item(item2.EMJFPDEDCPB);
			if (!PFDBJALBNDP.Contains(item))
			{
				PFDBJALBNDP.Add(item);
			}
		}
		return PFDBJALBNDP;
	}

	private void IHPEOMLHLPD(int ONMOPBIIKHF)
	{
		if (FMJNMALIFHA.ContainsKey(ONMOPBIIKHF))
		{
			if (BIAHANEFDPN.Count < 3)
			{
				NOGAMGPBGKL.set_Item(ONMOPBIIKHF, 10f);
			}
			else if (BIAHANEFDPN.Count < 6)
			{
				NOGAMGPBGKL.set_Item(ONMOPBIIKHF, 3f);
			}
			else
			{
				BKEADAEKPJE(ONMOPBIIKHF);
			}
		}
	}

	public void ONOINKGCHKO(int PAPJDGEPNMB)
	{
		if (IJLJHCLBMBE.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value.NIJCKENBIHJ();
		}
	}

	public T OLJLPGOFMEE<T>(int ONMOPBIIKHF) where T : PMGFNCDEIDC, new()
	{
		return LAGJDLBLPCL<T>(ONMOPBIIKHF, DINDAOHBCBO);
	}

	public PMGFNCDEIDC JIEKJGNMANP(BDFKKLCPFGI DMLAAAJAFLL, params BEIDPJAJEAF[] EGDBNFCGDDA)
	{
		PMGFNCDEIDC pMGFNCDEIDC = null;
		if (KNCFGJMPHEP.Count > 0)
		{
			BDFKKLCPFGI bDFKKLCPFGI = KNCFGJMPHEP.Peek();
			if (bDFKKLCPFGI == DMLAAAJAFLL)
			{
				KNCFGJMPHEP.BPHECINOEEH(DMLAAAJAFLL);
				JLJCAKIJDGN(DMLAAAJAFLL.EMJFPDEDCPB);
				if (KNCFGJMPHEP.Count > 0)
				{
					BDFKKLCPFGI bDFKKLCPFGI2 = KNCFGJMPHEP.Peek();
					bDFKKLCPFGI2.LKOLLIOIEBI();
					int key = bDFKKLCPFGI2.EMJFPDEDCPB;
					pMGFNCDEIDC = BIAHANEFDPN.get_Item(key);
					pMGFNCDEIDC.CNOJEBGJKCK(bDFKKLCPFGI2);
					pMGFNCDEIDC.KOEBHNEGABE();
				}
			}
			else
			{
				if (KNCFGJMPHEP.Contains(DMLAAAJAFLL))
				{
					KNCFGJMPHEP.BPHECINOEEH(DMLAAAJAFLL);
				}
				pMGFNCDEIDC = BIAHANEFDPN.get_Item(bDFKKLCPFGI.EMJFPDEDCPB);
			}
		}
		if (EGDBNFCGDDA != null)
		{
			foreach (BEIDPJAJEAF bEIDPJAJEAF in EGDBNFCGDDA)
			{
				if (bEIDPJAJEAF.GPLALFMHHMK(LCFILJKOBKK.Close))
				{
					bEIDPJAJEAF.BCAPDAOGDPO(this);
				}
			}
		}
		return pMGFNCDEIDC;
	}

	public int EMPGEBALEOF()
	{
		return KNCFGJMPHEP.Count;
	}

	public T JLAGCKLLMEN<T>(BDFKKLCPFGI DMLAAAJAFLL, params BEIDPJAJEAF[] EGDBNFCGDDA) where T : PMGFNCDEIDC, new()
	{
		if (!DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out DCILKJOMDEC DADOPOJBBPO))
		{
			return null;
		}
		int num = (int)DADOPOJBBPO;
		if (GNNHNEFKHPI.TryGetValue(num, out var value))
		{
			GNNHNEFKHPI.Remove(num);
			PJGMKAFCLOO(num, value.DOOKDDOEPED);
		}
		PMGFNCDEIDC pMGFNCDEIDC = (BIAHANEFDPN.ContainsKey(num) ? BIAHANEFDPN.get_Item(num) : LAGJDLBLPCL<T>(num, EIPPLDEACFH));
		GKCHJFHFBMH.get_Item(num)++;
		KNCFGJMPHEP.Push(DMLAAAJAFLL);
		if (pMGFNCDEIDC.MFAEDABLJDB != null)
		{
			pMGFNCDEIDC.MFAEDABLJDB.transform.SetParent(DINDAOHBCBO);
			pMGFNCDEIDC.MFAEDABLJDB.transform.SetParent(EIPPLDEACFH);
		}
		pMGFNCDEIDC.MPCNKJNKGOL(DMLAAAJAFLL);
		pMGFNCDEIDC.FJCKNDEFDKB(LAPECPONGPF: true);
		if (EGDBNFCGDDA == null || EGDBNFCGDDA.Length == 0)
		{
			EGDBNFCGDDA = new BEIDPJAJEAF[1] { LPBBILDDIFL.ELNFPMPLNOK() };
		}
		BEIDPJAJEAF[] array = EGDBNFCGDDA;
		foreach (BEIDPJAJEAF bEIDPJAJEAF in array)
		{
			if (bEIDPJAJEAF.GPLALFMHHMK(LCFILJKOBKK.Open))
			{
				bEIDPJAJEAF.BCAPDAOGDPO(this);
			}
		}
		return pMGFNCDEIDC as T;
	}

	private async void IKGGFJMHGOA(int ONMOPBIIKHF, string JOKHGFMKLHL, Transform IIHMKDNGOAA, PMGFNCDEIDC AGFOOEIJDHF, Action<GameObject> JJKNCOLEFOO)
	{
		string path = "Assets/_UI/" + JOKHGFMKLHL;
		GameObject gameObject = await DMAIBPDOCDD.OMONKOHHOCG.GAJCAICABIB<GameObject>(path);
		if (gameObject == null)
		{
			AGFOOEIJDHF?.PJNKLNAFPKI("暗区 UI 资源加载失败 path=" + path);
			return;
		}
		if (AGFOOEIJDHF == null || AGFOOEIJDHF.MKLKIMEMKAM || !BIAHANEFDPN.TryGetValue(ONMOPBIIKHF, out var value) || value != AGFOOEIJDHF)
		{
			DMAIBPDOCDD.OMONKOHHOCG.DEAGFOOGAHP(gameObject);
			return;
		}
		GHHNELELKPB.Add(ONMOPBIIKHF, gameObject);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, IIHMKDNGOAA);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localRotation = Quaternion.identity;
		gameObject2.transform.localScale = Vector3.one;
		RectTransform component = gameObject2.GetComponent<RectTransform>();
		component.anchoredPosition = Vector2.zero;
		component.sizeDelta = Vector2.zero;
		FMJNMALIFHA.Add(ONMOPBIIKHF, gameObject2);
		JJKNCOLEFOO?.Invoke(gameObject2);
	}

	private void BKEADAEKPJE(int ONMOPBIIKHF)
	{
		if (FMJNMALIFHA.TryGetValue(ONMOPBIIKHF, out var value))
		{
			FMJNMALIFHA.Remove(ONMOPBIIKHF);
			UnityEngine.Object.Destroy(value);
			if (GHHNELELKPB.TryGetValue(ONMOPBIIKHF, out var value2))
			{
				GHHNELELKPB.Remove(ONMOPBIIKHF);
				DMAIBPDOCDD.OMONKOHHOCG.DEAGFOOGAHP(value2);
			}
		}
	}

	private PMGFNCDEIDC APKBGFDJANE(int IHCHOJFOAAJ)
	{
		if (BIAHANEFDPN.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}

	public void KMNADPMNPJA(int PAPJDGEPNMB, JJOEEGPJMJH FCMKJABEDAA)
	{
		if (IJLJHCLBMBE.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value.LDLOOKIHCMO(FCMKJABEDAA);
		}
	}

	public void EHDGMGIEECF()
	{
		if (GNNHNEFKHPI.Count > 0)
		{
			foreach (KeyValuePair<int, PBLBKNMJLKO> item in GNNHNEFKHPI)
			{
				if (item.Value.DOOKDDOEPED.MFAEDABLJDB != null && DINDAOHBCBO != null)
				{
					item.Value.DOOKDDOEPED.MFAEDABLJDB.transform.SetParent(DINDAOHBCBO);
				}
				item.Value.DOOKDDOEPED.BGEOHDGJPOC();
				if (FMJNMALIFHA.ContainsKey(item.Key))
				{
					BKEADAEKPJE(item.Key);
				}
			}
			GNNHNEFKHPI.Clear();
		}
		KNCFGJMPHEP.Clear();
		GKCHJFHFBMH.Clear();
		foreach (PMGFNCDEIDC value in BIAHANEFDPN.Values)
		{
			int num = value.EMJFPDEDCPB;
			value.ENGADFKMDHK(KOIOGLNOFPH: true);
			value.BGEOHDGJPOC();
			if (FMJNMALIFHA.ContainsKey(num))
			{
				BKEADAEKPJE(num);
			}
		}
		BIAHANEFDPN.Clear();
		NOGAMGPBGKL.Clear();
		if (FMJNMALIFHA.Count <= 0)
		{
			return;
		}
		BFHHJPCCAIH.Clear();
		foreach (int key in FMJNMALIFHA.Keys)
		{
			BFHHJPCCAIH.Add(key);
		}
		foreach (int item2 in BFHHJPCCAIH)
		{
			BKEADAEKPJE(item2);
		}
	}

	public BDFKKLCPFGI HINLPHDEGLC(DCILKJOMDEC PAPJDGEPNMB)
	{
		foreach (BDFKKLCPFGI item in KNCFGJMPHEP)
		{
			if (item.EMJFPDEDCPB == (int)PAPJDGEPNMB)
			{
				return item;
			}
		}
		return null;
	}

	public PMGFNCDEIDC KGDDFJHHIJE(int ONMOPBIIKHF)
	{
		if (BIAHANEFDPN.ContainsKey(ONMOPBIIKHF))
		{
			return BIAHANEFDPN.get_Item(ONMOPBIIKHF);
		}
		return null;
	}

	public void JFMPBAPKJHD(Transform[] JJDBINEHHEK)
	{
		KKOMPLKMGML = JJDBINEHHEK;
		DINDAOHBCBO.gameObject.SetActive(value: false);
		GOBMNIJEGOB();
		DILFIIJMAIM();
	}

	public void IIBABDMBIPF(int PAPJDGEPNMB, IEGBLOGADNI AAKDAINNPBB)
	{
		IJLJHCLBMBE.Add(PAPJDGEPNMB, AAKDAINNPBB);
	}

	public PMGFNCDEIDC FNOPLAOOAJG(params BEIDPJAJEAF[] EGDBNFCGDDA)
	{
		if (KNCFGJMPHEP.Count == 0)
		{
			return null;
		}
		BDFKKLCPFGI dMLAAAJAFLL = KNCFGJMPHEP.Peek();
		return JIEKJGNMANP(dMLAAAJAFLL, EGDBNFCGDDA);
	}

	private void JLJCAKIJDGN(int ONMOPBIIKHF)
	{
		if (!BIAHANEFDPN.TryGetValue(ONMOPBIIKHF, out var value))
		{
			return;
		}
		value.ENGADFKMDHK();
		GKCHJFHFBMH.get_Item(ONMOPBIIKHF)--;
		if (GKCHJFHFBMH.get_Item(ONMOPBIIKHF) <= 0)
		{
			BIAHANEFDPN.Remove(ONMOPBIIKHF);
			GKCHJFHFBMH.Remove(ONMOPBIIKHF);
			if (value.AKBFDADOGHD > 0f && value.MFAEDABLJDB != null)
			{
				GNNHNEFKHPI.set_Item(ONMOPBIIKHF, new PBLBKNMJLKO
				{
					DOOKDDOEPED = value,
					JENINBJEJBA = value.AKBFDADOGHD
				});
			}
			else
			{
				PJGMKAFCLOO(ONMOPBIIKHF, value);
			}
		}
	}

	private void GOBMNIJEGOB()
	{
		foreach (PMGFNCDEIDC value in BIAHANEFDPN.Values)
		{
			if (!(value.MFAEDABLJDB == null))
			{
				value.MFAEDABLJDB.transform.SetParent(DINDAOHBCBO);
				value.MFAEDABLJDB.transform.localPosition = Vector3.zero;
				value.MFAEDABLJDB.transform.localRotation = Quaternion.identity;
				value.MFAEDABLJDB.transform.localScale = Vector3.one;
				value.KLHFEKGGHDN.anchoredPosition = Vector2.zero;
				value.KLHFEKGGHDN.sizeDelta = Vector2.zero;
			}
		}
		foreach (BDFKKLCPFGI item in KNCFGJMPHEP)
		{
			BIAHANEFDPN.get_Item(item.EMJFPDEDCPB).MFAEDABLJDB?.transform.SetParent(EIPPLDEACFH);
		}
	}

	public void GCOIBHGFMOC()
	{
		EHDGMGIEECF();
		DIHPJEAOOHE();
		foreach (IEGBLOGADNI value in IJLJHCLBMBE.Values)
		{
			value.GCOIBHGFMOC();
		}
		IJLJHCLBMBE.Clear();
		IJLJHCLBMBE = null;
	}

	public PMGFNCDEIDC AODCMHPPFDK(DCILKJOMDEC PAPJDGEPNMB)
	{
		return APKBGFDJANE((int)PAPJDGEPNMB);
	}

	public void DIHPJEAOOHE()
	{
		foreach (IEGBLOGADNI value in IJLJHCLBMBE.Values)
		{
			value.NIJCKENBIHJ();
		}
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (GNNHNEFKHPI.Count > 0)
		{
			KFBNNPMAJDK.Clear();
			foreach (int key in GNNHNEFKHPI.Keys)
			{
				KFBNNPMAJDK.Add(key);
			}
			foreach (int item in KFBNNPMAJDK)
			{
				PBLBKNMJLKO pBLBKNMJLKO = GNNHNEFKHPI.get_Item(item);
				pBLBKNMJLKO.JENINBJEJBA -= PHLIBECGKMO;
				if (pBLBKNMJLKO.JENINBJEJBA <= 0f)
				{
					GNNHNEFKHPI.Remove(item);
					PJGMKAFCLOO(item, pBLBKNMJLKO.DOOKDDOEPED);
				}
			}
		}
		if (NOGAMGPBGKL.Count > 0)
		{
			BFHHJPCCAIH.Clear();
			foreach (int key2 in NOGAMGPBGKL.Keys)
			{
				BFHHJPCCAIH.Add(key2);
			}
			foreach (int item2 in BFHHJPCCAIH)
			{
				NOGAMGPBGKL.set_Item(item2, NOGAMGPBGKL.get_Item(item2) - PHLIBECGKMO);
				if (NOGAMGPBGKL.get_Item(item2) <= 0f)
				{
					NOGAMGPBGKL.Remove(item2);
					BKEADAEKPJE(item2);
				}
			}
		}
		foreach (IEGBLOGADNI value in IJLJHCLBMBE.Values)
		{
			value.LKOLLIOIEBI(PHLIBECGKMO);
		}
	}

	public PMGFNCDEIDC KIFOOENDBJA()
	{
		if (KNCFGJMPHEP.Count == 0)
		{
			return null;
		}
		BDFKKLCPFGI bDFKKLCPFGI = KNCFGJMPHEP.Peek();
		return BIAHANEFDPN.get_Item(bDFKKLCPFGI.EMJFPDEDCPB);
	}

	public PMGFNCDEIDC GNCCMCDODPE()
	{
		int count = KNCFGJMPHEP.Count;
		if (count > 0)
		{
			int key = KNCFGJMPHEP.ToArray()[count - 1].EMJFPDEDCPB;
			return BIAHANEFDPN.get_Item(key);
		}
		return null;
	}

	private T LAGJDLBLPCL<T>(int ONMOPBIIKHF, Transform IIHMKDNGOAA) where T : PMGFNCDEIDC, new()
	{
		FHBCFKFNKAD<T> CS_0024_003C_003E8__locals8 = new FHBCFKFNKAD<T>();
		if (IIHMKDNGOAA == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("面板挂载节点为空，请注意节点初始化！");
		}
		CS_0024_003C_003E8__locals8.panel = new T();
		CS_0024_003C_003E8__locals8.panel.LPGHBBNLIFA();
		if (FMJNMALIFHA.ContainsKey(ONMOPBIIKHF))
		{
			if (NOGAMGPBGKL.ContainsKey(ONMOPBIIKHF))
			{
				NOGAMGPBGKL.Remove(ONMOPBIIKHF);
			}
			CS_0024_003C_003E8__locals8.panel.GDCNKNLNPAN(FMJNMALIFHA.get_Item(ONMOPBIIKHF));
		}
		else
		{
			IKGGFJMHGOA(ONMOPBIIKHF, CS_0024_003C_003E8__locals8.panel.AJGKFGJFPIE, IIHMKDNGOAA, CS_0024_003C_003E8__locals8.panel, (GameObject go) =>
			{
				CS_0024_003C_003E8__locals8.panel.GDCNKNLNPAN(go);
			});
		}
		BIAHANEFDPN.Add(ONMOPBIIKHF, CS_0024_003C_003E8__locals8.panel);
		GKCHJFHFBMH.Add(ONMOPBIIKHF, 0);
		return CS_0024_003C_003E8__locals8.panel;
	}
}
