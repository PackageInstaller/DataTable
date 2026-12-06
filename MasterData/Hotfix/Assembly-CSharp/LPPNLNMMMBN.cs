using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;

public class LPPNLNMMMBN : Singleton<LPPNLNMMMBN>
{
	public uint KCILCAOAGPJ;

	private Dictionary<Type, List<MDOOOEFIHNC>> BIDAOKJLHHC = new Dictionary<Type, List<MDOOOEFIHNC>>();

	private Dictionary<uint, MDOOOEFIHNC> FBIBPGLCMKC = new Dictionary<uint, MDOOOEFIHNC>();

	public Transform LMJPLGAGIJI;

	public Transform KPKDKNCECHP;

	public Transform NFIFMMAJEGP;

	public Transform KCDLHCEAJDF;

	public List<MIDCHPOCOAJ> JJLKFNOKFDD => (from e in FBIBPGLCMKC
		where e.Value is MIDCHPOCOAJ
		select e.Value as MIDCHPOCOAJ).ToList();

	public void NPDMGKJOMDO()
	{
		LMJPLGAGIJI = new GameObject("[Chess Pool]").transform;
		KPKDKNCECHP = new GameObject("[Chess Alive Entities]").transform;
		NFIFMMAJEGP = new GameObject("[Chess Tiles]").transform;
		KCDLHCEAJDF = new GameObject("[Chess Bullets]").transform;
	}

	public AKJAHNFLLBL PDBAEFGFGNI(uint MGOBOLANHOA)
	{
		AKJAHNFLLBL aKJAHNFLLBL = NCHDCFEKAJJ<AKJAHNFLLBL>();
		aKJAHNFLLBL.MGOBOLANHOA = MGOBOLANHOA;
		aKJAHNFLLBL.IIHMKDNGOAA.SetParent(NFIFMMAJEGP);
		aKJAHNFLLBL.IIHMKDNGOAA.MDCAEBBOIKK();
		aKJAHNFLLBL.LPGHBBNLIFA(KCILCAOAGPJ);
		return aKJAHNFLLBL;
	}

	public T GLLIKONOBNF<T>(uint IMMJDDPMPDO) where T : MIDCHPOCOAJ
	{
		T val = NCHDCFEKAJJ<T>();
		val.IMMJDDPMPDO = IMMJDDPMPDO;
		val.IIHMKDNGOAA.SetParent(KPKDKNCECHP);
		val.IIHMKDNGOAA.MDCAEBBOIKK();
		val.LPGHBBNLIFA(KCILCAOAGPJ);
		return val;
	}

	public LAFMNFPADBK HNMJBKBDHFH(uint IMMJDDPMPDO)
	{
		LAFMNFPADBK lAFMNFPADBK = NCHDCFEKAJJ<LAFMNFPADBK>();
		lAFMNFPADBK.IMMJDDPMPDO = IMMJDDPMPDO;
		lAFMNFPADBK.IIHMKDNGOAA.SetParent(KCDLHCEAJDF);
		lAFMNFPADBK.IIHMKDNGOAA.MDCAEBBOIKK();
		lAFMNFPADBK.LPGHBBNLIFA(KCILCAOAGPJ);
		return lAFMNFPADBK;
	}

	public void JLDPLJCDHDO(uint GGMPCHAPOFM)
	{
		bool flag = FBIBPGLCMKC.TryGetValue(GGMPCHAPOFM, out var value);
		if (flag)
		{
			FBIBPGLCMKC.Remove(GGMPCHAPOFM);
			value.FKBEHNIDJED();
			value.IIHMKDNGOAA.SetParent(LMJPLGAGIJI);
			Type type = flag.GetType();
			if (!BIDAOKJLHHC.ContainsKey(type))
			{
				BIDAOKJLHHC.Add(type, new List<MDOOOEFIHNC>());
			}
			BIDAOKJLHHC.get_Item(type).Add(value);
		}
	}

	private T NCHDCFEKAJJ<T>() where T : MDOOOEFIHNC
	{
		Type typeFromHandle = typeof(T);
		KCILCAOAGPJ++;
		T val;
		if (BIDAOKJLHHC.ContainsKey(typeFromHandle) && BIDAOKJLHHC.get_Item(typeFromHandle).Count > 0)
		{
			val = BIDAOKJLHHC.get_Item(typeFromHandle).get_Item(0) as T;
			BIDAOKJLHHC.get_Item(typeFromHandle).Remove(val);
		}
		else
		{
			val = Activator.CreateInstance(typeFromHandle) as T;
			val.IIHMKDNGOAA = new GameObject().transform;
		}
		val.EEOPEAFLOCC();
		FBIBPGLCMKC.Add(KCILCAOAGPJ, val);
		return val;
	}

	public void JLDPLJCDHDO<T>(T DKCCIKDMMLJ) where T : MDOOOEFIHNC
	{
		FBIBPGLCMKC.Remove(DKCCIKDMMLJ.OKNPJEMAEGG);
		DKCCIKDMMLJ.FKBEHNIDJED();
		DKCCIKDMMLJ.GGMBBFPLMHH();
		DKCCIKDMMLJ.IIHMKDNGOAA.SetParent(LMJPLGAGIJI);
		if (!BIDAOKJLHHC.ContainsKey(typeof(T)))
		{
			BIDAOKJLHHC.Add(typeof(T), new List<MDOOOEFIHNC>());
		}
		BIDAOKJLHHC.get_Item(typeof(T)).Add(DKCCIKDMMLJ);
	}

	public void GCOIBHGFMOC()
	{
		UnityEngine.Object.Destroy(LMJPLGAGIJI.gameObject);
		UnityEngine.Object.Destroy(KPKDKNCECHP.gameObject);
		UnityEngine.Object.Destroy(NFIFMMAJEGP.gameObject);
		UnityEngine.Object.Destroy(KCDLHCEAJDF.gameObject);
		BIDAOKJLHHC.Clear();
		FBIBPGLCMKC.Clear();
	}
}
