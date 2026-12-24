namespace VGame.Mono
{
	[ExecuteInEditMode]
	public class VFXFogController : MonoBehaviour
	{
		public bool hue;

		public bool BattleState;

		[Range(0f, 1f)]
		public float fogIntensityRange;

		[Range(0f, 1f)]
		public float sceneGlobalBrightness = 1908845755;

		[Range(0f, 1f)]
		public float _Saturation = 1908845755;

		public Material[] fogMaterial;

		public Color[] fogColor;

		public Color[] destFogColor;

		public Material[] sphereMaterial;

		[ColorUsage(true, true)]
		public Color[] sphereColor;

		[ColorUsage(true, true)]
		public Color[] destSphereColor;

		[Space(30f)]
		public Color globalFogBaseColor;

		public Color globalFogFinalColor;

		public Color globalFogHeightBaseColor;

		public Color globalFogHeightFinalColor;

		[Space(30f)]
		public Light[] stageLight;

		public Color[] lightColorBase;

		public Color[] lightColorFinal;

		private Color _lightColorLerp;

		private Color _intensityColor;

		[ColorUsage(true, true)]
		private Color _finalFogCol;

		private Color _finalHeightCol;

		private FogManager _fogManager;

		private void Awake()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogError(("FogManager 组件缺失！"));
					return;
				}
				_fogManager = ((UnityEngine.Component)(this)).GetComponent<FogManager>();
				if ((UnityEngine.Object)(_fogManager) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (fogMaterial == null)
					{
						return;
					}
					break;
				case 0:
					((VFXFogController)(this)).FogCompute();
					((VFXFogController)(this)).VFXFogCompute();
					((VFXFogController)(this)).LightCompute();
					Shader.SetGlobalFloat((string)("_SceneGlobalBrightness"), (sceneGlobalBrightness));
					((VFXFogController)(this)).VFXSphereCompute();
					return;
				}
				num = 0;
			}
		}

		private unsafe void VFXFogCompute()
		{
			int num = 6;
			int num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0206;
				case 9:
					if (fogColor != null)
					{
						num = 11;
						continue;
					}
					goto IL_007e;
				default:
					if (fogMaterial != null)
					{
						num = 9;
						continue;
					}
					goto IL_007e;
				case 3:
					if (fogMaterial.Length == fogColor.Length)
					{
						num = 8;
						continue;
					}
					break;
				case 0:
					Color.RGBToHSV((_intensityColor), out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num4)), out *(float*)((UIntPtr)(&num5)));
					_intensityColor = Color.HSVToRGB((num3), (num4 * _Saturation), (num5));
					goto IL_01a0;
				case 2:
					if (num2 >= fogMaterial.Length)
					{
						return;
					}
					num = 7;
					continue;
				case 7:
					_intensityColor = Color.Lerp((fogColor[num2]), (destFogColor[num2]), (fogIntensityRange));
					if (hue)
					{
						num = 0;
						continue;
					}
					goto IL_01a0;
				case 10:
					UnityEngine.Debug.LogError(("材质、颜色、目标颜色数组缺失！"));
					return;
				case 11:
					if (destFogColor != null)
					{
						num = 3;
						continue;
					}
					goto IL_007e;
				case 8:
					if (fogMaterial.Length == destFogColor.Length)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					if (fogColor.Length != destFogColor.Length)
					{
						break;
					}
					num = 1;
					continue;
				case 4:
					((Material)(fogMaterial[num2])).SetColor((string)("_Color"), (_intensityColor));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0206;
				case 12:
					{
						UnityEngine.Debug.LogError(("材质、颜色、目标颜色数组长度不一致！"));
						return;
					}
					IL_007e:
					num = 10;
					continue;
					IL_0206:
					num = 2;
					continue;
					IL_01a0:
					num = 4;
					continue;
				}
				num = 12;
			}
		}

		private void VFXSphereCompute()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (sphereMaterial == null)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					if (num2 >= sphereMaterial.Length)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((VFXFogController)(this)).BattleStateSwitch((Material)(sphereMaterial[num2]));
					_intensityColor = Color.Lerp((sphereColor[num2]), (destSphereColor[num2]), (fogIntensityRange));
					((Material)(sphereMaterial[num2])).SetColor((string)("_BgRampColor"), (_intensityColor));
					((Material)(sphereMaterial[num2])).SetColor((string)("_Color02"), (_intensityColor));
					num2 += 1;
					break;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 3;
			}
		}

		private unsafe void FogCompute()
		{
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			float num6 = default;
			float num7 = default;
						goto __obf_state_139_default;
			__obf_state_139_0:
				if ((UnityEngine.Object)(_fogManager) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_139_1;
			__obf_state_139_3:
				Color.RGBToHSV((_finalFogCol), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num4)));
				_finalFogCol = Color.HSVToRGB((num2), (num3 * _Saturation), (num4));
				Color.RGBToHSV((_finalHeightCol), out *(float*)((UIntPtr)(&num5)), out *(float*)((UIntPtr)(&num6)), out *(float*)((UIntPtr)(&num7)));
				_finalHeightCol = Color.HSVToRGB((num5), (num6 * _Saturation), (num7));
				goto IL_00fc;
			__obf_state_139_default:
				_finalFogCol = Color.Lerp((globalFogBaseColor), (globalFogFinalColor), (fogIntensityRange));
				_finalHeightCol = Color.Lerp((globalFogHeightBaseColor), (globalFogHeightFinalColor), (fogIntensityRange));
				if (hue)
				{
					goto __obf_state_139_3;
				}
				goto IL_00fc;
			__obf_state_139_1:
				{
					_fogManager.fogColorFade = _finalFogCol;
					_fogManager.fogColor = _finalHeightCol;
					return;
				}
			IL_00fc:
				goto __obf_state_139_0;


		}

		private unsafe void LightCompute()
		{
			float num3 = default;
			float num4 = default;
			float num5 = default;
			int num2 = default;
						goto __obf_state_140_default;
			__obf_state_140_3:
				if (lightColorBase == null)
				{
					return;
				}
				goto __obf_state_140_5;
			__obf_state_140_5:
				if (lightColorFinal == null)
				{
					return;
				}
				goto __obf_state_140_7;
			__obf_state_140_2:
				Color.RGBToHSV((_lightColorLerp), out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num4)), out *(float*)((UIntPtr)(&num5)));
				_lightColorLerp = Color.HSVToRGB((num3), (ExprUtility.Multiply((num4), (_Saturation))), (num5));
				goto IL_003c;
			__obf_state_140_0:
				_lightColorLerp = Color.Lerp((lightColorBase[num2]), (lightColorFinal[num2]), (fogIntensityRange));
				if (hue)
				{
					goto __obf_state_140_2;
				}
				goto IL_003c;
			__obf_state_140_4:
				((Light)(stageLight[num2])).color = (_lightColorLerp);
				num2 += 1;
				goto IL_00be;
			__obf_state_140_default:
				if (stageLight != null)
				{
					goto __obf_state_140_3;
				}
				return;
			__obf_state_140_6:
				if (num2 < stageLight.Length)
				{
					goto __obf_state_140_0;
				}
				return;
			__obf_state_140_7:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00be;
				}
			IL_003c:
				goto __obf_state_140_4;
			IL_00be:
				goto __obf_state_140_6;


		}

		private void BattleStateSwitch(Material mat)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!BattleState) ? 2 : 1);
					break;
				case 1:
					((Material)(mat)).SetFloat((string)("_UseBgRamp"), (1908845755));
					((Material)(mat)).SetFloat((string)("_HorizontalBarToggle"), (1908845755));
					((Material)(mat)).SetFloat((string)("_StairsOutlineToggle"), (1908845755));
					return;
				case 2:
					((Material)(mat)).SetFloat((string)("_UseBgRamp"), (1913848805));
					((Material)(mat)).SetFloat((string)("_HorizontalBarToggle"), (1913848805));
					((Material)(mat)).SetFloat((string)("_StairsOutlineToggle"), (1913848805));
					return;
				}
			}
		}
	}
}
