namespace UnityEngine.Rendering.Universal
{
	internal class XRPassUniversal : XRPass
	{
		internal bool isLateLatchEnabled { get; set; }

		internal bool canMarkLateLatch { get; set; }

		internal bool hasMarkedLateLatch { get; set; }

		public static XRPass Create(XRPassCreateInfo createInfo)
		{
			if (WrappersManagerImpl.IsPatched(2882))
			{
				return WrappersManagerImpl.GetPatch(2882).__Gen_Wrap_913(createInfo);
			}
			XRPassUniversal xRPassUniversal = GenericPool<XRPassUniversal>.Get();
			xRPassUniversal.InitBase(createInfo);
			xRPassUniversal.isLateLatchEnabled = false;
			xRPassUniversal.canMarkLateLatch = false;
			xRPassUniversal.hasMarkedLateLatch = false;
			return xRPassUniversal;
		}

		public override void Release()
		{
			if (WrappersManagerImpl.IsPatched(2886))
			{
				WrappersManagerImpl.GetPatch(2886).__Gen_Wrap_1(this);
			}
			else
			{
				GenericPool<XRPassUniversal>.Release(this);
			}
		}

		public void <>iFixBaseProxy_Release()
		{
			base.Release();
		}
	}
}
