using System.Runtime.CompilerServices;
using Cinemachine;
using UnityEngine;

public class BarrackMixingCamera : CinemachineVirtualCameraBase
{
	[CompilerGenerated]
	private Transform CPLAIFCMEEH__BackingField;

	private CameraState AMDENPJBNDF;

	[CompilerGenerated]
	private Transform DFNGNDNFDNP__BackingField;

	public override Transform BIJDNGKHKAP
	{
		[CompilerGenerated]
		get
		{
			return CPLAIFCMEEH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CPLAIFCMEEH__BackingField = value;
		}
	}

	public override CameraState BFNMHCFDELN => AMDENPJBNDF;

	public override Transform FPEKHBFGMLL
	{
		[CompilerGenerated]
		get
		{
			return DFNGNDNFDNP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DFNGNDNFDNP__BackingField = value;
		}
	}

	public override void InternalUpdateCameraState(Vector3 GKFOIKHKMIC, float PHLIBECGKMO)
	{
	}

	public void LBIMFMMJGML(CameraState CGHBKGNLIPJ, CameraState BDKHACCHJIF, float HKBKMKOIBMD)
	{
		AMDENPJBNDF = CameraState.Lerp(CGHBKGNLIPJ, BDKHACCHJIF, HKBKMKOIBMD);
	}
}
