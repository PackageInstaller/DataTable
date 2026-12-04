using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ComUserNameItem : AUIItemView
{
	private bool isBindUI;

	private MonoComUserNameItem _monodata;

	public UITextMeshPro _txtName;

	public Image _imgExIcon;

	public Image _imgRank;

	public GameObject _goComUserTitle;

	private ComUserTitleItemView _userTitleItemView;

	private bool hasLayoutGrp;

	[SerializeField]
	private ContentSizeFitter _sizeFitterTxtName;

	private ModelPlayer _modelPlayer;

	private string _userName;

	private bool _isVipColor;

	private bool _isVipTag;

	private bool _showRank;

	private bool _hideEmptyTitle;

	private int _rankDan;

	[SerializeField]
	private int _honorificId;

	private bool _isSelf;

	private string _vipColor = "FFD000";

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<ChangeNameSignal>().AddListener(OnRefreshShowUserParamsSignal);
		Signals.Get<RefreshShowUserParamsSignal>().AddListener(OnRefreshShowUserParamsSignal);
		Signals.Get<ReLoginSignal>().AddListener(OnReconnectSignal);
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<ChangeNameSignal>().RemoveListener(OnRefreshShowUserParamsSignal);
		Signals.Get<RefreshShowUserParamsSignal>().RemoveListener(OnRefreshShowUserParamsSignal);
		Signals.Get<ReLoginSignal>().RemoveListener(OnReconnectSignal);
	}

	private void BindUI()
	{
		if (!isBindUI)
		{
			isBindUI = true;
			if (_monodata == null)
			{
				_monodata = GetComponent<MonoComUserNameItem>();
			}
			if (_monodata != null)
			{
				_txtName = _monodata.txtName;
				_imgExIcon = _monodata.imgExIcon;
				_imgRank = _monodata.imgRank;
			}
			hasLayoutGrp = TryGetComponent<LayoutGroup>(out var _);
			if (_goComUserTitle != null)
			{
				_userTitleItemView = _goComUserTitle.GetComponent<ComUserTitleItemView>();
			}
			if (_modelPlayer == null)
			{
				_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
			}
		}
	}

	private void OnRefreshShowUserParamsSignal()
	{
		if (_isSelf)
		{
			RefreshSelfData();
		}
	}

	public void RefreshSelfData(bool showRank = false, bool hideEmptyTitle = false)
	{
		BindUI();
		_isSelf = true;
		_userName = _modelPlayer.RoleName;
		_isVipColor = _modelPlayer.IsParamActive(3);
		_isVipTag = _modelPlayer.IsParamActive(2);
		_honorificId = _modelPlayer.UserData.head.honorificId;
		_showRank = showRank;
		_hideEmptyTitle = hideEmptyTitle;
		ModelBattleSeason model = ModelFacade4All.GetModel<ModelBattleSeason>();
		_rankDan = model.GetCurDan();
		RefreshUI();
	}

	public void RefreshData(UserBaseSimpleShow info, bool showRank = false, bool hideEmptyTitle = false)
	{
		BindUI();
		_isSelf = info.UserId == _modelPlayer.RoleId;
		_userName = UIUtils.ClientDisplayUserName(info.UserName);
		_isVipColor = info.ShowUserParams.Contains(3);
		_isVipTag = info.ShowUserParams.Contains(2);
		_honorificId = info.Head.HonorificId;
		_showRank = showRank;
		_hideEmptyTitle = hideEmptyTitle;
		_rankDan = info.Dan;
		RefreshUI();
	}

	public void RefreshData(string userName, bool showVipIcon)
	{
		BindUI();
		_userName = userName;
		_isVipColor = false;
		_isVipTag = showVipIcon;
		_honorificId = 0;
		RefreshUI();
	}

	public void Resize()
	{
		if (_sizeFitterTxtName != null)
		{
			_sizeFitterTxtName.SetLayoutHorizontal();
			_sizeFitterTxtName.SetLayoutVertical();
		}
	}

	public new void Clear()
	{
		BindUI();
		_txtName.text = string.Empty;
		UIUtils.SetActive(_imgExIcon.gameObject, flag: false);
	}

	private void RefreshUI()
	{
		if (_isVipColor)
		{
			_txtName.SetText("<color=#" + _vipColor + ">" + _userName + "</color>");
		}
		else
		{
			_txtName.SetText(_userName);
		}
		float num = 0f;
		float height = (transform as RectTransform).rect.height;
		Vector2 sizeDelta = new Vector2(height, height);
		if (_imgExIcon != null)
		{
			UIUtils.SetActive(_imgExIcon.gameObject, _isVipTag);
			if (!hasLayoutGrp && _isVipTag)
			{
				RectTransform obj = _imgExIcon.transform as RectTransform;
				obj.localPosition = new UnityEngine.Vector3(num, 0f, 0f);
				obj.sizeDelta = sizeDelta;
				num += height;
			}
		}
		if (_imgRank != null)
		{
			TierRes tierRes = PbConfigManager.GetTables().TbLadderTier.Get(_rankDan)?.GetTbTierRes();
			bool flag = _showRank && tierRes != null;
			UIUtils.SetActive(_imgRank.gameObject, flag);
			if (flag)
			{
				UIUtils.SetImageAsync(tierRes.TierIcon, _imgRank, small: true);
				if (!hasLayoutGrp)
				{
					RectTransform obj2 = _imgRank.transform as RectTransform;
					obj2.localPosition = new UnityEngine.Vector3(num, 0f, 0f);
					obj2.sizeDelta = sizeDelta;
					num += height;
				}
			}
		}
		if (_userTitleItemView != null)
		{
			if (_honorificId != 50001)
			{
				_userTitleItemView.Refresh(_honorificId);
				_userTitleItemView.ResetRectTransMidCenter();
				UIUtils.SetActive(_userTitleItemView.gameObject, flag: true);
			}
			else
			{
				UIUtils.SetActive(_userTitleItemView.gameObject, flag: false);
			}
		}
		Resize();
	}

	private void RefreshExIconLocal()
	{
	}

	private void OnReconnectSignal(bool bValue)
	{
		if (bValue)
		{
			OnRefreshShowUserParamsSignal();
		}
	}
}
