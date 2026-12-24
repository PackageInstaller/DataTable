[ExecuteAlways]
public class CheapLight : MonoBehaviour
{
	[SerializeField]
	public ControlPoint controlPoint1;

	[SerializeField]
	public ControlPoint controlPoint2;

	[SerializeField]
	public ControlPoint controlPoint3;

	[SerializeField]
	public ControlPoint controlPoint4;

	public ControlPoint[] controlPoints = new ControlPoint[4];

	public int selectedLightIndex;

	[Header("Single Color Settings")]
	[SerializeField]
	[Range(0f, 1f)]
	public float useSingleColor;

	[SerializeField]
	public Color singleColor = Color.white;

	private static readonly int UseCheapLightID = Shader.PropertyToID((string)("_UseCheapLight"));

	private static readonly int CheapLightIndexID = Shader.PropertyToID((string)("_CheapLight_Index"));

	private static readonly int ControlPointPositionsID = Shader.PropertyToID((string)("_CheapLight_Positions"));

	private static readonly int ControlPointColorsID = Shader.PropertyToID((string)("_CheapLight_Colors"));

	private static readonly int UseSingleColorID = Shader.PropertyToID((string)("_UseSingleColor"));

	private static readonly int SingleColorID = Shader.PropertyToID((string)("_SingleColor"));

	private void Awake()
	{
		((CheapLight)(this)).UpdateShaderParameters();
	}

	private void Update()
	{
		((CheapLight)(this)).UpdateShaderParameters();
	}

	private void OnEnable()
	{
		Shader.EnableKeyword((string)("_USECHEAPLIGHT"));
	}

	private void OnDisable()
	{
		((CheapLight)(this)).ClearShaderParameters();
		Shader.DisableKeyword((string)("_USECHEAPLIGHT"));
	}

	private void OnDestroy()
	{
		((CheapLight)(this)).ClearShaderParameters();
		Shader.DisableKeyword((string)("_USECHEAPLIGHT"));
	}

	private unsafe void UpdateShaderParameters()
	{
		int num = 5;
		int num2 = default;
		int num3 = default;
		Vector4[] array = default;
		Vector4[] array2 = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				num = ((num2 < num3) ? 0 : 3);
				break;
			case 0:
			{
				array[num2] = new Vector4(((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num2])))->position.x, ((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num2])))->position.y, ((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num2])))->position.z, ((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num2])))->range);
				Color color = Color.Lerp((((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num2])))->color), (singleColor), (useSingleColor * ((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num2])))->weight));
				array2[num2] = new Vector4(color.r, color.g, color.b, ((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num2])))->intensity);
				goto IL_002f;
			}
			case 3:
				array[num2] = Vector4.zero;
				array2[num2] = Vector4.zero;
				goto IL_002f;
			default:
			{
				num3 = ((CheapLight)(this)).GetActiveControlPointCount();
				array = new Vector4[4];
				array2 = new Vector4[4];
				ControlPoint[] array3 = new ControlPoint[4];
				array3[0] = controlPoint1;
				array3[1] = controlPoint2;
				array3[2] = controlPoint3;
				array3[3] = controlPoint4;
				controlPoints = array3;
				num2 = 0;
				goto IL_0038;
			}
			case 6:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0038;
			case 2:
				num = ((num2 >= 4) ? 4 : 1);
				break;
			case 4:
				{
					Shader.SetGlobalVectorArray((ControlPointPositionsID), (array));
					Shader.SetGlobalVectorArray((ControlPointColorsID), (array2));
					return;
				}
				IL_002f:
				num = 6;
				break;
				IL_0038:
				num = 2;
				break;
			}
		}
	}

	private void ClearShaderParameters()
	{
		Vector4[] array = new Vector4[ExprUtility.Add((2018297415), (-2018297411))];
		array[ExprUtility.Multiply((-1691519837), (0))] = Vector4.zero;
		array[1] = Vector4.zero;
		array[2] = Vector4.zero;
		array[3] = Vector4.zero;
		Vector4[] array2 = array;
		_ = new float[ExprUtility.Add((2018297415), (-2018297411))];
		Shader.SetGlobalVectorArray((ControlPointPositionsID), (array2));
		Shader.SetGlobalVectorArray((ControlPointColorsID), (array2));
		Shader.SetGlobalInt((UseSingleColorID), (0));
		Shader.SetGlobalColor((SingleColorID), (Color.white));
	}

	private unsafe int GetActiveControlPointCount()
	{
		int num2 = default;
		int num3 = default;
				goto __obf_state_0_default;
		__obf_state_0_3:
			num2 += 1;
			goto IL_0035;
		__obf_state_0_0:
			if (num3 < ExprUtility.Add((2018297415), (-2018297411)))
			{
				goto __obf_state_0_2;
			}
			return num2;
		__obf_state_0_4:
			num3 += 1;
			goto IL_002d;
		__obf_state_0_2:
			if (((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num3])))->intensity > 1913848805)
			{
				goto __obf_state_0_3;
			}
			goto IL_0035;
		__obf_state_0_default:
			{
				num2 = 0;
				ControlPoint[] array = new ControlPoint[4];
				array[0] = controlPoint1;
				array[1] = controlPoint2;
				array[2] = controlPoint3;
				array[3] = controlPoint4;
				controlPoints = array;
				num3 = 0;
				goto IL_002d;
			}
		IL_0035:
			goto __obf_state_0_4;
		IL_002d:
			goto __obf_state_0_0;


	}

	public int GetControlPointCount()
	{
		return ExprUtility.Add((2018297415), (-2018297411));
	}

	public ControlPoint GetControlPoint(int index)
	{
		return (index switch
		{
			2 => 1, 
			1 => 0, 
			0 => 2, 
			3 => 3, 
			_ => 4, 
		}) switch
		{
			0 => controlPoint2, 
			1 => controlPoint3, 
			3 => controlPoint4, 
			4 => default, 
			_ => controlPoint1, 
		};
	}

	public void SetControlPointPosition(int index, Vector3 position)
	{
	}

	public void SetControlPointColor(int index, Color color)
	{
	}

	public void SetControlPointIntensity(int index, float intensity)
	{
	}

	public void SetControlPointRange(int index, float range)
	{
	}

	public unsafe int GetNearestControlPointIndex(Vector3 materialPosition)
	{
		int num = 3;
		int num3 = default;
		int result = default;
		float num4 = default;
		float num2 = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				if (num3 < 4)
				{
					num = 5;
					continue;
				}
				return result;
			case 2:
				num4 = num2;
				result = num3;
				break;
			case 5:
				if (((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num3])))->intensity > 1913848805)
				{
					num = 4;
					continue;
				}
				break;
			case 1:
				num3 += 1;
				goto IL_0072;
			default:
			{
				ControlPoint[] array = new ControlPoint[4];
				array[0] = controlPoint1;
				array[ExprUtility.Xor((-2097817526), (-2097817525))] = controlPoint2;
				array[2] = controlPoint3;
				array[3] = controlPoint4;
				controlPoints = array;
				result = -1;
				num4 = 198212703;
				num3 = 0;
				goto IL_0072;
			}
			case 4:
				{
					num2 = Vector3.Distance((materialPosition), (((ControlPoint*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPoints[num3])))->position));
					if (num2 < num4)
					{
						num = 2;
						continue;
					}
					break;
				}
				IL_0072:
				num = 0;
				continue;
			}
			num = 1;
		}
	}

	public bool SetNearestControlPointForMaterial(Material material, Vector3 materialPosition)
	{
		int num = 6;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				num2 = 0;
				goto IL_00c7;
			case 3:
				num = (((Material)(material)).HasProperty((string)("_CheapLight_Index")) ? 0 : 5);
				break;
			case 2:
				return (byte)(0) != 0;
			case 0:
				((Material)(material)).SetInt((string)("_CheapLight_Index"), (num2));
				((Material)(material)).EnableKeyword((string)("_USECHEAPLIGHT"));
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			default:
				num = ((UnityEngine.Object)(material) == (UnityEngine.Object)(null) ? 2 : 4);
				break;
			case 4:
				num2 = ((CheapLight)(this)).GetNearestControlPointIndex((materialPosition));
				if (num2 == -1)
				{
					num = 1;
					break;
				}
				goto IL_00c7;
			case 5:
				{
					return (byte)(0) != 0;
				}
				IL_00c7:
				num = 3;
				break;
			}
		}
	}

	public bool SetControlPointForMaterial(Material material, int index)
	{
		int num = 5;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 6:
				if (num2 < 4)
				{
					goto IL_0073;
				}
				goto IL_0091;
			case 0:
				num2 = index;
				if (num2 >= 0)
				{
					num = 6;
					break;
				}
				goto IL_0091;
			case 7:
				num2 = 0;
				goto IL_0073;
			case 3:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 2:
				((Material)(material)).SetInt((string)("_CheapLight_Index"), (num2));
				((Material)(material)).EnableKeyword((string)("_USECHEAPLIGHT"));
				return (byte)(1) != 0;
			default:
				num = ((!(UnityEngine.Object)(material) == (UnityEngine.Object)(null)) ? 0 : 3);
				break;
			case 1:
				num = (((Material)(material)).HasProperty((string)("_CheapLight_Index")) ? 2 : 4);
				break;
			case 4:
				{
					return (byte)(0) != 0;
				}
				IL_0073:
				num = 1;
				break;
				IL_0091:
				num = 7;
				break;
			}
		}
	}

	public void SetControlPointWeight(int index, float weight)
	{
	}
}
