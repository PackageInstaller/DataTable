using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class CommonCardGetTestCtrl : HotBehaviour
{
	public CanvasGroup CanvasSelf;

	public RawImage CardImage;

	public GameObject CardParent;

	public Image Temp;

	public Text Name;

	public Text Basic;

	public GameObject New;

	public Image StarBase;

	public TextMeshProUGUI Talk;

	public RawImage Nation;

	public GameObject Effect02;

	public GameObject Skip;

	public RawImage MilitaryImage;

	public RawImage MedalImage;

	public Text MedalText;

	public Text MedalNum;

	public GameObject Military;

	public GameObject Medal;

	public GameObject ExchangeRewards;

	public VideoPlayer videoPlayer;

	public float CanvasShowTime;

	private WMCallBackBool _closeCallBack;

	private int _cardId;

	private int _starCount;

	private bool _isSkip;

	private Sequence _sqcard;

	private Vector3 _cardScale;

	private bool _haveSkip;

	private WMTimer fiveStarDes;

	public static CommonCardGetTestCtrl GetResCard(GameObject parent, int cardId, bool isNew, bool isFull, WMCallBackBool closeCallBack, bool haveSkip = false)
	{
		CommonCardGetTestCtrl commonCardGetTestCtrl = LogicUtils.AddChild<CommonCardGetTestCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/UICommon/CommonCardGetTest.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(commonCardGetTestCtrl.transform);
		commonCardGetTestCtrl.Init(cardId, isNew, isFull, closeCallBack, haveSkip);
		return commonCardGetTestCtrl;
	}

	private void Init(int cardId, bool isNew, bool isFull, WMCallBackBool closeCallBack, bool haveSkip)
	{
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			Talk.rectTransform.sizeDelta = new Vector2(1548f, 150f);
			Talk.transform.localPosition = new Vector2(-774f, -484f);
		}
		ClearVideo();
		CanvasSelf.alpha = 0f;
		CanvasSelf.DOFade(1f, CanvasShowTime);
		videoPlayer.gameObject.SetActive(value: false);
		_haveSkip = haveSkip;
		Skip.SetActive(!haveSkip);
		_cardId = cardId;
		_closeCallBack = closeCallBack;
		CardBaseModel cardBaseModel = new CardBaseModel().InitStaticModel(_cardId, 0, 1);
		CardParent.transform.localPosition = cardBaseModel.SkinInfo.PaintingEndCk;
		CardImage.transform.localScale = cardBaseModel.SkinInfo.PaintingScaleCk;
		CardImage.GetComponent<RectTransform>().anchoredPosition = cardBaseModel.SkinInfo.PaintingPosCk;
		ExchangeRewards.transform.DOLocalMoveX(ExchangeRewards.transform.localPosition.x + 388f, 0f);
		New.SetActive(isNew);
		WMResourcesHelper.LoadTextureToRawImage(CardImage, RawImageLoader.Card + "/" + cardBaseModel.CardId + "/" + cardBaseModel.SkinInfo.PaintingBasic + ".png", (Texture tex) =>
		{
			CardImage.SetNativeSize();
		});
		if (!isNew)
		{
			Military.SetActive(value: true);
			WMResourcesHelper.LoadTextureToRawImage(MilitaryImage, "Textures/ResTexture/Res96/jsxw_" + cardId + ".png", (Texture tex) =>
			{
				MilitaryImage.SetNativeSize();
			});
		}
		WMResourcesHelper.LoadTextureToRawImage(Nation, "Textures/CommonResGetCard/ui-bk-sltb-" + cardBaseModel.Country + ".png", (Texture text) =>
		{
			Nation.SetNativeSize();
		});
		WMResourcesHelper.LoadSpriteToImage(Temp, "SoldierType", "soldier_new_type_" + (int)cardBaseModel.ArmySoldier);
		Temp.SetNativeSize();
		Name.text = cardBaseModel.NumberNormal;
		Basic.text = cardBaseModel.EliteStaticInfo.NumberBasic;
		_starCount = cardBaseModel.Stars;
		WMResourcesHelper.LoadSpriteToImage(StarBase, "CommonResGet", "card_star_" + _starCount);
		Dictionary<string, string> voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(14, _cardId);
		Talk.text = "<line-height=100%>" + voiceDetailBySkinId.get_Item("voice_desc");
		GameAudioManger.Inst.PlayVoice(_cardId, "14", null, cardBaseModel.SkinId);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicBadgeExchangeStarsGetConfig = LogicCache.DicBadgeExchangeStarsGetConfig;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicResInfo = LogicCache.DicResInfo;
		if (!isNew)
		{
			Medal.SetActive(value: true);
			string[] array = dicBadgeExchangeStarsGetConfig.get_Item(_starCount).get_Item((!isFull) ? "repeat_get_res" : "overflow_get_res").Split('-');
			MedalText.text = ((!isFull) ? HotBehaviour.LANG("1677") : HotBehaviour.LANG("1035"));
			MedalNum.text = "+" + array[2];
			WMResourcesHelper.LoadTextureToRawImage(MedalImage, "Textures/ResTexture/Res96/" + dicResInfo.get_Item(int.Parse(array[1])).get_Item("img") + ".png", (Texture tex) =>
			{
				MedalImage.SetNativeSize();
			});
		}
		videoPlayer.gameObject.SetActive(value: true);
		videoPlayer.source = VideoSource.Url;
		videoPlayer.url = WMResources.GetMP4LocalUrl("drawCard");
		videoPlayer.Play();
	}

	private void ClearVideo()
	{
		videoPlayer.gameObject.SetActive(value: false);
		videoPlayer.frame = 0L;
		videoPlayer.targetTexture.Release();
		videoPlayer.targetTexture.MarkRestoreExpected();
	}

	private void LoadAndShowEffect02()
	{
		LoadEffect("Effect/UIEffect/ChouKa/chouka02_" + _starCount, Effect02.transform);
	}

	private void LoadEffect(string path, Transform parent)
	{
		GameObject gameObject = Resources.Load<GameObject>(path);
		if (gameObject == null)
		{
			Debug.LogError("没有找到此预置：" + path);
			return;
		}
		GameObject gameObject2 = Object.Instantiate(gameObject);
		RectTransform component = gameObject2.GetComponent<RectTransform>();
		gameObject2.name = gameObject2.name.Replace("(Clone)", string.Empty);
		gameObject2.transform.SetParent(parent);
		component.localPosition = Vector3.zero;
		component.localScale = Vector3.one;
		component.transform.localRotation = Quaternion.Euler(Vector3.zero);
	}

	public void OnClickCardsContinue()
	{
		_isSkip = false;
		_sqcard.Kill();
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		HotBehaviour.Destroy(gameObject);
		ClearVideo();
		if (_closeCallBack != null)
		{
			_closeCallBack(_isSkip);
		}
	}

	public void OnClickCardsSkip()
	{
		_isSkip = true;
		Skip.gameObject.SetActive(value: false);
		_sqcard.Kill();
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		HotBehaviour.Destroy(gameObject);
		ClearVideo();
		if (_closeCallBack != null)
		{
			_closeCallBack(_isSkip);
		}
	}

	private void OnDestroy()
	{
		WMTimer.Cancel(fiveStarDes);
	}
}
