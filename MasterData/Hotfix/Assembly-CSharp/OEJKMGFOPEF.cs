using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OEJKMGFOPEF
{
	[CompilerGenerated]
	private sealed class NAEBLDIHGLH
	{
		public OEJKMGFOPEF _003C_003E4__this;

		public bool selected;

		public NAEBLDIHGLH()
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

		internal void GHOBIHLMEMN(string _, int count)
		{
			_003C_003E4__this.HCCCMKBBEIF.KJKHOEOBEPE(!selected && count > 0);
		}
	}

	private Action<OEJKMGFOPEF> BIFACKGDONA;

	[CompilerGenerated]
	private uint MLJJMNGIDJM__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GGDMKEAIKON;

	private Text DCLHIBHKHKB;

	private RectTransform CPIOKAJCCIB;

	private RectTransform DGDCNAJABNI;

	private RectTransform HCCCMKBBEIF;

	public uint NEHAAJCANMG
	{
		[CompilerGenerated]
		get
		{
			return MLJJMNGIDJM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLJJMNGIDJM__BackingField = value;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GGDMKEAIKON = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyRoomTypeChangeItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CPIOKAJCCIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon1");
		DGDCNAJABNI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon2");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public void GCOIBHGFMOC()
	{
		UIRedPointWatcher.PHPOGLMNDIG(HCCCMKBBEIF);
		BIFACKGDONA = null;
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject NAPOICNDPCB)
	{
		BIFACKGDONA?.Invoke(this);
	}

	public OEJKMGFOPEF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GGDMKEAIKON.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
		{
			BIFACKGDONA?.Invoke(this);
		});
	}

	public void PKBKGFGNFBL(BGKPBIPLNAN DMLAAAJAFLL, Action<OEJKMGFOPEF> OBCBPFPFOEO)
	{
		NEHAAJCANMG = DMLAAAJAFLL.NEHAAJCANMG;
		BIFACKGDONA = OBCBPFPFOEO;
		DCLHIBHKHKB.text = DMLAAAJAFLL.HDDBIGLKIGL.EFBNCCHMFCE;
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		NAEBLDIHGLH CS_0024_003C_003E8__locals7 = new NAEBLDIHGLH();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.selected = AEGBDPPNNHC;
		CPIOKAJCCIB.KJKHOEOBEPE(CS_0024_003C_003E8__locals7.selected);
		DGDCNAJABNI.KJKHOEOBEPE(!CS_0024_003C_003E8__locals7.selected);
		GGDMKEAIKON.interactable = !CS_0024_003C_003E8__locals7.selected;
		UIRedPointWatcher.FNHOIPPPNIL(HCCCMKBBEIF, DIMDDAKHCEB.BKPOIONBKOK(NEHAAJCANMG), (string _, int count) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.HCCCMKBBEIF.KJKHOEOBEPE(!CS_0024_003C_003E8__locals7.selected && count > 0);
		});
	}
}
