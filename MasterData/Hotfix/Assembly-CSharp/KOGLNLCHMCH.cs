using IWanna;
using IWanna.EditorMono;
using UnityEngine;

public static class KOGLNLCHMCH
{
	public static void MGAJJGDLMCO(Transform LGLAGJDIDFC, GridConfig OHOBGIGFMNL, float DPFPGBEJCDM = -1f)
	{
		if (!(LGLAGJDIDFC == null) && OHOBGIGFMNL != null)
		{
			if (DPFPGBEJCDM <= 0f)
			{
				DPFPGBEJCDM = OHOBGIGFMNL.CellSize;
			}
			Transform transform = LGLAGJDIDFC.Find("StageBoundsWalls");
			if (transform == null)
			{
				GameObject gameObject = new GameObject("StageBoundsWalls");
				gameObject.transform.SetParent(LGLAGJDIDFC, worldPositionStays: false);
				transform = gameObject.transform;
			}
			DJOLELDHLPL(transform);
			Vector3 bottomLeft = OHOBGIGFMNL.BottomLeft;
			transform.position = bottomLeft;
			float stageWidth = OHOBGIGFMNL.StageWidth;
			float stageHeight = OHOBGIGFMNL.StageHeight;
			float num = DPFPGBEJCDM;
			float num2 = num * 0.5f;
			float num3 = num;
			PEOBLPDIMMP(transform, "WallLeft", new Vector3(0f - num2, stageHeight * 0.5f, 0f), new Vector2(num, stageHeight + num3 * 2f), LOKMLJIFKIO: false);
			PEOBLPDIMMP(transform, "WallRight", new Vector3(stageWidth + num2, stageHeight * 0.5f, 0f), new Vector2(num, stageHeight + num3 * 2f), LOKMLJIFKIO: false);
			PEOBLPDIMMP(transform, "WallBottom", new Vector3(stageWidth * 0.5f, 0f - num2, 0f), new Vector2(stageWidth + num3 * 2f, num), LOKMLJIFKIO: true);
			PEOBLPDIMMP(transform, "WallTop", new Vector3(stageWidth * 0.5f, stageHeight + num2, 0f), new Vector2(stageWidth + num3 * 2f, num), LOKMLJIFKIO: false);
		}
	}

	public static void DCNCAFPMDFH(string DMLAAAJAFLL, Transform NMMILDIJDLE, bool KAKPGKPKHFL)
	{
		if (string.IsNullOrEmpty(DMLAAAJAFLL) || NMMILDIJDLE == null)
		{
			return;
		}
		string[] array = DMLAAAJAFLL.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			BackgroundMono.NECDOPLNAPI(array[i].Trim(), out var EKDKKKFPMMI, out var PLMGEHDBGHL, out var DICDPMKDPDN, out var FBLKFLFEGKO, out var AKLJBIAOCOD);
			if (EKDKKKFPMMI != 0)
			{
				GameObject gameObject = new GameObject($"Bg_{EKDKKKFPMMI}");
				gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
				gameObject.transform.localPosition = new Vector3(PLMGEHDBGHL, DICDPMKDPDN, 0f);
				gameObject.transform.localScale = new Vector3(FBLKFLFEGKO, AKLJBIAOCOD, 1f);
				BackgroundMono backgroundMono = gameObject.AddComponent<BackgroundMono>();
				backgroundMono.BgEnum = EKDKKKFPMMI;
				backgroundMono.LPGHBBNLIFA(KAKPGKPKHFL);
			}
		}
	}

	public static void DJOLELDHLPL(Transform NMMILDIJDLE)
	{
		if (!(NMMILDIJDLE == null))
		{
			for (int num = NMMILDIJDLE.childCount - 1; num >= 0; num--)
			{
				Object.DestroyImmediate(NMMILDIJDLE.GetChild(num).gameObject);
			}
		}
	}

	private static void PEOBLPDIMMP(Transform NMMILDIJDLE, string LOFOELMBDBM, Vector3 ANDDEMIPBPJ, Vector2 MICLJJNHJEA, bool LOKMLJIFKIO)
	{
		GameObject gameObject = new GameObject(LOFOELMBDBM);
		gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		gameObject.transform.localPosition = ANDDEMIPBPJ;
		gameObject.AddComponent<IWannaWallDamage>().EnableDamage = LOKMLJIFKIO;
		gameObject.AddComponent<BoxCollider2D>().size = MICLJJNHJEA;
	}

	public static PolygonCollider2D KPMEGKFMPAN(Transform LGLAGJDIDFC, GridConfig OHOBGIGFMNL)
	{
		if (LGLAGJDIDFC == null)
		{
			return null;
		}
		StageBoundsGizmo stageBoundsGizmo = LGLAGJDIDFC.GetComponentInChildren<StageBoundsGizmo>();
		if (stageBoundsGizmo == null)
		{
			GameObject gameObject = new GameObject("StageBoundsCollider");
			gameObject.transform.SetParent(LGLAGJDIDFC, worldPositionStays: false);
			stageBoundsGizmo = gameObject.AddComponent<StageBoundsGizmo>();
			gameObject.layer = LayerMask.NameToLayer("Camera");
		}
		PolygonCollider2D polygonCollider2D = stageBoundsGizmo.GetComponent<PolygonCollider2D>();
		if (polygonCollider2D == null)
		{
			polygonCollider2D = stageBoundsGizmo.gameObject.AddComponent<PolygonCollider2D>();
		}
		Vector3 bottomLeft = OHOBGIGFMNL.BottomLeft;
		polygonCollider2D.points = new Vector2[4]
		{
			Vector2.zero,
			new Vector2(OHOBGIGFMNL.StageWidth, 0f),
			new Vector2(OHOBGIGFMNL.StageWidth, OHOBGIGFMNL.StageHeight),
			new Vector2(0f, OHOBGIGFMNL.StageHeight)
		};
		polygonCollider2D.isTrigger = true;
		stageBoundsGizmo.transform.position = bottomLeft;
		MGAJJGDLMCO(LGLAGJDIDFC, OHOBGIGFMNL);
		return polygonCollider2D;
	}
}
