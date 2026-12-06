using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OBFJLFIHCGJ
{
	[CompilerGenerated]
	private sealed class KCJFKNLEGFA
	{
		public Action onClickDetail;

		public KCJFKNLEGFA()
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

		internal void IONALCKIEOG(GameObject go)
		{
			onClickDetail();
		}
	}

	[CompilerGenerated]
	private sealed class BIMHELBDEHH
	{
		public Action<uint> onClickDetail;

		public OBFJLFIHCGJ _003C_003E4__this;

		internal void JHCMNOJPEGE(GameObject go)
		{
			onClickDetail?.Invoke(_003C_003E4__this.JALPKOKANPA);
		}

		public BIMHELBDEHH()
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

	public uint JALPKOKANPA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JPHFCGACHPD;

	private Text JDHONFBEKIM;

	private RectTransform NMJFDODEMHO;

	private Image GCLAMIDCKEG;

	private RectTransform OMHLAABKFLK;

	private RectTransform EJMEFCCOIKD;

	private RectTransform FBIEFBINIJP;

	private Image ALLOINNJLNN;

	private Image KEGNGINBNIN;

	private Image NPKJKMNJPNG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JPHFCGACHPD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EnemyIcon");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		NMJFDODEMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TargetIcon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		OMHLAABKFLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EnemyRank");
		EJMEFCCOIKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Level");
		FBIEFBINIJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Probability");
		ALLOINNJLNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_rank1");
		KEGNGINBNIN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_rank2");
		NPKJKMNJPNG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_rank3");
	}

	public void ABAGOKIGIEJ(uint JJDBINEHHEK)
	{
		JDHONFBEKIM.text = HOMJKCMHFCE.OEFJKLGKDEC(80057, JJDBINEHHEK);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public OBFJLFIHCGJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(KIGIFPPMDJM MHOMGIADNBB, uint HIAOAPEBEFG = 0u, Action PLPOKBEGEGP = null)
	{
		KCJFKNLEGFA CS_0024_003C_003E8__locals3 = new KCJFKNLEGFA();
		CS_0024_003C_003E8__locals3.onClickDetail = PLPOKBEGEGP;
		if (MHOMGIADNBB != null)
		{
			IIOABMACGMK.gameObject.SetActive(value: true);
			JPHFCGACHPD.sprite = APCFNMEIDEM.HNDNEMKGFFC(MHOMGIADNBB.NBAJHIOHHID, MHOMGIADNBB.OMBMBNHHFID());
			uint num = (uint)MHOMGIADNBB.OCDBEMKEIPD + HIAOAPEBEFG;
			JDHONFBEKIM.text = HOMJKCMHFCE.OEFJKLGKDEC(80057, num);
			for (int i = 0; i < 3; i++)
			{
				OMHLAABKFLK.GetChild(i).gameObject.SetActive(i + 1 == MHOMGIADNBB.LLHOLOLDGHL);
			}
			if (CS_0024_003C_003E8__locals3.onClickDetail != null)
			{
				ButtonEventTriggerListener.GMBACJEEACH(IIOABMACGMK.gameObject).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals3.onClickDetail();
				};
			}
		}
		else
		{
			IIOABMACGMK.gameObject.SetActive(value: false);
		}
	}

	public void PPFDFJFDPGF(uint AFLNAIGOGLF, Action<uint> PLPOKBEGEGP = null)
	{
		BIMHELBDEHH CS_0024_003C_003E8__locals5 = new BIMHELBDEHH();
		CS_0024_003C_003E8__locals5.onClickDetail = PLPOKBEGEGP;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		JALPKOKANPA = AFLNAIGOGLF;
		NHELLOFIBCL dataById = LKPKEOCIFAI.FPHOFJJKABJ.GetDataById(AFLNAIGOGLF);
		JPHFCGACHPD.sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.AFMGAJCPLGL);
		EJMEFCCOIKD.KJKHOEOBEPE(JLDANEKNAAH: false);
		OMHLAABKFLK.GetChild(0).gameObject.SetActive(value: false);
		OMHLAABKFLK.GetChild(1).gameObject.SetActive(value: false);
		OMHLAABKFLK.GetChild(2).gameObject.SetActive(value: true);
		if (MFOJJCADFLK.FNGCCMMKDEK(dataById.HAKKCELCLLH))
		{
			OMHLAABKFLK.GetChild(2).gameObject.SetActive(value: false);
		}
		else
		{
			NPKJKMNJPNG.sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.HAKKCELCLLH);
		}
		if (CS_0024_003C_003E8__locals5.onClickDetail != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(IIOABMACGMK.gameObject).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals5.onClickDetail?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this.JALPKOKANPA);
			};
		}
	}
}
