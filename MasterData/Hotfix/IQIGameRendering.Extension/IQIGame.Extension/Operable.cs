using System;
using System.Collections.Generic;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Extension;

public sealed class Operable
{
	public enum OperableDataType
	{
		CharacterRadius,
		CharacterExposure,
		SceneExposure,
		CharacterFresnel
	}

	public const int MaxCutoutCount = 16;

	private static readonly int OperableCutoutCountId = Shader.PropertyToID("_OperableCutoutCount");

	private static readonly int OperableCutoutCenterAndShapeId = Shader.PropertyToID("_OperableCutoutCenterAndShape");

	private static readonly int OperableCutoutAxisXAndHalfWidthId = Shader.PropertyToID("_OperableCutoutAxisXAndHalfWidth");

	private static readonly int OperableCutoutAxisYAndHalfHeightId = Shader.PropertyToID("_OperableCutoutAxisYAndHalfHeight");

	private static readonly int OperableCutoutNormalAndHalfDepthId = Shader.PropertyToID("_OperableCutoutNormalAndHalfDepth");

	private static readonly int OperableCutoutMaskParamsId = Shader.PropertyToID("_OperableCutoutMaskParams");

	private static readonly int OperableCutoutMaskArrayId = Shader.PropertyToID("_OperableCutoutMaskArray");

	private static readonly int OperableCutoutHasMaskId = Shader.PropertyToID("_OperableCutoutHasMask");

	private static Operable instance;

	private const int MaxOperableParamsCount = 8;

	private Dictionary<OperableDataType, List<OperableData>> operableDataMaps = new Dictionary<OperableDataType, List<OperableData>>();

	private Vector4[] paramsArr = new Vector4[8];

	private float[] PerspectivityArr = new float[8];

	private readonly Vector4[] cutoutCenterAndShape = new Vector4[16];

	private readonly Vector4[] cutoutAxisXAndHalfWidth = new Vector4[16];

	private readonly Vector4[] cutoutAxisYAndHalfHeight = new Vector4[16];

	private readonly Vector4[] cutoutNormalAndHalfDepth = new Vector4[16];

	private readonly Vector4[] cutoutMaskParams = new Vector4[16];

	private int packedCutoutHasMask;

	public static Operable Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new Operable();
			}
			return instance;
		}
	}

	private Operable()
	{
	}

	public void SetCutouts(OperableCutoutData[] cutouts, int count, Texture2DArray maskArray = null)
	{
		PackCutouts(cutouts, count, maskArray);
		Shader.SetGlobalVectorArray(OperableCutoutCenterAndShapeId, cutoutCenterAndShape);
		Shader.SetGlobalVectorArray(OperableCutoutAxisXAndHalfWidthId, cutoutAxisXAndHalfWidth);
		Shader.SetGlobalVectorArray(OperableCutoutAxisYAndHalfHeightId, cutoutAxisYAndHalfHeight);
		Shader.SetGlobalVectorArray(OperableCutoutNormalAndHalfDepthId, cutoutNormalAndHalfDepth);
		Shader.SetGlobalVectorArray(OperableCutoutMaskParamsId, cutoutMaskParams);
		Shader.SetGlobalTexture(OperableCutoutMaskArrayId, maskArray);
		Shader.SetGlobalInt(OperableCutoutHasMaskId, packedCutoutHasMask);
		Shader.SetGlobalInt(OperableCutoutCountId, count);
	}

	internal void SetCutouts(CommandBuffer commandBuffer, OperableCutoutData[] cutouts, int count, Texture2DArray maskArray)
	{
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		PackCutouts(cutouts, count, maskArray);
		commandBuffer.SetGlobalVectorArray(OperableCutoutCenterAndShapeId, cutoutCenterAndShape);
		commandBuffer.SetGlobalVectorArray(OperableCutoutAxisXAndHalfWidthId, cutoutAxisXAndHalfWidth);
		commandBuffer.SetGlobalVectorArray(OperableCutoutAxisYAndHalfHeightId, cutoutAxisYAndHalfHeight);
		commandBuffer.SetGlobalVectorArray(OperableCutoutNormalAndHalfDepthId, cutoutNormalAndHalfDepth);
		commandBuffer.SetGlobalVectorArray(OperableCutoutMaskParamsId, cutoutMaskParams);
		commandBuffer.SetGlobalTexture(OperableCutoutMaskArrayId, maskArray);
		commandBuffer.SetGlobalInt(OperableCutoutHasMaskId, packedCutoutHasMask);
		commandBuffer.SetGlobalInt(OperableCutoutCountId, count);
	}

	private void PackCutouts(OperableCutoutData[] cutouts, int count, Texture2DArray maskArray)
	{
		switch (count)
		{
		default:
			throw new ArgumentOutOfRangeException("count");
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
			if (cutouts == null)
			{
				throw new ArgumentNullException("cutouts");
			}
			break;
		case 0:
			break;
		}
		if (cutouts != null && count > cutouts.Length)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		packedCutoutHasMask = 0;
		for (int i = 0; i < count; i++)
		{
			OperableCutoutData cutout = cutouts[i];
			ValidateCutout(in cutout, maskArray, i);
			if (cutout.Shape == OperableCutoutShape.Mask)
			{
				packedCutoutHasMask = 1;
			}
			float w = cutout.Size.x * 0.5f;
			float w2 = cutout.Size.y * 0.5f;
			cutoutCenterAndShape[i] = new Vector4(cutout.CenterWS.x, cutout.CenterWS.y, cutout.CenterWS.z, (int)cutout.Shape);
			cutoutAxisXAndHalfWidth[i] = new Vector4(cutout.AxisXWS.x, cutout.AxisXWS.y, cutout.AxisXWS.z, w);
			cutoutAxisYAndHalfHeight[i] = new Vector4(cutout.AxisYWS.x, cutout.AxisYWS.y, cutout.AxisYWS.z, w2);
			cutoutNormalAndHalfDepth[i] = new Vector4(cutout.NormalWS.x, cutout.NormalWS.y, cutout.NormalWS.z, cutout.HalfDepth);
			cutoutMaskParams[i] = new Vector4(cutout.MaskIndex, cutout.MaskThreshold, 0f, 0f);
		}
	}

	public void ClearCutouts()
	{
		Shader.SetGlobalInt(OperableCutoutCountId, 0);
		Shader.SetGlobalInt(OperableCutoutHasMaskId, 0);
		Shader.SetGlobalTexture(OperableCutoutMaskArrayId, null);
		packedCutoutHasMask = 0;
	}

	public void AddOperableData(OperableData data)
	{
		OperableDataType tYPE = data.TYPE;
		if (!operableDataMaps.ContainsKey(tYPE))
		{
			operableDataMaps.set_Item(tYPE, new List<OperableData>());
		}
		if (!operableDataMaps.get_Item(tYPE).Contains(data))
		{
			operableDataMaps.get_Item(tYPE).Add(data);
		}
		if (data.TYPE == OperableDataType.CharacterRadius && operableDataMaps.get_Item(tYPE).Count > 8)
		{
			Debug.LogError($"typeof :{tYPE}   可交互角色已达上限：{data.gameObject}    上限{8}个");
		}
	}

	public void RemoveOperableData(OperableData data)
	{
		OperableDataType tYPE = data.TYPE;
		if (operableDataMaps.TryGetValue(tYPE, out var value) && value.Contains(data))
		{
			value.Remove(data);
		}
	}

	public void Execute(CommandBuffer cmd)
	{
		SetDefaultValues(cmd);
		foreach (KeyValuePair<OperableDataType, List<OperableData>> operableDataMap in operableDataMaps)
		{
			if (operableDataMap.Value.Count >= 1)
			{
				switch (operableDataMap.Key)
				{
				case OperableDataType.CharacterRadius:
					SetOperableGrass(cmd, operableDataMap.Value);
					break;
				case OperableDataType.CharacterExposure:
					SetCharacterExposure(cmd, operableDataMap.Value.get_Item(0));
					break;
				case OperableDataType.SceneExposure:
					SetSceneExposure(cmd, operableDataMap.Value.get_Item(0));
					break;
				case OperableDataType.CharacterFresnel:
					SetCharacterFresnel(cmd, operableDataMap.Value.get_Item(0));
					break;
				}
			}
		}
	}

	private void SetDefaultValues(CommandBuffer cmd)
	{
		for (int i = 0; i < 8; i++)
		{
			paramsArr[i] = Vector4.zero;
			PerspectivityArr[i] = 0f;
		}
		cmd.SetGlobalVectorArray(GameRender.ShaderKeywords.OperableCharacter, paramsArr);
		cmd.SetGlobalFloatArray(GameRender.ShaderKeywords.OperablePerspectivity, PerspectivityArr);
		cmd.SetGlobalFloat(GameRender.ShaderKeywords.GlobalCharacterExposure, 0f);
		cmd.SetGlobalFloat(GameRender.ShaderKeywords.GlobalSceneExposure, 0f);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.GlobalCharacterFresnel, Vector4.zero);
		cmd.SetGlobalColor(GameRender.ShaderKeywords.GlobalCharacterFresnelColor, Color.black);
	}

	private void SetOperableGrass(CommandBuffer cmd, List<OperableData> datas)
	{
		for (int i = 0; i < datas.Count && i < 8; i++)
		{
			OperableData operableData = datas.get_Item(i);
			Vector4 paramsVector = operableData.ParamsVector;
			paramsArr[i] = paramsVector;
			PerspectivityArr[i] = (operableData as OperableCharacter)?.RadiusAlpha ?? 0f;
		}
		cmd.SetGlobalVectorArray(GameRender.ShaderKeywords.OperableCharacter, paramsArr);
		cmd.SetGlobalFloatArray(GameRender.ShaderKeywords.OperablePerspectivity, PerspectivityArr);
	}

	private void SetCharacterExposure(CommandBuffer cmd, OperableData data)
	{
		cmd.SetGlobalFloat(GameRender.ShaderKeywords.GlobalCharacterExposure, data.ParamsFloat);
	}

	private void SetSceneExposure(CommandBuffer cmd, OperableData data)
	{
		_ = data.gameObject;
		cmd.SetGlobalFloat(GameRender.ShaderKeywords.GlobalSceneExposure, data.ParamsFloat);
	}

	private void SetCharacterFresnel(CommandBuffer cmd, OperableData data)
	{
		cmd.SetGlobalVector(GameRender.ShaderKeywords.GlobalCharacterFresnel, data.ParamsVector);
		cmd.SetGlobalColor(GameRender.ShaderKeywords.GlobalCharacterFresnelColor, data.ParamsColor);
	}

	private static void ValidateCutout(in OperableCutoutData cutout, Texture2DArray maskArray, int index)
	{
		if (!IsFinite(cutout.CenterWS) || !IsFinite(cutout.AxisXWS) || !IsFinite(cutout.AxisYWS) || !IsFinite(cutout.NormalWS) || !IsFinite(cutout.Size.x) || !IsFinite(cutout.Size.y) || !IsFinite(cutout.HalfDepth) || !IsFinite(cutout.MaskThreshold))
		{
			throw new ArgumentException($"Cutout {index} contains a non-finite value.", "cutout");
		}
		if (Mathf.Abs(cutout.AxisXWS.sqrMagnitude - 1f) > 0.0001f || Mathf.Abs(cutout.AxisYWS.sqrMagnitude - 1f) > 0.0001f || Mathf.Abs(cutout.NormalWS.sqrMagnitude - 1f) > 0.0001f || Mathf.Abs(Vector3.Dot(cutout.AxisXWS, cutout.AxisYWS)) > 0.0001f || Mathf.Abs(Vector3.Dot(cutout.AxisXWS, cutout.NormalWS)) > 0.0001f || Mathf.Abs(Vector3.Dot(cutout.AxisYWS, cutout.NormalWS)) > 0.0001f || Vector3.Dot(Vector3.Cross(cutout.AxisXWS, cutout.AxisYWS), cutout.NormalWS) < 0.9999f)
		{
			throw new ArgumentException($"Cutout {index} axes must be normalized, orthogonal and right-handed.", "cutout");
		}
		if (cutout.Size.x <= 0f || cutout.Size.y <= 0f || cutout.HalfDepth <= 0f)
		{
			throw new ArgumentOutOfRangeException("cutout", $"Cutout {index} size and depth must be positive.");
		}
		if ((int)cutout.Shape < 0 || (int)cutout.Shape > 2)
		{
			throw new ArgumentOutOfRangeException("cutout", $"Cutout {index} has an unsupported shape.");
		}
		if (cutout.MaskThreshold < 0f || cutout.MaskThreshold > 1f)
		{
			throw new ArgumentOutOfRangeException("cutout", $"Cutout {index} mask threshold must be in [0, 1].");
		}
		if (cutout.Shape == OperableCutoutShape.Mask && (maskArray == null || cutout.MaskIndex < 0 || cutout.MaskIndex >= maskArray.depth))
		{
			throw new ArgumentOutOfRangeException("cutout", $"Cutout {index} mask index is invalid for the supplied Texture2DArray.");
		}
	}

	private static bool IsFinite(Vector3 value)
	{
		if (IsFinite(value.x) && IsFinite(value.y))
		{
			return IsFinite(value.z);
		}
		return false;
	}

	private static bool IsFinite(float value)
	{
		if (!float.IsNaN(value))
		{
			return !float.IsInfinity(value);
		}
		return false;
	}
}
