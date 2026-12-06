using System;
using System.Collections.Generic;
using System.Linq;
using DarkSpace.UI;
using UnityEngine;

public class CGFLBIJCMLP : global::LJMJMLDBAMD<MMLABGLJCKD.EHPCHIKEFPL, LMCNLINJNCI>
{
	private const string LDKJLJIAPLD = "Assets/_UI/DarkzoneExplore/Btn_DarkzoneExploreTalentItem.prefab";

	private NodeTree FMABNOKMAFP;

	private Action<uint> JKEHPFJFLLO;

	private GameObject DAOBPHFGONF;

	private Queue<DzNodeItem> BIDAOKJLHHC = new Queue<DzNodeItem>();

	private Dictionary<uint, DzNodeItem> EBKMHKFDAGF = new Dictionary<uint, DzNodeItem>();

	private float APCNEEDIDPM;

	private uint IJDLNNKOHNI;

	private HashSet<uint> CFKIEBMHBFN = new HashSet<uint>();

	private HashSet<uint> JMGOAOPPEMJ = new HashSet<uint>();

	public void HANEFCHDJFJ(HashSet<uint> JPFCMHEDDEJ = null)
	{
		if (JPFCMHEDDEJ == null)
		{
			foreach (KeyValuePair<uint, NodeTree.Node> item in FMABNOKMAFP.NodeMap)
			{
				if (EBKMHKFDAGF.TryGetValue(item.Key, out var value))
				{
					value.LPPAJJGAGKC(item.Value.State);
				}
			}
			return;
		}
		foreach (uint item2 in JPFCMHEDDEJ)
		{
			if (FMABNOKMAFP.NodeMap.TryGetValue(item2, out var value2) && EBKMHKFDAGF.TryGetValue(item2, out var value3))
			{
				value3.LPPAJJGAGKC(value2.State);
			}
		}
	}

	public void JPBDABPBLBF()
	{
		HANEFCHDJFJ();
		AJEIKDPGGEK.EBFGBBDDEIN.JMEKAKGMLLA(FMABNOKMAFP.PFLGLFJMBPK());
	}

	public void FFEPMHOEBGL(NodeTree DMLAAAJAFLL)
	{
		IJDLNNKOHNI = 0u;
		FMABNOKMAFP = DMLAAAJAFLL;
		foreach (DzNodeItem value in EBKMHKFDAGF.Values)
		{
			NALMLFBHNBK(value);
		}
		EBKMHKFDAGF.Clear();
		int num = 0;
		foreach (NodeTree.Node value2 in DMLAAAJAFLL.NodeMap.Values)
		{
			DzNodeItem dzNodeItem = HECIANNKDEB();
			dzNodeItem.gameObject.name = $"Node_{value2.Id}";
			dzNodeItem.AJCPPGBMDJO().localPosition = value2.Position.DABFGEAIMIC();
			dzNodeItem.FNOENKPNKHI(value2.Id);
			dzNodeItem.JMJEHEBOOJI(NEEBPPIPBBP.NPDNCDLMJMG);
			dzNodeItem.LPPAJJGAGKC(value2.State);
			EBKMHKFDAGF.Add(value2.Id, dzNodeItem);
			num = Mathf.Max(num, value2.Position.x);
		}
		num += 100;
		AJEIKDPGGEK.HCDOEMAJJKD(num);
		AJEIKDPGGEK.MNHIJJIIIKO.anchoredPosition = Vector3.zero;
		AJEIKDPGGEK.MNHIJJIIIKO.ForceUpdateRectTransforms();
		AJEIKDPGGEK.EBFGBBDDEIN.NJOOMHGLGBB(DMLAAAJAFLL.OAMKGNLNMPP(), Vector2.right);
		CKDNEEMPJJB(0u);
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		if (EBKMHKFDAGF.Count > 0)
		{
			uint[] array = EBKMHKFDAGF.Keys.ToArray();
			foreach (uint key in array)
			{
				EBKMHKFDAGF.get_Item(key).GCOIBHGFMOC();
				UnityEngine.Object.Destroy(EBKMHKFDAGF.get_Item(key).gameObject);
			}
			EBKMHKFDAGF.Clear();
		}
		if (BIDAOKJLHHC.Count > 0)
		{
			while (BIDAOKJLHHC.Count > 0)
			{
				UnityEngine.Object.Destroy(BIDAOKJLHHC.Dequeue().gameObject);
			}
		}
		if (DAOBPHFGONF != null)
		{
			DMAIBPDOCDD.GJAFHCNKCGF.DEAGFOOGAHP("Assets/_UI/DarkzoneExplore/Btn_DarkzoneExploreTalentItem.prefab");
			DAOBPHFGONF = null;
		}
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.BABCJLMOMFP, CKEIPMEHGAG);
		base.OONPKLNIDAK();
	}

	private void NALMLFBHNBK(DzNodeItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.GHFBIPNAGJM(IMBDBDFDNLH: true);
		OIAPNLFMIFI.GCOIBHGFMOC();
		OIAPNLFMIFI.transform.SetParent(AJEIKDPGGEK.DINDAOHBCBO);
		BIDAOKJLHHC.Enqueue(OIAPNLFMIFI);
	}

	private void CKEIPMEHGAG()
	{
		JKEHPFJFLLO?.Invoke(0u);
	}

	public void OBMDDMMDFFM(uint LCOENBNFJBE)
	{
		if (!FMABNOKMAFP.NodeMap.TryGetValue(LCOENBNFJBE, out var value))
		{
			return;
		}
		CFKIEBMHBFN.Clear();
		JMGOAOPPEMJ.Clear();
		FNCLIJJPOGL.KOKNJEKOBPA(FMABNOKMAFP, LCOENBNFJBE, ref CFKIEBMHBFN, ref JMGOAOPPEMJ);
		foreach (uint item in CFKIEBMHBFN)
		{
			if (EBKMHKFDAGF.TryGetValue(item, out var value2))
			{
				value2.OBOONDNMPED(value.State);
			}
		}
		foreach (uint item2 in JMGOAOPPEMJ)
		{
			AJEIKDPGGEK.EBFGBBDDEIN.DOJDDKKIOHO(item2, (int)FMABNOKMAFP.LineMap.get_Item(item2).State);
		}
	}

	private DzNodeItem HECIANNKDEB()
	{
		DzNodeItem dzNodeItem;
		if (BIDAOKJLHHC.Count > 0)
		{
			dzNodeItem = BIDAOKJLHHC.Dequeue();
		}
		else
		{
			dzNodeItem = UnityEngine.Object.Instantiate(DAOBPHFGONF, AJEIKDPGGEK.MNHIJJIIIKO).AddComponent<DzNodeItem>();
			dzNodeItem.LPGHBBNLIFA(JKEHPFJFLLO, !NEEBPPIPBBP.BCDLIDLDECB);
		}
		dzNodeItem.transform.SetParent(AJEIKDPGGEK.MNHIJJIIIKO);
		return dzNodeItem;
	}

	public void CKDNEEMPJJB(uint LCOENBNFJBE)
	{
		if (IJDLNNKOHNI != 0 && EBKMHKFDAGF.TryGetValue(IJDLNNKOHNI, out var value))
		{
			value.GHFBIPNAGJM(IMBDBDFDNLH: true);
		}
		IJDLNNKOHNI = LCOENBNFJBE;
		if (EBKMHKFDAGF.TryGetValue(LCOENBNFJBE, out var value2))
		{
			value2.GHFBIPNAGJM(IMBDBDFDNLH: false);
			if (value2.transform.localPosition.x > APCNEEDIDPM)
			{
				AJEIKDPGGEK.AFOLDBNILBC(OIJLMOBCFBF: false, EPHDGMPGDKG: true);
			}
			else
			{
				AJEIKDPGGEK.AFOLDBNILBC(OIJLMOBCFBF: false, EPHDGMPGDKG: false);
			}
		}
		else
		{
			AJEIKDPGGEK.AFOLDBNILBC(OIJLMOBCFBF: true, EPHDGMPGDKG: false);
		}
	}

	public override void BNFHAFJAGEO(LMCNLINJNCI MPAEEPBKAFK)
	{
		AJEIKDPGGEK.EBFGBBDDEIN.LPGHBBNLIFA();
		APCNEEDIDPM = AJEIKDPGGEK.KDEPKECOCBC.rect.width - 390f;
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.BABCJLMOMFP, CKEIPMEHGAG);
	}

	public void LPGHBBNLIFA(Action<uint> CFDNLPJPICF)
	{
		if (DAOBPHFGONF == null)
		{
			DAOBPHFGONF = DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<GameObject>("Assets/_UI/DarkzoneExplore/Btn_DarkzoneExploreTalentItem.prefab");
		}
		JKEHPFJFLLO = CFDNLPJPICF;
	}

	public NodeTree.Node HBHPEJABANN(uint IHCHOJFOAAJ)
	{
		if (FMABNOKMAFP.NodeMap.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}
}
