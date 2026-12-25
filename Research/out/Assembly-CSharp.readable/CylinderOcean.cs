using System;
using UnityEngine;

[ExecuteAlways]
public class CylinderOcean : MonoBehaviour
{
	public float m_radius;

	public float m_height;

	public Material m_surfaceMaterial;

	public Material m_borderMaterial;

	public RTRecord m_waveFrameRecord;

	public int m_frameFrom;

	public int m_frameTo;

	public float m_time;

	public int m_blendFrameCount = 10;

	public float m_waveScale = 1f;

	private OceanMeshData m_meshData;

	private readonly RTRecordFrame m_playingFrame = new RTRecordFrame();

	private readonly RTRecordFrame m_blendingFrame = new RTRecordFrame();

	private void Update()
	{
		if (m_meshData == null || Math.Abs(m_meshData.m_radius - m_radius) > float.Epsilon || Math.Abs(m_meshData.m_borderHeight - m_height) > float.Epsilon)
		{
			m_meshData = new OceanMeshData();
			m_meshData.Init(m_radius, m_height);
		}
		int num = m_frameTo - m_frameFrom;
		m_time += Time.deltaTime;
		if (m_time < 0f)
		{
			m_time += 0.2f * (float)(num - 1) - (float)m_blendFrameCount * 0.2f;
		}
		m_time %= 0.2f * (float)(num - 1) - (float)m_blendFrameCount * 0.2f;
		float num2 = m_time / 0.2f;
		int num3 = Mathf.FloorToInt(num2) + m_frameFrom;
		float t = num2 - (float)num3 + (float)m_frameFrom;
		for (int i = 0; i < m_playingFrame.m_displacementMatrix.Length; i++)
		{
			m_playingFrame.m_displacementMatrix[i] = Vector3.Lerp(m_waveFrameRecord.m_frames.get_Item(num3).m_displacementMatrix[i], m_waveFrameRecord.m_frames.get_Item(num3 + 1).m_displacementMatrix[i], t);
			m_playingFrame.m_foamMatrix[i] = Vector2.Lerp(m_waveFrameRecord.m_frames.get_Item(num3).m_foamMatrix[i], m_waveFrameRecord.m_frames.get_Item(num3 + 1).m_foamMatrix[i], t);
			if (num3 - m_frameFrom < m_blendFrameCount)
			{
				m_blendingFrame.m_displacementMatrix[i] = Vector3.Lerp(m_waveFrameRecord.m_frames.get_Item(num3 + num - m_blendFrameCount - 1).m_displacementMatrix[i], m_waveFrameRecord.m_frames.get_Item(num3 + num - m_blendFrameCount).m_displacementMatrix[i], t);
				m_blendingFrame.m_foamMatrix[i] = Vector2.Lerp(m_waveFrameRecord.m_frames.get_Item(num3 + num - m_blendFrameCount - 1).m_foamMatrix[i], m_waveFrameRecord.m_frames.get_Item(num3 + num - m_blendFrameCount).m_foamMatrix[i], t);
				float t2 = m_time / ((float)m_blendFrameCount * 0.2f);
				m_playingFrame.m_displacementMatrix[i] = Vector3.Lerp(m_blendingFrame.m_displacementMatrix[i], m_playingFrame.m_displacementMatrix[i], t2);
				m_playingFrame.m_foamMatrix[i] = Vector2.Lerp(m_blendingFrame.m_foamMatrix[i], m_playingFrame.m_foamMatrix[i], t2);
			}
		}
		m_meshData.m_waveFrame = m_playingFrame;
		m_meshData.UpdateMesh(m_waveScale);
		Graphics.DrawMesh(m_meshData.GetSurfaceMesh(), transform.position, transform.rotation, m_surfaceMaterial, 0);
		Graphics.DrawMesh(m_meshData.GetBorderMesh(), transform.position, transform.rotation, m_borderMaterial, 0);
	}
}
