using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(MarkerTrack))]
[CustomStyle("SignalEmitter")]
[HideInMenu]
public class CreateLightTask : AsynTask
{
	public bool IsCameraParent = true;

	public Vector3 Euler;

	public Color Color = Color.white;

	public LightType LightType = LightType.Directional;

	public LayerMask LayerMask;

	[CompilerGenerated]
	private bool HFIAGJDPCIJ__BackingField;

	public override bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return HFIAGJDPCIJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HFIAGJDPCIJ__BackingField = value;
		}
	}

	public override void LKAJBCHBCKB()
	{
	}

	public override void GHMPEKMPECH(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
	}

	public override void KODCLKONLGO(Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
	}

	public override void MIOJLKOMEMC(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP)
	{
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		Light light = new GameObject("Light_Cutscene").AddComponent<Light>();
		if (IsCameraParent)
		{
			ICinemachineCamera cinemachineCamera = Singleton<HAMNFKMOPPG>.Instance.CAHFFNMEBAL;
			light.transform.SetParent(cinemachineCamera.VirtualCameraGameObject.transform);
		}
		light.transform.rotation = Quaternion.Euler(Euler);
		light.color = Color;
		light.type = LightType;
		light.cullingMask = LayerMask.value;
		IsCompleted = true;
	}
}
