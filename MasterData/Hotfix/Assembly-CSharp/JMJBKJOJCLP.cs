using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JMJBKJOJCLP
{
	private Action AEDGDFPEGLM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform JODMNCLGLJF;

	private GFButton MCMJCFGFILD;

	public void FKMOPLFDHKC(Action PJOEPJLIBJB)
	{
		AEDGDFPEGLM = PJOEPJLIBJB;
	}

	public void MHEEICBDOEE()
	{
	}

	private void FEOGHFAAGAA(GameObject PJIBLJBPEAO)
	{
		AEDGDFPEGLM?.Invoke();
	}

	public void ECEAOLJPDNB(int INBEPFFJIJG)
	{
		AGHHMENBCAK(INBEPFFJIJG > 0);
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390405), INBEPFFJIJG);
	}

	public JMJBKJOJCLP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(MCMJCFGFILD).onClick = FEOGHFAAGAA;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		JODMNCLGLJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpArrow");
		MCMJCFGFILD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chat");
	}

	public void GEANAHCHEIJ()
	{
		JODMNCLGLJF.localScale = new Vector3(1f, -1f, 1f);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		IIOABMACGMK.parent.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
