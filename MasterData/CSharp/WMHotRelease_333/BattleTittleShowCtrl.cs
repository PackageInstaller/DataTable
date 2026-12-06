using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleTittleShowCtrl : HotBehaviour
{
	public CanvasGroup group;

	public Text descText;

	public Text lineAndNameText;

	public float delayShow;

	public float duration;

	public float fadeTime;

	public static BattleTittleShowCtrl Show(Transform parent, MapData mapData)
	{
		BattleTittleShowCtrl battleTittleShowCtrl = LogicUtils.AddChild<BattleTittleShowCtrl>(parent, "ScenePrefabs/Battle/BattleUI/BattleTittleShow", -1, string.Empty);
		battleTittleShowCtrl.Init(mapData);
		return battleTittleShowCtrl;
	}

	private void Init(MapData mapData)
	{
		group.alpha = 0f;
		descText.text = mapData.battleDesc;
		lineAndNameText.text = mapData.mapNum + " " + mapData.mapName;
		WMTimer.Delay(delayShow, () =>
		{
			group.DOFade(1f, fadeTime).OnComplete(() =>
			{
				WMTimer.Delay(duration, () =>
				{
					group.DOFade(0f, fadeTime).OnComplete(() =>
					{
						HotBehaviour.Destroy(gameObject);
					});
				});
			});
		});
	}

	public float GetTotalTime()
	{
		return delayShow + duration + fadeTime * 2f;
	}
}
