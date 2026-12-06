using System.Collections.Generic;
using UnityEngine;

namespace SuperScrollView;

public class TreeViewDataSourceMgr : MonoBehaviour
{
	private List<FMPHKGBBPGG> OLKHBONGGHD = new List<FMPHKGBBPGG>();

	private static TreeViewDataSourceMgr BJNGHCLFJAL;

	private int INKKBGNJLBG = 20;

	private int FEOEDLEBALG = 30;

	public static TreeViewDataSourceMgr GMBACJEEACH
	{
		get
		{
			if (BJNGHCLFJAL == null)
			{
				BJNGHCLFJAL = Object.FindObjectOfType<TreeViewDataSourceMgr>();
			}
			return BJNGHCLFJAL;
		}
	}

	public int JPKGJAKAFDN => OLKHBONGGHD.Count;

	public int APLLGBDPBHP
	{
		get
		{
			int count = OLKHBONGGHD.Count;
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				num += OLKHBONGGHD.get_Item(i).KLDBLKOODBI;
			}
			return num;
		}
	}

	public void KBJHIMCKFOL(int FBLOLLOFEGM, int ELAKCFLCIJK)
	{
		if (FBLOLLOFEGM >= 0 && FBLOLLOFEGM < OLKHBONGGHD.Count)
		{
			List<MNBPLMIIKNL> fDGBEOLCCOH = OLKHBONGGHD.get_Item(FBLOLLOFEGM).FDGBEOLCCOH;
			MNBPLMIIKNL mNBPLMIIKNL = new MNBPLMIIKNL();
			mNBPLMIIKNL.IELMFHBLJPM = "New Added Item" + FBLOLLOFEGM + ":" + ELAKCFLCIJK;
			mNBPLMIIKNL.LHKBGLLHPHO = "Item Desc For " + mNBPLMIIKNL.IELMFHBLJPM;
			mNBPLMIIKNL.HOFCDIINLMJ = ResManager.GMBACJEEACH.IGOJMIDCBGK(Random.Range(0, 24));
			mNBPLMIIKNL.JNKDGFDHPIH = Random.Range(0, 6);
			mNBPLMIIKNL.JBPFKBMLMAK = Random.Range(20, 999);
			if (ELAKCFLCIJK < 0)
			{
				fDGBEOLCCOH.Insert(0, mNBPLMIIKNL);
			}
			else if (ELAKCFLCIJK >= fDGBEOLCCOH.Count)
			{
				fDGBEOLCCOH.Add(mNBPLMIIKNL);
			}
			else
			{
				fDGBEOLCCOH.Insert(ELAKCFLCIJK, mNBPLMIIKNL);
			}
		}
	}

	private void Awake()
	{
		LPGHBBNLIFA();
	}

	public void LPGHBBNLIFA()
	{
		MKDJKKKDPGJ();
	}

	public MNBPLMIIKNL NJFODLJEMBO(int FBLOLLOFEGM, int MAIFCIKKKLN)
	{
		return BIDHDBHGKKG(FBLOLLOFEGM)?.JBJILGPFMHJ(MAIFCIKKKLN);
	}

	private void MKDJKKKDPGJ()
	{
		OLKHBONGGHD.Clear();
		for (int i = 0; i < INKKBGNJLBG; i++)
		{
			FMPHKGBBPGG fMPHKGBBPGG = new FMPHKGBBPGG();
			fMPHKGBBPGG.IELMFHBLJPM = "Item" + i;
			fMPHKGBBPGG.HOFCDIINLMJ = ResManager.GMBACJEEACH.IGOJMIDCBGK(Random.Range(0, 24));
			OLKHBONGGHD.Add(fMPHKGBBPGG);
			int fEOEDLEBALG = FEOEDLEBALG;
			for (int j = 1; j <= fEOEDLEBALG; j++)
			{
				MNBPLMIIKNL mNBPLMIIKNL = new MNBPLMIIKNL();
				mNBPLMIIKNL.IELMFHBLJPM = "Item" + i + ":Child" + j;
				mNBPLMIIKNL.LHKBGLLHPHO = "Item Desc For " + mNBPLMIIKNL.IELMFHBLJPM;
				mNBPLMIIKNL.HOFCDIINLMJ = ResManager.GMBACJEEACH.IGOJMIDCBGK(Random.Range(0, 24));
				mNBPLMIIKNL.JNKDGFDHPIH = Random.Range(0, 6);
				mNBPLMIIKNL.JBPFKBMLMAK = Random.Range(20, 999);
				fMPHKGBBPGG.LNILLCFJMOJ(mNBPLMIIKNL);
			}
		}
	}

	public FMPHKGBBPGG BIDHDBHGKKG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OLKHBONGGHD.Count)
		{
			return null;
		}
		return OLKHBONGGHD.get_Item(JFDBEBMJNEE);
	}
}
