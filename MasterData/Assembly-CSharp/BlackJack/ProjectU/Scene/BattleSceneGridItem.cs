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
				GameObject gameObject = new GameObject(BattleGridDecal.Name);
				m_battleGridGuidePath = new BattleGridGuidePath(gameObject);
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
				GameObject gameObject = new GameObject(BattleGridDecal.Name);
				m_battleGridDangerRange = new BattleGridDangerRange(gameObject);
				m_battleGridDangerRange.UpdateGridPosition(BattleGridDecal.Position);
				m_battleGridDangerRange.InitRendererComponent(BattleGridDecal.DecalMeshFilter.sharedMesh);
			}
			return m_battleGridDangerRange;
		}
	}

	public BattleSceneGridItem(Transform _1, Grid2D _1)
	{
		Parent = _1;
		m_gridPosition = _1;
	}

	public void ShowOrHidePositionText(bool _1)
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
		m_textMesh.SetActiveSafely(_1);
	}

	public void ShowGuidePath(Color _1, ref Material _1)
	{
		BattleGridGuidePath.UpdateGridMaterial(_1, ref _1);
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

	public void InitDecalGameObject(GameObject _1)
	{
		if (BattleGridDecal == null)
		{
			BattleGridDecal = new BattleGridDecal(_1);
			BattleGridDecal.SetParent(Parent);
			BattleGridDecal.UpdateGridPosition();
		}
	}

	public void ShowDecal(Color _1, ref Material _1, float _1 = 0f, bool _1 = false)
	{
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
			return;
		}
		BattleGridDecal.UpdateGirdVertexColor(_1);
		ShowDecal(ref _1, _1, _1);
	}

	public void UpdateGirdVertexColor(Color _1, ref Material _1)
	{
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
			return;
		}
		BattleGridDecal.DecalMeshRenderer.material = _1;
		BattleGridDecal.UpdateGirdVertexColor(_1);
		BattleGridDecal.Show();
	}

	public void ShowDecal(ref Material _1, float _1 = 0f, bool _1 = false)
	{
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
			return;
		}
		BattleGridDecal.DecalMeshRenderer.material = _1;
		BattleGridDecal.Show(_1, _1);
	}

	public void HideDecal(float _1 = 0f, bool _1 = false)
	{
		if (BattleGridDecal == null)
		{
			Debug.LogError($"Decal尚未初始化：{m_gridPosition}");
		}
		else
		{
			BattleGridDecal.Hide(_1, _1);
		}
	}

	public void ShowOrHideAimRangeGridEffect(GameObject _1, string _1, bool _1, bool _1 = false, int _1 = 0)
	{
		if (_1 == null)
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
			if (!_1)
			{
				return;
			}
			m_aimGridEffect = new BattleGridEffect();
			m_aimGridEffect.InitializePosition(BattleGridDecal.Position);
		}
		m_aimGridEffect.InitializePrefab(_1, _1);
		m_aimGridEffect.Rotation = _1;
		if (_1)
		{
			m_aimGridEffect.Show(_1, CreateMesh(BattleGridDecal.DecalMeshFilter.mesh));
		}
		else
		{
			m_aimGridEffect.Hide(_1);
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

	public void ShowAimRange(ref Material _1, Color _1)
	{
		GameObject gameObject = new GameObject(BattleGridDecal.Name);
		BattleGridAimRange = new BattleGridAimRange(gameObject);
		Mesh mesh = CreateMesh(BattleGridDecal.DecalMeshFilter.mesh);
		BattleGridAimRange.UpdateGridMeshAndPosition(mesh, BattleGridDecal.Position);
		BattleGridAimRange.UpdateGridMaterial(ref _1, _1);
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

	public void ShowDangerRange(ref Color _1, ref Material _1)
	{
		BattleGridDangerRange.UpdateGridMaterial(ref _1, ref _1);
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

	public void ShowOrHideGridEffect(GameObject _1, string _1, bool _1, float _1 = 0f, bool _1 = false, int _1 = 0)
	{
		if (_1 == null)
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
		m_gridEffect.InitializePrefab(_1, _1);
		m_gridEffect.Rotation = _1;
		if (_1)
		{
			m_gridEffect.Show(_1, CreateMesh(BattleGridDecal.DecalMeshFilter.mesh), _1);
		}
		else
		{
			m_gridEffect.Hide(_1);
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

	private Mesh CreateMesh(Mesh _1)
	{
		if (m_mesh == null)
		{
			m_mesh = new Mesh
			{
				vertices = _1.vertices,
				triangles = _1.triangles,
				normals = _1.normals,
				uv = _1.uv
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
