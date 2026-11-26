using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapSceneBorderTransferNode : MapNode
{
	public LTextMeshProUGUI txtName;

	public RectTransform rectArrow;

	private float _angle;

	private string _name;

	public MapSceneBorderTransferNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellSceneBorderTransfer.prefab";
	}

	public MapSceneBorderTransferNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellSceneBorderTransfer.prefab";
	}

	public override void Generate(Transform parent, bool bIsMiniMap)
	{
		IsMiniMap = bIsMiniMap;
		base.Generate(parent, bIsMiniMap);
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		txtName = trans.Find("txt_name").gameObject.GetComponent<LTextMeshProUGUI>();
		rectArrow = trans.Find("img_arrow").gameObject.GetComponent<RectTransform>();
		go.name = id + "t" + type;
		isShow = true;
		txtName.text = _name;
		rectArrow.localRotation = Quaternion.Euler(0f, 0f, _angle);
		trans.Reset(parent);
	}

	public void SetData(int filterMarkId)
	{
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId);
		_name = data.name.value;
		_angle = data.angle;
	}
}
