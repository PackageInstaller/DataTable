using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;

public class FEAONMLHDBH : global::GHFAAMMIEKH<PNEOPGHFKKL>
{
	[CompilerGenerated]
	private sealed class LPHCAIOFIEH
	{
		public JPIBEPHOMCD objManager;

		public FEAONMLHDBH _003C_003E4__this;

		public LPHCAIOFIEH()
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

	[CompilerGenerated]
	private sealed class FKKLNEAFJLI
	{
		public MJDGGFCLNLM role;

		public LPHCAIOFIEH CS_0024_003C_003E8__locals1;

		public FKKLNEAFJLI()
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

	[CompilerGenerated]
	private sealed class LHIMPFJJELM
	{
		public List<HCMEGELGGDA> roles;

		public bool enabled;

		public FKKLNEAFJLI CS_0024_003C_003E8__locals2;

		public LHIMPFJJELM()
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

		internal void FHNEBGJLKHM(PlayableDirector director)
		{
			CS_0024_003C_003E8__locals2.role.JEMOHMDKCNI.OGBAHCALEMB = false;
			CS_0024_003C_003E8__locals2.role.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
			roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.objManager.DBGMCFJCLMG(roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
			for (int num = roles.Count - 1; num >= 0; num--)
			{
				HCMEGELGGDA hCMEGELGGDA = roles.get_Item(num);
				if (hCMEGELGGDA != CS_0024_003C_003E8__locals2.role && hCMEGELGGDA.JEMOHMDKCNI != null)
				{
					hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
				}
				else
				{
					roles.RemoveAt(num);
				}
			}
		}

		internal void EABIEPKGMJJ(bool isSkip)
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = enabled;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
			if (roles != null)
			{
				foreach (HCMEGELGGDA item in roles)
				{
					if (item.JEMOHMDKCNI != null)
					{
						item.JEMOHMDKCNI.OGBAHCALEMB = false;
					}
				}
				global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(roles);
			}
			CS_0024_003C_003E8__locals2.role.JEMOHMDKCNI.FOILKELLMPC(0);
			CS_0024_003C_003E8__locals2.role.IILFOCDAFBK();
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.KIKIGOOBEJP();
		}
	}

	public FEAONMLHDBH(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	protected override void HPEMFOAJBLD()
	{
		LPHCAIOFIEH lPHCAIOFIEH = new LPHCAIOFIEH();
		lPHCAIOFIEH._003C_003E4__this = this;
		IBNMKMMAJFP.EGPGKAAFLDA eGPGKAAFLDA = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL).ILODHBKFKME;
		bool flag = false;
		lPHCAIOFIEH.objManager = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		foreach (long item in Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.NHDJJBNMKBM(eGPGKAAFLDA.KBBDPNMKGOK))
		{
			FKKLNEAFJLI fKKLNEAFJLI = new FKKLNEAFJLI();
			fKKLNEAFJLI.CS_0024_003C_003E8__locals1 = lPHCAIOFIEH;
			fKKLNEAFJLI.role = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(item) as MJDGGFCLNLM;
			if (fKKLNEAFJLI.role != null && fKKLNEAFJLI.role.LCJGEJKPIFD.BJHIGAPDGBP == eGPGKAAFLDA.NLOJPPOEBLE)
			{
				LHIMPFJJELM CS_0024_003C_003E8__locals21 = new LHIMPFJJELM();
				CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2 = fKKLNEAFJLI;
				CS_0024_003C_003E8__locals21.enabled = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM;
				CS_0024_003C_003E8__locals21.roles = null;
				if (JJIHCAPFEHO.DPKCMOCMNLC(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.role.JEMOHMDKCNI.JLJJLHALGAD as GameObject, eGPGKAAFLDA.NPPGHOAFLHF, CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.role.LCJGEJKPIFD, (PlayableDirector director) =>
				{
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.role.JEMOHMDKCNI.OGBAHCALEMB = false;
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.role.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
					Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
					Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
					CS_0024_003C_003E8__locals21.roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.objManager.DBGMCFJCLMG(CS_0024_003C_003E8__locals21.roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
					for (int num = CS_0024_003C_003E8__locals21.roles.Count - 1; num >= 0; num--)
					{
						HCMEGELGGDA hCMEGELGGDA = CS_0024_003C_003E8__locals21.roles.get_Item(num);
						if (hCMEGELGGDA != CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.role && hCMEGELGGDA.JEMOHMDKCNI != null)
						{
							hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
						}
						else
						{
							CS_0024_003C_003E8__locals21.roles.RemoveAt(num);
						}
					}
				}, (bool isSkip) =>
				{
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = CS_0024_003C_003E8__locals21.enabled;
					Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
					Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
					if (CS_0024_003C_003E8__locals21.roles != null)
					{
						foreach (HCMEGELGGDA item2 in CS_0024_003C_003E8__locals21.roles)
						{
							if (item2.JEMOHMDKCNI != null)
							{
								item2.JEMOHMDKCNI.OGBAHCALEMB = false;
							}
						}
						global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(CS_0024_003C_003E8__locals21.roles);
					}
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.role.JEMOHMDKCNI.FOILKELLMPC(0);
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.role.IILFOCDAFBK();
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.KIKIGOOBEJP();
				}))
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			Debug.LogError($"Boss出场表演异常 找不到怪物 id = {eGPGKAAFLDA.NLOJPPOEBLE},group = {eGPGKAAFLDA.KBBDPNMKGOK}");
			KIKIGOOBEJP();
		}
	}
}
