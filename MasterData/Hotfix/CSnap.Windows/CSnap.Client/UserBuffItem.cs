using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserBuffItem : AUIItemView
{
	private enum LanguageId
	{
		GoldCoinBonusTitle = 166703,
		GoldCoinBonusContent = 166704,
		TierCardTimeTitle = 166754,
		TierCardTimeContent = 166755,
		TierCardCountTitle = 166752,
		TierCardCountContent = 166753
	}

	[Header("是否显示全部buff，为false时会根据当前的游戏模式仅显示可生效的buff")]
	[SerializeField]
	public bool isShowAll = true;

	private MonoUserBuffItem _monoData;

	private ModelPlayer _modelPlayer;

	private UIPopMaskBlocker _uiPopMaskBlocker;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoUserBuffItem>();
		}
		if (_modelPlayer == null)
		{
			_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		}
		if (_uiPopMaskBlocker == null)
		{
			_uiPopMaskBlocker = _monoData.transUIPopMaskBlocker.GetComponent<UIPopMaskBlocker>();
		}
		_uiPopMaskBlocker.SetOnClickFunc(OnBtnShowClick);
		UIUtils.SetActive(_monoData.listBuffList.gameObject, flag: false);
		RefreshShow();
		SetListActive(isShowList: false);
		_monoData.btnShow.onClick.AddListener(OnBtnShowClick);
		Signals.Get<UpdateUserBuffSignal>().AddListener(OnUpdateUserBuffSignal);
		Signals.Get<LanguageSwitchSignal>().AddListener(OnLanguageSwitchSignal);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnShow.onClick.RemoveListener(OnBtnShowClick);
		Signals.Get<UpdateUserBuffSignal>().RemoveListener(OnUpdateUserBuffSignal);
		Signals.Get<LanguageSwitchSignal>().RemoveListener(OnLanguageSwitchSignal);
	}

	private void RefreshShow()
	{
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(ModelFacade4All.GetModel<ModelConfig>().selectGameMode);
		bool flag = gameModeLobby != null && gameModeLobby.ModeLabel != null && gameModeLobby.ModeLabel.Contains(3);
		_monoData.listBuffList.IdleAll();
		int num = 0;
		ulong num2 = 0uL;
		foreach (KeyValuePair<int, Model.UserBuff> userBuff2 in _modelPlayer.UserBuffs)
		{
			if (!isShowAll && !flag)
			{
				int buffType = userBuff2.Value.buffType;
				if (buffType == 132 || buffType == 133 || buffType == 2 || buffType == 3)
				{
					continue;
				}
			}
			num++;
			cfg.common.UserBuff userBuff = PbConfigManager.GetTables().TbUserBuff.Get(userBuff2.Value.id);
			MonoUserBuffDescItem component = _monoData.listBuffList.AddListItem().GetComponent<MonoUserBuffDescItem>();
			if (!(component != null))
			{
				continue;
			}
			if (userBuff == null)
			{
				ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(userBuff2.Value.id);
				if (itemsBase != null)
				{
					UIUtils.SetImageAsync(itemsBase.Icon, component.imgIcon);
					UIUtils.SetActive(component.imgIcon.gameObject, flag: true);
				}
				else
				{
					UIUtils.SetActive(component.imgIcon.gameObject, flag: false);
				}
				switch (userBuff2.Value.buffType)
				{
				case 132:
				{
					component.txtTitle.SetText(166754uL);
					long itemCount = ModelFacade4All.GetModel<ModelItem>().GetItemCount(itemsBase.Id);
					string value2 = string.Empty;
					LocalizationManager.Instance.TryGetLanguage(166755uL, out value2);
					component.txtDesc.SetText(string.Format(value2, itemCount));
					num2 = 166754uL;
					break;
				}
				case 133:
				{
					component.txtTitle.SetText(166752uL);
					ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
					List<Model.UserBuff> list = CollectionPool<List<Model.UserBuff>, Model.UserBuff>.Get();
					model.GetBuffByType(new int[1] { 3 }, ref list);
					string value = string.Empty;
					LocalizationManager.Instance.TryGetLanguage(166753uL, out value);
					component.txtDesc.SetText(string.Format(value, list.Count));
					num2 = 166752uL;
					break;
				}
				}
			}
			else
			{
				switch (userBuff2.Value.buffType)
				{
				case 1:
				{
					component.txtTitle.SetText(Util.EnumValue(LanguageId.GoldCoinBonusTitle));
					LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageId.GoldCoinBonusContent), out var value4);
					value4 = string.Format(value4, userBuff2.Value.count, userBuff.Rate / 100);
					component.txtDesc.SetText(value4);
					UIUtils.SetImageAsync(2516, component.imgIcon);
					num2 = 166703uL;
					break;
				}
				case 2:
					Debug.Log("[UserBuff] PlayerUserBuffType.TierProtectionCardByTime");
					break;
				case 3:
				{
					component.txtTitle.SetText(166752uL);
					ModelPlayer model2 = ModelFacade4All.GetModel<ModelPlayer>();
					List<Model.UserBuff> list2 = CollectionPool<List<Model.UserBuff>, Model.UserBuff>.Get();
					model2.GetBuffByType(new int[1] { 3 }, ref list2);
					string value3 = string.Empty;
					LocalizationManager.Instance.TryGetLanguage(166753uL, out value3);
					int num3 = ((list2.Count > 0) ? list2.get_Item(0).count : 0);
					component.txtDesc.SetText(string.Format(value3, num3));
					UIUtils.SetImageAsync(userBuff.IconProtectcardOnce, component.imgIcon);
					num2 = 166752uL;
					break;
				}
				}
			}
		}
		UIUtils.SetActive(_monoData.gameObject, num > 0);
		if (num2 != 0L)
		{
			_monoData.txtHint.SetText(num2);
		}
		else
		{
			_monoData.txtHint.SetText(string.Empty);
		}
		_monoData.listBuffList.layoutGrp.RefreshLayout();
	}

	private void SetListActive(bool isShowList)
	{
		if (isShowList)
		{
			UIUtils.SetActive(_monoData.listBuffList.gameObject, flag: true);
			_uiPopMaskBlocker.CreateMaskBlocker();
		}
		else
		{
			_uiPopMaskBlocker.ClearMaskBlocker();
			UIUtils.SetActive(_monoData.listBuffList.gameObject, flag: false);
		}
	}

	private void OnBtnShowClick()
	{
		bool listActive = !_monoData.listBuffList.gameObject.activeSelf;
		SetListActive(listActive);
	}

	private void OnUpdateUserBuffSignal()
	{
		RefreshShow();
	}

	private void OnLanguageSwitchSignal()
	{
		RefreshShow();
	}
}
