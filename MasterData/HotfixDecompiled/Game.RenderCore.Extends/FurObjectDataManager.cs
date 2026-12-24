public static class FurObjectDataManager
{
	public enum Level
	{
		None,
		Low,
		Mid,
		High
	}

	private static Shader furLayerShader;

	private static Shader furParallaxShader;

	private static Material presetMat;

	private static Shader ErrorShader = Shader.Find((string)("Hidden/Universal Render Pipeline/FallbackError"));

	public static bool disableLod = (byte)(0) != 0;

	public static Level fixedLevel = (Level)(0);

	public static readonly float[] lodDistances;

	public static readonly int[] layerNums;

	private static readonly int _FlowMapID;

	private static readonly int _FlowMapScaleXID;

	private static readonly int _FlowMapScaleYID;

	private static readonly int _FurAlphaScaleID;

	private static readonly int _FurLengthID;

	private static readonly int _NoiseOffsetID;

	private static readonly int _NoiseScaleID;

	private static readonly int _DiffColorID;

	private static readonly int _DarkColorID;

	private static readonly int _GradientIntensityID;

	private static readonly int _OcclusionGradientIntensityID;

	private static readonly int _OcclusionColorID;

	private static readonly int _LightFilterID;

	private static readonly int _UvOffsetID;

	private static readonly int _SrcBlendID;

	private static readonly int _DstBlendID;

	private static readonly int _FillIntensityID;

	private static readonly int _LightSaturationLimitedID;

	private static readonly int _BaseLayerID;

	private static readonly int _DitherAlpha_ID;

	private static readonly int _alpha_ID;

	public static void InitShaders(Shader _furLayerShader)
	{
		switch (0)
		{
		}
		furLayerShader = _furLayerShader;
		if ((UnityEngine.Object)(furLayerShader) == (UnityEngine.Object)(null))
		{
			furLayerShader = ErrorShader;
		}
	}

	public static Material CreateMaterial(bool byMaterial, Material _preset, Shader _shader)
	{
		int num = ((!byMaterial) ? 5 : 4);
		Material material = default;
		Shader shader = default;
				goto __obf_state_31_default;
		__obf_state_31_default:
			material = new Material(_preset);
			if (FurObject.IsCharacterSource((Material)(_preset), (Shader)(_shader)))
			{
				goto __obf_state_31_1;
			}
			goto IL_0084;
		__obf_state_31_1:
			((Material)(material)).shader = (Shader)(_shader);
			goto IL_0084;
		__obf_state_31_5:
			if ((UnityEngine.Object)(_preset) == (UnityEngine.Object)(null))
			{
				goto __obf_state_31_0;
			}
			goto IL_0028;
		__obf_state_31_2:
			shader = ((!(UnityEngine.Object)(_shader) == (UnityEngine.Object)(null)) ? _shader : ErrorShader);
			goto __obf_state_31_3;
		__obf_state_31_0:
			UnityEngine.Debug.LogWarning(("Fur:材质球模板为空 null"));
			byMaterial = (byte)(0) != 0;
			goto IL_0028;
		__obf_state_31_3:
			{
				return new Material(shader);
			}
		IL_0028:
			goto __obf_state_31_2;
		IL_0084:
			return material;


	}

	public static void InitLODData(FurObject furItem, bool byMaterial, Material _preset, Shader _shader)
	{
		int num3 = default;
		int num4 = default;
		int num2 = default;
				goto __obf_state_32_default;
		__obf_state_32_12:
			furItem.lowMaterialsCollection[num3] = FurObjectDataManager.CreateMaterial(((byMaterial ? ((byte)1) : ((byte)0))) != 0, (Material)(_preset), (Shader)(_shader));
			num3 += 1;
			goto IL_037d;
		__obf_state_32_9:
			furItem.midMaterialsCollection = new Material[layerNums[2]];
			num4 = 0;
			goto IL_0351;
		__obf_state_32_2:
			if (num4 >= furItem.midMaterialsCollection.Length)
			{
				goto IL_0135;
			}
			goto __obf_state_32_0;
		__obf_state_32_16:
			if (furItem.midMaterialsCollection != null)
			{
				goto __obf_state_32_14;
			}
			goto IL_0367;
		__obf_state_32_default:
			if (furItem.lowMaterialsCollection != null)
			{
				goto __obf_state_32_8;
			}
			goto IL_0398;
		__obf_state_32_15:
			if (!(UnityEngine.Object)(furItem.midMaterialsCollection[0]) == (UnityEngine.Object)(null))
			{
				goto IL_0135;
			}
			goto IL_0367;
		__obf_state_32_1:
			if (num2 >= furItem.highMaterialsCollection.Length)
			{
				goto IL_02ff;
			}
			goto __obf_state_32_5;
		__obf_state_32_6:
			furItem.materialsCollection.Clear();
			furItem.materialsCollection.Add((Level)(1), furItem.lowMaterialsCollection);
			furItem.materialsCollection.Add((Level)2, furItem.midMaterialsCollection);
			furItem.materialsCollection.Add((Level)3, furItem.highMaterialsCollection);
			return;
		__obf_state_32_19:
			furItem.lowMaterialsCollection = new Material[layerNums[1]];
			num3 = 0;
			goto IL_037d;
		__obf_state_32_18:
			if (furItem.materialsCollection.Count < 3)
			{
				goto __obf_state_32_6;
			}
			return;
		__obf_state_32_3:
			if ((UnityEngine.Object)(furItem.highMaterialsCollection[0]) == (UnityEngine.Object)(null))
			{
				goto IL_02e7;
			}
			goto IL_02ff;
		__obf_state_32_10:
			furItem.highMaterialsCollection = new Material[layerNums[3]];
			num2 = ExprUtility.Multiply((-1691519837), (0));
			goto IL_01a3;
		__obf_state_32_0:
			furItem.midMaterialsCollection[num4] = FurObjectDataManager.CreateMaterial(((byMaterial ? ((byte)1) : ((byte)0))) != 0, (Material)(_preset), (Shader)(_shader));
			num4 += 1;
			goto IL_0351;
		__obf_state_32_8:
			if (furItem.lowMaterialsCollection.Length == layerNums[1])
			{
				goto __obf_state_32_7;
			}
			goto IL_0398;
		__obf_state_32_7:
			if (!(UnityEngine.Object)(furItem.lowMaterialsCollection[0]) == (UnityEngine.Object)(null))
			{
				goto IL_0372;
			}
			goto IL_0398;
		__obf_state_32_11:
			if (furItem.highMaterialsCollection != null)
			{
				goto __obf_state_32_4;
			}
			goto IL_02e7;
		__obf_state_32_4:
			if (furItem.highMaterialsCollection.Length == layerNums[3])
			{
				goto __obf_state_32_3;
			}
			goto IL_02e7;
		__obf_state_32_14:
			if (furItem.midMaterialsCollection.Length == layerNums[2])
			{
				goto __obf_state_32_15;
			}
			goto IL_0367;
		__obf_state_32_13:
			if (num3 < furItem.lowMaterialsCollection.Length)
			{
				goto __obf_state_32_12;
			}
			goto IL_0372;
		__obf_state_32_5:
			{
				furItem.highMaterialsCollection[num2] = FurObjectDataManager.CreateMaterial(((byMaterial ? ((byte)1) : ((byte)0))) != 0, (Material)(_preset), (Shader)(_shader));
				num2 += 1;
				goto IL_01a3;
			}
		IL_0367:
			goto __obf_state_32_9;
		IL_0372:
			goto __obf_state_32_16;
		IL_0135:
			goto __obf_state_32_11;
		IL_01a3:
			goto __obf_state_32_1;
		IL_02e7:
			goto __obf_state_32_10;
		IL_037d:
			goto __obf_state_32_13;
		IL_02ff:
			goto __obf_state_32_18;
		IL_0351:
			goto __obf_state_32_2;
		IL_0398:
			goto __obf_state_32_19;


	}

	public static void UpdateMaterials(FurObject furItem, ref Material[] materials)
	{
		int num = 3;
		int num2 = default;
		bool flag = default;
		while (true)
		{
			switch (num)
			{
			case 5:
				if (num2 >= materials.Length)
				{
					return;
				}
				num = 4;
				break;
			case 1:
				((FurObject)(furItem)).ApplyCharacterProperties((Material)(materials[num2]), (num2));
				goto IL_0029;
			case 2:
				FurObjectDataManager.SetFurShape((FurObject.FurShape)((int)furItem.furShape), (Material)(materials[num2]));
				goto IL_0029;
			case 0:
				num2 += 1;
				goto IL_0075;
			case 4:
				FurObjectDataManager.InitMaterialProperties((Material)(materials[num2]), (FurObject)(furItem), (((num2 == 0) ? ((byte)1) : ((byte)0))) != 0, (num2 / materials.Length));
				num = (flag ? 1 : 2);
				break;
			default:
				{
					flag = ((FurObject)(furItem)).IsCharacter;
					num2 = 0;
					goto IL_0075;
				}
				IL_0029:
				num = 0;
				break;
				IL_0075:
				num = 5;
				break;
			}
		}
	}

	public static Material[] GetSubMaterial(FurObject furItem, ref Material[] uberMaterials, bool byMaterial, Material _preset, Shader _shader)
	{
		int num = 0;
		int num3 = default;
		float num2 = default;
		while (true)
		{
			switch (num)
			{
			case 6:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00b0;
			case 2:
			{
				uberMaterials[num3] = FurObjectDataManager.CreateMaterial(((byMaterial ? ((byte)1) : ((byte)0))) != 0, (Material)(_preset), (Shader)(_shader));
				float num4 = (float)(1615471074 * (double)num2 * (double)num2 * (double)num3 * (double)num3) + (float)ExprUtility.Multiply((1810124723 * (double)num2), (num3));
				((Material)(uberMaterials[num3])).SetFloat((string)("FUR_OFFSET"), (num4));
				num = ((num3 == 0) ? 5 : 4);
				break;
			}
			case 4:
				((Material)(uberMaterials[num3])).renderQueue = (furItem.RenderQueue);
				goto IL_002d;
			case 3:
				num = ((num3 >= uberMaterials.Length) ? 1 : 2);
				break;
			case 5:
				((Material)(uberMaterials[num3])).renderQueue = (furItem.RenderQueue - (1));
				goto IL_002d;
			default:
				num2 = 1908845755 / (float)layerNums[3];
				uberMaterials = new Material[layerNums[3]];
				num3 = 0;
				goto IL_00b0;
			case 1:
				{
					return uberMaterials;
				}
				IL_00b0:
				num = 3;
				break;
				IL_002d:
				num = 6;
				break;
			}
		}
	}

	public static Material[] GetLevel(Level level, ref Material[] uberMaterials, FurObject furItem, Dictionary<Level, Material[]> materialsCollection)
	{
		int num;
		if (level == Level.None)
		{
			num = 5;
			goto IL_000c;
		}
		goto IL_011a;
		IL_011a:
		num = 7;
		goto IL_000c;
		IL_000c:
		int num2 = default;
		float num4 = default;
		while (true)
		{
			switch (num)
			{
			case 4:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0126;
			case 1:
			{
				float num5 = (float)(ExprUtility.Multiply((ExprUtility.Multiply((1615471074 * (double)num4), (num4))), (num2)) * (double)num2) + (float)ExprUtility.Multiply((1810124723 * (double)num4), (num2));
				((Material)(uberMaterials[num2])).SetFloat((string)("FUR_OFFSET"), (num5));
				num = ((num2 == 0) ? 2 : 0);
				continue;
			}
			case 7:
			{
				int num3 = layerNums[(int)level];
				uberMaterials = materialsCollection[level];
				num4 = 1908845755 / (float)num3;
				num2 = 0;
				goto IL_0126;
			}
			case 2:
				((Material)(uberMaterials[num2])).renderQueue = (furItem.RenderQueue - (1));
				goto IL_007e;
			case 3:
				num = ((num2 >= uberMaterials.Length) ? 6 : 1);
				continue;
			case 0:
				((Material)(uberMaterials[num2])).renderQueue = (furItem.RenderQueue);
				goto IL_007e;
			case 6:
				{
					return uberMaterials;
				}
				IL_0126:
				num = 3;
				continue;
				IL_007e:
				num = 4;
				continue;
			}
			break;
		}
		level = (Level)(1);
		goto IL_011a;
	}

	private static void InitMaterialProperties(Material material, FurObject furObject, bool isBaseLayer, float idx)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 2:
				((Material)(material)).renderQueue = (2000);
				((Material)(material)).SetFloat((_BaseLayerID), (1908845755));
				return;
			case 0:
				((Material)(material)).renderQueue = (furObject.RenderQueue);
				return;
			}
			((Material)(material)).SetTexture((_FlowMapID), (Texture)(furObject._FlowMap));
			((Material)(material)).SetFloat((_FlowMapScaleXID), (furObject._FlowMapScaleX));
			((Material)(material)).SetFloat((_FlowMapScaleYID), (furObject._FlowMapScaleY));
			((Material)(material)).SetFloat((_FurAlphaScaleID), (furObject._FurAlphaScale));
			((Material)(material)).SetFloat((_FurLengthID), (furObject._FurLength));
			((Material)(material)).SetFloat((_NoiseOffsetID), (furObject._NoiseOffset));
			((Material)(material)).SetFloat((_NoiseScaleID), (furObject._NoiseScale));
			((Material)(material)).SetColor((_DiffColorID), (furObject._DiffColor));
			((Material)(material)).SetColor((_DarkColorID), (furObject._DarkColor));
			((Material)(material)).SetFloat((_GradientIntensityID), (furObject._GradientIntensity));
			((Material)(material)).SetFloat((_OcclusionGradientIntensityID), (furObject._OcclusionGradientIntensity));
			((Material)(material)).SetColor((_OcclusionColorID), (furObject._OcclusionColor));
			((Material)(material)).SetFloat((_LightFilterID), (furObject._LightFilter));
			((Material)(material)).SetVector((_UvOffsetID), (furObject._UvOffset));
			((Material)(material)).SetInt((_SrcBlendID), ((int)furObject._SrcBlend));
			((Material)(material)).SetInt((_DstBlendID), ((int)furObject._DstBlend));
			((Material)(material)).SetFloat((_LightSaturationLimitedID), (furObject._LightSaturationLimited));
			((Material)(material)).SetFloat((_BaseLayerID), (Mathf.Clamp01((idx))));
			num = ((!isBaseLayer) ? 0 : 2);
		}
	}

	private static void SetToggle(string keyword, bool value, Material material)
	{
		switch ((!value) ? 0 : 1)
		{
		default:
			((Material)(material)).EnableKeyword((string)(keyword));
			break;
		case 0:
			((Material)(material)).DisableKeyword((string)(keyword));
			break;
		}
	}

	private static void SetFurShape(FurObject.FurShape furShape, Material material)
	{
		int num = ((furShape != FurObject.FurShape.AnimalFur) ? 2 : 0);
		while (true)
		{
			switch (num)
			{
			case 0:
				((Material)(material)).EnableKeyword((string)("_ANIMAL_FUR"));
				return;
			default:
				if (furShape != (FurObject.FurShape)(1))
				{
					return;
				}
				break;
			case 1:
				((Material)(material)).EnableKeyword((string)("_FELT_FUR"));
				return;
			}
			num = 1;
		}
	}

	public static void SetFloatValue(ref Material[] uber, float value, params int[] propertyIDs)
	{
		if (fixedLevel == Level.None)
		{
			return;
		}
		int num = 6;
		Material material = default;
		int num3 = default;
		Material[] array = default;
		int num2 = default;
		int[] array2 = default;
		int num4 = default;
		while (true)
		{
			switch (num)
			{
			case 8:
				((Material)(material)).SetFloat((num3), (value));
				break;
			default:
				array = uber;
				num2 = 0;
				goto IL_0092;
			case 1:
				num3 = array2[num4];
				if (((Material)(material)).HasProperty((num3)))
				{
					num = 8;
					continue;
				}
				break;
			case 2:
				num4 += 1;
				goto IL_00c9;
			case 4:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0092;
			case 5:
				if (num4 < array2.Length)
				{
					num = 1;
					continue;
				}
				goto IL_004c;
			case 3:
				array2 = propertyIDs;
				num4 = 0;
				goto IL_00c9;
			case 7:
				material = array[num2];
				if ((UnityEngine.Object)(material))
				{
					num = 3;
					continue;
				}
				goto IL_004c;
			case 0:
				{
					if (num2 < array.Length)
					{
						num = 7;
						continue;
					}
					return;
				}
				IL_004c:
				num = 4;
				continue;
				IL_0092:
				num = 0;
				continue;
				IL_00c9:
				num = 5;
				continue;
			}
			num = 2;
		}
	}

	public unsafe static void SetAplha(ref Material[] uber, float alpha)
	{
		int[] array = new int[2];
		array[0] = _alpha_ID;
		array[1] = _DitherAlpha_ID;
		FurObjectDataManager.SetFloatValue(ref uber, (alpha), (array));
	}

	public static void SwitchKeyword(ref Material[] parallax, ref Material[] uber, string keyword, bool turnOn)
	{
		int num = 4;
		Material material = default;
		int num2 = default;
		Material[] array = default;
		Material material2 = default;
		while (true)
		{
			switch (num)
			{
			case 6:
				((Material)(material)).EnableKeyword((string)(keyword));
				goto IL_018d;
			case 8:
				if (num2 < array.Length)
				{
					num = 11;
					continue;
				}
				if (fixedLevel != Level.None)
				{
					num = 7;
					continue;
				}
				return;
			case 1:
				num2 += 1;
				break;
			case 9:
				if (num2 < array.Length)
				{
					num = 3;
					continue;
				}
				return;
			case 3:
				material = array[num2];
				if ((UnityEngine.Object)(material))
				{
					num = (turnOn ? 6 : 2);
					continue;
				}
				goto IL_018d;
			case 10:
				num2 += 1;
				goto IL_015d;
			case 11:
				material2 = array[num2];
				if ((UnityEngine.Object)(material2))
				{
					num = (turnOn ? 0 : 5);
					continue;
				}
				goto IL_0043;
			case 7:
				array = uber;
				num2 = 0;
				break;
			case 0:
				((Material)(material2)).EnableKeyword((string)(keyword));
				goto IL_0043;
			case 5:
				((Material)(material2)).DisableKeyword((string)(keyword));
				goto IL_0043;
			case 2:
				((Material)(material)).DisableKeyword((string)(keyword));
				goto IL_018d;
			default:
				{
					array = parallax;
					num2 = 0;
					goto IL_015d;
				}
				IL_018d:
				num = 1;
				continue;
				IL_0043:
				num = 10;
				continue;
				IL_015d:
				num = 8;
				continue;
			}
			num = 9;
		}
	}

	static FurObjectDataManager()
	{
		float[] arr = new float[4];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.D451EA033502D108C071CCC3F3083CC2A7829AA2A35B6DE75D97C871E5E3DC80), 16, 245, 855226430);
		lodDistances = arr;
		int[] arr2 = new int[4];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr2, __ldtoken(<PrivateImplementationDetails>.10670CE23EBE5A9280FEB5C5F3ED116182B983108B009E32E79F5B5AF92D3EF2), 16, 166, 486031228);
		layerNums = arr2;
		_FlowMapID = Shader.PropertyToID((string)("_FlowMap"));
		_FlowMapScaleXID = Shader.PropertyToID((string)("_FlowMapScaleX"));
		_FlowMapScaleYID = Shader.PropertyToID((string)("_FlowMapScaleY"));
		_FurAlphaScaleID = Shader.PropertyToID((string)("_FurAlphaScale"));
		_FurLengthID = Shader.PropertyToID((string)("_FurLength"));
		_NoiseOffsetID = Shader.PropertyToID((string)("_NoiseOffset"));
		_NoiseScaleID = Shader.PropertyToID((string)("_NoiseScale"));
		_DiffColorID = Shader.PropertyToID((string)("_DiffColor"));
		_DarkColorID = Shader.PropertyToID((string)("_DarkColor"));
		_GradientIntensityID = Shader.PropertyToID((string)("_GradientIntensity"));
		_OcclusionGradientIntensityID = Shader.PropertyToID((string)("_OcclusionGradientIntensity"));
		_OcclusionColorID = Shader.PropertyToID((string)("_OcclusionColor"));
		_LightFilterID = Shader.PropertyToID((string)("_LightFilter"));
		_UvOffsetID = Shader.PropertyToID((string)("_UvOffset"));
		_SrcBlendID = Shader.PropertyToID((string)("_SrcBlend"));
		_DstBlendID = Shader.PropertyToID((string)("_DstBlend"));
		_FillIntensityID = Shader.PropertyToID((string)("_FillIntensity"));
		_LightSaturationLimitedID = Shader.PropertyToID((string)("_LightSaturationLimited"));
		_BaseLayerID = Shader.PropertyToID((string)("_BaseLayer"));
		_DitherAlpha_ID = Shader.PropertyToID((string)("_DitherAlpha"));
		_alpha_ID = Shader.PropertyToID((string)("_alpha"));
	}
}
