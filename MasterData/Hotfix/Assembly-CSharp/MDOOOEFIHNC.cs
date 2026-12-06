using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class MDOOOEFIHNC : FJDCCKGLNFK
{
	private Dictionary<Type, KNENPGBDCJE> NFKCCAFHNOD = new Dictionary<Type, KNENPGBDCJE>();

	private uint OFFCPFMDGMN;

	public Transform IIHMKDNGOAA;

	public uint OKNPJEMAEGG => OFFCPFMDGMN;

	public T HFDJAMHIMAA<T>() where T : KNENPGBDCJE
	{
		if (!NFKCCAFHNOD.ContainsKey(typeof(T)))
		{
			return null;
		}
		return (T)NFKCCAFHNOD.get_Item(typeof(T));
	}

	public Dictionary<Type, KNENPGBDCJE> DEOEEOELGGA()
	{
		return NFKCCAFHNOD;
	}

	public void CKPLAPNHCJK()
	{
		ALFEAOLLACP();
		foreach (KeyValuePair<Type, KNENPGBDCJE> item in NFKCCAFHNOD)
		{
			item.Value.ALFEAOLLACP();
		}
	}

	public void KDKIIMDDIBM<T>() where T : KNENPGBDCJE
	{
		if (!NFKCCAFHNOD.ContainsKey(typeof(T)))
		{
			T val = (T)Activator.CreateInstance(typeof(T));
			NFKCCAFHNOD.set_Item(typeof(T), (KNENPGBDCJE)val);
			val.AGFOOEIJDHF = this;
		}
	}

	public void IGGPAILHDAB(ACKOOLJKGCD ILCDDLDDHCM, object AAIHONDHEGA = null)
	{
		BMNMJMKGFPA(ILCDDLDDHCM, AAIHONDHEGA);
	}

	public void GGMBBFPLMHH()
	{
		foreach (KeyValuePair<Type, KNENPGBDCJE> item in NFKCCAFHNOD)
		{
			item.Value.EPAEMFLAKDN();
		}
		EPAEMFLAKDN();
	}

	public void EFOFNHDAKPN()
	{
		foreach (KeyValuePair<Type, KNENPGBDCJE> item in NFKCCAFHNOD)
		{
			item.Value.NEDOHJNOELF();
		}
		NEDOHJNOELF();
	}

	public void EIKOCMPDBCG(float PHLIBECGKMO)
	{
		foreach (KeyValuePair<Type, KNENPGBDCJE> item in NFKCCAFHNOD)
		{
			item.Value.ODMOPHHJKIN(PHLIBECGKMO);
		}
		ODMOPHHJKIN(PHLIBECGKMO);
	}

	public void Update(float PHLIBECGKMO)
	{
		LKOLLIOIEBI(PHLIBECGKMO);
		foreach (KeyValuePair<Type, KNENPGBDCJE> item in NFKCCAFHNOD)
		{
			item.Value.LKOLLIOIEBI(PHLIBECGKMO);
		}
	}

	public abstract void EEOPEAFLOCC();

	public void FKBEHNIDJED()
	{
		foreach (KeyValuePair<Type, KNENPGBDCJE> item in NFKCCAFHNOD)
		{
			item.Value.PPDFDNHBAIB();
		}
		PPDFDNHBAIB();
	}

	private void BMNMJMKGFPA(ACKOOLJKGCD ILCDDLDDHCM, object AAIHONDHEGA = null)
	{
		foreach (KeyValuePair<Type, KNENPGBDCJE> item in NFKCCAFHNOD)
		{
			item.Value.MGNDPPLEBDM(ILCDDLDDHCM, AAIHONDHEGA);
		}
		MGNDPPLEBDM(ILCDDLDDHCM, AAIHONDHEGA);
	}

	public void LPGHBBNLIFA(uint IHCHOJFOAAJ)
	{
		OFFCPFMDGMN = IHCHOJFOAAJ;
		foreach (KeyValuePair<Type, KNENPGBDCJE> item in NFKCCAFHNOD)
		{
			item.Value.LPGHBBNLIFA(this);
		}
		FAGHHFMMNLH();
	}

	public void EIDLOJHHFPH(FBHGKEFNKJO ILCDDLDDHCM, MDOOOEFIHNC FEJNILNCPEL, object AAIHONDHEGA = null)
	{
		foreach (KeyValuePair<Type, KNENPGBDCJE> item in NFKCCAFHNOD)
		{
			item.Value.BMMBONAJGPO(ILCDDLDDHCM, FEJNILNCPEL, AAIHONDHEGA);
		}
		BMMBONAJGPO(ILCDDLDDHCM, FEJNILNCPEL, AAIHONDHEGA);
	}
}
