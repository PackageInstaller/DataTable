using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class Aircraft : MonoBehaviour
{
	public Animator animator;

	public Character character;

	public float autoAimRange;

	public AircraftBindInfo bindInfo;

	public LPDBNHAGLGO attacker;

	public HDPPKPNPPGP aircraftConfig;

	public uint chargeNum;

	public DEAENJKIFML uiMotorcycleGameWeakness;

	public void DJAMIIDEKOO(MotorcycleObstacle OHIJEKBNFEO)
	{
		if (uiMotorcycleGameWeakness != null)
		{
			uiMotorcycleGameWeakness.KFPGBENBMNM(OHIJEKBNFEO);
		}
	}

	private void Awake()
	{
		animator = gameObject.GetComponent<Animator>();
		bindInfo = gameObject.GetComponent<AircraftBindInfo>();
		uiMotorcycleGameWeakness = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.LAHKEDPGFHL();
	}

	private void Update()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Pause)
		{
			attacker?.Update();
			if (uiMotorcycleGameWeakness != null)
			{
				uiMotorcycleGameWeakness.Update();
			}
		}
	}

	public void IHAIFHJPBDI(uint INBEPFFJIJG)
	{
		chargeNum = (uint)Mathf.Min(aircraftConfig.HEMFLFKFKJL(), chargeNum + INBEPFFJIJG);
		LoggerHelper.Info("获取子弹" + INBEPFFJIJG + " 剩余" + chargeNum + "/" + aircraftConfig.HEMFLFKFKJL());
	}

	public Aircraft()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void DJAMIIDEKOO(Enemy FDBOFJCOJNC)
	{
		if (uiMotorcycleGameWeakness != null)
		{
			uiMotorcycleGameWeakness.KFPGBENBMNM(FDBOFJCOJNC);
		}
	}

	public void CJDDOOCIJKL()
	{
		if (uiMotorcycleGameWeakness != null)
		{
			uiMotorcycleGameWeakness.KGGPGNHALPE();
		}
	}

	public void DEHLIAHLCNB()
	{
		chargeNum = (uint)Mathf.Max(0f, chargeNum - 1);
		LoggerHelper.Info("使用子子弹 剩余" + chargeNum + "/" + aircraftConfig.HEMFLFKFKJL());
	}

	public void LPGHBBNLIFA(Character KNKKOKLLMCC, uint HECKGIFCAIC)
	{
		character = KNKKOKLLMCC;
		aircraftConfig = LKPKEOCIFAI.IDIFFBOHIHD.GetDataById(HECKGIFCAIC);
		autoAimRange = aircraftConfig.FEIDDFDOJIP;
		if (bindInfo != null)
		{
			Transform cMJLLOFCNOM = bindInfo.FHLPKCCNKJC(0);
			attacker = new LPDBNHAGLGO();
			attacker.LPGHBBNLIFA(this, cMJLLOFCNOM);
		}
		chargeNum = 0u;
	}
}
