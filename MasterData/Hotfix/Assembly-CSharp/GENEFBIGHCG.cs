using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class GENEFBIGHCG : global::AHAAAPDFHHJ<AANNHBOCAHC>
{
	[CompilerGenerated]
	private sealed class ELOBNLLPDHI
	{
		public HCMEGELGGDA curBattleRole;

		public GENEFBIGHCG _003C_003E4__this;

		public ELOBNLLPDHI()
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

		internal void FHNEBGJLKHM(object o)
		{
			Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI.gameObject.SetActive(value: true);
			curBattleRole.GMGPMIBFMFG();
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
			Singleton<MessageSystemEx>.Instance.SendMessage(221003u, gEDOJPFMCMG, gEDOJPFMCMG);
			_003C_003E4__this.KIKIGOOBEJP();
		}
	}

	protected override void HPEMFOAJBLD()
	{
		ELOBNLLPDHI CS_0024_003C_003E8__locals8 = new ELOBNLLPDHI();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.curBattleRole = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(IAMNDCLKDIB.GGCNAAFDMME);
		if (CS_0024_003C_003E8__locals8.curBattleRole == null)
		{
			Debug.LogError($"   Withdraw BattleRole is null    RoleID = {IAMNDCLKDIB.GGCNAAFDMME} ");
			return;
		}
		CS_0024_003C_003E8__locals8.curBattleRole.PPNJFIMFDJC();
		Singleton<MessageSystemEx>.Instance.SendMessage(606u, CS_0024_003C_003E8__locals8.curBattleRole.AEMIODFJKKJ.JLJJLHALGAD, LKPKEOCIFAI.CAHFMCNKGKL.JBMPKONLDIA / 60);
		Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI.gameObject.SetActive(value: false);
		CS_0024_003C_003E8__locals8.curBattleRole.BPLAODDNBJI();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)LKPKEOCIFAI.CAHFMCNKGKL.OGCAEMJPPKJ, (object o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI.gameObject.SetActive(value: true);
			CS_0024_003C_003E8__locals8.curBattleRole.GMGPMIBFMFG();
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
			Singleton<MessageSystemEx>.Instance.SendMessage(221003u, gEDOJPFMCMG, gEDOJPFMCMG);
			CS_0024_003C_003E8__locals8._003C_003E4__this.KIKIGOOBEJP();
		});
	}

	public GENEFBIGHCG(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}
}
