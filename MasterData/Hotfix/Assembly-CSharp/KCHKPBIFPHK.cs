using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class KCHKPBIFPHK
{
	[CompilerGenerated]
	private sealed class EFJBEPFEJDO<T> where T : CFLBLKFNEDD, new()
	{
		public T panel;

		internal void LLGCNELIEGP(GameObject go)
		{
			panel.GDCNKNLNPAN(go);
		}

		public EFJBEPFEJDO()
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

	private const int CDJNMDKENLK = 3;

	private const float GKEDGKFOMJD = 10f;

	private const int BNDNFDKBFFK = 6;

	private const float LALBJLDCBML = 3f;

	private Transform[] KKOMPLKMGML;

	private Stack<ODBPJMAPHKG> KNCFGJMPHEP = new Stack<ODBPJMAPHKG>(4);

	private Dictionary<int, CFLBLKFNEDD> BIAHANEFDPN = new Dictionary<int, CFLBLKFNEDD>(4);

	private Dictionary<int, GameObject> FMJNMALIFHA = new Dictionary<int, GameObject>(4);

	private Dictionary<int, UnityEngine.Object> GHHNELELKPB = new Dictionary<int, UnityEngine.Object>();

	private Dictionary<int, int> GKCHJFHFBMH = new Dictionary<int, int>(4);

	private Dictionary<int, float> NOGAMGPBGKL = new Dictionary<int, float>(2);

	private int[] BFHHJPCCAIH;

	private List<CFLBLKFNEDD> PFDBJALBNDP = new List<CFLBLKFNEDD>(8);

	private Dictionary<int, DFNENOFBAJM> IJLJHCLBMBE = new Dictionary<int, DFNENOFBAJM>(2);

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

	public ODBPJMAPHKG HINLPHDEGLC(ALMDHOBBPMK PAPJDGEPNMB)
	{
		foreach (ODBPJMAPHKG item in KNCFGJMPHEP)
		{
			if (item.EMJFPDEDCPB == (int)PAPJDGEPNMB)
			{
				return item;
			}
		}
		return null;
	}

	public T OLJLPGOFMEE<T>(int ONMOPBIIKHF) where T : CFLBLKFNEDD, new()
	{
		return LAGJDLBLPCL<T>(ONMOPBIIKHF, DINDAOHBCBO);
	}

	public void JFMPBAPKJHD(Transform[] JJDBINEHHEK)
	{
		KKOMPLKMGML = JJDBINEHHEK;
		DINDAOHBCBO.gameObject.SetActive(value: false);
		GOBMNIJEGOB();
		DILFIIJMAIM();
	}

	private void GOBMNIJEGOB()
	{
		foreach (CFLBLKFNEDD value in BIAHANEFDPN.Values)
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
		foreach (ODBPJMAPHKG item in KNCFGJMPHEP)
		{
			BIAHANEFDPN.get_Item(item.EMJFPDEDCPB).MFAEDABLJDB?.transform.SetParent(EIPPLDEACFH);
		}
	}

	public void IIBABDMBIPF(int PAPJDGEPNMB, DFNENOFBAJM AAKDAINNPBB)
	{
		IJLJHCLBMBE.Add(PAPJDGEPNMB, AAKDAINNPBB);
	}

	public CFLBLKFNEDD AODCMHPPFDK(ALMDHOBBPMK PAPJDGEPNMB)
	{
		return APKBGFDJANE((int)PAPJDGEPNMB);
	}

	public T JLAGCKLLMEN<T>(ODBPJMAPHKG DMLAAAJAFLL, params LDKFEHFNOOF[] EGDBNFCGDDA) where T : CFLBLKFNEDD, new()
	{
		if (!DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out ALMDHOBBPMK DADOPOJBBPO))
		{
			return null;
		}
		int num = (int)DADOPOJBBPO;
		CFLBLKFNEDD cFLBLKFNEDD = (BIAHANEFDPN.ContainsKey(num) ? BIAHANEFDPN.get_Item(num) : LAGJDLBLPCL<T>(num, EIPPLDEACFH));
		GKCHJFHFBMH.get_Item(num)++;
		KNCFGJMPHEP.Push(DMLAAAJAFLL);
		if (cFLBLKFNEDD.MFAEDABLJDB != null)
		{
			cFLBLKFNEDD.MFAEDABLJDB.transform.SetParent(DINDAOHBCBO);
			cFLBLKFNEDD.MFAEDABLJDB.transform.SetParent(EIPPLDEACFH);
		}
		cFLBLKFNEDD.MPCNKJNKGOL(DMLAAAJAFLL);
		cFLBLKFNEDD.FJCKNDEFDKB(LAPECPONGPF: true);
		if (EGDBNFCGDDA == null || EGDBNFCGDDA.Length == 0)
		{
			EGDBNFCGDDA = new LDKFEHFNOOF[1] { GHCHFEINKEM.ELNFPMPLNOK() };
		}
		LDKFEHFNOOF[] array = EGDBNFCGDDA;
		foreach (LDKFEHFNOOF lDKFEHFNOOF in array)
		{
			if (lDKFEHFNOOF.GPLALFMHHMK(AICIHMLHBCF.Open))
			{
				lDKFEHFNOOF.BCAPDAOGDPO(this);
			}
		}
		return cFLBLKFNEDD as T;
	}

	public void KMNADPMNPJA(int PAPJDGEPNMB, JGPBBPNAOMA FCMKJABEDAA)
	{
		if (IJLJHCLBMBE.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value.LDLOOKIHCMO(FCMKJABEDAA);
		}
	}

	private CFLBLKFNEDD APKBGFDJANE(int IHCHOJFOAAJ)
	{
		if (BIAHANEFDPN.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}

	public int EMPGEBALEOF()
	{
		return KNCFGJMPHEP.Count;
	}

	private T LAGJDLBLPCL<T>(int ONMOPBIIKHF, Transform IIHMKDNGOAA) where T : CFLBLKFNEDD, new()
	{
		EFJBEPFEJDO<T> CS_0024_003C_003E8__locals7 = new EFJBEPFEJDO<T>();
		if (IIHMKDNGOAA == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("面板挂载节点为空，请注意节点初始化！");
		}
		CS_0024_003C_003E8__locals7.panel = new T();
		CS_0024_003C_003E8__locals7.panel.LPGHBBNLIFA();
		if (FMJNMALIFHA.ContainsKey(ONMOPBIIKHF))
		{
			if (NOGAMGPBGKL.ContainsKey(ONMOPBIIKHF))
			{
				NOGAMGPBGKL.Remove(ONMOPBIIKHF);
			}
			CS_0024_003C_003E8__locals7.panel.GDCNKNLNPAN(FMJNMALIFHA.get_Item(ONMOPBIIKHF));
		}
		else
		{
			IKGGFJMHGOA(ONMOPBIIKHF, CS_0024_003C_003E8__locals7.panel.AJGKFGJFPIE, IIHMKDNGOAA, (GameObject go) =>
			{
				CS_0024_003C_003E8__locals7.panel.GDCNKNLNPAN(go);
			});
		}
		BIAHANEFDPN.Add(ONMOPBIIKHF, CS_0024_003C_003E8__locals7.panel);
		GKCHJFHFBMH.Add(ONMOPBIIKHF, 0);
		return CS_0024_003C_003E8__locals7.panel;
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (NOGAMGPBGKL.Count > 0)
		{
			BFHHJPCCAIH = NOGAMGPBGKL.Keys.ToArray();
			int[] bFHHJPCCAIH = BFHHJPCCAIH;
			foreach (int num in bFHHJPCCAIH)
			{
				NOGAMGPBGKL.set_Item(num, NOGAMGPBGKL.get_Item(num) - PHLIBECGKMO);
				if (NOGAMGPBGKL.get_Item(num) <= 0f)
				{
					NOGAMGPBGKL.Remove(num);
					BKEADAEKPJE(num);
				}
			}
		}
		foreach (DFNENOFBAJM value in IJLJHCLBMBE.Values)
		{
			value.LKOLLIOIEBI(PHLIBECGKMO);
		}
	}

	public void DIHPJEAOOHE()
	{
		foreach (DFNENOFBAJM value in IJLJHCLBMBE.Values)
		{
			value.NIJCKENBIHJ();
		}
	}

	public CFLBLKFNEDD FNOPLAOOAJG(params LDKFEHFNOOF[] EGDBNFCGDDA)
	{
		if (KNCFGJMPHEP.Count == 0)
		{
			return null;
		}
		ODBPJMAPHKG dMLAAAJAFLL = KNCFGJMPHEP.Peek();
		return JIEKJGNMANP(dMLAAAJAFLL, EGDBNFCGDDA);
	}

	private async void IKGGFJMHGOA(int ONMOPBIIKHF, string JOKHGFMKLHL, Transform IIHMKDNGOAA, Action<GameObject> JJKNCOLEFOO)
	{
		string lJOKKHADJFE = "Assets/_UI/" + JOKHGFMKLHL;
		GameObject gameObject = await DMAIBPDOCDD.GJAFHCNKCGF.GAJCAICABIB<GameObject>(lJOKKHADJFE);
		if (!(gameObject == null))
		{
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
	}

	public void GCOIBHGFMOC()
	{
		EHDGMGIEECF();
		DIHPJEAOOHE();
		foreach (DFNENOFBAJM value in IJLJHCLBMBE.Values)
		{
			value.GCOIBHGFMOC();
		}
		IJLJHCLBMBE.Clear();
		IJLJHCLBMBE = null;
	}

	public CFLBLKFNEDD JIEKJGNMANP(ODBPJMAPHKG DMLAAAJAFLL, params LDKFEHFNOOF[] EGDBNFCGDDA)
	{
		CFLBLKFNEDD cFLBLKFNEDD = null;
		if (KNCFGJMPHEP.Count > 0)
		{
			ODBPJMAPHKG oDBPJMAPHKG = KNCFGJMPHEP.Peek();
			if (oDBPJMAPHKG == DMLAAAJAFLL)
			{
				KNCFGJMPHEP.BPHECINOEEH(DMLAAAJAFLL);
				JLJCAKIJDGN(DMLAAAJAFLL.EMJFPDEDCPB);
				if (KNCFGJMPHEP.Count > 0)
				{
					ODBPJMAPHKG oDBPJMAPHKG2 = KNCFGJMPHEP.Peek();
					oDBPJMAPHKG2.LKOLLIOIEBI();
					int key = oDBPJMAPHKG2.EMJFPDEDCPB;
					cFLBLKFNEDD = BIAHANEFDPN.get_Item(key);
					cFLBLKFNEDD.CNOJEBGJKCK(oDBPJMAPHKG2);
					cFLBLKFNEDD.KOEBHNEGABE();
				}
			}
			else
			{
				if (KNCFGJMPHEP.Contains(DMLAAAJAFLL))
				{
					KNCFGJMPHEP.BPHECINOEEH(DMLAAAJAFLL);
				}
				cFLBLKFNEDD = BIAHANEFDPN.get_Item(oDBPJMAPHKG.EMJFPDEDCPB);
			}
		}
		if (EGDBNFCGDDA != null)
		{
			foreach (LDKFEHFNOOF lDKFEHFNOOF in EGDBNFCGDDA)
			{
				if (lDKFEHFNOOF.GPLALFMHHMK(AICIHMLHBCF.Close))
				{
					lDKFEHFNOOF.BCAPDAOGDPO(this);
				}
			}
		}
		return cFLBLKFNEDD;
	}

	private void IHPEOMLHLPD(int ONMOPBIIKHF)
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

	private void BKEADAEKPJE(int ONMOPBIIKHF)
	{
		GameObject obj = FMJNMALIFHA.get_Item(ONMOPBIIKHF);
		FMJNMALIFHA.Remove(ONMOPBIIKHF);
		UnityEngine.Object.Destroy(obj);
		UnityEngine.Object pDPDNNHGBML = GHHNELELKPB.get_Item(ONMOPBIIKHF);
		GHHNELELKPB.Remove(ONMOPBIIKHF);
		DMAIBPDOCDD.GJAFHCNKCGF.DEAGFOOGAHP(pDPDNNHGBML);
	}

	public List<CFLBLKFNEDD> PLIJPGBLGFH()
	{
		PFDBJALBNDP.Clear();
		foreach (ODBPJMAPHKG item2 in KNCFGJMPHEP)
		{
			CFLBLKFNEDD item = BIAHANEFDPN.get_Item(item2.EMJFPDEDCPB);
			if (!PFDBJALBNDP.Contains(item))
			{
				PFDBJALBNDP.Add(item);
			}
		}
		return PFDBJALBNDP;
	}

	public CFLBLKFNEDD GNCCMCDODPE()
	{
		int count = KNCFGJMPHEP.Count;
		if (count > 0)
		{
			int key = KNCFGJMPHEP.ToArray()[count - 1].EMJFPDEDCPB;
			return BIAHANEFDPN.get_Item(key);
		}
		return null;
	}

	private void DILFIIJMAIM()
	{
		foreach (DFNENOFBAJM value in IJLJHCLBMBE.Values)
		{
			value.JFMPBAPKJHD(DINDAOHBCBO, JOFDHBDFLND);
		}
	}

	private void JLJCAKIJDGN(int ONMOPBIIKHF)
	{
		if (BIAHANEFDPN.TryGetValue(ONMOPBIIKHF, out var value))
		{
			value.ENGADFKMDHK();
			GKCHJFHFBMH.get_Item(ONMOPBIIKHF)--;
			if (GKCHJFHFBMH.get_Item(ONMOPBIIKHF) <= 0)
			{
				value.MFAEDABLJDB.transform.SetParent(DINDAOHBCBO);
				value.BGEOHDGJPOC();
				BIAHANEFDPN.Remove(ONMOPBIIKHF);
				GKCHJFHFBMH.Remove(ONMOPBIIKHF);
				IHPEOMLHLPD(ONMOPBIIKHF);
			}
		}
	}

	public CFLBLKFNEDD KGDDFJHHIJE(int ONMOPBIIKHF)
	{
		if (BIAHANEFDPN.ContainsKey(ONMOPBIIKHF))
		{
			return BIAHANEFDPN.get_Item(ONMOPBIIKHF);
		}
		return null;
	}

	public void EHDGMGIEECF()
	{
		KNCFGJMPHEP.Clear();
		GKCHJFHFBMH.Clear();
		foreach (CFLBLKFNEDD value in BIAHANEFDPN.Values)
		{
			int oNMOPBIIKHF = value.EMJFPDEDCPB;
			value.ENGADFKMDHK(KOIOGLNOFPH: true);
			value.BGEOHDGJPOC();
			BKEADAEKPJE(oNMOPBIIKHF);
		}
		BIAHANEFDPN.Clear();
	}

	public void ONOINKGCHKO(int PAPJDGEPNMB)
	{
		if (IJLJHCLBMBE.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value.NIJCKENBIHJ();
		}
	}

	public CFLBLKFNEDD KIFOOENDBJA()
	{
		if (KNCFGJMPHEP.Count == 0)
		{
			return null;
		}
		ODBPJMAPHKG oDBPJMAPHKG = KNCFGJMPHEP.Peek();
		return BIAHANEFDPN.get_Item(oDBPJMAPHKG.EMJFPDEDCPB);
	}
}
