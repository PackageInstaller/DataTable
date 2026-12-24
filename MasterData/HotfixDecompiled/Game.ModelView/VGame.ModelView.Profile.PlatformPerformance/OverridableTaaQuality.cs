namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct OverridableTaaQuality(TaaQualityLevel defaultValue)
	{
		public TaaQualityLevel value = defaultValue;

		public bool overridePC = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public TaaQualityLevel valuePC = defaultValue;

		public bool overrideAndroid = (byte)(0) != 0;

		public TaaQualityLevel valueAndroid = defaultValue;

		public bool overrideIOS = (byte)(0) != 0;

		public TaaQualityLevel valueIOS = defaultValue;

		public unsafe TaaQualityLevel Resolve()
		{
			return ((OverridableTaaQuality*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Resolve((PlatformKind)((int)PlatformKindUtil.Current));
		}

		public TaaQualityLevel Resolve(PlatformKind platform)
		{
			int num = platform switch
			{
				PlatformKind.Android => 5, 
				PlatformKind.PC => 4, 
				PlatformKind.iOS => 1, 
				_ => 2, 
			};
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!overrideAndroid) ? 9 : 8);
					break;
				case 0:
					return valueIOS;
				case 8:
					return valueAndroid;
				default:
					num = (overridePC ? 6 : 3);
					break;
				case 6:
					return valuePC;
				case 1:
					num = (overrideIOS ? 0 : 7);
					break;
				case 9:
					return value;
				case 7:
					return value;
				case 3:
					return value;
				case 2:
					return value;
				}
			}
		}

		public unsafe static implicit operator TaaQualityLevel(OverridableTaaQuality o)
		{
			return ((OverridableTaaQuality*)((nint)(&o)))->Resolve();
		}
	}
}
