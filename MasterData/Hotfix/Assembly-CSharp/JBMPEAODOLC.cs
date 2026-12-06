using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class JBMPEAODOLC : PIIDLAJBIBO
{
	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
	}

	public unsafe override Transform KPHLFDJEKLG()
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0004: Stack underflow*/ > (int)(*(short*)4))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Read out of bounds.*/;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		object obj;
		bool flag = default;
		int num;
		if ((obj = LCHDHKPOFMB) is bool)
		{
			flag = (bool)obj;
			num = 1;
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
		}
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, global::LKIEDBJHDOG<ECKPAKHGOAI> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.JHHGHCJJFLB(NMBFAHLNFFF: true);
	}
}
