using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Model;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

namespace Lobby.MiniGame.Butt;

public class Character : MonoBehaviour
{
	public bool isLeft;

	public int maxHp;

	public int hp;

	public int atk;

	public int def;

	public int kill_line;

	private int KEAEHPNKBLE;

	private int ICHIDCOICFH;

	private int PEHFBLNCMGA;

	private int JMCHKBJCCAO;

	public int atk_react_time;

	public int atk_fail_time;

	public RepeatedField<uint> multi_attack_fail_time;

	public Animator animator;

	public Character target;

	public ModelBonesGroup modelBonesGroup;

	public ModelLgpBehaviour modelLgpBehaviour;

	protected IHDGEBNBHEE EEGHKBCCDIF;

	public bool isWaitTakeAttackDodge;

	private float JEAEADJFJKK;

	public bool attackFailState;

	public float curAtkFailTime;

	public float attackFailTime;

	public int attackDodgeSucContinuousNum;

	public int totalComboNum;

	public int maxContinuousComboNum;

	public int attackSuccessNum;

	public int dodgeSuccessNum;

	public int attackDodgeFailNum;

	private bool FGNKFJIDJCL;

	public int lastHitDamage;

	public int lastDodgeDamage;

	private AJKNCHEJGEA PNKIIPPGFGP;

	public bool isHitAnimWaiting;

	private AJKNCHEJGEA KMHOCIGOJNJ;

	private AJKNCHEJGEA IIBPMDIHMIE;

	public bool alKillState;

	public bool isKillState;

	public float killStateTime;

	public float lastAttackTime;

	public float lastAttackDodgeSuccessTime;

	public float nextAttackDodgeCostRateAmount;

	public float lastDodgeSuccessTime;

	public float nextDodgeReactTimeAddRate;

	public bool imprisonBestTriggered;

	public bool hasShield;

	public float shieldReduceRate;

	public int lastEnemyDamage;

	public float lastEnemyDamageTime;

	public Dictionary<MDMGFAOKIFM, uint> itemDic = new Dictionary<MDMGFAOKIFM, uint>();

	private string BNONFEBKELO = "Assets/ArtsResource/Effect/Effect_sum/Buff/Debuff_stun.prefab";

	private GameObject GAAIIANPPDP;

	public int NKCDIPCGIGP => (int)((float)KEAEHPNKBLE * (1f + nextAttackDodgeCostRateAmount));

	public int KELAIEACLIM => (int)((float)ICHIDCOICFH * (1f + nextAttackDodgeCostRateAmount));

	public int MCFJIEGNFCB => (int)((float)PEHFBLNCMGA * (1f + nextAttackDodgeCostRateAmount));

	public int EOKKCCPPHGD => (int)((float)JMCHKBJCCAO * (1f + nextAttackDodgeCostRateAmount));

	public int MINGDLJDFFO
	{
		get
		{
			if (this is Player { isFerverState: not false })
			{
				return (int)((double)atk * EEGHKBCCDIF.EHKNMNFOGMP);
			}
			return atk;
		}
	}

	public virtual void HBGHGKJEBNF()
	{
		if (PNKIIPPGFGP != null)
		{
			PNKIIPPGFGP.OFCHJEBIIKP();
			PNKIIPPGFGP = null;
		}
		if (KMHOCIGOJNJ != null)
		{
			KMHOCIGOJNJ.OFCHJEBIIKP();
			KMHOCIGOJNJ = null;
		}
		if (IIBPMDIHMIE != null)
		{
			IIBPMDIHMIE.OFCHJEBIIKP();
			IIBPMDIHMIE = null;
		}
		ELMFKDCAHGC();
		animator.SetTrigger("Idle");
		hp = maxHp;
		isWaitTakeAttackDodge = false;
		JEAEADJFJKK = 0f;
		attackFailState = false;
		attackFailTime = 0f;
		attackDodgeSucContinuousNum = 0;
		totalComboNum = 0;
		maxContinuousComboNum = 0;
		attackSuccessNum = 0;
		dodgeSuccessNum = 0;
		attackDodgeFailNum = 0;
		lastHitDamage = 0;
		lastDodgeDamage = 0;
		isHitAnimWaiting = false;
		alKillState = false;
		isKillState = false;
		killStateTime = 0f;
		lastAttackTime = 0f;
		lastAttackDodgeSuccessTime = 0f;
		nextAttackDodgeCostRateAmount = 0f;
		lastDodgeSuccessTime = 0f;
		nextDodgeReactTimeAddRate = 0f;
		imprisonBestTriggered = false;
		hasShield = false;
		shieldReduceRate = 0f;
		lastEnemyDamage = 0;
		lastEnemyDamageTime = 0f;
	}

	public virtual void OAKNJPLNBII()
	{
		isWaitTakeAttackDodge = true;
		JEAEADJFJKK = (float)target.atk_react_time * 0.001f;
	}

	public float FMEBCIDCDIA()
	{
		if (!attackFailState)
		{
			return 0f;
		}
		return attackFailTime / curAtkFailTime;
	}

	protected virtual void BGEMJKKKBEC(bool IKIKIBELCPG)
	{
		EJOOEFOIDGH(IKIKIBELCPG);
		if (IKIKIBELCPG)
		{
			KMHOCIGOJNJ?.OFCHJEBIIKP();
			KMHOCIGOJNJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object ACCGGGPIHAM) =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnAttackDodgeSuccess, this, true);
			});
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnAttackDodgeSuccess, this, false);
		}
		lastAttackDodgeSuccessTime = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN;
	}

	protected virtual void IFEOEGOLKAI()
	{
		if (isKillState)
		{
			killStateTime -= Time.deltaTime;
			if (killStateTime <= 0f)
			{
				isKillState = false;
				killStateTime = 0f;
				if (target is Player player)
				{
					player.FPDFDGJPHCL();
				}
			}
		}
		if (!MIIINMLFPAH() || hp <= 0 || !CEJBJJJHFAP() || alKillState)
		{
			return;
		}
		alKillState = true;
		isKillState = true;
		killStateTime = (float)LKPKEOCIFAI.IKNEOCPCACH.KNMGBFGONCK * 0.001f;
		if (!target.isKillState)
		{
			if (target is Player player2)
			{
				player2.MDOIDNMCBKP();
			}
			else if (target is Enemy enemy)
			{
				enemy.MCAMJCABNAH();
			}
		}
	}

	protected int BHEGLBBDOJB(int LOKMLJIFKIO)
	{
		if (hasShield && LOKMLJIFKIO > 0)
		{
			LOKMLJIFKIO = (int)((float)LOKMLJIFKIO * (1f - shieldReduceRate));
			hasShield = false;
			shieldReduceRate = 0f;
		}
		return LOKMLJIFKIO;
	}

	protected virtual void OnDestroy()
	{
		PNKIIPPGFGP?.OFCHJEBIIKP();
		KMHOCIGOJNJ?.OFCHJEBIIKP();
		IIBPMDIHMIE?.OFCHJEBIIKP();
	}

	public bool DNPILENEJKL()
	{
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") && animator.GetNextAnimatorStateInfo(0).IsName("Dodge"))
		{
			return true;
		}
		return false;
	}

	public Transform BOCBJPGAKHF()
	{
		ModelBonesGroup component = GetComponent<ModelBonesGroup>();
		if (component != null)
		{
			return component.Chest;
		}
		return null;
	}

	public virtual void BPCEJPHBPLA(bool DAEMJHOIEDL)
	{
		if (DAEMJHOIEDL)
		{
			attackFailState = false;
			IDIOKADDIDB(-NKCDIPCGIGP);
			BGEMJKKKBEC(IKIKIBELCPG: true);
			animator.SetTrigger("Attack_Success");
		}
		else
		{
			attackFailState = true;
			IDIOKADDIDB(-KELAIEACLIM);
			GGIGOAPLFED(IKIKIBELCPG: true);
			animator.SetTrigger("Attack_Fail");
			if (multi_attack_fail_time != null && multi_attack_fail_time.Count >= 2)
			{
				if (attackDodgeFailNum < multi_attack_fail_time[0])
				{
					curAtkFailTime = 0f;
				}
				else
				{
					curAtkFailTime = (float)multi_attack_fail_time[1] * 0.001f;
				}
			}
			else
			{
				curAtkFailTime = (float)atk_fail_time * 0.001f;
			}
			attackFailTime = curAtkFailTime;
		}
		nextAttackDodgeCostRateAmount = 0f;
		LoggerHelper.Info($"isLeft:{isLeft} OnAttackJudgment isSuccess:{DAEMJHOIEDL}");
	}

	public void ELMFKDCAHGC()
	{
		animator.ResetTrigger("Idle");
		animator.ResetTrigger("Attack_Start");
		animator.ResetTrigger("Attack_Success");
		animator.ResetTrigger("Attack_Fail");
		animator.ResetTrigger("Hit");
		animator.ResetTrigger("Dodge");
		animator.ResetTrigger("Fall");
		animator.ResetTrigger("Feature_God");
	}

	protected virtual void LKOLLIOIEBI()
	{
		if (isWaitTakeAttackDodge)
		{
			JEAEADJFJKK -= Time.deltaTime * MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FFABEPFMOEI;
			if (JEAEADJFJKK <= 0f)
			{
				isWaitTakeAttackDodge = false;
				target.BPCEJPHBPLA(DAEMJHOIEDL: true);
				OCNJHFNPKGA();
			}
		}
		if (attackFailState)
		{
			attackFailTime -= Time.deltaTime * MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FFABEPFMOEI;
			if (attackFailTime <= 0f)
			{
				attackFailState = false;
			}
		}
	}

	protected virtual void GGIGOAPLFED(bool IKIKIBELCPG)
	{
		attackDodgeSucContinuousNum = 0;
		attackDodgeFailNum++;
		Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnAttackDodgeFail, this, null);
	}

	public bool KGPBCALLHIJ()
	{
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("Dodge") && animator.GetNextAnimatorStateInfo(0).IsName("Idle"))
		{
			return true;
		}
		return false;
	}

	public virtual bool NDFPDEFOCNE()
	{
		if ((MIIINMLFPAH() || HIKFOJJHDNM()) && !attackFailState)
		{
			return !target.isWaitTakeAttackDodge;
		}
		return false;
	}

	protected virtual void Awake()
	{
		animator = GetComponent<Animator>();
		modelBonesGroup = GetComponent<ModelBonesGroup>();
		modelLgpBehaviour = GetComponent<ModelLgpBehaviour>();
	}

	public void GJPALAHPBGC(MDMGFAOKIFM CDIPFANGEPI, uint GKBOOEPLGLN)
	{
		if (itemDic.TryGetValue(CDIPFANGEPI, out var value))
		{
			if (value >= GKBOOEPLGLN)
			{
				itemDic.set_Item(CDIPFANGEPI, value - GKBOOEPLGLN);
			}
			else
			{
				itemDic.set_Item(CDIPFANGEPI, 0u);
			}
		}
	}

	public virtual void MCAMJCABNAH()
	{
		target.PLHMHCHAJMJ();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.EMDEDAKHCFB(this);
	}

	public float INMIMNDPFDB(MDMGFAOKIFM CDIPFANGEPI)
	{
		NPJFJLILBKG dataById = LKPKEOCIFAI.NJPEBEKAJMJ.GetDataById((long)CDIPFANGEPI);
		if (dataById == null)
		{
			return 0f;
		}
		if (!OPMOCMHILKM(CDIPFANGEPI))
		{
			return 0f;
		}
		switch (CDIPFANGEPI)
		{
		case MDMGFAOKIFM.AttackPush:
			if (lastAttackTime > 0f)
			{
				float num3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - lastAttackTime;
				if (num3 <= (float)dataById.MJMBLMAANAJ * 0.001f)
				{
					return 1f - num3 / ((float)dataById.MJMBLMAANAJ * 0.001f);
				}
			}
			break;
		case MDMGFAOKIFM.CostDdd:
			if (target.lastAttackDodgeSuccessTime > 0f)
			{
				float num5 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - target.lastAttackDodgeSuccessTime;
				if (num5 <= (float)dataById.MJMBLMAANAJ * 0.001f)
				{
					return 1f - num5 / ((float)dataById.MJMBLMAANAJ * 0.001f);
				}
			}
			break;
		case MDMGFAOKIFM.BloodSave:
			if (target.CHEOKAHJEPF() >= 3)
			{
				return 1f;
			}
			break;
		case MDMGFAOKIFM.Imprison:
			if (target.lastDodgeSuccessTime > 0f)
			{
				float num2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - target.lastDodgeSuccessTime;
				if (num2 <= (float)dataById.MJMBLMAANAJ * 0.001f)
				{
					return 1f - num2 / ((float)dataById.MJMBLMAANAJ * 0.001f);
				}
			}
			break;
		case MDMGFAOKIFM.Shield:
			if (target.lastAttackTime > 0f)
			{
				float num4 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - target.lastAttackTime;
				if (num4 <= (float)dataById.MJMBLMAANAJ * 0.001f)
				{
					return 1f - num4 / ((float)dataById.MJMBLMAANAJ * 0.001f);
				}
			}
			break;
		case MDMGFAOKIFM.Heal:
			if (lastEnemyDamageTime > 0f)
			{
				float num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - lastEnemyDamageTime;
				if (num <= (float)dataById.MJMBLMAANAJ * 0.001f)
				{
					return 1f - num / ((float)dataById.MJMBLMAANAJ * 0.001f);
				}
			}
			break;
		}
		return 0f;
	}

	private void LateUpdate()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BPLKEPJDKHM == FGHGOHFDFDO.Playing)
		{
			IFEOEGOLKAI();
		}
	}

	[CompilerGenerated]
	private void HIBGHGEIDEC(object ACCGGGPIHAM)
	{
		animator.SetTrigger("Hit");
		isHitAnimWaiting = false;
	}

	public virtual void PLHMHCHAJMJ()
	{
		if (isKillState)
		{
			isKillState = false;
			killStateTime = 0f;
		}
	}

	protected virtual void ICNEAHCIBDP()
	{
		KMNHBFNKEBK();
	}

	public virtual void DHDBEJDPIDE()
	{
		animator.SetTrigger("Feature_God");
		target.IKKGOMAPAPB();
	}

	public virtual void KMNHBFNKEBK()
	{
		animator.SetTrigger("Fall");
		IIBPMDIHMIE?.OFCHJEBIIKP();
		IIBPMDIHMIE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, (object ACCGGGPIHAM) =>
		{
			LoggerHelper.Error("isLeft:" + isLeft + " fall water timeout");
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BFAOGNLPNCA();
		});
	}

	public void Wet()
	{
		if (IIBPMDIHMIE != null)
		{
			IIBPMDIHMIE.OFCHJEBIIKP();
			IIBPMDIHMIE = null;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.MLJIGOAFHLC(this);
	}

	public bool MIIINMLFPAH()
	{
		if (isHitAnimWaiting)
		{
			return false;
		}
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") && !animator.IsInTransition(0))
		{
			return true;
		}
		return false;
	}

	public void FallWater()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.AJIMOPFEKIN(this);
	}

	public void Attack_Fever()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.JIOBDPLJEBO(this, KFPNMNHPMOB: true);
	}

	public bool KGEJCEIPAIJ()
	{
		return attackDodgeSucContinuousNum >= LKPKEOCIFAI.IKNEOCPCACH.DJFKMILACLI;
	}

	private void NMMLLGHCAHN()
	{
		isWaitTakeAttackDodge = true;
		JEAEADJFJKK = 0f;
	}

	public bool MKGNAEPDFJI()
	{
		return MIIINMLFPAH();
	}

	[CompilerGenerated]
	private void DIPMJJIPCAO(object ACCGGGPIHAM)
	{
		LoggerHelper.Error("isLeft:" + isLeft + " fall water timeout");
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BFAOGNLPNCA();
	}

	public float ILKOGAECJLP()
	{
		if (!isKillState)
		{
			return 0f;
		}
		return killStateTime / ((float)LKPKEOCIFAI.IKNEOCPCACH.KNMGBFGONCK * 0.001f);
	}

	public virtual void PNNFAOMLFAN(bool NJFGNPHIOEG)
	{
		FGNKFJIDJCL = NJFGNPHIOEG;
		if (NJFGNPHIOEG)
		{
			lastDodgeSuccessTime = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN;
			imprisonBestTriggered = false;
			int num = target.MINGDLJDFFO - def;
			if (num > 0)
			{
				IDIOKADDIDB(-num);
				lastDodgeDamage = -num;
				Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnHitDodgeHpChange, null, this);
			}
		}
		animator.SetTrigger("Dodge");
	}

	public virtual void OCNJHFNPKGA()
	{
		int num = BHEGLBBDOJB(target.MINGDLJDFFO);
		IDIOKADDIDB(-num);
		GGIGOAPLFED(IKIKIBELCPG: false);
		lastHitDamage = -num;
		lastEnemyDamage = num;
		lastEnemyDamageTime = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN;
		if (PNKIIPPGFGP != null)
		{
			PNKIIPPGFGP.OFCHJEBIIKP();
		}
		if (MIIINMLFPAH())
		{
			isHitAnimWaiting = true;
			PNKIIPPGFGP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object ACCGGGPIHAM) =>
			{
				animator.SetTrigger("Hit");
				isHitAnimWaiting = false;
			});
		}
		else
		{
			animator.SetTrigger("Hit");
			isHitAnimWaiting = false;
		}
		attackDodgeFailNum = 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnHitDodgeHpChange, null, this);
	}

	private void Update()
	{
		if (animator != null)
		{
			animator.speed = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FFABEPFMOEI;
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BPLKEPJDKHM == FGHGOHFDFDO.Pause || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BPLKEPJDKHM == FGHGOHFDFDO.Countdown2)
			{
				animator.enabled = false;
			}
			else
			{
				animator.enabled = true;
			}
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BPLKEPJDKHM != FGHGOHFDFDO.Playing)
		{
			GAAIIANPPDP.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		LKOLLIOIEBI();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FBEMKFCFKCF == HHNNDCPEMEA.Spectate && this is Enemy { isSupport: false })
		{
			GAAIIANPPDP.KJKHOEOBEPE(nextAttackDodgeCostRateAmount > 0f);
		}
	}

	public void IJFLEMHKFGF(int KOALGAPPHMK, int PDAFHICGPFD, int IEMBGKKIHJK, int PEFNGCAJMJP, int KEAEHPNKBLE, int ICHIDCOICFH, int PEHFBLNCMGA, int JMCHKBJCCAO, int IPPCKEEECPL, int PFKMCKPBPLC, RepeatedField<uint> MFCHLLMOMIE)
	{
		maxHp = KOALGAPPHMK;
		hp = KOALGAPPHMK;
		atk = PDAFHICGPFD;
		def = IEMBGKKIHJK;
		kill_line = PEFNGCAJMJP;
		this.KEAEHPNKBLE = KEAEHPNKBLE;
		this.ICHIDCOICFH = ICHIDCOICFH;
		this.PEHFBLNCMGA = PEHFBLNCMGA;
		this.JMCHKBJCCAO = JMCHKBJCCAO;
		atk_react_time = IPPCKEEECPL;
		atk_fail_time = PFKMCKPBPLC;
		multi_attack_fail_time = MFCHLLMOMIE;
	}

	public uint CHDFDGDMIHC(MDMGFAOKIFM CDIPFANGEPI)
	{
		if (itemDic.TryGetValue(CDIPFANGEPI, out var value))
		{
			return value;
		}
		return 0u;
	}

	private void EJOOEFOIDGH(bool NMDCBHCIMIA)
	{
		attackDodgeSucContinuousNum++;
		if (KGEJCEIPAIJ())
		{
			totalComboNum++;
			int num = CHEOKAHJEPF();
			if (num > maxContinuousComboNum)
			{
				maxContinuousComboNum = num;
			}
		}
		if (NMDCBHCIMIA)
		{
			attackSuccessNum++;
		}
		else
		{
			dodgeSuccessNum++;
		}
	}

	public virtual void IDIOKADDIDB(int CJEEBPIAIHK)
	{
		hp += CJEEBPIAIHK;
		if (hp <= 0)
		{
			hp = 0;
			ICNEAHCIBDP();
		}
		else if (hp > maxHp)
		{
			hp = maxHp;
		}
		LoggerHelper.Info($"isLeft：{isLeft}, HP Change: {CJEEBPIAIHK}, Current HP: {hp}");
	}

	public bool HIKFOJJHDNM()
	{
		if (FGNKFJIDJCL)
		{
			if (!MNIHAKCLOKH() && !DNPILENEJKL())
			{
				return KGPBCALLHIJ();
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private void OIHILCADMIM(object ACCGGGPIHAM)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnAttackDodgeSuccess, this, true);
	}

	public bool OPMOCMHILKM(MDMGFAOKIFM CDIPFANGEPI)
	{
		if (CHDFDGDMIHC(CDIPFANGEPI) == 0)
		{
			return false;
		}
		switch (CDIPFANGEPI)
		{
		case MDMGFAOKIFM.AttackPush:
			return !target.DHEPIKOEMDA();
		case MDMGFAOKIFM.CostDdd:
			return target.nextAttackDodgeCostRateAmount <= 0f;
		case MDMGFAOKIFM.BloodSave:
			return hp < maxHp;
		case MDMGFAOKIFM.Imprison:
		{
			NPJFJLILBKG dataById = LKPKEOCIFAI.NJPEBEKAJMJ.GetDataById((long)CDIPFANGEPI);
			float num = ((dataById != null) ? ((float)dataById.MJMBLMAANAJ * 0.001f) : 0f);
			if (target.lastDodgeSuccessTime > 0f && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - target.lastDodgeSuccessTime <= num && target.imprisonBestTriggered)
			{
				return false;
			}
			return true;
		}
		case MDMGFAOKIFM.Shield:
			return !hasShield;
		case MDMGFAOKIFM.Heal:
			if (hp < maxHp)
			{
				return lastEnemyDamage > 0;
			}
			return false;
		default:
			return false;
		}
	}

	public void OCLBJIJOGFG(bool JMIBAFKJDJF)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/* /*Error near IL_0007: ldloc 200 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public bool CEJBJJJHFAP()
	{
		return hp <= kill_line;
	}

	public bool CIBLJOIEJNK(MDMGFAOKIFM CDIPFANGEPI)
	{
		if (!OPMOCMHILKM(CDIPFANGEPI))
		{
			return false;
		}
		GJPALAHPBGC(CDIPFANGEPI, 1u);
		NPJFJLILBKG dataById = LKPKEOCIFAI.NJPEBEKAJMJ.GetDataById((long)CDIPFANGEPI);
		if (dataById == null)
		{
			return false;
		}
		LoggerHelper.Info($"isLeft:{isLeft},Use Item: " + CDIPFANGEPI);
		bool flag = false;
		switch (CDIPFANGEPI)
		{
		case MDMGFAOKIFM.AttackPush:
		{
			float num5 = (float)dataById.FBNKEMMANKE * 0.01f;
			if (lastAttackTime > 0f && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - lastAttackTime <= (float)dataById.MJMBLMAANAJ * 0.001f)
			{
				num5 += (float)dataById.GEEFDOPLJOH * 0.01f;
				flag = true;
			}
			int num6 = (int)((float)atk * num5);
			target.IDIOKADDIDB(-num6);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FNGEFNGKFOB();
			break;
		}
		case MDMGFAOKIFM.CostDdd:
		{
			float num2 = (float)dataById.FBNKEMMANKE * 0.01f;
			if (target.lastAttackDodgeSuccessTime > 0f && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - target.lastAttackDodgeSuccessTime <= (float)dataById.MJMBLMAANAJ * 0.001f)
			{
				num2 += (float)dataById.GEEFDOPLJOH * 0.01f;
				flag = true;
			}
			target.nextAttackDodgeCostRateAmount = num2;
			target.ELLKMPBINKD();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.HODDEFOMAPJ();
			break;
		}
		case MDMGFAOKIFM.BloodSave:
		{
			float num3 = (float)dataById.FBNKEMMANKE * 0.01f;
			if (target.CHEOKAHJEPF() >= 3)
			{
				num3 += (float)dataById.GEEFDOPLJOH * 0.01f;
				flag = true;
			}
			int num4 = (int)((float)maxHp * num3);
			IDIOKADDIDB(num4);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.KMPCBBPDOGG(this);
			Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnCharacterHpRecover, this, num4);
			break;
		}
		case MDMGFAOKIFM.Imprison:
			if (target.lastDodgeSuccessTime > 0f && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - target.lastDodgeSuccessTime <= (float)dataById.MJMBLMAANAJ * 0.001f)
			{
				flag = true;
				target.imprisonBestTriggered = true;
				int num7 = Mathf.Max(0, MINGDLJDFFO - target.def);
				int num8 = MINGDLJDFFO - num7;
				if (num8 > 0)
				{
					target.IDIOKADDIDB(-num8);
					Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnHitDodgeHpChange, null, target);
				}
			}
			else
			{
				target.nextDodgeReactTimeAddRate = (float)dataById.FBNKEMMANKE * 0.01f;
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.CIMLPEDLGND(this, !flag);
			break;
		case MDMGFAOKIFM.Shield:
		{
			float num9 = (float)dataById.FBNKEMMANKE * 0.01f;
			if (target.lastAttackTime > 0f && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - target.lastAttackTime <= (float)dataById.MJMBLMAANAJ * 0.001f)
			{
				num9 += (float)dataById.GEEFDOPLJOH * 0.01f;
				flag = true;
			}
			shieldReduceRate = Mathf.Max(shieldReduceRate, num9);
			shieldReduceRate = Mathf.Clamp(shieldReduceRate, 0f, 1f);
			hasShield = true;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.GKIEPEDMCAP(this);
			break;
		}
		case MDMGFAOKIFM.Heal:
		{
			int num = lastEnemyDamage;
			if (lastEnemyDamageTime > 0f && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - lastEnemyDamageTime <= (float)dataById.MJMBLMAANAJ * 0.001f)
			{
				num += (int)((float)(lastEnemyDamage * dataById.GEEFDOPLJOH) * 0.01f);
				flag = true;
			}
			if (num > 0)
			{
				IDIOKADDIDB(num);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.NHOPEPNBONG(this);
				Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnCharacterHpRecover, this, num);
			}
			break;
		}
		}
		return flag;
	}

	public void ELLKMPBINKD()
	{
		if (!(GAAIIANPPDP == null))
		{
			return;
		}
		GAAIIANPPDP = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(BNONFEBKELO);
		if (GAAIIANPPDP != null)
		{
			Transform transform = modelLgpBehaviour.EDMBEPIGOKE(PIMILFHPNJI.RoleHeadTagNode);
			if (transform != null)
			{
				GAAIIANPPDP.transform.SetParent(transform);
				GAAIIANPPDP.transform.localPosition = Vector3.zero;
				GAAIIANPPDP.transform.localEulerAngles = Vector3.zero;
				GAAIIANPPDP.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	public virtual void IKKGOMAPAPB()
	{
		IDIOKADDIDB(-99999);
		Singleton<MessageSystemEx>.Instance.SendMessage(DFAADKCLGBC.OnHitDodgeHpChange, null, this);
	}

	public virtual void GCINOJALDHK()
	{
		if (NDFPDEFOCNE())
		{
			if (target.attackFailState)
			{
				target.NMMLLGHCAHN();
			}
			else
			{
				animator.SetTrigger("Attack_Start");
				target.OAKNJPLNBII();
			}
			lastAttackTime = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN;
		}
	}

	public int CHEOKAHJEPF()
	{
		if (KGEJCEIPAIJ())
		{
			return attackDodgeSucContinuousNum - (int)LKPKEOCIFAI.IKNEOCPCACH.DJFKMILACLI + 1;
		}
		return 0;
	}

	public bool DHEPIKOEMDA()
	{
		if (isHitAnimWaiting)
		{
			return false;
		}
		if ((animator.GetCurrentAnimatorStateInfo(0).IsName("Attack_Start") || animator.GetCurrentAnimatorStateInfo(0).IsName("Attack_Success") || animator.GetCurrentAnimatorStateInfo(0).IsName("Attack_Fail")) && !animator.IsInTransition(0))
		{
			return true;
		}
		return false;
	}

	public void Attack()
	{
		if (this is Player { isFerverState: not false })
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.JIOBDPLJEBO(this, KFPNMNHPMOB: true);
		}
		else
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.JIOBDPLJEBO(this, KFPNMNHPMOB: false);
		}
	}

	public bool MNIHAKCLOKH()
	{
		if (isHitAnimWaiting)
		{
			return false;
		}
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("Dodge") && !animator.IsInTransition(0))
		{
			return true;
		}
		return false;
	}
}
