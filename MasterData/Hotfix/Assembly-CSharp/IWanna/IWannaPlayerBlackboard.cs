using UnityEngine;

namespace IWanna;

public class IWannaPlayerBlackboard : LocomotionBlackboard
{
	[Tooltip("发射点位。")]
	public Transform ShotPoint;

	[Tooltip("子弹速度。")]
	public float ShotSpeed = 1f;

	[Tooltip("子弹伤害。")]
	public int ShotDamage = 1;

	[Tooltip("Spine根节点。")]
	public Transform SpineRoot;

	[Tooltip("Spine皮肤。")]
	public ACEOJOHPCLB SpineSkin;

	[JDIMOFDFJIA]
	public AEINJNKJDLI PlayerType = AEINJNKJDLI.GunAvatar;

	[JDIMOFDFJIA]
	[Tooltip("动画代理")]
	public PlayerAnimationProxy AnimationProxy;

	[Tooltip("重生特效")]
	public IWannaEffect RebornEffect;

	[Tooltip("开火特效")]
	[JDIMOFDFJIA]
	public IWannaEffect ShotEffect;

	[Tooltip("中摇释放时播放的挥剑特效")]
	[JDIMOFDFJIA]
	public IWannaEffect SwordEffect;

	public IWannaGameAbility Ability = new IWannaGameAbility();

	public override float CLBHAINPIOK
	{
		get
		{
			if (SpineSkin == null)
			{
				return 1f;
			}
			return HEFKGLKJDDN?.CLBHAINPIOK ?? 1f;
		}
	}

	public DIBIHBDMBEH HEFKGLKJDDN
	{
		get
		{
			if (SpineSkin == null)
			{
				return null;
			}
			if (JLMNACCFHDN.HEFKGLKJDDN.TryGetValue(SpineSkin.IJANCPEJPBA, out var value))
			{
				return value;
			}
			return null;
		}
	}

	public override void Reset()
	{
		base.Reset();
	}

	public void FLLKJACFLBN()
	{
		PlayerType = AEINJNKJDLI.GunAvatar;
		if (SpineSkin != null)
		{
			string iJANCPEJPBA = SpineSkin.IJANCPEJPBA;
			if (iJANCPEJPBA == "Phaetusa" || iJANCPEJPBA == "Sextans")
			{
				PlayerType = AEINJNKJDLI.SwordAvatar;
			}
			else
			{
				PlayerType = AEINJNKJDLI.GunAvatar;
			}
		}
		Ability = HEFKGLKJDDN?.DOHNFJGIJDP;
	}

	public override void NLMNLBHEANJ()
	{
		Ability = null;
		base.NLMNLBHEANJ();
	}
}
