using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIGirlClothes : UIBaseWindow
{
	protected class UIB_UIGirlClothes
	{
		public ExButtonBack clothesBtn { get; protected set; }

		public ExLoopVerticalScrollRect skinList { get; protected set; }

		public ExButton wearSkin { get; protected set; }

		public GameObject wearing { get; protected set; }

		public ExText dressText { get; protected set; }

		public ExText soulText { get; protected set; }

		public ExButton buttonPreview { get; protected set; }

		public ExCanvas roleParent { get; protected set; }

		public ExButtonBack buttonClosePreview { get; protected set; }

		public GameObject clothes { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("clothesBtn", out var value);
			clothesBtn = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("skinList", out var value2);
			skinList = value2;
			__binding.TryGetVariableValue<ExButton>("wearSkin", out var value3);
			wearSkin = value3;
			__binding.TryGetVariableValue<GameObject>("wearing", out var value4);
			wearing = value4;
			__binding.TryGetVariableValue<ExText>("dressText", out var value5);
			dressText = value5;
			__binding.TryGetVariableValue<ExText>("soulText", out var value6);
			soulText = value6;
			__binding.TryGetVariableValue<ExButton>("buttonPreview", out var value7);
			buttonPreview = value7;
			__binding.TryGetVariableValue<ExCanvas>("roleParent", out var value8);
			roleParent = value8;
			__binding.TryGetVariableValue<ExButtonBack>("buttonClosePreview", out var value9);
			buttonClosePreview = value9;
			__binding.TryGetVariableValue<GameObject>("clothes", out var value10);
			clothes = value10;
		}
	}

	private static readonly UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIGirlClothes",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private LoopScrollAdapter<UIN_CommonSkinItem> _loopSkinList;

	private readonly List<int> _skins = new List<int>();

	private SoulData _soul;

	private UIEntityViewHelper _entityHelper;

	private int _selectedSkinId;

	private int _previewSkinId;

	private int _curUniAnim;

	private int _previewVersion;

	private int _wearRequestVersion;

	private bool _isWearingRequest;

	private Vector2 _defaultRoleParentPosition;

	private readonly Vector2 _previewPosition = Vector2.zero;

	private bool _isPreview;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIGirlClothes ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIGirlClothes();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_loopSkinList = InitLoopScroll<UIN_CommonSkinItem>(ui.skinList, OnSkinChanged);
		_loopSkinList.InitSelector(UnitSelectType.ByExToggle, OnSkinSelected);
		if (ui.roleParent.transform is RectTransform rectTransform)
		{
			_defaultRoleParentPosition = rectTransform.anchoredPosition;
		}
	}

	protected override void OnShow(UIBaseData data)
	{
		SoulData soulData = (data as UD_Soul)?.soul;
		if (soulData == null)
		{
			ClearContext();
			_loopSkinList.RefillCells(0);
			RefreshWearState();
		}
		else
		{
			_isPreview = false;
			_soul = soulData;
			ui.soulText.text = soulData.cfgSoul.Name;
			RefreshPreviewState();
			RefreshSkin();
		}
	}

	protected override void OnHide()
	{
		ClearPreview();
		ClearContext();
	}

	protected override void AddUGUIListener()
	{
		ui.clothesBtn.onClick.AddListener(Close);
		ui.wearSkin.onClick.AddListener(OnBtnWearSkinClicked);
		ui.buttonPreview.onClick.AddListener(OnBtnPreview);
		ui.buttonClosePreview.onClick.AddListener(OnBtnClosePreview);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ClearPreview();
		ClearContext();
		_entityHelper?.Put2Pool();
		_entityHelper = null;
	}

	private void RefreshSkin()
	{
		_skins.Clear();
		_selectedSkinId = 0;
		if (_soul == null)
		{
			_loopSkinList.RefillCells(0);
			ui.dressText.text = string.Empty;
			RefreshWearState();
			return;
		}
		List<SkinData> list = ListPool<SkinData>.Get();
		try
		{
			_soul.GetSkis(list, SkinFuncModuleType.Girl);
			foreach (SkinData item in list)
			{
				_skins.Add(item.cid);
			}
		}
		finally
		{
			ListPool<SkinData>.Put(list);
		}
		int equippedSkinId = GetEquippedSkinId(_soul);
		_skins.Sort((int left, int right) => -(left == equippedSkinId).CompareTo(right == equippedSkinId));
		int num = _skins.FindIndex((int skinId) => skinId == equippedSkinId);
		if (num < 0 && _skins.Count > 0)
		{
			num = 0;
		}
		if (num < 0)
		{
			_loopSkinList.RefillCells(0);
			ui.dressText.text = string.Empty;
			RefreshWearState();
			ClearPreview();
		}
		else
		{
			_selectedSkinId = _skins.get_Item(num);
			RefreshDressText();
			RefreshWearState();
			_loopSkinList.RefillCells(_skins.Count, num);
			ShowSkinPreview(_selectedSkinId).Forget();
		}
	}

	private void OnSkinChanged(UIN_CommonSkinItem item, int index)
	{
		if (IsValidSkinIndex(index) && _soul != null)
		{
			int num = _skins.get_Item(index);
			item.Refresh(num, num == GetEquippedSkinId(_soul));
		}
	}

	private void OnSkinSelected(int index, UIN_CommonSkinItem item, bool isOn)
	{
		if (isOn && IsValidSkinIndex(index) && _soul != null)
		{
			_selectedSkinId = _skins.get_Item(index);
			RefreshDressText();
			RefreshWearState();
			ShowSkinPreview(_selectedSkinId).Forget();
		}
	}

	private void RefreshDressText()
	{
		CfgSkin cfgSkin = TableCenter.skin.Get(Singleton<SkinModule>.Instance.GetSkinIdByGender(_selectedSkinId));
		ui.dressText.text = cfgSkin?.Name ?? string.Empty;
	}

	private void RefreshWearState()
	{
		if (_soul == null || _selectedSkinId <= 0)
		{
			ui.wearSkin.gameObject.SetActive(value: false);
			ui.wearing.SetActive(value: false);
			return;
		}
		bool flag = _selectedSkinId == GetEquippedSkinId(_soul);
		ui.wearSkin.gameObject.SetActive(!flag);
		ui.wearing.SetActive(flag);
		ui.wearSkin.interactable = !_isWearingRequest;
	}

	private void OnBtnWearSkinClicked()
	{
		if (!_isWearingRequest && _soul != null && _selectedSkinId > 0)
		{
			SendWearSkin().Forget();
		}
	}

	private async UniTaskVoid SendWearSkin()
	{
		int soulId = _soul.cid;
		int skinId = _selectedSkinId;
		int requestVersion = ++_wearRequestVersion;
		_isWearingRequest = true;
		RefreshWearState();
		try
		{
			CNetSkin.SetSoulSkinResultData setSoulSkinResultData = await Singleton<SoulModule>.Instance.SetSoulSkin(soulId, skinId);
			if (!setSoulSkinResultData.IsCanceled)
			{
				if (setSoulSkinResultData.IsFail)
				{
					LogGame.LogError("换时装失败, errorCode = " + setSoulSkinResultData.code);
				}
				else
				{
					UniAnimFormPosPrefs.SaveGirl(soulId, skinId, 0, 1f, Vector2.zero);
				}
			}
		}
		finally
		{
			if (requestVersion == _wearRequestVersion)
			{
				_isWearingRequest = false;
				if (isActive)
				{
					RefreshWearState();
				}
			}
		}
	}

	private async UniTaskVoid ShowSkinPreview(int skinId)
	{
		if (_soul == null || skinId <= 0 || (skinId == _previewSkinId && _curUniAnim > 0))
		{
			return;
		}
		int soulId = _soul.cid;
		int previewVersion = ++_previewVersion;
		_previewSkinId = skinId;
		RemoveCurrentPreview();
		CfgSkin cfgSkin = TableCenter.skin.Get(Singleton<SkinModule>.Instance.GetSkinIdByGender(skinId));
		if (cfgSkin == null)
		{
			LogGame.LogError($"UIGirlClothes皮肤配置不存在 soulId={soulId}, skinId={skinId}");
		}
		else if (cfgSkin.Uni2DModelGirl > 0)
		{
			int num = await Singleton<UniAnimModule>.Instance.CreateAsync(cfgSkin.Uni2DModelGirl, cfgSkin.Id, ui.roleParent.transform, ui.roleParent.sortingLayerName, ui.roleParent.sortingOrder, isInteractive: false);
			if (!isActive || _soul == null || _soul.cid != soulId || _previewSkinId != skinId || _previewVersion != previewVersion)
			{
				if (num > 0)
				{
					Singleton<UniAnimModule>.Instance.Remove(num);
				}
			}
			else
			{
				_curUniAnim = num;
				Singleton<UniAnimModule>.Instance.Get(_curUniAnim)?.ScaleInScreenByPos();
			}
		}
		else
		{
			if (_entityHelper == null)
			{
				_entityHelper = UIEntityViewHelper.NewFromPool();
			}
			_entityHelper.ShowModel(cfgSkin.UIModel_fullPath, ui.roleParent.transform);
		}
	}

	private int GetEquippedSkinId(SoulData soul)
	{
		if (soul == null)
		{
			return 0;
		}
		if (soul.skinCid <= 0)
		{
			return soul.cfgSoul.DefaultSkin;
		}
		return soul.skinCid;
	}

	private void OnBtnClosePreview()
	{
		_isPreview = false;
		RefreshPreviewState();
	}

	private void OnBtnPreview()
	{
		_isPreview = true;
		RefreshPreviewState();
	}

	private void RefreshPreviewState()
	{
		ui.buttonClosePreview.SetActive(_isPreview);
		ui.clothes.SetActive(!_isPreview);
		if (ui.roleParent.transform is RectTransform rectTransform)
		{
			if (_isPreview)
			{
				rectTransform.anchoredPosition = _previewPosition;
			}
			else
			{
				rectTransform.anchoredPosition = _defaultRoleParentPosition;
			}
		}
	}

	private void ClearPreview()
	{
		_previewVersion++;
		_previewSkinId = 0;
		RemoveCurrentPreview();
	}

	private void RemoveCurrentPreview()
	{
		if (_curUniAnim > 0)
		{
			Singleton<UniAnimModule>.Instance.Remove(_curUniAnim);
			_curUniAnim = 0;
		}
		_entityHelper?.Put2Pool();
		_entityHelper = null;
	}

	private void ClearContext()
	{
		_wearRequestVersion++;
		_isWearingRequest = false;
		_soul = null;
		_selectedSkinId = 0;
		_skins.Clear();
		if (ui != null)
		{
			ui.soulText.text = string.Empty;
			ui.dressText.text = string.Empty;
		}
	}

	private bool IsValidSkinIndex(int index)
	{
		if (index >= 0)
		{
			return index < _skins.Count;
		}
		return false;
	}
}
