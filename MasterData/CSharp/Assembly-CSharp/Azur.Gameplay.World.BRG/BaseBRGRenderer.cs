using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.World.BRG;

public class BaseBRGRenderer : MonoBehaviour
{
	public int prefabID;

	public int artPrefabID;

	private bool m_UsingBRG;

	protected int m_AOIObjID;

	private int m_AOIArtObjID;

	private bool m_HaveAddBRG;

	private Matrix4x4 m_Matrix;

	private Vector3 m_BaseLossyScale = Vector3.zero;

	private const float SCALE_DEVIATION_WARN = 0.01f;

	private const float SCALE_DEVIATION_FIX = 0.2f;

	private const float SCALE_GUARD_INTERVAL = 1f;

	private float m_ScaleGuardTimer;

	private bool m_ScaleGuardWarned;

	public bool Added => m_AOIObjID > 0;

	public bool ArtAdded => m_AOIArtObjID > 0;

	public bool HasArtPrefabId => artPrefabID != 0;

	public int AOIObjID => m_AOIObjID;

	public int AOIArtObjID => m_AOIArtObjID;

	private void OnDisable()
	{
		if (WorldSceneManager.BRGProvider != null)
		{
			RemoveAllBRG();
		}
	}

	private void SingleAddArtBRG()
	{
		if (m_UsingBRG && !ArtAdded && HasArtPrefabId)
		{
			m_AOIArtObjID = WorldSceneManager.BRGProvider.AddBRGRender(artPrefabID, m_Matrix, isBatchHandle: false);
		}
	}

	private void BatchAddArtBRG(ulong unitId)
	{
		if (m_UsingBRG && !ArtAdded && HasArtPrefabId)
		{
			m_AOIArtObjID = WorldSceneManager.BRGProvider.AddBRGRender(artPrefabID, m_Matrix, isBatchHandle: true);
			AzurWorld.breakableItemMgr.AddBatchAddBrgAoiId(unitId, m_AOIArtObjID, m_Matrix);
		}
	}

	private void SingleAddBrokenBRG()
	{
		if (m_UsingBRG && !Added)
		{
			m_AOIObjID = WorldSceneManager.BRGProvider.AddBRGRender(prefabID, m_Matrix, isBatchHandle: false);
		}
	}

	private void SingleRemoveArtBRG()
	{
		if (ArtAdded)
		{
			AzurWorld.breakableItemMgr?.AddBatchRemoveBrgAoiId(m_AOIArtObjID);
			m_AOIArtObjID = 0;
		}
	}

	private void SingleRemoveBrokenBRG()
	{
		if (Added)
		{
			AzurWorld.breakableItemMgr?.AddBatchRemoveBrgAoiId(m_AOIObjID);
			m_AOIObjID = 0;
		}
	}

	private void BatchRemoveArtBRG()
	{
		if (ArtAdded)
		{
			AzurWorld.breakableItemMgr.AddBatchRemoveBrgAoiId(m_AOIArtObjID);
			m_AOIArtObjID = 0;
		}
	}

	private void BatchRemoveBrokenBRG()
	{
		if (Added)
		{
			AzurWorld.breakableItemMgr.AddBatchRemoveBrgAoiId(m_AOIObjID);
			m_AOIObjID = 0;
		}
	}

	private void RemoveAllBRG()
	{
		SingleRemoveArtBRG();
		SingleRemoveBrokenBRG();
	}

	private void RefreshMatrix()
	{
		m_Matrix = Matrix4x4.TRS(transform.position, transform.rotation, GetSafeLossyScale());
	}

	private Vector3 GetSafeLossyScale()
	{
		Vector3 lossyScale = transform.lossyScale;
		if (lossyScale == Vector3.zero)
		{
			if (!(m_BaseLossyScale == Vector3.zero))
			{
				return m_BaseLossyScale;
			}
			return Vector3.one;
		}
		if (m_BaseLossyScale == Vector3.zero)
		{
			m_BaseLossyScale = lossyScale;
			return lossyScale;
		}
		float scaleDeviation = GetScaleDeviation(lossyScale, m_BaseLossyScale);
		if (scaleDeviation <= 0.01f)
		{
			m_ScaleGuardWarned = false;
			return lossyScale;
		}
		if (!m_ScaleGuardWarned)
		{
			m_ScaleGuardWarned = true;
		}
		if (!(scaleDeviation > 0.2f))
		{
			return lossyScale;
		}
		return m_BaseLossyScale;
	}

	private static float GetScaleDeviation(Vector3 current, Vector3 baseline)
	{
		float a = ((Mathf.Abs(baseline.x) > 0.0001f) ? (Mathf.Abs(current.x - baseline.x) / Mathf.Abs(baseline.x)) : Mathf.Abs(current.x));
		float a2 = ((Mathf.Abs(baseline.y) > 0.0001f) ? (Mathf.Abs(current.y - baseline.y) / Mathf.Abs(baseline.y)) : Mathf.Abs(current.y));
		float b = ((Mathf.Abs(baseline.z) > 0.0001f) ? (Mathf.Abs(current.z - baseline.z) / Mathf.Abs(baseline.z)) : Mathf.Abs(current.z));
		return Mathf.Max(a, Mathf.Max(a2, b));
	}

	public void TickScaleGuard()
	{
		if (m_BaseLossyScale == Vector3.zero || (!ArtAdded && !Added))
		{
			return;
		}
		m_ScaleGuardTimer += Time.deltaTime;
		if (m_ScaleGuardTimer < 1f)
		{
			return;
		}
		m_ScaleGuardTimer = 0f;
		Vector3 lossyScale = transform.lossyScale;
		if (((lossyScale == Vector3.zero) ? 0f : GetScaleDeviation(lossyScale, m_BaseLossyScale)) <= 0.01f)
		{
			m_ScaleGuardWarned = false;
			return;
		}
		if (!m_ScaleGuardWarned)
		{
			m_ScaleGuardWarned = true;
		}
		m_Matrix = Matrix4x4.TRS(transform.position, transform.rotation, m_BaseLossyScale);
		int curAoiObjID = GetCurAoiObjID();
		if (curAoiObjID > 0)
		{
			Singleton<BrgManager>.Get().UpdateAoiPos(curAoiObjID, m_Matrix);
		}
	}

	public int GetCurAoiObjID()
	{
		if (m_AOIArtObjID == 0)
		{
			return AOIObjID;
		}
		return m_AOIArtObjID;
	}

	public void UsingBRGRenderer(bool usingBrg, ulong unitId = 0uL, bool isLod0 = true)
	{
		m_UsingBRG = usingBrg;
		m_BaseLossyScale = Vector3.zero;
		m_ScaleGuardTimer = 0f;
		m_ScaleGuardWarned = false;
		RemoveAllBRG();
		RefreshMatrix();
		if (usingBrg & isLod0)
		{
			if (unitId != 0)
			{
				BatchAddArtBRG(unitId);
			}
			else
			{
				SingleAddArtBRG();
			}
		}
	}

	public void TrySingleAddBRGData()
	{
		SingleAddArtBRG();
	}

	public void TrySingleRemoveBRGData()
	{
		RemoveAllBRG();
	}

	public void TryBatchAddBRGFromVisibleControl(ulong unitId)
	{
		BatchAddArtBRG(unitId);
	}

	public void TryBatchRemoveBRGFromVisibleControl()
	{
		BatchRemoveArtBRG();
		BatchRemoveBrokenBRG();
	}

	public void TrySwitchBrokenBrg()
	{
		SingleAddBrokenBRG();
	}

	public void TrySingleRemoveArtBRGData()
	{
		SingleRemoveArtBRG();
	}

	public void OnSetBrgVisible(bool visible)
	{
		if (ArtAdded)
		{
			Singleton<BrgManager>.Get().SetAoiVisible(m_AOIArtObjID, visible);
		}
	}

	public void OnUpdateHomeBRG(bool isLast = false)
	{
		if (m_AOIArtObjID > 0)
		{
			RefreshMatrix();
			AzurWorld.HomeMgr.BRGModule.OnBatchUpdateBrgPos(m_AOIArtObjID, m_Matrix);
			if (isLast)
			{
				AzurWorld.HomeMgr.BRGModule.OnBatchUpdateBrgObjs();
			}
		}
	}

	public void OnHomeBatchAddBRG()
	{
		if (m_AOIArtObjID <= 0 && HasArtPrefabId)
		{
			RefreshMatrix();
			m_AOIArtObjID = WorldSceneManager.BRGProvider.AddBRGRender(artPrefabID, m_Matrix, isBatchHandle: true);
			AzurWorld.HomeMgr.BRGModule.OnBatchAddBrgId(m_AOIArtObjID, m_Matrix);
		}
	}

	public void OnHomeBatchRemoveBRG()
	{
		if (ArtAdded)
		{
			AzurWorld.HomeMgr.BRGModule.OnBatchRemoveBrgId(m_AOIArtObjID);
			m_AOIArtObjID = 0;
		}
	}

	public void OnHomeBatchAoiVisible(bool visible)
	{
		if (ArtAdded)
		{
			AzurWorld.HomeMgr.BRGModule.OnBatchSetBrgVisible(m_AOIArtObjID, visible);
		}
	}
}
