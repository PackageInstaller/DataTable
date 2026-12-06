using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CLBJHCMMHGH
{
	private MEGDEMDPCHF DEKHIPADMHF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Button OLOGEPBAGOD;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform CILAKNEDOOF;

	private RectTransform DCHGFHLMKMJ;

	public CLBJHCMMHGH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		OLOGEPBAGOD = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_BtnReceive");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CILAKNEDOOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextUnCompleted");
		DCHGFHLMKMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextCompleted");
	}

	public void IMGHLAAAHKD()
	{
		bool flag = Singleton<MAIACLPCDLN>.Instance.PANCNLGENJB.Contains(DEKHIPADMHF.IHCHOJFOAAJ);
		bool flag2 = !Singleton<MAIACLPCDLN>.Instance.PANCNLGENJB.Contains(DEKHIPADMHF.IHCHOJFOAAJ) && Singleton<MAIACLPCDLN>.Instance.ANAJPKPGNII >= DEKHIPADMHF.KHBEHFPCPBH;
		OLOGEPBAGOD.transform.parent.KJKHOEOBEPE(flag2);
		CILAKNEDOOF.KJKHOEOBEPE(!(flag2 | flag));
		DCHGFHLMKMJ.KJKHOEOBEPE(flag);
	}

	public void MPMFKFDPKNM(MEGDEMDPCHF HNFAFDGNOMN)
	{
		DEKHIPADMHF = HNFAFDGNOMN;
		ALECGJNLLNK.text = HNFAFDGNOMN.KHBEHFPCPBH.ToString();
		IMGHLAAAHKD();
		OLOGEPBAGOD.ABKMCKCGHPF(() =>
		{
			Singleton<MAIACLPCDLN>.Instance.GFIEPNANIBC(() =>
			{
				IMGHLAAAHKD();
			});
		});
		FIGAEPEAOKO();
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void BBHMBENBHMB()
	{
		IMGHLAAAHKD();
	}

	private void FIGAEPEAOKO()
	{
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		JHCFGJPMEPJ jHCFGJPMEPJ = DEKHIPADMHF.MDMJNGBLCKM;
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			Transform transform = ((i < FAALMOIFKAC.transform.childCount) ? FAALMOIFKAC.transform.GetChild(i) : FAALMOIFKAC.GHHMGPGKEBD());
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(transform);
			uint num = jHCFGJPMEPJ.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = jHCFGJPMEPJ.DNKINNAGKKE[i];
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			mJHJCPICCOD.AGBIEHDPONB(dataById, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
	}

	[CompilerGenerated]
	private void PEMAKHDKCNI()
	{
		Singleton<MAIACLPCDLN>.Instance.GFIEPNANIBC(() =>
		{
			IMGHLAAAHKD();
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
