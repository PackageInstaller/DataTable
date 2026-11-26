using System;
using System.IO;
using Azur.Gameplay.Log;
using Pathfinding.RVO;
using Unity.Mathematics;
using UnityEngine;

namespace ASkyStreamLoad;

public class NavObstacleDataReader
{
	private BinaryReader m_ObstacleStreamReader;

	private BinaryReader m_OffsetStreamReader;

	private int m_Version;

	private int m_TileXCount;

	private int m_TileZCount;

	private float m_TileSizeX;

	private float m_TileSizeZ;

	private int m_OffsetMinX;

	private int m_OffsetMinZ;

	private int m_OffsetCountX;

	private int m_OffsetCountZ;

	public int TileXCount => m_TileXCount;

	public int TileZCount => m_TileZCount;

	public void Init(BlockMeta blockMeta, string sceneName, uint graphIndex, string areaName = null)
	{
		Dispose();
		string obstacleFilePath = NavFileHelper.GetObstacleFilePath(sceneName, graphIndex, areaName);
		string obstacleOffsetFilePath = NavFileHelper.GetObstacleOffsetFilePath(sceneName, graphIndex, areaName);
		if (obstacleFilePath == null || obstacleOffsetFilePath == null || !File.Exists(obstacleFilePath) || !File.Exists(obstacleOffsetFilePath))
		{
			return;
		}
		try
		{
			m_ObstacleStreamReader = new BinaryReader(File.OpenRead(obstacleFilePath));
			m_OffsetStreamReader = new BinaryReader(File.OpenRead(obstacleOffsetFilePath));
			m_Version = m_ObstacleStreamReader.ReadInt32();
			m_TileXCount = m_ObstacleStreamReader.ReadInt32();
			m_TileZCount = m_ObstacleStreamReader.ReadInt32();
			m_TileSizeX = m_ObstacleStreamReader.ReadSingle();
			m_TileSizeZ = m_ObstacleStreamReader.ReadSingle();
			m_OffsetMinX = m_OffsetStreamReader.ReadInt32();
			m_OffsetMinZ = m_OffsetStreamReader.ReadInt32();
			m_OffsetCountX = m_OffsetStreamReader.ReadInt32();
			m_OffsetCountZ = m_OffsetStreamReader.ReadInt32();
		}
		catch (Exception ex)
		{
			MJLog.LogError("NavObstacleDataReader: failed to init: {0}", ex.Message);
			Dispose();
		}
	}

	public void Dispose()
	{
		m_ObstacleStreamReader?.Dispose();
		m_OffsetStreamReader?.Dispose();
		m_ObstacleStreamReader = null;
		m_OffsetStreamReader = null;
	}

	public BakedTileObstacle Read(int tileX, int tileZ)
	{
		if (m_ObstacleStreamReader == null || m_OffsetStreamReader == null)
		{
			return null;
		}
		if (tileX < m_OffsetMinX || tileX >= m_OffsetMinX + m_OffsetCountX || tileZ < m_OffsetMinZ || tileZ >= m_OffsetMinZ + m_OffsetCountZ)
		{
			return null;
		}
		try
		{
			int num = tileX - m_OffsetMinX + (tileZ - m_OffsetMinZ) * m_OffsetCountX;
			m_OffsetStreamReader.BaseStream.Seek(num * 16 + 16, SeekOrigin.Begin);
			long offset = m_OffsetStreamReader.ReadInt64();
			if (m_OffsetStreamReader.ReadInt64() <= 0)
			{
				return null;
			}
			m_ObstacleStreamReader.BaseStream.Seek(offset, SeekOrigin.Begin);
			int num2 = m_ObstacleStreamReader.ReadInt32();
			RVOObstacleCache.ObstacleSegment[] array = new RVOObstacleCache.ObstacleSegment[num2];
			for (int i = 0; i < num2; i++)
			{
				array[i] = new RVOObstacleCache.ObstacleSegment
				{
					vertex1 = new float3(m_ObstacleStreamReader.ReadSingle(), m_ObstacleStreamReader.ReadSingle(), m_ObstacleStreamReader.ReadSingle()),
					vertex2 = new float3(m_ObstacleStreamReader.ReadSingle(), m_ObstacleStreamReader.ReadSingle(), m_ObstacleStreamReader.ReadSingle()),
					vertex1LinkId = m_ObstacleStreamReader.ReadInt32(),
					vertex2LinkId = m_ObstacleStreamReader.ReadInt32()
				};
			}
			float3 float5 = new float3(m_ObstacleStreamReader.ReadSingle(), m_ObstacleStreamReader.ReadSingle(), m_ObstacleStreamReader.ReadSingle());
			float3 float6 = new float3(m_ObstacleStreamReader.ReadSingle(), m_ObstacleStreamReader.ReadSingle(), m_ObstacleStreamReader.ReadSingle());
			Bounds tileBounds = default;
			tileBounds.SetMinMax(float5, float6);
			return new BakedTileObstacle
			{
				segments = array,
				tileBounds = tileBounds,
				tileX = tileX,
				tileZ = tileZ
			};
		}
		catch (Exception ex)
		{
			MJLog.LogError("NavObstacleDataReader: failed to read tile ({0},{1}): {2}", tileX, tileZ, ex.Message);
			return null;
		}
	}
}
