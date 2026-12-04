using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PlayerProfileEditHeros : UIBaseNode
{
	protected class UIB_UIN_PlayerProfileEditHeros
	{
		public ExButtonBack button_Close { get; protected set; }

		public GameObject empty { get; protected set; }

		public ExLoopVerticalScrollRect loopChooseScroll { get; protected set; }

		public ExButton button_Confirm { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<GameObject>("empty", out var value2);
			empty = value2;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopChooseScroll", out var value3);
			loopChooseScroll = value3;
			__binding.TryGetVariableValue<ExButton>("button_Confirm", out var value4);
			button_Confirm = value4;
		}
	}

	private LoopScrollAdapter<UIN_PlayerProfileSettingHeroItem> _playerProlfileSetingHeros;

	private List<HeroData> _heroDataList = new List<HeroData>();

	private Dictionary<int, int> _settingProfileShowHeroes = new Dictionary<int, int>();

	private bool _isSettingProfileShowHeroes;

	protected UIB_UIN_PlayerProfileEditHeros ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PlayerProfileEditHeros();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_playerProlfileSetingHeros = InitLoopScroll<UIN_PlayerProfileSettingHeroItem>(ui.loopChooseScroll, OnSettingHeroChanged);
		_playerProlfileSetingHeros.InitSelector(new UIListSelector<UIN_PlayerProfileSettingHeroItem>.SelectorData
		{
			selectedType = UnitSelectType.ByExToggle,
			maxSelectCount = Singleton<HeroModule>.Instance.openHeroCount,
			onValueChanged = OnSettingHeroSelected,
			callCheckCanSelect = OnCheckHeroCanSelected
		});
	}

	protected override void OnShow()
	{
		ResetShowHerosData();
		RefreshHeroList();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnBtnClose);
		ui.button_Confirm.onClick.AddListener(OnClickConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void ResetShowHerosData()
	{
		_settingProfileShowHeroes.Clear();
		for (int i = 1; i <= 3; i++)
		{
			_settingProfileShowHeroes.set_Item(i, (GameDataCenter.PlayerData.profileShowHeroes.TryGetValue(i, out var value) && value > 0) ? value : 0);
		}
	}

	private void RefreshHeroList()
	{
		_heroDataList.Clear();
		Singleton<HeroModule>.Instance.GetOwnHeros(HeroClassType.None, _heroDataList);
		HeroListUtil.Sort(_heroDataList, HeroSortType.None);
		_playerProlfileSetingHeros.RefillCells(_heroDataList.Count, -1);
		foreach (KeyValuePair<int, int> kv in _settingProfileShowHeroes)
		{
			if (kv.Value > 0)
			{
				int num = _heroDataList.FindIndex((HeroData hero) => hero.cid == kv.Value);
				if (num != -1)
				{
					_playerProlfileSetingHeros.SetSelected(num, isOn: true, needNotify: false);
				}
			}
		}
		ui.empty.SetActive(_heroDataList.Count == 0);
	}

	private void OnSettingHeroChanged(UIN_PlayerProfileSettingHeroItem item, int index)
	{
		int posInprofileShowHeroes = 0;
		HeroData heroData = _heroDataList.get_Item(index);
		foreach (KeyValuePair<int, int> settingProfileShowHero in _settingProfileShowHeroes)
		{
			if (settingProfileShowHero.Value == heroData.cid)
			{
				posInprofileShowHeroes = settingProfileShowHero.Key;
				break;
			}
		}
		item.Show(_heroDataList.get_Item(index), posInprofileShowHeroes);
	}

	private void OnSettingHeroSelected(int index, UIN_PlayerProfileSettingHeroItem item, bool isOn)
	{
		HeroData heroData = _heroDataList.get_Item(index);
		if (isOn)
		{
			int emptyPos = GetEmptyPos();
			if (emptyPos > 0 && emptyPos <= 3)
			{
				_settingProfileShowHeroes.set_Item(emptyPos, heroData.cid);
			}
		}
		else
		{
			foreach (KeyValuePair<int, int> settingProfileShowHero in _settingProfileShowHeroes)
			{
				if (settingProfileShowHero.Value == heroData.cid)
				{
					_settingProfileShowHeroes.set_Item(settingProfileShowHero.Key, 0);
					break;
				}
			}
		}
		_playerProlfileSetingHeros.RefreshCells();
		MsgDispatcher.Broadcast(MsgEventType.PreviewPlayerProfileHerosSetting, _settingProfileShowHeroes);
	}

	private bool OnCheckHeroCanSelected(int index)
	{
		HeroData heroData = _heroDataList.get_Item(index);
		if (_settingProfileShowHeroes.ContainsValue(heroData.cid))
		{
			return true;
		}
		if (GetEmptyPos() < 0)
		{
			NoticeModule.ShowNoticeNoCall(APIUIPlayerProfileSetting.Notice_HeroSlotsFull);
			return false;
		}
		return true;
	}

	private int GetEmptyPos()
	{
		for (int i = 1; i <= 3; i++)
		{
			if (!_settingProfileShowHeroes.TryGetValue(i, out var value))
			{
				return i;
			}
			if (value == 0)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnBtnClose()
	{
		ResetShowHerosData();
		MsgDispatcher.Broadcast(MsgEventType.PreviewPlayerProfileHerosSetting, _settingProfileShowHeroes);
		Hide();
	}

	private void OnClickConfirm()
	{
		if (!_isSettingProfileShowHeroes)
		{
			SetProfileShowHeroes().Forget();
		}
	}

	private async UniTask SetProfileShowHeroes()
	{
		_isSettingProfileShowHeroes = true;
		Dictionary<int, int> sendHeros = DictionaryPool<int, int>.Get();
		try
		{
			Dictionary<int, int> requestHeros = _settingProfileShowHeroes.Clone();
			foreach (KeyValuePair<int, int> item in requestHeros)
			{
				if (item.Value > 0)
				{
					sendHeros.set_Item(item.Key, item.Value);
				}
			}
			CNetPlayer.SetProfileShowHeroesResultData setProfileShowHeroesResultData = await PlayerModule.NetCore.CS_setProfileShowHeroes(sendHeros);
			if (!setProfileShowHeroesResultData.IsCanceled && !setProfileShowHeroesResultData.IsFail)
			{
				Singleton<PlayerProfileModule>.Instance.UpdateProfileShowHeroes(requestHeros);
				Hide();
			}
		}
		finally
		{
			DictionaryPool<int, int>.Put(sendHeros);
			_isSettingProfileShowHeroes = false;
		}
	}
}
