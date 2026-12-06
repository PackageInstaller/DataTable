using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonFinallyDialogWin : BaseFinallyDialog
{
	public Transform shengliEffectAnchor1;

	public GameObject Mask;

	public RawImage RoleImage;

	public RectTransform TalkObj;

	public TextMeshProUGUI TalkText;

	public RectTransform ContentObj;

	public RectTransform WinTileObj;

	public RectTransform[] Starts;

	public RectTransform LineObj;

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

	private CardBaseModel _model;

	public override void ShowDialog(BattleResult battleResult, object settlementData)
	{
		BGMask.SetActive(value: true);
		base.ShowDialog(battleResult, settlementData);
		_data = settlementData as SyncFinalData;
		if (HotApp.inst.IsEditor)
		{
			Debug.LogError("MVP card Id " + _data.mvpCardId);
		}
		if (_data.mvpCardId != -1)
		{
			_model = CardManager.Inst.GetCardByCardId(_data.mvpCardId);
			WMResourcesHelper.LoadTextureToRawImage(RoleImage, RawImageLoader.Card + "/" + _model.CardId + "/" + _model.SkinInfo.PaintingBasic + ".png", (Texture tex) =>
			{
				RoleImage.SetNativeSize();
				RoleImage.GetComponent<RectTransform>().anchoredPosition = _model.SkinInfo.FinallyDialogPos;
				RoleImage.transform.localScale = _model.SkinInfo.FinallyDialogScale;
			});
		}
		if (_data.dicStars == 1)
		{
			GameAudioManger.Inst.PlayVoice(_data.mvpCardId, "45", null);
			Dictionary<string, string> voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(45, _model.CardId);
			TalkText.text = "<line-height=100%>" + voiceDetailBySkinId.get_Item("voice_desc");
		}
		else if (_data.dicStars == 2)
		{
			GameAudioManger.Inst.PlayVoice(_data.mvpCardId, "44", null);
			Dictionary<string, string> voiceDetailBySkinId2 = CardVoiceManger.GetVoiceDetailBySkinId(44, _model.CardId);
			TalkText.text = "<line-height=100%>" + voiceDetailBySkinId2.get_Item("voice_desc");
		}
		else if (_data.dicStars == 3)
		{
			GameAudioManger.Inst.PlayVoice(_data.mvpCardId, "43", null);
			Dictionary<string, string> voiceDetailBySkinId3 = CardVoiceManger.GetVoiceDetailBySkinId(43, _model.CardId);
			TalkText.text = "<line-height=100%>" + voiceDetailBySkinId3.get_Item("voice_desc");
		}
		for (int num = 0; num < _data.dicStars; num++)
		{
			Starts[num].transform.gameObject.SetActive(value: true);
		}
		GameObject effectShengli01 = Common.AddChild(shengliEffectAnchor1, "Effect/UIEffect/shengli_01.prefab").gameObject;
		effectShengli01.SetActive(value: false);
		((RectTransform)shengliEffectAnchor1).DOAnchorPosX(0f, 0.3f);
		WMTimer.Delay(0.15f, () =>
		{
			effectShengli01.SetActive(value: true);
		});
		Tweener item = ContentObj.DOAnchorPosX(0f, 0.3f).OnComplete(() =>
		{
			Mask.transform.DOLocalMoveY(0f, 0.5f).OnComplete(() =>
			{
				BGMask.SetActive(value: false);
			});
			WinTileObj.DOAnchorPosX(270f, 0.2f).OnComplete(() =>
			{
				TalkObj.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).SetDelay(0.5f);
				Starts[0].DOAnchorPosX(-675f, 0.2f).OnComplete(() =>
				{
					Common.AddChild(Starts[0].transform, "Effect/UIEffect/shengli_02.prefab");
				});
				Starts[1].DOAnchorPosX(-565f, 0.1f).SetDelay(0.2f).OnComplete(() =>
				{
					Common.AddChild(Starts[1].transform, "Effect/UIEffect/shengli_02.prefab");
				});
				Starts[2].DOAnchorPosX(-455f, 0.2f).SetDelay(0.3f).OnComplete(() =>
				{
					Common.AddChild(Starts[2].transform, "Effect/UIEffect/shengli_02.prefab");
				});
				LineObj.DOAnchorPosX(1180f, 0.1f).SetDelay(0.5f).OnComplete(() =>
				{
					Common.AddChild(Starts[3].transform, "Effect/UIEffect/shengli_02.prefab");
				});
				float num2 = 320f;
				float num3 = 210f;
				int num4 = 0;
				for (int num5 = 0; num5 < _data.cardList.Count; num5++)
				{
					num4 = ((num5 <= 2) ? num5 : (num5 - 3));
					CardBaseModel cardBaseModel = _data.cardList.get_Item(num5);
					WMResourcesHelper.LoadTextureToRawImage(HeroImageList.get_Item(num5).transform.GetChild(0).GetChild(0).GetComponent<RawImage>(), "Textures/CardFace/zqbd-tx/" + cardBaseModel.SkinInfo.PaintingFinallyDialogFace + ".png");
					WMResourcesHelper.LoadSpriteToImage(HeroImageList.get_Item(num5).transform.GetChild(2).GetChild(0).GetComponent<Image>(), "SoldierType", StringConcatCache.GetArmySoldierImgName(cardBaseModel.ArmySoldier));
					HeroImageList.get_Item(num5).transform.GetChild(2).GetChild(0).GetComponent<Image>()
						.SetNativeSize();
					HeroImageList.get_Item(num5).DOAnchorPosX(num2 + (float)num4 * num3, 0.1f).SetDelay(0.8f + (float)num5 * 0.1f);
				}
				for (int num6 = _data.cardList.Count; num6 < HeroImageList.Count; num6++)
				{
					HeroImageList.get_Item(num6).gameObject.SetActive(value: false);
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
