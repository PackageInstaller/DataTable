using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;

namespace Lobby.MiniGame.Butt;

public class Enemy : Character
{
	public bool isSupport;

	public uint gunId;

	private IIPOBAOBDHJ HIAIAAPILEI;

	public float nextAttackTime;

	private float BDMPMGHLLJO;

	private bool JFOCAMEJMIH;

	private float EJDIBCMFLLD;

	private int FMGJHLOCCKF;

	public override bool NDFPDEFOCNE()
	{
		if (DFMLKOMDEMF.EOOEEOINMNB)
		{
			return false;
		}
		return base.NDFPDEFOCNE();
	}

	public void LPGHBBNLIFA(Character IEELGIJIDAL, uint GLMHFKJLMDP, uint FJHKJINAEOI)
	{
		target = IEELGIJIDAL;
		gunId = GLMHFKJLMDP;
		HIAIAAPILEI = LKPKEOCIFAI.FLIANNOCKBA.GetDataById(FJHKJINAEOI);
		if (HIAIAAPILEI != null)
		{
			IJFLEMHKFGF((int)HIAIAAPILEI.GJLFHEFFCNB, (int)HIAIAAPILEI.FBGGANHPOHP, (int)HIAIAAPILEI.LCHFINGILBK, (int)HIAIAAPILEI.PEFNGCAJMJP, (int)HIAIAAPILEI.GJGPEGNCFPG, (int)HIAIAAPILEI.CCHDMIMMPCM, (int)HIAIAAPILEI.MIPPMBMNAIB, (int)HIAIAAPILEI.KFICHFMDGOL, (int)HIAIAAPILEI.ENFMPIGNALA, (int)HIAIAAPILEI.JBLALCHJJJM, HIAIAAPILEI.MFCHLLMOMIE);
		}
	}

	public override void HBGHGKJEBNF()
	{
		base.HBGHGKJEBNF();
		nextAttackTime = 0f;
		BDMPMGHLLJO = 0f;
		JFOCAMEJMIH = false;
		EJDIBCMFLLD = 0f;
		FMGJHLOCCKF = 0;
	}

	protected override void ICNEAHCIBDP()
	{
		base.ICNEAHCIBDP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.PAHFECDCDHK(this);
		Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnCharacterDie, null, this);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	public void GEJHEHDOIKB(bool FHHABALNDJD)
	{
		isSupport = FHHABALNDJD;
		if (FHHABALNDJD)
		{
			JNIECPAKENA();
		}
		else
		{
			itemDic.Clear();
		}
	}

	public Enemy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}

	public override void OCNJHFNPKGA()
	{
		base.OCNJHFNPKGA();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.IFMCEDIABHM();
	}

	public override void OAKNJPLNBII()
	{
		base.OAKNJPLNBII();
		int num = Random.Range(0, 100);
		int a = (int)HIAIAAPILEI.BMNCHOGFGHE + FMGJHLOCCKF;
		a = Mathf.Max(a, (int)HIAIAAPILEI.GIMDMJNFMBE);
		if (num < a)
		{
			FMGJHLOCCKF = 0;
			JFOCAMEJMIH = true;
			if (HIAIAAPILEI != null && HIAIAAPILEI.COMDIJIGNNF.Count >= 2)
			{
				float num2 = Random.Range((int)HIAIAAPILEI.COMDIJIGNNF[0], (int)HIAIAAPILEI.COMDIJIGNNF[1]);
				EJDIBCMFLLD = num2 * 0.001f;
			}
			else
			{
				EJDIBCMFLLD = 0f;
			}
			if (nextDodgeReactTimeAddRate > 0f)
			{
				EJDIBCMFLLD *= 1f + nextDodgeReactTimeAddRate;
				nextDodgeReactTimeAddRate = 0f;
			}
		}
		else
		{
			JFOCAMEJMIH = false;
			FMGJHLOCCKF += (int)HIAIAAPILEI.DOKDDOAHKMA;
			nextDodgeReactTimeAddRate = 0f;
		}
	}

	public override void BPCEJPHBPLA(bool DAEMJHOIEDL)
	{
		base.BPCEJPHBPLA(DAEMJHOIEDL);
		if (DAEMJHOIEDL)
		{
			BDMPMGHLLJO = 0f;
		}
		else
		{
			BDMPMGHLLJO += (float)HIAIAAPILEI.OEABFNIIGCK * 0.001f;
		}
	}

	protected override void IFEOEGOLKAI()
	{
		base.IFEOEGOLKAI();
		if (nextAttackTime > 0f)
		{
			nextAttackTime -= Time.deltaTime * MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FFABEPFMOEI;
			if (nextAttackTime <= 0f)
			{
				nextAttackTime = -1f;
			}
		}
		else if (nextAttackTime == 0f)
		{
			if (HIAIAAPILEI != null && HIAIAAPILEI.PEHDLHHEJKK.Count >= 2)
			{
				nextAttackTime = Random.Range(HIAIAAPILEI.PEHDLHHEJKK[0], HIAIAAPILEI.PEHDLHHEJKK[1]) * 0.001f + BDMPMGHLLJO;
				nextAttackTime = Mathf.Clamp(nextAttackTime, (float)HIAIAAPILEI.PEHDLHHEJKK[0] * 0.001f, (float)HIAIAAPILEI.PEHDLHHEJKK[1] * 0.001f);
			}
			else
			{
				nextAttackTime = 1f;
				LoggerHelper.Error($"ButtgameParamData idle_time_range config error, gunId:{gunId}");
			}
		}
		if (!JFOCAMEJMIH)
		{
			if (nextAttackTime < 0f && NDFPDEFOCNE())
			{
				nextAttackTime = 0f;
				if (isWaitTakeAttackDodge)
				{
					isWaitTakeAttackDodge = false;
					target.BPCEJPHBPLA(DAEMJHOIEDL: false);
					target.animator.ResetTrigger("Attack_Fail");
					target.animator.SetTrigger("Hit");
					animator.SetTrigger("Hit");
				}
				else
				{
					GCINOJALDHK();
				}
			}
		}
		else if (isWaitTakeAttackDodge)
		{
			EJDIBCMFLLD -= Time.deltaTime * MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FFABEPFMOEI;
			if (EJDIBCMFLLD <= 0f)
			{
				JFOCAMEJMIH = false;
				EJDIBCMFLLD = 0f;
				isWaitTakeAttackDodge = false;
				target.BPCEJPHBPLA(DAEMJHOIEDL: false);
				IDIOKADDIDB(-MCFJIEGNFCB);
				BGEMJKKKBEC(IKIKIBELCPG: false);
				PNNFAOMLFAN(NJFGNPHIOEG: true);
				nextAttackDodgeCostRateAmount = 0f;
			}
		}
		else
		{
			JFOCAMEJMIH = false;
			EJDIBCMFLLD = 0f;
			IDIOKADDIDB(-EOKKCCPPHGD);
			GGIGOAPLFED(IKIKIBELCPG: false);
			nextAttackDodgeCostRateAmount = 0f;
		}
	}

	private void JNIECPAKENA()
	{
		itemDic.Clear();
		if (!isSupport)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.LJHJIADJGLI.PDEEOEDOEGA)
		{
			itemDic.set_Item((MDMGFAOKIFM)item.Key, item.Value);
		}
	}
}
