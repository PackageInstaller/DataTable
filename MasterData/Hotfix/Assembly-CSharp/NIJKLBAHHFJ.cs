using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class NIJKLBAHHFJ : LCJIEFKDFPH
{
	public Transform KMJIHGABOMM;

	private Transform JMBFKJEHCFL;

	private Transform NFKIDPLLFGA;

	private Transform JDDFHDLEILD;

	private Transform GFKAKJMGIHB;

	private Transform GMPONOBNPGF;

	private Transform JPDJHJOGAEP;

	private LuaBindingNew CHGDHFKLIFB;

	private List<CILHCFLAFHC> AKEKNEIPJPO = new List<CILHCFLAFHC>();

	public new Transform HHACCHJFOGN => JDDFHDLEILD;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB;

	public Transform GHFECIBPKBD => JPDJHJOGAEP;

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		GMPONOBNPGF.gameObject.SetActive(value: false);
		GMPONOBNPGF.gameObject.SetActive(value: true);
		for (int i = 0; i < PLIAKPIMEOB.EODFAJBFABI.Count; i++)
		{
			CILHCFLAFHC cILHCFLAFHC = new CILHCFLAFHC(GMPONOBNPGF);
			cILHCFLAFHC.LPGHBBNLIFA(PLIAKPIMEOB.EODFAJBFABI[i], OONDKLOOFHB, i);
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.NBBFFJLIFIC)
			{
				cILHCFLAFHC.PEDNANNDHCB();
			}
			AKEKNEIPJPO.Add(cILHCFLAFHC);
		}
		JMBFKJEHCFL.gameObject.SetActive(PLIAKPIMEOB.EODFAJBFABI.Count != 0);
	}

	public override void MHEEICBDOEE()
	{
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
		foreach (CILHCFLAFHC item in AKEKNEIPJPO)
		{
			item.MHEEICBDOEE();
		}
	}

	public NIJKLBAHHFJ(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementThreeStarsInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		JMBFKJEHCFL = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_TaskRoot").transform;
		JDDFHDLEILD = CHGDHFKLIFB.JOKJKBCBJAG("mSListChild_Content").transform;
		NFKIDPLLFGA = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpEmpty").transform;
		GFKAKJMGIHB = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_RewardRoot").transform;
		GMPONOBNPGF = CHGDHFKLIFB.JOKJKBCBJAG("mSListChild_GrpTarget").transform;
		JPDJHJOGAEP = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_WeaponPartsTrans").transform;
	}
}
