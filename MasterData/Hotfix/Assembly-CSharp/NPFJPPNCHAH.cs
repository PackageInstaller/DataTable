using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPFJPPNCHAH
{
	[CompilerGenerated]
	private sealed class NCCDDJEEFHM
	{
		public MIEGAJBAMJM item;

		public NPFJPPNCHAH _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__1;

		public NCCDDJEEFHM()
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

		internal void AHJGIHDPLNG(int errCode)
		{
			if (errCode == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionCard, _003C_003E4__this.JIMFJFFIHGN.IHCHOJFOAAJ, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.UseCard, new List<int>
				{
					0,
					(int)_003C_003E4__this.JIMFJFFIHGN.IHCHOJFOAAJ
				});
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.UseCard, new List<int>
				{
					0,
					(int)_003C_003E4__this.JIMFJFFIHGN.IHCHOJFOAAJ
				});
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsDetailHide, null, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsUpdate, null, null);
				if (item.CHHCILOJGKF == 5008)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsDetailHide, null, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnUseReBuildCard, null, null);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnUsePositiveCard, null, null);
				}
			}
		}

		internal void IONALCKIEOG(GameObject go)
		{
			Singleton<HNODGCDADKL>.Instance.JNBIJMAOBGF((uint)item.LEBLNKIAIOG, (int errCode) =>
			{
				if (errCode == -1000001)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionCard, _003C_003E4__this.JIMFJFFIHGN.IHCHOJFOAAJ, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.UseCard, new List<int>
					{
						0,
						(int)_003C_003E4__this.JIMFJFFIHGN.IHCHOJFOAAJ
					});
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.UseCard, new List<int>
					{
						0,
						(int)_003C_003E4__this.JIMFJFFIHGN.IHCHOJFOAAJ
					});
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsDetailHide, null, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsUpdate, null, null);
					if (item.CHHCILOJGKF == 5008)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsDetailHide, null, null);
						Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnUseReBuildCard, null, null);
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnUsePositiveCard, null, null);
					}
				}
			});
		}
	}

	public PLLDEKBIMMH JIMFJFFIHGN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BMHOMMDGFAP;

	private Text HEBIBDIDDHG;

	private Text HFNPHAELKID;

	private RectTransform CFANGLJLLOM;

	private RectTransform BIADDINIJDP;

	private RectTransform BDDDAEHCPGB;

	private Text POLLHGLNHMB;

	private Text JNOIGDCEIOJ;

	public void GCNDPLICAFM()
	{
		bool flag = Singleton<HNODGCDADKL>.Instance.FFNMEONPMHE(JIMFJFFIHGN.IHCHOJFOAAJ);
		bool flag2 = Singleton<HNODGCDADKL>.Instance.AGEHAEGLIKC(JIMFJFFIHGN.IHCHOJFOAAJ, out var MOCNOCHBIGD);
		BDDDAEHCPGB.KJKHOEOBEPE(!flag & flag2);
		BIADDINIJDP.KJKHOEOBEPE(!flag && !flag2);
		CFANGLJLLOM.KJKHOEOBEPE(flag);
		if (!flag && !flag2)
		{
			JNOIGDCEIOJ.text = MOCNOCHBIGD;
		}
	}

	public void PKBKGFGNFBL(MIEGAJBAMJM OIAPNLFMIFI)
	{
		NCCDDJEEFHM CS_0024_003C_003E8__locals8 = new NCCDDJEEFHM();
		CS_0024_003C_003E8__locals8.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		JIMFJFFIHGN = LKPKEOCIFAI.DNLIBCMOBHI.GetDataById(CS_0024_003C_003E8__locals8.item.CHHCILOJGKF);
		HCPMEFFIMNA dataById = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(JIMFJFFIHGN.AIGDKNCFJMJ[0]);
		HFNPHAELKID.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		HEBIBDIDDHG.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		POLLHGLNHMB.text = ((JIMFJFFIHGN.DLHBPIPIJGK == 2) ? HOMJKCMHFCE.OEFJKLGKDEC(410205) : HOMJKCMHFCE.OEFJKLGKDEC(410256));
		GCNDPLICAFM();
		BMHOMMDGFAP.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<HNODGCDADKL>.Instance.JNBIJMAOBGF((uint)CS_0024_003C_003E8__locals8.item.LEBLNKIAIOG, (int errCode) =>
			{
				if (errCode == -1000001)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionCard, CS_0024_003C_003E8__locals8._003C_003E4__this.JIMFJFFIHGN.IHCHOJFOAAJ, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.UseCard, new List<int>
					{
						0,
						(int)CS_0024_003C_003E8__locals8._003C_003E4__this.JIMFJFFIHGN.IHCHOJFOAAJ
					});
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.UseCard, new List<int>
					{
						0,
						(int)CS_0024_003C_003E8__locals8._003C_003E4__this.JIMFJFFIHGN.IHCHOJFOAAJ
					});
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsDetailHide, null, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsUpdate, null, null);
					if (CS_0024_003C_003E8__locals8.item.CHHCILOJGKF == 5008)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsDetailHide, null, null);
						Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnUseReBuildCard, null, null);
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnUsePositiveCard, null, null);
					}
				}
			});
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		BMHOMMDGFAP.HNHNMLLJGOI(null);
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public NPFJPPNCHAH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BMHOMMDGFAP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnUse");
		HEBIBDIDDHG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Details");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		CFANGLJLLOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUsing");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		BDDDAEHCPGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnUse");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		JNOIGDCEIOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockText");
	}
}
