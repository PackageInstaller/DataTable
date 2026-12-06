using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EKAFMOFMNAI
{
	private Transform PPJGFEAOAKE;

	public LuaBindingNew CHGDHFKLIFB;

	public Text BNNDBLPMKPB;

	public Text ALECGJNLLNK;

	public Text LEFLHILHEOH;

	public Image NKJJAEKHBPJ;

	public CanvasGroup CGHCMPMGBIL;

	private void KNMKIAHBLMC()
	{
		BNNDBLPMKPB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Skill") as Text;
		ALECGJNLLNK = CHGDHFKLIFB.JOKJKBCBJAG("mText_Num") as Text;
		LEFLHILHEOH = CHGDHFKLIFB.JOKJKBCBJAG("mTextFit_GroupDescribe") as Text;
		NKJJAEKHBPJ = CHGDHFKLIFB.JOKJKBCBJAG("mImg_SuitIcon") as Image;
		CGHCMPMGBIL = CHGDHFKLIFB.JOKJKBCBJAG("mCanvasGroup_Text") as CanvasGroup;
	}

	public EKAFMOFMNAI(Transform PPJGFEAOAKE)
	{
		CHGDHFKLIFB = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
		KNMKIAHBLMC();
	}
}
