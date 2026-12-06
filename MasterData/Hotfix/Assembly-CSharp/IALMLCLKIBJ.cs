using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class IALMLCLKIBJ : LCJIEFKDFPH
{
	public Transform KMJIHGABOMM;

	private Transform NFKIDPLLFGA;

	private Transform JDDFHDLEILD;

	private Transform GFKAKJMGIHB;

	private Transform BFOOKOHMLPL;

	private Transform NFECINPEELI;

	private LuaBindingNew CHGDHFKLIFB;

	public new Transform HHACCHJFOGN => JDDFHDLEILD;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public new Transform OEABMBOGEFB => BFOOKOHMLPL;

	public new Transform FKFHHJJDFIM => NFECINPEELI;

	public override void MHEEICBDOEE()
	{
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
	}

	public IALMLCLKIBJ(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementComInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		JDDFHDLEILD = CHGDHFKLIFB.JOKJKBCBJAG("mSListChild_Content").transform;
		NFKIDPLLFGA = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpEmpty").transform;
		GFKAKJMGIHB = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_RewardRoot").transform;
		BFOOKOHMLPL = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpItem").transform;
		NFECINPEELI = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpTextGet").transform;
	}
}
