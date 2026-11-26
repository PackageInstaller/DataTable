using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellDungeonMapBlock : UIModule
{
	private const string IMG_ROAD = "img_road";

	private const string LOCAL_POS_ROAD = "localPos_road";

	private const string LOCAL_ROT_ROAD = "localRot_road";

	private LRawImageBinderWrap<string> m_imgRoad;

	private RectTransformBinderWrapVector3 m_localPosRoad;

	private RectTransformBinderWrapVector3 m_localRotRoad;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRoad = new LRawImageBinderWrap<string>("img_road", bind);
		m_localPosRoad = new RectTransformBinderWrapVector3("localPos_road", bind);
		m_localRotRoad = new RectTransformBinderWrapVector3("localRot_road", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(DungeonMapBlockCellData data, int index = -1)
	{
		if (data == null)
		{
			data = new DungeonMapBlockCellData();
		}
		m_imgRoad.Value = data.imgRoad ?? string.Empty;
		m_localPosRoad.Value = data.localPosRoad;
		m_localRotRoad.Value = data.localRotRoad;
	}

	public void setDataContent(DungeonMapBlockCellData data, int index = -1)
	{
		SetDataContent(data, index);
	}
}
