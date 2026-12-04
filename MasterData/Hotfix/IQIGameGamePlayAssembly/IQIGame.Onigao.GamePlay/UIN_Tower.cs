using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Tower : UIBaseNode
{
	protected class UIB_UIN_Tower
	{
		public ExLoopHorizontalScrollRect towerList { get; protected set; }

		public ExText towerName { get; protected set; }

		public ExText towerInfo { get; protected set; }

		public ExButton enterBtn { get; protected set; }

		public ExRawImage rawImage_Bg { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("towerList", out var value);
			towerList = value;
			__binding.TryGetVariableValue<ExText>("towerName", out var value2);
			towerName = value2;
			__binding.TryGetVariableValue<ExText>("towerInfo", out var value3);
			towerInfo = value3;
			__binding.TryGetVariableValue<ExButton>("enterBtn", out var value4);
			enterBtn = value4;
			__binding.TryGetVariableValue<ExRawImage>("rawImage_Bg", out var value5);
			rawImage_Bg = value5;
		}
	}

	private LoopScrollAdapter<UIN_TowerCell> _towerCells;

	private int _indexSelected;

	private List<CfgTower> _towerCfgs = new List<CfgTower>();

	public int selectTowerID;

	protected UIB_UIN_Tower ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Tower();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_towerCells = InitLoopScroll<UIN_TowerCell>(ui.towerList, OnTowerCellChanged);
		_towerCells.InitSelector(UnitSelectType.ByExToggle, OnTowerCellSelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.enterBtn.onClick.AddListener(OnClickEnterBtn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int selectID)
	{
		Show();
		_indexSelected = 0;
		if (!Singleton<TowerModule>.Instance.TryGetOpenTowers(_towerCfgs))
		{
			return;
		}
		if (selectID > 0)
		{
			for (int i = 0; i < _towerCfgs.Count; i++)
			{
				if (_towerCfgs.get_Item(i).Id == selectID)
				{
					_indexSelected = i;
					break;
				}
			}
		}
		_towerCells.RefillCells(_towerCfgs.Count, _indexSelected);
		ui.towerList.gameObject.SetActive(_towerCfgs.Count > 1);
	}

	private void OnTowerCellChanged(UIN_TowerCell item, int index)
	{
		CfgTower cfgTower = _towerCfgs.get_Item(index);
		item.Show(cfgTower);
		item.RefreshChoose(_indexSelected == index);
	}

	private void OnTowerCellSelected(int index, UIN_TowerCell item, bool isOn)
	{
		if (!isOn)
		{
			item.SetSelect(isSelect: false);
			return;
		}
		_indexSelected = index;
		item?.SetSelect(isSelect: true);
		ShowChallengeInfo();
	}

	private void OnClickEnterBtn()
	{
		CfgTower cfgTower = _towerCfgs.get_Item(_indexSelected);
		if (GameDataCenter.PlayerData.level >= cfgTower.Unlock)
		{
			OpenUI<UITower>(UD_UITower.NewFromPool().Sync(cfgTower.Id));
		}
		else
		{
			NoticeModule.ShowNotice(APIUIChallenge.NoticeCid_LevelLock).Forget();
		}
	}

	private void ShowChallengeInfo()
	{
		CfgTower cfgTower = _towerCfgs.get_Item(_indexSelected);
		ui.towerName.text = cfgTower.Name;
		ui.towerInfo.text = cfgTower.Desc;
		selectTowerID = cfgTower.Id;
		if (!string.IsNullOrEmpty(cfgTower.BigBG_fullPath))
		{
			SetRawImageTexture(ui.rawImage_Bg, cfgTower.BigBG_fullPath);
		}
	}
}
