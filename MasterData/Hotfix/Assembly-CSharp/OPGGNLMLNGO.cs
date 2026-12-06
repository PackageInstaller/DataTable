using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPGGNLMLNGO
{
	private Image KJGHODLEKNJ;

	private Image MHHBGEMKDOB;

	private Image BMCJIAAFGJC;

	private GameObject EHINKEJEODJ;

	private Animation FLBIOEMFKEF;

	public void CEAHMDOGEDF(bool JLDANEKNAAH, bool GJNONNLBMBE)
	{
		KJGHODLEKNJ.KJKHOEOBEPE(JLDANEKNAAH);
		MHHBGEMKDOB.KJKHOEOBEPE(!JLDANEKNAAH);
		BMCJIAAFGJC.KJKHOEOBEPE(!JLDANEKNAAH);
		if (!GJNONNLBMBE)
		{
			FLBIOEMFKEF?.Play();
		}
	}

	public void EGLJGOFGGEE(string HJANMMINPGN)
	{
		KJGHODLEKNJ.GetComponent<Image>().sprite = APCFNMEIDEM.HJOOAFGFCGB(HJANMMINPGN);
		MHHBGEMKDOB.GetComponent<Image>().sprite = APCFNMEIDEM.HJOOAFGFCGB(HJANMMINPGN);
		BMCJIAAFGJC.GetComponent<Image>().sprite = APCFNMEIDEM.HJOOAFGFCGB(HJANMMINPGN);
	}

	public OPGGNLMLNGO(GameObject PJIBLJBPEAO)
	{
		EHINKEJEODJ = PJIBLJBPEAO;
		LuaBindingNew component = EHINKEJEODJ.transform.GetComponent<LuaBindingNew>();
		KJGHODLEKNJ = component.GMBACJEEACH<Image>("mImgNormal");
		MHHBGEMKDOB = component.GMBACJEEACH<Image>("mImgLight1");
		BMCJIAAFGJC = component.GMBACJEEACH<Image>("mImgLight2");
		FLBIOEMFKEF = EHINKEJEODJ.GetComponent<Animation>();
	}

	public void NIJCKENBIHJ()
	{
		EHINKEJEODJ = null;
	}
}
