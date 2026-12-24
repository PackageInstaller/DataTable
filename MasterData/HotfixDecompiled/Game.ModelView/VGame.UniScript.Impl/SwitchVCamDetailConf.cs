namespace VGame.UniScript.Impl
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public struct SwitchVCamDetailConf : IMemoryPackable<SwitchVCamDetailConf>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SwitchVCamDetailConfFormatter : MemoryPackFormatter<SwitchVCamDetailConf>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchVCamDetailConf value)
			{
				SwitchVCamDetailConf.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchVCamDetailConf value)
			{
				SwitchVCamDetailConf.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Type")]
		[MemoryPackOrder(0)]
		public ECameraTemplateType Type;

		[fsSerializeAs("CameraPosType")]
		[MemoryPackOrder(1)]
		public ECameraTargetType CameraPosType;

		[fsSerializeAs("bLockPriority")]
		[MemoryPackOrder(2)]
		public bool bLockPriority;

		[fsSerializeAs("priority")]
		[MemoryPackOrder(3)]
		public int priority;

		[fsSerializeAs("bChangeMinLen")]
		[MemoryPackOrder(4)]
		public bool bChangeMinLen;

		[fsSerializeAs("minLen")]
		[MemoryPackOrder(5)]
		public float minLen;

		[fsSerializeAs("bChangeMinAngle")]
		[MemoryPackOrder(6)]
		public bool bChangeMinAngle;

		[fsSerializeAs("minAngle")]
		[MemoryPackOrder(7)]
		public float minAngle;

		[fsSerializeAs("bChangeFollowOffset")]
		[MemoryPackOrder(8)]
		public bool bChangeFollowOffset;

		[fsSerializeAs("followOffset")]
		[MemoryPackOrder(9)]
		public Vector3 followOffset;

		[fsSerializeAs("bChangeDamping")]
		[MemoryPackOrder(10)]
		public bool bChangeDamping;

		[fsSerializeAs("damping")]
		[MemoryPackOrder(11)]
		public Vector3 damping;

		[fsSerializeAs("bChangeDutch")]
		[MemoryPackOrder(12)]
		public bool bChangeDutch;

		[fsSerializeAs("dutch")]
		[MemoryPackOrder(13)]
		public float dutch;

		[fsSerializeAs("bChangeTrackObjOffset")]
		[MemoryPackOrder(14)]
		public bool bChangeTrackObjOffset;

		[fsSerializeAs("trackObjOffset")]
		[MemoryPackOrder(15)]
		public Vector3 trackObjOffset;

		[fsSerializeAs("bChangeScreenX")]
		[MemoryPackOrder(16)]
		public bool bChangeScreenX;

		[fsSerializeAs("screenX")]
		[MemoryPackOrder(17)]
		public float screenX;

		[fsSerializeAs("bChangeSoftZoneWidth")]
		[MemoryPackOrder(18)]
		public bool bChangeSoftZoneWidth;

		[fsSerializeAs("SoftZoneWidth")]
		[MemoryPackOrder(19)]
		public float SoftZoneWidth;

		[fsSerializeAs("bChangeFOV")]
		[MemoryPackOrder(20)]
		public bool bChangeFOV;

		[fsSerializeAs("fovMin")]
		[MemoryPackOrder(21)]
		public float fovMin;

		[fsSerializeAs("fovMax")]
		[MemoryPackOrder(22)]
		public float fovMax;

		[fsSerializeAs("bChangeBlend")]
		[MemoryPackOrder(23)]
		public bool bChangeBlend;

		[fsSerializeAs("blendStyle")]
		[MemoryPackOrder(24)]
		public CinemachineBlendDefinition.Style blendStyle;

		[fsSerializeAs("blendTime")]
		[MemoryPackOrder(25)]
		public float blendTime;

		[fsSerializeAs("bfeac")]
		[MemoryPackOrder(27)]
		public bool bForceExitAnimCam;

		public void SetData(ECameraTemplateType _cameraPos, ECameraTargetType _posType, bool _bLockPriority, int _priority, CameraArgvChangeConf changeConf)
		{
			Type = _cameraPos;
			CameraPosType = _posType;
			bLockPriority = _bLockPriority;
			priority = _priority;
			bChangeMinLen = changeConf.bChangeMinLen;
			minLen = changeConf.minLen;
			bChangeMinAngle = changeConf.bChangeMinAngle;
			minAngle = changeConf.minAngle;
			bChangeFollowOffset = changeConf.bChangeFollowOffset;
			followOffset = changeConf.followOffset;
			bChangeDamping = changeConf.bChangeDamping;
			damping = changeConf.damping;
			bChangeDutch = changeConf.bChangeDutch;
			dutch = changeConf.dutch;
			bChangeTrackObjOffset = changeConf.bChangeTrackObjOffset;
			trackObjOffset = changeConf.trackObjOffset;
			bChangeScreenX = changeConf.bChangeScreenX;
			screenX = changeConf.screenX;
			bChangeSoftZoneWidth = changeConf.bChangeSoftZoneWidth;
			SoftZoneWidth = changeConf.SoftZoneWidth;
			bChangeFOV = changeConf.bChangeFOV;
			fovMin = changeConf.fovMin;
			fovMax = changeConf.fovMax;
			bChangeBlend = changeConf.bChangeBlend;
			blendStyle = changeConf.blendStyle;
			blendTime = changeConf.blendTime;
		}

		static SwitchVCamDetailConf()
		{
			SwitchVCamDetailConf.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_770_default;
			__obf_state_770_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchVCamDetailConf>())
				{
					goto __obf_state_770_7;
				}
				goto IL_0068;
			__obf_state_770_5:
				if (!MemoryPackFormatterProvider.IsRegistered<ECameraTargetType>())
				{
					goto __obf_state_770_9;
				}
				goto IL_0036;
			__obf_state_770_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECameraTemplateType>)(new UnmanagedFormatter<ECameraTemplateType>()));
				goto IL_003e;
			__obf_state_770_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CinemachineBlendDefinition.Style>)(new UnmanagedFormatter<CinemachineBlendDefinition.Style>()));
				return;
			__obf_state_770_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ECameraTemplateType>())
				{
					goto __obf_state_770_3;
				}
				goto IL_003e;
			__obf_state_770_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchVCamDetailConf>)(new SwitchVCamDetailConfFormatter()));
				goto IL_0068;
			__obf_state_770_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECameraTargetType>)(new UnmanagedFormatter<ECameraTargetType>()));
				goto IL_0036;
			__obf_state_770_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchVCamDetailConf[]>)(new ArrayFormatter<SwitchVCamDetailConf>()));
				goto IL_0095;
			__obf_state_770_1:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchVCamDetailConf[]>())
				{
					goto __obf_state_770_0;
				}
				goto IL_0095;
			__obf_state_770_8:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CinemachineBlendDefinition.Style>())
					{
						goto __obf_state_770_2;
					}
					return;
				}
			IL_0068:
				goto __obf_state_770_1;
			IL_0036:
				goto __obf_state_770_8;
			IL_0095:
				goto __obf_state_770_4;
			IL_003e:
				goto __obf_state_770_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchVCamDetailConf value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchVCamDetailConf value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out value);
		}
	}
}
