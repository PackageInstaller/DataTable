using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ComUserInfoItemView : AUIItemView
{
	private MonoComUserInfoItemView monoData;

	[SerializeField]
	private ContentSizeFitter sizeFitterTxtName;

	private bool _bOpen;

	private LobbyUserDecorationInfo _userCardInfo;

	private UserHeadItemView _userHeadItemView;

	private ComUserTitleItemView _userTitleItemView;

	private UserBaseSimpleShow _userBaseSimple;

	private UIButton _btnChangeHead;

	private uint _playerUid;

	private int _headId;

	private int _frameId;

	private int _cardId;

	private int _titleId;

	private bool _bBtnChInteractive;

	protected override void OnOpen()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoComUserInfoItemView>();
		}
		Signals.Get<ChangeSignatureSignal>().AddListener(ChangeSignatureSignal);
		Signals.Get<ApplyDecorationSignal>().AddListener(ApplyDecorationSignal);
		_userHeadItemView = monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		_userTitleItemView = monoData.ComUserTitleItem.GetComponent<ComUserTitleItemView>();
		_btnChangeHead = monoData.UserHeadItemView.GetComponent<UIButton>();
		_btnChangeHead.onClick.AddListener(OnButtonUserHeadClick);
		_userTitleItemView.btnChangeTitle.onClick.AddListener(OnButtonChangeTitleClick);
		monoData.btnCopyuid.onClick.AddListener(OnButtonCopyUidClick);
		_bOpen = true;
		Refresh();
	}

	protected override void OnClose()
	{
		_btnChangeHead.onClick.RemoveListener(OnButtonUserHeadClick);
		monoData.btnCopyuid.onClick.RemoveListener(OnButtonCopyUidClick);
		_userTitleItemView.btnChangeTitle.onClick.RemoveListener(OnButtonChangeTitleClick);
		Signals.Get<ChangeSignatureSignal>().RemoveListener(ChangeSignatureSignal);
		Signals.Get<ApplyDecorationSignal>().RemoveListener(ApplyDecorationSignal);
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_userCardInfo);
		_userCardInfo = default;
		_bOpen = false;
		_userBaseSimple = null;
	}

	private void Refresh()
	{
		ComUserNameItem component = monoData.ComUserNameItemHLayout.GetComponent<ComUserNameItem>();
		int num = 0;
		if (_userBaseSimple != null)
		{
			component.RefreshData(_userBaseSimple);
			monoData.txtUseruid.SetText(_userBaseSimple.UserId.ToString());
			if (string.IsNullOrEmpty(_userBaseSimple.Signature))
			{
				monoData.txtSignature.gameObject.SetActive(value: false);
				monoData.txtSignatureEmpty.gameObject.SetActive(value: true);
			}
			else
			{
				monoData.txtSignature.gameObject.SetActive(value: true);
				monoData.txtSignature.SetText(_userBaseSimple.Signature);
				monoData.txtSignatureEmpty.gameObject.SetActive(value: false);
			}
			num = _userBaseSimple.Level;
			monoData.goExp.SetActive(value: false);
			_btnChangeHead.interactable = false;
			monoData.btnCopyuid.interactable = true;
		}
		else
		{
			monoData.goExp.SetActive(value: true);
			_btnChangeHead.interactable = _bBtnChInteractive;
			monoData.btnCopyuid.interactable = true;
			ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
			component.RefreshSelfData();
			monoData.txtUseruid.SetText(model.RoleId.ToString());
			if (string.IsNullOrEmpty(model.UserData.signature))
			{
				monoData.txtSignature.gameObject.SetActive(value: false);
				monoData.txtSignatureEmpty.gameObject.SetActive(value: true);
			}
			else
			{
				monoData.txtSignature.gameObject.SetActive(value: true);
				monoData.txtSignature.SetText(model.UserData.signature);
				monoData.txtSignatureEmpty.gameObject.SetActive(value: false);
			}
			num = model.UserData.Level;
			AccountConfig accountConfig = PbConfigManager.GetTables().TbAccount.Get(model.UserData.Level + 1);
			if (accountConfig == null)
			{
				accountConfig = PbConfigManager.GetTables().TbAccount.Get(model.UserData.Level);
				if (accountConfig != null)
				{
					monoData.txtExp.SetText(IntToStringCache.ToStringCached(accountConfig.Exp) + "/" + IntToStringCache.ToStringCached(accountConfig.Exp));
				}
				else
				{
					monoData.txtExp.SetText("");
				}
				monoData.sliderExp.SetValueWithoutNotify(1f);
			}
			else
			{
				monoData.txtExp.SetText(LongToStringCache.ToStringCached(model.UserData.exp) + "/" + IntToStringCache.ToStringCached(accountConfig.Exp));
				monoData.sliderExp.SetValueWithoutNotify((float)model.UserData.exp / (float)accountConfig.Exp);
			}
		}
		_userHeadItemView.Refresh(_headId, _frameId, num);
		_userTitleItemView.Refresh(_titleId);
		_userTitleItemView.ResetRectTransLeftMid();
		if (_cardId != 0)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_userCardInfo);
			_userCardInfo = default;
			_userCardInfo = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(_cardId, monoData.transUserCard, UnityEngine.Vector3.zero, UnityEngine.Vector3.zero, UnityEngine.Vector3.one);
			if (_userCardInfo.gObj != null)
			{
				RectTransform rectTransform = _userCardInfo.gObj.transform as RectTransform;
				if (rectTransform != null)
				{
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
				}
			}
		}
		if (sizeFitterTxtName != null)
		{
			sizeFitterTxtName.SetLayoutHorizontal();
		}
	}

	private void ChangeSignatureSignal()
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		if (_playerUid == 0 || _playerUid == model.UserData.userId)
		{
			if (string.IsNullOrEmpty(model.UserData.signature))
			{
				monoData.txtSignature.gameObject.SetActive(value: false);
				monoData.txtSignatureEmpty.gameObject.SetActive(value: true);
			}
			else
			{
				monoData.txtSignature.gameObject.SetActive(value: true);
				monoData.txtSignature.SetText(model.UserData.signature);
				monoData.txtSignatureEmpty.gameObject.SetActive(value: false);
			}
		}
	}

	private void ApplyDecorationSignal()
	{
		RefreshById(_headId, _frameId, _cardId, _titleId);
	}

	private void OnButtonUserHeadClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(0);
	}

	private void OnButtonChangeTitleClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(4);
	}

	private void OnButtonCopyUidClick()
	{
		UIUtils.DoCopyUID(monoData.txtUseruid.text);
	}

	public void RefreshByUser(UserBaseSimpleShow userBaseSimple)
	{
		_userBaseSimple = userBaseSimple;
		if (_userBaseSimple != null)
		{
			_headId = _userBaseSimple.Head.HeadId;
			_frameId = _userBaseSimple.Head.FrameId;
			_cardId = _userBaseSimple.Head.ProfileCardId;
			_titleId = _userBaseSimple.Head.HonorificId;
		}
		else
		{
			ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
			_headId = model.UserData.head.headId;
			_frameId = model.UserData.head.frameId;
			_cardId = model.UserData.head.cardId;
			_titleId = model.UserData.head.honorificId;
		}
		if (monoData != null && _bOpen)
		{
			Refresh();
		}
	}

	public void RefreshById(int headId, int frameId, int cardId, int titleId)
	{
		_cardId = cardId;
		_headId = headId;
		_frameId = frameId;
		_titleId = titleId;
		if (monoData != null && _bOpen)
		{
			Refresh();
		}
	}

	public void SetChangeHeadEnable(bool bValue)
	{
		_bBtnChInteractive = bValue;
		if (_btnChangeHead != null)
		{
			_btnChangeHead.interactable = _btnChangeHead;
		}
	}
}
