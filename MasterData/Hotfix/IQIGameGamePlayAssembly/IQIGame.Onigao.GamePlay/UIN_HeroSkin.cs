using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroSkin : UIBaseNode
{
	protected class UIB_UIN_HeroSkin
	{
		public ExButton rawImage_BG { get; protected set; }

		public GameObject skin { get; protected set; }

		public GameObject accessories { get; protected set; }

		public ExLoopVerticalScrollRect skinList { get; protected set; }

		public ExLoopVerticalScrollRect accessoriesList { get; protected set; }

		public GameObject accessoriesToggleItem { get; protected set; }

		public ObjectBinding modelRenderStage { get; protected set; }

		public ExImage heroElement { get; protected set; }

		public ExText text_Name { get; protected set; }

		public GameObject star { get; protected set; }

		public GameObject point { get; protected set; }

		public GameObject SkinToggleItem { get; protected set; }

		public ExButton button_Wear { get; protected set; }

		public GameObject useView { get; protected set; }

		public ExButton btn_UseAccessory { get; protected set; }

		public ExButton btn_UnwearAcc { get; protected set; }

		public ExButton btn_ReplaceAcc { get; protected set; }

		public ExRawImage otherModel { get; protected set; }

		public ExButtonBack btnBack { get; protected set; }

		public ExText skinName { get; protected set; }

		public GameObject modelRoot { get; protected set; }

		public ExCanvas l2dRoot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("rawImage_BG", out var value);
			rawImage_BG = value;
			__binding.TryGetVariableValue<GameObject>("skin", out var value2);
			skin = value2;
			__binding.TryGetVariableValue<GameObject>("accessories", out var value3);
			accessories = value3;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("skinList", out var value4);
			skinList = value4;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("accessoriesList", out var value5);
			accessoriesList = value5;
			__binding.TryGetVariableValue<GameObject>("accessoriesToggleItem", out var value6);
			accessoriesToggleItem = value6;
			__binding.TryGetVariableValue<ObjectBinding>("modelRenderStage", out var value7);
			modelRenderStage = value7;
			__binding.TryGetVariableValue<ExImage>("heroElement", out var value8);
			heroElement = value8;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value9);
			text_Name = value9;
			__binding.TryGetVariableValue<GameObject>("star", out var value10);
			star = value10;
			__binding.TryGetVariableValue<GameObject>("point", out var value11);
			point = value11;
			__binding.TryGetVariableValue<GameObject>("SkinToggleItem", out var value12);
			SkinToggleItem = value12;
			__binding.TryGetVariableValue<ExButton>("button_Wear", out var value13);
			button_Wear = value13;
			__binding.TryGetVariableValue<GameObject>("useView", out var value14);
			useView = value14;
			__binding.TryGetVariableValue<ExButton>("btn_UseAccessory", out var value15);
			btn_UseAccessory = value15;
			__binding.TryGetVariableValue<ExButton>("btn_UnwearAcc", out var value16);
			btn_UnwearAcc = value16;
			__binding.TryGetVariableValue<ExButton>("btn_ReplaceAcc", out var value17);
			btn_ReplaceAcc = value17;
			__binding.TryGetVariableValue<ExRawImage>("otherModel", out var value18);
			otherModel = value18;
			__binding.TryGetVariableValue<ExButtonBack>("btnBack", out var value19);
			btnBack = value19;
			__binding.TryGetVariableValue<ExText>("skinName", out var value20);
			skinName = value20;
			__binding.TryGetVariableValue<GameObject>("modelRoot", out var value21);
			modelRoot = value21;
			__binding.TryGetVariableValue<ExCanvas>("l2dRoot", out var value22);
			l2dRoot = value22;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendWearSkin_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int heroCid;

		public int skinCid;

		private UniTask<NetProtocol.Client.CNetSkin.SetHeroSkinResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<NetProtocol.Client.CNetSkin.SetHeroSkinResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = SkinModule.NetCore.CS_setHeroSkin(heroCid, skinCid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!awaiter.GetResult().IsSuccess)
				{
					result = false;
				}
				else
				{
					Singleton<HeroModule>.Instance.UpdateSkin(heroCid, skinCid);
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendUseAccessory_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int heroCid;

		public int accCid;

		private UniTask<NetProtocol.Client.CNetHero.WearAccessoryResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<NetProtocol.Client.CNetHero.WearAccessoryResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = HeroModule.NetCore.CS_wearAccessory(heroCid, accCid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!awaiter.GetResult().IsSuccess)
				{
					result = false;
				}
				else
				{
					Singleton<HeroModule>.Instance.WearAccessory(heroCid, accCid);
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendUnWearAcc_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int heroCid;

		public int accCid;

		private UniTask<NetProtocol.Client.CNetHero.UnWearAccessoryResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<NetProtocol.Client.CNetHero.UnWearAccessoryResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = HeroModule.NetCore.CS_unWearAccessory(heroCid, accCid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!awaiter.GetResult().IsSuccess)
				{
					result = false;
				}
				else
				{
					Singleton<HeroModule>.Instance.UnWearAccessory(heroCid, accCid);
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private ListScrollAdapter<UIN_CommonToggleDarkLight> _skinToggleList;

	private LoopScrollAdapter<UIN_CommonSkinItem> _loopSkinList;

	private LoopScrollAdapter<UIN_AccessoryItem> _loopAccessoriesList;

	private ListScrollAdapter<UIN_CommonToggleDarkLight> _accessoriesToggleItem;

	private ListScrollAdapter<UIN_CommonDarkLight> _listStar;

	private HeroData _curHero;

	private readonly List<int> _skins = new List<int>();

	private readonly Dictionary<int, bool> _accessories = new Dictionary<int, bool>();

	private readonly List<(int, bool)> _curShowAccessories = new List<(int, bool)>();

	private int _curSkinCid;

	private int _previewSkinId;

	private int _previewVersion;

	private int _curUniAnim;

	private AccessoryType _curAccessoryType;

	private int _curAccessoryCid;

	private SingleUIModelRTController _modelRTController;

	private UIEntityViewHelper _imgHelper;

	private UIEntityViewHelper _modelHelper;

	private readonly List<(int, UIEntityView)> _curAccessoriesModel = new List<(int, UIEntityView)>();

	protected UIB_UIN_HeroSkin ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroSkin();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_loopSkinList = InitLoopScroll<UIN_CommonSkinItem>(ui.skinList, OnSkinChanged);
		_loopSkinList.InitSelector(OnSkinSelected);
		ui.modelRenderStage.gameObject.SetActive(value: true);
		_modelRTController = new SingleUIModelRTController(ui.modelRenderStage);
		_modelRTController.SetOtherRawImage(ui.otherModel);
		ui.skin.SetActive(value: true);
		ui.accessories.SetActive(value: false);
		isLateUpdate = true;
	}

	protected override void OnShow()
	{
		_modelRTController.Enable();
		ShowSkinList();
	}

	protected override void OnHide()
	{
		_modelRTController.Disable();
		ClearPreview();
	}

	protected override void AddUGUIListener()
	{
		ui.rawImage_BG.onClick.AddListener(OnBtnBg_Clicked);
		ui.button_Wear.onClick.AddListener(OnBtnWearSkin_Clicked);
		ui.btn_UseAccessory.onClick.AddListener(OnBtnUseAccessory_Clicked);
		ui.btn_UnwearAcc.onClick.AddListener(OnBtnUnWearAcc_Clicked);
		ui.btn_ReplaceAcc.onClick.AddListener(OnBtnReplaceAcc_Clicked);
		ui.btnBack.onClick.AddListener(OnClickBack);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int>(MsgEventType.Hero_SkinChanged, OnHeroSkinChanged);
	}

	protected override void OnDispose()
	{
		ClearPreview();
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		_modelRTController?.LateUpdateRender();
	}

	public void Refresh(HeroData heroData)
	{
		bool flag = isActive;
		_curHero = heroData;
		_curSkinCid = _curHero.skinCid;
		Show();
		if (flag)
		{
			ShowSkinList();
		}
	}

	private void RefreshList()
	{
		_skins.Clear();
		int defaultSkin = _curHero.cfgData.DefaultSkin;
		CfgSkin cfgSkin = TableCenter.skin.Get(Singleton<SkinModule>.Instance.GetSkinIdByGender(defaultSkin));
		if (cfgSkin != null && IsVisibleSkinType(cfgSkin.Type))
		{
			_skins.Add(defaultSkin);
		}
		foreach (KeyValuePair<int, SkinData> skin in GameDataCenter.PlayerData.skin.skins)
		{
			CfgSkin cfgSkin2 = TableCenter.skin.Get(Singleton<SkinModule>.Instance.GetSkinIdByGender(skin.Key));
			if (cfgSkin2 != null && cfgSkin2.HeroId == _curHero.cid && IsVisibleSkinType(cfgSkin2.Type) && !_skins.Contains(skin.Key))
			{
				_skins.Add(skin.Key);
			}
		}
		_skins.Sort((int x, int y) => -(x == _curHero.skinCid).CompareTo(y == _curHero.skinCid));
		_loopSkinList.RefillCells(_skins.Count);
	}

	private static bool IsVisibleSkinType(SkinType type)
	{
		if (type != SkinType.Normal && type != SkinType.Vow)
		{
			return type == SkinType.Fashion;
		}
		return true;
	}

	private void ShowSkinList()
	{
		RefreshList();
		ui.skin.SetActive(value: true);
		ui.accessories.SetActive(value: false);
	}

	private void ShowAccessoriesList()
	{
		RefreshList();
		ui.skin.SetActive(value: false);
		ui.accessories.SetActive(value: true);
		_modelRTController.ShowRawImage();
		ui.point.SetActive(value: false);
		ui.otherModel.SetActive(isActive: false);
	}

	private void ShowSkin(int skinId)
	{
		int skinIdByGender = Singleton<SkinModule>.Instance.GetSkinIdByGender(skinId);
		CfgSkin cfgSkin = TableCenter.skin.Get(skinIdByGender);
		CfgHero cfgHero = TableCenter.hero.Get(cfgSkin.HeroId);
		ui.skinName.text = cfgSkin.Name;
		ui.text_Name.text = cfgHero?.Name ?? string.Empty;
		ShowPreview(skinId).Forget();
		bool flag = _curHero.skinCid == skinId;
		ui.button_Wear.SetActive(!flag);
		ui.useView.SetActive(flag);
		_curSkinCid = skinId;
	}

	private async UniTaskVoid ShowPreview(int skinId)
	{
		if (_curHero == null || skinId <= 0)
		{
			return;
		}
		int heroCid = _curHero.cid;
		int previewVersion = ++_previewVersion;
		_previewSkinId = skinId;
		RemoveCurrentPreview();
		int skinIdByGender = Singleton<SkinModule>.Instance.GetSkinIdByGender(skinId);
		CfgSkin cfgSkin = TableCenter.skin.Get(skinIdByGender);
		_modelHelper = UIEntityViewHelper.NewFromPool();
		_modelHelper.Sync(OnModelLoaded);
		ui.otherModel.SetActive(isActive: true);
		_modelHelper.ShowModel(cfgSkin.UIModel_fullPath, _modelRTController.modelParent);
		if (cfgSkin.Uni2DModelGirl <= 0)
		{
			return;
		}
		int num = await Singleton<UniAnimModule>.Instance.CreateAsync(cfgSkin.Uni2DModelGirl, cfgSkin.Id, ui.l2dRoot.transform, ui.l2dRoot.sortingLayerName, ui.l2dRoot.sortingOrder, isInteractive: false);
		if (!isActive || _curHero == null || _curHero.cid != heroCid || _previewSkinId != skinId || _previewVersion != previewVersion)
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
		ClearModelAccessory();
		_modelHelper?.Put2Pool();
		_modelHelper = null;
	}

	private void OnModelLoaded(UIEntityView model)
	{
		RefreshModelAccessory();
	}

	private void ClearModelAccessory()
	{
		for (int i = 0; i < _curAccessoriesModel.Count; i++)
		{
			UIEntityView item = _curAccessoriesModel.get_Item(i).Item2;
			if (item != null)
			{
				ManagerCenter.Entity.HideEntity(item);
			}
		}
		_curAccessoriesModel.Clear();
	}

	private void RefreshModelAccessory()
	{
		if (_curHero == null || !(_modelHelper.entity?.gameObject))
		{
			return;
		}
		int num = 0;
		if (_skinToggleList != null && _skinToggleList.singleSelectedIndex == 1)
		{
			num = TableCenter.skinAccessory.Get(_curAccessoryCid).BodyParts;
		}
		List<int> list = new List<int>(_curHero.accessories);
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (TableCenter.skinAccessory.Get(list.get_Item(i)).BodyParts == num)
			{
				list.set_Item(i, _curAccessoryCid);
				flag = true;
				break;
			}
		}
		if (num > 0 && !flag)
		{
			list.Add(_curAccessoryCid);
		}
		int count = _curAccessoriesModel.Count;
		for (int j = 0; j < count; j++)
		{
			int index = count - j - 1;
			(int, UIEntityView) tuple = _curAccessoriesModel.get_Item(index);
			if (!list.Contains(tuple.Item1))
			{
				_curAccessoriesModel.RemoveAt(index);
				UIEntityView item = tuple.Item2;
				if (item != null)
				{
					ManagerCenter.Entity.HideEntity(item);
				}
			}
			else
			{
				list.Remove(tuple.Item1);
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			AddAccessoryModel(list.get_Item(k)).Forget();
		}
	}

	private async UniTaskVoid AddAccessoryModel(int accessoryCId)
	{
		CfgSkinAccessory rConfig = TableCenter.skinAccessory.Get(accessoryCId);
		if (string.IsNullOrEmpty(rConfig.EntityAsset))
		{
			return;
		}
		UIEntityView rEntity = ManagerCenter.Entity.Get(rConfig.EntityAsset_fullPath, 7) as UIEntityView;
		_curAccessoriesModel.Add((accessoryCId, rEntity));
		if (await rEntity.Load() == EntityLoadState.Error || !rEntity.gameObject)
		{
			return;
		}
		int bindPointByAccessoriesType = APICommon.GetBindPointByAccessoriesType((AccessoryType)rConfig.BodyParts);
		if (bindPointByAccessoriesType > 0)
		{
			CfgEntityBindPoint cfgEntityBindPoint = TableCenter.entityBindPoint.Get(bindPointByAccessoriesType);
			Transform transform = _modelHelper.entity.transform.Find(cfgEntityBindPoint.Path);
			if ((bool)transform)
			{
				rEntity.transform.SetParent(transform);
				rEntity.transform.localPosition = Vector3.zero;
				rEntity.transform.localRotation = Quaternion.identity;
				rEntity.transform.localScale = Vector3.one;
			}
			rEntity.transform.SetLayer(12);
		}
	}

	private void ShowAccessories(AccessoryType type)
	{
		_curShowAccessories.Clear();
		foreach (KeyValuePair<int, bool> accessory in _accessories)
		{
			if (TableCenter.skinAccessory.Get(accessory.Key).BodyParts == (int)type)
			{
				_curShowAccessories.Add((accessory.Key, accessory.Value));
			}
		}
		_curShowAccessories.Sort(((int, bool) x, (int, bool) y) => (x.Item2 != y.Item2) ? (-x.Item2.CompareTo(y.Item2)) : x.Item1.CompareTo(y.Item1));
		_loopAccessoriesList.RefillCells(_curShowAccessories.Count);
	}

	private void OnSkinToggleChanged(UIN_CommonToggleDarkLight item, int index)
	{
		string[] skinPanelToggle = APIUIHeroSkin.SkinPanelToggle;
		item.Initialize(skinPanelToggle[index]);
	}

	private void OnSkinToggleSelected(int index, UIN_CommonToggleDarkLight item, bool isOn)
	{
		if (isOn && _curHero != null)
		{
			switch (index)
			{
			case 0:
				ShowSkinList();
				break;
			case 1:
				ShowAccessoriesList();
				break;
			}
		}
	}

	private void OnSkinChanged(UIN_CommonSkinItem item, int index)
	{
		int num = _skins.get_Item(index);
		item.Refresh(num, num == _curHero.skinCid);
	}

	private void OnSkinSelected(int index, UIN_CommonSkinItem item, bool isOn)
	{
		if (isOn)
		{
			ShowSkin(_skins.get_Item(index));
		}
	}

	private void OnAccessoriesToggleChanged(UIN_CommonToggleDarkLight item, int index)
	{
		string[] accessoriesTypeNames = APIUIHeroSkin.AccessoriesTypeNames;
		item.Initialize(accessoriesTypeNames[index]);
	}

	private void OnAccessoriesToggleSelected(int index, UIN_CommonToggleDarkLight item, bool isOn)
	{
		if (isOn)
		{
			_curAccessoryType = (AccessoryType)(index + 1);
			ShowAccessories(_curAccessoryType);
			RefreshModelAccessory();
		}
	}

	private void OnAccessoriesChanged(UIN_AccessoryItem item, int index)
	{
		(int, bool) tuple = _curShowAccessories.get_Item(index);
		item.Refresh(tuple.Item1, tuple.Item2, _curHero);
	}

	private void OnAccessoriesSelected(int index, UIN_AccessoryItem item, bool isOn)
	{
		if (isOn)
		{
			_curAccessoryCid = _curShowAccessories.get_Item(index).Item1;
			ui.btn_UseAccessory.SetActive(!item.isLock && item.wearHero == 0);
			ui.btn_UnwearAcc.SetActive(!item.isLock && item.wearHero == _curHero.cid);
			ui.btn_ReplaceAcc.SetActive(!item.isLock && item.wearHero > 0 && item.wearHero != _curHero.cid);
			RefreshModelAccessory();
		}
	}

	private void OnBtnWearSkin_Clicked()
	{
		SendWearSkin(_curHero.cid, _curSkinCid).Forget();
	}

	private void OnClickBack()
	{
		((UIHeroInfo)belongWindow).NavigateTo(UIHeroInfoTabType.Overview);
	}

	private void OnBtnBg_Clicked()
	{
		if (belongWindow is UIHeroInfo uIHeroInfo)
		{
			uIHeroInfo.isShowSkin = false;
			uIHeroInfo.ViewRightList(-1);
		}
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		int num = 5 - index;
		bool isLight = (_curHero?.cfgStar?.BigStar).GetValueOrDefault() >= num;
		item.Show(isLight);
	}

	private void OnHeroSkinChanged(int heroCid)
	{
		if (_curHero.cid == heroCid)
		{
			_loopSkinList.RefreshCells();
			bool flag = _curHero.skinCid == _curSkinCid;
			ui.button_Wear.SetActive(!flag);
			ui.useView.SetActive(flag);
			HeroData accessoryUsed = Singleton<SkinModule>.Instance.GetAccessoryUsed(_curAccessoryCid);
			bool flag2 = accessoryUsed != null;
			ui.btn_UseAccessory.SetActive(!flag2);
			ui.btn_UnwearAcc.SetActive(flag2 && accessoryUsed.cid == _curHero.cid);
			ui.btn_ReplaceAcc.SetActive(flag2 && accessoryUsed.cid != _curHero.cid);
			RefreshModelAccessory();
		}
	}

	[AsyncStateMachine(typeof(_003CSendWearSkin_003Ed__61))]
	private UniTask<bool> SendWearSkin(int heroCid, int skinCid)
	{
		_003CSendWearSkin_003Ed__61 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.heroCid = heroCid;
		stateMachine.skinCid = skinCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void OnBtnUseAccessory_Clicked()
	{
		SendUseAccessory(_curHero.cid, _curAccessoryCid).Forget();
	}

	private void OnBtnUnWearAcc_Clicked()
	{
		SendUnWearAcc(_curHero.cid, _curAccessoryCid).Forget();
	}

	private void OnBtnReplaceAcc_Clicked()
	{
		SendUseAccessory(_curHero.cid, _curAccessoryCid).Forget();
	}

	[AsyncStateMachine(typeof(_003CSendUseAccessory_003Ed__65))]
	private UniTask<bool> SendUseAccessory(int heroCid, int accCid)
	{
		_003CSendUseAccessory_003Ed__65 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.heroCid = heroCid;
		stateMachine.accCid = accCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendUnWearAcc_003Ed__66))]
	private UniTask<bool> SendUnWearAcc(int heroCid, int accCid)
	{
		_003CSendUnWearAcc_003Ed__66 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.heroCid = heroCid;
		stateMachine.accCid = accCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
