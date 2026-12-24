namespace VGame.Mono.Graphics
{
	public static class MatIDDefine
	{
		public static int ONEELEMENT_MAXCOUNT = 5;

		public static string SHADER_MATID_PARAMS_CHARACTER = "_MatID_Params";

		public const int OUTLINE_COLOR_ELEMENT_INDEX = 12;

		public static MatIDParams InitMatIDParams()
		{
			MatIDParams matIDParams = new MatIDParams();
			MatIDParamsElement[] array = new MatIDParamsElement[13];
			array[0] = new MatIDParamsElement(ExprUtility.Multiply((-1691519837), (0)), (UniformParamsType)(1), "_ModelSize", (byte)(0) != 0);
			array[1] = new MatIDParamsElement(1, (UniformParamsType)(0), "_ShadowColor", (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			array[2] = new MatIDParamsElement(2, (UniformParamsType)(0), "_ShallowColor", (byte)(0) != 0);
			array[3] = new MatIDParamsElement(3, (UniformParamsType)(0), "_SpecularColor", (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
			array[4] = new MatIDParamsElement(4, (UniformParamsType)(0), "_RimGlowLightColor", (byte)(1) != 0);
			array[5] = new MatIDParamsElement(5, (UniformParamsType)(0), "_EmissionColor", (byte)(1) != 0);
			array[6] = new MatIDParamsElement(6, (UniformParamsType)(1), "_ToonSpecular", (byte)(0) != 0);
			array[7] = new MatIDParamsElement(7, (UniformParamsType)(1), "_HighlightShape", (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			array[8] = new MatIDParamsElement(8, (UniformParamsType)ExprUtility.Xor((-2097817526), (-2097817525)), "_ShapeSoftness", (byte)(0) != 0);
			array[9] = new MatIDParamsElement(9, (UniformParamsType)(0), "_PostSssTint", (byte)(0) != 0);
			array[10] = new MatIDParamsElement(10, (UniformParamsType)(1), "_SpecularRange", (byte)(0) != 0);
			array[11] = new MatIDParamsElement(11, (UniformParamsType)(0), "_UISunColor", (byte)(1) != 0);
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = new MatIDParamsElement(12, (UniformParamsType)(0), "_OutlineColor", (byte)(0) != 0);
			matIDParams.elements = array;
			return matIDParams;
		}

		public static void SetGlobalColor(string propertyName, Color color)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, CharMatIDParamsMono>.Enumerator enumerator = SingletonMono<MatIDParamsMonoManager>.Instance.monoDict.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						((CharMatIDParamsMono)(enumerator.Current.Value)).SetColor((string)(propertyName), (color));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static void SetGlobalFloat(string propertyName, float value)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, CharMatIDParamsMono>.Enumerator enumerator = SingletonMono<MatIDParamsMonoManager>.Instance.monoDict.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((CharMatIDParamsMono)(enumerator.Current.Value)).SetFloat((string)(propertyName), (value));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static void SetColor(CharMatIDParamsMono mono, string propertyName, Color color)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(mono) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((CharMatIDParamsMono)(mono)).SetColor((string)(propertyName), (color));
					return;
				}
				num = 1;
			}
		}

		public static void SetFloat(CharMatIDParamsMono mono, string propertyName, float value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(mono) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((CharMatIDParamsMono)(mono)).SetFloat((string)(propertyName), (value));
					return;
				}
				num = 1;
			}
		}
	}
}
