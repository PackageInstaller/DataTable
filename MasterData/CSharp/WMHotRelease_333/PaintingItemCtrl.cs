using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PaintingItemCtrl : HotBehaviour
{
	public delegate void CallBackPaintItem(PaintingItemCtrl paintingItemCtrl);

	public RawImage Face;

	public RawImage Face2;

	public Image Team;

	public Text Level;

	private CallBackPaintItem _clickItemCall;

	private float keepTime = 2.5f;

	private float switchDuration = 1f;

	public CardBaseModel CardModel { get; private set; }

	public static PaintingItemCtrl Show(GameObject parent, CardBaseModel card, CallBackPaintItem clickItemCall)
	{
		PaintingItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardMainScene/PaintingCardItem", -1, string.Empty).GetHotComponent<PaintingItemCtrl>();
		hotComponent.Init(card, clickItemCall);
		return hotComponent;
	}

	private void Init(CardBaseModel card, CallBackPaintItem clickItemCall)
	{
		CardModel = card;
		_clickItemCall = clickItemCall;
		Level.text = string.Format(HotBehaviour.LANG("1639"), card.Level);
		WMResourcesHelper.LoadTextureToRawImage(Face, card.SkinInfo.BattleSmallHeadPath);
		gameObject.GetComponent<Button>().onClick.AddListener(() =>
		{
			if (_clickItemCall != null)
			{
				_clickItemCall(this);
			}
		});
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(CardModel.CardId);
		string text = readOnlyDictionary.get_Item("is_exchange_face");
		if (!string.IsNullOrEmpty(text) && int.Parse(text) == 1)
		{
			Texture texture = WMResources.Load<Texture>($"Textures/CardFace/zqbd-tx/zqbd-tx-{card.CardId}_10{card.SkinId}.png", showErrorIfNotExisted: false);
			if ((bool)texture)
			{
				Face2.texture = texture;
				Face2.color = new Color(1f, 1f, 1f, 0f);
				Face2.gameObject.SetActive(value: true);
				Sequence sequence = DOTween.Sequence();
				sequence.AppendInterval(keepTime);
				sequence.Append(Face.DOFade(0f, switchDuration));
				sequence.Join(Face2.DOFade(1f, switchDuration));
				sequence.AppendInterval(keepTime);
				sequence.Append(Face.DOFade(1f, switchDuration));
				sequence.Join(Face2.DOFade(0f, switchDuration));
				sequence.SetLoops(-1);
			}
		}
	}

	public void RefreshFace()
	{
		WMResourcesHelper.LoadTextureToRawImage(Face, $"Textures/CardFace/zqbd-tx-fg/zqbd-tx-fg_{CardModel.CardId}_{CardModel.SkinId}.png");
	}
}
