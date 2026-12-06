using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleMonsterInfoMiniCtrl : HotBehaviour
{
	public RawImage head;

	public Text nameText;

	public Text descText;

	private List<BaseUnitModel> _enemies;

	public static BattleMonsterInfoMiniCtrl Show(List<BaseUnitCtrl> enemies, Transform parent)
	{
		BattleMonsterInfoMiniCtrl battleMonsterInfoMiniCtrl = LogicUtils.AddChild<BattleMonsterInfoMiniCtrl>(parent, "ScenePrefabs/Battle/BattleUI/BattleMonsterInfoMini.prefab", -1, string.Empty, isSetSizeZero: false);
		battleMonsterInfoMiniCtrl.Init(enemies);
		return battleMonsterInfoMiniCtrl;
	}

	private void Init(List<BaseUnitCtrl> enemies)
	{
		_enemies = new List<BaseUnitModel>();
		List<int> list = new List<int>();
		for (int i = 0; i < enemies.Count; i++)
		{
			if (!list.Contains(enemies.get_Item(i).model.cardId))
			{
				_enemies.Add(enemies.get_Item(i).model);
			}
		}
		ShowNext(0);
	}

	private void ShowNext(int i)
	{
		if (i >= _enemies.Count)
		{
			HideSelf();
			return;
		}
		BaseUnitModel baseUnitModel = _enemies.get_Item(i);
		nameText.text = baseUnitModel.Name;
		descText.text = baseUnitModel.Desc;
		WMResourcesHelper.LoadTextureToRawImage(head, baseUnitModel.selectHeadPath);
		transform.DOLocalMoveX(-510f, 0.3f);
		transform.DOLocalMoveX(0f, 0.3f).OnComplete(() =>
		{
			ShowNext(++i);
		}).SetDelay(2f);
	}

	public void HideSelf()
	{
		gameObject.SetActive(value: false);
	}
}
