using System;
using UnityEngine;

[KLHOELNDKEP]
public class EditorDarkZoneMapHelperGizmos : MonoBehaviour
{
	private const bool BAPOAFKNMNO = false;

	[KLHOELNDKEP]
	public bool drawHighLand;

	[KLHOELNDKEP]
	public EditorGizmosSetting highLandSetting;

	[KLHOELNDKEP]
	public bool drawWalk;

	[KLHOELNDKEP]
	public Color walkableColor = Color.green;

	[KLHOELNDKEP]
	public Color unWalkableColor = Color.red;

	[KLHOELNDKEP]
	public bool drawSightFlag;

	[KLHOELNDKEP]
	public Color sightFlagLowColor = Color.yellow;

	[KLHOELNDKEP]
	[Range(0.1f, 1f)]
	public float sightFlagLowSizeScale = 0.3f;

	[Range(0f, 20f)]
	[KLHOELNDKEP]
	public float sightFlagLowGizmosSizeY;

	[KLHOELNDKEP]
	public Color sightFlagHighColor = Color.red;

	[Range(0.1f, 1f)]
	[KLHOELNDKEP]
	public float sightFlagHighSizeScale = 0.4f;

	[Range(0f, 20f)]
	[KLHOELNDKEP]
	public float sightFlagHighGizmosSizeY;

	[KLHOELNDKEP]
	public Color fullSightColor = Color.magenta;

	[Range(0.1f, 1f)]
	[KLHOELNDKEP]
	public float fullSightSizeScale = 0.4f;

	[KLHOELNDKEP]
	[Range(0f, 20f)]
	public float fullSightGizmosSizeY;

	[KLHOELNDKEP]
	public enGizmosDrawPBResult drawPbResult = enGizmosDrawPBResult.DzEditorMap;

	[KLHOELNDKEP]
	public enGizmosArea drawArea;

	[KLHOELNDKEP]
	public enGizmosDataType drawDataType = enGizmosDataType.PB;

	[KLHOELNDKEP]
	public bool drawCoverable;

	[KLHOELNDKEP]
	public enGizmosDrawStyle drawCoverableStyle = enGizmosDrawStyle.Surface;

	[Range(0.1f, 1f)]
	[KLHOELNDKEP]
	public float coverableSizeScale = 0.8f;

	[KLHOELNDKEP]
	public Color coverableColor = Color.cyan;

	[KLHOELNDKEP]
	[Range(0f, 20f)]
	public float coverableGizmosSizeY;

	[KLHOELNDKEP]
	public bool drawCoverableDirect;

	[KLHOELNDKEP]
	public enGizmosDrawStyle drawCoverableDirectStyle = enGizmosDrawStyle.Surface;

	[Range(0.1f, 1f)]
	[KLHOELNDKEP]
	public float coverableDirectSizeScale = 0.8f;

	[KLHOELNDKEP]
	public Color coverableDirectColor = Color.cyan;

	[KLHOELNDKEP]
	public Color coverableDirectRayColor = Color.white;

	[Range(0f, 20f)]
	[KLHOELNDKEP]
	public float coverableDirectGizmosSizeY;

	[KLHOELNDKEP]
	public bool drawLocalGrid;

	[KLHOELNDKEP]
	public Vector3Int localGridIndex = Vector3Int.zero;

	[KLHOELNDKEP]
	public enGizmosDrawStyle drawLocalGridStyle = enGizmosDrawStyle.Surface;

	[Range(0f, 20f)]
	[KLHOELNDKEP]
	public float localGridGizmosSizeY;

	[KLHOELNDKEP]
	public Color localGridColor = Color.white;

	[KLHOELNDKEP]
	public bool drawDynamicDoor;

	[KLHOELNDKEP]
	public enGizmosDrawStyle drawDynamicDoorStyle = enGizmosDrawStyle.Surface;

	[KLHOELNDKEP]
	public Color dynamicDoorOuterShapeColor = Color.gray;

	[KLHOELNDKEP]
	public Color dynamicDoorShapeColor = Color.red;

	[Range(0f, 20f)]
	[KLHOELNDKEP]
	public float dynamicDoorGizmosSizeY;

	[Range(-1f, 255f)]
	[KLHOELNDKEP]
	public int dynamicDoorGizmosIndex = -1;

	[KLHOELNDKEP]
	public bool drawDynamicElementGrid;

	[KLHOELNDKEP]
	public enGizmosDrawStyle drawDynamicElementGridStyle = enGizmosDrawStyle.Surface;

	[KLHOELNDKEP]
	public Color dynamicElementGridOuterShapeColor = Color.gray;

	[KLHOELNDKEP]
	public Color dynamicElementGridShapeColor = Color.red;

	[KLHOELNDKEP]
	public enGizmosDynamicShapeDirect dynamicElementGridDirect;

	[Range(0f, 20f)]
	[KLHOELNDKEP]
	public float dynamicElementGridGizmosSizeY;

	[KLHOELNDKEP]
	[Range(-1f, 255f)]
	public int dynamicElementGridGizmosIndex = -1;

	[KLHOELNDKEP]
	public bool drawDynamicBlock;

	[KLHOELNDKEP]
	public Space drawDynamicBlockSpace;

	[KLHOELNDKEP]
	public enGizmosDrawStyle drawDynamicBlockStyle = enGizmosDrawStyle.Surface;

	[KLHOELNDKEP]
	public Color dynamicBlockOuterShapeColor = Color.gray;

	[KLHOELNDKEP]
	public Color dynamicBlockShapeColor = Color.red;

	[KLHOELNDKEP]
	public enGizmosDynamicShapeDirect dynamicBlockDirect;

	[KLHOELNDKEP]
	[Range(0f, 20f)]
	public float dynamicBlockGizmosSizeY;

	[KLHOELNDKEP]
	[Range(0.1f, 1f)]
	public float dynamicBlockSizeScale = 0.8f;

	[KLHOELNDKEP]
	[Range(-1f, 255f)]
	public int dynamicBlockGizmosIndex = -1;

	[KLHOELNDKEP]
	public bool drawDynamicCoverable;

	[KLHOELNDKEP]
	public enGizmosDrawStyle drawDynamicCoverableStyle = enGizmosDrawStyle.Surface;

	[KLHOELNDKEP]
	public Color dynamicCoverableOuterShapeColor = Color.gray;

	[KLHOELNDKEP]
	public Color dynamicCoverableShapeColor = Color.red;

	[Range(0.1f, 1f)]
	[KLHOELNDKEP]
	public float dynamicCoverableSizeScale = 0.8f;

	[KLHOELNDKEP]
	[Range(0f, 20f)]
	public float dynamicCoverableGizmosSizeY;

	[Range(-1f, 255f)]
	[KLHOELNDKEP]
	public int dynamicCoverableGizmosIndex = -1;

	[KLHOELNDKEP]
	public bool drawDynamicCoverableDirect;

	[KLHOELNDKEP]
	public enGizmosDrawStyle drawDynamicCoverableDirectStyle = enGizmosDrawStyle.Surface;

	[KLHOELNDKEP]
	public Color dynamicCoverableDirectOuterShapeColor = Color.cyan;

	[KLHOELNDKEP]
	public Color dynamicCoverableDirectShapeColor = Color.cyan;

	[KLHOELNDKEP]
	public enGizmosDynamicShapeDirect dynamicCoverableDirect;

	[Range(0.1f, 1f)]
	[KLHOELNDKEP]
	public float dynamicCoverableDirectSizeScale = 0.6f;

	[Range(0f, 20f)]
	[KLHOELNDKEP]
	public float dynamicCoverableDirectGizmosSizeY;

	[KLHOELNDKEP]
	public bool drawDynamicSightFlag;

	[KLHOELNDKEP]
	public Color dynamicSightFlagLowColor = Color.yellow;

	[KLHOELNDKEP]
	[Range(0.1f, 1f)]
	public float dynamicSightFlagLowSizeScale = 0.3f;

	[KLHOELNDKEP]
	[Range(0f, 20f)]
	public float dynamicSightFlagLowGizmosSizeY;

	[KLHOELNDKEP]
	public Color dynamicSightFlagHighColor = Color.red;

	[KLHOELNDKEP]
	[Range(0.1f, 1f)]
	public float dynamicSightFlagHighSizeScale = 0.4f;

	[KLHOELNDKEP]
	[Range(0f, 20f)]
	public float dynamicSightFlagHighGizmosSizeY;

	[KLHOELNDKEP]
	public Color dynamicFullSightColor = Color.magenta;

	[Range(0.1f, 1f)]
	[KLHOELNDKEP]
	public float dynamicFullSightSizeScale = 0.4f;

	[Range(0f, 20f)]
	[KLHOELNDKEP]
	public float dynamicFullSightGizmosSizeY;

	[KLHOELNDKEP]
	public bool drawDynamicGrass;

	[Range(0f, 255f)]
	[KLHOELNDKEP]
	public int drawDynamicGrassPbDataIndex;

	[JDIMOFDFJIA]
	[KLHOELNDKEP]
	public uint drawDynamicGrassPbDataId;

	[KLHOELNDKEP]
	public enGizmosDrawStyle drawDynamicGrassStyle = enGizmosDrawStyle.Surface;

	[KLHOELNDKEP]
	public Color dynamicGrassOuterShapeColor = Color.gray;

	[KLHOELNDKEP]
	public Color dynamicGrassShapeColor = Color.green;

	[Range(0.1f, 1f)]
	[KLHOELNDKEP]
	public float dynamicGrassSizeScale = 0.8f;

	[Range(0f, 20f)]
	[KLHOELNDKEP]
	public float dynamicGrassGizmosSizeY;

	[Range(-1f, 255f)]
	[KLHOELNDKEP]
	public int dynamicGrassGizmosIndex = -1;

	private const string MMDBNDNNOMP = "大格子边阻挡和中心占用";

	[KLHOELNDKEP]
	public bool drawBigGridEdgeAndCenterBlock;

	[KLHOELNDKEP]
	public Color BigGridEdgeAndCenterBlockColor = Color.red;

	[KLHOELNDKEP]
	public event Action<EditorDarkZoneMapHelperGizmos> GJMGNHOIKPJ;

	[KLHOELNDKEP]
	public event Action<EditorDarkZoneMapHelperGizmos> FDNOJGBPIIE;

	[KLHOELNDKEP]
	private void OnGUI()
	{
		FDNOJGBPIIE?.Invoke(this);
	}

	[KLHOELNDKEP]
	public Vector3 PCOFGDIFDDN(Vector3 KCEELEJFJME, float OHCLPPIHFBE)
	{
		float num = Mathf.Max(KCEELEJFJME.x, KCEELEJFJME.z);
		float num2 = Mathf.Clamp01(1f - OHCLPPIHFBE);
		return Vector3.up * num2 * num * 0.1f;
	}

	[KLHOELNDKEP]
	private void OnDrawGizmos()
	{
		GJMGNHOIKPJ?.Invoke(this);
	}
}
