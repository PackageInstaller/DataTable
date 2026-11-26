using Lens.Framework.UI;
using TMPro;
using UnityEngine;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class AOIItemDebugRowView : MonoBehaviour
{
	public const string EMPTY_DISPLAY_PATTERN = "{0}";

	public TextMeshProUGUI itemType;

	public TextMeshProUGUI worldObjectType;

	public TextMeshProUGUI aoiItemId;

	public TextMeshProUGUI entityId;

	public TextMeshProUGUI worldMapId;

	public TextMeshProUGUI spawnerId;

	public TextMeshProUGUI enemyPackId;

	public TextMeshProUGUI enemyGroupId;

	public TextMeshProUGUI belongPlayableId;

	public TextMeshProUGUI gameObjectName;

	public LToggle createdByPlayable;

	public TextMeshProUGUI setPassCall;

	public void Populate(WorldAOIItemDisplayPanel.AoiItemInfo info)
	{
		itemType.SetText(WorldAOIItemDisplayPanel.AoiItemInfo.itemTypeLabelDic.get_Item(info.itemType));
		worldObjectType.SetText(info.worldObjectType.ToString());
		aoiItemId.SetText("{0}", info.aoiItemId);
		entityId.SetText("{0}", info.entityId);
		worldMapId.SetText("{0}", info.worldMapId);
		spawnerId.SetText("{0}", info.spawnerId);
		enemyPackId.SetText("{0}", info.enemyPackId);
		enemyGroupId.SetText("{0}", info.enemyGroupId);
		belongPlayableId.SetText("{0}", info.belongPlayableId);
		gameObjectName.SetText(info.gameObjectName);
		createdByPlayable.isOn = info.createdByPlayable;
		setPassCall.SetText("{0}", info.setPassCall);
	}

	public void SetPositionY(float y)
	{
		RectTransform rectTransform = (RectTransform)transform;
		rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, 0f - y);
	}

	public void Awake()
	{
	}
}
