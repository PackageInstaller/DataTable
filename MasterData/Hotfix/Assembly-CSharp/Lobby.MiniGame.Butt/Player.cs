using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;

namespace Lobby.MiniGame.Butt;

public class Player : Character
{
	public int ferverNum;

	public bool isFerverState;

	private float CLJMPOHPBHJ;

	private float DJNHFFOPICP;

	public override bool NDFPDEFOCNE()
	{
		if (target is Enemy { nextAttackTime: <0f })
		{
			return false;
		}
		return base.NDFPDEFOCNE();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (isFerverState)
		{
			CLJMPOHPBHJ -= Time.deltaTime * MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FFABEPFMOEI;
			if (CLJMPOHPBHJ <= 0f)
			{
				isFerverState = false;
				CLJMPOHPBHJ = 0f;
			}
		}
		if (target.isKillState)
		{
			DJNHFFOPICP -= Time.deltaTime * (float)EEGHKBCCDIF.LINDDLLBCKK;
			if (DJNHFFOPICP < 0f)
			{
				DJNHFFOPICP = 0f;
			}
		}
	}

	public override void OCNJHFNPKGA()
	{
		base.OCNJHFNPKGA();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.IPOEBIHDHJM();
	}

	public void FPDFDGJPHCL()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.IOJFOEBDCCJ();
	}

	public float IGLCOMKCHOF()
	{
		return (float)ferverNum / (float)EEGHKBCCDIF.DHHFFMBLODL;
	}

	public void EMFFJABKDFK()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BPLKEPJDKHM == FGHGOHFDFDO.Playing && NDFPDEFOCNE())
		{
			if (isWaitTakeAttackDodge)
			{
				isWaitTakeAttackDodge = false;
				target.BPCEJPHBPLA(DAEMJHOIEDL: false);
				target.animator.ResetTrigger("Attack_Fail");
				target.animator.SetTrigger("Hit");
				animator.SetTrigger("Hit");
				IDIOKADDIDB(-KELAIEACLIM);
				nextAttackDodgeCostRateAmount = 0f;
			}
			else
			{
				GCINOJALDHK();
			}
			CGBMGEDJEOK.GIHGGCIHBLK(1020853);
		}
	}

	public override void HBGHGKJEBNF()
	{
		base.HBGHGKJEBNF();
		ferverNum = 0;
		isFerverState = false;
		CLJMPOHPBHJ = 0f;
		DJNHFFOPICP = 0f;
	}

	protected override void BGEMJKKKBEC(bool IKIKIBELCPG)
	{
		base.BGEMJKKKBEC(IKIKIBELCPG);
		if (!isFerverState)
		{
			if (KGEJCEIPAIJ())
			{
				ferverNum += (int)EEGHKBCCDIF.EDMFIOONNCG;
			}
			else
			{
				ferverNum += (int)EEGHKBCCDIF.IGCFIJOGNOB;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnFerverNumAdd, null, null);
			if (ferverNum >= EEGHKBCCDIF.DHHFFMBLODL)
			{
				isFerverState = true;
				ferverNum = 0;
				CLJMPOHPBHJ = (float)EEGHKBCCDIF.BPLAMGHEIDM * 0.001f;
			}
		}
	}

	public void EGBHODKGIJL()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BPLKEPJDKHM == FGHGOHFDFDO.Playing && target.isKillState)
		{
			if (DJNHFFOPICP < (float)EEGHKBCCDIF.MGKFBLCNMJJ)
			{
				DJNHFFOPICP += (int)EEGHKBCCDIF.HOCAGFGJIAA;
			}
			if (DJNHFFOPICP >= (float)EEGHKBCCDIF.MGKFBLCNMJJ)
			{
				MCAMJCABNAH();
				DJNHFFOPICP = 0f;
			}
			CGBMGEDJEOK.GIHGGCIHBLK(1020858);
		}
	}

	public void KFNBAAHENAJ()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BPLKEPJDKHM != FGHGOHFDFDO.Playing || !MKGNAEPDFJI())
		{
			return;
		}
		if (isWaitTakeAttackDodge)
		{
			isWaitTakeAttackDodge = false;
			target.BPCEJPHBPLA(DAEMJHOIEDL: false);
			IDIOKADDIDB(-MCFJIEGNFCB);
			BGEMJKKKBEC(IKIKIBELCPG: false);
			PNNFAOMLFAN(NJFGNPHIOEG: true);
			nextAttackDodgeCostRateAmount = 0f;
		}
		else
		{
			if (MIIINMLFPAH())
			{
				PNNFAOMLFAN(NJFGNPHIOEG: false);
			}
			IDIOKADDIDB(-EOKKCCPPHGD);
			GGIGOAPLFED(IKIKIBELCPG: false);
			nextAttackDodgeCostRateAmount = 0f;
		}
		CGBMGEDJEOK.GIHGGCIHBLK(1020854);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
	}

	public override void BPCEJPHBPLA(bool DAEMJHOIEDL)
	{
		base.BPCEJPHBPLA(DAEMJHOIEDL);
	}

	public Player()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}

	public void MDOIDNMCBKP()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FBCPEOIAIDD();
	}

	public float KDMFAMCPLMC()
	{
		if (!isFerverState)
		{
			return 0f;
		}
		return CLJMPOHPBHJ / ((float)EEGHKBCCDIF.BPLAMGHEIDM * 0.001f);
	}

	public float MENCMCPEEEA()
	{
		if (!target.isKillState)
		{
			return 0f;
		}
		return DJNHFFOPICP / (float)EEGHKBCCDIF.MGKFBLCNMJJ;
	}

	public override void IDIOKADDIDB(int CJEEBPIAIHK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -83;
		/*Error near IL_0004: Unknown opcode: 0xE6*/;
	}

	protected override void ICNEAHCIBDP()
	{
		base.ICNEAHCIBDP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.EKJGLLEMJIA();
		Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnCharacterDie, null, this);
	}

	public void LPGHBBNLIFA(Character IEELGIJIDAL, IHDGEBNBHEE EEGHKBCCDIF)
	{
		target = IEELGIJIDAL;
		base.EEGHKBCCDIF = EEGHKBCCDIF;
		IJFLEMHKFGF((int)EEGHKBCCDIF.MHEEBNFCCHL, (int)EEGHKBCCDIF.HOOIJJNLILL, (int)EEGHKBCCDIF.CEMLPNELBCE, (int)EEGHKBCCDIF.HEOFIFPJNAN, (int)EEGHKBCCDIF.GNINLMNMLLH, (int)EEGHKBCCDIF.MKKACOEMAHA, (int)EEGHKBCCDIF.HKHPIOBFDJH, (int)EEGHKBCCDIF.MBENNLCMKJH, (int)EEGHKBCCDIF.JHKADONEIEJ, (int)EEGHKBCCDIF.NDJNAEKOKFD, null);
	}

	protected override void IFEOEGOLKAI()
	{
		base.IFEOEGOLKAI();
	}

	protected override void GGIGOAPLFED(bool IKIKIBELCPG)
	{
		base.GGIGOAPLFED(IKIKIBELCPG);
	}
}
