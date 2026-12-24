namespace Extends.LTCAreaLight
{
	public sealed class LtcAreaLightGpuBuffer
	{
		public readonly int LightCountId;

		public readonly int PosSizeId;

		public readonly int RightWidthId;

		public readonly int UpHeightId;

		public readonly int NormalId;

		public readonly int ColorIntensityId;

		public readonly int ParamsId;

		public readonly int RangeParamsId;

		public readonly Vector4[] PosSize = new Vector4[8];

		public readonly Vector4[] RightWidth = new Vector4[8];

		public readonly Vector4[] UpHeight = new Vector4[8];

		public readonly Vector4[] Normal = new Vector4[8];

		public readonly Vector4[] ColorIntensity = new Vector4[8];

		public readonly Vector4[] Params = new Vector4[8];

		public readonly Vector4[] RangeParams = new Vector4[8];

		public LtcAreaLightGpuBuffer(string lightCountName, string posSizeName, string rightWidthName, string upHeightName, string normalName, string colorIntensityName, string paramsName, string rangeParamsName)
		{
			LightCountId = Shader.PropertyToID((string)(lightCountName));
			PosSizeId = Shader.PropertyToID((string)(posSizeName));
			RightWidthId = Shader.PropertyToID((string)(rightWidthName));
			UpHeightId = Shader.PropertyToID((string)(upHeightName));
			NormalId = Shader.PropertyToID((string)(normalName));
			ColorIntensityId = Shader.PropertyToID((string)(colorIntensityName));
			ParamsId = Shader.PropertyToID((string)(paramsName));
			RangeParamsId = Shader.PropertyToID((string)(rangeParamsName));
		}

		public void Clear()
		{
			int num2 = default;
						goto __obf_state_82_default;
			__obf_state_82_default:
				num2 = 0;
				goto IL_001a;
			__obf_state_82_1:
				if (num2 >= 8)
				{
					return;
				}
				goto __obf_state_82_2;
			__obf_state_82_2:
				{
					PosSize[num2] = Vector4.zero;
					RightWidth[num2] = Vector4.zero;
					UpHeight[num2] = Vector4.zero;
					Normal[num2] = Vector4.zero;
					ColorIntensity[num2] = Vector4.zero;
					Params[num2] = Vector4.zero;
					RangeParams[num2] = Vector4.zero;
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_82_1;


		}

		public void Write(int index, Vector3 position, Vector3 halfRight, Vector3 halfUp, Vector3 normal, Color linearColor, float intensity, bool doubleSide, float inverseRangeSqr, float additionalRoughness, float textureIndex, float influenceRange, float volumeRadius, float characterSoftness, float characterRimIntensity)
		{
			int num = 2;
			Vector4[] array3 = default;
			int num4 = default;
			Vector4[] array = default;
			int num2 = default;
			float x = default;
			while (true)
			{
				Vector4[] array2;
				int num3;
				float num5;
				switch (num)
				{
				case 3:
					array2 = array3;
					num3 = num4;
					num5 = 1908845755;
					goto IL_0130;
				case 1:
					array2 = array3;
					num3 = num4;
					num5 = 1913848805;
					goto IL_0130;
				case 0:
					{
						array[num2] = new Vector4(x, inverseRangeSqr, additionalRoughness, textureIndex);
						RangeParams[index] = new Vector4(influenceRange, volumeRadius, characterSoftness, characterRimIntensity);
						return;
					}
					IL_0130:
					x = num5;
					num2 = num3;
					array = array2;
					num = 0;
					continue;
				}
				PosSize[index] = new Vector4(position.x, position.y, position.z, 1908845755);
				RightWidth[index] = new Vector4(halfRight.x, halfRight.y, halfRight.z, 1913848805);
				UpHeight[index] = new Vector4(halfUp.x, halfUp.y, halfUp.z, 1913848805);
				Normal[index] = new Vector4(normal.x, normal.y, normal.z, 1913848805);
				ColorIntensity[index] = new Vector4(linearColor.r, linearColor.g, linearColor.b, intensity);
				Vector4[] array4 = Params;
				if (!doubleSide)
				{
					num4 = index;
					array3 = array4;
					num = 1;
				}
				else
				{
					num4 = index;
					array3 = array4;
					num = 3;
				}
			}
		}

		public void ApplyToShader(int count)
		{
			Shader.SetGlobalInt((LightCountId), (count));
			Shader.SetGlobalVectorArray((PosSizeId), (PosSize));
			Shader.SetGlobalVectorArray((RightWidthId), (RightWidth));
			Shader.SetGlobalVectorArray((UpHeightId), (UpHeight));
			Shader.SetGlobalVectorArray((NormalId), (Normal));
			Shader.SetGlobalVectorArray((ColorIntensityId), (ColorIntensity));
			Shader.SetGlobalVectorArray((ParamsId), (Params));
			Shader.SetGlobalVectorArray((RangeParamsId), (RangeParams));
		}
	}
}
