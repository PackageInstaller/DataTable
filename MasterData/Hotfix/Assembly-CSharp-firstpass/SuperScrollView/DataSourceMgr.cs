using System;
using System.Collections.Generic;
using UnityEngine;

namespace SuperScrollView;

public class DataSourceMgr : MonoBehaviour
{
	private List<MNBPLMIIKNL> OLKHBONGGHD = new List<MNBPLMIIKNL>();

	private Action PLNGHLPOMPH;

	private Action DMMOOHDHAAF;

	private int DELEBKBLLGM = 20;

	private float ANMHHLKGPHJ;

	private float FBPMONOFBHG;

	private bool BKHILKFDBGC;

	private bool NMMHKLNHNFC;

	public int mTotalDataCount = 10000;

	private static DataSourceMgr BJNGHCLFJAL;

	public static DataSourceMgr GMBACJEEACH
	{
		get
		{
			if (BJNGHCLFJAL == null)
			{
				BJNGHCLFJAL = UnityEngine.Object.FindObjectOfType<DataSourceMgr>();
			}
			return BJNGHCLFJAL;
		}
	}

	public int HKCELMFCHDO => OLKHBONGGHD.Count;

	public bool MCJEMHDEFLI()
	{
		int count = OLKHBONGGHD.Count;
		OLKHBONGGHD.RemoveAll((MNBPLMIIKNL it) => it.MAHLFALBJDP);
		return count != OLKHBONGGHD.Count;
	}

	public MNBPLMIIKNL JCOOHCJKHOI(int KOKKEMABOMA)
	{
		int count = OLKHBONGGHD.Count;
		for (int i = 0; i < count; i++)
		{
			if (OLKHBONGGHD.get_Item(i).HHIGMHJBDFC == KOKKEMABOMA)
			{
				return OLKHBONGGHD.get_Item(i);
			}
		}
		return null;
	}

	public MNBPLMIIKNL BIDHDBHGKKG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OLKHBONGGHD.Count)
		{
			return null;
		}
		return OLKHBONGGHD.get_Item(JFDBEBMJNEE);
	}

	private void MKDJKKKDPGJ()
	{
		OLKHBONGGHD.Clear();
		for (int i = 0; i < mTotalDataCount; i++)
		{
			MNBPLMIIKNL mNBPLMIIKNL = new MNBPLMIIKNL();
			mNBPLMIIKNL.HHIGMHJBDFC = i;
			mNBPLMIIKNL.IELMFHBLJPM = "Item" + i;
			mNBPLMIIKNL.LHKBGLLHPHO = "Item Desc For Item " + i;
			mNBPLMIIKNL.HOFCDIINLMJ = ResManager.GMBACJEEACH.IGOJMIDCBGK(UnityEngine.Random.Range(0, 24));
			mNBPLMIIKNL.JNKDGFDHPIH = UnityEngine.Random.Range(0, 6);
			mNBPLMIIKNL.JBPFKBMLMAK = UnityEngine.Random.Range(20, 999);
			mNBPLMIIKNL.MAHLFALBJDP = false;
			mNBPLMIIKNL.MDFDOPJPJCL = false;
			OLKHBONGGHD.Add(mNBPLMIIKNL);
		}
	}

	public void FIFGJCGKJKM(Action NKKENFGJANI)
	{
		FBPMONOFBHG = 1f;
		PLNGHLPOMPH = NKKENFGJANI;
		BKHILKFDBGC = true;
	}

	private void Awake()
	{
		LPGHBBNLIFA();
	}

	public void FCKMNGJCEGC()
	{
		int count = OLKHBONGGHD.Count;
		for (int i = 0; i < count; i++)
		{
			OLKHBONGGHD.get_Item(i).MAHLFALBJDP = true;
		}
	}

	private void KMEOODGNDME()
	{
		int count = OLKHBONGGHD.Count;
		for (int i = 0; i < DELEBKBLLGM; i++)
		{
			int num = i + count;
			MNBPLMIIKNL mNBPLMIIKNL = new MNBPLMIIKNL();
			mNBPLMIIKNL.HHIGMHJBDFC = num;
			mNBPLMIIKNL.IELMFHBLJPM = "Item" + num;
			mNBPLMIIKNL.LHKBGLLHPHO = "Item Desc For Item " + num;
			mNBPLMIIKNL.HOFCDIINLMJ = ResManager.GMBACJEEACH.IGOJMIDCBGK(UnityEngine.Random.Range(0, 24));
			mNBPLMIIKNL.JNKDGFDHPIH = UnityEngine.Random.Range(0, 6);
			mNBPLMIIKNL.JBPFKBMLMAK = UnityEngine.Random.Range(20, 999);
			mNBPLMIIKNL.MAHLFALBJDP = false;
			mNBPLMIIKNL.MDFDOPJPJCL = false;
			OLKHBONGGHD.Add(mNBPLMIIKNL);
		}
		mTotalDataCount = OLKHBONGGHD.Count;
	}

	public void Update()
	{
		if (BKHILKFDBGC)
		{
			FBPMONOFBHG -= Time.deltaTime;
			if (FBPMONOFBHG <= 0f)
			{
				BKHILKFDBGC = false;
				MKDJKKKDPGJ();
				if (PLNGHLPOMPH != null)
				{
					PLNGHLPOMPH();
				}
			}
		}
		if (!NMMHKLNHNFC)
		{
			return;
		}
		ANMHHLKGPHJ -= Time.deltaTime;
		if (ANMHHLKGPHJ <= 0f)
		{
			NMMHKLNHNFC = false;
			KMEOODGNDME();
			if (DMMOOHDHAAF != null)
			{
				DMMOOHDHAAF();
			}
		}
	}

	public void CMJDIDNEAED(int CCFNJIAIHMB)
	{
		mTotalDataCount = CCFNJIAIHMB;
		MKDJKKKDPGJ();
	}

	public void MDCJPMALCKA(int BPHCLKPIEIK, int HDKLGMDAHAF)
	{
		MNBPLMIIKNL value = OLKHBONGGHD.get_Item(BPHCLKPIEIK);
		MNBPLMIIKNL value2 = OLKHBONGGHD.get_Item(HDKLGMDAHAF);
		OLKHBONGGHD.set_Item(BPHCLKPIEIK, value2);
		OLKHBONGGHD.set_Item(HDKLGMDAHAF, value);
	}

	public void COOJBPBHPBI(int JFDBEBMJNEE, MNBPLMIIKNL DMLAAAJAFLL)
	{
		OLKHBONGGHD.Insert(JFDBEBMJNEE, DMLAAAJAFLL);
	}

	public void LPGHBBNLIFA()
	{
		MKDJKKKDPGJ();
	}

	public void DAOJPPHNMNE(int JFDBEBMJNEE)
	{
		OLKHBONGGHD.RemoveAt(JFDBEBMJNEE);
	}

	public void BBACOEICAJE(int EAANOPPNLML, Action EMANBDCDGPE)
	{
		DELEBKBLLGM = EAANOPPNLML;
		ANMHHLKGPHJ = 1f;
		DMMOOHDHAAF = EMANBDCDGPE;
		NMMHKLNHNFC = true;
	}

	public void PLEDCHMGICN()
	{
		int count = OLKHBONGGHD.Count;
		for (int i = 0; i < count; i++)
		{
			OLKHBONGGHD.get_Item(i).MAHLFALBJDP = false;
		}
	}
}
