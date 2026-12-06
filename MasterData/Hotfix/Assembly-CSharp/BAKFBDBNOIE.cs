using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class BAKFBDBNOIE : global::GHFAAMMIEKH<HHJPFHNAMAG>
{
	[CompilerGenerated]
	private sealed class IPGBJCLBJCA
	{
		public int ret;

		public IBNMKMMAJFP.JLMPFEOOKNM storyStageJumpData;

		public BAKFBDBNOIE _003C_003E4__this;

		public IPGBJCLBJCA()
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

		internal void JFKDCHEKCPA(Action action, bool skipAll)
		{
			if (ret == -1000001)
			{
				switch (storyStageJumpData.NJEHAKGMJBJ)
				{
				case 0L:
					Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.HallScene);
					break;
				case -1L:
					Singleton<MessageSystemEx>.Instance.SendMessage(1377u, null);
					break;
				default:
					Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(storyStageJumpData.NJEHAKGMJBJ));
					break;
				}
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.HallScene);
			}
			_003C_003E4__this.KIKIGOOBEJP();
			HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且成功");
		}
	}

	private void IAMLCFKCPHG()
	{
		FIIHFHDIGBF fIIHFHDIGBF = new FIIHFHDIGBF();
		fIIHFHDIGBF.AKKIOHAPEMJ = EGAHAJMOIEO.Win;
		Singleton<MFLIDGNAOFD>.Instance.MNMBACBJABA(fIIHFHDIGBF, MJPIIJDAPEM);
	}

	private void MJPIIJDAPEM(int FBALCCPOKGO)
	{
		IPGBJCLBJCA CS_0024_003C_003E8__locals15 = new IPGBJCLBJCA();
		CS_0024_003C_003E8__locals15.ret = FBALCCPOKGO;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL);
		CS_0024_003C_003E8__locals15.storyStageJumpData = dataById.NGNJBCJBKEG;
		if (CS_0024_003C_003E8__locals15.storyStageJumpData.NJEHAKGMJBJ == -1)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1375u, null);
		}
		if (CS_0024_003C_003E8__locals15.storyStageJumpData.DMHCKOJOPNN != 0)
		{
			KECMOMBLHJL.CJCFMJDCPML(CS_0024_003C_003E8__locals15.storyStageJumpData.DMHCKOJOPNN, (Action action, bool skipAll) =>
			{
				if (CS_0024_003C_003E8__locals15.ret == -1000001)
				{
					switch (CS_0024_003C_003E8__locals15.storyStageJumpData.NJEHAKGMJBJ)
					{
					case 0L:
						Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.HallScene);
						break;
					case -1L:
						Singleton<MessageSystemEx>.Instance.SendMessage(1377u, null);
						break;
					default:
						Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals15.storyStageJumpData.NJEHAKGMJBJ));
						break;
					}
				}
				else
				{
					Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.HallScene);
				}
				CS_0024_003C_003E8__locals15._003C_003E4__this.KIKIGOOBEJP();
				HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且成功");
			});
			return;
		}
		bool fJHIADICLKM = CS_0024_003C_003E8__locals15.storyStageJumpData.NJEHAKGMJBJ != -1;
		KECMOMBLHJL.MJCGJPPMLNB(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.SETTLE_BEFORE_SUCCESS, (Action action, bool skipAll) =>
		{
			if (CS_0024_003C_003E8__locals15.ret == -1000001)
			{
				switch (CS_0024_003C_003E8__locals15.storyStageJumpData.NJEHAKGMJBJ)
				{
				case 0L:
					Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.HallScene);
					break;
				case -1L:
					Singleton<MessageSystemEx>.Instance.SendMessage(1377u, null);
					break;
				default:
					Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals15.storyStageJumpData.NJEHAKGMJBJ));
					break;
				}
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.HallScene);
			}
			CS_0024_003C_003E8__locals15._003C_003E4__this.KIKIGOOBEJP();
			HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且成功");
		}, fJHIADICLKM);
	}

	protected override void HPEMFOAJBLD()
	{
		IAMLCFKCPHG();
	}

	public BAKFBDBNOIE(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}
}
