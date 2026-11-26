using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

public class KiBoPosPathMono : MonoBehaviour
{
	[SerializeField]
	private KiBoFieldMono blueField;

	[SerializeField]
	private KiBoFieldMono redField;

	[SerializeField]
	private KiBoFieldMono neutralField;

	[SerializeField]
	public List<KiBoFieldMono> blockFields = new List<KiBoFieldMono>();

	[SerializeField]
	private KiBoFieldMono m_BornBlock;

	[SerializeField]
	public List<Vector3> borthPosList = new List<Vector3>();

	public Transform blueBase;

	public Transform redBase;

	public List<Vector3> blueTurretsList = new List<Vector3>();

	public List<Vector3> redTurretsList = new List<Vector3>();

	public KiBoSimpleTerrainMono kiboSimpleTerrain;

	public KiBoFieldMono bornBlock => m_BornBlock;

	public float selfLength => blueField.areaPad.localScale.y;

	public float enemyLength => redField.areaPad.localScale.y;

	public float neutralLength
	{
		get
		{
			if (null == neutralField || null == neutralField.areaPad)
			{
				return 0f;
			}
			return neutralField.areaPad.localScale.y;
		}
	}

	public List<Vector3> selfCampVerticesList => blueField.verticesList;

	public List<Vector3> enemyCampVerticesList => redField.verticesList;

	public List<Vector3> neutralCampVerticesList
	{
		get
		{
			if (null == neutralField)
			{
				return null;
			}
			return neutralField.verticesList;
		}
	}

	public Vector3 selfCampAreaPos => blueField.transform.position;

	public Vector3 enemyCampAreaPos => redField.transform.position;

	public Vector3 neutralCampAreaPos
	{
		get
		{
			if (null == neutralField)
			{
				return Vector3.zero;
			}
			return neutralField.transform.position;
		}
	}
}
