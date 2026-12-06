using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMPEJDGMBFO : LCJIEFKDFPH
{
	public Transform KMJIHGABOMM;

	private Transform NFKIDPLLFGA;

	private Transform JDDFHDLEILD;

	private Transform GFKAKJMGIHB;

	public Text DCJHOCDCOFO;

	public Text JNIFLDMOINM;

	public Image ODFEEMIDFKM;

	public Animator AAHCGIKMOHO;

	private LuaBindingNew CHGDHFKLIFB;

	public new Transform HHACCHJFOGN => JDDFHDLEILD;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB;

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		CHJMLOONCMJ dataById = LKPKEOCIFAI.OAFJBGCDHOD.GetDataById(PLIAKPIMEOB.IHCHOJFOAAJ);
		if (dataById != null)
		{
			JNIFLDMOINM.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.KALLEFHBJFH);
		}
		_ = OONDKLOOFHB.HANLLKICLBO.Mythic.ILHHEBJIMJJ;
		_ = 1;
	}

	public override void MHEEICBDOEE()
	{
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}

	public PMPEJDGMBFO(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementMythicInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		JDDFHDLEILD = CHGDHFKLIFB.JOKJKBCBJAG("mSListChild_Content").transform;
		NFKIDPLLFGA = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpEmpty").transform;
		GFKAKJMGIHB = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_RewardRoot").transform;
		JNIFLDMOINM = CHGDHFKLIFB.JOKJKBCBJAG("mText_Description") as Text;
	}
}
