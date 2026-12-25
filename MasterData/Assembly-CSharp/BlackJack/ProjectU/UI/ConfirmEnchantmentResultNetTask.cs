using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class ConfirmEnchantmentResultNetTask : NetWorkTaskBase
{
	private bool m_apply;

	public bool Apply => m_apply;

	public ConfirmEnchantmentResultNetTask(bool p1)
	{
		m_apply = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnConfirmEnchantmentResultAck += OnConfirmEnchantmentResultAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnConfirmEnchantmentResultAck -= OnConfirmEnchantmentResultAck;
		}
	}

	private void OnConfirmEnchantmentResultAck(int p1, bool p2)
	{
		Result = p1;
		m_apply = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendConfirmEnchantmentResultReq(m_apply);
	}
}
