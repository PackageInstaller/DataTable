using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonFinallyDialogFail : BaseFinallyDialog
{
	public GameObject Mask;

	public RawImage RoleImage;

	public RectTransform TalkObj;

	public TextMeshProUGUI TalkText;

	public RectTransform ContentObj;

	public RectTransform WinTileObj;

	public RectTransform GetTile;

	public RectTransform HeroDetail;

	public RectTransform RewardDetail;

	public List<RectTransform> HeroImageList;

	public List<RectTransform> RewardItemList;

	public GameObject BGMask;

	private bool _isInAnimation;

	private bool _showReward;

	private List<Tweener> _tweenerList = new List<Tweener>();

	private SyncFinalData _data;

	public override void ShowDialog(BattleResult battleResult, object settlementData)
	{
		base.ShowDialog(battleResult, settlementData);
		_data = settlementData as SyncFinalData;
		BGMask.SetActive(value: true);
		if (_data.mvpCardId != -1)
		{
			CardBaseModel model = CardManager.Inst.GetCardByCardId(_data.mvpCardId);
			WMResourcesHelper.LoadTextureToRawImage(RoleImage, RawImageLoader.Card + "/" + model.CardId + "/" + model.SkinInfo.PaintingBasic + ".png", (Texture tex) =>
			{
				RoleImage.SetNativeSize();
				RoleImage.GetComponent<RectTransform>().anchoredPosition = model.SkinInfo.FinallyDialogPos;
				RoleImage.transform.localScale = model.SkinInfo.FinallyDialogScale;
			});
			GameAudioManger.Inst.PlayVoice(_data.mvpCardId, "46", null);
			Dictionary<string, string> voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(46, model.CardId);
			TalkText.text = "<line-height=100%>" + voiceDetailBySkinId.get_Item("voice_desc");
		}
		Tweener item = ContentObj.DOAnchorPosX(0f, 0.3f).OnComplete(() =>
		{
			Mask.transform.DOLocalMoveY(0f, 0.5f).OnComplete(() =>
			{
				BGMask.SetActive(value: false);
			});
			WinTileObj.DOAnchorPosX(270f, 0.2f).OnComplete(() =>
			{
				TalkObj.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).SetDelay(0.2f);
				float num = 320f;
				float num2 = 210f;
				int num3 = 0;
				int num4 = Mathf.Min(_data.cardList.Count, HeroImageList.Count);
				for (int i = 0; i < num4; i++)
				{
					num3 = ((i <= 2) ? i : (i - 3));
					CardBaseModel cardBaseModel = _data.cardList.get_Item(i);
					WMResourcesHelper.LoadTextureToRawImage(HeroImageList.get_Item(i).transform.GetChild(0).GetChild(0).GetComponent<RawImage>(), "Textures/CardFace/zqbd-tx/" + cardBaseModel.SkinInfo.PaintingFinallyDialogFace + ".png");
					WMResourcesHelper.LoadSpriteToImage(HeroImageList.get_Item(i).transform.GetChild(2).GetChild(0).GetComponent<Image>(), "SoldierType", StringConcatCache.GetArmySoldierImgName(cardBaseModel.ArmySoldier));
					HeroImageList.get_Item(i).transform.GetChild(2).GetChild(0).GetComponent<Image>()
						.SetNativeSize();
					HeroImageList.get_Item(i).DOAnchorPosX(num + (float)num3 * num2, 0.1f).SetDelay(0.8f + (float)i * 0.1f);
				}
				for (int j = _data.cardList.Count; j < HeroImageList.Count; j++)
				{
					HeroImageList.get_Item(j).gameObject.SetActive(value: false);
				}
			}).SetDelay(0.3f);
		});
		_tweenerList.Add(item);
	}

	public override void SendObj(object obj)
	{
		base.SendObj(obj);
	}
}
