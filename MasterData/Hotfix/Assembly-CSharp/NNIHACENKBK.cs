using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommonFrameWork;
using UnityEngine;

public class NNIHACENKBK : NNOCOMOKKFG, OGOOAPNGNEF
{
	private const int KKMENJLEJLG = 128;

	private Dictionary<string, ResourceReference> DAFBHGMHBHO;

	private Dictionary<string, ResourceReference> CMHEBNDFIAA;

	private Dictionary<string, ResourceReference> IBIBAFFHECN;

	private Dictionary<string, MDMCLGIIBFA> ONEMBLHBDPN;

	private Dictionary<int, MDMCLGIIBFA> BNPMDODJJHO;

	private HashSet<string> ILEKFKKOMOE;

	public override void FAGHHFMMNLH()
	{
		ONEMBLHBDPN = new Dictionary<string, MDMCLGIIBFA>(128);
		BNPMDODJJHO = new Dictionary<int, MDMCLGIIBFA>(128);
		DAFBHGMHBHO = new Dictionary<string, ResourceReference>();
		CMHEBNDFIAA = new Dictionary<string, ResourceReference>();
		IBIBAFFHECN = new Dictionary<string, ResourceReference>();
		GBHJEKIGIJP();
	}

	public bool DEAGFOOGAHP(string LJOKKHADJFE, bool MOOOGAHAPCN = false)
	{
		if (BPKMFLLCMGM(LJOKKHADJFE))
		{
			return false;
		}
		return MJECNOLENNH(LJOKKHADJFE, MOOOGAHAPCN);
	}

	private long KKEEEKNMICM(string LJOKKHADJFE, Dictionary<string, ResourceReference> JPFCMHEDDEJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void IMOBCLCBEPF(MDMCLGIIBFA ELNHEKLHDIE)
	{
		if (ELNHEKLHDIE.DECAHODEMEC == 0)
		{
			return;
		}
		if (BNPMDODJJHO.TryGetValue(ELNHEKLHDIE.DECAHODEMEC, out var value))
		{
			if (ELNHEKLHDIE.BELCOBHJFPH != value.BELCOBHJFPH)
			{
				ICGIBJMKKJL.HCACLDKOOCC("实例ID重复\r\n已有：{0}\r\n新增：{1}", value.BELCOBHJFPH, ELNHEKLHDIE.BELCOBHJFPH);
			}
		}
		else
		{
			BNPMDODJJHO.Add(ELNHEKLHDIE.DECAHODEMEC, ELNHEKLHDIE);
		}
	}

	public void GHPCAEGMIMN()
	{
	}

	private bool MJECNOLENNH(string LJOKKHADJFE, bool MOOOGAHAPCN = false)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return false;
		}
		if (!ONEMBLHBDPN.TryGetValue(LJOKKHADJFE, out var value))
		{
			return false;
		}
		value.DEAGFOOGAHP(MOOOGAHAPCN);
		if (value.CJFFAAECAPD <= 0)
		{
			if (BNPMDODJJHO.ContainsKey(value.DECAHODEMEC))
			{
				BNPMDODJJHO.Remove(value.DECAHODEMEC);
			}
			ONEMBLHBDPN.Remove(LJOKKHADJFE);
		}
		return true;
	}

	public void FLEEKHBILKG()
	{
		DMAIBPDOCDD.CAANLBOMOPO.BFJHFLOIEKL = EKLEGKFHHJK;
		DMAIBPDOCDD.CAANLBOMOPO.FBJBAGFKBJB = KGOLGNIPGJI;
		GAJCAICABIB<BehaviorSourceAsset>(Singleton<JIHMNDGPNMF>.Instance.PFBGFCKCJFC("MonsterIdleBehavior"));
		GAJCAICABIB<BehaviorSourceAsset>(Singleton<JIHMNDGPNMF>.Instance.PFBGFCKCJFC("MonsterMoveBehavior"));
	}

	public bool CEFACMAMGJM(UnityEngine.Object PDPDNNHGBML)
	{
		if (PDPDNNHGBML == null)
		{
			return false;
		}
		int instanceID = PDPDNNHGBML.GetInstanceID();
		if (BNPMDODJJHO.TryGetValue(instanceID, out var value))
		{
			return DEAGFOOGAHP(value.BELCOBHJFPH);
		}
		return false;
	}

	public void GBHJEKIGIJP()
	{
		try
		{
			ResourceSize resourceSize = null;
			resourceSize = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<ResourceSize>("Assets/ConfigPrefab/Config/ResourceSize.asset");
			if (!(resourceSize != null))
			{
				return;
			}
			foreach (ResourceReference character in resourceSize.Characters)
			{
				DAFBHGMHBHO.Add(character.path, character);
			}
			foreach (ResourceReference effect in resourceSize.Effects)
			{
				CMHEBNDFIAA.Add(effect.path, effect);
			}
			foreach (ResourceReference scene in resourceSize.Scenes)
			{
				IBIBAFFHECN.Add(scene.path, scene);
			}
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(resourceSize);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	public bool CCEDDMEILKB(string LJOKKHADJFE)
	{
		return ONEMBLHBDPN.ContainsKey(LJOKKHADJFE);
	}

	public void DEPNNPANIPE(HashSet<string> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ == null)
		{
			return;
		}
		if (ILEKFKKOMOE == null)
		{
			ILEKFKKOMOE = new HashSet<string>();
		}
		foreach (string item in JPFCMHEDDEJ)
		{
			if (!ILEKFKKOMOE.Contains(item))
			{
				ILEKFKKOMOE.Add(item);
				if (ONEMBLHBDPN.TryGetValue(item, out var value) && value.AMIMLJBHABN != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.LHFIFPPHKNI(value.AMIMLJBHABN);
				}
			}
		}
	}

	public long EKLEGKFHHJK()
	{
		long num = 0L;
		foreach (MDMCLGIIBFA value in ONEMBLHBDPN.Values)
		{
			num += value.OCIPEFDNGOB;
		}
		return num;
	}

	public void NICOKPIEMHN()
	{
		GCOIBHGFMOC();
	}

	protected override void OONPKLNIDAK()
	{
		GCOIBHGFMOC();
		ONEMBLHBDPN = null;
		BNPMDODJJHO = null;
		if (DAFBHGMHBHO != null)
		{
			DAFBHGMHBHO.Clear();
			DAFBHGMHBHO = null;
		}
		if (CMHEBNDFIAA != null)
		{
			CMHEBNDFIAA.Clear();
			CMHEBNDFIAA = null;
		}
		if (IBIBAFFHECN != null)
		{
			IBIBAFFHECN.Clear();
			IBIBAFFHECN = null;
		}
	}

	public bool DEAGFOOGAHP(UnityEngine.Object PDPDNNHGBML, bool MOOOGAHAPCN = false)
	{
		if (PDPDNNHGBML == null)
		{
			return false;
		}
		int instanceID = PDPDNNHGBML.GetInstanceID();
		if (BNPMDODJJHO.TryGetValue(instanceID, out var value))
		{
			return DEAGFOOGAHP(value.BELCOBHJFPH, MOOOGAHAPCN);
		}
		ICGIBJMKKJL.JDBICMFCDPD("该资源未通过DzAssetsManager加载：{0}，先不作处理", PDPDNNHGBML.name);
		return false;
	}

	public bool ADMOLIAFHJI(UnityEngine.Object PDPDNNHGBML)
	{
		if (PDPDNNHGBML != null && BNPMDODJJHO != null && BNPMDODJJHO.TryGetValue(PDPDNNHGBML.GetInstanceID(), out var value) && value.AMIMLJBHABN == PDPDNNHGBML)
		{
			return value.CJFFAAECAPD > 0;
		}
		return false;
	}

	private long PGCMAAPABCK(string LJOKKHADJFE)
	{
		long num = 0L;
		if (LJOKKHADJFE.EndsWith(".prefab"))
		{
			num = KKEEEKNMICM(LJOKKHADJFE, DAFBHGMHBHO);
			if (num == 0L)
			{
				num = KKEEEKNMICM(LJOKKHADJFE, CMHEBNDFIAA);
			}
			if (num == 0L)
			{
				ICGIBJMKKJL.JDBICMFCDPD("未统计{0}的资源引用大小!", LJOKKHADJFE);
			}
		}
		else if (!LJOKKHADJFE.EndsWith(".mesh") && !LJOKKHADJFE.EndsWith(".mat") && !LJOKKHADJFE.EndsWith(".controller"))
		{
			LJOKKHADJFE.EndsWith(".animCfg");
		}
		return num;
	}

	public T EOOJPPCBNLE<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return null;
		}
		MDMCLGIIBFA value = null;
		if (!ONEMBLHBDPN.TryGetValue(LJOKKHADJFE, out value))
		{
			value = new MDMCLGIIBFA(LJOKKHADJFE, IMOBCLCBEPF);
			value.OCIPEFDNGOB = PGCMAAPABCK(LJOKKHADJFE);
			ONEMBLHBDPN.Add(LJOKKHADJFE, value);
		}
		return value.EOOJPPCBNLE<T>();
	}

	public async Task<T> GAJCAICABIB<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return null;
		}
		MDMCLGIIBFA value = null;
		if (!ONEMBLHBDPN.TryGetValue(LJOKKHADJFE, out value))
		{
			value = new MDMCLGIIBFA(LJOKKHADJFE, IMOBCLCBEPF);
			value.OCIPEFDNGOB = PGCMAAPABCK(LJOKKHADJFE);
			ONEMBLHBDPN.Add(LJOKKHADJFE, value);
		}
		return await value.GAJCAICABIB<T>();
	}

	private void GCOIBHGFMOC()
	{
		if (ILEKFKKOMOE == null || ILEKFKKOMOE.Count == 0)
		{
			foreach (KeyValuePair<string, MDMCLGIIBFA> item in ONEMBLHBDPN)
			{
				item.Value.DEAGFOOGAHP(MOOOGAHAPCN: true);
			}
			ONEMBLHBDPN.Clear();
			BNPMDODJJHO.Clear();
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, MDMCLGIIBFA> item2 in ONEMBLHBDPN)
		{
			if (!ILEKFKKOMOE.Contains(item2.Key))
			{
				hashSet.Add(item2.Key);
			}
		}
		foreach (string item3 in hashSet)
		{
			MJECNOLENNH(item3, MOOOGAHAPCN: true);
		}
		ILEKFKKOMOE.Clear();
		ILEKFKKOMOE = null;
	}

	private bool BPKMFLLCMGM(string LJOKKHADJFE)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return false;
		}
		if (ILEKFKKOMOE == null || ILEKFKKOMOE.Count == 0)
		{
			return false;
		}
		return ILEKFKKOMOE.Contains(LJOKKHADJFE);
	}

	public Dictionary<string, long> KGOLGNIPGJI()
	{
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		foreach (KeyValuePair<string, MDMCLGIIBFA> item in ONEMBLHBDPN)
		{
			dictionary.Add(item.Key, item.Value.OCIPEFDNGOB);
		}
		return dictionary;
	}

	public async void KOPENHLFFMP<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null) where T : UnityEngine.Object
	{
		if (!string.IsNullOrEmpty(LJOKKHADJFE))
		{
			MDMCLGIIBFA value = null;
			if (!ONEMBLHBDPN.TryGetValue(LJOKKHADJFE, out value))
			{
				value = new MDMCLGIIBFA(LJOKKHADJFE, IMOBCLCBEPF);
				value.OCIPEFDNGOB = KKEEEKNMICM(LJOKKHADJFE, IBIBAFFHECN);
				ONEMBLHBDPN.Add(LJOKKHADJFE, value);
			}
			T val = await value.GAJCAICABIB<T>();
			if (null == val)
			{
				ICGIBJMKKJL.HCACLDKOOCC("path = " + LJOKKHADJFE + " 无法找到对应的资源 resource is NULL ");
			}
			JJKNCOLEFOO?.Invoke(LJOKKHADJFE, val, LCHDHKPOFMB);
		}
	}

	public void DEPNNPANIPE(HashSet<UnityEngine.Object> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ == null)
		{
			return;
		}
		if (ILEKFKKOMOE == null)
		{
			ILEKFKKOMOE = new HashSet<string>();
		}
		foreach (UnityEngine.Object item in JPFCMHEDDEJ)
		{
			int instanceID = item.GetInstanceID();
			if (BNPMDODJJHO.TryGetValue(instanceID, out var value) && value.AMIMLJBHABN != null)
			{
				ILEKFKKOMOE.Add(value.BELCOBHJFPH);
				Singleton<AHLDGDCHIPA>.Instance.LHFIFPPHKNI(value.AMIMLJBHABN);
			}
		}
	}
}
