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

	public void Show(ConfigDataUnrealSeaSetting p1)
	{
		if (p1 == null || p1.RewardStartID <= 0 || p1.RewardEndID < p1.RewardStartID)
		{
			SetBonusGroupActive(p1: false);
			m_RwdInfos.Clear();
			m_txtTotalStarCount.SetTextSafely(string.Empty);
			return;
		}
		SetBonusGroupActive(p1: true);
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null || playerContext.GamePlayer == null)
		{
			SetBonusGroupActive(p1: false);
			m_RwdInfos.Clear();
			m_txtTotalStarCount.SetTextSafely(string.Empty);
			return;
		}
		int num = playerContext.GamePlayer._0024Wae(p1.ActivityID);
		int i = 0;
		m_RwdInfos.Clear();
		for (int j = p1.RewardStartID; j <= p1.RewardEndID; j++)
		{
			ConfigDataUnrealSeaStarRewardInfo configDataUnrealSeaStarRewardInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaStarRewardInfo(j);
			if (configDataUnrealSeaStarRewardInfo != null)
			{
				m_RwdInfos.Add(configDataUnrealSeaStarRewardInfo);
			}
		}
		if (m_RwdInfos.Count == 0)
		{
			SetBonusGroupActive(p1: false);
			m_txtTotalStarCount.SetTextSafely(num.ToString());
			return;
		}
		if (m_goItemRoot != null)
		{
			int p2 = 0;
			foreach (ConfigDataUnrealSeaStarRewardInfo rwdInfo in m_RwdInfos)
			{
				if (i < m_goItemRoot.transform.childCount)
				{
					Transform child = m_goItemRoot.transform.GetChild(i);
					child.SetActiveSafely(p2: true);
					child.GetComponent<UnRealSeaStarItemUICtrl>().Show(rwdInfo, p1.ActivityID, num, p2, num >= rwdInfo.StarCount, playerContext.GamePlayer._0024Vae(rwdInfo.ID));
				}
				p2 = rwdInfo.StarCount;
				i++;
			}
			for (; i < m_goItemRoot.transform.childCount; i++)
			{
				m_goItemRoot.transform.GetChild(i).SetActiveSafely(p2: false);
			}
		}
		m_txtTotalStarCount.SetTextSafely(num.ToString());
	}

	private void SetBonusGroupActive(bool p1)
	{
		m_gotGroup.SetActiveSafely(p1);
		m_goItemRoot.SetActiveSafely(p1);
	}
}
