using System.Collections;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryTreeTabItem : AUISelectLoopCell
{
	private MonoLotteryTreeTabItem _monoData;

	private ModelLottery _modelLottery;

	private TbLotteryCollectReward _collectRewardTB;

	private TbLotteryTable _lotteryTB;

	private int _configID;

	private string weaponBgPath = "Assets/GameRes/UI/Lobby/Atlas/Lottery/Tab_Gacha_Second02.png";

	private string roleBgPath = "Assets/GameRes/UI/Lobby/Atlas/Lottery/Tab_Gacha_Second01.png";

	private bool isParentNode;

	private int _curLotteryCollectId = -1;

	private int _curLotteryId = -1;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryTreeTabItem>();
		}
		if (_modelLottery == null)
		{
			_modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		if (_collectRewardTB == null)
		{
			_collectRewardTB = PbConfigManager.GetTables().TbLotteryCollectReward;
		}
		if (_lotteryTB == null)
		{
			_lotteryTB = PbConfigManager.GetTables().TbLotteryTable;
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		LotteryShowStruct lotteryShowStruct = (LotteryShowStruct)dataList.get_Item(index);
		SetData(lotteryShowStruct.isParent, lotteryShowStruct.LotteryCollectRewardID, lotteryShowStruct.LotteryID);
	}

	public void SetData(bool isParent, int lotteryCollectId = -1, int chlidLotteryId = -1)
	{
		isParentNode = isParent;
		_curLotteryCollectId = lotteryCollectId;
		_curLotteryId = chlidLotteryId;
		RefreshUI();
	}

	public override void OnClick()
	{
		base.OnClick();
		_ = isParentNode;
	}

	public void RefreshUI()
	{
		if (isParentNode)
		{
			_monoData.goNormalTabItem.SetActive(value: true);
			_monoData.goSecondTabItem.SetActive(value: false);
			LotteryCollectReward lotteryCollectReward = _collectRewardTB.Get(_curLotteryCollectId);
			if (lotteryCollectReward != null)
			{
				LotteryTable lotteryTable = _lotteryTB.Get(lotteryCollectReward.TargetIdList.get_Item(0));
				_monoData.txtTitle.SetTBText(lotteryTable.Tittle);
			}
		}
		else
		{
			_monoData.goNormalTabItem.SetActive(value: false);
			_monoData.goSecondTabItem.SetActive(value: true);
			LotteryTable lotteryTable2 = _lotteryTB.Get(_curLotteryId);
			_monoData.txtSecondTitle.SetTBText(lotteryTable2.SubTittle);
		}
		UIUtils.SetActive(_monoData.goNew, _modelLottery.GetRedDot(_curLotteryId) < 0);
		UIUtils.SetActive(_monoData.goSecondNew, _modelLottery.GetRedDot(_curLotteryId) < 0);
		RefreshTabBg();
	}

	public void RefreshTabBg()
	{
		if (!isParentNode)
		{
			LotteryTable lotteryTable = _lotteryTB.Get(_curLotteryId);
			if (ModelItem.IsRoleSkin(lotteryTable.RewardPool[0][0]))
			{
				Sprite sprite = AssetFacade4Lobby.LoadSprite(roleBgPath);
				_monoData.imgSecondBg.sprite = sprite;
			}
			else if (ModelItem.IsWeaponSkin(lotteryTable.RewardPool[0][0]))
			{
				Sprite sprite2 = AssetFacade4Lobby.LoadSprite(weaponBgPath);
				_monoData.imgSecondBg.sprite = sprite2;
			}
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		m_btn.interactable = !isSelect;
		RefreshSelect();
	}

	private void RefreshSelect()
	{
		UIUtils.SetActive(_monoData.goNew, flag: false);
		UIUtils.SetActive(_monoData.goSecondNew, flag: false);
	}
}
