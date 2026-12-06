using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AENPBELBPBK
{
	[CompilerGenerated]
	private sealed class PPBDJKBMADA
	{
		public BGEEAGJOFJG skillConf;

		internal int IONALCKIEOG(uint a, uint b)
		{
			return (int)(skillConf.AGMJEMCAGOH[b] - (int)skillConf.AGMJEMCAGOH[a]);
		}

		public PPBDJKBMADA()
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

	private List<BIPIPNPHLFB> DNEOBDIHAFM = new List<BIPIPNPHLFB>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Animator BDOHHLOOFPP;

	private ScrollListChild FNMOBKAGHBN;

	public AENPBELBPBK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(BGEEAGJOFJG GIGHKMGLKNO, bool DEFDKNHGHEM)
	{
		PPBDJKBMADA CS_0024_003C_003E8__locals7 = new PPBDJKBMADA();
		CS_0024_003C_003E8__locals7.skillConf = GIGHKMGLKNO;
		GAPBBEOBNKF.text = CS_0024_003C_003E8__locals7.skillConf.GMKDHNNCNDB.ToString();
		BDOHHLOOFPP.SetBool("Bool", DEFDKNHGHEM);
		foreach (BIPIPNPHLFB item in DNEOBDIHAFM)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = DNEOBDIHAFM.Count; i < CS_0024_003C_003E8__locals7.skillConf.AGMJEMCAGOH.Count; i++)
		{
			DNEOBDIHAFM.Add(new BIPIPNPHLFB(FNMOBKAGHBN.GHHMGPGKEBD()));
		}
		IGPFNNLGMIN.GLKMFILFADO.Clear();
		foreach (KeyValuePair<uint, uint> item2 in CS_0024_003C_003E8__locals7.skillConf.AGMJEMCAGOH)
		{
			if (item2.Value != 0)
			{
				IGPFNNLGMIN.GLKMFILFADO.Add(item2.Key);
			}
		}
		IGPFNNLGMIN.GLKMFILFADO.Sort((uint a, uint b) => (int)(CS_0024_003C_003E8__locals7.skillConf.AGMJEMCAGOH[b] - (int)CS_0024_003C_003E8__locals7.skillConf.AGMJEMCAGOH[a]));
		for (int num = 0; num < IGPFNNLGMIN.GLKMFILFADO.Count; num++)
		{
			DNEOBDIHAFM.get_Item(num).AGHHMENBCAK(IDJOLHPECMD: true);
			DNEOBDIHAFM.get_Item(num).PKBKGFGNFBL((int)IGPFNNLGMIN.GLKMFILFADO.get_Item(num), (int)CS_0024_003C_003E8__locals7.skillConf.AGMJEMCAGOH[IGPFNNLGMIN.GLKMFILFADO.get_Item(num)]);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		FNMOBKAGHBN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTextList");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
