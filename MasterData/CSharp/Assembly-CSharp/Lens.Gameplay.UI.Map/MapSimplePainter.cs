using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.Map;

public class MapSimplePainter : MapPainter
{
	private const string PATH_PAINTER = "Program/Map/pre_mapPainter.prefab";

	public ImgMap m_ImgMap;

	private uint m_InstanceId;

	public MapSimplePainter(MapBuilder data)
		: base(data)
	{
	}

	public override void Paint(Transform container)
	{
		if (m_ImgMap != null)
		{
			return;
		}
		GameObject gameObject = PrefabManager.Instance.Instantiate("Program/Map/pre_mapPainter.prefab", EAssetOperationModule.UI);
		if (gameObject != null)
		{
			m_InstanceId = gameObject.GetComponent<PrefabInstance>().instanceId;
			if ((bool)container)
			{
				gameObject.transform.Reset(container, isResetScale: true);
			}
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localEulerAngles = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.SetAsFirstSibling();
			m_ImgMap = new ImgMap();
			m_ImgMap.paintGo = gameObject;
			m_ImgMap.rTrans = gameObject.GetComponent<RectTransform>();
			m_ImgMap.img = gameObject.GetComponent<LImage>();
			container.GetComponent<RectTransform>().SetUISize(m_mapData.imgSize.x, m_mapData.imgSize.y);
			string areaMap = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(m_mapData.m_areaId).areaMap;
			m_ImgMap.img.LoadSprite(areaMap, isAtlas: false, ELImageLoadType.ForceSync);
			m_ImgMap.img.SetNativeSize();
		}
	}

	public override void RemovePaint()
	{
		if (m_ImgMap != null && m_ImgMap.paintGo != null)
		{
			Object.Destroy(m_ImgMap.paintGo);
			m_ImgMap = null;
		}
	}

	public new void OnDestroy()
	{
		RemovePaint();
		if (m_InstanceId != 0)
		{
			PrefabManager.Instance.Destroy(m_InstanceId);
			m_InstanceId = 0u;
		}
	}
}
