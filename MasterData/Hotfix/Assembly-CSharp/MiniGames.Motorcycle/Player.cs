using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class Player : Character
{
	public ANNJDADDKMH gunData;

	public NIMKFGGHHFI turnState;

	public float minNormalSpeed;

	public float crashSpeed;

	public uint curCrashNum;

	public bool isCrashing;

	private float MDADCLKJBNL;

	private float BHCLPEPPOCO;

	private bool GOEFDNBJADG;

	private float BFIIBELLCHJ;

	private Material GBHHJDCNCLH;

	private bool IDGICAAGHNK;

	private float IKINBLNCEGG;

	private IGDMFMKAGFM PJLJGMABHBI;

	public Enemy leftEnemyAdsorb;

	public Enemy rightEnemyAdsorb;

	public uint DBKAGNFBLDG => gunData.NFLJKBOMDDC() * gunData.OCABIFALPIC;

	public uint CMBHGPDOBMN => gunData.NFLJKBOMDDC();

	public void NALHCDFIFHB()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Finish && !isCrashing && !(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - BHCLPEPPOCO < (float)LKPKEOCIFAI.EHHLMFOMGHO.OFBGJEHEEEC / 1000f))
		{
			IGDMFMKAGFM iGDMFMKAGFM;
			if (ABKPOCKOIPH(out var CJMDPOKNDBD))
			{
				iGDMFMKAGFM = ((!(CJMDPOKNDBD.transform.position.x < transform.position.x)) ? IGDMFMKAGFM.Right : IGDMFMKAGFM.Left);
			}
			else
			{
				iGDMFMKAGFM = ((OPFLIMLHCOI(out var PFNCDJHPLOC) ? (!(PFNCDJHPLOC.transform.position.x < transform.position.x)) : (PJLJGMABHBI != IGDMFMKAGFM.Right)) ? IGDMFMKAGFM.Right : IGDMFMKAGFM.Left);
			}
			BHCLPEPPOCO = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
			GOEFDNBJADG = false;
			PJLJGMABHBI = iGDMFMKAGFM;
			if (iGDMFMKAGFM == IGDMFMKAGFM.Left)
			{
				JIAGOAIIOPK("Attack_L");
				characterBindInfo.GBLOFKPKJGM?.FPNPPHIPMGF(JMIBAFKJDJF: false);
				characterBindInfo.GBLOFKPKJGM?.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			else
			{
				JIAGOAIIOPK("Attack_R");
				characterBindInfo.PNOFGIINEFJ?.FPNPPHIPMGF(JMIBAFKJDJF: false);
				characterBindInfo.PNOFGIINEFJ?.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
		}
	}

	private bool ABKPOCKOIPH(out Enemy CJMDPOKNDBD)
	{
		float f = float.MaxValue;
		List<Enemy> list = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.enemySpawner.EAKAAHHILCO();
		uint num = LKPKEOCIFAI.EHHLMFOMGHO.EABPFMBILBM;
		CJMDPOKNDBD = null;
		if (list == null || list.Count == 0)
		{
			return false;
		}
		foreach (Enemy item in list)
		{
			if (!item.isDie)
			{
				float num2 = item.transform.position.z - transform.position.z;
				if (!(num2 > (float)num) && !(num2 < (float)(0L - (long)num)) && Mathf.Abs(num2) < Mathf.Abs(f))
				{
					f = num2;
					CJMDPOKNDBD = item;
				}
			}
		}
		return CJMDPOKNDBD != null;
	}

	public void GABKHJBMAGA(uint LHEJKNAMILE)
	{
		CABFBFIIAEI dataById = LKPKEOCIFAI.NGMIHLKFBEP.GetDataById(LHEJKNAMILE);
		if (dataById != null)
		{
			switch ((DGELDACLGGG)dataById.BFMMMAJHFLP)
			{
			case DGELDACLGGG.Time:
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.PLJHBJOPOOD(dataById.KNGOCLAADNG);
				break;
			case DGELDACLGGG.Energy:
				MPKKGIDBGLK(dataById.KNGOCLAADNG);
				break;
			case DGELDACLGGG.Coin:
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.HGPMFMNKGBG(dataById.IHCHOJFOAAJ, dataById.KNGOCLAADNG);
				break;
			case DGELDACLGGG.Attack:
				aircraft.IHAIFHJPBDI(dataById.KNGOCLAADNG);
				break;
			}
			EffectFx effectFx = Singleton<DPONOAHHMCK>.Instance.IFNOGMCLLNE(dataById.FHPDPDCHAJK);
			if (effectFx != null)
			{
				effectFx.transform.SetParent(aircraft.bindInfo.BIBOEBOEBBG());
				effectFx.transform.MDCAEBBOIKK();
				effectFx.LEEGGLBECPL(2f);
			}
		}
	}

	public void CPKJKJHHAFF(float EIEPAEMPNJH)
	{
		if (!isCrashing && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Finish && !(EIEPAEMPNJH <= 0f))
		{
			curSpeed = Mathf.Max(curSpeed - EIEPAEMPNJH, minSpeed);
			GIJMHGINMMN();
			characterBindInfo?.PNMPNFJCAHC?.LEEGGLBECPL(3f);
			if (GBHHJDCNCLH != null)
			{
				IPGPANPBCMJ(JMIBAFKJDJF: true);
				IDGICAAGHNK = true;
				IKINBLNCEGG = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
			}
			LoggerHelper.Info($"玩家触发减速，减速值：{EIEPAEMPNJH}，当前速度：{curSpeed}");
		}
	}

	public void KNJPDKOFMHG(MotorcycleObstacle HIBEBMKDCCD)
	{
		if (!(HIBEBMKDCCD == null) && HIBEBMKDCCD.obstacleConfig != null && !HIBEBMKDCCD.hasCrash && HIBEBMKDCCD.isObstacling)
		{
			uint num = HIBEBMKDCCD.obstacleConfig.JDGEECLDHEH();
			CPKJKJHHAFF(num);
		}
	}

	private void IEDOCPKONAP()
	{
		LoggerHelper.Info("施放奥义结束");
		isCrashing = false;
		MDADCLKJBNL = 0f;
		curSpeed = normalSpeed;
		KDAENHOMGIP();
		characterBindInfo?.ANGCDEJFKHP?.FPNPPHIPMGF(JMIBAFKJDJF: false);
	}

	private void KIHHCNJFODM()
	{
		float value = (curSpeed - minNormalSpeed) / (normalSpeed - minNormalSpeed);
		value = Mathf.Clamp(value, 0f, 1f);
		CriWareAudioController.OMKLKPCCDLE("AisacControl_08", value);
		if (curTurnAngle * lastTurnAngle < 0f)
		{
			CGBMGEDJEOK.HOJGFFBKCPA(1020635);
		}
	}

	private void GIPNLEPJBDA()
	{
		acceleration = 0f;
		List<double> list = gunData.MLAONHLBDOC();
		for (int i = 0; i < gunData.OMBHGLCCMJH.Count; i++)
		{
			uint num = gunData.PMGJNPMKGBM[i];
			if (list.Count > i)
			{
				num += (uint)list.get_Item(i);
			}
			uint num2 = gunData.OMBHGLCCMJH[i];
			if (curSpeed <= (float)num)
			{
				acceleration = num2;
				break;
			}
		}
	}

	public void BNJCLEKCEOB(EnemyAttackItem JNEGPPIKMFC)
	{
		if (!(JNEGPPIKMFC == null))
		{
			uint num = JNEGPPIKMFC.enemy.enemyData.OHEMFOKMFOE();
			CPKJKJHHAFF(num);
		}
	}

	private void IIHICDJIHCC()
	{
		if (characterBindInfo != null)
		{
			characterBindInfo.DPDGBGHPPAO?.FPNPPHIPMGF(isCrashing);
			characterBindInfo.HHCJPOAMCNJ?.FPNPPHIPMGF(!isCrashing && curSpeed > 0f);
		}
		GameObject pJIBLJBPEAO = Singleton<DPONOAHHMCK>.Instance.DMJCHFNFGEN();
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState == BFDJKEOOMLC.Finish)
		{
			pJIBLJBPEAO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			pJIBLJBPEAO.KJKHOEOBEPE(curSpeed >= minNormalSpeed);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.ILJLENLMHEA)
		{
			characterBindInfo?.HHCJPOAMCNJ?.FPNPPHIPMGF(JMIBAFKJDJF: true);
		}
		else
		{
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState == BFDJKEOOMLC.Pause)
			{
				return;
			}
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState == BFDJKEOOMLC.Finish)
			{
				curTurnAngle = 0f;
				if (isCrashing)
				{
					IEDOCPKONAP();
				}
			}
			else if (turnState == NIMKFGGHHFI.Left)
			{
				curTurnAngle = Mathf.Lerp(curTurnAngle, 0f - maxTurnAngle, turnSpeed * Time.deltaTime);
			}
			else if (turnState == NIMKFGGHHFI.Right)
			{
				curTurnAngle = Mathf.Lerp(curTurnAngle, maxTurnAngle, turnSpeed * Time.deltaTime);
			}
			else
			{
				curTurnAngle = Mathf.Lerp(curTurnAngle, 0f, turnReturnSpeed * Time.deltaTime);
			}
			GIPNLEPJBDA();
			CNGPEIFOHOD();
			if (!isCrashing)
			{
				KFICFPHAHJH();
			}
			EHKBALHNPNC();
			FOJDJFJAJGA(curTurnAngle);
			characterRole.FOJDJFJAJGA(curTurnAngle);
			CIAGJDNPHJN();
			APPFDCNLBKK();
			CEJNHGHOPNL();
			IIHICDJIHCC();
			KIHHCNJFODM();
			if (IDGICAAGHNK && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - IKINBLNCEGG >= 3f)
			{
				IPGPANPBCMJ(JMIBAFKJDJF: false);
				IDGICAAGHNK = false;
			}
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.isFirePowerFull)
			{
				curCrashNum = DBKAGNFBLDG;
			}
			lastTurnAngle = curTurnAngle;
		}
	}

	private void IPGPANPBCMJ(bool JMIBAFKJDJF)
	{
		if (!(GBHHJDCNCLH == null))
		{
			GBHHJDCNCLH.SetFloat("_EmissiveIntensity", JMIBAFKJDJF ? 10 : 0);
		}
	}

	public void GIJMHGINMMN()
	{
		JIAGOAIIOPK("Slow");
	}

	public void MPKKGIDBGLK(uint INBEPFFJIJG)
	{
		curCrashNum = Math.Min(curCrashNum + INBEPFFJIJG, DBKAGNFBLDG);
	}

	public void KDAENHOMGIP()
	{
		JIAGOAIIOPK("DashEnd");
	}

	public void LPGHBBNLIFA()
	{
		FAGHHFMMNLH();
		characterType = PKANHJAGAIG.Player;
		name = "Player";
		transform.forward = Vector3.forward;
		transform.position = new Vector3(0f, 0.01f, AEECHBBONGO.JLODJCEFOLD);
		lastPos = transform.position;
		gunData = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gunData;
		turnState = NIMKFGGHHFI.Straight;
		List<double> list = gunData.MLAONHLBDOC();
		minNormalSpeed = gunData.LDJOEDOODNC;
		normalSpeed = gunData.PMGJNPMKGBM[gunData.PMGJNPMKGBM.Count - 1];
		if (list.Count > 0)
		{
			normalSpeed += (float)list.get_Item(list.Count - 1);
		}
		minSpeed = gunData.LDJOEDOODNC;
		acceleration = 0f;
		deceleration = gunData.FKHNNGEGHHC;
		crashSpeed = gunData.DPGPNPDPKIG;
		curSpeed = gunData.PMGJNPMKGBM[0];
		if (list.Count > 0)
		{
			curSpeed += (float)list.get_Item(0);
		}
		BFIIBELLCHJ = 0f;
		curCrashNum = 0u;
		isCrashing = false;
		MDADCLKJBNL = 0f;
		BHCLPEPPOCO = 0f;
		GOEFDNBJADG = true;
		leftEnemyAdsorb = null;
		rightEnemyAdsorb = null;
		aircraft?.LPGHBBNLIFA(this, gunData.GHPEEAJIFEO);
	}

	protected override void AMAIOGNBIPI()
	{
		base.AMAIOGNBIPI();
		MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.EKJGLLEMJIA();
	}

	private void APPFDCNLBKK()
	{
		if (isCrashing && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - MDADCLKJBNL >= (float)gunData.OPJGNBCPCEL() * 0.001f)
		{
			IEDOCPKONAP();
		}
	}

	private void CIAGJDNPHJN()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - BFIIBELLCHJ >= 0.1f)
		{
			BFIIBELLCHJ = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
			uint num = gunData.FEKOKPPKOHN();
			MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.FKOHMBGDKNM(this, num);
		}
		List<Enemy> list = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.enemySpawner.EAKAAHHILCO();
		if (list == null || list.Count == 0)
		{
			return;
		}
		float curGameTime = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		if (leftEnemyAdsorb != null && curGameTime - leftEnemyAdsorb.lastAdsorptionTime > (float)leftEnemyAdsorb.enemyData.BLOELPFOHCK / 1000f)
		{
			leftEnemyAdsorb = null;
		}
		if (rightEnemyAdsorb != null && curGameTime - rightEnemyAdsorb.lastAdsorptionTime > (float)rightEnemyAdsorb.enemyData.BLOELPFOHCK / 1000f)
		{
			rightEnemyAdsorb = null;
		}
		foreach (Enemy item in list)
		{
			if (!item.isDie && !(item.lastAdsorptionTime + (float)item.enemyData.BLOELPFOHCK / 1000f + (float)LKPKEOCIFAI.EHHLMFOMGHO.IFOPGIDODHM / 1000f > MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime) && (double)Mathf.Abs(item.transform.position.z - transform.position.z) < gunData.JMKJAJDBNOI[1] && (double)Mathf.Abs(item.transform.position.x - transform.position.x) < gunData.JMKJAJDBNOI[0])
			{
				if ((double)(item.transform.position.x - transform.position.x) > 0.5 && rightEnemyAdsorb == null)
				{
					LoggerHelper.Info("XXXXX右吸附");
					rightEnemyAdsorb = item;
					item.lastAdsorptionTime = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
				}
				else if ((double)(item.transform.position.x - transform.position.x) < -0.5 && leftEnemyAdsorb == null)
				{
					LoggerHelper.Info("XXXXX左吸附");
					leftEnemyAdsorb = item;
					item.lastAdsorptionTime = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
				}
			}
		}
	}

	public void JGIKCLMFLMM(uint INBEPFFJIJG)
	{
		curCrashNum = Math.Max(curCrashNum - INBEPFFJIJG, 0u);
	}

	public void IPLBFCDMBAE()
	{
		JIAGOAIIOPK("DashStart");
	}

	public void JHPODMNBCBF()
	{
		LoggerHelper.Info("施放奥义开始");
		isCrashing = true;
		MDADCLKJBNL = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		JGIKCLMFLMM(gunData.OCABIFALPIC);
		curSpeed = crashSpeed;
		IPLBFCDMBAE();
		MonoSingleton<MotorcycleCameraController>.IMEHFOJFKKB.AIADNMINANC();
		characterBindInfo?.ANGCDEJFKHP?.FPNPPHIPMGF(JMIBAFKJDJF: true);
		if (Singleton<LGFPJBAJONI>.Instance.OGILLAGFNAL(FBCPBBOHEBN.UltimateDurationBoost, out var _))
		{
			CGBMGEDJEOK.HOJGFFBKCPA(1020631);
		}
		else
		{
			CGBMGEDJEOK.HOJGFFBKCPA(1020630);
		}
	}

	private void CEJNHGHOPNL()
	{
		if (!GOEFDNBJADG && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - BHCLPEPPOCO >= (float)gunData.BBOKFONGHKP / 1000f)
		{
			GOEFDNBJADG = true;
			MJENDCIGAKL();
		}
	}

	public void LCLPMFJFMPE(Enemy LMCLLHKLKJH)
	{
		if (!(LMCLLHKLKJH == null) && isCrashing)
		{
			LMCLLHKLKJH.BEOJMBBFPAO(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player, uint.MaxValue);
		}
	}

	public bool JNOLPIDOFGP()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.ILJLENLMHEA || MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Playing)
		{
			return false;
		}
		return curCrashNum >= gunData.OCABIFALPIC;
	}

	private bool OPFLIMLHCOI(out MotorcycleObstacle PFNCDJHPLOC)
	{
		float num = float.MaxValue;
		HashSet<MotorcycleObstacle> oHKHENECJIH = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.OHKHENECJIH;
		PFNCDJHPLOC = null;
		if (oHKHENECJIH == null || oHKHENECJIH.Count == 0)
		{
			return false;
		}
		uint num2 = LKPKEOCIFAI.EHHLMFOMGHO.EABPFMBILBM;
		foreach (MotorcycleObstacle item in oHKHENECJIH)
		{
			if (item.JMPMDLNJKKJ())
			{
				float num3 = item.transform.position.z - aircraft.transform.position.z;
				if (!(num3 > (float)num2) && num3 > 0f && num3 < num)
				{
					num = num3;
					PFNCDJHPLOC = item;
				}
			}
		}
		return PFNCDJHPLOC != null;
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, DHEOCPONLHG.PPOMFPJJPFJ("Friend"));
		SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (!skinnedMeshRenderer.enabled)
			{
				continue;
			}
			Material[] materials = skinnedMeshRenderer.materials;
			foreach (Material material in materials)
			{
				if (material.name.Contains("taillight_uber"))
				{
					GBHHJDCNCLH = material;
				}
			}
			break;
		}
		IPGPANPBCMJ(JMIBAFKJDJF: false);
	}

	public Player()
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

	private void MJENDCIGAKL()
	{
		Vector3 position = transform.position;
		if (PJLJGMABHBI == IGDMFMKAGFM.Left)
		{
			position.x -= (float)gunData.IDBGLKDNNLK[0] / 2f;
		}
		else
		{
			position.x += (float)gunData.IDBGLKDNNLK[0] / 2f;
		}
		Collider[] array = Physics.OverlapBox(position, new Vector3((float)gunData.IDBGLKDNNLK[0] / 2f, 50f, (float)gunData.IDBGLKDNNLK[1]), transform.rotation, LayerMask.GetMask("Hit", "Enemy", "DarkItem"));
		foreach (Collider collider in array)
		{
			if (collider.gameObject.layer == LayerMask.NameToLayer("Hit"))
			{
				MotorcycleObstacle component = collider.gameObject.GetComponent<MotorcycleObstacle>();
				if (component != null)
				{
					component.BEOJMBBFPAO(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player, gunData.PDAFHICGPFD);
					if (component.JMPMDLNJKKJ())
					{
						component.KOGGFNGBBKL(transform, LKPKEOCIFAI.EHHLMFOMGHO.HAAIPHNEGLK);
					}
				}
			}
			else if (collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
			{
				Enemy component2 = collider.GetComponent<Enemy>();
				if (component2 != null)
				{
					component2.BEOJMBBFPAO(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player, gunData.PDAFHICGPFD, PJLJGMABHBI);
				}
			}
		}
	}
}
