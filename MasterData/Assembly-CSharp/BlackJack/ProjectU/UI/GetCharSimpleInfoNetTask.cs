using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class GetCharSimpleInfoNetTask : NetWorkTaskBase
{
	private string m_userId;

	private int m_charId;

	public CharSimpleInfo CharSimpleInfo { get; protected set; }

	public Dictionary<CharacterShowSwitchType, bool> ShowState { get; protected set; }

	public GetCharSimpleInfoNetTask(string p1, int p2)
	{
		m_userId = p1;
		m_charId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetCharSimpleInfoAck += OnGetCharSimpleInfo;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetCharSimpleInfoAck -= OnGetCharSimpleInfo;
		}
	}

	private void OnGetCharSimpleInfo(int p1, CharSimpleInfo p2, Dictionary<CharacterShowSwitchType, bool> p3)
	{
		Result = p1;
		CharSimpleInfo = p2;
		ShowState = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetCharSimpleInfoReq(m_userId, m_charId);
	}
}
