using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DHGEKDFNCAP
{
	private LuaBindingNew CHGDHFKLIFB;

	public readonly Button AHPKDCHMMLK;

	public readonly Image GCLAMIDCKEG;

	public readonly Image EGMJHKAAIDG;

	public readonly Image MOADEILKMGP;

	public readonly Image AKMOFPMJPGL;

	public readonly Text ALECGJNLLNK;

	public readonly Text NNPJPNINPGD;

	public readonly Image OCNNJIPGHLC;

	public readonly Text IDBLPEJIIMM;

	private Transform NFKIDPLLFGA;

	private Transform JDDFHDLEILD;

	private Transform GFKAKJMGIHB;

	public Transform HHACCHJFOGN => JDDFHDLEILD;

	public Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public Transform MNCKFADLBHH => GFKAKJMGIHB;

	public DHGEKDFNCAP(Transform KMJIHGABOMM)
	{
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		JDDFHDLEILD = CHGDHFKLIFB.JOKJKBCBJAG("mSListChild_Content").transform;
		NFKIDPLLFGA = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpEmpty").transform;
		GFKAKJMGIHB = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_RewardRoot").transform;
		AHPKDCHMMLK = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("mBtn_BtnComplete").transform.parent);
		MOADEILKMGP = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Add") as Image;
		AKMOFPMJPGL = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Now") as Image;
		ALECGJNLLNK = CHGDHFKLIFB.JOKJKBCBJAG("mText_Num") as Text;
		OCNNJIPGHLC = CHGDHFKLIFB.JOKJKBCBJAG("mImg_StarNum") as Image;
		IDBLPEJIIMM = CHGDHFKLIFB.JOKJKBCBJAG("mText_SocrelNum") as Text;
		GCLAMIDCKEG = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Icon") as Image;
		EGMJHKAAIDG = CHGDHFKLIFB.JOKJKBCBJAG("mImg_IconBg") as Image;
	}
}
