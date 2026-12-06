using CommonFrameWork;
using LogEngine;
using Unity.Mathematics;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class Enemy : Character
{
	public uint enemyId;

	public DFPNJIOCKCC enemyData;

	private Vector3 PBFBNFMAFDI;

	public BCIAABMENIK enemyState;

	public GKGOFKDHLGJ enemyAttackState;

	private bool KBEMIFJHLBB;

	public float lastAdsorptionTime;

	private float DMDJGLJLPFD;

	private float JMDFEPADGIN;

	private float OKAFJFDCNND;

	private EnemyAttackItem BANDDIANIBA;

	private bool CHIEIEGKOIB;

	protected override void HDOGLJFOJCP()
	{
		base.HDOGLJFOJCP();
		CNGPEIFOHOD();
		EHKBALHNPNC();
		if (!(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - dieBeginTime >= (float)enemyData.DHPJHEPAEGC * 0.001f))
		{
			return;
		}
		if (!string.IsNullOrEmpty(enemyData.ALBJJBDEIGJ))
		{
			EffectFx effectFx = Singleton<DPONOAHHMCK>.Instance.IFNOGMCLLNE(enemyData.ALBJJBDEIGJ);
			if (effectFx != null)
			{
				effectFx.transform.position = transform.position;
				effectFx.transform.forward = new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), Random.Range(-1, 1));
				effectFx.LEEGGLBECPL(1f);
			}
		}
		AMAIOGNBIPI();
	}

	public void BEOJMBBFPAO(Character NDAJIJLLPDN, uint LOKMLJIFKIO, IGDMFMKAGFM ACCPPFCJFKG)
	{
		base.BEOJMBBFPAO(NDAJIJLLPDN, LOKMLJIFKIO);
		LoggerHelper.Info("打中敌人伤害" + LOKMLJIFKIO + "剩余" + curHp);
		if (LOKMLJIFKIO != 0 && !isDie)
		{
			if (ACCPPFCJFKG == IGDMFMKAGFM.Left)
			{
				JIAGOAIIOPK("Hurt_R");
			}
			else
			{
				JIAGOAIIOPK("Hurt_L");
			}
		}
		if (characterBindInfo.attackEffectPoint != null)
		{
			string aIAFJJENNMK = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.gunData.AGFNMDBNJAH;
			EffectFx effectFx = Singleton<DPONOAHHMCK>.Instance.IFNOGMCLLNE(aIAFJJENNMK);
			effectFx.transform.SetParent(characterBindInfo.attackEffectPoint.transform);
			effectFx.transform.MDCAEBBOIKK();
		}
	}

	public override uint BEOJMBBFPAO(Character NDAJIJLLPDN, uint LOKMLJIFKIO)
	{
		LOKMLJIFKIO = base.BEOJMBBFPAO(NDAJIJLLPDN, LOKMLJIFKIO);
		LoggerHelper.Info("打中敌人伤害" + LOKMLJIFKIO + "剩余" + curHp);
		if (LOKMLJIFKIO != 0 && !isDie)
		{
			JIAGOAIIOPK((Random.Range(0, 2) == 0) ? "Hurt_L" : "Hurt_R");
		}
		return LOKMLJIFKIO;
	}

	protected override void ICNEAHCIBDP()
	{
		base.ICNEAHCIBDP();
		curTurnAngle = 0f;
		BDFHBKOGIGD();
		LNJFMLBCCLC(KCAIAIKAFIA: false);
		if (curHp == 0)
		{
			MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.JGEEAABONON(enemyId);
			MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.BLLAEPDHAAF(enemyData.OGHLBKJNLFE);
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameModel == IIFPPDIEINH.Endless)
			{
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.PLJHBJOPOOD(enemyData.GFAPMGLFEPB);
			}
		}
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, DHEOCPONLHG.PPOMFPJJPFJ("Enemy"));
	}

	public Enemy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void IIHICDJIHCC()
	{
		if (characterBindInfo != null)
		{
			characterBindInfo.HHCJPOAMCNJ?.FPNPPHIPMGF(curSpeed > 0f);
		}
	}

	private void ACHMBGGGOOP()
	{
		enemyAttackState = GKGOFKDHLGJ.AttackEnd;
		OKAFJFDCNND = 0f;
		JMDFEPADGIN = 0f;
	}

	private void LLIGCHOONDJ()
	{
		if (enemyState != BCIAABMENIK.ExitScene)
		{
			curTurnAngle = 0f;
			enemyState = BCIAABMENIK.ExitScene;
			DDJIGEJGFLP();
		}
	}

	private void MKFPEGIHGJM()
	{
		if (!(animator == null))
		{
			animator.SetTrigger("Attack_Right");
			characterRole.MKFPEGIHGJM();
		}
	}

	public void LPGHBBNLIFA(uint OJCLPBNDMOA, Vector3 HIBJHKBGELE)
	{
		FAGHHFMMNLH();
		characterType = PKANHJAGAIG.Enemy;
		name = "Enemy";
		enemyId = OJCLPBNDMOA;
		enemyData = LKPKEOCIFAI.NICLKEJEHMD.GetDataById(enemyId);
		maxHp = enemyData.DFEOLOMNKLF;
		curHp = maxHp;
		HIBJHKBGELE.y = 0.01f;
		transform.position = HIBJHKBGELE;
		transform.forward = Vector3.forward;
		PBFBNFMAFDI = transform.position;
		lastPos = transform.position;
		enemyAttackState = GKGOFKDHLGJ.None;
		DMDJGLJLPFD = 0f;
		curTurnAngle = 0f;
		JMDFEPADGIN = 0f;
		OKAFJFDCNND = 0f;
		BANDDIANIBA = null;
		acceleration = LKPKEOCIFAI.EHHLMFOMGHO.FGDLDKIPPDJ[0];
		deceleration = LKPKEOCIFAI.EHHLMFOMGHO.FGDLDKIPPDJ[1];
		KBBFJJNLKPA();
		LNJFMLBCCLC(KCAIAIKAFIA: false);
	}

	private void BDFHBKOGIGD()
	{
		if (!(animator == null))
		{
			animator.SetTrigger("Die");
			characterRole.BDFHBKOGIGD();
		}
	}

	public void IECMAIFBBKO()
	{
		curTurnAngle = 0f;
		enemyState = BCIAABMENIK.SyncPlayer;
		KBEMIFJHLBB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState == BFDJKEOOMLC.Pause)
		{
			return;
		}
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState == BFDJKEOOMLC.Finish)
		{
			LLIGCHOONDJ();
		}
		else
		{
			float num = transform.position.z - PBFBNFMAFDI.z;
			if (enemyState != BCIAABMENIK.ChasePlayer && num > (float)enemyData.OJMEHMONNOD)
			{
				LLIGCHOONDJ();
			}
		}
		Player player = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
		if (enemyState == BCIAABMENIK.ChasePlayer)
		{
			PBFBNFMAFDI = transform.position;
			if (transform.position.z >= player.transform.position.z + (float)enemyData.BIOCKGJNEOP)
			{
				IECMAIFBBKO();
			}
		}
		if (enemyState == BCIAABMENIK.ChasePlayer)
		{
			normalSpeed = enemyData.EOLBIIKMOJE;
			curSpeed = normalSpeed;
			KFICFPHAHJH();
			CNGPEIFOHOD();
		}
		else if (enemyState == BCIAABMENIK.SyncPlayer)
		{
			float z = player.transform.position.z;
			float x = player.transform.position.x;
			if (lastPos.z > z + (float)enemyData.OMMOANBDKGN[0])
			{
				KBEMIFJHLBB = false;
			}
			else if (lastPos.z < z - (float)enemyData.OMMOANBDKGN[1])
			{
				KBEMIFJHLBB = true;
			}
			if (player.leftEnemyAdsorb == this || player.rightEnemyAdsorb == this)
			{
				DDJIGEJGFLP();
				float num2 = z - lastPos.z;
				curSpeed = player.curSpeed + num2 * 3f;
				if ((double)math.abs(num2) < 0.05)
				{
					curSpeed = player.curSpeed;
				}
				float num3 = (float)player.gunData.IOHDEGJCMCA;
				float num4 = ((player.leftEnemyAdsorb == this) ? (lastPos.x - x + num3) : (lastPos.x - x - num3));
				curTurnAngle = curTurnAngle * 0.7f - num4 * 20f * 0.3f;
				if ((double)math.abs(num4) < 0.2)
				{
					curTurnAngle = player.curTurnAngle;
				}
				CNGPEIFOHOD();
			}
			else
			{
				if (!KBEMIFJHLBB)
				{
					normalSpeed = enemyData.PLGENLGENBJ;
				}
				else
				{
					normalSpeed = enemyData.AJDIKOFOEIA;
				}
				curTurnAngle = 0f;
				KFICFPHAHJH();
				CNGPEIFOHOD();
				if (enemyAttackState == GKGOFKDHLGJ.None && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - DMDJGLJLPFD > (float)enemyData.NIJGDHCKNGI * 0.001f)
				{
					OFDDDGIHLCJ();
				}
				CEJNHGHOPNL();
			}
		}
		else if (enemyState == BCIAABMENIK.ExitScene)
		{
			normalSpeed = enemyData.BPJOLKMGFEP;
			curSpeed = normalSpeed;
			if (transform.position.z < player.transform.position.z - 10f)
			{
				AMAIOGNBIPI();
			}
			KFICFPHAHJH();
			CNGPEIFOHOD();
		}
		EHKBALHNPNC();
		FOJDJFJAJGA(curTurnAngle);
		characterRole.FOJDJFJAJGA(curTurnAngle);
		IIHICDJIHCC();
	}

	protected override void AMAIOGNBIPI()
	{
		base.AMAIOGNBIPI();
		MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.PAHFECDCDHK(this);
		if (BANDDIANIBA != null)
		{
			Singleton<DPONOAHHMCK>.Instance.LMHDGDEFDIA(BANDDIANIBA);
			BANDDIANIBA = null;
		}
	}

	private void OFDDDGIHLCJ()
	{
		enemyAttackState = GKGOFKDHLGJ.AttackWarning;
		DMDJGLJLPFD = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		OKAFJFDCNND = (float)enemyData.LIOLIMGFNDM * 0.001f;
		JMDFEPADGIN = 0f;
		float num = Random.Range(-1f, 1f);
		CHIEIEGKOIB = num < 0f;
		LNJFMLBCCLC(KCAIAIKAFIA: true);
	}

	private void KJPCIGHKFBA()
	{
		if (!(animator == null))
		{
			animator.SetTrigger("Attack_Left");
			characterRole.KJPCIGHKFBA();
		}
	}

	private void LNJFMLBCCLC(bool KCAIAIKAFIA)
	{
		if (characterBindInfo == null)
		{
			return;
		}
		if (KCAIAIKAFIA)
		{
			if (CHIEIEGKOIB)
			{
				characterBindInfo.GBLOFKPKJGM?.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			else
			{
				characterBindInfo.PNOFGIINEFJ?.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
		}
		else if (CHIEIEGKOIB)
		{
			characterBindInfo.GBLOFKPKJGM?.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		else
		{
			characterBindInfo.PNOFGIINEFJ?.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	private void KBBFJJNLKPA()
	{
		enemyState = BCIAABMENIK.ChasePlayer;
	}

	private void CEJNHGHOPNL()
	{
		if (enemyAttackState == GKGOFKDHLGJ.AttackWarning)
		{
			JMDFEPADGIN += Time.deltaTime;
			if (JMDFEPADGIN >= OKAFJFDCNND)
			{
				GAGMCLPHNDO();
			}
		}
		else if (enemyAttackState == GKGOFKDHLGJ.Attack)
		{
			JMDFEPADGIN += Time.deltaTime;
			if (JMDFEPADGIN >= OKAFJFDCNND)
			{
				ACHMBGGGOOP();
			}
		}
		else if (enemyAttackState == GKGOFKDHLGJ.AttackEnd)
		{
			JMDFEPADGIN += Time.deltaTime;
			if (JMDFEPADGIN >= OKAFJFDCNND)
			{
				DDJIGEJGFLP();
			}
		}
	}

	private void DDJIGEJGFLP()
	{
		enemyAttackState = GKGOFKDHLGJ.None;
		LNJFMLBCCLC(KCAIAIKAFIA: false);
	}

	private void GAGMCLPHNDO()
	{
		enemyAttackState = GKGOFKDHLGJ.Attack;
		OKAFJFDCNND = 2f;
		JMDFEPADGIN = 0f;
		LNJFMLBCCLC(KCAIAIKAFIA: false);
		if (BANDDIANIBA == null)
		{
			BANDDIANIBA = Singleton<DPONOAHHMCK>.Instance.FJEMLJOKOIH(enemyData.GGIOMAJCMNK);
			BANDDIANIBA.LPGHBBNLIFA(this);
		}
		if (BANDDIANIBA != null)
		{
			if (CHIEIEGKOIB)
			{
				KJPCIGHKFBA();
			}
			else
			{
				MKFPEGIHGJM();
			}
			BANDDIANIBA.transform.position = transform.position + new Vector3(0f, 0f, 0L - (long)enemyData.PFDLHIAHOAM);
		}
	}
}
