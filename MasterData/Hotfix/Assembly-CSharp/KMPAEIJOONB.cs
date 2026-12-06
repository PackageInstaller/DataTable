using System.Collections.Generic;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal class KMPAEIJOONB : CJJDIKOABOG
{
	public enum EAOPBJKFFLH
	{
		CommandCenter = 1,
		Quest,
		OldDarkZone,
		Lobby
	}

	private Text DCLHIBHKHKB;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform OKMIHMEMAIL;

	private List<EDIICGIBCKP> DJNHCGGBDOF = new List<EDIICGIBCKP>();

	private List<GameObject> GFJHFJIODNJ = new List<GameObject>();

	protected override UniTask ABFGFMNBKDO()
	{
		OOBMAFNFHCM();
		return base.ABFGFMNBKDO();
	}

	public override void PHJNOONAKID(DNPKFIHHJJF DONIJOKCEHD)
	{
	}

	public override void OOBMAFNFHCM()
	{
		DCLHIBHKHKB.text = "mText_Name";
	}

	protected override UniTask HAPIHHEIADM()
	{
		return base.HAPIHHEIADM();
	}

	private void BFNKOOJIAPJ()
	{
		List<CDJCMGNOEGP> list = new List<CDJCMGNOEGP>();
		List<MMFEBKIBILJ> list2 = LKPKEOCIFAI.ACFDPJPIDLE.GetList();
		int count = list2.Count;
		for (int i = 0; i < count; i++)
		{
			uint num = list2.get_Item(i).IHCHOJFOAAJ;
			if (num != 3 || !Singleton<LCHCJLPEHJI>.Instance.DCLLBKHHCDG())
			{
				RepeatedField<uint> repeatedField = LKPKEOCIFAI.IBFFMBNKOCL.GetDataById(num).BJHIGAPDGBP;
				int count2 = repeatedField.Count;
				for (int j = 0; j < count2; j++)
				{
					uint num2 = repeatedField[j];
					CDJCMGNOEGP dataById = LKPKEOCIFAI.PHAIPDNNPHC.GetDataById(num2);
					list.Add(dataById);
				}
			}
		}
		int num3 = -1;
		DJNHCGGBDOF = new List<EDIICGIBCKP>();
		GFJHFJIODNJ = new List<GameObject>();
		MIPGMOJKKFA.GJLHJGOCJNJ gJLHJGOCJNJ = new MIPGMOJKKFA.GJLHJGOCJNJ();
		for (int k = 0; k < list.Count; k++)
		{
			CDJCMGNOEGP cDJCMGNOEGP = list.get_Item(k);
			if (num3 == -1 || num3 != cDJCMGNOEGP.PAPJDGEPNMB)
			{
				num3 = (int)cDJCMGNOEGP.PAPJDGEPNMB;
				MMFEBKIBILJ dataById2 = LKPKEOCIFAI.ACFDPJPIDLE.GetDataById(num3);
				GameObject gameObject = Object.Instantiate(OKMIHMEMAIL, FAALMOIFKAC.transform).gameObject;
				gameObject.transform.Find("GrpName/Text_Name").GetComponent<Text>().text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
				gameObject.SetActive(value: true);
				GFJHFJIODNJ.Add(gameObject);
			}
			EDIICGIBCKP eDIICGIBCKP;
			if (DJNHCGGBDOF.Count <= k || DJNHCGGBDOF.get_Item(k) == null)
			{
				eDIICGIBCKP = new EDIICGIBCKP();
				eDIICGIBCKP.BIPHEMFGAFD(FAALMOIFKAC.transform, null, CFMLCFCLMDO: false, k);
				DJNHCGGBDOF.Add(eDIICGIBCKP);
			}
			else
			{
				eDIICGIBCKP = DJNHCGGBDOF.get_Item(k);
			}
			gJLHJGOCJNJ.PAPJDGEPNMB = 4;
			gJLHJGOCJNJ.CHMBFLCLILL = cDJCMGNOEGP;
			gJLHJGOCJNJ.LOFOELMBDBM = cDJCMGNOEGP.LOFOELMBDBM.EFBNCCHMFCE;
			OOKFJGMHLJB nMMILDIJDLE = CIKOMNEDFOD as OOKFJGMHLJB;
			eDIICGIBCKP.PKBKGFGNFBL(gJLHJGOCJNJ, nMMILDIJDLE);
		}
	}

	protected override void IBFLLHDMMKE()
	{
		DJNHCGGBDOF.Clear();
		if (GFJHFJIODNJ != null)
		{
			foreach (GameObject item in GFJHFJIODNJ)
			{
				HNPDKPBBNJF.BGEOHDGJPOC(item);
			}
			GFJHFJIODNJ.Clear();
			GFJHFJIODNJ = null;
		}
		base.IBFLLHDMMKE();
	}

	public KMPAEIJOONB(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		OKMIHMEMAIL = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_KeyBoardTittleName");
		FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BFNKOOJIAPJ();
	}

	protected override void JCIJBBHKLCP()
	{
	}

	private uint FOLBEJIGNMM(DNPKFIHHJJF FGHHPIMCHHK)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
