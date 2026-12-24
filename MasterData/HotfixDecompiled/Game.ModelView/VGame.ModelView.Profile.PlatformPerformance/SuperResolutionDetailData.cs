namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct SuperResolutionDetailData
	{
		public SuperResolutionPCDetail pc;

		public SuperResolutionAndroidDetail android;

		public SuperResolutionIOSDetail ios;

		public static SuperResolutionDetailData Create()
		{
			return new SuperResolutionDetailData
			{
				pc = SuperResolutionPCDetail.Create(),
				android = SuperResolutionAndroidDetail.Create(),
				ios = SuperResolutionIOSDetail.Create()
			};
		}

		public unsafe static bool IsUninitialized(in SuperResolutionDetailData d)
		{
						goto __obf_state_1153_default;
			__obf_state_1153_2:
				if (SuperResolutionAndroidDetail.IsUninitialized(in *(SuperResolutionAndroidDetail*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref d.android))))
				{
					goto __obf_state_1153_0;
				}
				goto IL_004e;
			__obf_state_1153_default:
				if (SuperResolutionPCDetail.IsUninitialized(in *(SuperResolutionPCDetail*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref d.pc))))
				{
					goto __obf_state_1153_2;
				}
				goto IL_004e;
			__obf_state_1153_0:
				return SuperResolutionIOSDetail.IsUninitialized(in *(SuperResolutionIOSDetail*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref d.ios)));
			__obf_state_1153_3:
				{
					return (byte)(0) != 0;
				}
			IL_004e:
				goto __obf_state_1153_3;


		}
	}
}
