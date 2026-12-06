using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ONDOHEGCJFJ
{
	private Action<uint> BIFACKGDONA;

	[CompilerGenerated]
	private uint DIHJIEFPDLD__BackingField;

	[CompilerGenerated]
	private bool DNOEIDFFNBO__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABDALNLHEPI;

	private RectTransform IIFEABDNMHO;

	private Image GCLAMIDCKEG;

	private Image HJJFKAAPBBD;

	private RectTransform NDKDJMEBOGA;

	private GFButton FFMKONOGMHJ;

	private RectTransform DLKGNKNFGEA;

	private RectTransform EAKMIDEBFMN;

	private RectTransform NCFPHBGPKFN;

	public uint FELJPPCKCLO
	{
		[CompilerGenerated]
		get
		{
			return DIHJIEFPDLD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DIHJIEFPDLD__BackingField = value;
		}
	}

	public bool FODBJDFHHJC
	{
		[CompilerGenerated]
		get
		{
			return DNOEIDFFNBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNOEIDFFNBO__BackingField = value;
		}
	}

	[CompilerGenerated]
	private void NLNAJAICMGD(GameObject NAPOICNDPCB)
	{
		BIFACKGDONA?.Invoke(FELJPPCKCLO);
	}

	public void GCOIBHGFMOC()
	{
		BIFACKGDONA = null;
	}

	public void PKBKGFGNFBL(uint IOFIAEPHKGL, OIJFLKHENML OEDJAIAEONJ, bool BPACEIGIGMN, bool AEGBDPPNNHC, bool HFMBJJFPGFD, bool NGADOECMJMP, Action<uint> OBCBPFPFOEO, bool OAONPMIMEJA)
	{
		FELJPPCKCLO = IOFIAEPHKGL;
		FODBJDFHHJC = OAONPMIMEJA;
		BIFACKGDONA = OBCBPFPFOEO;
		bool flag = IOFIAEPHKGL == 0;
		ABDALNLHEPI.KJKHOEOBEPE(flag);
		IIFEABDNMHO.KJKHOEOBEPE(!flag);
		NDKDJMEBOGA.KJKHOEOBEPE(OAONPMIMEJA);
		DLKGNKNFGEA.KJKHOEOBEPE(!BPACEIGIGMN);
		EAKMIDEBFMN.KJKHOEOBEPE(AEGBDPPNNHC);
		NCFPHBGPKFN.KJKHOEOBEPE(HFMBJJFPGFD);
		FFMKONOGMHJ.interactable = NGADOECMJMP;
		if (!flag && OEDJAIAEONJ != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.ELFJHCJBGAE(OEDJAIAEONJ.HJANMMINPGN);
			HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ(OEDJAIAEONJ.LLHOLOLDGHL);
		}
	}

	public ONDOHEGCJFJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
		{
			BIFACKGDONA?.Invoke(FELJPPCKCLO);
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		IIFEABDNMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormal");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		NCFPHBGPKFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Applied");
	}
}
