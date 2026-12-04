#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using cfg.common;

namespace CSnap.Client;

public class StoreMoonCardProductCell : StoreVIPCardProductBase
{
	private MonoStoreMoonCardProductCell _monoData;

	private MonoVIPCardProductRewrad _monoReward1;

	private MonoVIPCardProductRewrad2 _monoReward2;

	protected override void OnOpen()
	{
		base.OnOpen();
		_monoData.btnBuy.onClick.AddListener(OnBuyClick);
		_monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		_monoData.btnPrivilegeHint.onClick.AddListener(OnBtnPrivilegeHintClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnBuy.onClick.RemoveListener(OnBuyClick);
		_monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
		_monoData.btnPrivilegeHint.onClick.RemoveListener(OnBtnPrivilegeHintClick);
	}

	protected override void BindUI()
	{
		base.BindUI();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreMoonCardProductCell>();
		}
		if (_monoReward1 == null)
		{
			_monoReward1 = _monoData.transVIPCardProductRewrad1.GetComponent<MonoVIPCardProductRewrad>();
		}
		if (_monoReward2 == null)
		{
			_monoReward2 = _monoData.transVIPCardProductRewrad2.GetComponent<MonoVIPCardProductRewrad2>();
		}
	}

	protected override void RefreshUI()
	{
		base.RefreshUI();
		RefreshInfo();
		RefreshSubTitle();
		RefreshReward();
		RefreshPrivilege();
	}

	private void RefreshInfo()
	{
		_monoData.txtTitle.SetTBText(_tbData.Title);
		_monoData.txtFirstSubscribeTip.SetText(ModelVIP.GetFirstSubscribeRewardTipStr(_vipId));
		Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(_tbData.Rechargeid);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> instantlyreward in _tbData.Instantlyrewards)
		{
			int num = instantlyreward.Key;
			int value = instantlyreward.Value;
			if (num == 99)
			{
				num = 2;
			}
			if (dictionary.ContainsKey(num))
			{
				dictionary.get_Item(num) += value;
			}
			else
			{
				dictionary.Add(num, value);
			}
		}
		foreach (KeyValuePair<int, int> everdayreward in _tbData.Everdayrewards)
		{
			int num2 = everdayreward.Key;
			if (num2 == 99)
			{
				num2 = 2;
			}
			int num3 = everdayreward.Value * _tbData.Days;
			if (dictionary.ContainsKey(num2))
			{
				dictionary.get_Item(num2) += num3;
			}
			else
			{
				dictionary.Add(num2, num3);
			}
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(item.Key);
			if (item.Key == 2)
			{
				UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgRewardIcon);
				_monoData.txtRewardNum.SetText(IntToStringCache.ToStringCached(item.Value));
			}
			else
			{
				UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgRewardIcon02);
				_monoData.txtRewardNum02.SetText(IntToStringCache.ToStringCached(item.Value));
			}
		}
		string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
		_monoData.txtEnter.SetText(localCurrencySymbol + recharge.PayPriceUs);
		LocalizationManager.Instance.TryGetLanguage((ulong)_tbData.Subtitle.Value, out var value2);
		string text = string.Format(value2, localCurrencySymbol + recharge.PayPriceUs);
		_monoData.txtDesc.SetText(text);
	}

	protected override void OnRefreshTime()
	{
		RefreshSubTitle();
	}

	private void RefreshSubTitle()
	{
		if (_modelVIP.GetVIPEndTimeStr(_vipId, out var timeStr))
		{
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.TodayObtain), out var value);
			_monoData.txtSubtitle.SetText("<color=#D996FF>" + timeStr + "</color><color=#C9CACD>(" + value + ")</color>");
		}
		else
		{
			_monoData.txtSubtitle.SetText(timeStr);
		}
	}

	private void RefreshReward()
	{
		_monoReward1.txtDesc.SetText(Util.EnumValue(LanguageID.Obtain));
		using (Dictionary<int, int>.Enumerator enumerator = _tbData.Instantlyrewards.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(current.Key);
				if (itemsBase == null)
				{
					CSnapLogInstance.Error("当前id不存在 id：" + current.Key);
					return;
				}
				UIUtils.SetImageAsync(itemsBase.Icon, _monoReward1.imgIcon);
				_monoReward1.txtNum.SetText("×" + IntToStringCache.ToStringCached(current.Value));
			}
		}
		_monoReward2.txtDesc.SetText(Util.EnumValue(LanguageID.DailyObtain));
		foreach (KeyValuePair<int, int> everdayreward in _tbData.Everdayrewards)
		{
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(everdayreward.Key);
			if (itemsBase2 == null)
			{
				CSnapLogInstance.Error("当前id不存在 id：" + everdayreward.Key);
				break;
			}
			if (everdayreward.Key == 2)
			{
				UIUtils.SetImageAsync(itemsBase2.Icon, _monoReward2.imgIcon1);
				_monoReward2.txtNum1.SetText("×" + IntToStringCache.ToStringCached(everdayreward.Value));
			}
			else
			{
				UIUtils.SetImageAsync(itemsBase2.Icon, _monoReward2.imgIcon2);
				_monoReward2.txtNum2.SetText("×" + IntToStringCache.ToStringCached(everdayreward.Value));
			}
		}
	}

	private void RefreshPrivilege()
	{
		bool flag = _tbData.Privilege.Count > 0;
		UIUtils.SetActive(_monoData.goPrivilege, flag);
		if (!flag)
		{
			return;
		}
		_monoData.listPrivilegeList.IdleAll();
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, int> item in _tbData.Privilege)
		{
			list.Add(item.Key);
		}
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			int key = list.get_Item(i);
			UserParam userParam = PbConfigManager.GetTables().TbUserParam.Get(key);
			if (userParam == null)
			{
				CSnapLogInstance.Error("未知id " + key);
				continue;
			}
			MonoVIPCardProductPrivilege component = _monoData.listPrivilegeList.AddListItem().GetComponent<MonoVIPCardProductPrivilege>();
			UIUtils.SetImageAsync(userParam.IconLayer, component.imgIcon);
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	protected override bool GetToggleOn()
	{
		return _monoData.toggleSubscribe.GetIsOn();
	}

	protected override void SetToggleVisible(bool show)
	{
		UIUtils.SetActive(_monoData.toggleSubscribe.gameObject, show);
		if (show)
		{
			_monoData.toggleSubscribe.SetIsOnWithoutNotify(isOn: false);
		}
	}
}
