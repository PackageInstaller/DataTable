using UnityEngine;

[ExecuteAlways]
public class BoneLineRenderer : MonoBehaviour
{
	public enum InterpolationMethod
	{
		Linear,
		CatmullRom
	}

	public SkinnedMeshRenderer skinnedMeshRenderer;

	public LineRenderer lineRenderer;

	public InterpolationMethod interpolationMethod;

	public int linePointsPerBone = 5;

	private Transform[] bones;

	private int _lastBoneCount = -1;

	private Vector3[] _boneWorld;

	private Vector3[] _lineWorld;

	private int _lastLineCount = -1;

	private int _boneCount = -1;

	private void Start()
	{
		Initialize();
	}

	private void Update()
	{
		UpdateLineRenderer();
	}

	[ContextMenu("Initialize")]
	public void Initialize()
	{
		if (skinnedMeshRenderer == null)
		{
			Debug.LogError("SkinnedMeshRenderer is not assigned!");
			return;
		}
		if (lineRenderer == null)
		{
			Debug.LogError("LineRenderer is not assigned!");
			return;
		}
		bones = skinnedMeshRenderer.bones;
		_boneCount = bones.Length;
		lineRenderer.positionCount = (_boneCount - 1) * linePointsPerBone + 1;
		lineRenderer.useWorldSpace = true;
		if (interpolationMethod == InterpolationMethod.Linear)
		{
			EnsureLineWorld(_boneCount);
		}
		else
		{
			EnsureBoneWorld(_boneCount);
		}
	}

	public void UpdateLineRenderer()
	{
		if (bones == null || bones.Length == 0 || lineRenderer == null || lineRenderer.positionCount == 0)
		{
			return;
		}
		switch (interpolationMethod)
		{
		case InterpolationMethod.Linear:
			UpdateLineRendererWithSmoothInterpolation();
			break;
		case InterpolationMethod.CatmullRom:
			if (bones.Length >= 4)
			{
				UpdateLineRendererWithCatmullRom();
			}
			break;
		}
	}

	private void UpdateLineRendererWithSmoothInterpolation()
	{
		int num = bones.Length;
		if (num >= 2)
		{
			EnsureLineWorld(num);
			for (int i = 0; i < num; i++)
			{
				_lineWorld[i] = bones[i].position;
			}
			lineRenderer.SetPositions(_lineWorld);
		}
	}

	private void EnsureBoneWorld(int boneCount)
	{
		if (_boneWorld == null || _boneWorld.Length != boneCount)
		{
			_boneWorld = new Vector3[boneCount];
		}
	}

	private void EnsureLineWorld(int lineCount)
	{
		if (_lineWorld == null || _lineWorld.Length != lineCount)
		{
			_lineWorld = new Vector3[lineCount];
		}
		if (_lastLineCount != lineCount)
		{
			_lastLineCount = lineCount;
			lineRenderer.positionCount = lineCount;
		}
	}

	private void UpdateLineRendererWithCatmullRom()
	{
		int boneCount = _boneCount;
		for (int i = 0; i < boneCount; i++)
		{
			_boneWorld[i] = bones[i].position;
		}
		int num = boneCount - 1;
		int lineCount = num * linePointsPerBone + 1;
		EnsureLineWorld(lineCount);
		int num2 = 0;
		float num3 = 1f / (float)linePointsPerBone;
		for (int j = 0; j < num; j++)
		{
			Vector3 vector = ((j > 0) ? _boneWorld[j - 1] : _boneWorld[j]);
			Vector3 vector2 = _boneWorld[j];
			Vector3 vector3 = _boneWorld[j + 1];
			Vector3 vector4 = ((j < boneCount - 2) ? _boneWorld[j + 2] : _boneWorld[j + 1]);
			Vector3 vector5 = 0.5f * (-vector + 3f * vector2 - 3f * vector3 + vector4);
			Vector3 vector6 = 0.5f * (2f * vector - 5f * vector2 + 4f * vector3 - vector4);
			Vector3 vector7 = 0.5f * (-vector + vector3);
			Vector3 vector8 = vector2;
			for (int k = 0; k < linePointsPerBone; k++)
			{
				float num4 = (float)k * num3;
				_lineWorld[num2++] = ((vector5 * num4 + vector6) * num4 + vector7) * num4 + vector8;
			}
		}
		_lineWorld[num2] = _boneWorld[boneCount - 1];
		lineRenderer.SetPositions(_lineWorld);
	}
}
