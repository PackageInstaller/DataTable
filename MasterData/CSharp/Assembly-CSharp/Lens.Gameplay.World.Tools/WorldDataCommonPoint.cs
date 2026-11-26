using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.EditorTool.Config;
using Azur.Gameplay.STP;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class WorldDataCommonPoint : WorldDataObject
{
	[Serializable]
	public struct EmpTempData
	{
		public int weight;

		public string empTemplatePath;
	}

	[HideInInspector]
	public EWorldCommonPoint pointType;

	[HideInInspector]
	public Color color = Color.red;

	[HideInInspector]
	private float radius = 1f;

	[HideInInspector]
	public bool isShowOdin;

	private STPEditorData m_STPEditorData;

	private STPAsset m_STPAsset;

	private WorldEmpCsv m_EmpCsv;

	public List<EmpTempData> EmpTempList = new List<EmpTempData>();

	public STPAsset STPAsset => m_STPAsset;

	public STPEditorData STPEditorData => m_STPEditorData;

	public WorldEmpCsv GetEMPCVS => m_EmpCsv;

	protected void OnDrawGizmos()
	{
		Gizmos.color = color;
		Vector3 size = new Vector3(0.2f, 10f, 0.2f);
		Vector3 center = new Vector3(transform.position.x, transform.position.y + 5f, transform.position.z);
		if (pointType == EWorldCommonPoint.STP)
		{
			Gizmos.color = new Color(1f, 105f / 255f, 180f / 255f);
			radius = 0.4f;
			size = new Vector3(0.2f, 3f, 0.2f);
			center = new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z);
		}
		Gizmos.DrawCube(center, size);
		Gizmos.DrawSphere(transform.position, radius);
	}

	public void OnBeforeSTPSerialize()
	{
	}

	public void OnAfterSTPDeserialize()
	{
	}

	public void OnAfterSTPCreate()
	{
	}

	public void LoadSTPAsset()
	{
	}

	public void SaveSTPAsset()
	{
	}

	public void SetEmpCVS(WorldEmpCsv csv)
	{
		m_EmpCsv = csv;
		ParseEmpTempList();
	}

	private void ParseEmpTempList()
	{
		if (string.IsNullOrEmpty(GetEMPCVS.actionTempList))
		{
			return;
		}
		List<List<string>> retList = AzurCollectionPool<List<List<string>>, List<string>>.Get();
		GetEMPCVS.actionTempList.ToListList(ref retList);
		if (retList.Count == 0)
		{
			retList.Clear();
			AzurCollectionPool<List<List<string>>, List<string>>.Release(retList);
			return;
		}
		for (int i = 0; i < retList.Count; i++)
		{
			if (retList.get_Item(i).Count >= 2 && int.TryParse(retList.get_Item(i).get_Item(0), out var result) && !string.IsNullOrEmpty(retList.get_Item(i).get_Item(1)))
			{
				EmpTempData item = new EmpTempData
				{
					weight = result,
					empTemplatePath = retList.get_Item(i).get_Item(1)
				};
				EmpTempList.Add(item);
			}
		}
	}

	public void OnBeforeEMPSerialize()
	{
	}

	public void OnAfterEMPDeserialize(int probability, int cdTime)
	{
	}

	public void OnAfterEMPCreate()
	{
	}

	public void LoadEMPAsset(int probability, int cdTime)
	{
	}

	public void SaveEMPAsset()
	{
	}
}
