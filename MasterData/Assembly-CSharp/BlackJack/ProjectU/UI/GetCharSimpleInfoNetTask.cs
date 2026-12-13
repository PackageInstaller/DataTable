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

	public GetCharSimpleInfoNetTask(string _1, int _1)
	{
		m_userId = _1;
		m_charId = _1;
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

	private void OnGetCharSimpleInfo(int _1, CharSimpleInfo _1, Dictionary<CharacterShowSwitchType, bool> _1)
	{
		Result = _1;
		CharSimpleInfo = _1;
		ShowState = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetCharSimpleInfoReq(m_userId, m_charId);
	}
}
