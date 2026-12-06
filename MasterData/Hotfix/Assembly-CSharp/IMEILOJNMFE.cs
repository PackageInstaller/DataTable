using GF2.Data;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IMEILOJNMFE
{
	private Text EABBMBCPHCK;

	private Image MFKJAPBBBAB;

	private Text FJCANCFNLHG;

	private Text DNALLNIFAHO;

	private UIRichText NPKMLIKJDAK;

	private RectTransform MAAHPMFFLLG;

	private ScrollListChild ADHGDLGALAN;

	public void LDOIOHCLLLA(LuaBindingNew EBPOFLJGDIC)
	{
		EABBMBCPHCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemName");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		FJCANCFNLHG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TypeName");
		DNALLNIFAHO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuffName");
		NPKMLIKJDAK = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_BuffDes");
		MAAHPMFFLLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Buff");
		ADHGDLGALAN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Attribute");
	}

	public void PKBKGFGNFBL(OIJFLKHENML OEDJAIAEONJ)
	{
		ADHGDLGALAN.PNIJEOPHBEE();
		EABBMBCPHCK.text = OEDJAIAEONJ.LOFOELMBDBM.EFBNCCHMFCE;
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(OEDJAIAEONJ.LLHOLOLDGHL);
		FJCANCFNLHG.text = OEDJAIAEONJ.HPIFBBHAPHL.EFBNCCHMFCE;
		AKBMBPGPPOH dataById = LKPKEOCIFAI.IMHCBMNFPIM.GetDataById(OEDJAIAEONJ.IHCHOJFOAAJ);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return;
		}
		DJLMPMPJEBI dJLMPMPJEBI = null;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			DJLMPMPJEBI dataById2 = LKPKEOCIFAI.BNJMKFADMKO.GetDataById(item);
			if (dataById2 != null && dataById2.HLDPNDHMGMO == 0)
			{
				dJLMPMPJEBI = dataById2;
				break;
			}
		}
		if (dJLMPMPJEBI == null)
		{
			return;
		}
		HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(dJLMPMPJEBI.BOEJKPDMCBH);
		if (hOOKCBGHHLC != null)
		{
			MAAHPMFFLLG.KJKHOEOBEPE(JLDANEKNAAH: true);
			string text = EOICOPLMKAL.JGDNDCLHBNO(hOOKCBGHHLC.IHCHOJFOAAJ);
			NPKMLIKJDAK.EDGMLECEGOB(null);
			NPKMLIKJDAK.text = text;
			DNALLNIFAHO.text = JPKBLHJDOAI.MEKONCAOKFG(hOOKCBGHHLC.LOFOELMBDBM);
		}
		else
		{
			MAAHPMFFLLG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint iHCHOJFOAAJ = dJLMPMPJEBI.FOFDDIEMHCJ;
		DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
		foreach (DevelopProperty developProperty in array)
		{
			int num = DHCBOKOAOOE.DBCGCFFKLEO(iHCHOJFOAAJ, developProperty);
			if (num != 0)
			{
				DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(developProperty.OCIGKCMKFJN());
				if (dOJMNCEFIOO != null)
				{
					Transform transform = ADHGDLGALAN.JBJILGPFMHJ();
					transform.SetAsFirstSibling();
					MIJLJPAACOI mIJLJPAACOI = new MIJLJPAACOI();
					mIJLJPAACOI.BIPHEMFGAFD(null, transform.gameObject);
					mIJLJPAACOI.BONDPCLDPLC(dOJMNCEFIOO, num);
				}
			}
		}
	}

	public void OPMINMPEGMG(LuaBindingNew EBPOFLJGDIC, Text MDPHBEDHNFI, Image MFKJAPBBBAB, Text JDNPAJADGCC)
	{
		EABBMBCPHCK = MDPHBEDHNFI;
		this.MFKJAPBBBAB = MFKJAPBBBAB;
		FJCANCFNLHG = JDNPAJADGCC;
		DNALLNIFAHO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuffName");
		NPKMLIKJDAK = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_BuffDes");
		MAAHPMFFLLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Buff");
		ADHGDLGALAN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Attribute");
	}

	public IMEILOJNMFE()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
