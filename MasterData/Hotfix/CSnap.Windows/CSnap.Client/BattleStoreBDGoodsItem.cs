#define LOG_PUBLISH
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class BattleStoreBDGoodsItem : AUIItemView
{
	public MonoBattleStoreBDGoodsItem monodata;

	private UIButton m_btn;

	private Animation m_ani;

	private NewBDCardIconItem m_roleBDCardIconItem;

	private NewBDCardIconItem m_BDCardIconItem;

	private NewBDCardIconItem m_buffCardIconItem;

	private ModelBattleStore m_modelStore;

	private int m_index;

	private GoodsInfo m_data;

	private GameStore m_config;

	private uint timerToken;

	protected override void OnInit()
	{
		base.OnInit();
		if (monodata == null)
		{
			monodata = GetComponent<MonoBattleStoreBDGoodsItem>();
			m_btn = GetComponent<UIButton>();
			m_ani = GetComponent<Animation>();
			if (m_btn != null)
			{
				m_btn.onClick.AddListener(OnClickItem);
			}
			m_roleBDCardIconItem = monodata.goRoleBDCardIconItem.GetComponent<NewBDCardIconItem>();
			m_BDCardIconItem = monodata.goBDCardIconItem.GetComponent<NewBDCardIconItem>();
			m_buffCardIconItem = monodata.goOther.GetComponent<NewBDCardIconItem>();
		}
	}

	protected override void OnClear()
	{
		base.OnClear();
		if (m_btn != null)
		{
			m_btn.onClick.RemoveListener(OnClickItem);
		}
		if (timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken);
			timerToken = 0u;
		}
	}

	public void ShowItem(int index, GoodsInfo goodsInfo)
	{
		m_index = index;
		m_data = goodsInfo;
		if (m_modelStore == null)
		{
			m_modelStore = ModelFacade4Battle.GetModel<ModelBattleStore>();
		}
		m_config = PbConfigManager.GetTables().TbGameStore.Get(goodsInfo.goodsId);
		_ = (ushort)m_config.ItemType;
		SetBDData(goodsInfo);
		UITextMeshPro txtCost = monodata.txtCost;
		int itemPrice = m_config.ItemPrice;
		txtCost.SetText(itemPrice.ToString());
		OnSelectGoodsItem();
	}

	public void SetBDTag(int lan)
	{
		monodata.txtTagName1.SetText((ulong)lan);
	}

	private void SetBDData(GoodsInfo goodsInfo)
	{
		if (timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken);
			timerToken = 0u;
		}
		if (goodsInfo.actuaId == 0)
		{
			GameStore gameStore = PbConfigManager.GetTables().TbGameStore.Get(goodsInfo.goodsId);
			if (gameStore != null)
			{
				goodsInfo.actuaId = gameStore.ReferenceSkill;
			}
		}
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(goodsInfo.actuaId);
		if (passiveSkillGroup == null)
		{
			return;
		}
		bool flag = passiveSkillGroup.RoleBaseID != 0;
		UIUtils.SetActive(monodata.maskRole.gameObject, flag);
		if (flag)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(passiveSkillGroup.RoleBaseID);
			if (roleBaseConfig == null)
			{
				Log.Error($"TbRoleBase Null {passiveSkillGroup.RoleBaseID}");
				return;
			}
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (roleAvatarConfig == null)
			{
				Log.Error($"TbRoleAvatar Null {roleBaseConfig.AvatarId}");
				return;
			}
			UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monodata.imgRoleIcon, small: true);
		}
		switch (goodsInfo.goodsType)
		{
		case InGameGoodsType.SpBD:
		{
			UIUtils.SetActive(monodata.imgQuality1.gameObject, flag: true);
			UIUtils.SetActive(monodata.imgQuality2.gameObject, flag: true);
			EItemQuality gradeLevel2 = (EItemQuality)passiveSkillGroup.GradeLevel;
			Color32 qualityColor2 = UIUtils.GetQualityColor(gradeLevel2, isBg: true);
			qualityColor2.a = 25;
			monodata.imgQuality1.color = qualityColor2;
			monodata.imgQuality2.color = UIUtils.GetQualityColor(gradeLevel2, false);
			UIUtils.SetActive(monodata.goRoleBDCardIconItem, flag: true);
			UIUtils.SetActive(monodata.goBDCardIconItem, flag: false);
			UIUtils.SetActive(monodata.goOther, flag: false);
			m_roleBDCardIconItem.ShowItemView(passiveSkillGroup);
			m_roleBDCardIconItem.SetStat(goodsInfo.goodsStat != InGameGoodsStat.Normal);
			break;
		}
		case InGameGoodsType.NmlBD:
		{
			UIUtils.SetActive(monodata.imgQuality1.gameObject, flag: true);
			UIUtils.SetActive(monodata.imgQuality2.gameObject, flag: true);
			EItemQuality gradeLevel = (EItemQuality)passiveSkillGroup.GradeLevel;
			Color32 qualityColor = UIUtils.GetQualityColor(gradeLevel, isBg: true);
			qualityColor.a = 25;
			monodata.imgQuality1.color = qualityColor;
			monodata.imgQuality2.color = UIUtils.GetQualityColor(gradeLevel, false);
			UIUtils.SetActive(monodata.goRoleBDCardIconItem, flag: false);
			UIUtils.SetActive(monodata.goBDCardIconItem, flag: true);
			UIUtils.SetActive(monodata.goOther, flag: false);
			m_BDCardIconItem.ShowItemView(passiveSkillGroup);
			m_BDCardIconItem.SetStat(goodsInfo.goodsStat != InGameGoodsStat.Normal);
			break;
		}
		default:
		{
			UIUtils.SetActive(monodata.imgQuality1.gameObject, flag: false);
			UIUtils.SetActive(monodata.imgQuality2.gameObject, flag: false);
			UIUtils.SetActive(monodata.goRoleBDCardIconItem, flag: false);
			UIUtils.SetActive(monodata.goBDCardIconItem, flag: false);
			UIUtils.SetActive(monodata.goOther, flag: true);
			bool stat = goodsInfo.goodsStat != InGameGoodsStat.Normal;
			m_buffCardIconItem.ShowItemView(passiveSkillGroup);
			m_buffCardIconItem.SetStat(stat);
			timerToken = MonoSingleton<TimerManager>.Instance.AddTimer(OnCdRefresh, 0f, -1, 0.5f);
			break;
		}
		}
		ulong text = (ulong)((!passiveSkillGroup.SkillGroupName.Keys.Contains(passiveSkillGroup.RoleBaseID)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(passiveSkillGroup.RoleBaseID));
		monodata.txtName.SetText(text);
		ulong text2 = (ulong)((!passiveSkillGroup.SkillGroupDescribe.Keys.Contains(passiveSkillGroup.RoleBaseID)) ? passiveSkillGroup.SkillGroupDescribe.get_Item(0) : passiveSkillGroup.SkillGroupDescribe.get_Item(passiveSkillGroup.RoleBaseID));
		monodata.txtDesc.SetText(text2);
	}

	private void OnClickItem()
	{
		m_modelStore.SelectGoods(m_data.goodsType, m_index);
	}

	public void OnSelectGoodsItem()
	{
		if (m_modelStore != null)
		{
			OnSelectGoodsItem(m_modelStore.GoodsType, m_modelStore.GoodsIndex);
		}
	}

	private void OnSelectGoodsItem(InGameGoodsType goodsType, int goodsIndex)
	{
		bool flag = goodsType == m_data.goodsType && goodsIndex == m_index;
		UIUtils.SetActive(monodata.goSelected, flag);
		if (flag && m_modelStore.SingleGoodsRefresh)
		{
			m_modelStore.SingleGoodsRefresh = false;
			m_ani.Play();
		}
	}

	private void OnCdRefresh()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (m_data.nextRefreshFrame > world.CommandFrame)
		{
			float remainSec = (float)(m_data.nextRefreshFrame - world.CommandFrame) * world.ConstantCommandFrameInterval;
			m_buffCardIconItem.SetCD(remainSec, m_config.BuyCD);
		}
		else
		{
			m_buffCardIconItem.SetStat(isDisable: false);
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken);
			timerToken = 0u;
		}
	}
}
