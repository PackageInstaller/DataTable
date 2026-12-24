namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct OverridableFloat(float defaultValue)
	{
		public float value = defaultValue;

		public bool overridePC = (byte)(0) != 0;

		public float valuePC = defaultValue;

		public bool overrideAndroid = (byte)(0) != 0;

		public float valueAndroid = defaultValue;

		public bool overrideIOS = (byte)(0) != 0;

		public float valueIOS = defaultValue;

		public unsafe float Resolve()
		{
			return ((OverridableFloat*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Resolve((PlatformKind)((int)PlatformKindUtil.Current));
		}

		public float Resolve(PlatformKind platform)
		{
			int num = platform switch
			{
				PlatformKind.PC => 2, 
				PlatformKind.iOS => 1, 
				PlatformKind.Android => 9, 
				_ => 0, 
			};
			while (true)
			{
				switch (num)
				{
				case 7:
					return valueIOS;
				case 3:
					return valueAndroid;
				default:
					num = (overridePC ? 5 : 6);
					break;
				case 6:
					return value;
				case 8:
					return value;
				case 4:
					return value;
				case 5:
					return valuePC;
				case 9:
					num = (overrideAndroid ? 3 : 8);
					break;
				case 1:
					num = ((!overrideIOS) ? 4 : 7);
					break;
				case 0:
					return value;
				}
			}
		}

		public unsafe static implicit operator float(OverridableFloat o)
		{
			return ((OverridableFloat*)((nint)(&o)))->Resolve();
		}
	}
}
