using System;
using LogEngine;

public abstract class FNFNOJCMFAF<T, TEntityType, EEventType> : HCPLCPAHLFI where T : HCPLCPAHLFI, new() where TEntityType : Enum where EEventType : Enum
{
	private static T MJOMJIHFBFF;

	public static T IMEHFOJFKKB
	{
		get
		{
			if (MJOMJIHFBFF == null)
			{
				LoggerHelper.Error("请先调用 CreateWorld 接口创建实例");
				return null;
			}
			return MJOMJIHFBFF;
		}
	}

	public EFEFHGMPOHN BBFDDONONDH(TEntityType DEEFGAJACKE, string OHOBGIGFMNL)
	{
		return BBFDDONONDH(ANEELCHEKFD, DEEFGAJACKE, OHOBGIGFMNL);
	}

	public void MNNKBCJFLHO(EEventType DEEFGAJACKE, Action<EFEFHGMPOHN, object> LBMGENDDBAI)
	{
		LIBKOBENJJJ(NKGHNHJAMHN: false, (uint)DEEFGAJACKE.GetHashCode(), LBMGENDDBAI);
	}

	public bool PCIACAFKJBB(EEventType DEEFGAJACKE, Action<EFEFHGMPOHN, object> LBMGENDDBAI)
	{
		return PCIACAFKJBB(NKGHNHJAMHN: false, (uint)DEEFGAJACKE.GetHashCode(), LBMGENDDBAI);
	}

	public static T JPMJBDBCNOO()
	{
		if (MJOMJIHFBFF != null)
		{
			LoggerHelper.Error("重复创建World：" + typeof(T));
			return null;
		}
		return new T();
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		MJOMJIHFBFF = null;
	}

	public EFEFHGMPOHN BBFDDONONDH(EFEFHGMPOHN NMMILDIJDLE, TEntityType DEEFGAJACKE, string OHOBGIGFMNL)
	{
		return BBFDDONONDH(NMMILDIJDLE, (uint)DEEFGAJACKE.GetHashCode(), OHOBGIGFMNL);
	}

	public override void LPGHBBNLIFA()
	{
		MJOMJIHFBFF = this as T;
		base.LPGHBBNLIFA();
	}

	public void LGOJLLJNIMG(EEventType DEEFGAJACKE, EFEFHGMPOHN DKCCIKDMMLJ, object LCHDHKPOFMB = null)
	{
		LGOJLLJNIMG(NKGHNHJAMHN: false, (uint)DEEFGAJACKE.GetHashCode(), DKCCIKDMMLJ, LCHDHKPOFMB);
	}
}
