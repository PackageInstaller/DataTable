#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using cfg.common;

namespace CSnap.Client;

public class BattleResultOwnerInfoCell : AUILoopCell
{
	private MonoBattleResultOwnerInfoCell monoData;

	private BattleResultOwnerInfoData m_data;

	private uint audioId;

	private List<RewardData> m_dataList;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultOwnerInfoCell>();
		}
		monoData.btnInfo.onClick.AddListener(OnClickBtnInfo);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		m_data = (dataList as List<BattleResultOwnerInfoData>).get_Item(index);
		RefreshView();
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		if (m_dataList != null)
		{
			CollectionPool<List<RewardData>, RewardData>.Release(m_dataList);
			m_dataList = null;
		}
		monoData.btnInfo.onClick.RemoveListener(OnClickBtnInfo);
	}

	private void RefreshView()
	{
		monoData.txtTitle.SetText(m_data.titleId);
		monoData.txtLv.SetText(m_data.levelOrGrade);
		bool flag = m_data.rewardList != null;
		UIUtils.SetActive(monoData.contentReward.gameObject, flag);
		UIUtils.SetActive(monoData.contentSlider.gameObject, !flag);
		if (flag)
		{
			if (m_dataList == null)
			{
				m_dataList = CollectionPool<List<RewardData>, RewardData>.Get();
			}
			m_dataList.Clear();
			m_dataList.AddRange(m_data.rewardList);
			monoData.scrollReward.SetUpdateFunc(UpdateRewardCell);
			monoData.scrollReward.UpdateScrollView(m_dataList);
			UIUtils.SetActive(monoData.btnInfo.gameObject, m_data.flag);
		}
		else
		{
			monoData.txtValue.SetText("+" + IntToStringCache.ToStringCached(m_data.addExp));
			monoData.txtSliderValue.SetText(IntToStringCache.ToStringCached(m_data.curExp));
			monoData.txtSliderMax.SetText(IntToStringCache.ToStringCached(m_data.maxExp));
			float value = (float)m_data.curExp / (float)m_data.maxExp;
			monoData.sliderItem.value = value;
		}
		if (m_data.roleId > 0)
		{
			UIUtils.SetActive(monoData.goRole, flag: true);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(m_data.roleId);
			if (roleBaseConfig == null)
			{
				Log.Error($"TbRoleBase Null {m_data.roleId}");
				return;
			}
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (roleAvatarConfig == null)
			{
				Log.Error($"TbRoleAvatar Null {roleBaseConfig.AvatarId}");
				return;
			}
			UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monoData.imgRoleIcon);
			monoData.txtRoleName.SetText((ulong)roleBaseConfig.Name.Value);
		}
		else
		{
			UIUtils.SetActive(monoData.goRole, flag: false);
		}
	}

	private void UpdateRewardCell(int index, AUILoopCell cell)
	{
		ComItem componentInChildren = cell.transform.GetComponentInChildren<ComItem>();
		RewardData data = m_dataList.get_Item(index);
		componentInChildren.SetClickItemAction(null);
		componentInChildren.ShowItemView(data);
	}

	private void OnClickBtnInfo()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsTipsPanelController", new ItemTipsParam(monoData.transTips));
		}
		Signals.Get<ShowSimpleTipsSignal>().Dispatch(847uL, 5604uL);
	}
}
