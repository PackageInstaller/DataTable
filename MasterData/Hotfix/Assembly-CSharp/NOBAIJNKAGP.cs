using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NOBAIJNKAGP : EHOJMFPOCAE
{
	[CompilerGenerated]
	private sealed class LMBGFHLAIHI
	{
		public NOBAIJNKAGP _003C_003E4__this;

		public LoopGridViewItem item;

		internal void PFLKKLAPCOD(GameObject go)
		{
			_003C_003E4__this.NJIKOPLIDJD(item.CKBCDPFIMLH);
		}

		public LMBGFHLAIHI()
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

	private List<uint> BDACNPFAHOP = new List<uint> { 1001u, 1003u, 1002u, 1003u, 1001u };

	private int OCGDKLEGIPC = -1;

	private Image HADJADJELFC;

	private Image LIKLPDJAGDJ;

	private Text MHJHFHLIDPD;

	private Text CAEOKFGGKIA;

	private Text NKKOMGNHEMJ;

	private Text ENOCCEPIKCJ;

	private SuperGridScrollerController NLGKIPNPLPC;

	private RectTransform HCOGLLMFKFA;

	private RectTransform PELHCLJPFPM;

	private RectTransform GAJLAOCOONE;

	private RectTransform PPHOCECMOBN;

	private Transform BDPENFDOCPE;

	private void NCCICGACDCF()
	{
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		LMBGFHLAIHI CS_0024_003C_003E8__locals6 = new LMBGFHLAIHI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals6.item.DMLAAAJAFLL = new OLEFKMEHLFE(CS_0024_003C_003E8__locals6.item.transform, (GameObject go) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.NJIKOPLIDJD(CS_0024_003C_003E8__locals6.item.CKBCDPFIMLH);
		});
	}

	public NOBAIJNKAGP(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND("DarkzoneRogue/DarkzoneRogueBagChip.prefab", NMMILDIJDLE);
		if (gameObject != null)
		{
			gameObject.transform.SetParent(NMMILDIJDLE);
			CABFAEFNFJI(gameObject.transform);
		}
		NLGKIPNPLPC.FNDPOPNPFMI = GMEFNBIMCGK;
		NLGKIPNPLPC.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HADJADJELFC = component.GMBACJEEACH<Image>("mImage_Chip");
		LIKLPDJAGDJ = component.GMBACJEEACH<Image>("mImage_Avatar");
		MHJHFHLIDPD = component.GMBACJEEACH<Text>("mText_Avatar");
		CAEOKFGGKIA = component.GMBACJEEACH<Text>("mText_SkillName");
		NKKOMGNHEMJ = component.GMBACJEEACH<Text>("mText_SkillLevel");
		ENOCCEPIKCJ = component.GMBACJEEACH<Text>("mText_SkillDesc");
		NLGKIPNPLPC = component.GMBACJEEACH<SuperGridScrollerController>("mVirtualList_Chip");
		HCOGLLMFKFA = component.GMBACJEEACH<RectTransform>("mTrans_AvatarEmpty");
		PELHCLJPFPM = component.GMBACJEEACH<RectTransform>("mTrans_AvatarRoot");
		GAJLAOCOONE = component.GMBACJEEACH<RectTransform>("mTrans_EmptyRoot");
		PPHOCECMOBN = component.GMBACJEEACH<RectTransform>("mTrans_HasDataRoot");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		BDPENFDOCPE.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OOBMAFNFHCM()
	{
		BFGDLCJNHGK();
	}

	public void FJCKNDEFDKB(bool HMBGGCIAPKH)
	{
		AGHHMENBCAK(HMBGGCIAPKH);
	}

	public void MHEEICBDOEE()
	{
		if (BDPENFDOCPE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BDPENFDOCPE.gameObject);
		}
	}

	private OLEFKMEHLFE FIFGFCEJEHK(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return null;
		}
		LoopGridViewItem loopGridViewItem = NLGKIPNPLPC.LKJODPPBHEN(JFDBEBMJNEE);
		if (loopGridViewItem == null)
		{
			return null;
		}
		return loopGridViewItem.DMLAAAJAFLL as OLEFKMEHLFE;
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is OLEFKMEHLFE oLEFKMEHLFE)
		{
			oLEFKMEHLFE.PKBKGFGNFBL(BDACNPFAHOP.PIDHLKAKPIE(JFDBEBMJNEE, 0u));
			oLEFKMEHLFE.MLOGMAKDOEA(JFDBEBMJNEE == OCGDKLEGIPC);
		}
	}

	private void NJIKOPLIDJD(int IGPMDCMDFFH)
	{
		FIFGFCEJEHK(OCGDKLEGIPC)?.MLOGMAKDOEA(BBIDFCCAKMM: false);
		OCGDKLEGIPC = IGPMDCMDFFH;
		FIFGFCEJEHK(OCGDKLEGIPC)?.MLOGMAKDOEA(BBIDFCCAKMM: true);
		NCCICGACDCF();
	}

	private void BFGDLCJNHGK()
	{
		GAJLAOCOONE.gameObject.SetActive(BDACNPFAHOP.Count == 0);
		PPHOCECMOBN.gameObject.SetActive(BDACNPFAHOP.Count > 0);
		if (BDACNPFAHOP.Count > 0)
		{
			NLGKIPNPLPC.NDHGHLJMJKB = BDACNPFAHOP.Count;
			NJIKOPLIDJD(0);
		}
	}
}
