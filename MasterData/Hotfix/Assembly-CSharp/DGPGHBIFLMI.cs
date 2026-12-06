using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DGPGHBIFLMI
{
	[CompilerGenerated]
	private sealed class PGMKEKIFLCO
	{
		public Action<int> onPS5SelectCallback;

		public int index;

		public PGMKEKIFLCO()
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

		internal void IONALCKIEOG(HIDInputBindPage page)
		{
			onPS5SelectCallback?.Invoke(index);
		}
	}

	private int COACHGFPJNP;

	public uint FLONLLDHKHJ;

	public bool BLHAJGGIBFI;

	private OIJFLKHENML EOGFJGBDLNP;

	private Action JJKNCOLEFOO;

	private ODCPCCFKEHB OKGADIFNAPM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private Animator IIELBLPBLKC;

	private ScrollListChild GCPOGFDJGOK;

	private RectTransform BLDJJFDKDJN;

	private ScrollListChild FLEOPMJPINI;

	public void MHEEICBDOEE()
	{
		if (OKGADIFNAPM != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
		JJKNCOLEFOO = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		GCPOGFDJGOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		FLEOPMJPINI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem2");
	}

	private void CJCNLDHHCFA()
	{
		JJKNCOLEFOO?.Invoke();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public DGPGHBIFLMI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.onClick.AddListener(CJCNLDHHCFA);
	}

	public void OOBMAFNFHCM()
	{
		BLDJJFDKDJN.gameObject.SetActive(BLHAJGGIBFI);
	}

	public void JPPFKIJODAG(Action JJKNCOLEFOO)
	{
		this.JJKNCOLEFOO = JJKNCOLEFOO;
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint KOKKEMABOMA, int INBEPFFJIJG, Action<int> EFFEAGAGEDF)
	{
		PGMKEKIFLCO CS_0024_003C_003E8__locals6 = new PGMKEKIFLCO();
		CS_0024_003C_003E8__locals6.onPS5SelectCallback = EFFEAGAGEDF;
		CS_0024_003C_003E8__locals6.index = JFDBEBMJNEE;
		COACHGFPJNP = CS_0024_003C_003E8__locals6.index;
		FLONLLDHKHJ = KOKKEMABOMA;
		BLHAJGGIBFI = false;
		EOGFJGBDLNP = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(EOGFJGBDLNP.LOFOELMBDBM);
		OKGADIFNAPM = new ODCPCCFKEHB(FLEOPMJPINI.GHHMGPGKEBD());
		OKGADIFNAPM.PKBKGFGNFBL(KOKKEMABOMA, INBEPFFJIJG);
		OOBMAFNFHCM();
		HIDInputBindPage component = IIOABMACGMK.GetComponent<HIDInputBindPage>();
		if (component != null && CS_0024_003C_003E8__locals6.onPS5SelectCallback != null)
		{
			component.OnSelectAction = (HIDInputBindPage page) =>
			{
				CS_0024_003C_003E8__locals6.onPS5SelectCallback?.Invoke(CS_0024_003C_003E8__locals6.index);
			};
		}
	}
}
