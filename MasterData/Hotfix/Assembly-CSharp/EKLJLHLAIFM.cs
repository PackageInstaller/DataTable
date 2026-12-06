using System.Collections.Generic;
using Google.Protobuf.Collections;

public class EKLJLHLAIFM
{
	private List<NDHMMAOAIGH> EGAHIICBJMO;

	public void KNGJGKOHOAJ(RepeatedField<CIDGKELKDDP> NLNIODAMACF)
	{
		int count = NLNIODAMACF.Count;
		int count2 = EGAHIICBJMO.Count;
		if (count > count2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("服务器编队组长度{0}大于本地编队组最大长度{1}(应该是要保持一致的)，可能会有某些编队信息不显示", count, count2);
		}
		for (int i = 0; i < count && i <= count2; i++)
		{
			CIDGKELKDDP pLDJKAJNLNA = NLNIODAMACF[i];
			NDHMMAOAIGH nDHMMAOAIGH = EGAHIICBJMO.get_Item(i);
			uint iHCHOJFOAAJ = (uint)(i + 1);
			nDHMMAOAIGH.KNGJGKOHOAJ(iHCHOJFOAAJ, pLDJKAJNLNA);
		}
	}

	public bool BBIIHNEJOEK(ulong OBPCDBEKMAJ)
	{
		if (EGAHIICBJMO == null || EGAHIICBJMO.Count == 0)
		{
			return false;
		}
		foreach (NDHMMAOAIGH item in EGAHIICBJMO)
		{
			if (item.NAFHLCKEDAB(OBPCDBEKMAJ, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public NDHMMAOAIGH DOGGHHLEOJJ(int HGBKGKIJFCN)
	{
		if (HGBKGKIJFCN >= EGAHIICBJMO.Count)
		{
			ICGIBJMKKJL.HCACLDKOOCC("获取编队失败, getIndex:{0}, teamMax:{1}", HGBKGKIJFCN, EGAHIICBJMO.Count);
			return null;
		}
		return NDHMMAOAIGH.CFNAOEAFCEB(EGAHIICBJMO.get_Item(HGBKGKIJFCN));
	}

	public bool AMDDKDDOEMO(ulong GNJBJFIDANB)
	{
		foreach (NDHMMAOAIGH item in EGAHIICBJMO)
		{
			if (item.BIPDOCBNPNF(GNJBJFIDANB) != 0)
			{
				return true;
			}
		}
		return false;
	}

	public void DAKGBBBAFLB(uint GNICMPBBMDI, string MCCEHDCKAIO)
	{
		int hGBKGKIJFCN = (int)(GNICMPBBMDI - 1);
		BFDCKDFPLCC(hGBKGKIJFCN).PMDNALODJLM(MCCEHDCKAIO);
	}

	public void IGAJNBIAJIL(uint GLMHFKJLMDP, FFEFCPKIPME PMGFDNOICDB)
	{
		foreach (NDHMMAOAIGH item in EGAHIICBJMO)
		{
			item.KAMFALIBBKJ(GLMHFKJLMDP, PMGFDNOICDB);
		}
	}

	public NDHMMAOAIGH BFDCKDFPLCC(int HGBKGKIJFCN)
	{
		if (HGBKGKIJFCN >= EGAHIICBJMO.Count)
		{
			ICGIBJMKKJL.HCACLDKOOCC("获取编队失败, getIndex:{0}, teamMax:{1}", HGBKGKIJFCN, EGAHIICBJMO.Count);
			return null;
		}
		return EGAHIICBJMO.get_Item(HGBKGKIJFCN);
	}

	public EKLJLHLAIFM(int FIABOKFOKKA, int FMHGHGODAHL)
	{
		EGAHIICBJMO = new List<NDHMMAOAIGH>(FIABOKFOKKA);
		for (int i = 0; i < FIABOKFOKKA; i++)
		{
			NDHMMAOAIGH item = new NDHMMAOAIGH(FMHGHGODAHL, i + 1);
			EGAHIICBJMO.Add(item);
		}
	}

	public bool GCPONEHHOHB(ulong GNJBJFIDANB)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void GHAKOOGJLIC(EDFGJMGKDOL IHIJNGMLPPK)
	{
		foreach (NDHMMAOAIGH item in EGAHIICBJMO)
		{
			item.HBMKLNMCMBP(IHIJNGMLPPK);
		}
	}

	public bool KAKONPFADAI(ulong EICKOKPLAJM)
	{
		if (EGAHIICBJMO == null || EGAHIICBJMO.Count == 0)
		{
			return false;
		}
		foreach (NDHMMAOAIGH item in EGAHIICBJMO)
		{
			if (item.FLBIBMBOBPK(EICKOKPLAJM, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public int LNCEEEKAGBJ()
	{
		return EGAHIICBJMO.Count;
	}

	public void IMEBBMDGFAK(OCNOMOMHIJC IHIJNGMLPPK)
	{
		foreach (NDHMMAOAIGH item in EGAHIICBJMO)
		{
			item.IMEBBMDGFAK(IHIJNGMLPPK);
		}
	}

	public void FOCBKFMICPA(uint GNICMPBBMDI, CIDGKELKDDP GNJGHNDIPMJ)
	{
		int hGBKGKIJFCN = (int)(GNICMPBBMDI - 1);
		BFDCKDFPLCC(hGBKGKIJFCN).KNGJGKOHOAJ(GNICMPBBMDI, GNJGHNDIPMJ);
	}

	public void FFOHFEOBDNL(RepeatedField<DLPPKGMLIID> KCPAKKCAGGE)
	{
		foreach (NDHMMAOAIGH item in EGAHIICBJMO)
		{
			item.FFOHFEOBDNL(KCPAKKCAGGE);
		}
	}
}
