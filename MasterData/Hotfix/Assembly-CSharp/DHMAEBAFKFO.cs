using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class DHMAEBAFKFO(MLGCBFDMNPA LBAGFFMFJLC) : global::GHFAAMMIEKH<FJJLDJDGAAO>(LBAGFFMFJLC)
{
	[CompilerGenerated]
	private sealed class LFDCLNFNDJB
	{
		public bool isPrevComplete;

		public DHMAEBAFKFO _003C_003E4__this;

		public LFDCLNFNDJB()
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

		internal void ECKKHDJFONG(bool suc)
		{
			if (!isPrevComplete)
			{
				_003C_003E4__this.KIKIGOOBEJP();
			}
		}
	}

	private DNJBEJGCEKM HJNHLNOCLHB = new DNJBEJGCEKM(101115u, null, null);

	private DNJBEJGCEKM IFMKBNICJGD = new DNJBEJGCEKM(101141u, null, null);

	private GBIGMCDLEOB MLNOJIMPCJF;

	private void FPOJPLIFLPE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IBNMKMMAJFP.OPDIKKGOFFJ aMFCJGHAHEM = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL).AHNLAJJKPLB;
		JEGHJLKAPGO(NFMNBJLIBAA: true, aMFCJGHAHEM);
	}

	protected override void HPEMFOAJBLD()
	{
		IBNMKMMAJFP.OPDIKKGOFFJ oPDIKKGOFFJ = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL).AHNLAJJKPLB;
		if (!oPDIKKGOFFJ.BLKKMEFHGAC)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.MNEEDKFAEAC.Contains(FDGBMNHFJAL))
			{
				KIKIGOOBEJP();
				return;
			}
			Singleton<OGNDAJIEOHA>.Instance.MNEEDKFAEAC.Add(FDGBMNHFJAL);
		}
		NKPCJIMOOLG.GNFCOGGNDKE($"CMD引导 --- 参数为：{oPDIKKGOFFJ.HIMPACHIBPG} m_Event.PlayerControl: {oPDIKKGOFFJ.AEICEFFJCMP}");
		if (oPDIKKGOFFJ.AEICEFFJCMP)
		{
			PEIMNEINELE.DBKDFKOEEIF.AddListener(73u, FPOJPLIFLPE);
			KIKIGOOBEJP();
		}
		else
		{
			JEGHJLKAPGO(NFMNBJLIBAA: false, oPDIKKGOFFJ);
		}
	}

	public void JEGHJLKAPGO(bool NFMNBJLIBAA, IBNMKMMAJFP.OPDIKKGOFFJ AMFCJGHAHEM)
	{
		LFDCLNFNDJB CS_0024_003C_003E8__locals5 = new LFDCLNFNDJB();
		CS_0024_003C_003E8__locals5.isPrevComplete = NFMNBJLIBAA;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		PEIMNEINELE.DBKDFKOEEIF.RemoveListener(73u, FPOJPLIFLPE);
		uint num = uint.Parse(AMFCJGHAHEM.HIMPACHIBPG);
		uint num2 = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JPAPDACHEFJ.IHCHOJFOAAJ;
		MLNOJIMPCJF = LKPKEOCIFAI.CFLGKPAAOHC.GetDataById(num);
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(HJNHLNOCLHB);
		if (MLNOJIMPCJF != null)
		{
			NKPCJIMOOLG.GNFCOGGNDKE($"CMD引导进入 --- groupId：{num} stageId: {num2} data.timing：{MLNOJIMPCJF.KABNCFELFCB} data.IsPause：{MLNOJIMPCJF.BJOCDONIKOC}");
		}
		if ((MLNOJIMPCJF.KABNCFELFCB == 5 || MLNOJIMPCJF.KABNCFELFCB == 29) && num2 == MLNOJIMPCJF.BENJNNMJKNG)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(num2, NOFFPLPFIDD: false);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				NKPCJIMOOLG.GNFCOGGNDKE($"CMD引导进入 --- enter record first_pass_time : {oJKLJBHFLLF.IGAHIEELFOG}");
				if (!CS_0024_003C_003E8__locals5.isPrevComplete)
				{
					KIKIGOOBEJP();
				}
				return;
			}
		}
		if (MLNOJIMPCJF.BJOCDONIKOC == 0)
		{
			NKPCJIMOOLG.GNFCOGGNDKE("CMD引导进入 --- True Pause Send");
			Singleton<MessageSystemEx>.Instance.SendMessage(301005u, num);
			KIKIGOOBEJP();
			return;
		}
		if (MLNOJIMPCJF.BJOCDONIKOC == 2 && Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto)
		{
			Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.PIIILPPHICJ?.FGDINFFJPHK(DOIAAKIFOEE.HGIFCJABNKJ);
		}
		Action<bool> content = (bool suc) =>
		{
			if (!CS_0024_003C_003E8__locals5.isPrevComplete)
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.KIKIGOOBEJP();
			}
		};
		NKPCJIMOOLG.GNFCOGGNDKE("CMD引导进入 --- False Pause Send");
		Singleton<MessageSystemEx>.Instance.SendMessage(301005u, num, content);
	}

	protected override void JBOIJIJMKMO()
	{
		if (MLNOJIMPCJF != null && MLNOJIMPCJF.BJOCDONIKOC == 2 && Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto)
		{
			Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.PIIILPPHICJ?.FGDINFFJPHK(Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI);
		}
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(IFMKBNICJGD);
		PEIMNEINELE.DBKDFKOEEIF.RemoveListener(73u, FPOJPLIFLPE);
		MLNOJIMPCJF = null;
	}
}
