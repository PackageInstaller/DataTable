using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsStrategyUpgradeWindowController : AWindowController
{
	private enum EProgressType
	{
		LvUpSuccess,
		PreBaseLv,
		PreAddGrade,
		MaxLv
	}

	private struct RoleExpTweenData
	{
		public EProgressType progressType;

		public int startGrade;

		public long startExp;

		public int endGrade;

		public long endExp;

		public bool isExpAdd;

		public float playTime;

		public string print()
		{
			return " startGrade " + startGrade + " startExp " + startExp + " endGrade " + endGrade + " endExp " + endExp;
		}
	}

	private MonoRoleDetailsStrategyUpgradeWindowController monoData;

	private ModelRole _modelRole;

	private ModelItem _modelItem;

	private RoleGradeData _roleGradeData;

	[SerializeField]
	private RoleDetailsStrategyInfoItem _strategyInfoItem;

	[SerializeField]
	private Animation _rootAnim;

	private List<RoleSort> _roleList;

	private List<RoleUpgradeData> _upgradeList;

	private List<RoleUpgradeItemData> _upgradeItemList;

	private long _addExp;

	private bool _isInQuickSelect;

	private uint _vfxPlayId;

	private int lastSelectId;

	private bool isSelectItem;

	private int _curSelectItemId;

	private GameObject _cameraCanvas;

	private List<RoleExpTweenData> _doTweenList;

	private TweenerCore<float, float, FloatOptions> _tween;

	private int _preGrade;

	private long _preExp;

	private float totalTime = 0.8f;

	private float _preAddTotalTime = 0.2f;

	protected override void OnOpen()
	{
		InitData();
		InitListeners();
	}

	protected override void OnClose()
	{
		OnBtnCloseItemTipsClick();
		ClearListeners();
		ClearData();
	}

	protected override void OnReset()
	{
		ClearDotweenData();
		UIUtils.SetActive(monoData.btnCloseItemTips.gameObject, _roleGradeData.windowType == 1);
		RefreshRoleInfo(_roleGradeData.roleId);
		monoData.ComTitleBar.GetComponent<ComTitleBar>()?.SetFuncDesId(30);
	}

	private void InitData()
	{
		if (_strategyInfoItem == null)
		{
			_strategyInfoItem = monoData.transRoleDetailsStrategyInfoItem.GetComponent<RoleDetailsStrategyInfoItem>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (Data != null)
		{
			_roleGradeData = Data as RoleGradeData;
		}
		if (_roleList == null)
		{
			_roleList = CollectionPool<List<RoleSort>, RoleSort>.Get();
		}
		if (_upgradeList == null)
		{
			_upgradeList = CollectionPool<List<RoleUpgradeData>, RoleUpgradeData>.Get();
		}
		if (_upgradeItemList == null)
		{
			_upgradeItemList = CollectionPool<List<RoleUpgradeItemData>, RoleUpgradeItemData>.Get();
		}
		InitCamera();
		_doTweenList = CollectionPool<List<RoleExpTweenData>, RoleExpTweenData>.Get();
		ModelRole.RoleConst title = ((_roleGradeData.windowType == 0) ? ModelRole.RoleConst.UpgradeLvPreviewTitle : ModelRole.RoleConst.UpgradeLvUpTitle);
		monoData.ComTitleBar.GetComponent<ComTitleBar>().SetTitle((int)title);
		ShowRoleList(show: false);
	}

	private void InitCamera()
	{
		FormationCamera roleUpgradeViewCameraData = TbFormationCamera.Instance.GetRoleUpgradeViewCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(roleUpgradeViewCameraData, 0f);
		FormationCamera roleUpgradeViewAvatarData = TbFormationCamera.Instance.GetRoleUpgradeViewAvatarData();
		RoleDetailsGoController.Instance.UpdateRolePos(roleUpgradeViewAvatarData);
	}

	private void InitListeners()
	{
		Signals.Get<RoleSelectRoleChanged>().AddListener(RefreshRoleInfo);
		Signals.Get<RoleUpgradeSelectItemChanged>().AddListener(OnSeletedItemChanged);
		Signals.Get<RoleUpgradeSuccess>().AddListener(OnRoleUpgradeSuccess);
	}

	private void ClearData()
	{
		if (_roleList != null)
		{
			CollectionPool<List<RoleSort>, RoleSort>.Release(_roleList);
			_roleList = null;
		}
		if (_upgradeList != null)
		{
			CollectionPool<List<RoleUpgradeData>, RoleUpgradeData>.Release(_upgradeList);
			_upgradeList = null;
		}
		if (_upgradeItemList != null)
		{
			CollectionPool<List<RoleUpgradeItemData>, RoleUpgradeItemData>.Release(_upgradeItemList);
			_upgradeItemList = null;
		}
		if (_doTweenList != null)
		{
			CollectionPool<List<RoleExpTweenData>, RoleExpTweenData>.Release(_doTweenList);
			_doTweenList = null;
		}
	}

	private void ClearListeners()
	{
		Signals.Get<RoleSelectRoleChanged>().RemoveListener(RefreshRoleInfo);
		Signals.Get<RoleUpgradeSelectItemChanged>().RemoveListener(OnSeletedItemChanged);
		Signals.Get<RoleUpgradeSuccess>().RemoveListener(OnRoleUpgradeSuccess);
	}

	private void RefreshRoleInfo(int roleId)
	{
		_roleGradeData.roleId = roleId;
		RoleDetailsGoController.Instance.ChangeRoleSkinWithoutSubpackage(roleId);
		bool flag = _modelRole.TryGetRole(roleId, out var role);
		_roleGradeData.beforeGrade = (flag ? role.grade : 0);
		_roleGradeData.afterGrade = _roleGradeData.beforeGrade + 1;
		if (_roleGradeData.windowType == 1 && _modelRole.IsMaxGrade(_roleGradeData.roleId))
		{
			CloseUI();
		}
		SetPreExp(role.grade, role.gradeExp);
		RefreshRoleSwitch();
		UpdateItemList();
		RefreshGradeList();
		RefreshStragetyInfo();
	}

	private void RefreshStragetyInfo()
	{
		if (!(_strategyInfoItem == null))
		{
			_strategyInfoItem.Refresh(_roleGradeData);
			_rootAnim?.Play("Ani_RoleDetailsStrategyUpgradeWindowController_Ref");
		}
	}

	private void RefreshRoleSwitch()
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_roleGradeData.roleId);
		if (roleBaseConfig != null)
		{
			monoData.txtName.SetTBText(roleBaseConfig.Name);
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (roleAvatarConfig != null)
			{
				UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, monoData.rawimgRoleIcon);
			}
		}
	}

	private void RefreshGradeList()
	{
		bool flag = _roleGradeData.windowType == 0;
		bool flag2 = _modelRole.TryGetRole(_roleGradeData.roleId, out var role);
		int num = (flag ? 1 : ((!flag2) ? 1 : (role.grade + 1)));
		int num2 = (flag2 ? role.grade : 0);
		_ = _roleGradeData.afterGrade;
		_modelRole.GetRoleGradeStatusList(_roleGradeData.roleId, ref _upgradeList);
		if (_upgradeList.Count == 0 || _modelRole.IsMaxGrade(_roleGradeData.roleId))
		{
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("RoleDetailsStrategyUpgradeWindowController");
			return;
		}
		int num3 = (flag ? num2 : 0);
		List<RoleUpgradeData> range = _upgradeList.GetRange(num, _upgradeList.Count - num);
		monoData.scrollGradeList.SetSelectChangeCallback(OnGradeSelect);
		if (range.Count > 0)
		{
			monoData.scrollGradeList.UpdateScrollView(range, num3);
			OnGradeSelect(-1, num3);
		}
	}

	private int SortItemList(RoleUpgradeItemData a, RoleUpgradeItemData b)
	{
		int roleId = _roleGradeData.roleId;
		bool flag = a.extraExp != null && a.extraExp.ContainsKey(roleId);
		bool flag2 = b.extraExp != null && b.extraExp.ContainsKey(roleId);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		if (flag)
		{
			if (a.extraExp.get_Item(roleId) == b.extraExp.get_Item(roleId))
			{
				return a.itemId - b.itemId;
			}
			return (int)(b.extraExp.get_Item(roleId) - a.extraExp.get_Item(roleId));
		}
		bool flag3 = a.extraExp != null;
		bool flag4 = b.extraExp != null;
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return -1;
			}
			return 1;
		}
		if (a.exp == b.exp)
		{
			return a.itemId - b.itemId;
		}
		return (int)(b.exp - a.exp);
	}

	private void RefreshRoleGradeInfo()
	{
		int roleId = _roleGradeData.roleId;
		if (_modelRole.TryGetRole(roleId, out var role))
		{
			_upgradeList.get_Item(role.grade);
			monoData.txtLv.SetText(IntToStringCache.ToStringCached(role.grade));
			monoData.txtCurExp.SetText(LongToStringCache.ToStringCached(role.gradeExp));
			long value = _modelRole.CalculateQuickUpgradeExp(_roleGradeData.roleId, _roleGradeData.afterGrade, _upgradeList) + role.gradeExp;
			monoData.txtTarExp.SetText("/" + LongToStringCache.ToStringCached(value));
			RefreshGradeProgress(role.grade, role.gradeExp, dotween: false);
		}
	}

	private void OnGradeSelect(int oldIndex, int newIndex)
	{
		bool flag = _roleGradeData.windowType == 0;
		bool flag2 = _modelRole.TryGetRole(_roleGradeData.roleId, out var role);
		int num = (flag ? 1 : ((!flag2) ? 1 : (role.grade + 1)));
		List<RoleUpgradeData> range = _upgradeList.GetRange(num, _upgradeList.Count - num);
		_roleGradeData.afterGrade = range.get_Item(newIndex).grade;
		_strategyInfoItem.Refresh(_roleGradeData);
		_rootAnim?.Play("Ani_RoleDetailsStrategyUpgradeWindowController_Ref");
		if (!isSelectItem)
		{
			QuickSelectItem(_roleGradeData.afterGrade);
			RefreshItemSelectList(doTween: false);
		}
		RefreshNextReward(_roleGradeData.afterGrade);
		RefreshRoleGradeInfo();
	}

	private void RefreshNextReward(int grade)
	{
		int gradeNextRewardGrade = _modelRole.GetGradeNextRewardGrade(_roleGradeData.roleId, grade);
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(_roleGradeData.roleId, gradeNextRewardGrade);
		bool flag = gradeNextRewardGrade != -1 || (roleGrade != null && roleGrade.KeyRewardPreview.Count == 0);
		UIUtils.SetActive(monoData.goRewardHint, flag);
		if (!flag)
		{
			return;
		}
		foreach (int key in roleGrade.KeyRewardPreview.Keys)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(key);
			if (itemsBase == null)
			{
				UIUtils.SetActive(monoData.goRewardHint, flag: false);
				break;
			}
			if (LocalizationManager.Instance.TryGetLanguage(53301uL, out var value))
			{
				string text = "";
				try
				{
					text = string.Format(value, gradeNextRewardGrade);
				}
				catch (FormatException)
				{
					text = "";
				}
				monoData.txtRewardHint.SetText(text);
			}
			UIUtils.SetImage(itemsBase.Icon, monoData.imgRewardHintIcon);
			monoData.txtRewardHintCount.SetText("X" + IntToStringCache.ToStringCached(roleGrade.KeyRewardPreview.get_Item(key)));
		}
	}

	private void QuickSelectItem(int grade)
	{
		long totalMinExp = _modelRole.CalculateQuickUpgradeExp(_roleGradeData.roleId, grade, _upgradeList);
		long totalMaxExp = ((grade == _upgradeList.Count + 1) ? long.MaxValue : _modelRole.CalculateQuickUpgradeExp(_roleGradeData.roleId, grade + 1, _upgradeList));
		foreach (RoleUpgradeItemData upgradeItem in _upgradeItemList)
		{
			upgradeItem.useCount = 0L;
		}
		bool flag = false;
		for (int i = 0; i < _upgradeItemList.Count; i++)
		{
			RoleUpgradeItemData roleUpgradeItemData = _upgradeItemList.get_Item(i);
			long num = roleUpgradeItemData.totalCount * roleUpgradeItemData.GetExp();
			if (num > totalMinExp)
			{
				int num2 = (int)math.ceil((float)totalMinExp / (float)roleUpgradeItemData.GetExp());
				if (num2 * roleUpgradeItemData.GetExp() < totalMaxExp)
				{
					roleUpgradeItemData.useCount = num2;
					return;
				}
				num2--;
				flag = true;
				SetTotalExp(num2 * roleUpgradeItemData.GetExp());
				roleUpgradeItemData.useCount = num2;
			}
			else
			{
				roleUpgradeItemData.useCount = roleUpgradeItemData.totalCount;
				SetTotalExp(num);
			}
		}
		if (totalMinExp <= 0)
		{
			return;
		}
		if (flag)
		{
			for (int num3 = _upgradeItemList.Count - 1; num3 >= 0; num3--)
			{
				RoleUpgradeItemData roleUpgradeItemData2 = _upgradeItemList.get_Item(num3);
				if (roleUpgradeItemData2.useCount < roleUpgradeItemData2.totalCount && roleUpgradeItemData2.GetExp() >= totalMinExp)
				{
					roleUpgradeItemData2.useCount++;
					break;
				}
			}
			return;
		}
		flag = false;
		for (int j = 0; j < _upgradeItemList.Count; j++)
		{
			RoleUpgradeItemData roleUpgradeItemData3 = _upgradeItemList.get_Item(j);
			int num4 = (int)math.ceil((float)totalMinExp / (float)roleUpgradeItemData3.GetExp());
			if (num4 * roleUpgradeItemData3.GetExp() >= totalMaxExp)
			{
				num4--;
				flag = true;
				SetTotalExp(num4 * roleUpgradeItemData3.GetExp());
				roleUpgradeItemData3.useCount += num4;
				continue;
			}
			roleUpgradeItemData3.useCount += num4;
			return;
		}
		if (!flag)
		{
			return;
		}
		for (int num5 = _upgradeItemList.Count - 1; num5 >= 0; num5--)
		{
			RoleUpgradeItemData roleUpgradeItemData4 = _upgradeItemList.get_Item(num5);
			if (roleUpgradeItemData4.GetExp() >= totalMinExp)
			{
				roleUpgradeItemData4.useCount++;
				break;
			}
		}
		void SetTotalExp(long exp)
		{
			totalMinExp -= exp;
			totalMaxExp -= exp;
		}
	}

	private void ShowRoleList(bool show)
	{
		UIUtils.SetActive(monoData.goRoleList, show);
		UIUtils.SetActive(monoData.btnCloseRoleList.gameObject, show);
		if (!show)
		{
			return;
		}
		if (_roleList == null)
		{
			_roleList = CollectionPool<List<RoleSort>, RoleSort>.Get();
		}
		_modelRole.GetUpgradeRoleList(ref _roleList);
		if (_roleList.Count == 0)
		{
			return;
		}
		int defIndex = 0;
		for (int i = 0; i < _roleList.Count; i++)
		{
			if (_roleGradeData.roleId == _roleList.get_Item(i).id)
			{
				defIndex = i;
				break;
			}
		}
		monoData.scrollRoleList.UpdateScrollView(_roleList, defIndex);
		monoData.scrollRoleList.SetCanSelectFunc(OnSelectRoleChanged);
		monoData.scrollRoleList.SetSelectChangeCallback(OnSelectRoleChanged);
	}

	private void OnSelectRoleChanged(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			int id = _roleList.get_Item(newIndex).id;
			if (_roleGradeData.roleId != _roleList.get_Item(newIndex).id)
			{
				ShowRoleList(show: false);
				ClearDotweenData();
				RefreshRoleInfo(id);
			}
		}
	}

	private void UpdateItemList()
	{
		bool flag = _roleGradeData.windowType == 1;
		UIUtils.SetActive(monoData.goRewardList, flag);
		if (flag)
		{
			Dictionary<int, RoleUpgradeItemData> _itemDic = CollectionPool<Dictionary<int, RoleUpgradeItemData>, KeyValuePair<int, RoleUpgradeItemData>>.Get();
			_modelRole.GetUpgradeItemList(ref _itemDic, _roleGradeData.roleId);
			_upgradeItemList = _itemDic.Values.ToList();
			_upgradeItemList.Sort(SortItemList);
		}
	}

	private bool OnSelectRoleChanged(int index)
	{
		if (index < 0)
		{
			return false;
		}
		int id = _roleList.get_Item(index).id;
		bool flag = _modelRole.IsMaxGrade(id);
		if (_modelRole.IsMaxGrade(id))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(53302uL);
		}
		return !flag;
	}

	private void OnSeletedItemChanged(int itemId, long useCount)
	{
		isSelectItem = true;
		if (lastSelectId == itemId)
		{
			monoData.scrollRewardList.ClearSelect();
		}
		lastSelectId = itemId;
		int num = -1;
		for (int i = 0; i < _upgradeItemList.Count; i++)
		{
			if (itemId == _upgradeItemList.get_Item(i).itemId)
			{
				if (_upgradeItemList.get_Item(i).totalCount == 0L)
				{
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(53314uL);
				}
				else
				{
					num = i;
				}
				break;
			}
		}
		if (num >= 0)
		{
			int grade = _upgradeList.get_Item(_upgradeList.Count - 1).grade;
			long num2 = 0L;
			for (int j = 0; j < _upgradeItemList.Count; j++)
			{
				if (j != num)
				{
					num2 += _upgradeItemList.get_Item(j).GetAddExpWithCount();
				}
			}
			long num3 = _modelRole.CalculateQuickUpgradeExp(_roleGradeData.roleId, grade, _upgradeList);
			long exp = _upgradeItemList.get_Item(num).GetExp();
			bool flag = false;
			if (num2 >= num3)
			{
				flag = true;
				_upgradeItemList.get_Item(num).useCount = 0L;
			}
			else if ((useCount - 1) * exp + num2 >= num3)
			{
				for (long num4 = useCount; num4 >= 0; num4--)
				{
					if (num4 * exp + num2 < num3)
					{
						flag = true;
						_upgradeItemList.get_Item(num).useCount = num4 + 1;
						break;
					}
				}
			}
			if (flag)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(53317uL);
				monoData.scrollRewardList.GetItem(num).GetComponent<RoleDetailsStrategyComItem>().UpdateUseCount(_upgradeItemList.get_Item(num).useCount);
			}
			UpdateAddedExp(doTween: true);
		}
		OnExpItemSelect(itemId);
		isSelectItem = false;
	}

	private void OnRoleUpgradeSuccess(int roleId, int oldGrade, long oldExp)
	{
		_vfxPlayId = AudioManager.Instance.PostVFXEvent("play_ui_outside_proficency_rise_loop");
		SetCanvasGroup(1f, clickable: false);
		if (_modelRole.TryGetRole(roleId, out var role))
		{
			SetPreExp(oldGrade, oldExp);
			if (!AddProgressData(roleId, role.grade, role.gradeExp, isLvUp: true))
			{
				SetCanvasGroup(1f, true);
			}
		}
	}

	private void RefreshSelectGradeList(int tarGrade)
	{
		if (_modelRole.TryGetRole(_roleGradeData.roleId, out var role) && _roleGradeData.windowType == 1 && isSelectItem)
		{
			int num = role.grade + 1;
			int num2 = tarGrade - num;
			monoData.scrollGradeList.SetSelect((num2 >= 0) ? num2 : 0);
			monoData.scrollGradeList.ScrollTo(num2);
			UpdateAfterGradeData(tarGrade);
		}
	}

	private void UpdateAfterGradeData(int afterGrade)
	{
		if (_roleGradeData.afterGrade != afterGrade)
		{
			_roleGradeData.afterGrade = ((afterGrade <= _roleGradeData.beforeGrade) ? (_roleGradeData.beforeGrade + 1) : afterGrade);
			RefreshStragetyInfo();
		}
	}

	private void RefreshGradeProgress(int tarGrade, long tarExp, bool dotween)
	{
		monoData.txtAddExp.SetText("+" + LongToStringCache.ToStringCached(_addExp));
		if (_modelRole.TryGetRole(_roleGradeData.roleId, out var role))
		{
			if (dotween)
			{
				AddProgressData(_roleGradeData.roleId, tarGrade, tarExp, isLvUp: false);
				return;
			}
			SetProgressInstant(_roleGradeData.roleId, role.grade, role.gradeExp, tarGrade, tarExp);
			SetPreExp(tarGrade, tarExp);
		}
	}

	private void SetProgressInstant(int roleId, int grade, long exp, int tarGrade, long tarExp)
	{
		ClearDotweenData();
		int grade2 = _upgradeList.get_Item(_upgradeList.Count - 1).grade;
		bool flag = tarGrade != grade;
		bool flag2 = tarGrade >= grade2;
		_ = tarGrade - grade;
		_ = 0;
		UIUtils.SetActive(monoData.imgMaxGradeExp.gameObject, flag2);
		UIUtils.SetActive(monoData.imgCurExp.gameObject, !flag2 && !flag);
		UIUtils.SetActive(monoData.imgAddExp.gameObject, !flag2 && !flag);
		UIUtils.SetActive(monoData.imgAddGradeExp.gameObject, !flag2 & flag);
		if (!flag2)
		{
			long tarExp2 = _upgradeList.get_Item(tarGrade).tarExp;
			if (!flag)
			{
				monoData.imgCurExp.fillAmount = (float)exp / (float)tarExp2;
				monoData.imgAddExp.fillAmount = (float)tarExp / (float)tarExp2;
			}
			else
			{
				monoData.imgAddGradeExp.fillAmount = (float)tarExp / (float)tarExp2;
			}
		}
	}

	private void RefreshItemSelectList(bool doTween)
	{
		UpdateAddedExp(doTween);
		if (!isSelectItem)
		{
			monoData.scrollRewardList.UpdateScrollView(_upgradeItemList);
		}
	}

	private void UpdateAddedExp(bool doTween)
	{
		_addExp = 0L;
		for (int i = 0; i < _upgradeItemList.Count; i++)
		{
			_addExp += _upgradeItemList.get_Item(i).GetAddExpWithCount();
		}
		_modelRole.GetPreUpgradeData(_roleGradeData.roleId, _upgradeList, _addExp, out var tarGrade, out var tarExp, out var _);
		RefreshSelectGradeList(tarGrade);
		RefreshGradeProgress(tarGrade, tarExp, doTween);
		RefreshBtn();
	}

	private void RefreshBtn()
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < _upgradeItemList.Count; i++)
		{
			if (_upgradeItemList.get_Item(i).useCount > 0)
			{
				flag = true;
			}
			if (_upgradeItemList.get_Item(i).useCount > _upgradeItemList.get_Item(i).totalCount)
			{
				flag2 = true;
			}
		}
		bool flag3 = flag && !flag2;
		UIUtils.SetActive(monoData.btnUpFavorableNone.gameObject, !flag3);
		monoData.btnUpFavorableNone.interactable = false;
		UIUtils.SetActive(monoData.btnUpFavorable.gameObject, flag3);
	}

	private void QuickSelect()
	{
		if (CheckQuickSelect())
		{
			RefreshItemSelectList(doTween: false);
		}
		else
		{
			_isInQuickSelect = false;
		}
	}

	private void CalculateItemUse(long tarExp)
	{
		long num = SetItemUse(tarExp, isFavor: true);
		if (num > 0)
		{
			SetItemUse(num, isFavor: false);
		}
	}

	private long SetItemUse(long tarExp, bool isFavor)
	{
		long num = tarExp;
		for (int i = 0; i < _upgradeItemList.Count; i++)
		{
			RoleUpgradeItemData roleUpgradeItemData = _upgradeItemList.get_Item(i);
			if (roleUpgradeItemData.totalCount != 0L && (!isFavor || !roleUpgradeItemData.IsOtherFavor()))
			{
				if (num <= 0)
				{
					break;
				}
				long num2 = math.clamp(num / roleUpgradeItemData.GetExp(), 0L, roleUpgradeItemData.totalCount);
				num -= num2 * roleUpgradeItemData.GetExp();
				roleUpgradeItemData.useCount = num2;
			}
		}
		if (num > 0)
		{
			for (int num3 = _upgradeItemList.Count - 1; num3 >= 0; num3--)
			{
				RoleUpgradeItemData roleUpgradeItemData2 = _upgradeItemList.get_Item(num3);
				if ((!isFavor || !roleUpgradeItemData2.IsOtherFavor()) && roleUpgradeItemData2.totalCount != 0L && roleUpgradeItemData2.useCount != roleUpgradeItemData2.totalCount)
				{
					if (num <= 0)
					{
						break;
					}
					roleUpgradeItemData2.useCount++;
					num -= roleUpgradeItemData2.GetExp();
				}
			}
		}
		return num;
	}

	public bool CheckQuickSelect()
	{
		if (!_modelRole.TryGetRole(_roleGradeData.roleId, out var role))
		{
			return false;
		}
		int num = role.grade + 1;
		for (int i = role.grade + 1; i < _upgradeList.Count; i++)
		{
			if (_upgradeList.get_Item(i).isKeyGrade)
			{
				num = _upgradeList.get_Item(i).grade;
				break;
			}
		}
		long num2 = 0L;
		for (int j = 0; j < _upgradeItemList.Count; j++)
		{
			RoleUpgradeItemData roleUpgradeItemData = _upgradeItemList.get_Item(j);
			if (roleUpgradeItemData.totalCount > 0)
			{
				num2 += roleUpgradeItemData.totalCount * roleUpgradeItemData.GetExp();
			}
		}
		long num3 = 0L;
		int num4 = role.grade;
		while (num4 < num)
		{
			long num5 = _upgradeList.get_Item(num4).tarExp - _upgradeList.get_Item(num4).exp;
			if (num5 + num3 > num2)
			{
				break;
			}
			num4++;
			num3 += num5;
		}
		if (num4 == role.grade)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(53306uL);
			return false;
		}
		if (num4 < num)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(53307uL);
		}
		CalculateItemUse(num3);
		return true;
	}

	private void ClearSelect()
	{
		for (int i = 0; i < _upgradeItemList.Count; i++)
		{
			if (_upgradeItemList.get_Item(i).useCount != 0L)
			{
				_upgradeItemList.get_Item(i).useCount = 0L;
			}
		}
		RefreshItemSelectList(doTween: false);
	}

	private bool CheckReturnExp(long exp)
	{
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(17006);
		long num = long.MaxValue;
		for (int i = 0; i < Enumerable.Count(gameConst.IntArray); i++)
		{
			if (gameConst.IntArray.get_Item(i) < num)
			{
				num = gameConst.IntArray.get_Item(i);
			}
		}
		if (exp % num > 0)
		{
			return true;
		}
		return false;
	}

	private void OnExpItemSelect(int itemId)
	{
		if (_curSelectItemId != itemId)
		{
			_curSelectItemId = itemId;
		}
	}

	private void OnBtnSwitchClick()
	{
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("ItemDetailsTipsPanelController");
		ShowRoleList(show: true);
	}

	private void OnBtnCloseListClick()
	{
		ShowRoleList(show: false);
	}

	private void OnBtnSelectNoneClick()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(53308uL);
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("ItemDetailsTipsPanelController");
	}

	private void OnBtnSendItemClick()
	{
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("ItemDetailsTipsPanelController");
		int roleId = _roleGradeData.roleId;
		_modelRole.GetPreUpgradeData(roleId, _upgradeList, _addExp, out var _, out var _, out var extraExp);
		if (extraExp >= 0 && CheckReturnExp(extraExp))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(53309uL, 711uL, 0, () =>
			{
				_modelRole.On_CS_RoleAddAffection(roleId, _upgradeItemList);
			}, null, null, null, 0uL);
		}
		else
		{
			_modelRole.On_CS_RoleAddAffection(roleId, _upgradeItemList);
			ClearSelect();
		}
	}

	private void OnBtnCloseItemTipsClick()
	{
		if (_curSelectItemId != 0)
		{
			_curSelectItemId = 0;
			MonoSingleton<UIViewManager>.Instance.CloseScreen("ItemDetailsTipsPanelController");
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsStrategyUpgradeWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnSwitch.onClick.AddListener(OnBtnSwitchClick);
		monoData.btnCloseRoleList.onClick.AddListener(OnBtnCloseListClick);
		monoData.btnUpFavorable.onClick.AddListener(OnBtnSendItemClick);
		monoData.btnUpFavorableNone.onClick.AddListener(OnBtnSelectNoneClick);
		monoData.btnCloseItemTips.onClick.AddListener(OnBtnCloseItemTipsClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnSwitch.onClick.RemoveListener(OnBtnSwitchClick);
		monoData.btnCloseRoleList.onClick.RemoveListener(OnBtnCloseListClick);
		monoData.btnUpFavorable.onClick.RemoveListener(OnBtnSendItemClick);
		monoData.btnUpFavorableNone.onClick.RemoveListener(OnBtnSelectNoneClick);
		monoData.btnCloseItemTips.onClick.RemoveListener(OnBtnCloseItemTipsClick);
	}

	private void ChangeCameraCanvas()
	{
		_cameraCanvas = AssetFacade4Lobby.InstantiateGameObject("3DUICameraCanvas", MonoSingleton<UIViewManager>.Instance.UIFrame.transform.parent);
		monoData.go3dGradeInfo.transform.SetParent(_cameraCanvas.transform.GetChild(1).transform);
		monoData.go3dGradeInfo.transform.localPosition = new Vector3(-226f, -124f, 0f);
		monoData.go3dGradeInfo.transform.localScale = new Vector3(1f, 1f, 1f);
		monoData.go3dGradeInfo.transform.localEulerAngles = new Vector3(22f, 6f, 0f);
	}

	private void ChangeCameraCanvasBack()
	{
		monoData.go3dGradeInfo.transform.SetParent(monoData.transGradeInfo, worldPositionStays: true);
		AssetFacade4Lobby.DestroyGameObject(_cameraCanvas);
	}

	private void SetPreExp(int preGrade, long preExp)
	{
		_preGrade = preGrade;
		_preExp = preExp;
	}

	private bool AddProgressData(int roleId, int endGrade, long endExp, bool isLvUp)
	{
		if (!_modelRole.TryGetRole(roleId, out var role))
		{
			return false;
		}
		int num = _preGrade;
		long num2 = _preExp;
		if (_doTweenList.Count > 0)
		{
			num = _doTweenList.get_Item(_doTweenList.Count - 1).endGrade;
			num2 = _doTweenList.get_Item(_doTweenList.Count - 1).endExp;
		}
		if (num == endGrade && num2 == endExp)
		{
			return false;
		}
		bool flag = num != endGrade;
		if (flag)
		{
			math.abs(endGrade - num);
		}
		float num3 = (float)num2 / (float)_upgradeList.get_Item(num).tarExp;
		float num4 = (_upgradeList.get_Item(endGrade).isMaxLv ? 1f : ((float)endExp / (float)_upgradeList.get_Item(endGrade).tarExp));
		int grade = role.grade;
		if (isLvUp)
		{
			float num5 = ((num4 == 0f) ? 1f : num4);
			float playTime = (flag ? 1.5f : ((num5 - num3) * totalTime));
			AddToDotweenList(EProgressType.LvUpSuccess, isExpAdd: true, playTime, num, num2, endGrade, endExp);
		}
		else if (endGrade > num || (endGrade == num && endExp > num2))
		{
			if (num == grade)
			{
				if (endGrade == grade)
				{
					AddToDotweenList(EProgressType.PreBaseLv, isExpAdd: true, _preAddTotalTime, num, num2, endGrade, endExp);
				}
				else
				{
					long num6 = TotalExpBetween(num, num2, endGrade, endExp);
					float num7 = (float)(_upgradeList.get_Item(num).tarExp - num2) / (float)num6 * _preAddTotalTime;
					AddToDotweenList(EProgressType.PreBaseLv, isExpAdd: true, num7, num, num2, num, _upgradeList.get_Item(num).tarExp);
					AddToDotweenList(EProgressType.PreAddGrade, isExpAdd: true, _preAddTotalTime - num7, num + 1, 0L, endGrade, endExp);
				}
			}
			else
			{
				AddToDotweenList(EProgressType.PreAddGrade, isExpAdd: true, _preAddTotalTime, num, num2, endGrade, endExp);
			}
		}
		else if (endGrade == grade)
		{
			if (num == grade)
			{
				AddToDotweenList(EProgressType.PreBaseLv, isExpAdd: false, _preAddTotalTime, num, num2, endGrade, endExp);
			}
			else
			{
				long num8 = TotalExpBetween(endGrade, endExp, num, num2);
				float num9 = (float)(_upgradeList.get_Item(endGrade).tarExp - endExp) / (float)num8 * _preAddTotalTime;
				AddToDotweenList(EProgressType.PreAddGrade, isExpAdd: false, _preAddTotalTime - num9, num, num2, endGrade + 1, 0L);
				AddToDotweenList(EProgressType.PreBaseLv, isExpAdd: false, num9, endGrade, _upgradeList.get_Item(endGrade).tarExp, endGrade, endExp);
			}
		}
		else
		{
			AddToDotweenList(EProgressType.PreAddGrade, isExpAdd: false, _preAddTotalTime, num, num2, endGrade, endExp);
		}
		if (_tween == null)
		{
			SetExpProgress();
		}
		return true;
	}

	private void AddToDotweenList(EProgressType type, bool isExpAdd, float playTime, int startGrade, long startExp, int endGrade, long endExp)
	{
		RoleExpTweenData item = new RoleExpTweenData
		{
			progressType = type,
			playTime = playTime,
			startGrade = startGrade,
			startExp = startExp,
			endGrade = endGrade,
			endExp = endExp,
			isExpAdd = isExpAdd
		};
		_doTweenList.Add(item);
	}

	private void SetExpProgress()
	{
		if (_tween != null)
		{
			_tween.Kill();
			_tween = null;
		}
		if (_doTweenList.Count == 0)
		{
			return;
		}
		RoleExpTweenData gradeData = _doTweenList.get_Item(0);
		_doTweenList.RemoveAt(0);
		int grade = _upgradeList.get_Item(_upgradeList.Count - 1).grade;
		float endPos = ((gradeData.endGrade == grade) ? 0f : ((float)gradeData.endExp / (float)_upgradeList.get_Item(gradeData.endGrade).tarExp));
		float fillAmount = (float)gradeData.startExp / (float)_upgradeList.get_Item(gradeData.startGrade).tarExp;
		int num = math.abs(gradeData.endGrade - gradeData.startGrade);
		num = ((num > 1) ? (num - 1) : 0);
		bool isSameGrade = gradeData.startGrade == gradeData.endGrade;
		SetPreExp(gradeData.endGrade, gradeData.endExp);
		if (gradeData.progressType == EProgressType.LvUpSuccess)
		{
			UIUtils.SetActive(monoData.imgAddExp.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgCurExp.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgAddGradeExp.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgMaxGradeExp.gameObject, flag: false);
			monoData.imgAddExp.fillAmount = fillAmount;
			DoTweenProgress(monoData.imgCurExp, gradeData.isExpAdd, endPos, isSameGrade, num, gradeData.playTime, () =>
			{
				if (_vfxPlayId != 0)
				{
					AudioManager.Instance.PostVFXEvent("stop_ui_outside_proficency_rise_loop");
					_vfxPlayId = 0u;
				}
				if (gradeData.endGrade > gradeData.startGrade)
				{
					RoleGradeData param = new RoleGradeData
					{
						roleId = _roleGradeData.roleId,
						beforeGrade = gradeData.startGrade,
						afterGrade = gradeData.endGrade,
						windowType = 2
					};
					MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsStrategyUpgradeSuccessWindowController", param);
				}
				else
				{
					OnReset();
					SetCanvasGroup(1f, true);
					_modelItem.SetQueuePopShow(needSuspend: false);
				}
				SetExpProgress();
			});
		}
		else if (gradeData.progressType == EProgressType.PreBaseLv)
		{
			UIUtils.SetActive(monoData.imgAddExp.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgCurExp.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgAddGradeExp.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgMaxGradeExp.gameObject, flag: false);
			monoData.imgAddExp.fillAmount = fillAmount;
			DoTweenProgress(monoData.imgAddExp, gradeData.isExpAdd, endPos, isSameGrade, num, gradeData.playTime, () =>
			{
				if (endPos == 1f)
				{
					monoData.imgAddExp.fillAmount = 0f;
				}
				int grade2 = _upgradeList.get_Item(_upgradeList.Count - 1).grade;
				bool flag = gradeData.endGrade == grade2;
				UIUtils.SetActive(monoData.imgAddExp.gameObject, !flag);
				UIUtils.SetActive(monoData.imgCurExp.gameObject, !flag);
				UIUtils.SetActive(monoData.imgAddGradeExp.gameObject, flag: false);
				UIUtils.SetActive(monoData.imgMaxGradeExp.gameObject, flag);
				SetExpProgress();
			});
		}
		else
		{
			if (gradeData.progressType != EProgressType.PreAddGrade)
			{
				return;
			}
			UIUtils.SetActive(monoData.imgAddExp.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgCurExp.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgAddGradeExp.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgMaxGradeExp.gameObject, flag: false);
			monoData.imgAddGradeExp.fillAmount = fillAmount;
			DoTweenProgress(monoData.imgAddGradeExp, gradeData.isExpAdd, endPos, isSameGrade, num, gradeData.playTime, () =>
			{
				if (endPos == 1f)
				{
					monoData.imgAddGradeExp.fillAmount = 0f;
				}
				int grade2 = _upgradeList.get_Item(_upgradeList.Count - 1).grade;
				bool flag = gradeData.endGrade == grade2;
				UIUtils.SetActive(monoData.imgAddExp.gameObject, flag: false);
				UIUtils.SetActive(monoData.imgCurExp.gameObject, flag: false);
				UIUtils.SetActive(monoData.imgAddGradeExp.gameObject, !flag);
				UIUtils.SetActive(monoData.imgMaxGradeExp.gameObject, flag);
				SetExpProgress();
			});
		}
	}

	private void DoTweenProgress(Image image, bool isAdd, float end, bool isSameGrade, int count, float time, Action callBack = null)
	{
		float start = image.fillAmount;
		float num = (isAdd ? (1f - start + (float)count + end) : (start + (float)count + 1f - end));
		num = (isSameGrade ? (num - 1f) : num);
		if (_tween != null)
		{
			_tween.Kill();
			_tween = null;
		}
		if (num <= 0f)
		{
			callBack?.Invoke();
			return;
		}
		_tween = DOTween.To(() => 0f, (float progress) =>
		{
			if (isAdd)
			{
				if (progress <= 1f - start)
				{
					image.fillAmount = start + progress;
				}
				else if (count > 0 && progress <= 1f - start + (float)count)
				{
					float num2 = progress - (1f - start);
					image.fillAmount = num2 - math.floor(num2);
				}
				else
				{
					float fillAmount = progress - (1f - start + (float)count);
					image.fillAmount = fillAmount;
				}
			}
			else if (progress <= start)
			{
				image.fillAmount = start - progress;
			}
			else if (count > 0 && progress <= start + (float)count)
			{
				float fillAmount2 = 1f - (progress - start) % 1f;
				image.fillAmount = fillAmount2;
			}
			else
			{
				float fillAmount3 = 1f - (progress - (start + (float)count));
				image.fillAmount = fillAmount3;
			}
		}, num, time).OnComplete(() =>
		{
			callBack?.Invoke();
		});
	}

	private void ClearDotweenData()
	{
		if (_tween != null)
		{
			_tween.Kill();
			_tween = null;
		}
		if (_doTweenList != null && _doTweenList.Count > 0)
		{
			_doTweenList.Clear();
		}
	}

	private long TotalExpBetween(int startGrade, long startExp, int endGrade, long endExp)
	{
		long num = 0L;
		if (startGrade == endGrade)
		{
			return math.abs(endExp - startExp);
		}
		for (int i = startGrade; i <= endGrade; i++)
		{
			if (i != startGrade)
			{
				num = ((i == endGrade) ? (num + endExp) : (num + _upgradeList.get_Item(i).tarExp));
			}
			else
			{
				num += _upgradeList.get_Item(i).tarExp - startExp;
			}
		}
		return num;
	}
}
