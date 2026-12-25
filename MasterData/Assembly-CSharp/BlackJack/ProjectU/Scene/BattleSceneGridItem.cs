using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneGridItem
{
	public readonly Grid2D m_gridPosition;

	private BattleGridGuidePath m_battleGridGuidePath;

	private BattleGridDangerRange m_battleGridDangerRange;

	private BattleGridEffect m_gridEffect;

	private BattleGridEffect m_aimGridEffect;

	private TextMesh m_textMesh;

	private Mesh m_mesh;

	public Transform Parent { get; private set; }

	public BattleGridGuidePath BattleGridGuidePath
	{
		get
		{
			if (m_battleGridGuidePath == null)
			{
				GameObject p = new GameObject(BattleGridDecal.Name);
				m_battleGridGuidePath = new BattleGridGuidePath(p);
				m_battleGridGuidePath.UpdateGridPosition(BattleGridDecal.Position);
				m_battleGridGuidePath.InitRendererComponent(BattleGridDecal.DecalMeshFilter.sharedMesh);
			}
			return m_battleGridGuidePath;
		}
	}

	public BattleGridDecal BattleGridDecal { get; private set; }

	public BattleGridAimRange BattleGridAimRange { get; private set; }

	public BattleGridDangerRange BattleGridDangerRange
	{
		get
		{
			if (m_battleGridDangerRange == null)
			{
				GameObject p = new GameObject(BattleGridDecal.Name);
				m_battleGridDangerRange = new BattleGridDangerRange(p);
				m_battleGridDangerRange.UpdateGridPosition(BattleGridDecal.Position);
				m_battleGridDangerRange.InitRendererComponent(BattleGridDecal.DecalMeshFilter.sharedMesh);
			}
			return m_battleGridDangerRange;
		}
	}

	public BattleSceneGridItem(Transform p1, Grid2D p2)
	{
		Parent = p1;
		m_gridPosition = p2;
	}

	public void ShowOrHidePositionText(bool p1)
	{
		if (m_textMesh == null)
		{
			string text = $"[{m_gridPosition.m_x},{m_gridPosition.m_y}]";
			GameObject gameObject = new GameObject("GridPosition_" + text);
			gameObject.transform.SetParent(Parent, worldPositionStays: false);
			gameObject.transform.position = new Vector3(m_gridPosition.m_x, 0f, m_gridPosition.m_y);
			gameObject.transform.eulerAngles = new Vector3(90f, 45f, 0f);
			m_textMesh = gameObject.AddComponent<TextMesh>();
			m_textMesh.characterSize = 0.2f;
			m_textMesh.anchor = TextAnchor.MiddleCenter;
			m_textMesh.alignment = TextAlignment.Center;
			m_textMesh.tabSize = 0f;
			m_textMesh.fontStyle = FontStyle.Bold;
			m_textMesh.color = Color.black;
			m_textMesh.text = text;
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			Material material = component.material;
			material.renderQueue = 3050;
			component.material = material;
		}
		m_textMesh.SetActiveSafely(p1);
	}

	public void ShowGuidePath(Color p1, ref Material p2)
	{
		BattleGridGuidePath.UpdateGridMaterial(p1, ref p2);
		BattleGridGuidePath.SetParent(Parent);
		BattleGridGuidePath.Show();
	}

	public void HideGuidePath()
	{
		if (m_battleGridGuidePath != null)
		{
			m_battleGridGuidePath.Hide();
		}
	}

	public void InitDecalGameObject(GameObject p1)
	{
		if (BattleGridDecal == null)
		{
			BattleGridDecal = new BattleGridDecal(p1);
			BattleGridDecal.SetParent(Parent);
			BattleGridDecal.UpdateGridPosition();
		}
	}

	public void ShowDecal(Color p1, ref Material p2, float p3 = 0f, bool p4 = false)
	{
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
			return;
		}
		BattleGridDecal.UpdateGirdVertexColor(p1);
		ShowDecal(ref p2, p3, p4);
	}

	public void UpdateGirdVertexColor(Color p1, ref Material p2)
	{
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
			return;
		}
		BattleGridDecal.DecalMeshRenderer.material = p2;
		BattleGridDecal.UpdateGirdVertexColor(p1);
		BattleGridDecal.Show();
	}

	public void ShowDecal(ref Material p1, float p2 = 0f, bool p3 = false)
	{
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
			return;
		}
		BattleGridDecal.DecalMeshRenderer.material = p1;
		BattleGridDecal.Show(p2, p3);
	}

	public void HideDecal(float p1 = 0f, bool p2 = false)
	{
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
		}
		else
		{
			BattleGridDecal.Hide(p1, p2);
		}
	}

	public void ShowOrHideAimRangeGridEffect(GameObject p1, string p2, bool p3, bool p4 = false, int p5 = 0)
	{
		if (p1 == null)
		{
			return;
		}
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
			return;
		}
		if (m_aimGridEffect == null)
		{
			if (!p3)
			{
				return;
			}
			m_aimGridEffect = new BattleGridEffect();
			m_aimGridEffect.InitializePosition(BattleGridDecal.Position);
		}
		m_aimGridEffect.InitializePrefab(p1, p2);
		m_aimGridEffect.Rotation = p5;
		if (p3)
		{
			m_aimGridEffect.Show(p2, CreateMesh(BattleGridDecal.DecalMeshFilter.mesh));
		}
		else
		{
			m_aimGridEffect.Hide(p2);
		}
		m_aimGridEffect.SetParent(Parent);
	}

	public void HideAllAimRangeGridEffect()
	{
		if (m_aimGridEffect != null)
		{
			m_aimGridEffect.HideAll();
		}
	}

	public void ShowAimRange(ref Material p1, Color p2)
	{
		GameObject p3 = new GameObject(BattleGridDecal.Name);
		BattleGridAimRange = new BattleGridAimRange(p3);
		Mesh p4 = CreateMesh(BattleGridDecal.DecalMeshFilter.mesh);
		BattleGridAimRange.UpdateGridMeshAndPosition(p4, BattleGridDecal.Position);
		BattleGridAimRange.UpdateGridMaterial(ref p1, p2);
		BattleGridAimRange.SetParent(Parent);
		BattleGridAimRange.Show();
	}

	public void HideAimRange()
	{
		if (BattleGridAimRange != null)
		{
			BattleGridAimRange.Hide();
		}
	}

	public void ShowDangerRange(ref Color p1, ref Material p2)
	{
		BattleGridDangerRange.UpdateGridMaterial(ref p1, ref p2);
		BattleGridDangerRange.SetParent(Parent);
		BattleGridDangerRange.Show();
	}

	public void HideDangerRange()
	{
		if (m_battleGridDangerRange != null)
		{
			m_battleGridDangerRange.Hide();
		}
	}

	public void ShowOrHideGridEffect(GameObject p1, string p2, bool p3, float p4 = 0f, bool p5 = false, int p6 = 0)
	{
		if (p1 == null)
		{
			return;
		}
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
			return;
		}
		if (m_gridEffect == null)
		{
			m_gridEffect = new BattleGridEffect();
			m_gridEffect.InitializePosition(BattleGridDecal.Position);
		}
		m_gridEffect.InitializePrefab(p1, p2);
		m_gridEffect.Rotation = p6;
		if (p3)
		{
			m_gridEffect.Show(p2, CreateMesh(BattleGridDecal.DecalMeshFilter.mesh), p4);
		}
		else
		{
			m_gridEffect.Hide(p2);
		}
		m_gridEffect.SetParent(Parent);
	}

	public void HideAllGridEffect()
	{
		if (m_gridEffect != null)
		{
			m_gridEffect.HideAll();
		}
	}

	private Mesh CreateMesh(Mesh p1)
	{
		if (m_mesh == null)
		{
			m_mesh = new Mesh
			{
				vertices = p1.vertices,
				triangles = p1.triangles,
				normals = p1.normals,
				uv = p1.uv
			};
		}
		return m_mesh;
	}

	public void Dispose()
	{
		if (m_gridEffect != null)
		{
			m_gridEffect.Dispose();
			m_gridEffect = null;
		}
		if (BattleGridDecal != null)
		{
			BattleGridDecal.Dispose();
			BattleGridDecal = null;
		}
		if (m_battleGridGuidePath != null)
		{
			m_battleGridGuidePath.Dispose();
			m_battleGridGuidePath = null;
		}
		if (m_battleGridDangerRange != null)
		{
			m_battleGridDangerRange.Dispose();
			m_battleGridDangerRange = null;
		}
		if (m_textMesh != null)
		{
			Object.Destroy(m_textMesh.gameObject);
		}
		m_mesh = null;
	}
}
