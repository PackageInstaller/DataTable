#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ObtainTreasureChestPanelController : APanelController
{
	private enum UIState
	{
		NoOpen = 0,
		Opening = 2,
		NextOpen = 3,
		CloseUI = 4
	}

	private MonoObtainTreasureChestPanelController monoData;

	private ModelTreasureChest _modelTreasureChest;

	private List<RewardData> _rewardList;

	private Animation _animation;

	private Animation _boxAnimation;

	private Animation _itemAnimation;

	private int _treasureChestId;

	private int _curItemIndex;

	private static readonly string ItemAnimationName = "Ani_ObtainTreasureChestPanelController_Item_In";

	private UIState _uiState;

	private readonly string[] BOXQUALITYANIM = new string[6] { "", "", "", "Ani_ObtainTreasureChestPanelController_Box_Fx_B", "Ani_ObtainTreasureChestPanelController_Box_Fx_A", "Ani_ObtainTreasureChestPanelController_Box_Fx_S" };

	private readonly string[] ITEMQUALITYANIM = new string[6] { "", "", "Ani_ObtainTreasureChestPanelController_Item_Fx_C", "Ani_ObtainTreasureChestPanelController_Item_Fx_B", "Ani_ObtainTreasureChestPanelController_Item_Fx_A", "Ani_ObtainTreasureChestPanelController_Item_Fx_S" };

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoObtainTreasureChestPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelTreasureChest == null)
		{
			_modelTreasureChest = ModelFacade4All.GetModel<ModelTreasureChest>();
		}
		_boxAnimation = monoData.content.GetComponent<Animation>();
		_animation = GetComponent<Animation>();
		_itemAnimation = monoData.transItemMove.GetComponent<Animation>();
		ObtainTreasureChestParameterData obtainTreasureChestParameterData = (ObtainTreasureChestParameterData)Data;
		_treasureChestId = obtainTreasureChestParameterData.treasureChestId;
		_modelTreasureChest.SetCRBoxImage(_treasureChestId, monoData.rawimgBox2, ECRBoxImageType.SFXShow);
		_modelTreasureChest.SetCRBoxImage(_treasureChestId, monoData.rawimgBox1, ECRBoxImageType.SFXShowLid);
		_modelTreasureChest.SetCRBoxImage(_treasureChestId, monoData.rawimgBox3, ECRBoxImageType.SFXShowBox);
		if (_rewardList == null)
		{
			_rewardList = CollectionPool<List<RewardData>, RewardData>.Get();
		}
		_rewardList.Clear();
		_rewardList.AddRange(obtainTreasureChestParameterData.rewardData.Values);
		_curItemIndex = -1;
		RefreshUI(UIState.NoOpen);
	}

	protected override void OnClose()
	{
	}

	private void RefreshUI(UIState state)
	{
		if (_uiState == UIState.NoOpen && state != UIState.NoOpen)
		{
			_animation.Play("Ani_ObtainTreasureChestPanelController_Open");
		}
		_uiState = state;
		if (_uiState == UIState.NextOpen)
		{
			_curItemIndex++;
			if (_curItemIndex >= _rewardList.Count)
			{
				CloseUI();
				return;
			}
			_uiState = UIState.Opening;
		}
		UIUtils.SetActive(monoData.transGrpIcon.gameObject, _uiState == UIState.NoOpen);
		UIUtils.SetActive(monoData.transItemMove.gameObject, _uiState == UIState.Opening);
		UIUtils.SetActive(monoData.txtNumber.gameObject, _uiState == UIState.Opening);
		switch (_uiState)
		{
		case UIState.NoOpen:
		{
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(_treasureChestId);
			if (string.IsNullOrEmpty(BOXQUALITYANIM[itemsBase2.Quality]))
			{
				int quality = itemsBase2.Quality;
				CSnapLogInstance.Error("box的品质缺少了" + quality);
				_boxAnimation.Play(BOXQUALITYANIM[3]);
			}
			else
			{
				_boxAnimation.Play(BOXQUALITYANIM[itemsBase2.Quality]);
			}
			break;
		}
		case UIState.Opening:
		{
			_itemAnimation.Play(ItemAnimationName);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)_rewardList.get_Item(_curItemIndex).id);
			if (string.IsNullOrEmpty(ITEMQUALITYANIM[itemsBase.Quality]))
			{
				int quality = itemsBase.Quality;
				CSnapLogInstance.Error("item的品质缺少了" + quality);
				monoData.animationTransFx.Play(ITEMQUALITYANIM[3]);
			}
			else
			{
				monoData.animationTransFx.Play(ITEMQUALITYANIM[itemsBase.Quality]);
			}
			monoData.txtNumber.SetText($"{_curItemIndex + 1}/{_rewardList.Count}");
			monoData.transComItem.GetComponent<ComItem>().ShowItemView(_rewardList.get_Item(_curItemIndex));
			if (itemsBase.Type == 101)
			{
				UIUtils.SetActive(monoData.txtResidue.gameObject, flag: false);
				UIUtils.SetActive(monoData.transPiece.gameObject, flag: true);
				ModelRole model = ModelFacade4All.GetModel<ModelRole>();
				if (model.TryGetRole(itemsBase.Param1, out var role))
				{
					if (role.grade < 10)
					{
						monoData.txtRank.SetText($"<color=#D8FAFF>0</color>{role.grade}");
					}
					else
					{
						monoData.txtRank.SetText(IntToStringCache.ToStringCached(role.grade));
					}
				}
				else
				{
					monoData.txtRank.SetText($"<color=#D8FAFF>0</color>0");
				}
				(ERoleUpgradeStatus, List<RoleUpgradeItem>) roleGradeStatus = model.GetRoleGradeStatus(itemsBase.Param1);
				UIUtils.SetActive(monoData.goAvailable, roleGradeStatus.Item1 == ERoleUpgradeStatus.Available);
				if (roleGradeStatus.Item1 == ERoleUpgradeStatus.Max)
				{
					monoData.txtExp.SetText("MAX");
					monoData.sliderExp.value = 1f;
					break;
				}
				if (roleGradeStatus.Item1 == ERoleUpgradeStatus.RoleLocked)
				{
					List<RoleUpgradeItem> roleGradeItem = model.GetRoleGradeItem(itemsBase.Param1);
					for (int i = 0; i < roleGradeItem.Count; i++)
					{
						if (roleGradeItem.get_Item(i).itemId == itemsBase.Id)
						{
							monoData.txtExp.SetText($"<color=#D8FAFF>{roleGradeItem.get_Item(i).curNum}</color>/{roleGradeItem.get_Item(i).tarNum}");
							monoData.sliderExp.value = (float)roleGradeItem.get_Item(i).curNum / (float)roleGradeItem.get_Item(i).tarNum;
							break;
						}
					}
					break;
				}
				List<RoleUpgradeItem> roleGradeItem2 = model.GetRoleGradeItem(itemsBase.Param1);
				for (int j = 0; j < roleGradeItem2.Count; j++)
				{
					if (roleGradeItem2.get_Item(j).itemId == itemsBase.Id)
					{
						monoData.txtExp.SetText($"<color=#D8FAFF>{roleGradeItem2.get_Item(j).curNum}</color>/{roleGradeItem2.get_Item(j).tarNum}");
						monoData.sliderExp.value = (float)roleGradeItem2.get_Item(j).curNum / (float)roleGradeItem2.get_Item(j).tarNum;
					}
				}
			}
			else
			{
				UIUtils.SetActive(monoData.transPiece.gameObject, flag: false);
				UIUtils.SetActive(monoData.txtResidue.gameObject, flag: true);
				LocalizationManager.Instance.TryGetLanguage(225uL, out var value);
				long itemCount = ModelFacade4All.GetModel<ModelItem>().GetItemCount((int)_rewardList.get_Item(_curItemIndex).id);
				monoData.txtResidue.SetText(value + (itemCount - 1));
			}
			break;
		}
		}
		if (_curItemIndex + 1 >= _rewardList.Count)
		{
			_uiState = UIState.CloseUI;
		}
	}

	private void OnBtnBgClick()
	{
		switch (_uiState)
		{
		case UIState.NoOpen:
			_curItemIndex = -1;
			RefreshUI(UIState.NextOpen);
			break;
		case UIState.Opening:
			RefreshUI(UIState.NextOpen);
			break;
		case UIState.CloseUI:
			CloseUI();
			OnButtonSkipClick();
			break;
		case (UIState)1:
		case UIState.NextOpen:
			break;
		}
	}

	private void OnButtonSkipClick()
	{
		if (_rewardList == null || _rewardList.Count <= 0)
		{
			return;
		}
		List<RewardData> list = new List<RewardData>();
		foreach (RewardData reward in _rewardList)
		{
			list.Add(reward);
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ObtainItemCommonPanelController", new UIObtainItemCommonParameterData(list), null, isImmediate: true);
		CollectionPool<List<RewardData>, RewardData>.Release(_rewardList);
		_rewardList = null;
	}
}
