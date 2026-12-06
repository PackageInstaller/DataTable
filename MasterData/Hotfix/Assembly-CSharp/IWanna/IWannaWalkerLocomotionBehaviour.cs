using UnityEngine;

namespace IWanna;

public class IWannaWalkerLocomotionBehaviour : LocomotionBehaviour
{
	private unsafe IWannaWalkerBlackboard IPCAGCKCGLI
	{
		get
		{
			//IL_0004: Expected Obj, but got I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (IWannaWalkerBlackboard)(*(byte*)(nint)/*Error near IL_0003: Stack underflow*/);
		}
	}

	protected override bool AEKALABLLLK()
	{
		bool result = GONFFBPLNAK.FECPDCGHPEG("LOCOMOTION_JUMP_UP");
		GONFFBPLNAK.KHDNOAGFLFD("LOCOMOTION_JUMP_UP");
		return result;
	}

	public IWannaWalkerLocomotionBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAE*/;
	}

	protected override bool JNEDMNALAGB(Collider2D IJJOKMHFOKD)
	{
		if (IJJOKMHFOKD != IPCAGCKCGLI.collider2d)
		{
			ActorCollider2D component = IJJOKMHFOKD.gameObject.GetComponent<ActorCollider2D>();
			if (component == null)
			{
				return true;
			}
			if (component.mActor == null)
			{
				return true;
			}
			if (component.mActor.DNHJLDIDFHK() == JCBJLMJPPFG.IWannaSpikes || component.mActor.DNHJLDIDFHK() == JCBJLMJPPFG.IWannaMapTile)
			{
				return true;
			}
		}
		return false;
	}

	public override void NPDMGKJOMDO()
	{
		base.NPDMGKJOMDO();
		GONFFBPLNAK.GADGCNEMIBJ("LOCOMOTION_HORIZONTAL", 0f);
	}

	protected override void BFIOPAOHAGE()
	{
		IPCAGCKCGLI.AnimationProxy.PADJHECFOCO(IMAJGGLJHOP.Idle);
	}

	protected override bool KKAIGJFMGFI()
	{
		bool result = GONFFBPLNAK.FECPDCGHPEG("LOCOMOTION_COMMON_SHOT");
		GONFFBPLNAK.KHDNOAGFLFD("LOCOMOTION_COMMON_SHOT");
		return result;
	}

	protected override float MJEPGLKAHDM()
	{
		if (!GONFFBPLNAK.FECPDCGHPEG("LOCOMOTION_HORIZONTAL"))
		{
			return 0f;
		}
		return GONFFBPLNAK.PJJMNKGBKFB<float>("LOCOMOTION_HORIZONTAL");
	}

	protected override bool ODPKECBBKLG()
	{
		bool result = GONFFBPLNAK.FECPDCGHPEG("LOCOMOTION_JUMP_DOWN");
		GONFFBPLNAK.KHDNOAGFLFD("LOCOMOTION_JUMP_DOWN");
		return result;
	}

	protected override void AIILEPPLLFB()
	{
		GONFFBPLNAK.GADGCNEMIBJ("LOCOMOTION_HORIZONTAL", IPCAGCKCGLI.speed);
	}

	protected override void ACGGPJLJKCA(bool KJHBGFCCFCE)
	{
		Vector3 localScale = IPCAGCKCGLI.VisRoot.localScale;
		int num = ((IPCAGCKCGLI.transform.localScale.x > 0f) ? 1 : (-1));
		IPCAGCKCGLI.VisRoot.localScale = new Vector3((float)(num * (KJHBGFCCFCE ? 1 : (-1))) * Mathf.Abs(localScale.x), localScale.y, localScale.z);
	}

	protected override Vector2 EBEFCAFCHKO()
	{
		if (!(IPCAGCKCGLI.speed >= 0f))
		{
			return Vector2.left;
		}
		return Vector2.right;
	}

	protected override void MONCHPKLHJB()
	{
		if (IPCAGCKCGLI.maxSpeed == 0f)
		{
			IPCAGCKCGLI.AnimationProxy.PADJHECFOCO(IMAJGGLJHOP.Idle);
		}
		else
		{
			IPCAGCKCGLI.AnimationProxy.PADJHECFOCO(IMAJGGLJHOP.Move);
		}
	}

	protected override Vector2 IFALDIPLMCM(Vector2 ACEDCBDGEDK, Vector2 AFEANGCIHIP)
	{
		if (!MLIJDNEGMOK(ACEDCBDGEDK, IPCAGCKCGLI.groundDistance, IPCAGCKCGLI.groundMask) && MLIJDNEGMOK(AFEANGCIHIP, IPCAGCKCGLI.groundDistance, IPCAGCKCGLI.groundMask))
		{
			float num = ((AFEANGCIHIP.x - ACEDCBDGEDK.x > 0f) ? (-1f) : 1f);
			IPCAGCKCGLI.speed = Mathf.Abs(IPCAGCKCGLI.speed) * num;
			return ACEDCBDGEDK;
		}
		if (EEOOGDJGAJE(ACEDCBDGEDK, IPCAGCKCGLI.frontWallDistance, out var CDDENBGIPKG))
		{
			float num2 = ((CDDENBGIPKG.x - ACEDCBDGEDK.x > 0f) ? (-1f) : 1f);
			IPCAGCKCGLI.speed = Mathf.Abs(IPCAGCKCGLI.speed) * num2;
			return ACEDCBDGEDK;
		}
		return AFEANGCIHIP;
	}
}
