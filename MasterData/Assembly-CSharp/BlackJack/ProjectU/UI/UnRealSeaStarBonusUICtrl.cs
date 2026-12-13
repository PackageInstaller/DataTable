using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaStarBonusUICtrl : UIControllerBase
{
	private List<ConfigDataUnrealSeaStarRewardInfo> m_RwdInfos = new List<ConfigDataUnrealSeaStarRewardInfo>();

	[AutoBind("./GotGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_gotGroup;

	[AutoBind("./GotGroup/CountText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtTotalStarCount;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (!(m_goItemRoot == null))
		{
			for (int i = 0; i < m_goItemRoot.transform.childCount; i++)
			{
				GameObjectUtility.AddControllerToGameObject<UnRealSeaStarItemUICtrl>(m_goItemRoot.transform.GetChild(i).gameObject);
			}
		}
	}

	public void Show(ConfigDataUnrealSeaSetting _1)
	{
		if (_1 == null || _1.RewardStartID <= 0 || _1.RewardEndID < _1.RewardStartID)
		{
			SetBonusGroupActive(_1: false);
			m_RwdInfos.Clear();
			m_txtTotalStarCount.SetTextSafely(string.Empty);
			return;
		}
		SetBonusGroupActive(_1: true);
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null || playerContext.GamePlayer == null)
		{
			SetBonusGroupActive(_1: false);
			m_RwdInfos.Clear();
			m_txtTotalStarCount.SetTextSafely(string.Empty);
			return;
		}
		int num = playerContext.GamePlayer._0024UzD(_1.ActivityID);
		int i = 0;
		m_RwdInfos.Clear();
		for (int j = _1.RewardStartID; j <= _1.RewardEndID; j++)
		{
			ConfigDataUnrealSeaStarRewardInfo configDataUnrealSeaStarRewardInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaStarRewardInfo(j);
			if (configDataUnrealSeaStarRewardInfo != null)
			{
				m_RwdInfos.Add(configDataUnrealSeaStarRewardInfo);
			}
		}
		if (m_RwdInfos.Count == 0)
		{
			SetBonusGroupActive(_1: false);
			m_txtTotalStarCount.SetTextSafely(num.ToString());
			return;
		}
		if (m_goItemRoot != null)
		{
			int num2 = 0;
			foreach (ConfigDataUnrealSeaStarRewardInfo rwdInfo in m_RwdInfos)
			{
				if (i < m_goItemRoot.transform.childCount)
				{
					Transform child = m_goItemRoot.transform.GetChild(i);
					child.SetActiveSafely(_1: true);
					child.GetComponent<UnRealSeaStarItemUICtrl>().Show(rwdInfo, _1.ActivityID, num, num2, num >= rwdInfo.StarCount, playerContext.GamePlayer._0024TzD(rwdInfo.ID));
				}
				num2 = rwdInfo.StarCount;
				i++;
			}
			for (; i < m_goItemRoot.transform.childCount; i++)
			{
				m_goItemRoot.transform.GetChild(i).SetActiveSafely(_1: false);
			}
		}
		m_txtTotalStarCount.SetTextSafely(num.ToString());
	}

	private void SetBonusGroupActive(bool _1)
	{
		m_gotGroup.SetActiveSafely(_1);
		m_goItemRoot.SetActiveSafely(_1);
	}
}
