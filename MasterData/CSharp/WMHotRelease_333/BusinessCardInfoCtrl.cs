using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BusinessCardInfoCtrl : HotBehaviour
{
	public Transform ScaleContent;

	public RawImage RolePaint;

	public Image ArmySoldierIcon;

	public Text CodeNameText;

	public Text NameText;

	public RectTransform NameBgRect;

	public GameObject EnlargeBtn;

	public RectTransform CodeNameBgRectTrans;

	public Image FrameColor;

	private HomePageCtrl _homePage;

	private CallBackVoid _onClickEnlargeCb;

	private Vector2 _scaleContentOriginPos;

	private Vector2 _scaleContentOriginSize;

	private const float originScale = 0.72f;

	private const float scaleDuration = 0.5f;

	private const int extraSize = 48;

	public void InitData(CallBackVoid onClickEnlargeCb)
	{
		_onClickEnlargeCb = onClickEnlargeCb;
		if (_homePage == null)
		{
			PlayerModel model = LocalPlayer.inst.model;
			_homePage = HomePageCtrl.GetHomePage(ScaleContent);
			_homePage.Init(isShowOther: true, model.userID, LoginBase.inst.lastLoginRst.areaId.ToString(), (object obj) =>
			{
				ShowCardPaitning((CardBaseModel)obj);
			});
		}
		_scaleContentOriginPos = ScaleContent.localPosition;
		_scaleContentOriginSize = ((RectTransform)ScaleContent).sizeDelta;
	}

	private void ShowCardPaitning(CardBaseModel cardModel)
	{
		WMResourcesHelper.LoadTextureToRawImage(RolePaint, StringConcatCache.GetCardSkinPath(cardModel.CardId, cardModel.SkinId), (Texture tex) =>
		{
			RolePaint.SetNativeSize();
			RolePaint.transform.localPosition = cardModel.SkinInfo.PaintingPosMP;
			RolePaint.transform.localScale = cardModel.SkinInfo.PaintingScaleMP;
		});
		CodeNameText.text = cardModel.EliteStaticInfo.NumberBasic;
		CodeNameBgRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Abs(CodeNameText.rectTransform.localPosition.x) + CodeNameText.preferredWidth + 11f);
		NameText.text = cardModel.NumberNormal;
		NameText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NameText.preferredWidth);
		NameBgRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Abs(NameText.rectTransform.localPosition.x) + NameText.preferredWidth + 43f);
		LogicUtils.RefreshCardRarityLineColor(FrameColor, cardModel.Stars);
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", "soldier_type_v5_" + (int)cardModel.ArmySoldier);
		ArmySoldierIcon.SetNativeSize();
	}

	private void OnClickEnlarge()
	{
		if (_onClickEnlargeCb != null)
		{
			_onClickEnlargeCb();
		}
		EnlargeBtn.SetActive(value: false);
		ScaleContent.DOScale(1f, 0.5f);
		ScaleContent.DOLocalMove(Vector2.zero, 0.5f);
		((RectTransform)ScaleContent).DOSizeDelta(GetEnlargeBestSize(), 0.5f);
	}

	private Vector2 GetEnlargeBestSize()
	{
		Vector2 sizeDelta = UIRootCtrl.inst.defaultCanvas.GetComponent<RectTransform>().sizeDelta;
		float num = sizeDelta.x / sizeDelta.y;
		float num2 = _scaleContentOriginSize.x / _scaleContentOriginSize.y;
		Vector2 zero = Vector2.zero;
		if (num2 > num)
		{
			zero.y = Mathf.CeilToInt(sizeDelta.y);
			zero.x = Mathf.CeilToInt(zero.y / _scaleContentOriginSize.y * _scaleContentOriginSize.x);
		}
		else
		{
			zero.x = Mathf.CeilToInt(sizeDelta.x);
			zero.y = Mathf.CeilToInt(zero.x / _scaleContentOriginSize.x * _scaleContentOriginSize.y);
		}
		zero.y += 48f;
		zero.x += num2 * 48f;
		return zero;
	}

	public void EnlargeRestore(CallBackVoid onCompleted)
	{
		ScaleContent.DOScale(0.72f, 0.5f).OnComplete(() =>
		{
			onCompleted();
		});
		ScaleContent.DOLocalMove(_scaleContentOriginPos, 0.5f);
		((RectTransform)ScaleContent).DOSizeDelta(_scaleContentOriginSize, 0.5f);
	}
}
