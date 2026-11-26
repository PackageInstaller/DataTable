using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.UI.Map;

public class MapStreamPainter : MapPainter
{
	public Vector2 middle;

	private const string PATH_CONTAINER = "Program/Map/pre_mapContainer.prefab";

	private Transform paintNode;

	private GameObject paintNodeGo;

	private BigMapLoader2D mapLoader2D;

	public MapStreamPainter(MapBuilder data)
		: base(data)
	{
		middle = data.m_mapBuilderData.imgSize / 2f;
	}

	public override void Paint(Transform container)
	{
		GameObject gameObject = PrefabManager.Instance.Instantiate("Program/Map/pre_mapContainer.prefab", EAssetOperationModule.UI);
		paintNode = gameObject.transform;
		paintNodeGo = gameObject;
		if ((bool)container)
		{
			paintNode.SetParent(container);
		}
		paintNode.localPosition = Vector3.zero;
		paintNode.localEulerAngles = Vector3.zero;
		paintNode.localScale = Vector3.one;
		paintNode.SetAsFirstSibling();
		mapLoader2D = paintNodeGo.AddComponent<BigMapLoader2D>();
		Vector2 rowAndColumn = TDWorldAreaTable.GetRowAndColumn(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(m_mapData.m_areaId));
		container.GetComponent<RectTransform>().sizeDelta = m_mapData.imgSize;
		paintNode.GetComponent<RectTransform>().sizeDelta = m_mapData.imgSize;
		Vector2 imgSize = new Vector2(middle.x, middle.y);
		mapLoader2D.Init(rowAndColumn, 1, m_mapData.m_areaId, imgSize);
	}

	public override void RemovePaint()
	{
		if (paintNodeGo != null)
		{
			Object.Destroy(paintNodeGo);
			paintNodeGo = null;
		}
	}

	public override void SetTargetTrans(Transform targetTrans)
	{
		if (!(mapLoader2D == null))
		{
			mapLoader2D.InitCenterPosition(targetTrans);
		}
	}

	public override void OnSlider(float imgScale)
	{
		if (!(mapLoader2D == null))
		{
			mapLoader2D.SetMapScale(imgScale);
		}
	}

	public new void OnDestroy()
	{
		RemovePaint();
	}
}
