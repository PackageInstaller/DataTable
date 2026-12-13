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
			return projectUPlayerContext.GamePlayer._0024DTD(ActivityInstanceId);
		}
	}

	protected void Awake()
	{
		OnInit();
	}

	public virtual void OpenInfo(ILBOperationalActivityBase _1)
	{
		ActivityInstanceId = _1?._0024DCe() ?? 0;
		m_canvasGroup.alpha = 1f;
		m_canvasGroup.blocksRaycasts = true;
		UpdateInfo(_1);
	}

	public virtual void CloseInfo()
	{
		m_canvasGroup.alpha = 0f;
		m_canvasGroup.blocksRaycasts = false;
	}

	public virtual void UpdateInfo(ILBOperationalActivityBase _1)
	{
		if ((_1?._0024DCe() ?? 0) != ActivityInstanceId)
		{
			Debug.LogWarning("Update Wrong Info???");
		}
	}

	protected virtual void OnInit()
	{
		m_canvasGroup = transform.gameObject.GetOrAddComponent<CanvasGroup>();
	}
}
