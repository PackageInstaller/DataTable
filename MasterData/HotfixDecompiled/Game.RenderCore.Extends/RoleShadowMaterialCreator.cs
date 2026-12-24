[ExecuteAlways]
public class RoleShadowMaterialCreator : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9 = new <>c();

		public static Predicate<Renderer> <>9__8_0;

		internal bool <InitRenderers>b__8_0(Renderer s)
		{
			return ((UnityEngine.Object)(s)).name.EndsWith("_HDShadow");
		}
	}

	[Header("禁止修改")]
	[HideInInspector]
	public LayerMask LayerMask = (LayerMask)(256);

	public Shader shadowShader;

	private List<Renderer> renderers = new List<Renderer>();

	private Dictionary<Renderer, int> rendererMatCountDic = new Dictionary<Renderer, int>();

	private float timer;

	private void OnEnable()
	{
		int num = 3;
		while (true)
		{
			switch (num)
			{
			case 1:
				if (Application.platform != (RuntimePlatform)(11))
				{
					num = 9;
					break;
				}
				goto IL_003d;
			case 5:
				((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				return;
			case 7:
				shadowShader = Shader.Find((string)("Hidden/Athena/2.0/MA/Pbr/MA_CartoonPbrShadow"));
				goto IL_00ef;
			case 6:
				if (Application.platform == (RuntimePlatform)2)
				{
					num = 8;
					break;
				}
				goto IL_00ef;
			case 4:
				if ((UnityEngine.Object)(shadowShader) == (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				goto IL_011c;
			case 9:
				if (Application.platform != (RuntimePlatform)8)
				{
					num = 6;
					break;
				}
				goto IL_003d;
			case 8:
				shadowShader = Shader.Find((string)("Athena/2.0/MA/Pbr/MA_CartoonPbrShadow"));
				goto IL_00ef;
			default:
				num = ((((UnityEngine.Component)(this)).GetComponentsInParent<RoleShadowMaterialCreator>().Length > ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 4);
				break;
			case 2:
				if ((UnityEngine.Object)(shadowShader) == (UnityEngine.Object)(null))
				{
					num = 0;
					break;
				}
				goto IL_011c;
			case 0:
				UnityEngine.Debug.LogError(("缺少阴影Shader"));
				return;
			case 10:
				{
					((RoleShadowMaterialCreator)(this)).InitRenderers();
					((RoleShadowMaterialCreator)(this)).InitMaterial();
					return;
				}
				IL_003d:
				num = 7;
				break;
				IL_00ef:
				num = 2;
				break;
				IL_011c:
				num = 10;
				break;
			}
		}
	}

	private void OnValidate()
	{
	}

	private void LateUpdate()
	{
				goto __obf_state_34_default;
		__obf_state_34_2:
			timer = ExprUtility.Add((timer), (Time.deltaTime));
			if (timer > -1530698754)
			{
				goto __obf_state_34_1;
			}
			return;
		__obf_state_34_default:
			if (!(UnityEngine.Object)(shadowShader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_34_2;
			}
			return;
		__obf_state_34_1:
			timer = 1913848805;
			((RoleShadowMaterialCreator)(this)).UpdateRenderers();
			return;


	}

	private void InitRenderers()
	{
		int num = 3;
		Renderer renderer = default;
		int num2 = default;
		Renderer[] array = default;
		List<Renderer> list = default;
		Predicate<Renderer> match = default;
		while (true)
		{
			List<Renderer> list2;
			Predicate<Renderer> predicate;
			switch (num)
			{
			case 1:
				renderers.Add(renderer);
				goto IL_00ac;
			case 7:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00b7;
			case 6:
				renderer = array[num2];
				if ((UnityEngine.Object)(renderer))
				{
					num = 2;
					break;
				}
				goto IL_00ac;
			default:
				renderers.Clear();
				array = ((UnityEngine.Component)(this)).GetComponentsInChildren<Renderer>();
				num2 = 0;
				goto IL_00b7;
			case 5:
				num = ((num2 >= array.Length) ? 0 : 6);
				break;
			case 2:
				if ((((1) << (((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).layer & (31))) & (int)(LayerMask)) != 0)
				{
					num = 1;
					break;
				}
				goto IL_00ac;
			case 4:
				list2 = list;
				predicate = (<>c.<>9__8_0 = (Renderer s) => ((UnityEngine.Object)(s)).name.EndsWith("_HDShadow"));
				goto IL_0161;
			case 0:
				list2 = renderers;
				predicate = <>c.<>9__8_0;
				if (predicate == null)
				{
					match = predicate;
					list = list2;
					num = 4;
					break;
				}
				goto IL_0161;
			case 8:
				{
					list.RemoveAll(match);
					return;
				}
				IL_00ac:
				num = 7;
				break;
				IL_0161:
				match = predicate;
				list = list2;
				num = 8;
				break;
				IL_00b7:
				num = 5;
				break;
			}
		}
	}

	private void InitMaterial()
	{
		switch (0)
		{
		default:
		{
			rendererMatCountDic.Clear();
			List<Renderer>.Enumerator enumerator = renderers.GetEnumerator();
			try
			{
				int value = default;
				Renderer current = default;
				while (true)
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
						{
							bool flag;
							(flag, value) = ((RoleShadowMaterialCreator)(this)).CreateRendererShadowMaterial((Renderer)(current));
							if (flag)
							{
								num = 0;
								continue;
							}
							break;
						}
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current))
							{
								num = 1;
								continue;
							}
							break;
						case 2:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 3;
							continue;
						case 0:
							rendererMatCountDic.Add(current, value);
							break;
						}
						break;
					}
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

	private void UpdateRenderers()
	{
		switch (0)
		{
		default:
		{
			Dictionary<Renderer, int>.Enumerator enumerator = rendererMatCountDic.GetEnumerator();
			try
			{
				List<Material> list = default;
				KeyValuePair<Renderer, int> current = default;
				int value = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							list = ((IEnumerable<Material>)(((Renderer)(current.Key)).materials)).ToList();
							goto IL_0123;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 5;
								continue;
							}
							return;
						case 3:
							rendererMatCountDic[current.Key] = value;
							break;
						case 6:
							if (list.Count != current.Value)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
						{
							bool flag;
							(flag, value) = ((RoleShadowMaterialCreator)(this)).CreateRendererShadowMaterial((Renderer)(current.Key));
							if (flag)
							{
								num = 3;
								continue;
							}
							break;
						}
						case 4:
							list = null;
							num = ((!Application.isPlaying) ? 7 : 1);
							continue;
						case 7:
							list = ((IEnumerable<Material>)(((Renderer)(current.Key)).sharedMaterials)).ToList();
							goto IL_0123;
						default:
							{
								current = enumerator.Current;
								if ((UnityEngine.Object)(current.Key))
								{
									num = 4;
									continue;
								}
								break;
							}
							IL_0123:
							num = 6;
							continue;
						}
						break;
					}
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

	private (bool, int) CreateRendererShadowMaterial(Renderer renderer)
	{
		int num = 2;
		Material material = default;
		List<Material> list = default;
		int num2 = default;
		Renderer renderer2 = default;
		Transform transform = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				if (!((UnityEngine.Object)(((Material)(material)).shader)).name.EndsWith("MA_CartoonPbrShadow"))
				{
					num = 16;
					break;
				}
				goto IL_02a2;
			case 8:
				material = list[list.Count - (1)];
				if ((UnityEngine.Object)(material))
				{
					num = 10;
					break;
				}
				goto IL_02a2;
			case 6:
				num = ((num2 >= list.Count) ? 4 : 1);
				break;
			case 14:
				list = ((IEnumerable<Material>)(((Renderer)(renderer)).materials)).ToList();
				goto IL_0272;
			case 16:
				if (list.Count != (1))
				{
					num = 20;
					break;
				}
				goto IL_017b;
			case 20:
				if (!((UnityEngine.Object)(((Material)(material)).shader)).name.ToLower().Contains("fur"))
				{
					num = 13;
					break;
				}
				goto IL_017b;
			case 17:
				if (list.Count > 0)
				{
					num = 8;
					break;
				}
				goto IL_02a2;
			case 22:
				renderer2 = ((UnityEngine.Component)(transform)).GetComponent<Renderer>();
				num2 = 0;
				goto IL_0342;
			case 10:
				if (((UnityEngine.Object)(((Material)(material)).shader)).name.ToLower().Contains("pbr"))
				{
					num = 0;
					break;
				}
				goto IL_02a2;
			case 9:
				((Renderer)(renderer2)).sharedMaterials = (list.ToArray());
				goto IL_0187;
			case 12:
				((Renderer)(renderer)).materials = (list.ToArray());
				goto IL_0313;
			case 3:
				return ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, list.Count);
			case 19:
				list = ((IEnumerable<Material>)(((Renderer)(renderer)).sharedMaterials)).ToList();
				goto IL_0272;
			default:
				list = null;
				num = (Application.isPlaying ? 14 : 19);
				break;
			case 18:
				transform = ((UnityEngine.Component)(UnityEngine.Object.Instantiate((Renderer)(renderer), (Transform)(((Transform)(((UnityEngine.Component)(renderer)).transform)).parent)))).transform;
				((UnityEngine.Object)(transform)).name = (string)(((UnityEngine.Object)(renderer)).name + "_HDShadow");
				goto IL_034e;
			case 15:
				return ((byte)(1) != 0, list.Count);
			case 5:
				((Renderer)(renderer2)).materials = (list.ToArray());
				goto IL_0187;
			case 1:
				list[num2] = ((RoleShadowMaterialCreator)(this)).GetCopyMaterial((Material)(list[num2]));
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0342;
			case 21:
				((Renderer)(renderer)).sharedMaterials = (list.ToArray());
				goto IL_0313;
			case 4:
				num = ((!Application.isPlaying) ? 9 : 5);
				break;
			case 13:
				transform = ((Transform)(((Transform)(((UnityEngine.Component)(renderer)).transform)).parent)).Find((string)(((UnityEngine.Object)(renderer)).name + "_HDShadow"));
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					num = 18;
					break;
				}
				goto IL_034e;
			case 7:
			{
				Material item = ((RoleShadowMaterialCreator)(this)).GetCopyMaterial((Material)(material));
				list.Add(item);
				num = ((!Application.isPlaying) ? 21 : 12);
				break;
			}
			case 11:
				{
					return ((byte)(0) != 0, 0);
				}
				IL_02a2:
				num = 11;
				break;
				IL_017b:
				num = 7;
				break;
				IL_034e:
				num = 22;
				break;
				IL_0272:
				if (list != null)
				{
					num = 17;
					break;
				}
				goto IL_02a2;
				IL_0313:
				num = 3;
				break;
				IL_0187:
				num = 15;
				break;
				IL_0342:
				num = 6;
				break;
			}
		}
	}

	private Material GetCopyMaterial(Material material)
	{
		Material material2 = UnityEngine.Object.Instantiate((Material)(new Material(shadowShader)));
		((UnityEngine.Object)(material2)).name = (string)(((UnityEngine.Object)(material)).name + "_HDShadow");
		((Material)(material2)).CopyPropertiesFromMaterial((Material)(material));
		((RoleShadowMaterialCreator)(this)).SetShadowMatProperties((Material)(material2));
		return material2;
	}

	private void SetShadowMatProperties(Material shadowMat)
	{
		int num = 2;
		string[] array = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 0:
			{
				string text = array[num2];
				((Material)(shadowMat)).DisableKeyword((string)(text));
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0081;
			}
			default:
				array = ((Material)(shadowMat)).shaderKeywords;
				num2 = 0;
				goto IL_0081;
			case 1:
				num = ((num2 >= array.Length) ? 3 : 0);
				break;
			case 3:
				{
					((Material)(shadowMat)).SetFloat((string)("_Cull"), (1913848805));
					((Material)(shadowMat)).EnableKeyword((string)("_PEROBJECT_SHADOW_CASTER"));
					((Material)(shadowMat)).renderQueue = (2005);
					return;
				}
				IL_0081:
				num = 1;
				break;
			}
		}
	}
}
