using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKBFIBAECJO
{
	[CompilerGenerated]
	private sealed class FMAHLJJPLDD
	{
		public BGEEAGJOFJG skillConf;

		internal int IONALCKIEOG(uint a, uint b)
		{
			return (int)(skillConf.AGMJEMCAGOH[b] - (int)skillConf.AGMJEMCAGOH[a]);
		}

		public FMAHLJJPLDD()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private UIRichText IHJAFHMLDLH;

	private UIRichText DFFEANBBNPO;

	private Animator BDOHHLOOFPP;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(BGEEAGJOFJG GIGHKMGLKNO, bool CLMIPBHMCLN, ALFOOBAFOFO FCGMIKMDMCE)
	{
		FMAHLJJPLDD CS_0024_003C_003E8__locals8 = new FMAHLJJPLDD();
		CS_0024_003C_003E8__locals8.skillConf = GIGHKMGLKNO;
		BDOHHLOOFPP.SetBool("State", CLMIPBHMCLN);
		ALECGJNLLNK.text = "Lv." + CS_0024_003C_003E8__locals8.skillConf.GMKDHNNCNDB;
		string text = "";
		IGPFNNLGMIN.GLKMFILFADO.Clear();
		foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals8.skillConf.AGMJEMCAGOH)
		{
			if (item.Value != 0)
			{
				IGPFNNLGMIN.GLKMFILFADO.Add(item.Key);
			}
		}
		IGPFNNLGMIN.GLKMFILFADO.Sort((uint a, uint b) => (int)(CS_0024_003C_003E8__locals8.skillConf.AGMJEMCAGOH[b] - (int)CS_0024_003C_003E8__locals8.skillConf.AGMJEMCAGOH[a]));
		for (uint num = 0u; num < IGPFNNLGMIN.GLKMFILFADO.Count; num++)
		{
			uint num2 = IGPFNNLGMIN.GLKMFILFADO.get_Item((int)num);
			LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(num2);
			text += string.Format(HOMJKCMHFCE.OEFJKLGKDEC(820048), dataById.LOFOELMBDBM.EFBNCCHMFCE, CS_0024_003C_003E8__locals8.skillConf.AGMJEMCAGOH[num2]);
			text += " ";
		}
		IHJAFHMLDLH.text = text;
		HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CS_0024_003C_003E8__locals8.skillConf.KLIKBGJAFLB);
		DFFEANBBNPO.text = EOICOPLMKAL.JGDNDCLHBNO(CS_0024_003C_003E8__locals8.skillConf.KLIKBGJAFLB, dataById2.OLCEPMPOFGP.EFBNCCHMFCE);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		IHJAFHMLDLH = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_Tip");
		DFFEANBBNPO = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_Describe");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	public JKBFIBAECJO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
