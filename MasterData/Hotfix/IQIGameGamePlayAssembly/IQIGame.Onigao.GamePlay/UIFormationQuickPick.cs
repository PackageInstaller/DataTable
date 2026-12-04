using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIFormationQuickPick : UIBaseWindow
{
	protected class UIB_UIFormationQuickPick
	{
		public ExButtonBack btnClose { get; protected set; }

		public ExLoopVerticalScrollRect heroList { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public GameObject formationList { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("heroList", out var value2);
			heroList = value2;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value3);
			btnConfirm = value3;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value4);
			topLeftBack = value4;
			__binding.TryGetVariableValue<GameObject>("formationList", out var value5);
			formationList = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFormationQuickPick",
		layer = EUILayer.Normal
	};

	private FormationData _formData;

	private List<HeroData> _heroDataList = new List<HeroData>();

	private LoopScrollAdapter<UIN_FormationQuickPickCell> _heroHeadCellList;

	private DictionaryBidirectional<HeroData, int> _teamMemberMap = new DictionaryBidirectional<HeroData, int>();

	private PrearrangedListAdapter<UIN_HeroCellInFormationOfQuickPick> _heroInFormation;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIFormationQuickPick ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFormationQuickPick();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_heroHeadCellList = InitLoopScroll<UIN_FormationQuickPickCell>(ui.heroList, OnHeroHeadCellRefresh);
		_heroHeadCellList.InitSelectDispatcher(OnHeroSelectValueChanged);
		_heroInFormation = InitPrearrangedList<UIN_HeroCellInFormationOfQuickPick>(ui.formationList, OnHeroInFormationRefresh);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_FormationQuickPick uD_FormationQuickPick = data as UD_FormationQuickPick;
		_formData = uD_FormationQuickPick.formation;
		_teamMemberMap.Clear();
		foreach (KeyValuePair<int, FormationHeroData> hero in _formData.heroes)
		{
			if (hero.Value.heroData != null)
			{
				_teamMemberMap.Add(hero.Value.heroData, hero.Key);
			}
		}
		RefreshOwnHeros();
		_heroInFormation.RefillCells(FormationConst.RegularMemberCount, -1);
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.AddClickEvent(Close);
		ui.btnConfirm.AddClickEvent(OnConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnHeroHeadCellRefresh(UIN_FormationQuickPickCell cell, int index)
	{
		int teamIndex = -1;
		HeroData heroData = _heroDataList.get_Item(index);
		bool flag = _teamMemberMap.TryGetValue(heroData, out var value);
		if (flag)
		{
			teamIndex = Singleton<FormationModule>.Instance.FormPos2Index(value);
		}
		cell.Show(heroData, flag, teamIndex);
	}

	private void OnHeroInFormationRefresh(UIN_HeroCellInFormationOfQuickPick cell, int index)
	{
		int value = Singleton<FormationModule>.Instance.FormIndex2Pos(index);
		if (_teamMemberMap.TryGetKey(value, out var key))
		{
			cell.Show(key, RemoveHero);
		}
		else
		{
			cell.Show(null, null);
		}
	}

	private void OnHeroSelectValueChanged(int cellIndex, UIN_FormationQuickPickCell cell, bool isOn)
	{
		bool flag = _teamMemberMap.ContainsKey(cell.heroData);
		if (flag && !isOn)
		{
			RemoveHero(cell.heroData);
			return;
		}
		if (!flag & isOn)
		{
			int num = -1;
			int teamIndex = -1;
			for (int i = 0; i < FormationConst.MaxMemberCount; i++)
			{
				int num2 = Singleton<FormationModule>.Instance.FormIndex2Pos(i);
				if (!_teamMemberMap.ContainsValue(num2))
				{
					num = num2;
					teamIndex = i;
					break;
				}
			}
			if (num == -1)
			{
				_heroHeadCellList.SetSelected(cellIndex, isOn: false, needNotify: false);
				NoticeModule.ShowNoticeNoCall(20153);
			}
			else
			{
				_teamMemberMap.Add(cell.heroData, num);
				cell.SetTeamIndex(teamIndex);
			}
		}
		_heroInFormation.RefillCells(FormationConst.RegularMemberCount, -1);
	}

	private void OnConfirm()
	{
		FormationPOD formationPOD = _formData.GenerateToPOD();
		int num = 0;
		bool flag = false;
		for (int i = 0; i < FormationConst.MaxMemberCount; i++)
		{
			int num2 = Singleton<FormationModule>.Instance.FormIndex2Pos(i);
			if (_teamMemberMap.TryGetKey(num2, out var key))
			{
				if (num2 < FormationConst.BenchStartPos)
				{
					if (num == 0)
					{
						num = key.cid;
					}
					if (key.cid == formationPOD.captainHeroCid)
					{
						flag = true;
					}
				}
				if (!formationPOD.heroes.TryGetValue(num2, out var value))
				{
					value = new FormationHeroPOD();
					formationPOD.heroes.Add(num2, value);
				}
				value.id = key.id;
				value.cid = key.cid;
			}
			else
			{
				formationPOD.heroes.Remove(num2);
			}
		}
		if (_formData.formId == Singleton<FormationModule>.Instance.defaultFormId && num == 0)
		{
			NoticeModule.ShowNoticeNoCall(20021);
			return;
		}
		if (!flag)
		{
			formationPOD.captainHeroCid = num;
		}
		SaveFormation(formationPOD);
	}

	private void SaveFormation(FormationPOD pod)
	{
		Close();
		Singleton<FormationModule>.Instance.SendSaveFormation(pod).Forget();
	}

	private void RefreshOwnHeros()
	{
		_heroDataList.Clear();
		Singleton<HeroModule>.Instance.GetOwnHeros(HeroClassType.None, _heroDataList);
		HeroListUtil.Sort(_heroDataList, HeroSortType.None);
		_heroHeadCellList.RefillCells(_heroDataList.Count, -1);
		if (_heroDataList.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<HeroData, int> item in _teamMemberMap)
		{
			int num = _heroDataList.IndexOf(item.Key);
			if (num != -1)
			{
				_heroHeadCellList.SetSelected(num, isOn: true, needNotify: false);
			}
		}
	}

	private void RemoveHero(HeroData heroData)
	{
		_teamMemberMap.Remove(heroData);
		_heroHeadCellList.SetSelected(_heroDataList.IndexOf(heroData), isOn: false, needNotify: false);
		_heroHeadCellList.RefreshCells();
		_heroInFormation.RefillCells(FormationConst.RegularMemberCount, -1);
	}
}
