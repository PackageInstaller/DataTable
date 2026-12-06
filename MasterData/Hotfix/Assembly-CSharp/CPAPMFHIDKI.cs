using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CPAPMFHIDKI
{
	public enum GKNOPJKGNKI
	{
		Received,
		CanReceive,
		UnReceive
	}

	[CompilerGenerated]
	private sealed class AFPGOAHHIHA
	{
		public Action<CPAPMFHIDKI> onclick;

		public CPAPMFHIDKI _003C_003E4__this;

		public AFPGOAHHIHA()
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

		internal void BDGJPNJKCPN()
		{
			onclick?.Invoke(_003C_003E4__this);
		}
	}

	private static readonly int IMAJKMIHLNE = Animator.StringToHash("Rewardable");

	private CLNDGHLOHNP NMBGDJCIKLB;

	private GKNOPJKGNKI AGJGCDIDOIH;

	private MJHJCPICCOD JCFKEMMDOMP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild KOAOKFEEHHA;

	private Animator EOBHELMIIEL;

	public CLNDGHLOHNP JCBIFKPFNNG => NMBGDJCIKLB;

	public GKNOPJKGNKI BFNMHCFDELN => AGJGCDIDOIH;

	public void MPMFKFDPKNM(CLNDGHLOHNP PECLPBFBFFG, Action<CPAPMFHIDKI> KJLINAEHFBG)
	{
		AFPGOAHHIHA CS_0024_003C_003E8__locals4 = new AFPGOAHHIHA();
		CS_0024_003C_003E8__locals4.onclick = KJLINAEHFBG;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		NMBGDJCIKLB = PECLPBFBFFG;
		ALECGJNLLNK.text = NMBGDJCIKLB.CFPDINLKEEA.ToString();
		BCMGLEJMOKJ();
		if (Singleton<OCOKBDONLOK>.Instance.KCCMPMGDHHC(NMBGDJCIKLB.IHCHOJFOAAJ))
		{
			AGJGCDIDOIH = GKNOPJKGNKI.Received;
		}
		else
		{
			AGJGCDIDOIH = ((NMBGDJCIKLB.OOPCDMFNNIE <= Singleton<OCOKBDONLOK>.Instance.OOPCDMFNNIE) ? GKNOPJKGNKI.CanReceive : GKNOPJKGNKI.UnReceive);
		}
		uint num = NMBGDJCIKLB.NLDIEBOKMDP.Keys.First();
		uint iNBEPFFJIJG = NMBGDJCIKLB.NLDIEBOKMDP.Values.First();
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		Action gLJMANKBFFB = null;
		if (AGJGCDIDOIH != GKNOPJKGNKI.Received && AGJGCDIDOIH != GKNOPJKGNKI.UnReceive)
		{
			gLJMANKBFFB = () =>
			{
				CS_0024_003C_003E8__locals4.onclick?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
			};
		}
		JCFKEMMDOMP.AGBIEHDPONB(dataById, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, gLJMANKBFFB, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		JCFKEMMDOMP.LIECKMJFODD(AGJGCDIDOIH == GKNOPJKGNKI.CanReceive);
		JCFKEMMDOMP.OEHACFHOMIH(AGJGCDIDOIH == GKNOPJKGNKI.Received);
		EOBHELMIIEL.SetBool(IMAJKMIHLNE, AGJGCDIDOIH == GKNOPJKGNKI.CanReceive);
	}

	public CPAPMFHIDKI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
	}

	private void BCMGLEJMOKJ()
	{
		Transform transform = KOAOKFEEHHA.transform;
		Transform iIHMKDNGOAA = ((transform.childCount <= 0) ? KOAOKFEEHHA.GHHMGPGKEBD() : transform.GetChild(0));
		JCFKEMMDOMP = new MJHJCPICCOD(iIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
