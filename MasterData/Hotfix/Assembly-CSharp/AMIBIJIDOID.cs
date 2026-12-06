using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class AMIBIJIDOID : PBPLEOGBFDJ
{
	public enum IJNMKFBGDDJ
	{
		Start,
		WaitingForEnter,
		WaitingForBattle,
		WaitingForStart,
		InBattle,
		EndBattle,
		DoReward,
		DoingReward
	}

	[CompilerGenerated]
	private sealed class NKFFBBAKLFO
	{
		public ACJGKCJNEKJ defeatUI;

		public AEGHHLFOEFN defeatUI2;

		public DNNCMMFKHNC winUI;

		public AMIBIJIDOID _003C_003E4__this;

		internal void JDLEOBNIOPA(object o)
		{
			if (_003C_003E4__this.CNDBCNJGIHB == OCIEHHIFJED.GuildBattle)
			{
				winUI.HEKAFBGBKDA();
			}
			else
			{
				winUI.OPFHLPJJPHI();
			}
			_003C_003E4__this.KIFICDPDCNE = IJNMKFBGDDJ.Start;
		}

		internal void NKIKPOAANEL(object o)
		{
			defeatUI2.NPEOKMCCAMM();
			_003C_003E4__this.KIFICDPDCNE = IJNMKFBGDDJ.Start;
		}

		public NKFFBBAKLFO()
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

		internal void IIIKCFPCBMO(object o)
		{
			defeatUI.NPEOKMCCAMM();
			_003C_003E4__this.KIFICDPDCNE = IJNMKFBGDDJ.Start;
		}
	}

	protected uint APJEAGOCGHJ = 2u;

	protected IJNMKFBGDDJ KIFICDPDCNE;

	public override uint MHLAAJOOLII => (uint)CGEMHMDNGBH.ECFJNJHLJDG(1f, AMNLAPCHKLM.DLNMMODBIIJ);

	protected virtual void EFPAFAJKLJK()
	{
	}

	public override void LKOLLIOIEBI()
	{
		if (KIFICDPDCNE == IJNMKFBGDDJ.Start)
		{
			if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() == null || Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG != 41072 || Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
			{
				return;
			}
			if (!IJMABHHNHPM() || APJEAGOCGHJ == 0)
			{
				KIFICDPDCNE = IJNMKFBGDDJ.DoReward;
				return;
			}
			EFPAFAJKLJK();
			APJEAGOCGHJ--;
			KIFICDPDCNE = IJNMKFBGDDJ.WaitingForEnter;
		}
		if (KIFICDPDCNE == IJNMKFBGDDJ.WaitingForEnter)
		{
			KCNALCBOMGF kCNALCBOMGF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KCNALCBOMGF>(LODPNJFOIBN.UIEmbattlePanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			if (kCNALCBOMGF != null && kCNALCBOMGF.GGEPPGBMKLC)
			{
				LoggerHelper.Info("AFK_PVP选人结束");
				Singleton<MessageSystemEx>.Instance.SendMessage(101130u, this);
				KIFICDPDCNE = IJNMKFBGDDJ.WaitingForBattle;
			}
		}
		if (KIFICDPDCNE == IJNMKFBGDDJ.WaitingForBattle && Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) != null)
		{
			LoggerHelper.Info("AFK_PVP等待自动");
			KIFICDPDCNE = IJNMKFBGDDJ.WaitingForStart;
			Singleton<OGNDAJIEOHA>.Instance.MKDBFMFNLME = true;
			KIFICDPDCNE = IJNMKFBGDDJ.InBattle;
		}
		if (KIFICDPDCNE == IJNMKFBGDDJ.InBattle)
		{
			NKFFBBAKLFO CS_0024_003C_003E8__locals15 = new NKFFBBAKLFO();
			CS_0024_003C_003E8__locals15._003C_003E4__this = this;
			CS_0024_003C_003E8__locals15.defeatUI = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<ACJGKCJNEKJ>(LODPNJFOIBN.UIPVPCombatDefeat);
			if (CS_0024_003C_003E8__locals15.defeatUI != null)
			{
				KIFICDPDCNE = IJNMKFBGDDJ.EndBattle;
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
				{
					CS_0024_003C_003E8__locals15.defeatUI.NPEOKMCCAMM();
					CS_0024_003C_003E8__locals15._003C_003E4__this.KIFICDPDCNE = IJNMKFBGDDJ.Start;
				});
			}
			CS_0024_003C_003E8__locals15.defeatUI2 = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<AEGHHLFOEFN>(LODPNJFOIBN.UIBattleDefeatPanel);
			if (CS_0024_003C_003E8__locals15.defeatUI2 != null)
			{
				KIFICDPDCNE = IJNMKFBGDDJ.EndBattle;
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
				{
					CS_0024_003C_003E8__locals15.defeatUI2.NPEOKMCCAMM();
					CS_0024_003C_003E8__locals15._003C_003E4__this.KIFICDPDCNE = IJNMKFBGDDJ.Start;
				});
			}
			CS_0024_003C_003E8__locals15.winUI = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<DNNCMMFKHNC>(LODPNJFOIBN.UIBattleWinShowPanel);
			if (CS_0024_003C_003E8__locals15.winUI != null)
			{
				KIFICDPDCNE = IJNMKFBGDDJ.EndBattle;
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
				{
					if (CS_0024_003C_003E8__locals15._003C_003E4__this.CNDBCNJGIHB == OCIEHHIFJED.GuildBattle)
					{
						CS_0024_003C_003E8__locals15.winUI.HEKAFBGBKDA();
					}
					else
					{
						CS_0024_003C_003E8__locals15.winUI.OPFHLPJJPHI();
					}
					CS_0024_003C_003E8__locals15._003C_003E4__this.KIFICDPDCNE = IJNMKFBGDDJ.Start;
				});
			}
		}
		if (KIFICDPDCNE == IJNMKFBGDDJ.DoReward)
		{
			HJLPBKBGICC();
		}
	}

	public override void HEAHGBMBIPL()
	{
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI)?.GANMJLBGPAE(IMBDBDFDNLH: false);
	}

	public override void JNGEEGEOFCI()
	{
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI)?.GANMJLBGPAE(IMBDBDFDNLH: true);
	}

	public override void HEDCNIKFCDC()
	{
		APJEAGOCGHJ = MHLAAJOOLII;
		KIFICDPDCNE = IJNMKFBGDDJ.Start;
	}

	protected virtual void HJLPBKBGICC()
	{
	}
}
