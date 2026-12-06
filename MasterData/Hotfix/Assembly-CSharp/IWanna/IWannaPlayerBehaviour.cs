using Spine.Unity;
using UnityEngine;

namespace IWanna;

public class IWannaPlayerBehaviour : IWannaCommonBehaviour
{
	private IWannaPlayerBlackboard ICIFKLCECDC
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFE37*/;
		}
	}

	protected override void BCBOEILLANC()
	{
		ICIFKLCECDC.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Die);
		if (!FPHOIBFAAOC())
		{
			BCEJMPBBNAB.IMEHFOJFKKB.FGMHMNPJKOF();
		}
	}

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		base.HBLIGMPPIDN(IPGDKGJKDNO);
		switch (IPGDKGJKDNO.NLCEOGLCJCH)
		{
		case PNPHMCOCELJ.PlayerShot:
			BHOILMBHDEB(IPGDKGJKDNO as BLGFFBALIEP);
			break;
		case PNPHMCOCELJ.PlayerTeleport:
			EMLOJHHCDIL(IPGDKGJKDNO as DLEPKJLPABH);
			break;
		case PNPHMCOCELJ.PlayerReborn:
			CIDDIHNNCJM();
			break;
		case PNPHMCOCELJ.PlayerWin:
			DMHHIHFPMGB();
			break;
		case PNPHMCOCELJ.PlayerChangeSkin:
			KOFKJJJOMON(IPGDKGJKDNO as IEEHBFBHAKP);
			break;
		case PNPHMCOCELJ.PlayerDoRebornEffect:
			ABFGKPPPNOL(IPGDKGJKDNO as PAMHINPCECB);
			break;
		case PNPHMCOCELJ.PlayerCameraSetup:
			break;
		}
	}

	private void BHOILMBHDEB(BLGFFBALIEP FJIJPJEHALB)
	{
		if (!(ICIFKLCECDC == null) && ICIFKLCECDC.PlayerType == AEINJNKJDLI.GunAvatar)
		{
			NMBMNCBKNHM.KIOMHMGBHLJ(ICIFKLCECDC.ShotDamage, ICIFKLCECDC.ShotSpeed, PJOPLFMLOPC<IWannaActorBase>(), ICIFKLCECDC.ShotEffect?.transform, null)?.DGFCIHCNDKP();
			ICIFKLCECDC.AnimationProxy?.PADJHECFOCO(PlayerAnimationStatus.Attack);
			ICIFKLCECDC.ShotEffect?.PADJHECFOCO();
			EPOBHNEKDIE.NKBMHFCILDN(PJOPLFMLOPC().gameObject, ICIFKLCECDC.SpineSkin.IJANCPEJPBA);
		}
	}

	protected virtual void KOFKJJJOMON(IEEHBFBHAKP FAGBHLBOCPN)
	{
		if (ICIFKLCECDC.SpineSkin != null && FAGBHLBOCPN.IJANCPEJPBA != ICIFKLCECDC.SpineSkin.IJANCPEJPBA)
		{
			ICIFKLCECDC.spine = null;
			JIFJCJHEIFG();
			ICIFKLCECDC.SpineSkin.GCOIBHGFMOC();
		}
		ICIFKLCECDC.SpineSkin = new ACEOJOHPCLB();
		ICIFKLCECDC.SpineSkin.IJANCPEJPBA = FAGBHLBOCPN.IJANCPEJPBA;
		ICIFKLCECDC.SpineSkin.MAEFCAFLFGJ = ICIFKLCECDC.SpineRoot;
		ICIFKLCECDC.SpineSkin.LCJPHCHEHGO = JPKCNEBGOLB;
		ICIFKLCECDC.SpineSkin.MMLKGEJFGGL();
	}

	private void CIDDIHNNCJM()
	{
		IWannaSavePointActor wannaSavePointActor = EMLIFKNOFMP.FFIDBACBGBP<IWannaSavePointActor>("STAGE_REBORN_CHECKPOINT");
		Transform transform = ((!(wannaSavePointActor != null)) ? EMLIFKNOFMP.FFIDBACBGBP<IWannaGameStartPointActor>("STAGE_GAME_START_CHECKPOINT").transform : wannaSavePointActor.transform);
		PJOPLFMLOPC().transform.position = transform.position;
		ICIFKLCECDC.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Idle);
		ICIFKLCECDC.Reset();
	}

	public override void OJNLJMOFNAK()
	{
		JIFJCJHEIFG();
		base.OJNLJMOFNAK();
	}

	public override void DHOKOFBGMEO()
	{
		base.DHOKOFBGMEO();
		if (HGKKDKBDJID.ONGAAHNPJDP(NLHHOAOBHNP.LHBHLKHEAEH))
		{
			IWannaGameLauncher.Instance.OMHFLFCDAJI();
		}
		if (HGKKDKBDJID.ONGAAHNPJDP(NLHHOAOBHNP.EHOPOGCFHIG))
		{
			ICIFKLCECDC.shotLatch = true;
		}
		ICIFKLCECDC.SpineSkin.CIIPDBHGNNM(ICIFKLCECDC.IGHDMILPJAK);
	}

	private void EMLOJHHCDIL(DLEPKJLPABH FJIJPJEHALB)
	{
		PJOPLFMLOPC().transform.position = FJIJPJEHALB.AFEANGCIHIP;
		ICIFKLCECDC.AnimationProxy.EPHMKCBDBDC(PlayerAnimationStatus.Idle);
	}

	public IWannaPlayerBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void ABFGKPPPNOL(PAMHINPCECB FJIJPJEHALB)
	{
		ICIFKLCECDC.RebornEffect.PADJHECFOCO();
	}

	protected bool FPHOIBFAAOC()
	{
		if (EMLIFKNOFMP.FECPDCGHPEG("STAGE_ON_PLAYER_REBORN") && EMLIFKNOFMP.PJJMNKGBKFB<bool>("STAGE_ON_PLAYER_REBORN"))
		{
			return EMLIFKNOFMP.PJJMNKGBKFB<bool>("STAGE_ON_PLAYER_REBORN");
		}
		return false;
	}

	private void JIFJCJHEIFG()
	{
		if ((bool)ICIFKLCECDC.ShotEffect)
		{
			FNOAEGPOJKD.GCCMABMJBBD(ICIFKLCECDC.ShotEffect.gameObject);
			ICIFKLCECDC.ShotEffect = null;
		}
	}

	protected virtual void DMHHIHFPMGB()
	{
		if (ICIFKLCECDC.PLMDNFIBIJF(HAFEAFKOIAH.Win))
		{
			Debug.LogError("已经赢了");
			return;
		}
		ICIFKLCECDC.PKBJDDMKOOD(HAFEAFKOIAH.Win);
		ICIFKLCECDC.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Win);
		BCEJMPBBNAB.IMEHFOJFKKB.IMEGODEIJCJ();
	}

	private void JPKCNEBGOLB(ACEOJOHPCLB NIJLNHMFAOL)
	{
		Transform transform = NIJLNHMFAOL.KPMGFHOHHOF.transform;
		transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
		transform.localPosition = new Vector3(0f, -0.312f, 0f);
		transform.gameObject.GetComponent<SkeletonAnimation>();
		transform.gameObject.GetComponent<MeshRenderer>().sortingOrder = 12;
		transform.gameObject.GetComponent<BoxCollider>().enabled = false;
		GFSpine component = transform.gameObject.GetComponent<GFSpine>();
		ICIFKLCECDC.spine = component;
		ICIFKLCECDC.FLLKJACFLBN();
		if (ICIFKLCECDC.PlayerType == AEINJNKJDLI.GunAvatar)
		{
			Transform transform2 = FNOAEGPOJKD.ONLCDHGBEAI(component.transform, "Ui_Right");
			if (transform2 != null)
			{
				GameObject gameObject = FNOAEGPOJKD.IDOCLMMMDFD("Effect_activity/Platform/Platform_ShotEffect");
				if ((bool)gameObject)
				{
					ICIFKLCECDC.ShotEffect = gameObject.AddComponent<IWannaEffect>();
					gameObject.transform.parent = transform2;
					gameObject.transform.localPosition = ICIFKLCECDC.ShotEffectPos;
					gameObject.transform.localScale = Vector3.one;
					gameObject.transform.localRotation = Quaternion.identity;
				}
			}
		}
		else
		{
			Transform transform3 = FNOAEGPOJKD.ONLCDHGBEAI(component.transform, "Ui_Right");
			if (transform3 != null)
			{
				GameObject gameObject2 = FNOAEGPOJKD.IDOCLMMMDFD("Effect_activity/Platform/Platform_Knife");
				if ((bool)gameObject2)
				{
					ICIFKLCECDC.SwordEffect = gameObject2.AddComponent<IWannaEffect>();
					ICIFKLCECDC.SwordEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
					gameObject2.transform.parent = transform3;
					gameObject2.transform.localPosition = ICIFKLCECDC.HEFKGLKJDDN.EBDEBHOMNGA;
					gameObject2.transform.localScale = Vector3.one;
					gameObject2.transform.localRotation = Quaternion.identity;
					if (ICIFKLCECDC.HEFKGLKJDDN.DOHNFJGIJDP.NLMFJAOFKBL(IWannaGameAbilityAttributeType.EffectSpeed, out var IMBDBDFDNLH))
					{
						ICIFKLCECDC.SwordEffect.BOCLKFPEKMF(IMBDBDFDNLH);
						ICIFKLCECDC.SwordEffect.IAGOOHDEMIK(10);
					}
				}
			}
		}
		ICIFKLCECDC.AnimationProxy.EPHMKCBDBDC(PlayerAnimationStatus.Idle);
	}
}
