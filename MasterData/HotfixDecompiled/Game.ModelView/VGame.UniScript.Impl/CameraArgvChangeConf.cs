namespace VGame.UniScript.Impl
{
	public struct CameraArgvChangeConf
	{
		public bool bChangeMinLen;

		public float minLen;

		public bool bChangeMinAngle;

		public float minAngle;

		public bool bChangeFollowOffset;

		public Vector3 followOffset;

		public bool bChangeDamping;

		public Vector3 damping;

		public bool bChangeDutch;

		public float dutch;

		public bool bChangeTrackObjOffset;

		public Vector3 trackObjOffset;

		public bool bChangeScreenX;

		public float screenX;

		public bool bChangeSoftZoneWidth;

		public float SoftZoneWidth;

		public bool bChangeFOV;

		public float fovMin;

		public float fovMax;

		public bool bChangeBlend;

		public CinemachineBlendDefinition.Style blendStyle;

		public float blendTime;

		public bool bForceExitAnimCam;

		public CameraArgvChangeConf(AT_DelaySwitchCameraTemplate task)
		{
			bChangeMinLen = task.bChangeMinLen;
			minLen = task.minLen;
			bChangeMinAngle = task.bChangeMinAngle;
			minAngle = task.minAngle;
			bChangeFollowOffset = task.bChangeFollowOffset;
			followOffset = task.followOffset;
			bChangeDamping = task.bChangeDamping;
			damping = task.damping;
			bChangeDutch = task.bChangeDutch;
			dutch = task.dutch;
			bChangeTrackObjOffset = task.bChangeTrackObjOffset;
			trackObjOffset = task.trackObjOffset;
			bChangeScreenX = task.bChangeScreenX;
			screenX = task.screenX;
			bChangeSoftZoneWidth = task.bChangeSoftZoneWidth;
			SoftZoneWidth = task.SoftZoneWidth;
			bChangeFOV = task.bChangeFOV;
			fovMin = task.fovMin;
			fovMax = task.fovMax;
			bChangeBlend = task.bChangeBlend;
			blendStyle = task.blendStyle;
			blendTime = task.blendTime;
			bForceExitAnimCam = task.bForceExitAnimCam;
		}

		public CameraArgvChangeConf(AT_SwitchCameraTemplate task)
		{
			bChangeMinLen = task.bChangeMinLen;
			minLen = task.minLen;
			bChangeMinAngle = task.bChangeMinAngle;
			minAngle = task.minAngle;
			bChangeFollowOffset = task.bChangeFollowOffset;
			followOffset = task.followOffset;
			bChangeDamping = task.bChangeDamping;
			damping = task.damping;
			bChangeDutch = task.bChangeDutch;
			dutch = task.dutch;
			bChangeTrackObjOffset = task.bChangeTrackObjOffset;
			trackObjOffset = task.trackObjOffset;
			bChangeScreenX = task.bChangeScreenX;
			screenX = task.screenX;
			bChangeSoftZoneWidth = task.bChangeSoftZoneWidth;
			SoftZoneWidth = task.SoftZoneWidth;
			bChangeFOV = task.bChangeFOV;
			fovMin = task.fovMin;
			fovMax = task.fovMax;
			bChangeBlend = task.bChangeBlend;
			blendStyle = task.blendStyle;
			blendTime = task.blendTime;
			bForceExitAnimCam = task.bForceExitAnimCam;
		}

		public CameraArgvChangeConf(SwitchVCamDetailConf task)
		{
			int num = 1;
			ref CameraArgvChangeConf reference6 = default;
			int num5 = default;
			ref CameraArgvChangeConf reference5 = default;
			ref CameraArgvChangeConf reference3 = default;
			ref CameraArgvChangeConf reference = default;
			int num2 = default;
			while (true)
			{
				ref CameraArgvChangeConf reference4;
				int num4;
				ref CameraArgvChangeConf reference2;
				int num3;
				switch (num)
				{
				case 6:
					reference6.bChangeMinLen = (byte)num5 != 0;
					minLen = task.minLen;
					if (task.bChangeMinAngle)
					{
						reference5 = ref this;
						num = 2;
					}
					else
					{
						reference5 = ref this;
						num = 3;
					}
					break;
				default:
					if (task.bChangeMinLen)
					{
						reference3 = ref this;
						num = 4;
					}
					else
					{
						reference3 = ref this;
						num = 0;
					}
					break;
				case 2:
					reference4 = ref reference5;
					num4 = (((uint)task.CameraPosType > (uint)(0)) ? 1 : 0);
					goto IL_00ff;
				case 0:
					reference2 = ref reference3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d8;
				case 3:
					reference4 = ref reference5;
					num4 = 0;
					goto IL_00ff;
				case 4:
					reference2 = ref reference3;
					num3 = (((uint)task.CameraPosType > (uint)ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00d8;
				case 5:
					{
						reference.bChangeMinAngle = (byte)num2 != 0;
						minAngle = task.minAngle;
						bChangeFollowOffset = task.bChangeFollowOffset;
						followOffset = task.followOffset;
						bChangeDamping = task.bChangeDamping;
						damping = task.damping;
						bChangeDutch = task.bChangeDutch;
						dutch = task.dutch;
						bChangeTrackObjOffset = task.bChangeTrackObjOffset;
						trackObjOffset = task.trackObjOffset;
						bChangeScreenX = task.bChangeScreenX;
						screenX = task.screenX;
						bChangeSoftZoneWidth = task.bChangeSoftZoneWidth;
						SoftZoneWidth = task.SoftZoneWidth;
						bChangeFOV = task.bChangeFOV;
						fovMin = task.fovMin;
						fovMax = task.fovMax;
						bChangeBlend = task.bChangeBlend;
						blendStyle = task.blendStyle;
						blendTime = task.blendTime;
						bForceExitAnimCam = task.bForceExitAnimCam;
						return;
					}
					IL_00d8:
					num5 = num3;
					reference6 = ref reference2;
					num = 6;
					break;
					IL_00ff:
					num2 = num4;
					reference = ref reference4;
					num = 5;
					break;
				}
			}
		}
	}
}
