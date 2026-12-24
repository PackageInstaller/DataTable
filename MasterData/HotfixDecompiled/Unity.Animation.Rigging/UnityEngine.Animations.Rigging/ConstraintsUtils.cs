namespace UnityEngine.Animations.Rigging
{
	public static class ConstraintsUtils
	{
		public static Transform[] ExtractChain(Transform root, Transform tip)
		{
			if (!tip.IsChildOf(root))
			{
				return new Transform[0];
			}
			List<Transform> list = new List<Transform>();
			Transform transform = tip;
			while (transform != root)
			{
				list.Add(transform);
				transform = transform.parent;
			}
			list.Add(root);
			list.Reverse();
			return list.ToArray();
		}

		public static float[] ExtractLengths(Transform[] chain)
		{
			float[] array = new float[chain.Length];
			array[0] = 0f;
			for (int i = 1; i < chain.Length; i++)
			{
				array[i] = chain[i].localPosition.magnitude;
			}
			return array;
		}

		public static float[] ExtractSteps(Transform[] chain)
		{
			float[] array = ExtractLengths(chain);
			float totalLength = 0f;
			Array.ForEach(array, (float length) =>
			{
				totalLength += length;
			});
			float[] array2 = new float[array.Length];
			float num = 0f;
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				num += array[num2];
				float num3 = num / totalLength;
				array2[num2] = num3;
			}
			return array2;
		}

		public static string ConstructConstraintDataPropertyName(string property)
		{
			return "m_Data." + property;
		}

		public static string ConstructCustomPropertyName(Component component, string property)
		{
			return component.transform.GetInstanceID() + "/" + component.GetType()?.ToString() + "/" + property;
		}
	}
}
