using System.Collections.Generic;

public class BJEFFPCAGDF
{
	private static Dictionary<BNEAECMAEKM, int> GFOMKLLJCLE;

	private static Dictionary<GMBCPLHBDMI, int> DFNKGHOCMAD;

	private static readonly BNEAECMAEKM[] IMIKEIEBFBH = new BNEAECMAEKM[50]
	{
		BNEAECMAEKM.DzAttributeComponent,
		BNEAECMAEKM.DzStateComponent,
		BNEAECMAEKM.DzSyncComponent,
		BNEAECMAEKM.UnitStatusComp,
		BNEAECMAEKM.DzUnitRotationHelp,
		BNEAECMAEKM.DzViewComponent,
		BNEAECMAEKM.DzUnitTimeScale,
		BNEAECMAEKM.DzPerformActor,
		BNEAECMAEKM.DzSkillComponent,
		BNEAECMAEKM.DzBehaviorTreeProxy,
		BNEAECMAEKM.DzBuffDecorator,
		BNEAECMAEKM.DzBuffComponent,
		BNEAECMAEKM.DzUnitFogComp,
		BNEAECMAEKM.UnitTriggerComp,
		BNEAECMAEKM.PickComp,
		BNEAECMAEKM.DzPlayerBuffDecorator,
		BNEAECMAEKM.UnitMoveComp,
		BNEAECMAEKM.ActorPickHandler,
		BNEAECMAEKM.ActorCoverComp,
		BNEAECMAEKM.UnitActionDispatchComp,
		BNEAECMAEKM.DarkPlayerCameraStatusComp,
		BNEAECMAEKM.GuideComp,
		BNEAECMAEKM.TeleportShowComp,
		BNEAECMAEKM.CameraComp,
		BNEAECMAEKM.DzPlayerStealthStateHandler,
		BNEAECMAEKM.AttackBudgetComp,
		BNEAECMAEKM.DzSoundFieldComp,
		BNEAECMAEKM.DzSoundFieldWaveComp,
		BNEAECMAEKM.AISeekComp,
		BNEAECMAEKM.DzPathMover,
		BNEAECMAEKM.AIMonsterEffectLogicComp,
		BNEAECMAEKM.AISoundFieldComp,
		BNEAECMAEKM.MonsterDisplayPriorityComp,
		BNEAECMAEKM.DzEffectPlayComp,
		BNEAECMAEKM.Deco_ShapeCtrlComp,
		BNEAECMAEKM.DecoGrassCheckMonsterStayComp,
		BNEAECMAEKM.DecoGrassSwayComp,
		BNEAECMAEKM.DzCarConfigDataComp,
		BNEAECMAEKM.DzCarUIStateComp,
		BNEAECMAEKM.DzCarSyncComp,
		BNEAECMAEKM.DzCarPointInteractComp,
		BNEAECMAEKM.InteractiveCheckHoldComp,
		BNEAECMAEKM.DzUnitPerformEventExecute,
		BNEAECMAEKM.VMActiveStateComp,
		BNEAECMAEKM.UnitAimAttackComp,
		BNEAECMAEKM.DzUnitBridgeContext,
		BNEAECMAEKM.DzElementComponent,
		BNEAECMAEKM.DarkCarModuleComp,
		BNEAECMAEKM.DzTeleportCreateComp,
		BNEAECMAEKM.InteractPassableComp
	};

	private static readonly GMBCPLHBDMI[] DLKBFECAAPC = new GMBCPLHBDMI[34]
	{
		GMBCPLHBDMI.DzBuffVHComp,
		GMBCPLHBDMI.DzUnitMoverVHComp,
		GMBCPLHBDMI.DzPhysicsCtrl,
		GMBCPLHBDMI.DzAniStateListenerCom,
		GMBCPLHBDMI.DzWeaponComp,
		GMBCPLHBDMI.DzAnimationComp,
		GMBCPLHBDMI.DzUnitMaterialVHComp,
		GMBCPLHBDMI.AIFovComp,
		GMBCPLHBDMI.DzUnitPerformBeforeDestroy,
		GMBCPLHBDMI.GridShowComp,
		GMBCPLHBDMI.NameTipsComp,
		GMBCPLHBDMI.DzTriggerInteractiveCanBeAimComp,
		GMBCPLHBDMI.DzTriggerInteractiveComp,
		GMBCPLHBDMI.DzMasterAttackTargetComp,
		GMBCPLHBDMI.DzDecoPerformLocker,
		GMBCPLHBDMI.DzDecoPhysicsComp,
		GMBCPLHBDMI.DecoNameTipComp,
		GMBCPLHBDMI.DzDecoEffectComp,
		GMBCPLHBDMI.DzDecoStateAniComp,
		GMBCPLHBDMI.DecoAirDropComp,
		GMBCPLHBDMI.ExplosionCountdownTipComp,
		GMBCPLHBDMI.DzCarAnimatorComp,
		GMBCPLHBDMI.DzCarFxComp,
		GMBCPLHBDMI.DzCarPointFxComp,
		GMBCPLHBDMI.DzStairPreCtrlShowComp,
		GMBCPLHBDMI.DzDecoOutLineComp,
		GMBCPLHBDMI.DzLoveRingComp,
		GMBCPLHBDMI.DzSoundComp,
		GMBCPLHBDMI.DzPerformTrackComp,
		GMBCPLHBDMI.ExploreGateEnoughComp,
		GMBCPLHBDMI.InvisibilityEffectComp,
		GMBCPLHBDMI.ViewOffsetComp,
		GMBCPLHBDMI.DzReplaceableModelComp,
		GMBCPLHBDMI.DzEscapePerformComp
	};

	public static int OEMIHKFKKHP(KJHCBGLKHPJ EIKBPCDDPBM)
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(EIKBPCDDPBM.GetType(), out GMBCPLHBDMI DADOPOJBBPO))
		{
			return OEMIHKFKKHP(DADOPOJBBPO);
		}
		return -1;
	}

	public static int OEMIHKFKKHP(FMABEJIKOKB EIKBPCDDPBM)
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(EIKBPCDDPBM.GetType(), out BNEAECMAEKM DADOPOJBBPO))
		{
			return OEMIHKFKKHP(DADOPOJBBPO);
		}
		return -1;
	}

	public static int OEMIHKFKKHP(GMBCPLHBDMI JJHIEGJDPCP)
	{
		if (DFNKGHOCMAD.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		return -1;
	}

	public BJEFFPCAGDF()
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

	private static void LPGHBBNLIFA()
	{
		GFOMKLLJCLE = new Dictionary<BNEAECMAEKM, int>(IMIKEIEBFBH.Length);
		for (int i = 0; i < IMIKEIEBFBH.Length; i++)
		{
			GFOMKLLJCLE.Add(IMIKEIEBFBH[i], i);
		}
		DFNKGHOCMAD = new Dictionary<GMBCPLHBDMI, int>(DLKBFECAAPC.Length);
		for (int j = 0; j < DLKBFECAAPC.Length; j++)
		{
			DFNKGHOCMAD.Add(DLKBFECAAPC[j], j);
		}
	}

	public static int OEMIHKFKKHP(BNEAECMAEKM JJHIEGJDPCP)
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
}
