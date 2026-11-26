using Azur.Gameplay.Core.Asset;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Home.Crop;

public class HomeFarmLandSelectGrid
{
	public enum Status
	{
		CanPlant,
		Forbid
	}

	private const string PrefabPath = "Program/Home/pre_home_crop_highlight.prefab";

	private Transform m_trans;

	private RectTransform m_canvasRectTrans;

	private LImage m_canImg;

	public void Init()
	{
		InitPrefab();
	}

	public void Dispose()
	{
		DisposePrefab();
	}

	private void InitPrefab()
	{
		m_trans = PrefabManager.Instance.defaultLoader.Spawn("Program/Home/pre_home_crop_highlight.prefab").transform;
		m_trans.SetParent(AzurWorld.HomeMgr.BuildNode);
		m_trans.Reset();
		m_canvasRectTrans = m_trans.FindInChildren("Canvas", includeHidden: true).GetComponent<RectTransform>();
		m_canImg = m_trans.FindInChildren("can", includeHidden: true).GetComponent<LImage>();
		SetIsActive(isActive: false);
	}

	private void DisposePrefab()
	{
		Object.DestroyImmediate(m_trans.gameObject);
		m_trans = null;
		m_canvasRectTrans = null;
		m_canImg = null;
	}

	public void SetIsActive(bool isActive)
	{
		m_trans.ActiveTrans(isActive);
	}

	public void SetPosAndSize(Vector3 centerPointPos, int width, int height)
	{
		m_trans.position = centerPointPos;
		m_canvasRectTrans.sizeDelta = new Vector2(width, height);
	}

	public void SetStatus(Status status)
	{
		m_canImg.color = ((status == Status.CanPlant) ? Color.green : Color.white);
	}
}
