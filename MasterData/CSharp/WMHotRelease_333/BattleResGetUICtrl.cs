using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleResGetUICtrl : HotBehaviour
{
	private CallBackVoid _closeCB;

	public CanvasGroup Panel;

	public RawImage ResRarity;

	public RawImage ResIcon;

	public Text Name;

	public Text Count;

	public Image RarityLine;

	public static BattleResGetUICtrl Show(string restring, CallBackVoid cb = null)
	{
		BattleResGetUICtrl battleResGetUICtrl = LogicUtils.AddChild<BattleResGetUICtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Battle/BattleUI/BattleResGetUI.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(battleResGetUICtrl.transform);
		battleResGetUICtrl.Init(cb, restring);
		return battleResGetUICtrl;
	}

	private void Init(CallBackVoid cb, string restring)
	{
		_closeCB = cb;
		if (string.IsNullOrEmpty(restring))
		{
			HideSelf();
			return;
		}
		string[] array = restring.Split('-');
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(int.Parse(array[1]));
		WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res96/" + readOnlyDictionary.get_Item("img") + ".png", (Texture tex) =>
		{
			ResIcon.SetNativeSize();
		});
		LogicUtils.RefreshRarityLineColor(RarityLine, readOnlyDictionary.get_Item("rarity"));
		Name.text = readOnlyDictionary.get_Item("name");
		Count.text = array[2];
		ShowAnimation();
	}

	public void ShowAnimation()
	{
		Vector2 vector = Panel.transform.localPosition;
		Sequence sequence = DOTween.Sequence();
		sequence.Append(Panel.transform.DOLocalMoveX(vector.x - 500f, 0.3f));
		sequence.Join(Panel.DOFade(1f, 0.3f));
		sequence.AppendInterval(2f);
		sequence.Append(Panel.DOFade(0f, 0.3f));
		sequence.Join(Panel.transform.DOLocalMoveX(vector.x, 0.3f));
		sequence.OnComplete(() =>
		{
			HideSelf();
		});
	}

	private void HideSelf()
	{
		if (_closeCB != null)
		{
			_closeCB();
		}
		HotBehaviour.Destroy(gameObject);
	}
}
