using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

[DefaultMember("Item")]
public class KMLMIFNHHKP : global::FKNEGCCBBKM<KMLMIFNHHKP>
{
	public readonly string BJMMIMJNOON = "MapBase";

	private readonly string IAABDJMNCLC = "GridParentNode";

	public readonly string NILILMKDKLK = "GridModel";

	private uint DHIALHLNLFH;

	private Dictionary<uint, EKKKHKMDFCI> OAKNFJOIAMF = new Dictionary<uint, EKKKHKMDFCI>();

	private Dictionary<uint, EKKKHKMDFCI> CKCAEEIIPKB = new Dictionary<uint, EKKKHKMDFCI>();

	private Dictionary<uint, EKKKHKMDFCI> BHLMFMDLHIN = new Dictionary<uint, EKKKHKMDFCI>();

	private MapField<uint, uint> DIDEKGDMDAA = new MapField<uint, uint>();

	private MapField<uint, uint> OKMEGNBCLCH = new MapField<uint, uint>();

	public GameObject EMDMCDGFADF;

	private GameObject HAFJMHEBIIA;

	private GameObject JACKNFBPFFJ;

	private List<int> OFCJIAONNDE = new List<int>();

	[CompilerGenerated]
	private uint NJGKCJJKDHA__BackingField;

	private Dictionary<uint, GameObject> BIOKFGGANOK = new Dictionary<uint, GameObject>();

	private int AFAIAHOHDHJ;

	private int ALHAFFKEGDM = 10;

	private HGIDDGHIKND LIIPPFLBKCJ;

	[CompilerGenerated]
	private bool KEFECCEIILN__BackingField;

	public bool EPNCJDPONJI;

	public uint IBOAPGPJHDB
	{
		[CompilerGenerated]
		get
		{
			return NJGKCJJKDHA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NJGKCJJKDHA__BackingField = value;
		}
	}

	public bool FJDFLINCLEK
	{
		[CompilerGenerated]
		get
		{
			return KEFECCEIILN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KEFECCEIILN__BackingField = value;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public EKKKHKMDFCI JOKJKBCBJAG(uint ADGAEJOCILH)
	{
		return JOICIHLOJPC(ADGAEJOCILH);
	}

	public int EIAGMLEEDNA()
	{
		if (HAFJMHEBIIA == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("找不到地格节点:" + BJMMIMJNOON);
			return 100;
		}
		int num = 0;
		for (int i = AFAIAHOHDHJ; i < LIIPPFLBKCJ.BJHIGAPDGBP.Count; i++)
		{
			KHIMDKCCACB dataById = LKPKEOCIFAI.IHBKCBMMGHI.GetDataById(LIIPPFLBKCJ.BJHIGAPDGBP[i]);
			if (dataById.DPDJMCJOHHP != DHIALHLNLFH)
			{
				continue;
			}
			if (OAKNFJOIAMF.ContainsKey(dataById.ALHBKKJKIEO))
			{
				JPEAOPCAEDK.MLMGJKIELBH($"mission_map表存在重复地格!!! id = {dataById.IHCHOJFOAAJ}, mapId = {DHIALHLNLFH}, point_id = {dataById.ALHBKKJKIEO}, totalCount = {LIIPPFLBKCJ.BJHIGAPDGBP.Count}");
				continue;
			}
			if (!BIOKFGGANOK.TryGetValue(dataById.NDOJOCLFNJM, out var value))
			{
				JPEAOPCAEDK.MLMGJKIELBH($"地格:{dataById.NDOJOCLFNJM} 不存在, mapId = {DHIALHLNLFH}");
				continue;
			}
			if (dataById.NMBFAHLNFFF == 1)
			{
				OAKNFJOIAMF.Add(dataById.ALHBKKJKIEO, BMGANLGPHGO(dataById, value));
				if (dataById.GMCHBPOPBLL != 0)
				{
					DIDEKGDMDAA.Add(dataById.GMCHBPOPBLL, dataById.ALHBKKJKIEO);
				}
				if (dataById.CIDPHPNEPHN != 0)
				{
					OKMEGNBCLCH.Add(dataById.CIDPHPNEPHN, dataById.ALHBKKJKIEO);
				}
				IANPIIOALLE(value, dataById.ALHBKKJKIEO);
			}
			else if (!BHLMFMDLHIN.ContainsKey(dataById.ALHBKKJKIEO))
			{
				BHLMFMDLHIN.Add(dataById.ALHBKKJKIEO, new EKKKHKMDFCI(dataById, value));
			}
			num++;
			if (num >= ALHAFFKEGDM)
			{
				AFAIAHOHDHJ += ALHAFFKEGDM;
				return Mathf.Min(99, 100 * AFAIAHOHDHJ / LIIPPFLBKCJ.BJHIGAPDGBP.Count);
			}
		}
		BFOCLIHALHF();
		LHNCOBFOGMG();
		AMCJNHEAAPL();
		HKMCCICJLLL();
		MBIGODDOJGC();
		BIOKFGGANOK.Clear();
		return 100;
	}

	public EKKKHKMDFCI JOICIHLOJPC(uint ADGAEJOCILH)
	{
		if (FJDFLINCLEK && CKCAEEIIPKB.ContainsKey(ADGAEJOCILH))
		{
			return CKCAEEIIPKB.get_Item(ADGAEJOCILH);
		}
		if (OAKNFJOIAMF.ContainsKey(ADGAEJOCILH))
		{
			return OAKNFJOIAMF.get_Item(ADGAEJOCILH);
		}
		return null;
	}

	private void BFOCLIHALHF()
	{
		JKHDHKKMFDP dataById = LKPKEOCIFAI.FDOPFOBLAAO.GetDataById(DHIALHLNLFH);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			FBHPLDDAAHO dataById2 = LKPKEOCIFAI.MFBDLIJMPJD.GetDataById(item);
			if (CKCAEEIIPKB.ContainsKey(dataById2.ALHBKKJKIEO) || dataById2.NMBFAHLNFFF != 1)
			{
				continue;
			}
			EKKKHKMDFCI eKKKHKMDFCI = null;
			if (BHLMFMDLHIN.ContainsKey(dataById2.ALHBKKJKIEO))
			{
				eKKKHKMDFCI = BHLMFMDLHIN.get_Item(dataById2.ALHBKKJKIEO);
			}
			else if (OAKNFJOIAMF.ContainsKey(dataById2.ALHBKKJKIEO))
			{
				eKKKHKMDFCI = OAKNFJOIAMF.get_Item(dataById2.ALHBKKJKIEO);
			}
			if (eKKKHKMDFCI == null)
			{
				continue;
			}
			eKKKHKMDFCI.FHDCALIHFAP(dataById2);
			foreach (CPPMOKMJCLL value in Enum.GetValues(typeof(CPPMOKMJCLL)))
			{
				GEJLNMPOCNL mOOIAKONNFG = new GEJLNMPOCNL((int)value);
				eKKKHKMDFCI.PCAOGANCGPC(mOOIAKONNFG);
			}
			CKCAEEIIPKB.Add(dataById2.ALHBKKJKIEO, eKKKHKMDFCI);
		}
	}

	public void HKMCCICJLLL()
	{
		foreach (EKKKHKMDFCI value in OAKNFJOIAMF.Values)
		{
			if (value.AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Blank)
			{
				value.CEANFEIHDCI();
			}
		}
	}

	private void EJNOOJFGIHC()
	{
		EMDMCDGFADF = GameObject.Find(BJMMIMJNOON);
		if (EMDMCDGFADF == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("找不到地图节点:" + BJMMIMJNOON);
			return;
		}
		EMDMCDGFADF.layer = KBEBLHEANKM.EPIMNDFOBJG;
		HAFJMHEBIIA = new GameObject(IAABDJMNCLC);
		HAFJMHEBIIA.transform.SetParent(EMDMCDGFADF.transform, worldPositionStays: false);
		HAFJMHEBIIA.transform.localRotation = Quaternion.identity;
		HAFJMHEBIIA.transform.localPosition = Vector3.zero;
		BIOKFGGANOK.Clear();
		for (int i = 0; i < 15; i++)
		{
			for (int j = 0; j < 15; j++)
			{
				uint num = (uint)AJJMEDJBODO.LGKJJHPPLJM(i, j, 15);
				GameObject gameObject = new GameObject($"Grid_{num}");
				gameObject.transform.SetParent(HAFJMHEBIIA.transform, worldPositionStays: false);
				gameObject.transform.localRotation = Quaternion.identity;
				EBEAAADCCFJ eBEAAADCCFJ = new Vector2Int(i, j).BIIGHINOCEH();
				gameObject.transform.localPosition = eBEAAADCCFJ.PKGABAEELAA;
				BIOKFGGANOK.Add(num, gameObject);
			}
		}
		if (OAKNFJOIAMF.Count > 0)
		{
			JPEAOPCAEDK.MLMGJKIELBH("初始地格ID不为空");
		}
	}

	public uint JJPJMECCCDJ(uint ADGAEJOCILH)
	{
		if (DIDEKGDMDAA.ContainsKey(ADGAEJOCILH))
		{
			return DIDEKGDMDAA[ADGAEJOCILH];
		}
		return 0u;
	}

	public T BHABIDDLHHO<T>(uint ADGAEJOCILH) where T : class, PEMCNICCLIB
	{
		EKKKHKMDFCI eKKKHKMDFCI = JOICIHLOJPC(ADGAEJOCILH);
		if (eKKKHKMDFCI == null)
		{
			return null;
		}
		return eKKKHKMDFCI.BHABIDDLHHO<T>();
	}

	public EKKKHKMDFCI OIAHNBLPPPK(uint ADGAEJOCILH)
	{
		EKKKHKMDFCI eKKKHKMDFCI = JOICIHLOJPC(ADGAEJOCILH);
		if (eKKKHKMDFCI != null && eKKKHKMDFCI.IPPJBPEBEMD != 0)
		{
			return JOICIHLOJPC(eKKKHKMDFCI.IPPJBPEBEMD);
		}
		return null;
	}

	private void IANPIIOALLE(GameObject FKICKCJFOMB, uint ADGAEJOCILH)
	{
		if (Singleton<JPEAOPCAEDK>.Instance.JKLDDACAEPH)
		{
			if (JACKNFBPFFJ == null)
			{
				JACKNFBPFFJ = new GameObject("Grid_Canvas");
				JACKNFBPFFJ.transform.SetParent(EMDMCDGFADF.transform, worldPositionStays: false);
				Canvas canvas = JACKNFBPFFJ.AddComponent<Canvas>();
				canvas.renderMode = RenderMode.WorldSpace;
				canvas.sortingOrder = 10;
				JACKNFBPFFJ.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 100f;
				RectTransform component = JACKNFBPFFJ.GetComponent<RectTransform>();
				component.sizeDelta = Vector2.zero;
				component.localPosition = new Vector3(0f, 0.101f, 0f);
				component.rotation = Quaternion.Euler(90f, 0f, 0f);
			}
			GameObject gameObject = new GameObject($"Text_Grid_{ADGAEJOCILH}");
			gameObject.transform.SetParent(JACKNFBPFFJ.transform, worldPositionStays: false);
			Text text = gameObject.AddComponent<Text>();
			text.fontSize = 1;
			text.fontStyle = FontStyle.Bold;
			text.alignment = TextAnchor.MiddleCenter;
			text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			text.horizontalOverflow = HorizontalWrapMode.Overflow;
			text.verticalOverflow = VerticalWrapMode.Overflow;
			text.text = ADGAEJOCILH.ToString();
			text.color = new Color(50f / 255f, 50f / 255f, 50f / 255f, 1f);
			text.rectTransform.sizeDelta = new Vector2(1f, 1f);
			Vector3 vector = JACKNFBPFFJ.transform.InverseTransformPoint(FKICKCJFOMB.transform.position);
			text.rectTransform.localPosition = new Vector3(vector.x, vector.y, 0f);
		}
	}

	public void LDOOFNLNCDJ<T>(uint ADGAEJOCILH, T DKCCIKDMMLJ) where T : class, PEMCNICCLIB, new()
	{
		JOICIHLOJPC(ADGAEJOCILH)?.LDOOFNLNCDJ(DKCCIKDMMLJ);
	}

	public void BCFKDBAHPAI<T>(uint ADGAEJOCILH) where T : class, PEMCNICCLIB, new()
	{
		JOICIHLOJPC(ADGAEJOCILH)?.BCFKDBAHPAI<T>();
	}

	public EKKKHKMDFCI FIMDIFKNOJP(uint ADGAEJOCILH)
	{
		if (CKCAEEIIPKB.ContainsKey(ADGAEJOCILH))
		{
			return CKCAEEIIPKB.get_Item(ADGAEJOCILH);
		}
		return null;
	}

	public bool HEKDIJPCKDI()
	{
		if (!Singleton<JPEAOPCAEDK>.Instance.JKLDDACAEPH)
		{
			return false;
		}
		return JACKNFBPFFJ.gameObject.activeSelf;
	}

	public bool IDHNFFCIDGM(uint ADGAEJOCILH)
	{
		return JOICIHLOJPC(ADGAEJOCILH)?.IDHNFFCIDGM() ?? false;
	}

	public uint NBJBCNLKKEL(uint ADGAEJOCILH)
	{
		uint result = 0u;
		List<uint> list = new List<uint>();
		AMALHEGCPMJ(ADGAEJOCILH, 1, list);
		foreach (uint item in list)
		{
			EKKKHKMDFCI eKKKHKMDFCI = JOICIHLOJPC(item);
			if (eKKKHKMDFCI == null)
			{
				continue;
			}
			foreach (uint item2 in eKKKHKMDFCI.CPOALNHNLDA)
			{
				if (item2 == ADGAEJOCILH)
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}

	private void HEBMBFGEJKA()
	{
		new List<uint>();
		foreach (uint key in OAKNFJOIAMF.Keys)
		{
			EKKKHKMDFCI eKKKHKMDFCI = JOICIHLOJPC(key);
		}
	}

	public EKKKHKMDFCI IMHMGCAOPAI()
	{
		foreach (KeyValuePair<uint, EKKKHKMDFCI> item in CKCAEEIIPKB)
		{
			if (item.Value.CNDEEBMOEBB.NKBLLIDEIHL == 2)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void LHNCOBFOGMG()
	{
		if (Singleton<JPEAOPCAEDK>.Instance.JKLDDACAEPH)
		{
			JACKNFBPFFJ.gameObject.SetActive(value: false);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		AFAIAHOHDHJ = 0;
		DHIALHLNLFH = Singleton<CKLDCNIBFAG>.Instance.KGKDMPAAENL.IHCHOJFOAAJ;
		LIIPPFLBKCJ = LKPKEOCIFAI.CEMNPACFIIB.GetDataById(DHIALHLNLFH);
		IBOAPGPJHDB = Singleton<CKLDCNIBFAG>.Instance.KGKDMPAAENL.KFBIOCCCCND;
		EJNOOJFGIHC();
	}

	public void MBIGODDOJGC()
	{
		foreach (EKKKHKMDFCI value in OAKNFJOIAMF.Values)
		{
			if (value.AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Build)
			{
				JBMCOJOIJKO.FNFAPNNDOMG.IKLHJJEHJDE iKLHJJEHJDE = Singleton<HNODGCDADKL>.Instance.GBOJNOOJOEI(value.BJHIGAPDGBP);
				AAHAFAJOEDN<EAOFAMFDECD>(value.BJHIGAPDGBP, Tuple.Create(iKLHJJEHJDE?.GIHKAGKCKEL ?? (-1), value.BJHIGAPDGBP));
			}
		}
	}

	public void GLNDJLFAIOP()
	{
		HEBMBFGEJKA();
	}

	public void AMALHEGCPMJ(uint IFCJPOLDPDP, int FMDDONDECMJ, List<uint> NBCFIFBPFAE)
	{
		OFCJIAONNDE.Clear();
		AJJMEDJBODO.FEHDFOHJJID((int)IFCJPOLDPDP, FMDDONDECMJ, OFCJIAONNDE, 15);
		foreach (int item in OFCJIAONNDE)
		{
			if (item > 0 && OAKNFJOIAMF.ContainsKey((uint)item))
			{
				NBCFIFBPFAE.Add((uint)item);
			}
		}
	}

	public void NKHAIAHNBLM()
	{
		if (Singleton<JPEAOPCAEDK>.Instance.JKLDDACAEPH)
		{
			JACKNFBPFFJ.gameObject.SetActive(!JACKNFBPFFJ.gameObject.activeSelf);
		}
	}

	public int OLKOBGCLAEH(int DBCJOJGIAGB)
	{
		return DBCJOJGIAGB;
	}

	public void FONKDPBJGFO(bool DKBFNEIIAOE)
	{
		if (CKCAEEIIPKB.Count == 0)
		{
			return;
		}
		FJDFLINCLEK = DKBFNEIIAOE;
		Singleton<EALCOLPADAD>.Instance.DKJLEFNNDFI();
		foreach (KeyValuePair<uint, EKKKHKMDFCI> item in CKCAEEIIPKB)
		{
			item.Value.FONKDPBJGFO(DKBFNEIIAOE);
		}
	}

	private void AMCJNHEAAPL()
	{
		foreach (EKKKHKMDFCI value in OAKNFJOIAMF.Values)
		{
			foreach (uint item in value.CPOALNHNLDA)
			{
				JOICIHLOJPC(item)?.KNNFAOCCEKM(value.BJHIGAPDGBP);
				if (!OAKNFJOIAMF.ContainsKey(item))
				{
					JPEAOPCAEDK.MLMGJKIELBH($"mission_map link_id not found!!! id = {value.AKFBPHIKGDJ.IHCHOJFOAAJ}, nextGridId = {item}");
				}
			}
		}
	}

	public T AAHAFAJOEDN<T>(uint ADGAEJOCILH, object BLBAOLKJKLI = null, bool NMBFAHLNFFF = true) where T : class, PEMCNICCLIB, new()
	{
		EKKKHKMDFCI eKKKHKMDFCI = JOICIHLOJPC(ADGAEJOCILH);
		if (eKKKHKMDFCI == null)
		{
			return null;
		}
		T val = Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.KIOMHMGBHLJ<T>();
		val.NPKGGGHLCMF(eKKKHKMDFCI.GOOKFMAHKFF, NMBFAHLNFFF, BLBAOLKJKLI);
		val.BGELNDOENPH(OLKOBGCLAEH(val.OBELIANFOBH));
		eKKKHKMDFCI.AAHAFAJOEDN(val);
		return val;
	}

	public uint DDIJJOIFFOI(uint ADGAEJOCILH)
	{
		if (OKMEGNBCLCH.ContainsKey(ADGAEJOCILH))
		{
			return OKMEGNBCLCH[ADGAEJOCILH];
		}
		return 0u;
	}

	public EKKKHKMDFCI OMNJAAODEOO()
	{
		foreach (KeyValuePair<uint, EKKKHKMDFCI> item in CKCAEEIIPKB)
		{
			if (item.Value.CNDEEBMOEBB.NKBLLIDEIHL == 1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public bool JMKPCGPJEGM()
	{
		foreach (KeyValuePair<uint, EKKKHKMDFCI> item in OAKNFJOIAMF)
		{
			if (item.Value.AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Build && Singleton<HNODGCDADKL>.Instance.GBOJNOOJOEI(item.Value.BJHIGAPDGBP) == null)
			{
				return true;
			}
		}
		return false;
	}

	protected override void MHEEICBDOEE()
	{
		DHIALHLNLFH = 0u;
		foreach (EKKKHKMDFCI value in OAKNFJOIAMF.Values)
		{
			value.GCOIBHGFMOC();
		}
		OAKNFJOIAMF.Clear();
		foreach (KeyValuePair<uint, EKKKHKMDFCI> item in BHLMFMDLHIN)
		{
			item.Value.GCOIBHGFMOC();
		}
		CKCAEEIIPKB.Clear();
		BHLMFMDLHIN.Clear();
		Singleton<LBGHPDPDKBJ>.Instance.GCOIBHGFMOC();
	}

	public void GOBDJFJDGML(KNEIEALBCIK.LMHBIGFEIHG PAPJDGEPNMB, uint ADGAEJOCILH = 0u)
	{
		if (PAPJDGEPNMB == KNEIEALBCIK.LMHBIGFEIHG.Land && ADGAEJOCILH != 0)
		{
			JOICIHLOJPC(ADGAEJOCILH).APNDOPEDCFM();
			return;
		}
		foreach (KeyValuePair<uint, EKKKHKMDFCI> item in OAKNFJOIAMF)
		{
			if (item.Value.AADCAMIDAFA == PAPJDGEPNMB)
			{
				item.Value.APNDOPEDCFM();
			}
		}
	}

	public uint KPKBKGKGAEJ(uint BGIKKLELBDN, uint GJOMOCPDACP)
	{
		if (BGIKKLELBDN == GJOMOCPDACP)
		{
			return 0u;
		}
		uint num = DDIJJOIFFOI(GJOMOCPDACP);
		if (num != 0)
		{
			EKKKHKMDFCI eKKKHKMDFCI = JOICIHLOJPC(num);
			if (eKKKHKMDFCI != null && eKKKHKMDFCI.AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.PassTransmit)
			{
				GJOMOCPDACP = num;
			}
		}
		uint num2 = 0u;
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		List<uint> list3 = new List<uint> { BGIKKLELBDN };
		while (true)
		{
			if (list3.Count == 0)
			{
				num2 = 0u;
				LoggerHelper.Error($"未找到连通的目标地格: {GJOMOCPDACP}");
				break;
			}
			if (list3.Contains(GJOMOCPDACP))
			{
				break;
			}
			num2++;
			list2.AddRange(list3);
			list.Clear();
			foreach (uint item in list3)
			{
				ONCNJENJDAH(item, list);
			}
			list3.Clear();
			foreach (uint item2 in list)
			{
				if (!list2.Contains(item2))
				{
					list3.Add(item2);
				}
			}
		}
		return num2;
	}

	public void ONCNJENJDAH(uint ADGAEJOCILH, List<uint> NBCFIFBPFAE)
	{
		EKKKHKMDFCI eKKKHKMDFCI = JOICIHLOJPC(ADGAEJOCILH);
		if (eKKKHKMDFCI == null)
		{
			return;
		}
		if (eKKKHKMDFCI.AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.PassTransmit)
		{
			eKKKHKMDFCI = JOICIHLOJPC(eKKKHKMDFCI.JEEGDEKJANE);
		}
		foreach (uint item in eKKKHKMDFCI.CPOALNHNLDA)
		{
			NBCFIFBPFAE.Add(item);
		}
	}

	public EKKKHKMDFCI JOICIHLOJPC(Vector3 NNMNPMDJJNI)
	{
		if (EMDMCDGFADF == null)
		{
			return null;
		}
		uint num = AJJMEDJBODO.IDHGPJHBFDB(EMDMCDGFADF.transform.InverseTransformPoint(NNMNPMDJJNI), 15);
		if (num == 0)
		{
			return null;
		}
		EKKKHKMDFCI eKKKHKMDFCI = JOICIHLOJPC(num);
		if (eKKKHKMDFCI == null)
		{
			return null;
		}
		return eKKKHKMDFCI;
	}

	public void ODPBMLLEBCC(uint ADGAEJOCILH)
	{
		OIAHNBLPPPK(ADGAEJOCILH)?.JBFMKMPCJML();
	}

	private EKKKHKMDFCI BMGANLGPHGO(KHIMDKCCACB DMLAAAJAFLL, GameObject FKICKCJFOMB)
	{
		EKKKHKMDFCI eKKKHKMDFCI = new EKKKHKMDFCI(DMLAAAJAFLL, FKICKCJFOMB);
		foreach (CPPMOKMJCLL value in Enum.GetValues(typeof(CPPMOKMJCLL)))
		{
			GEJLNMPOCNL mOOIAKONNFG = new GEJLNMPOCNL((int)value);
			eKKKHKMDFCI.PCAOGANCGPC(mOOIAKONNFG);
		}
		return eKKKHKMDFCI;
	}
}
