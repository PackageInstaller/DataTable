using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class LMKLEKAGIEJ : LCJIEFKDFPH
{
	public Transform KMJIHGABOMM;

	private Transform NFKIDPLLFGA;

	private Transform JDDFHDLEILD;

	private Transform GFKAKJMGIHB;

	private LuaBindingNew CHGDHFKLIFB;

	public new Transform HHACCHJFOGN => JDDFHDLEILD;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public LMKLEKAGIEJ(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementActivityInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		JDDFHDLEILD = CHGDHFKLIFB.JOKJKBCBJAG("mSListChild_Content").transform;
		NFKIDPLLFGA = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpEmpty").transform;
		GFKAKJMGIHB = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_RewardRoot").transform;
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
	}

	public override void MHEEICBDOEE()
	{
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}
}
