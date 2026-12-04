using CSnap.Core;

namespace CSnap.Client;

public class OBCustomMultiPlayerEntry : CustomMultiPlayerEntry
{
	protected override void OnStart()
	{
		base.OnStart();
		m_PlayMode = EWorldPlayMode.NetworkOnlineOBPlay;
	}
}
