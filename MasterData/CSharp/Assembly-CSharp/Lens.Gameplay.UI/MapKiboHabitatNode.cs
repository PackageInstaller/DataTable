using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapKiboHabitatNode : MapNode
{
	private const string PATH_KIBO_HABITAT_NODE = "UI/Pages/Map/BigMap/cellKiboHabitatNode.prefab";

	private LTextMeshProUGUI probabilityText;

	public MapKiboHabitatNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellKiboHabitatNode.prefab";
	}

	public MapKiboHabitatNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellKiboHabitatNode.prefab";
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNode = trans.Find("aniRoot/nodeIcon")?.GetComponent<LImage>();
		imgNodeGo = trans.Find("aniRoot/nodeIconBg")?.gameObject;
		imgNodeBg = ((imgNodeGo != null) ? imgNodeGo.GetComponent<LImage>() : null);
		btnNode = go.GetComponent<LButton>();
		choose = trans.Find("aniRoot/IsChoose")?.gameObject;
		chooseParent = ((choose != null) ? choose.GetComponent<RectTransform>() : trans);
		animation = go.GetComponent<Animation>();
		probabilityText = trans.Find("aniRoot/probability/imgBg/txtProbability")?.GetComponent<LTextMeshProUGUI>();
		trans.Reset(parent);
	}

	public override void LoadIconBg()
	{
		if (imgNodeGo != null)
		{
			imgNodeGo.transform.ActiveTrans(isActive: false);
		}
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		SetShow(true);
	}

	public override void RefreshNodeTraceState()
	{
		StopTraceEffect();
	}

	public override object GetPosition()
	{
		if (!(trans != null))
		{
			return null;
		}
		return trans.position;
	}

	public override void RefreshProbabilityVal(float value)
	{
		if (!(probabilityText == null))
		{
			string text = (Mathf.Approximately(probabilityVal % 1f, 0f) ? probabilityVal.ToString("0") : probabilityVal.ToString("0.0"));
			probabilityText.text = ((value < 0.5f) ? $"{text}%" : TDWordsTable.Get("ui_pet_habitat_probability", text));
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		probabilityText = null;
		probabilityVal = 0f;
	}
}
