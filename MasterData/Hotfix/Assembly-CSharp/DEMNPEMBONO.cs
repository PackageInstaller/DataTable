using System.Collections.Generic;

public class DEMNPEMBONO
{
	private static Dictionary<EDOMPJEFDNM, int> GFOMKLLJCLE;

	private static Dictionary<PPBJMMAKNFO, int> DFNKGHOCMAD;

	private static readonly EDOMPJEFDNM[] IMIKEIEBFBH = new EDOMPJEFDNM[45]
	{
		EDOMPJEFDNM.StateComp,
		EDOMPJEFDNM.FSMComp,
		EDOMPJEFDNM.AttributeComp,
		EDOMPJEFDNM.ElementComp,
		EDOMPJEFDNM.BuffComp,
		EDOMPJEFDNM.ShootComp,
		EDOMPJEFDNM.SkillComp,
		EDOMPJEFDNM.PhysicComp,
		EDOMPJEFDNM.WeaponComp,
		EDOMPJEFDNM.MoveComp,
		EDOMPJEFDNM.AIComp,
		EDOMPJEFDNM.ViewComp,
		EDOMPJEFDNM.EntityReceiveInputComp,
		EDOMPJEFDNM.DarKovBtComp,
		EDOMPJEFDNM.ActorPickHandler,
		EDOMPJEFDNM.BePickComp,
		EDOMPJEFDNM.DarKovTeleportComp,
		EDOMPJEFDNM.EnemyInputHelperComp,
		EDOMPJEFDNM.PerformComp,
		EDOMPJEFDNM.HitComp,
		EDOMPJEFDNM.LocalCalcAttributeComp,
		EDOMPJEFDNM.ItemComp,
		EDOMPJEFDNM.GrassCollisionComp,
		EDOMPJEFDNM.VoiceComp,
		EDOMPJEFDNM.EquipComp,
		EDOMPJEFDNM.InteractCtrlComp,
		EDOMPJEFDNM.AttackTrrigerComp,
		EDOMPJEFDNM.AutoTriggerComp,
		EDOMPJEFDNM.InteractiveSerachPickerComp,
		EDOMPJEFDNM.AlarmNotifyComp,
		EDOMPJEFDNM.CameraFocusAreaComp,
		EDOMPJEFDNM.ShooterBeAttackComp,
		EDOMPJEFDNM.QuestComp,
		EDOMPJEFDNM.DarKovFacingComp,
		EDOMPJEFDNM.BulletComp,
		EDOMPJEFDNM.ProjectileComp,
		EDOMPJEFDNM.AreaComp,
		EDOMPJEFDNM.CoverComp,
		EDOMPJEFDNM.SkillPointComp,
		EDOMPJEFDNM.TriggerComp,
		EDOMPJEFDNM.NpcControlComp,
		EDOMPJEFDNM.DarKovPreciseTurnComp,
		EDOMPJEFDNM.ShieldComp,
		EDOMPJEFDNM.ElementalStainComp,
		EDOMPJEFDNM.ChainComp
	};

	private static readonly PPBJMMAKNFO[] DLKBFECAAPC = new PPBJMMAKNFO[24]
	{
		PPBJMMAKNFO.ModelComp,
		PPBJMMAKNFO.AnimationComp,
		PPBJMMAKNFO.EffectComp,
		PPBJMMAKNFO.SoundComp,
		PPBJMMAKNFO.DarKovMoveViewComp,
		PPBJMMAKNFO.DarKovUnitMaterialVHComp,
		PPBJMMAKNFO.DarKovInvisibilityEffectComp,
		PPBJMMAKNFO.DarKovReplaceableModelComp,
		PPBJMMAKNFO.DarKovFadeEffect,
		PPBJMMAKNFO.DarKovPlayerShadowLightEffect,
		PPBJMMAKNFO.BulletTransformComp,
		PPBJMMAKNFO.InteractObjHeadIconComp,
		PPBJMMAKNFO.HUDComp,
		PPBJMMAKNFO.ProjectileTransformComp,
		PPBJMMAKNFO.AnimancerComp,
		PPBJMMAKNFO.SkillWaringComp,
		PPBJMMAKNFO.InteractDotComp,
		PPBJMMAKNFO.DkDecoEffectComp,
		PPBJMMAKNFO.LaserComp,
		PPBJMMAKNFO.ElevatorBlockViewComp,
		PPBJMMAKNFO.VisionDynamicOccluderComp,
		PPBJMMAKNFO.ShieldViewComp,
		PPBJMMAKNFO.ModelMonoComp,
		PPBJMMAKNFO.ChainLinkComp
	};

	public static int OEMIHKFKKHP(EDOMPJEFDNM JJHIEGJDPCP)
	{
		if (GFOMKLLJCLE == null)
		{
			LPGHBBNLIFA();
		}
		if (GFOMKLLJCLE.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		return -1;
	}

	public static int OEMIHKFKKHP(NIDNNLOIEEE EIKBPCDDPBM)
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(EIKBPCDDPBM.GetType(), out EDOMPJEFDNM DADOPOJBBPO))
		{
			return OEMIHKFKKHP(DADOPOJBBPO);
		}
		return -1;
	}

	private static void LPGHBBNLIFA()
	{
		GFOMKLLJCLE = new Dictionary<EDOMPJEFDNM, int>(IMIKEIEBFBH.Length);
		for (int i = 0; i < IMIKEIEBFBH.Length; i++)
		{
			GFOMKLLJCLE.Add(IMIKEIEBFBH[i], i);
		}
		DFNKGHOCMAD = new Dictionary<PPBJMMAKNFO, int>(DLKBFECAAPC.Length);
		for (int j = 0; j < DLKBFECAAPC.Length; j++)
		{
			DFNKGHOCMAD.Add(DLKBFECAAPC[j], j);
		}
	}

	public static int OEMIHKFKKHP(PPBJMMAKNFO JJHIEGJDPCP)
	{
		if (DFNKGHOCMAD.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		return -1;
	}

	public DEMNPEMBONO()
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

	public static int OEMIHKFKKHP(BOKNLBMHDEO EIKBPCDDPBM)
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(EIKBPCDDPBM.GetType(), out PPBJMMAKNFO DADOPOJBBPO))
		{
			return OEMIHKFKKHP(DADOPOJBBPO);
		}
		return -1;
	}
}
