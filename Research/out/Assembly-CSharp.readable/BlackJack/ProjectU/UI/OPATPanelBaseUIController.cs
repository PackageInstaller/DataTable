using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class OPATPanelBaseUIController : MonoBehaviour
{
	public Action<ILBOperationalActivityBase, ActivityParam> m_onPanelItemClickCb;

	protected CanvasGroup m_canvasGroup;

	public ulong ActivityInstanceId { get; private set; }

	public ILBOperationalActivityBase ActivityInfo
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024xZD(ActivityInstanceId);
		}
	}

	protected void Awake()
	{
		OnInit();
	}

	public virtual void OpenInfo(ILBOperationalActivityBase p1)
	{
		ActivityInstanceId = p1?._0024Eke() ?? 0;
		m_canvasGroup.alpha = 1f;
		m_canvasGroup.blocksRaycasts = true;
		UpdateInfo(p1);
	}

	public virtual void CloseInfo()
	{
		m_canvasGroup.alpha = 0f;
		m_canvasGroup.blocksRaycasts = false;
	}

	public virtual void UpdateInfo(ILBOperationalActivityBase p1)
	{
		if ((p1?._0024Eke() ?? 0) != ActivityInstanceId)
		{
			Debug.LogWarning("Update Wrong Info???");
		}
	}

	protected virtual void OnInit()
	{
		m_canvasGroup = transform.gameObject.GetOrAddComponent<CanvasGroup>();
	}
}
