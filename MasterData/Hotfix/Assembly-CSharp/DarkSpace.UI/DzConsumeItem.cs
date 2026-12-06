using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

namespace DarkSpace.UI;

public class DzConsumeItem : MonoBehaviour
{
	public Image ImgIcon;

	public Text TxtNum;

	private uint JFPDEJHPJML;

	private OIJFLKHENML JGPHHHLKGFI;

	private void LFOBCGNGCPB()
	{
		if (JGPHHHLKGFI != null)
		{
			NLMJDPDDGON.JLKLAKGIIAK(JGPHHHLKGFI, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	public void LPGHBBNLIFA()
	{
		ImgIcon = GetComponentInChildren<Image>();
		TxtNum = GetComponentInChildren<Text>();
		GetComponentInChildren<Button>()?.onClick.AddListener(LFOBCGNGCPB);
	}

	public DzConsumeItem()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void FEFCMDCNIAL(uint IHCHOJFOAAJ, int HJIEKEMOAPE)
	{
		if (JFPDEJHPJML != IHCHOJFOAAJ)
		{
			JFPDEJHPJML = IHCHOJFOAAJ;
			JGPHHHLKGFI = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JFPDEJHPJML);
			Sprite sprite = APCFNMEIDEM.JDOODAFMHIC(IHCHOJFOAAJ);
			ImgIcon.sprite = sprite;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(IHCHOJFOAAJ, 0L);
		if (num >= HJIEKEMOAPE)
		{
			TxtNum.text = $"{num}/{HJIEKEMOAPE}";
		}
		else
		{
			TxtNum.text = $"<color=red>{num}</color>/{HJIEKEMOAPE}";
		}
	}
}
