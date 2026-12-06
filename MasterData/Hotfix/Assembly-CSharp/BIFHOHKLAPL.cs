using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class BIFHOHKLAPL : APHFKCMIALK
{
	private Queue<IMHOCDOPHBO> NGBNHANJFGH = new Queue<IMHOCDOPHBO>();

	protected override float PCJJKIHNMGO()
	{
		return 1f;
	}

	private void JAOICPCCGPA()
	{
		Resources.UnloadUnusedAssets();
		HHJFKIFEALP();
	}

	protected override void HPEMFOAJBLD()
	{
		NGBNHANJFGH.Clear();
		foreach (IMHOCDOPHBO item in Singleton<DAKEBNIBNDP>.Instance.EEDOHLAAKJD)
		{
			NGBNHANJFGH.Enqueue(item);
		}
		Singleton<DAKEBNIBNDP>.Instance.EEDOHLAAKJD.Clear();
		Singleton<DAKEBNIBNDP>.Instance.NEOILLPPEOP();
		Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB = null;
		NOJBHHLNPFK();
	}

	private void NOJBHHLNPFK()
	{
		if (NGBNHANJFGH.Count == 0)
		{
			JAOICPCCGPA();
			return;
		}
		IMHOCDOPHBO iMHOCDOPHBO = NGBNHANJFGH.Dequeue();
		if (iMHOCDOPHBO == null)
		{
			NOJBHHLNPFK();
			return;
		}
		try
		{
			iMHOCDOPHBO.AFJJDKBNKKI();
			Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(iMHOCDOPHBO.DMLAAAJAFLL?.NKLOIHCAJOG);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(string.Concat(new object[4] { "UnLoadScene ", iMHOCDOPHBO.OPAIOHOAACK, " Error:", ex }));
		}
		NOJBHHLNPFK();
	}

	protected override void PFHHDCLAEDL()
	{
		base.PFHHDCLAEDL();
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB != null)
		{
			Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.KGFEJLIAKFG();
		}
		foreach (IMHOCDOPHBO item in Singleton<DAKEBNIBNDP>.Instance.EEDOHLAAKJD)
		{
			item.KGFEJLIAKFG();
		}
	}

	protected override void EANFJGHKCNK()
	{
	}
}
