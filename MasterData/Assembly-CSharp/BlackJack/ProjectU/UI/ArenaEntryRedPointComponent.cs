using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaEntryRedPointComponent : MonoBehaviour
{
	public Image m_redPointImg;

	public bool m_isShowPointNum;

	public Text m_redPointNumTxt;

	private void Awake()
	{
		RemoveRedPointNotify();
		RegisteRedPointNotify();
	}

	private void OnDestroy()
	{
		RemoveRedPointNotify();
	}

	public void UpdateRedPoint()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_ARENA, ArenaHelper._0024nDb(projectUPlayerContext.GamePlayer._0024KBD()) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_PEAKARENA, PeakArenaUtils.IsPeakArenaShowRedPoint() ? 1 : 0);
		RefreshUI();
	}

	private void RegisteRedPointNotify()
	{
		Singleton<RedPointSystem>.Instance._0024lpb(RedPointSystem.E_UIList.E_MAIN_ARENA, OnRedPointChange);
		Singleton<RedPointSystem>.Instance._0024lpb(RedPointSystem.E_UIList.E_MAIN_PEAKARENA, OnRedPointChange);
	}

	private void RemoveRedPointNotify()
	{
		Singleton<RedPointSystem>.Instance._0024Kpb(RedPointSystem.E_UIList.E_MAIN_ARENA, OnRedPointChange);
		Singleton<RedPointSystem>.Instance._0024Kpb(RedPointSystem.E_UIList.E_MAIN_PEAKARENA, OnRedPointChange);
	}

	private void OnRedPointChange(RedPointNode _1)
	{
		RefreshUI();
	}

	private void RefreshUI()
	{
		int num = Singleton<RedPointSystem>.Instance._0024mpb(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_ARENA));
		int num2 = Singleton<RedPointSystem>.Instance._0024mpb(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_PEAKARENA));
		int num3 = num + num2;
		m_redPointImg.SetActiveSafely(num3 > 0);
		if (m_redPointNumTxt != null && m_isShowPointNum)
		{
			m_redPointNumTxt.text = num3.ToString();
		}
	}
}
