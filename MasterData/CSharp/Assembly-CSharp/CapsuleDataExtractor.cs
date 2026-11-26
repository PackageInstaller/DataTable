using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

[ExecuteAlways]
public class CapsuleDataExtractor : MonoBehaviour
{
	private struct CapsuleData
	{
		public Vector3 start;

		public Vector3 end;

		public float radius;
	}

	[Range(0f, 10f)]
	public float CapsuleAOIntensity = 1f;

	[Range(0f, 10f)]
	public float CapsuleCompress = 1f;

	private ComputeBuffer capsuleDataBuffer;

	private List<CapsuleData> capsuleDataList;

	private CustomCapsule[] customCapsules;

	private void OnEnable()
	{
		customCapsules = GetComponentsInChildren<CustomCapsule>();
		InitBuffer();
	}

	private void Update()
	{
		if (customCapsules == null || customCapsules.Length == 0)
		{
			if (capsuleDataBuffer != null)
			{
				capsuleDataBuffer.SetData(new CapsuleData[0]);
			}
			Shader.SetGlobalInt("_CapsuleCount", 0);
			return;
		}
		capsuleDataList = new List<CapsuleData>();
		CustomCapsule[] array = customCapsules;
		foreach (CustomCapsule customCapsule in array)
		{
			if (!(customCapsule == null))
			{
				capsuleDataList.Add(new CapsuleData
				{
					start = customCapsule.GetStart(),
					end = customCapsule.GetEnd(),
					radius = customCapsule.GetRadius()
				});
			}
		}
		if (capsuleDataBuffer == null || !capsuleDataBuffer.IsValid())
		{
			InitBuffer();
		}
		if (capsuleDataBuffer.count < capsuleDataList.Count)
		{
			capsuleDataBuffer.Release();
			int stride = Marshal.SizeOf(typeof(CapsuleData));
			capsuleDataBuffer = new ComputeBuffer(Mathf.Max(capsuleDataList.Count, 1), stride);
		}
		if (capsuleDataList.Count > 0)
		{
			capsuleDataBuffer.SetData(capsuleDataList.ToArray());
		}
		Shader.SetGlobalBuffer("_CapsuleDataBuffer", capsuleDataBuffer);
		Shader.SetGlobalInt("_CapsuleCount", capsuleDataList.Count);
		Shader.SetGlobalVector("_CharacterPosition", transform.position);
	}

	private void InitBuffer()
	{
		if (capsuleDataBuffer != null)
		{
			capsuleDataBuffer.Release();
		}
		int stride = Marshal.SizeOf(typeof(CapsuleData));
		capsuleDataBuffer = new ComputeBuffer(Mathf.Max((customCapsules == null) ? 1 : customCapsules.Length, 1), stride);
		Shader.SetGlobalFloat("_CapsuleAOIntensity", CapsuleAOIntensity);
		Shader.SetGlobalFloat("_CapsuleCompress", CapsuleCompress);
		Shader.SetGlobalFloat("_CapsuleRadius", 5f);
	}

	private void OnDisable()
	{
		if (capsuleDataBuffer != null)
		{
			capsuleDataBuffer.Release();
		}
	}

	private void OnDestroy()
	{
		if (capsuleDataBuffer != null)
		{
			capsuleDataBuffer.Release();
		}
	}
}
