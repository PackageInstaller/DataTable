using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using LogEngine;

public class KCFANEKNEHK
{
	[CompilerGenerated]
	private int GCDJOBBEGLA__BackingField;

	public RepeatedField<uint> NNLNCDFHMCM = new RepeatedField<uint>();

	public uint NJPHIOHJBJJ;

	public List<EOICOPLMKAL> FJJCGMPCCFB;

	public bool BDFCKFKNCJN;

	public int GBDOJHNLANF
	{
		[CompilerGenerated]
		get
		{
			return GCDJOBBEGLA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCDJOBBEGLA__BackingField = value;
		}
	}

	public int FKDMDGBGHLF()
	{
		for (int i = 0; i < NNLNCDFHMCM.Count; i++)
		{
			if (NNLNCDFHMCM[i] != 0)
			{
				return i;
			}
		}
		return -1;
	}

	public (bool, int) NFFFPGENLKB(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return (false, 0);
		}
		int num = NNLNCDFHMCM.IndexOf(GLMHFKJLMDP);
		return (num != -1, num);
	}

	public CIPKODKGAOE LAGPOJIDAFE(int CNIAKPFKFJF)
	{
		if (BDFCKFKNCJN)
		{
			return CIPKODKGAOE.BeReady;
		}
		bool flag = false;
		int count = NNLNCDFHMCM.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = FJJCGMPCCFB.get_Item(i);
			if (eOICOPLMKAL != null)
			{
				num++;
				if (!ODCOIAKIDED.ANEHJMLGDEG(CNIAKPFKFJF, eOICOPLMKAL.JJDBINEHHEK))
				{
					flag = true;
				}
			}
		}
		if (count != num)
		{
			return CIPKODKGAOE.UnderNumber;
		}
		if (flag)
		{
			return CIPKODKGAOE.UnderLevel;
		}
		return CIPKODKGAOE.BeReady;
	}

	public int LOGFDMFPNFI()
	{
		int num = 0;
		for (int i = 0; i < NNLNCDFHMCM.Count; i++)
		{
			if (NNLNCDFHMCM[i] != 0)
			{
				num++;
			}
		}
		return num;
	}

	public static KCFANEKNEHK LPOOPOALEEM(int ENPGNJGALOD)
	{
		KCFANEKNEHK kCFANEKNEHK = new KCFANEKNEHK(ENPGNJGALOD);
		kCFANEKNEHK.BDFCKFKNCJN = false;
		kCFANEKNEHK.FJJCGMPCCFB = new List<EOICOPLMKAL>();
		for (int i = 0; i < ENPGNJGALOD; i++)
		{
			kCFANEKNEHK.NNLNCDFHMCM.Add(0u);
			kCFANEKNEHK.FJJCGMPCCFB.Add(null);
		}
		kCFANEKNEHK.NJPHIOHJBJJ = kCFANEKNEHK.NNLNCDFHMCM[0];
		return kCFANEKNEHK;
	}

	public EOICOPLMKAL ALCNJAGPAHM(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= FJJCGMPCCFB.Count)
		{
			LoggerHelper.ErrorFormat("out of array,index:{0}", JFDBEBMJNEE);
			return null;
		}
		return FJJCGMPCCFB.get_Item(JFDBEBMJNEE);
	}

	private KCFANEKNEHK(int ENPGNJGALOD)
	{
		GBDOJHNLANF = ENPGNJGALOD;
	}

	public RepeatedField<uint> OPKEHBEIJJK()
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		for (int i = 0; i < NNLNCDFHMCM.Count; i++)
		{
			if (NNLNCDFHMCM[i] != 0)
			{
				repeatedField.Add(NNLNCDFHMCM[i]);
			}
		}
		return repeatedField;
	}

	public void HMKMEKMCCEH()
	{
		if (BDFCKFKNCJN)
		{
			ICGIBJMKKJL.HCACLDKOOCC("应该不会有此情况!!");
			return;
		}
		for (int i = 0; i < NNLNCDFHMCM.Count; i++)
		{
			NNLNCDFHMCM[i] = 0u;
		}
		for (int j = 0; j < FJJCGMPCCFB.Count; j++)
		{
			FJJCGMPCCFB.set_Item(j, (EOICOPLMKAL)null);
		}
		NJPHIOHJBJJ = 0u;
	}

	public static KCFANEKNEHK KEOHCGODJBM(List<EOICOPLMKAL> PENBKGDBKDB, bool GEKEBBMFKJH = false)
	{
		KCFANEKNEHK kCFANEKNEHK = new KCFANEKNEHK(PENBKGDBKDB.Count);
		kCFANEKNEHK.BDFCKFKNCJN = GEKEBBMFKJH;
		kCFANEKNEHK.FJJCGMPCCFB = PENBKGDBKDB;
		for (int i = 0; i < PENBKGDBKDB.Count; i++)
		{
			if (PENBKGDBKDB.get_Item(i) == null)
			{
				kCFANEKNEHK.NNLNCDFHMCM.Add(0u);
				continue;
			}
			uint item = (uint)PENBKGDBKDB.get_Item(i).ABJMLBBDLJF;
			kCFANEKNEHK.NNLNCDFHMCM.Add(item);
		}
		kCFANEKNEHK.NJPHIOHJBJJ = kCFANEKNEHK.NNLNCDFHMCM[0];
		return kCFANEKNEHK;
	}

	public bool DPMMMPNPMNC(uint FEEFMPNHIOM)
	{
		bool result = true;
		for (int i = 0; i < NNLNCDFHMCM.Count; i++)
		{
			if (NNLNCDFHMCM[i] != 0)
			{
				uint num = NNLNCDFHMCM[i];
				if (!EOICOPLMKAL.OMGACANCKJM(LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num).FEEFMPNHIOM, FEEFMPNHIOM))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public bool JPBDFEOHKOH(EOICOPLMKAL KHPNDKKKENF, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= FJJCGMPCCFB.Count)
		{
			LoggerHelper.ErrorFormat("out of array,index:{0}", JFDBEBMJNEE);
			return false;
		}
		uint num = (uint)KHPNDKKKENF.IHCHOJFOAAJ;
		(bool, int) tuple = NFFFPGENLKB(num);
		var (flag, _) = tuple;
		if (JFDBEBMJNEE == 0)
		{
			NJPHIOHJBJJ = num;
		}
		EOICOPLMKAL eOICOPLMKAL = ALCNJAGPAHM(JFDBEBMJNEE);
		if (!flag)
		{
			FJJCGMPCCFB.set_Item(JFDBEBMJNEE, KHPNDKKKENF);
			NNLNCDFHMCM[JFDBEBMJNEE] = num;
			return eOICOPLMKAL != null;
		}
		int item = tuple.Item2;
		FJJCGMPCCFB.set_Item(JFDBEBMJNEE, KHPNDKKKENF);
		NNLNCDFHMCM[JFDBEBMJNEE] = num;
		FJJCGMPCCFB.set_Item(item, eOICOPLMKAL);
		NNLNCDFHMCM[item] = (uint)(eOICOPLMKAL?.IHCHOJFOAAJ ?? 0);
		return eOICOPLMKAL != null;
	}

	public int GCAGCPEHKJB()
	{
		return NNLNCDFHMCM.Count;
	}

	public uint EKJCHLDBMOM(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= NNLNCDFHMCM.Count)
		{
			LoggerHelper.ErrorFormat("out of array,index:{0}", JFDBEBMJNEE);
			return 0u;
		}
		return NNLNCDFHMCM[JFDBEBMJNEE];
	}
}
