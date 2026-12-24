namespace VGame.Mono.VFX
{
	[DisallowMultipleComponent]
	public sealed class EffectCharCounter : MonoBehaviour
	{
		[SerializeField]
		private Renderer[] targetRenderers;

		[SerializeField]
		private int sortingLayerID;

		[SerializeField]
		private int orderInLayer;

		private static int activeCount;

		public static bool HasAny => activeCount > ExprUtility.Multiply((-1691519837), (0));

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetActiveCount()
		{
			activeCount = 0;
		}

		private void OnEnable()
		{
			activeCount += 1;
		}

		private void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					activeCount -= 1;
					return;
				}
				if (activeCount > 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal void ApplySorting()
		{
			int num = 0;
			Renderer renderer = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Renderer)(renderer)).sortingLayerID = (sortingLayerID);
					((Renderer)(renderer)).sortingOrder = (orderInLayer);
					goto IL_002e;
				default:
					if (targetRenderers == null)
					{
						return;
					}
					num = 5;
					continue;
				case 2:
					renderer = targetRenderers[num2];
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 3:
					if (num2 < targetRenderers.Length)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 5:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						break;
					}
					IL_002e:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public void SetSortingLayerAndApply(int layerId)
		{
			sortingLayerID = layerId;
			((EffectCharCounter)(this)).ApplySorting();
		}

		public void SetOrderInLayerAndApply(int order)
		{
			orderInLayer = order;
			((EffectCharCounter)(this)).ApplySorting();
		}
	}
}
