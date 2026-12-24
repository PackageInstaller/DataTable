namespace VGame.RenderCore
{
	public static class SoftwareOcclusionStatisticsOverlay
	{
		private const string OverlayObjectName = "Software Occlusion Statistics Overlay";

		private static GameObject s_overlayObject;

		private static SoftwareOcclusionStatisticsOverlayBehaviour s_overlayBehaviour;

		public static bool Visible
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Behaviour)(s_overlayBehaviour)).isActiveAndEnabled;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((!(UnityEngine.Object)(s_overlayBehaviour) != (UnityEngine.Object)(null)) ? 0 : 2);
				}
			}
		}

		public static void Show()
		{
			SoftwareOcclusionStatisticsOverlay.EnsureBehaviour();
			((GameObject)(s_overlayObject)).SetActive((((byte)(1))) != 0);
			((SoftwareOcclusionStatisticsOverlayBehaviour)(s_overlayBehaviour)).Show();
		}

		public static void Hide()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(s_overlayObject) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(s_overlayObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public static void Toggle()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					SoftwareOcclusionStatisticsOverlay.Hide();
					return;
				default:
					num = ((!SoftwareOcclusionStatisticsOverlay.Visible) ? 0 : 1);
					break;
				case 0:
					SoftwareOcclusionStatisticsOverlay.Show();
					return;
				}
			}
		}

		internal static void NotifyDestroyed(SoftwareOcclusionStatisticsOverlayBehaviour behaviour)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(s_overlayBehaviour) != (UnityEngine.Object)(behaviour))
					{
						return;
					}
					break;
				case 0:
					s_overlayBehaviour = null;
					s_overlayObject = null;
					return;
				}
				num = 0;
			}
		}

		private static void EnsureBehaviour()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(s_overlayBehaviour) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					GameObject gameObject = new GameObject("Software Occlusion Statistics Overlay");
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(61);
					s_overlayObject = gameObject;
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(s_overlayObject));
					s_overlayBehaviour = ((GameObject)(s_overlayObject)).AddComponent<SoftwareOcclusionStatisticsOverlayBehaviour>();
					return;
				}
				}
				num = 1;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			if (s_overlayObject != null)
			{
				UnityEngine.Object.Destroy(s_overlayObject);
			}
			s_overlayObject = null;
			s_overlayBehaviour = null;
		}
	}
}
