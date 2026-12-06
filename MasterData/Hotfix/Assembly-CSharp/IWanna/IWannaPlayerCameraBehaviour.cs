using Cinemachine;
using UnityEngine;

namespace IWanna;

public class IWannaPlayerCameraBehaviour : IWannaCommonBehaviour
{
	private Vector2 GDGAIHNOJGH;

	private IWannaPlayerCameraBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaPlayerCameraBlackboard>();

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		base.HBLIGMPPIDN(IPGDKGJKDNO);
		switch (IPGDKGJKDNO.NLCEOGLCJCH)
		{
		case PNPHMCOCELJ.PlayerCameraSetup:
			LJFCBCFJBMG();
			break;
		case PNPHMCOCELJ.PlayerCameraSync:
			COLDJCAAFOG();
			break;
		}
	}

	private void LJFCBCFJBMG()
	{
		ICIFKLCECDC.playerPosProxy = new GameObject("PlayerCamera_PlayerPosProxy").transform;
		ICIFKLCECDC.playerPosProxy.transform.parent = PJOPLFMLOPC().transform.parent;
		IWannaPlayerActor wannaPlayerActor = EMLIFKNOFMP.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
		PolygonCollider2D boundingShape2D = EMLIFKNOFMP.FFIDBACBGBP<PolygonCollider2D>("STAGE_BOUNDARY_COLLIDER");
		ICIFKLCECDC.virtualCamera.Follow = wannaPlayerActor.transform;
		ICIFKLCECDC.confiner.m_BoundingShape2D = boundingShape2D;
		LensSettings lens = ICIFKLCECDC.virtualCamera.m_Lens;
		lens.OrthographicSize = ICIFKLCECDC.orthographicSize;
		ICIFKLCECDC.virtualCamera.m_Lens = lens;
	}

	public unsafe override void DHOKOFBGMEO()
	{
		//IL_0004: Expected F4, but got I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(float*)(nint)/*Error near IL_0004: Stack underflow*/ = checked((sbyte)/*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void OJNLJMOFNAK()
	{
		base.OJNLJMOFNAK();
		if (ICIFKLCECDC.playerPosProxy != null)
		{
			Object.DestroyImmediate(ICIFKLCECDC.playerPosProxy.gameObject);
		}
	}

	public IWannaPlayerCameraBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void COLDJCAAFOG()
	{
		if (ICIFKLCECDC.playerPosProxy != null)
		{
			IWannaPlayerActor wannaPlayerActor = EMLIFKNOFMP.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
			if (wannaPlayerActor != null)
			{
				ICIFKLCECDC.playerPosProxy.transform.position = wannaPlayerActor.transform.position;
			}
		}
	}
}
